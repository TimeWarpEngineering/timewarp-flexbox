#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Original C++ source: yoga/style/StyleValuePool.h
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
#endregion

namespace TimeWarp.Flexbox;

/// <summary>
/// StyleValuePool allows compact storage for a sparse collection of assigned
/// lengths and numbers. Values are referred to using StyleValueHandle. In most
/// cases StyleValueHandle can embed the value directly, but if not, the value is
/// stored within a buffer provided by the pool. The pool contains a fixed number
/// of inline slots before falling back to heap allocating additional slots.
/// </summary>
internal sealed class StyleValuePool
{
  private readonly SmallValueBuffer<BufferSize4> SmallValueBuffer = new();

  // Constants for inline integer packing
  private const ushort MaxInlineAbsValue = (1 << 11) - 1; // 2047

  #region Store Methods

  /// <summary>
  /// Stores a StyleLength value into the given handle.
  /// </summary>
  public void Store(ref StyleValueHandle styleValueHandle, StyleLength styleLength)
  {
    if (styleLength.IsUndefined)
    {
      styleValueHandle.SetType(StyleValueHandle.HandleType.Undefined);
    }
    else if (styleLength.IsAuto)
    {
      styleValueHandle.SetType(StyleValueHandle.HandleType.Auto);
    }
    else
    {
      StyleValueHandle.HandleType handleType = styleLength.IsPoints
        ? StyleValueHandle.HandleType.Point
        : StyleValueHandle.HandleType.Percent;
      StoreValue(ref styleValueHandle, styleLength.Value.Unwrap(), handleType);
    }
  }

  /// <summary>
  /// Stores a StyleSizeLength value into the given handle.
  /// </summary>
  public void Store(ref StyleValueHandle styleValueHandle, StyleSizeLength sizeValueStyleSizeLength)
  {
    if (sizeValueStyleSizeLength.IsUndefined)
    {
      styleValueHandle.SetType(StyleValueHandle.HandleType.Undefined);
    }
    else if (sizeValueStyleSizeLength.IsAuto)
    {
      styleValueHandle.SetType(StyleValueHandle.HandleType.Auto);
    }
    else if (sizeValueStyleSizeLength.IsMaxContent)
    {
      StoreKeyword(ref styleValueHandle, StyleValueHandle.HandleKeyword.MaxContent);
    }
    else if (sizeValueStyleSizeLength.IsStretch)
    {
      StoreKeyword(ref styleValueHandle, StyleValueHandle.HandleKeyword.Stretch);
    }
    else if (sizeValueStyleSizeLength.IsFitContent)
    {
      StoreKeyword(ref styleValueHandle, StyleValueHandle.HandleKeyword.FitContent);
    }
    else
    {
      StyleValueHandle.HandleType handleType = sizeValueStyleSizeLength.IsPoints
        ? StyleValueHandle.HandleType.Point
        : StyleValueHandle.HandleType.Percent;
      StoreValue(ref styleValueHandle, sizeValueStyleSizeLength.Value.Unwrap(), handleType);
    }
  }

  /// <summary>
  /// Stores a FloatOptional number value into the given handle.
  /// </summary>
  public void Store(ref StyleValueHandle styleValueHandle, FloatOptional floatOptional)
  {
    if (floatOptional.IsUndefined)
    {
      styleValueHandle.SetType(StyleValueHandle.HandleType.Undefined);
    }
    else
    {
      StoreValue(ref styleValueHandle, floatOptional.Unwrap(), StyleValueHandle.HandleType.Number);
    }
  }

  #endregion

  #region Get Methods

  /// <summary>
  /// Gets a StyleLength value from the handle.
  /// </summary>
  public StyleLength GetLength(StyleValueHandle styleValueHandle)
  {
    if (styleValueHandle.IsUndefined)
    {
      return StyleLength.Undefined;
    }
    else if (styleValueHandle.IsAuto)
    {
      return StyleLength.Auto;
    }
    else
    {
      Debug.Assert(
        styleValueHandle.StoredHandleType is StyleValueHandle.HandleType.Point or StyleValueHandle.HandleType.Percent,
        "Invalid handle type for GetLength");

      float value = styleValueHandle.IsValueIndexed
        ? BitCastToFloat(SmallValueBuffer.Get32(styleValueHandle.Value))
        : UnpackInlineInteger(styleValueHandle.Value);

      return styleValueHandle.StoredHandleType == StyleValueHandle.HandleType.Point
        ? StyleLength.Points(value)
        : StyleLength.Percent(value);
    }
  }

  /// <summary>
  /// Gets a StyleSizeLength value from the handle.
  /// </summary>
  public StyleSizeLength GetSize(StyleValueHandle styleValueHandle)
  {
    if (styleValueHandle.IsUndefined)
    {
      return StyleSizeLength.Undefined;
    }
    else if (styleValueHandle.IsAuto)
    {
      return StyleSizeLength.Auto;
    }
    else if (styleValueHandle.IsKeyword(StyleValueHandle.HandleKeyword.MaxContent))
    {
      return StyleSizeLength.MaxContent;
    }
    else if (styleValueHandle.IsKeyword(StyleValueHandle.HandleKeyword.FitContent))
    {
      return StyleSizeLength.FitContent;
    }
    else if (styleValueHandle.IsKeyword(StyleValueHandle.HandleKeyword.Stretch))
    {
      return StyleSizeLength.Stretch;
    }
    else
    {
      Debug.Assert(
        styleValueHandle.StoredHandleType is StyleValueHandle.HandleType.Point or StyleValueHandle.HandleType.Percent,
        "Invalid handle type for GetSize");

      float value = styleValueHandle.IsValueIndexed
        ? BitCastToFloat(SmallValueBuffer.Get32(styleValueHandle.Value))
        : UnpackInlineInteger(styleValueHandle.Value);

      return styleValueHandle.StoredHandleType == StyleValueHandle.HandleType.Point
        ? StyleSizeLength.Points(value)
        : StyleSizeLength.Percent(value);
    }
  }

  /// <summary>
  /// Gets a FloatOptional number from the handle.
  /// </summary>
  public FloatOptional GetNumber(StyleValueHandle styleValueHandle)
  {
    if (styleValueHandle.IsUndefined)
    {
      return FloatOptional.Undefined;
    }
    else
    {
      Debug.Assert(
        styleValueHandle.StoredHandleType == StyleValueHandle.HandleType.Number,
        "Invalid handle type for GetNumber");

      float value = styleValueHandle.IsValueIndexed
        ? BitCastToFloat(SmallValueBuffer.Get32(styleValueHandle.Value))
        : UnpackInlineInteger(styleValueHandle.Value);

      return new FloatOptional(value);
    }
  }

  #endregion

  #region Private Implementation

  private void StoreValue(ref StyleValueHandle styleValueHandle, float value, StyleValueHandle.HandleType handleType)
  {
    styleValueHandle.SetType(handleType);

    if (styleValueHandle.IsValueIndexed)
    {
      // Already indexed - replace in buffer
      ushort newIndex = SmallValueBuffer.Replace(styleValueHandle.Value, BitCastToUInt(value));
      styleValueHandle.SetValue(newIndex);
    }
    else if (IsIntegerPackable(value))
    {
      // Can pack inline
      styleValueHandle.SetValue(PackInlineInteger(value));
    }
    else
    {
      // Need to store in buffer
      ushort newIndex = SmallValueBuffer.Push(BitCastToUInt(value));
      styleValueHandle.SetValue(newIndex);
      styleValueHandle.SetValueIsIndexed();
    }
  }

  private void StoreKeyword(ref StyleValueHandle styleValueHandle, StyleValueHandle.HandleKeyword handleKeyword)
  {
    styleValueHandle.SetType(StyleValueHandle.HandleType.Keyword);

    if (styleValueHandle.IsValueIndexed)
    {
      // Already indexed - replace in buffer
      ushort newIndex = SmallValueBuffer.Replace(styleValueHandle.Value, (uint)handleKeyword);
      styleValueHandle.SetValue(newIndex);
    }
    else
    {
      // Store keyword value directly
      styleValueHandle.SetValue((ushort)handleKeyword);
    }
  }

  /// <summary>
  /// Checks if a float value can be packed as an inline integer.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  private static bool IsIntegerPackable(float f)
  {
    int i = (int)f;
    return i == f && i >= -MaxInlineAbsValue && i <= MaxInlineAbsValue;
  }

  /// <summary>
  /// Packs a float integer value into a 12-bit inline representation.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  private static ushort PackInlineInteger(float value)
  {
    ushort isNegative = value < 0 ? (ushort)1 : (ushort)0;
    int magnitude = (int)value * (isNegative != 0 ? -1 : 1);
    return (ushort)((isNegative << 11) | magnitude);
  }

  /// <summary>
  /// Unpacks a 12-bit inline integer representation to a float.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  private static float UnpackInlineInteger(ushort value)
  {
    const ushort ValueSignMask = 0b0000_1000_0000_0000;
    const ushort ValueMagnitudeMask = 0b0000_0111_1111_1111;
    bool isNegative = (value & ValueSignMask) != 0;
    int magnitude = value & ValueMagnitudeMask;
    return magnitude * (isNegative ? -1 : 1);
  }

  /// <summary>
  /// Bit-casts a float to uint (equivalent to C++ std::bit_cast).
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  private static uint BitCastToUInt(float value)
  {
    return BitConverter.SingleToUInt32Bits(value);
  }

  /// <summary>
  /// Bit-casts a uint to float (equivalent to C++ std::bit_cast).
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  private static float BitCastToFloat(uint value)
  {
    return BitConverter.UInt32BitsToSingle(value);
  }

  #endregion
}
