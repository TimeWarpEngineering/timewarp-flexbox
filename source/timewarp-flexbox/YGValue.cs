#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Original C++ source: yoga/YGValue.h, yoga/YGValue.cpp
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
#endregion

#region Design
// - Ports yoga/YGValue.h as a readonly struct.
// - Equality follows C++: unit-only types (Auto, Undefined, FitContent, MaxContent, Stretch) compare equal on unit alone; Point and Percent compare unit and value. GetHashCode hashes the same fields.
// - The float-undefined helper mirrors the C API YGFloatIsUndefined and delegates to Comparison.IsUndefined.
#endregion

namespace TimeWarp.Flexbox;

public readonly struct YGValue : IEquatable<YGValue>
{
  public float Value { get; }

  public Unit Unit { get; }

  public YGValue(float value, Unit unit)
  {
    Value = value;
    Unit = unit;
  }

  #region Static Constants

  [TypeStemIdentifier("Public Yoga API name; renaming it would break consumers")]
  public static YGValue Zero => new(0, Unit.Point);

  [TypeStemIdentifier("Public Yoga API name; renaming it would break consumers")]
  public static YGValue Undefined => new(float.NaN, Unit.Undefined);

  [TypeStemIdentifier("Public Yoga API name; renaming it would break consumers")]
  public static YGValue Auto => new(float.NaN, Unit.Auto);

  #endregion

  #region Factory Methods

  public static YGValue Point(float value) => new(value, Unit.Point);

  public static YGValue Percent(float value) => new(value, Unit.Percent);

  #endregion

  #region Equality

  public bool Equals(YGValue other)
  {
    if (Unit != other.Unit)
    {
      return false;
    }

    return Unit switch
    {
      Unit.Undefined or
      Unit.Auto or
      Unit.FitContent or
      Unit.MaxContent or
      Unit.Stretch => true,
      Unit.Point or
      Unit.Percent => Value == other.Value,
      _ => false
    };
  }

  public override bool Equals(object? obj) => obj is YGValue otherYGValue && Equals(otherYGValue);

  public override int GetHashCode()
  {
    return Unit switch
    {
      Unit.Undefined or
      Unit.Auto or
      Unit.FitContent or
      Unit.MaxContent or
      Unit.Stretch => Unit.GetHashCode(),
      Unit.Point or
      Unit.Percent => HashCode.Combine(Value, Unit),
      _ => HashCode.Combine(Value, Unit)
    };
  }

  public static bool operator ==(YGValue leftYGValue, YGValue rightYGValue) => leftYGValue.Equals(rightYGValue);

  public static bool operator !=(YGValue leftYGValue, YGValue rightYGValue) => !leftYGValue.Equals(rightYGValue);

  #endregion

  #region Operators

  public static YGValue operator -(YGValue ygValue) => ygValue.Negate();

  public YGValue Negate() => new(-Value, Unit);

  #endregion

  #region String Representation

  public override string ToString()
  {
    return Unit switch
    {
      Unit.Undefined => "undefined",
      Unit.Auto => "auto",
      Unit.MaxContent => "max-content",
      Unit.FitContent => "fit-content",
      Unit.Stretch => "stretch",
      Unit.Point => $"{Value}pt",
      Unit.Percent => $"{Value}%",
      _ => $"{Value} ({Unit})"
    };
  }

  #endregion
}

internal static class YGValueUtilities
{
  public const float YGUndefined = float.NaN;

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static bool YGFloatIsUndefined(float value) => Comparison.IsUndefined(value);
}
