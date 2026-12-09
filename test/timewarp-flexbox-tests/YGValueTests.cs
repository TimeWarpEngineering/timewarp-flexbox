#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Original C++ test: tests/YGValueTest.cpp
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
#endregion

#region Design
// Ports YGValueTest.cpp. Undefined and Auto are unit-only types, so they compare equal regardless of the float value and hash equally.
#endregion

namespace TimeWarp.Flexbox.Tests;

public class YGValueTests
{
  public void SupportsEqualitySamePercentValuesAreEqual()
  {
    new YGValue(12.5f, Unit.Percent).ShouldBe(new YGValue(12.5f, Unit.Percent));
  }

  public void SupportsEqualityDifferentPercentValuesAreNotEqual()
  {
    new YGValue(12.5f, Unit.Percent).ShouldNotBe(new YGValue(56.7f, Unit.Percent));
  }

  public void SupportsEqualitySameValueDifferentUnitsAreNotEqual()
  {
    new YGValue(12.5f, Unit.Percent).ShouldNotBe(new YGValue(12.5f, Unit.Point));
  }

  public void SupportsEqualityPercentVsAutoNotEqual()
  {
    new YGValue(12.5f, Unit.Percent).ShouldNotBe(new YGValue(12.5f, Unit.Auto));
  }

  public void SupportsEqualityPercentVsUndefinedNotEqual()
  {
    new YGValue(12.5f, Unit.Percent).ShouldNotBe(new YGValue(12.5f, Unit.Undefined));
  }

  public void SupportsEqualityUndefinedValuesEqualRegardlessOfFloat()
  {
    new YGValue(12.5f, Unit.Undefined).ShouldBe(new YGValue(float.NaN, Unit.Undefined));
  }

  public void SupportsEqualityAutoValuesEqualRegardlessOfFloat()
  {
    new YGValue(0, Unit.Auto).ShouldBe(new YGValue(-1, Unit.Auto));
  }

  #region Additional Tests (beyond C++ test file)

  public void StaticConstantZeroHasCorrectValues()
  {
    YGValue.Zero.Value.ShouldBe(0f);
    YGValue.Zero.Unit.ShouldBe(Unit.Point);
  }

  public void StaticConstantUndefinedHasCorrectValues()
  {
    float.IsNaN(YGValue.Undefined.Value).ShouldBeTrue();
    YGValue.Undefined.Unit.ShouldBe(Unit.Undefined);
  }

  public void StaticConstantAutoHasCorrectValues()
  {
    float.IsNaN(YGValue.Auto.Value).ShouldBeTrue();
    YGValue.Auto.Unit.ShouldBe(Unit.Auto);
  }

  public void FactoryMethodPointCreatesCorrectValue()
  {
    YGValue pointYGValue = YGValue.Point(100f);
    pointYGValue.Value.ShouldBe(100f);
    pointYGValue.Unit.ShouldBe(Unit.Point);
  }

  public void FactoryMethodPercentCreatesCorrectValue()
  {
    YGValue percentYGValue = YGValue.Percent(50f);
    percentYGValue.Value.ShouldBe(50f);
    percentYGValue.Unit.ShouldBe(Unit.Percent);
  }

  public void NegationOperatorNegatesPositiveValue()
  {
    YGValue positiveYGValue = YGValue.Point(10f);
    YGValue negatedYGValue = -positiveYGValue;

    negatedYGValue.Value.ShouldBe(-10f);
    negatedYGValue.Unit.ShouldBe(Unit.Point);
  }

  public void NegationOperatorNegatesNegativeValue()
  {
    YGValue negativeYGValue = YGValue.Percent(-25f);
    YGValue doubleNegatedYGValue = -negativeYGValue;

    doubleNegatedYGValue.Value.ShouldBe(25f);
    doubleNegatedYGValue.Unit.ShouldBe(Unit.Percent);
  }

  public void NegateMethodWorks()
  {
    YGValue ygValue = YGValue.Point(10f);
    YGValue negatedYGValue = ygValue.Negate();

    negatedYGValue.Value.ShouldBe(-10f);
    negatedYGValue.Unit.ShouldBe(Unit.Point);
  }

  public void UnitOnlyTypeFitContentIgnoresValueInEquality()
  {
    new YGValue(0f, Unit.FitContent).ShouldBe(new YGValue(100f, Unit.FitContent));
  }

  public void UnitOnlyTypeMaxContentIgnoresValueInEquality()
  {
    new YGValue(-5f, Unit.MaxContent).ShouldBe(new YGValue(float.PositiveInfinity, Unit.MaxContent));
  }

  public void UnitOnlyTypeStretchIgnoresValueInEquality()
  {
    new YGValue(float.NaN, Unit.Stretch).ShouldBe(new YGValue(42f, Unit.Stretch));
  }

  public void InequalityOperatorDifferentValuesAreNotEqual()
  {
    (YGValue.Point(10f) != YGValue.Point(20f)).ShouldBeTrue();
  }

  public void InequalityOperatorDifferentUnitsAreNotEqual()
  {
    (YGValue.Point(10f) != YGValue.Percent(10f)).ShouldBeTrue();
  }

  public void InequalityOperatorSameAutoValuesAreEqual()
  {
    (YGValue.Auto != YGValue.Auto).ShouldBeFalse();
  }

  public void ToStringUndefinedReturnsUndefined()
  {
    YGValue.Undefined.ToString().ShouldBe("undefined");
  }

  public void ToStringAutoReturnsAuto()
  {
    YGValue.Auto.ToString().ShouldBe("auto");
  }

  public void ToStringPointReturnsValueWithPt()
  {
    YGValue.Point(100f).ToString().ShouldBe("100pt");
  }

  public void ToStringPercentReturnsValueWithPercent()
  {
    YGValue.Percent(50f).ToString().ShouldBe("50%");
  }

  public void ToStringMaxContentReturnsMaxContent()
  {
    new YGValue(0, Unit.MaxContent).ToString().ShouldBe("max-content");
  }

  public void ToStringFitContentReturnsFitContent()
  {
    new YGValue(0, Unit.FitContent).ToString().ShouldBe("fit-content");
  }

  public void ToStringStretchReturnsStretch()
  {
    new YGValue(0, Unit.Stretch).ToString().ShouldBe("stretch");
  }

  public void YGFloatIsUndefinedReturnsTrueForNaN()
  {
    YGValueUtilities.YGFloatIsUndefined(float.NaN).ShouldBeTrue();
  }

  public void YGFloatIsUndefinedReturnsTrueForYGUndefinedConstant()
  {
    YGValueUtilities.YGFloatIsUndefined(YGValueUtilities.YGUndefined).ShouldBeTrue();
  }

  public void YGFloatIsUndefinedReturnsFalseForZero()
  {
    YGValueUtilities.YGFloatIsUndefined(0f).ShouldBeFalse();
  }

  public void YGFloatIsUndefinedReturnsFalseForPositiveValue()
  {
    YGValueUtilities.YGFloatIsUndefined(100f).ShouldBeFalse();
  }

  public void YGFloatIsUndefinedReturnsFalseForPositiveInfinity()
  {
    YGValueUtilities.YGFloatIsUndefined(float.PositiveInfinity).ShouldBeFalse();
  }

  public void YGFloatIsUndefinedReturnsFalseForNegativeInfinity()
  {
    YGValueUtilities.YGFloatIsUndefined(float.NegativeInfinity).ShouldBeFalse();
  }

  public void YGUndefinedConstantIsNaN()
  {
    float.IsNaN(YGValueUtilities.YGUndefined).ShouldBeTrue();
  }

  public void GetHashCodeIsConsistentWithEqualsForPointValues()
  {
    YGValue aYGValue = YGValue.Point(100f);
    YGValue bYGValue = YGValue.Point(100f);
    aYGValue.ShouldBe(bYGValue);
    aYGValue.GetHashCode().ShouldBe(bYGValue.GetHashCode());
  }

  public void GetHashCodeIsConsistentWithEqualsForUnitOnlyTypes()
  {
    YGValue auto1YGValue = new(0, Unit.Auto);
    YGValue auto2YGValue = new(-1, Unit.Auto);
    auto1YGValue.ShouldBe(auto2YGValue);
    auto1YGValue.GetHashCode().ShouldBe(auto2YGValue.GetHashCode());
  }

  #endregion
}
