#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Original C++ source: yoga/style/StyleSizeLength.h
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
#endregion

#region Design
// - Size-valued counterpart of StyleLength: adds keywords such as max-content, fit-content and stretch.
#endregion

namespace TimeWarp.Flexbox;

public readonly struct StyleSizeLength : IEquatable<StyleSizeLength>
{
  private readonly Unit Unit;

  private StyleSizeLength(FloatOptional floatOptional, Unit unit)
  {
    Value = floatOptional;
    Unit = unit;
  }

  #region Factory Methods

  public static StyleSizeLength Points(float value)
  {
    return Comparison.IsUndefined(value) || Comparison.IsInfinity(value)
        ? Undefined
        : new StyleSizeLength(new FloatOptional(value), Unit.Point);
  }

  public static StyleSizeLength Percent(float value)
  {
    return Comparison.IsUndefined(value) || Comparison.IsInfinity(value)
        ? Undefined
        : new StyleSizeLength(new FloatOptional(value), Unit.Percent);
  }

  [TypeStemIdentifier("Public Yoga API name; renaming it would break consumers")]
  public static StyleSizeLength Auto => new(FloatOptional.Undefined, Unit.Auto);

  [TypeStemIdentifier("Public Yoga API name; renaming it would break consumers")]
  public static StyleSizeLength MaxContent => new(FloatOptional.Undefined, Unit.MaxContent);

  [TypeStemIdentifier("Public Yoga API name; renaming it would break consumers")]
  public static StyleSizeLength FitContent => new(FloatOptional.Undefined, Unit.FitContent);

  [TypeStemIdentifier("Public Yoga API name; renaming it would break consumers")]
  public static StyleSizeLength Stretch => new(FloatOptional.Undefined, Unit.Stretch);

  [TypeStemIdentifier("Public Yoga API name; renaming it would break consumers")]
  public static StyleSizeLength Undefined => new(FloatOptional.Undefined, Unit.Undefined);

  #endregion

  #region Properties

  [TypeStemIdentifier("Public Yoga API name; renaming it would break consumers")]
  public FloatOptional Value { get; }

  public bool IsAuto => Unit == Unit.Auto;

  public bool IsMaxContent => Unit == Unit.MaxContent;

  public bool IsFitContent => Unit == Unit.FitContent;

  public bool IsStretch => Unit == Unit.Stretch;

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

  public static explicit operator YGValue(StyleSizeLength styleSizeLength) => styleSizeLength.ToYGValue();

  #endregion

  #region Equality

  public bool Equals(StyleSizeLength other)
  {
    return Value == other.Value && Unit == other.Unit;
  }

  public bool InexactEquals(StyleSizeLength otherStyleSizeLength)
  {
    return Unit == otherStyleSizeLength.Unit && FloatOptionalExtensions.InexactEquals(Value, otherStyleSizeLength.Value);
  }

  public override bool Equals(object? obj) => obj is StyleSizeLength otherStyleSizeLength && Equals(otherStyleSizeLength);

  public override int GetHashCode() => HashCode.Combine(Value, Unit);

  public static bool operator ==(StyleSizeLength leftStyleSizeLength, StyleSizeLength rightStyleSizeLength) => leftStyleSizeLength.Equals(rightStyleSizeLength);

  public static bool operator !=(StyleSizeLength leftStyleSizeLength, StyleSizeLength rightStyleSizeLength) => !leftStyleSizeLength.Equals(rightStyleSizeLength);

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
      Unit.Point => $"{Value.Unwrap()}pt",
      Unit.Percent => $"{Value.Unwrap()}%",
      _ => $"{Value} ({Unit})"
    };
  }

  #endregion
}

public static class StyleSizeLengthExtensions
{
  public static bool InexactEquals(StyleSizeLength aStyleSizeLength, StyleSizeLength bStyleSizeLength) => aStyleSizeLength.InexactEquals(bStyleSizeLength);
}
