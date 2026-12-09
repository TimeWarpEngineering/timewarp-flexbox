#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Tests for Cache utilities
#endregion

#region Design
// Cache reuse is checked against the last measurement: a FitContent request reuses a result that already fits the new available size.
// Sizes that differ but round to the same pixel count as equal.
#endregion

namespace TimeWarp.Flexbox.Tests.Algorithm;

using Config = TimeWarp.Flexbox.Config;

public class CacheTests
{
  #region Same Sizing Mode and Size - Can Use Cache

  public void SameWidthAndHeightSpecsShouldUseCachedMeasurement()
  {
    SizingMode widthSizingMode = SizingMode.StretchFit;
    float availableWidth = 100f;
    SizingMode heightSizingMode = SizingMode.StretchFit;
    float availableHeight = 200f;

    SizingMode lastWidthSizingMode = SizingMode.StretchFit;
    float lastAvailableWidth = 100f;
    SizingMode lastHeightSizingMode = SizingMode.StretchFit;
    float lastAvailableHeight = 200f;

    float lastComputedWidth = 100f;
    float lastComputedHeight = 200f;

    bool canUse = Cache.CanUseCachedMeasurement(
        widthSizingMode, availableWidth,
        heightSizingMode, availableHeight,
        lastWidthSizingMode, lastAvailableWidth,
        lastHeightSizingMode, lastAvailableHeight,
        lastComputedWidth, lastComputedHeight,
        marginRow: 0f, marginColumn: 0f,
        config: null);

    canUse.ShouldBeTrue();
  }

  #endregion

  #region Negative Computed Dimensions - Cannot Use Cache

  public void NegativeComputedWidthShouldNotUseCachedMeasurement()
  {
    bool canUse = Cache.CanUseCachedMeasurement(
        SizingMode.StretchFit, 100f,
        SizingMode.StretchFit, 200f,
        SizingMode.StretchFit, 100f,
        SizingMode.StretchFit, 200f,
        lastComputedWidth: -1f,
        lastComputedHeight: 200f,
        marginRow: 0f, marginColumn: 0f,
        config: null);

    canUse.ShouldBeFalse();
  }

  public void NegativeComputedHeightShouldNotUseCachedMeasurement()
  {
    bool canUse = Cache.CanUseCachedMeasurement(
        SizingMode.StretchFit, 100f,
        SizingMode.StretchFit, 200f,
        SizingMode.StretchFit, 100f,
        SizingMode.StretchFit, 200f,
        lastComputedWidth: 100f,
        lastComputedHeight: -1f,
        marginRow: 0f, marginColumn: 0f,
        config: null);

    canUse.ShouldBeFalse();
  }

  #endregion

  #region StretchFit (Exact) Matches Old Computed Size

  public void StretchFitMatchingOldComputedSizeShouldUseCachedMeasurement()
  {
    bool canUse = Cache.CanUseCachedMeasurement(
        SizingMode.StretchFit, 100f,
        SizingMode.StretchFit, 200f,
        SizingMode.MaxContent, float.NaN,
        SizingMode.MaxContent, float.NaN,
        lastComputedWidth: 100f,
        lastComputedHeight: 200f,
        marginRow: 0f, marginColumn: 0f,
        config: null);

    canUse.ShouldBeTrue();
  }

  #endregion

  #region MaxContent to FitContent - Old Still Fits

  public void FitContentWhenOldWasMaxContentAndStillFitsShouldUseCachedMeasurement()
  {
    bool canUse = Cache.CanUseCachedMeasurement(
        SizingMode.FitContent, 150f,
        SizingMode.FitContent, 250f,
        SizingMode.MaxContent, float.NaN,
        SizingMode.MaxContent, float.NaN,
        lastComputedWidth: 100f,
        lastComputedHeight: 200f,
        marginRow: 0f, marginColumn: 0f,
        config: null);

    canUse.ShouldBeTrue();
  }

  public void FitContentWhenOldWasMaxContentButDoesNotFitShouldNotUseCachedMeasurement()
  {
    bool canUse = Cache.CanUseCachedMeasurement(
        SizingMode.FitContent, 50f,
        SizingMode.FitContent, 250f,
        SizingMode.MaxContent, float.NaN,
        SizingMode.FitContent, 250f,
        lastComputedWidth: 100f,
        lastComputedHeight: 200f,
        marginRow: 0f, marginColumn: 0f,
        config: null);

    canUse.ShouldBeFalse();
  }

  #endregion

  #region FitContent Stricter Constraint

  public void FitContentStricterButStillValidShouldUseCachedMeasurement()
  {
    bool canUse = Cache.CanUseCachedMeasurement(
        SizingMode.FitContent, 150f,
        SizingMode.FitContent, 250f,
        SizingMode.FitContent, 200f,
        SizingMode.FitContent, 300f,
        lastComputedWidth: 100f,
        lastComputedHeight: 200f,
        marginRow: 0f, marginColumn: 0f,
        config: null);

    canUse.ShouldBeTrue();
  }

  public void FitContentStricterAndComputedTooLargeShouldNotUseCachedMeasurement()
  {
    bool canUse = Cache.CanUseCachedMeasurement(
        SizingMode.FitContent, 80f,
        SizingMode.FitContent, 250f,
        SizingMode.FitContent, 200f,
        SizingMode.FitContent, 300f,
        lastComputedWidth: 100f,
        lastComputedHeight: 200f,
        marginRow: 0f, marginColumn: 0f,
        config: null);

    canUse.ShouldBeFalse();
  }

  #endregion

  #region Different Sizing Modes - Cannot Use Cache

  public void DifferentWidthModeShouldNotUseCachedMeasurement()
  {
    bool canUse = Cache.CanUseCachedMeasurement(
        SizingMode.MaxContent, 100f,
        SizingMode.StretchFit, 200f,
        SizingMode.StretchFit, 100f,
        SizingMode.StretchFit, 200f,
        lastComputedWidth: 100f,
        lastComputedHeight: 200f,
        marginRow: 0f, marginColumn: 0f,
        config: null);

    canUse.ShouldBeFalse();
  }

  #endregion

  #region Margins Affect Comparison

  public void MarginsShouldAffectSizeComparison()
  {
    bool canUse = Cache.CanUseCachedMeasurement(
        SizingMode.StretchFit, 100f,
        SizingMode.StretchFit, 200f,
        SizingMode.MaxContent, float.NaN,
        SizingMode.MaxContent, float.NaN,
        lastComputedWidth: 90f,
        lastComputedHeight: 190f,
        marginRow: 10f, marginColumn: 10f,
        config: null);

    canUse.ShouldBeTrue();
  }

  #endregion

  #region With Config (Pixel Grid Rounding)

  public void ConfigWithPointScaleFactorShouldUseRoundedComparison()
  {
    Config config = new() { PointScaleFactor = 2.0f };

    bool canUse = Cache.CanUseCachedMeasurement(
        SizingMode.StretchFit, 100.3f,
        SizingMode.StretchFit, 200f,
        SizingMode.StretchFit, 100.4f,
        SizingMode.StretchFit, 200f,
        lastComputedWidth: 100f,
        lastComputedHeight: 200f,
        marginRow: 0f, marginColumn: 0f,
        config: config);

    canUse.ShouldBeTrue();
  }

  public void ConfigWithZeroPointScaleFactorShouldNotUseRounding()
  {
    Config config = new() { PointScaleFactor = 0f };

    bool canUse = Cache.CanUseCachedMeasurement(
        SizingMode.StretchFit, 100f,
        SizingMode.StretchFit, 200f,
        SizingMode.StretchFit, 100f,
        SizingMode.StretchFit, 200f,
        lastComputedWidth: 100f,
        lastComputedHeight: 200f,
        marginRow: 0f, marginColumn: 0f,
        config: config);

    canUse.ShouldBeTrue();
  }

  #endregion

  #region Undefined Values

  public void UndefinedComputedDimensionsShouldBeAllowed()
  {
    bool canUse = Cache.CanUseCachedMeasurement(
        SizingMode.MaxContent, float.NaN,
        SizingMode.MaxContent, float.NaN,
        SizingMode.MaxContent, float.NaN,
        SizingMode.MaxContent, float.NaN,
        lastComputedWidth: float.NaN,
        lastComputedHeight: float.NaN,
        marginRow: 0f, marginColumn: 0f,
        config: null);

    canUse.ShouldBeTrue();
  }

  #endregion
}
