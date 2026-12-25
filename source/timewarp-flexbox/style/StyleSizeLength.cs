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
  private readonly StyleLength StyleLength;

  private StyleSizeLength(StyleLength styleLength)
  {
    StyleLength = styleLength;
  }

  public static StyleSizeLength Points(float value) => new(StyleLength.Points(value));

  public static StyleSizeLength Percent(float value) => new(StyleLength.Percent(value));

  [TypeStemIdentifier("Public Yoga API name; renaming it would break consumers")]
  public static StyleSizeLength Auto => new(StyleLength.Auto);

  [TypeStemIdentifier("Public Yoga API name; renaming it would break consumers")]
  public static StyleSizeLength Undefined => default;

  [TypeStemIdentifier("Public Yoga API name; renaming it would break consumers")]
  public FloatOptional Value => StyleLength.Value;

  public bool IsAuto => StyleLength.IsAuto;

  public bool IsUndefined => StyleLength.IsUndefined;

  public bool IsDefined => StyleLength.IsDefined;

  public bool IsPoints => StyleLength.IsPoints;

  public bool IsPercent => StyleLength.IsPercent;

  public FloatOptional Resolve(float referenceLength) => StyleLength.Resolve(referenceLength);

  public bool Equals(StyleSizeLength other) => StyleLength.Equals(other.StyleLength);

  public bool InexactEquals(StyleSizeLength otherStyleSizeLength) => StyleLength.InexactEquals(otherStyleSizeLength.StyleLength);

  public override bool Equals(object? obj) => obj is StyleSizeLength otherStyleSizeLength && Equals(otherStyleSizeLength);

  public override int GetHashCode() => StyleLength.GetHashCode();

  public static bool operator ==(StyleSizeLength leftStyleSizeLength, StyleSizeLength rightStyleSizeLength) => leftStyleSizeLength.Equals(rightStyleSizeLength);

  public static bool operator !=(StyleSizeLength leftStyleSizeLength, StyleSizeLength rightStyleSizeLength) => !leftStyleSizeLength.Equals(rightStyleSizeLength);

  public override string ToString() => StyleLength.ToString();
}
