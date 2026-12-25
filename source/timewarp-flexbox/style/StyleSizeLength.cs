#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Original C++ source: yoga/style/StyleSizeLength.h
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
#endregion

#region Design
// - Unlike Yoga, this port omits MaxContent, FitContent and Stretch as size values because
//   flex layout does not implement their sizing behavior. Generated tests use Auto for them.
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
  public static StyleSizeLength Undefined => new(FloatOptional.Undefined, Unit.Undefined);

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
      Unit.Undefined or Unit.Auto => FloatOptional.Undefined,
      _ => FloatOptional.Undefined
    };
  }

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
      Unit.Point => $"{Value.Unwrap()}pt",
      Unit.Percent => $"{Value.Unwrap()}%",
      _ => $"{Value} ({Unit})"
    };
  }

  #endregion
}
