#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Original C++ source: yoga/style/StyleValuePool.h
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
#endregion

#region Design
// - Values pack inline as integers when they fit in 11 bits of magnitude (MaxInlineAbsValue = 2047); otherwise they go to the buffer.
// - Setting an already-indexed handle replaces its slot in the buffer instead of allocating a new one.
// - Keyword values are stored directly in the handle.
#endregion

namespace TimeWarp.Flexbox;

internal sealed class StyleValuePool
{
  private readonly SmallValueBuffer<BufferSize4> SmallValueBuffer = new();

  private const ushort MaxInlineAbsValue = (1 << 11) - 1;

  #region Store Methods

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
      ushort newIndex = SmallValueBuffer.Replace(styleValueHandle.Value, BitCastToUInt(value));
      styleValueHandle.SetValue(newIndex);
    }
    else if (IsIntegerPackable(value))
    {
      styleValueHandle.SetValue(PackInlineInteger(value));
    }
    else
    {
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
      ushort newIndex = SmallValueBuffer.Replace(styleValueHandle.Value, (uint)handleKeyword);
      styleValueHandle.SetValue(newIndex);
    }
    else
    {
      styleValueHandle.SetValue((ushort)handleKeyword);
    }
  }

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  private static bool IsIntegerPackable(float f)
  {
    int i = (int)f;
    return i == f && i >= -MaxInlineAbsValue && i <= MaxInlineAbsValue;
  }

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  private static ushort PackInlineInteger(float value)
  {
    ushort isNegative = value < 0 ? (ushort)1 : (ushort)0;
    int magnitude = (int)value * (isNegative != 0 ? -1 : 1);
    return (ushort)((isNegative << 11) | magnitude);
  }

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  private static float UnpackInlineInteger(ushort value)
  {
    const ushort ValueSignMask = 0b0000_1000_0000_0000;
    const ushort ValueMagnitudeMask = 0b0000_0111_1111_1111;
    bool isNegative = (value & ValueSignMask) != 0;
    int magnitude = value & ValueMagnitudeMask;
    return magnitude * (isNegative ? -1 : 1);
  }

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  private static uint BitCastToUInt(float value)
  {
    return BitConverter.SingleToUInt32Bits(value);
  }

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  private static float BitCastToFloat(uint value)
  {
    return BitConverter.UInt32BitsToSingle(value);
  }

  #endregion
}
