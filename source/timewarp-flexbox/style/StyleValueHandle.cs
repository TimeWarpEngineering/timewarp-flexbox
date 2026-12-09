#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Original C++ source: yoga/style/StyleValueHandle.h
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
#endregion

#region Design
// - Packed into a ushort: low 3 bits are the type, bit 3 marks an indexed (pooled) value, the upper 12 bits hold an inline value.
#endregion

namespace TimeWarp.Flexbox;

internal struct StyleValueHandle : IEquatable<StyleValueHandle>
{
  private const ushort HandleTypeMask = 0b0000_0000_0000_0111;
  private const ushort HandleIndexedMask = 0b0000_0000_0000_1000;
  private const ushort HandleValueMask = 0b1111_1111_1111_0000;

  private ushort Repr;

  internal enum HandleType : byte
  {
    Undefined = 0,
    Point = 1,
    Percent = 2,
    Number = 3,
    Auto = 4,
    Keyword = 5
  }

  internal enum HandleKeyword : byte
  {
    MaxContent = 0,
    FitContent = 1,
    Stretch = 2
  }

  #region Factory Methods

  public static StyleValueHandle AutoStyleValueHandle
  {
    get
    {
      StyleValueHandle styleValueHandle = new();
      styleValueHandle.SetType(HandleType.Auto);
      return styleValueHandle;
    }
  }

  public static StyleValueHandle UndefinedStyleValueHandle => new();

  #endregion

  #region Properties

  public readonly bool IsUndefined => StoredHandleType == HandleType.Undefined;

  public readonly bool IsDefined => !IsUndefined;

  public readonly bool IsAuto => StoredHandleType == HandleType.Auto;

  internal readonly bool IsValueIndexed => (Repr & HandleIndexedMask) != 0;

  internal readonly HandleType StoredHandleType => (HandleType)(Repr & HandleTypeMask);

  internal readonly ushort Value => (ushort)(Repr >> 4);

  #endregion

  #region Internal Methods

  internal void SetType(HandleType handleType)
  {
    Repr = (ushort)((Repr & ~HandleTypeMask) | (byte)handleType);
  }

  internal void SetValue(ushort value)
  {
    Repr = (ushort)((Repr & ~HandleValueMask) | (value << 4));
  }

  internal void SetValueIsIndexed()
  {
    Repr |= HandleIndexedMask;
  }

  internal readonly bool IsKeyword(HandleKeyword handleKeyword)
  {
    return StoredHandleType == HandleType.Keyword && Value == (ushort)handleKeyword;
  }

  #endregion

  #region Equality

  public readonly bool Equals(StyleValueHandle other) => Repr == other.Repr;

  public override readonly bool Equals(object? obj) => obj is StyleValueHandle otherStyleValueHandle && Equals(otherStyleValueHandle);

  public override readonly int GetHashCode() => Repr.GetHashCode();

  public static bool operator ==(StyleValueHandle leftStyleValueHandle, StyleValueHandle rightStyleValueHandle) => leftStyleValueHandle.Equals(rightStyleValueHandle);

  public static bool operator !=(StyleValueHandle leftStyleValueHandle, StyleValueHandle rightStyleValueHandle) => !leftStyleValueHandle.Equals(rightStyleValueHandle);

  #endregion
}
