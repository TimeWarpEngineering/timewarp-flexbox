#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Tests for StyleLength and StyleSizeLength types.
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
#endregion

namespace TimeWarp.Flexbox.Tests.Style;

public class StyleLengthTests
{
  public void DefaultLengthsEqualUndefined()
  {
    default(StyleLength).ShouldBe(StyleLength.Undefined);
    default(StyleLength).GetHashCode().ShouldBe(StyleLength.Undefined.GetHashCode());
    default(StyleLength).Value.IsUndefined.ShouldBeTrue();
    default(StyleSizeLength).ShouldBe(StyleSizeLength.Undefined);
    default(StyleSizeLength).GetHashCode().ShouldBe(StyleSizeLength.Undefined.GetHashCode());
    default(StyleSizeLength).InexactEquals(StyleSizeLength.Undefined).ShouldBeTrue();
    default(StyleSizeLength).Value.IsUndefined.ShouldBeTrue();
  }

  public void LengthFormattingIsInvariant()
  {
    System.Globalization.CultureInfo originalCultureInfo = System.Globalization.CultureInfo.CurrentCulture;
    try
    {
      System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.GetCultureInfo("de-DE");
      StyleLength.Points(1.5f).ToString().ShouldBe("1.5pt");
      StyleLength.Percent(1.5f).ToString().ShouldBe("1.5%");
      StyleSizeLength.Points(1.5f).ToString().ShouldBe("1.5pt");
      StyleSizeLength.Percent(1.5f).ToString().ShouldBe("1.5%");
    }
    finally
    {
      System.Globalization.CultureInfo.CurrentCulture = originalCultureInfo;
    }
  }

  #region Factory Methods

  public void PointsCreatesPointValue()
  {
    StyleLength styleLength = StyleLength.Points(100f);
    styleLength.IsPoints.ShouldBeTrue();
    styleLength.Value.Unwrap().ShouldBe(100f);
  }

  public void PointsWithNaNReturnsUndefined()
  {
    StyleLength styleLength = StyleLength.Points(float.NaN);
    styleLength.IsUndefined.ShouldBeTrue();
  }

  public void PointsWithInfinityReturnsUndefined()
  {
    StyleLength styleLength = StyleLength.Points(float.PositiveInfinity);
    styleLength.IsUndefined.ShouldBeTrue();
  }

  public void PercentCreatesPercentValue()
  {
    StyleLength styleLength = StyleLength.Percent(50f);
    styleLength.IsPercent.ShouldBeTrue();
    styleLength.Value.Unwrap().ShouldBe(50f);
  }

  public void PercentWithNaNReturnsUndefined()
  {
    StyleLength styleLength = StyleLength.Percent(float.NaN);
    styleLength.IsUndefined.ShouldBeTrue();
  }

  public void AutoCreatesAutoValue()
  {
    StyleLength styleLength = StyleLength.Auto;
    styleLength.IsAuto.ShouldBeTrue();
  }

  public void UndefinedCreatesUndefinedValue()
  {
    StyleLength styleLength = StyleLength.Undefined;
    styleLength.IsUndefined.ShouldBeTrue();
  }

  #endregion

  #region Properties

  public void IsDefinedReturnsTrueForDefinedValues()
  {
    StyleLength.Points(10f).IsDefined.ShouldBeTrue();
    StyleLength.Percent(50f).IsDefined.ShouldBeTrue();
    StyleLength.Auto.IsDefined.ShouldBeTrue();
  }

  public void IsDefinedReturnsFalseForUndefined()
  {
    StyleLength.Undefined.IsDefined.ShouldBeFalse();
  }

  #endregion

  #region Resolve

  public void ResolvePointsReturnsValue()
  {
    StyleLength styleLength = StyleLength.Points(100f);
    FloatOptional floatOptional = styleLength.Resolve(200f);
    floatOptional.Unwrap().ShouldBe(100f);
  }

  public void ResolvePercentReturnsCalculatedValue()
  {
    StyleLength styleLength = StyleLength.Percent(50f);
    FloatOptional floatOptional = styleLength.Resolve(200f);
    floatOptional.Unwrap().ShouldBe(100f);
  }

  public void ResolveAutoReturnsUndefined()
  {
    StyleLength styleLength = StyleLength.Auto;
    FloatOptional floatOptional = styleLength.Resolve(200f);
    floatOptional.IsUndefined.ShouldBeTrue();
  }

  public void ResolveUndefinedReturnsUndefined()
  {
    StyleLength styleLength = StyleLength.Undefined;
    FloatOptional floatOptional = styleLength.Resolve(200f);
    floatOptional.IsUndefined.ShouldBeTrue();
  }

  #endregion

  #region Equality

  public void EqualPointValuesAreEqual()
  {
    StyleLength aStyleLength = StyleLength.Points(100f);
    StyleLength bStyleLength = StyleLength.Points(100f);
    (aStyleLength == bStyleLength).ShouldBeTrue();
  }

  public void DifferentPointValuesAreNotEqual()
  {
    StyleLength aStyleLength = StyleLength.Points(100f);
    StyleLength bStyleLength = StyleLength.Points(200f);
    (aStyleLength != bStyleLength).ShouldBeTrue();
  }

  public void SameValueDifferentUnitsAreNotEqual()
  {
    StyleLength aStyleLength = StyleLength.Points(100f);
    StyleLength bStyleLength = StyleLength.Percent(100f);
    (aStyleLength != bStyleLength).ShouldBeTrue();
  }
  #endregion

  #region ToString

  public void ToStringPointsReturnsCorrectFormat()
  {
    StyleLength.Points(100f).ToString().ShouldBe("100pt");
  }

  public void ToStringPercentReturnsCorrectFormat()
  {
    StyleLength.Percent(50f).ToString().ShouldBe("50%");
  }

  public void ToStringAutoReturnsAuto()
  {
    StyleLength.Auto.ToString().ShouldBe("auto");
  }

  public void ToStringUndefinedReturnsUndefined()
  {
    StyleLength.Undefined.ToString().ShouldBe("undefined");
  }

  #endregion
}

public class StyleSizeLengthTests
{
  #region Factory Methods

  public void PointsCreatesPointValue()
  {
    StyleSizeLength styleSizeLength = StyleSizeLength.Points(100f);
    styleSizeLength.IsPoints.ShouldBeTrue();
    styleSizeLength.Value.Unwrap().ShouldBe(100f);
  }

  public void PointsWithNaNReturnsUndefined()
  {
    StyleSizeLength styleSizeLength = StyleSizeLength.Points(float.NaN);
    styleSizeLength.IsUndefined.ShouldBeTrue();
  }

  public void PercentCreatesPercentValue()
  {
    StyleSizeLength styleSizeLength = StyleSizeLength.Percent(50f);
    styleSizeLength.IsPercent.ShouldBeTrue();
    styleSizeLength.Value.Unwrap().ShouldBe(50f);
  }

  public void AutoCreatesAutoValue()
  {
    StyleSizeLength styleSizeLength = StyleSizeLength.Auto;
    styleSizeLength.IsAuto.ShouldBeTrue();
  }

  public void UndefinedCreatesUndefinedValue()
  {
    StyleSizeLength styleSizeLength = StyleSizeLength.Undefined;
    styleSizeLength.IsUndefined.ShouldBeTrue();
  }

  #endregion

  #region Resolve

  public void ResolvePointsReturnsValue()
  {
    StyleSizeLength styleSizeLength = StyleSizeLength.Points(100f);
    FloatOptional floatOptional = styleSizeLength.Resolve(200f);
    floatOptional.Unwrap().ShouldBe(100f);
  }

  public void ResolvePercentReturnsCalculatedValue()
  {
    StyleSizeLength styleSizeLength = StyleSizeLength.Percent(25f);
    FloatOptional floatOptional = styleSizeLength.Resolve(400f);
    floatOptional.Unwrap().ShouldBe(100f);
  }

  #endregion

  #region Equality

  public void EqualPointValuesAreEqual()
  {
    StyleSizeLength aStyleSizeLength = StyleSizeLength.Points(100f);
    StyleSizeLength bStyleSizeLength = StyleSizeLength.Points(100f);
    (aStyleSizeLength == bStyleSizeLength).ShouldBeTrue();
  }

  public void InexactEqualsWithinTolerance()
  {
    StyleSizeLength aStyleSizeLength = StyleSizeLength.Points(100f);
    StyleSizeLength bStyleSizeLength = StyleSizeLength.Points(100.00005f);
    aStyleSizeLength.InexactEquals(bStyleSizeLength).ShouldBeTrue();
  }

  #endregion
}
