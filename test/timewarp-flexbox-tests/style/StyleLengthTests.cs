#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Tests for StyleLength and StyleSizeLength types.
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
#endregion

namespace TimeWarp.Flexbox.Tests.Style;

/// <summary>
/// Tests for StyleLength.
/// </summary>
public class StyleLengthTests
{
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
    floatOptional.Unwrap().ShouldBe(100f); // 50% of 200 = 100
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

  public void InexactEqualsWithinTolerance()
  {
    StyleLength aStyleLength = StyleLength.Points(100f);
    StyleLength bStyleLength = StyleLength.Points(100.00005f);
    aStyleLength.InexactEquals(bStyleLength).ShouldBeTrue();
  }

  public void InexactEqualsOutsideTolerance()
  {
    StyleLength aStyleLength = StyleLength.Points(100f);
    StyleLength bStyleLength = StyleLength.Points(100.001f);
    aStyleLength.InexactEquals(bStyleLength).ShouldBeFalse();
  }

  #endregion

  #region Conversion

  public void ToYGValueConvertsCorrectly()
  {
    StyleLength styleLength = StyleLength.Points(100f);
    YGValue ygValue = styleLength.ToYGValue();
    ygValue.Value.ShouldBe(100f);
    ygValue.Unit.ShouldBe(Unit.Point);
  }

  public void ExplicitCastToYGValueWorks()
  {
    StyleLength styleLength = StyleLength.Percent(50f);
    YGValue ygValue = (YGValue)styleLength;
    ygValue.Value.ShouldBe(50f);
    ygValue.Unit.ShouldBe(Unit.Percent);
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

/// <summary>
/// Tests for StyleSizeLength.
/// </summary>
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

  public void MaxContentCreatesMaxContentValue()
  {
    StyleSizeLength styleSizeLength = StyleSizeLength.MaxContent;
    styleSizeLength.IsMaxContent.ShouldBeTrue();
  }

  public void FitContentCreatesFitContentValue()
  {
    StyleSizeLength styleSizeLength = StyleSizeLength.FitContent;
    styleSizeLength.IsFitContent.ShouldBeTrue();
  }

  public void StretchCreatesStretchValue()
  {
    StyleSizeLength styleSizeLength = StyleSizeLength.Stretch;
    styleSizeLength.IsStretch.ShouldBeTrue();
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
    floatOptional.Unwrap().ShouldBe(100f); // 25% of 400 = 100
  }

  public void ResolveMaxContentReturnsUndefined()
  {
    StyleSizeLength styleSizeLength = StyleSizeLength.MaxContent;
    FloatOptional floatOptional = styleSizeLength.Resolve(200f);
    floatOptional.IsUndefined.ShouldBeTrue();
  }

  public void ResolveFitContentReturnsUndefined()
  {
    StyleSizeLength styleSizeLength = StyleSizeLength.FitContent;
    FloatOptional floatOptional = styleSizeLength.Resolve(200f);
    floatOptional.IsUndefined.ShouldBeTrue();
  }

  public void ResolveStretchReturnsUndefined()
  {
    StyleSizeLength styleSizeLength = StyleSizeLength.Stretch;
    FloatOptional floatOptional = styleSizeLength.Resolve(200f);
    floatOptional.IsUndefined.ShouldBeTrue();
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

  #region ToString

  public void ToStringMaxContentReturnsCorrectFormat()
  {
    StyleSizeLength.MaxContent.ToString().ShouldBe("max-content");
  }

  public void ToStringFitContentReturnsCorrectFormat()
  {
    StyleSizeLength.FitContent.ToString().ShouldBe("fit-content");
  }

  public void ToStringStretchReturnsCorrectFormat()
  {
    StyleSizeLength.Stretch.ToString().ShouldBe("stretch");
  }

  #endregion
}
