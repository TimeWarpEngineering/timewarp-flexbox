#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Original C++ source: yoga/style/StyleLength.h
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
#endregion

#region Design
// - Models a CSS value: undefined, a keyword (auto), or a length-percentage (length or percentage of a reference length).
//   See https://www.w3.org/TR/css-values-4/#lengths, #percentage-value and #mixed-percentages.
// - The constructor is private to prevent invalid unit/value combinations; use the factory methods.
// - Points and Percent return Undefined for NaN or infinite input.
#endregion

namespace TimeWarp.Flexbox;

public readonly struct StyleLength : IEquatable<StyleLength>
{
  private readonly Unit Unit;

  private StyleLength(FloatOptional floatOptional, Unit unit)
  {
    Value = floatOptional;
    Unit = unit;
  }

  #region Factory Methods

  public static StyleLength Points(float value)
  {
    return Comparison.IsUndefined(value) || Comparison.IsInfinity(value)
        ? Undefined
        : new StyleLength(new FloatOptional(value), Unit.Point);
  }

  public static StyleLength Percent(float value)
  {
    return Comparison.IsUndefined(value) || Comparison.IsInfinity(value)
        ? Undefined
        : new StyleLength(new FloatOptional(value), Unit.Percent);
  }

  [TypeStemIdentifier("Public Yoga API name; renaming it would break consumers")]
  public static StyleLength Auto => new(FloatOptional.Undefined, Unit.Auto);

  [TypeStemIdentifier("Public Yoga API name; renaming it would break consumers")]
  public static StyleLength Undefined => new(FloatOptional.Undefined, Unit.Undefined);

  #endregion

  #region Properties

  [TypeStemIdentifier("Public Yoga API name; renaming it would break consumers")]
  public FloatOptional Value { get; }

  public bool IsAuto => Unit == Unit.Auto;

  public bool IsUndefined => Unit == Unit.Undefined;

  public bool IsDefined => !IsUndefined;

  public bool IsPoints => Unit == Unit.Point;

  public bool IsPercent => Unit == Unit.Percent;

  #endregion

  #region Methods

  public FloatOptional Resolve(float referenceLength)
  {
    return Unit switch
    {
      Unit.Point => Value,
      Unit.Percent => new FloatOptional(Value.Unwrap() * referenceLength * 0.01f),
      Unit.Undefined or Unit.Auto or Unit.MaxContent or Unit.FitContent or Unit.Stretch => FloatOptional.Undefined,
      _ => FloatOptional.Undefined
    };
  }

  public YGValue ToYGValue() => new(Value.Unwrap(), Unit);

  public static explicit operator YGValue(StyleLength styleLength) => styleLength.ToYGValue();

  #endregion

  #region Equality

  public bool Equals(StyleLength other)
  {
    return Value == other.Value && Unit == other.Unit;
  }

  public bool InexactEquals(StyleLength otherStyleLength)
  {
    return Unit == otherStyleLength.Unit && FloatOptionalExtensions.InexactEquals(Value, otherStyleLength.Value);
  }

  public override bool Equals(object? obj) => obj is StyleLength otherStyleLength && Equals(otherStyleLength);

  public override int GetHashCode() => HashCode.Combine(Value, Unit);

  public static bool operator ==(StyleLength leftStyleLength, StyleLength rightStyleLength) => leftStyleLength.Equals(rightStyleLength);

  public static bool operator !=(StyleLength leftStyleLength, StyleLength rightStyleLength) => !leftStyleLength.Equals(rightStyleLength);

  #endregion

  #region String Representation

  public override string ToString()
  {
    return Unit switch
    {
      Unit.Undefined => "undefined",
      Unit.Auto => "auto",
      Unit.Point => $"{Value.Unwrap()}pt",
      Unit.Percent => $"{Value.Unwrap()}%",
      Unit.MaxContent or Unit.FitContent or Unit.Stretch => $"{Value} ({Unit})",
      _ => $"{Value} ({Unit})"
    };
  }

  #endregion
}

public static class StyleLengthExtensions
{
  public static bool InexactEquals(StyleLength aStyleLength, StyleLength bStyleLength) => aStyleLength.InexactEquals(bStyleLength);
}
