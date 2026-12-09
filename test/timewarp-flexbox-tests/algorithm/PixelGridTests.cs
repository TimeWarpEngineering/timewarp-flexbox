#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Tests for PixelGrid utilities
#endregion

namespace TimeWarp.Flexbox.Tests.Algorithm;

public class PixelGridTests
{
  #region RoundValueToPixelGrid - Basic Rounding

  public void RoundValueToPixelGridShouldRoundToNearestPixel()
  {
    double value = 10.4;
    double pointScaleFactor = 1.0;

    float result = PixelGrid.RoundValueToPixelGrid(value, pointScaleFactor, false, false);

    result.ShouldBe(10f);
  }

  public void RoundValueToPixelGridShouldRoundUpWhenFractionIsHalf()
  {
    double value = 10.5;
    double pointScaleFactor = 1.0;

    float result = PixelGrid.RoundValueToPixelGrid(value, pointScaleFactor, false, false);

    result.ShouldBe(11f);
  }

  public void RoundValueToPixelGridShouldRoundUpWhenFractionIsGreaterThanHalf()
  {
    double value = 10.6;
    double pointScaleFactor = 1.0;

    float result = PixelGrid.RoundValueToPixelGrid(value, pointScaleFactor, false, false);

    result.ShouldBe(11f);
  }

  #endregion

  #region RoundValueToPixelGrid - Various Scale Factors

  public void RoundValueToPixelGridShouldWorkWithScaleFactorOf2()
  {
    double value = 10.25;
    double pointScaleFactor = 2.0;

    float result = PixelGrid.RoundValueToPixelGrid(value, pointScaleFactor, false, false);

    result.ShouldBe(10.5f);
  }

  public void RoundValueToPixelGridShouldWorkWithScaleFactorOf3()
  {
    double value = 10.0;
    double pointScaleFactor = 3.0;

    float result = PixelGrid.RoundValueToPixelGrid(value, pointScaleFactor, false, false);

    result.ShouldBe(10f);
  }

  public void RoundValueToPixelGridShouldWorkWithFractionalScaleFactor()
  {
    double value = 10.0;
    double pointScaleFactor = 1.5;

    float result = PixelGrid.RoundValueToPixelGrid(value, pointScaleFactor, false, false);

    result.ShouldBe(10f);
  }

  #endregion

  #region RoundValueToPixelGrid - Force Ceil

  public void RoundValueToPixelGridShouldForceCeilWhenRequested()
  {
    double value = 10.1;
    double pointScaleFactor = 1.0;

    float result = PixelGrid.RoundValueToPixelGrid(value, pointScaleFactor, forceCeil: true, forceFloor: false);

    result.ShouldBe(11f);
  }

  public void RoundValueToPixelGridShouldForceCeilWithScaleFactor()
  {
    double value = 10.1;
    double pointScaleFactor = 2.0;

    float result = PixelGrid.RoundValueToPixelGrid(value, pointScaleFactor, forceCeil: true, forceFloor: false);

    result.ShouldBe(10.5f);
  }

  public void RoundValueToPixelGridShouldNotChangeCeilWhenAlreadyWhole()
  {
    double value = 10.0;
    double pointScaleFactor = 1.0;

    float result = PixelGrid.RoundValueToPixelGrid(value, pointScaleFactor, forceCeil: true, forceFloor: false);

    result.ShouldBe(10f);
  }

  #endregion

  #region RoundValueToPixelGrid - Force Floor

  public void RoundValueToPixelGridShouldForceFloorWhenRequested()
  {
    double value = 10.9;
    double pointScaleFactor = 1.0;

    float result = PixelGrid.RoundValueToPixelGrid(value, pointScaleFactor, forceCeil: false, forceFloor: true);

    result.ShouldBe(10f);
  }

  public void RoundValueToPixelGridShouldForceFloorWithScaleFactor()
  {
    double value = 10.9;
    double pointScaleFactor = 2.0;

    float result = PixelGrid.RoundValueToPixelGrid(value, pointScaleFactor, forceCeil: false, forceFloor: true);

    result.ShouldBe(10.5f);
  }

  public void RoundValueToPixelGridShouldNotChangeFloorWhenAlreadyWhole()
  {
    double value = 10.0;
    double pointScaleFactor = 1.0;

    float result = PixelGrid.RoundValueToPixelGrid(value, pointScaleFactor, forceCeil: false, forceFloor: true);

    result.ShouldBe(10f);
  }

  #endregion

  #region RoundValueToPixelGrid - Negative Values

  public void RoundValueToPixelGridShouldHandleNegativeValuesCorrectly()
  {
    double value = -10.4;
    double pointScaleFactor = 1.0;

    float result = PixelGrid.RoundValueToPixelGrid(value, pointScaleFactor, false, false);

    result.ShouldBe(-10f);
  }

  public void RoundValueToPixelGridShouldHandleNegativeValueWithHalfFraction()
  {
    double value = -10.5;
    double pointScaleFactor = 1.0;

    float result = PixelGrid.RoundValueToPixelGrid(value, pointScaleFactor, false, false);

    result.ShouldBe(-10f);
  }

  public void RoundValueToPixelGridShouldForceCeilOnNegativeValue()
  {
    double value = -10.1;
    double pointScaleFactor = 1.0;

    float result = PixelGrid.RoundValueToPixelGrid(value, pointScaleFactor, forceCeil: true, forceFloor: false);

    result.ShouldBe(-10f);
  }

  public void RoundValueToPixelGridShouldForceFloorOnNegativeValue()
  {
    double value = -10.9;
    double pointScaleFactor = 1.0;

    float result = PixelGrid.RoundValueToPixelGrid(value, pointScaleFactor, forceCeil: false, forceFloor: true);

    result.ShouldBe(-11f);
  }

  #endregion

  #region RoundValueToPixelGrid - NaN Handling

  public void RoundValueToPixelGridShouldReturnNaNForNaNValue()
  {
    double value = double.NaN;
    double pointScaleFactor = 1.0;

    float result = PixelGrid.RoundValueToPixelGrid(value, pointScaleFactor, false, false);

    float.IsNaN(result).ShouldBeTrue();
  }

  public void RoundValueToPixelGridShouldReturnNaNForNaNScaleFactor()
  {
    double value = 10.0;
    double pointScaleFactor = double.NaN;

    float result = PixelGrid.RoundValueToPixelGrid(value, pointScaleFactor, false, false);

    float.IsNaN(result).ShouldBeTrue();
  }

  public void RoundValueToPixelGridShouldReturnNaNForBothNaN()
  {
    double value = double.NaN;
    double pointScaleFactor = double.NaN;

    float result = PixelGrid.RoundValueToPixelGrid(value, pointScaleFactor, false, false);

    float.IsNaN(result).ShouldBeTrue();
  }

  #endregion

  #region RoundValueToPixelGrid - Zero Scale Factor

  public void RoundValueToPixelGridShouldHandleZeroScaleFactor()
  {
    double value = 10.5;
    double pointScaleFactor = 0.0;

    float result = PixelGrid.RoundValueToPixelGrid(value, pointScaleFactor, false, false);

    float.IsNaN(result).ShouldBeTrue();
  }

  #endregion

  #region RoundValueToPixelGrid - Edge Cases

  public void RoundValueToPixelGridShouldHandleZeroValue()
  {
    double value = 0.0;
    double pointScaleFactor = 1.0;

    float result = PixelGrid.RoundValueToPixelGrid(value, pointScaleFactor, false, false);

    result.ShouldBe(0f);
  }

  public void RoundValueToPixelGridShouldHandleVerySmallFraction()
  {
    double value = 10.0001;
    double pointScaleFactor = 1.0;

    float result = PixelGrid.RoundValueToPixelGrid(value, pointScaleFactor, false, false);

    result.ShouldBe(10f);
  }

  public void RoundValueToPixelGridShouldHandleValueVeryCloseToNext()
  {
    double value = 10.9999;
    double pointScaleFactor = 1.0;

    float result = PixelGrid.RoundValueToPixelGrid(value, pointScaleFactor, false, false);

    result.ShouldBe(11f);
  }

  public void RoundValueToPixelGridShouldHandleLargeValue()
  {
    double value = 1000000.5;
    double pointScaleFactor = 1.0;

    float result = PixelGrid.RoundValueToPixelGrid(value, pointScaleFactor, false, false);

    result.ShouldBe(1000001f);
  }

  #endregion
}
