#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Tests for LayoutResults class
#endregion

#region Design
// Different values usually, but not provably always, produce different hash codes.
#endregion

namespace TimeWarp.Flexbox.Tests.Node;

public class LayoutResultsTests
{
  #region Default Values

  public void DefaultValuesShouldBeCorrect()
  {
    LayoutResults layoutResults = new();

    layoutResults.ComputedFlexBasisGeneration.ShouldBe(0u);
    layoutResults.ComputedFlexBasis.IsUndefined.ShouldBeTrue();
    layoutResults.GenerationCount.ShouldBe(0u);
    layoutResults.ConfigVersion.ShouldBe(0u);
    layoutResults.LastOwnerDirection.ShouldBe(Direction.Inherit);
    layoutResults.NextCachedMeasurementsIndex.ShouldBe(0u);

    layoutResults.Direction.ShouldBe(Direction.Inherit);
    layoutResults.HadOverflow.ShouldBeFalse();

    Comparison.IsUndefined(layoutResults.GetDimension(Dimension.Width)).ShouldBeTrue();
    Comparison.IsUndefined(layoutResults.GetDimension(Dimension.Height)).ShouldBeTrue();
    Comparison.IsUndefined(layoutResults.GetMeasuredDimension(Dimension.Width)).ShouldBeTrue();
    Comparison.IsUndefined(layoutResults.GetMeasuredDimension(Dimension.Height)).ShouldBeTrue();
    Comparison.IsUndefined(layoutResults.GetRawDimension(Dimension.Width)).ShouldBeTrue();
    Comparison.IsUndefined(layoutResults.GetRawDimension(Dimension.Height)).ShouldBeTrue();

    layoutResults.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    layoutResults.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    layoutResults.GetPosition(PhysicalEdge.Right).ShouldBe(0f);
    layoutResults.GetPosition(PhysicalEdge.Bottom).ShouldBe(0f);

    layoutResults.GetMargin(PhysicalEdge.Left).ShouldBe(0f);
    layoutResults.GetMargin(PhysicalEdge.Top).ShouldBe(0f);
    layoutResults.GetMargin(PhysicalEdge.Right).ShouldBe(0f);
    layoutResults.GetMargin(PhysicalEdge.Bottom).ShouldBe(0f);

    layoutResults.GetBorder(PhysicalEdge.Left).ShouldBe(0f);
    layoutResults.GetBorder(PhysicalEdge.Top).ShouldBe(0f);
    layoutResults.GetBorder(PhysicalEdge.Right).ShouldBe(0f);
    layoutResults.GetBorder(PhysicalEdge.Bottom).ShouldBe(0f);

    layoutResults.GetPadding(PhysicalEdge.Left).ShouldBe(0f);
    layoutResults.GetPadding(PhysicalEdge.Top).ShouldBe(0f);
    layoutResults.GetPadding(PhysicalEdge.Right).ShouldBe(0f);
    layoutResults.GetPadding(PhysicalEdge.Bottom).ShouldBe(0f);
  }

  #endregion

  #region Cache Field Get/Set

  public void ComputedFlexBasisGenerationShouldGetSet()
  {
    LayoutResults layoutResults = new();

    layoutResults.ComputedFlexBasisGeneration = 42;

    layoutResults.ComputedFlexBasisGeneration.ShouldBe(42u);
  }

  public void ComputedFlexBasisShouldGetSet()
  {
    LayoutResults layoutResults = new();

    layoutResults.ComputedFlexBasis = new FloatOptional(100.5f);

    layoutResults.ComputedFlexBasis.IsDefined.ShouldBeTrue();
    layoutResults.ComputedFlexBasis.Unwrap().ShouldBe(100.5f);
  }

  public void GenerationCountShouldGetSet()
  {
    LayoutResults layoutResults = new();

    layoutResults.GenerationCount = 123;

    layoutResults.GenerationCount.ShouldBe(123u);
  }

  public void ConfigVersionShouldGetSet()
  {
    LayoutResults layoutResults = new();

    layoutResults.ConfigVersion = 456;

    layoutResults.ConfigVersion.ShouldBe(456u);
  }

  public void LastOwnerDirectionShouldGetSet()
  {
    LayoutResults layoutResults = new();

    layoutResults.LastOwnerDirection = Direction.LTR;

    layoutResults.LastOwnerDirection.ShouldBe(Direction.LTR);
  }

  public void NextCachedMeasurementsIndexShouldGetSet()
  {
    LayoutResults layoutResults = new();

    layoutResults.NextCachedMeasurementsIndex = 5;

    layoutResults.NextCachedMeasurementsIndex.ShouldBe(5u);
  }

  public void CachedMeasurementsShouldGetSet()
  {
    LayoutResults layoutResults = new();
    CachedMeasurement cachedMeasurement = new()
    {
      AvailableWidth = 100,
      AvailableHeight = 200,
      WidthSizingMode = SizingMode.StretchFit,
      HeightSizingMode = SizingMode.MaxContent,
      ComputedWidth = 100,
      ComputedHeight = 200
    };

    layoutResults.SetCachedMeasurement(3, cachedMeasurement);

    CachedMeasurement retrievedCachedMeasurement = layoutResults.GetCachedMeasurement(3);
    retrievedCachedMeasurement.AvailableWidth.ShouldBe(100f);
    retrievedCachedMeasurement.AvailableHeight.ShouldBe(200f);
    retrievedCachedMeasurement.WidthSizingMode.ShouldBe(SizingMode.StretchFit);
    retrievedCachedMeasurement.HeightSizingMode.ShouldBe(SizingMode.MaxContent);
    retrievedCachedMeasurement.ComputedWidth.ShouldBe(100f);
    retrievedCachedMeasurement.ComputedHeight.ShouldBe(200f);
  }

  public void CachedLayoutShouldGetSet()
  {
    LayoutResults layoutResults = new();
    CachedMeasurement cachedLayoutCachedMeasurement = new()
    {
      AvailableWidth = 500,
      AvailableHeight = 600,
      ComputedWidth = 500,
      ComputedHeight = 600
    };

    layoutResults.CachedLayoutCachedMeasurement = cachedLayoutCachedMeasurement;

    layoutResults.CachedLayoutCachedMeasurement.AvailableWidth.ShouldBe(500f);
    layoutResults.CachedLayoutCachedMeasurement.AvailableHeight.ShouldBe(600f);
  }

  #endregion

  #region Direction Get/Set

  public void DirectionShouldGetSetViaMethod()
  {
    LayoutResults layoutResults = new();

    layoutResults.SetDirection(Direction.RTL);

    layoutResults.Direction.ShouldBe(Direction.RTL);
  }

  #endregion

  #region HadOverflow Get/Set

  public void HadOverflowShouldGetSetViaMethod()
  {
    LayoutResults layoutResults = new();

    layoutResults.SetHadOverflow(true);

    layoutResults.HadOverflow.ShouldBeTrue();
  }

  #endregion

  #region Dimension Get/Set

  public void DimensionWidthShouldGetSet()
  {
    LayoutResults layoutResults = new();

    layoutResults.SetDimension(Dimension.Width, 200f);

    layoutResults.GetDimension(Dimension.Width).ShouldBe(200f);
  }

  public void DimensionHeightShouldGetSet()
  {
    LayoutResults layoutResults = new();

    layoutResults.SetDimension(Dimension.Height, 300f);

    layoutResults.GetDimension(Dimension.Height).ShouldBe(300f);
  }

  public void MeasuredDimensionWidthShouldGetSet()
  {
    LayoutResults layoutResults = new();

    layoutResults.SetMeasuredDimension(Dimension.Width, 150f);

    layoutResults.GetMeasuredDimension(Dimension.Width).ShouldBe(150f);
  }

  public void MeasuredDimensionHeightShouldGetSet()
  {
    LayoutResults layoutResults = new();

    layoutResults.SetMeasuredDimension(Dimension.Height, 250f);

    layoutResults.GetMeasuredDimension(Dimension.Height).ShouldBe(250f);
  }

  public void RawDimensionWidthShouldGetSet()
  {
    LayoutResults layoutResults = new();

    layoutResults.SetRawDimension(Dimension.Width, 175.5f);

    layoutResults.GetRawDimension(Dimension.Width).ShouldBe(175.5f);
  }

  public void RawDimensionHeightShouldGetSet()
  {
    LayoutResults layoutResults = new();

    layoutResults.SetRawDimension(Dimension.Height, 275.5f);

    layoutResults.GetRawDimension(Dimension.Height).ShouldBe(275.5f);
  }

  #endregion

  #region Position Get/Set

  public void PositionLeftShouldGetSet()
  {
    LayoutResults layoutResults = new();

    layoutResults.SetPosition(PhysicalEdge.Left, 10f);

    layoutResults.GetPosition(PhysicalEdge.Left).ShouldBe(10f);
  }

  public void PositionTopShouldGetSet()
  {
    LayoutResults layoutResults = new();

    layoutResults.SetPosition(PhysicalEdge.Top, 20f);

    layoutResults.GetPosition(PhysicalEdge.Top).ShouldBe(20f);
  }

  public void PositionRightShouldGetSet()
  {
    LayoutResults layoutResults = new();

    layoutResults.SetPosition(PhysicalEdge.Right, 30f);

    layoutResults.GetPosition(PhysicalEdge.Right).ShouldBe(30f);
  }

  public void PositionBottomShouldGetSet()
  {
    LayoutResults layoutResults = new();

    layoutResults.SetPosition(PhysicalEdge.Bottom, 40f);

    layoutResults.GetPosition(PhysicalEdge.Bottom).ShouldBe(40f);
  }

  #endregion

  #region Margin Get/Set

  public void MarginAllEdgesShouldGetSet()
  {
    LayoutResults layoutResults = new();

    layoutResults.SetMargin(PhysicalEdge.Left, 5f);
    layoutResults.SetMargin(PhysicalEdge.Top, 10f);
    layoutResults.SetMargin(PhysicalEdge.Right, 15f);
    layoutResults.SetMargin(PhysicalEdge.Bottom, 20f);

    layoutResults.GetMargin(PhysicalEdge.Left).ShouldBe(5f);
    layoutResults.GetMargin(PhysicalEdge.Top).ShouldBe(10f);
    layoutResults.GetMargin(PhysicalEdge.Right).ShouldBe(15f);
    layoutResults.GetMargin(PhysicalEdge.Bottom).ShouldBe(20f);
  }

  #endregion

  #region Border Get/Set

  public void BorderAllEdgesShouldGetSet()
  {
    LayoutResults layoutResults = new();

    layoutResults.SetBorder(PhysicalEdge.Left, 1f);
    layoutResults.SetBorder(PhysicalEdge.Top, 2f);
    layoutResults.SetBorder(PhysicalEdge.Right, 3f);
    layoutResults.SetBorder(PhysicalEdge.Bottom, 4f);

    layoutResults.GetBorder(PhysicalEdge.Left).ShouldBe(1f);
    layoutResults.GetBorder(PhysicalEdge.Top).ShouldBe(2f);
    layoutResults.GetBorder(PhysicalEdge.Right).ShouldBe(3f);
    layoutResults.GetBorder(PhysicalEdge.Bottom).ShouldBe(4f);
  }

  #endregion

  #region Padding Get/Set

  public void PaddingAllEdgesShouldGetSet()
  {
    LayoutResults layoutResults = new();

    layoutResults.SetPadding(PhysicalEdge.Left, 8f);
    layoutResults.SetPadding(PhysicalEdge.Top, 16f);
    layoutResults.SetPadding(PhysicalEdge.Right, 24f);
    layoutResults.SetPadding(PhysicalEdge.Bottom, 32f);

    layoutResults.GetPadding(PhysicalEdge.Left).ShouldBe(8f);
    layoutResults.GetPadding(PhysicalEdge.Top).ShouldBe(16f);
    layoutResults.GetPadding(PhysicalEdge.Right).ShouldBe(24f);
    layoutResults.GetPadding(PhysicalEdge.Bottom).ShouldBe(32f);
  }

  #endregion

  #region Equality

  public void EqualitySameValuesShouldBeEqual()
  {
    LayoutResults firstLayoutResults = new();
    firstLayoutResults.SetDimension(Dimension.Width, 100f);
    firstLayoutResults.SetDimension(Dimension.Height, 200f);
    firstLayoutResults.SetPosition(PhysicalEdge.Left, 10f);
    firstLayoutResults.SetPosition(PhysicalEdge.Top, 20f);
    firstLayoutResults.SetDirection(Direction.LTR);

    LayoutResults secondLayoutResults = new();
    secondLayoutResults.SetDimension(Dimension.Width, 100f);
    secondLayoutResults.SetDimension(Dimension.Height, 200f);
    secondLayoutResults.SetPosition(PhysicalEdge.Left, 10f);
    secondLayoutResults.SetPosition(PhysicalEdge.Top, 20f);
    secondLayoutResults.SetDirection(Direction.LTR);

    firstLayoutResults.Equals(secondLayoutResults).ShouldBeTrue();
    (firstLayoutResults == secondLayoutResults).ShouldBeTrue();
    (firstLayoutResults != secondLayoutResults).ShouldBeFalse();
  }

  public void EqualityDifferentDimensionsShouldNotBeEqual()
  {
    LayoutResults firstLayoutResults = new();
    firstLayoutResults.SetDimension(Dimension.Width, 100f);

    LayoutResults secondLayoutResults = new();
    secondLayoutResults.SetDimension(Dimension.Width, 150f);

    firstLayoutResults.Equals(secondLayoutResults).ShouldBeFalse();
    (firstLayoutResults == secondLayoutResults).ShouldBeFalse();
    (firstLayoutResults != secondLayoutResults).ShouldBeTrue();
  }

  public void EqualityDifferentDirectionShouldNotBeEqual()
  {
    LayoutResults firstLayoutResults = new();
    firstLayoutResults.SetDirection(Direction.LTR);

    LayoutResults secondLayoutResults = new();
    secondLayoutResults.SetDirection(Direction.RTL);

    firstLayoutResults.Equals(secondLayoutResults).ShouldBeFalse();
  }

  public void EqualityDifferentOverflowShouldNotBeEqual()
  {
    LayoutResults firstLayoutResults = new();
    firstLayoutResults.SetHadOverflow(false);

    LayoutResults secondLayoutResults = new();
    secondLayoutResults.SetHadOverflow(true);

    firstLayoutResults.Equals(secondLayoutResults).ShouldBeFalse();
  }

  public void EqualityNullShouldNotBeEqual()
  {
    LayoutResults layoutResults = new();
    LayoutResults? nullLayoutResults = GetNullLayout();

    layoutResults.Equals(nullLayoutResults).ShouldBeFalse();
    (layoutResults == nullLayoutResults).ShouldBeFalse();
    (nullLayoutResults == layoutResults).ShouldBeFalse();
  }

  public void EqualitySameReferenceShouldBeEqual()
  {
    LayoutResults layoutResults = new();

    layoutResults.Equals(layoutResults).ShouldBeTrue();
#pragma warning disable CS1718
    (layoutResults == layoutResults).ShouldBeTrue();
#pragma warning restore CS1718
  }

  public void EqualityBothNullShouldBeEqual()
  {
    LayoutResults? firstLayoutResults = GetNullLayout();
    LayoutResults? secondLayoutResults = GetNullLayout();

    (firstLayoutResults == secondLayoutResults).ShouldBeTrue();
  }

  private static LayoutResults? GetNullLayout() => null;

  public void EqualityInexactFloatsShouldBeEqual()
  {
    LayoutResults firstLayoutResults = new();
    firstLayoutResults.SetDimension(Dimension.Width, 100.00001f);

    LayoutResults secondLayoutResults = new();
    secondLayoutResults.SetDimension(Dimension.Width, 100.00002f);

    firstLayoutResults.Equals(secondLayoutResults).ShouldBeTrue();
  }

  public void EqualityMeasuredDimensionsUndefinedShouldBeEqual()
  {
    LayoutResults firstLayoutResults = new();
    LayoutResults secondLayoutResults = new();

    firstLayoutResults.Equals(secondLayoutResults).ShouldBeTrue();
  }

  public void EqualityMeasuredDimensionsDifferentShouldNotBeEqual()
  {
    LayoutResults firstLayoutResults = new();
    firstLayoutResults.SetMeasuredDimension(Dimension.Width, 100f);

    LayoutResults secondLayoutResults = new();
    secondLayoutResults.SetMeasuredDimension(Dimension.Width, 200f);

    firstLayoutResults.Equals(secondLayoutResults).ShouldBeFalse();
  }

  public void EqualityOneUndefinedMeasuredDimensionShouldNotBeEqual()
  {
    LayoutResults firstLayoutResults = new();
    firstLayoutResults.SetMeasuredDimension(Dimension.Width, 100f);

    LayoutResults secondLayoutResults = new();

    firstLayoutResults.Equals(secondLayoutResults).ShouldBeFalse();
  }

  #endregion

  #region HashCode

  public void HashCodeSameValuesShouldBeSame()
  {
    LayoutResults firstLayoutResults = new();
    firstLayoutResults.SetDimension(Dimension.Width, 100f);
    firstLayoutResults.SetDirection(Direction.LTR);

    LayoutResults secondLayoutResults = new();
    secondLayoutResults.SetDimension(Dimension.Width, 100f);
    secondLayoutResults.SetDirection(Direction.LTR);

    firstLayoutResults.GetHashCode().ShouldBe(secondLayoutResults.GetHashCode());
  }

  public void HashCodeDifferentValuesShouldGenerallyBeDifferent()
  {
    LayoutResults firstLayoutResults = new();
    firstLayoutResults.SetDimension(Dimension.Width, 100f);

    LayoutResults secondLayoutResults = new();
    secondLayoutResults.SetDimension(Dimension.Width, 200f);

    firstLayoutResults.GetHashCode().ShouldNotBe(secondLayoutResults.GetHashCode());
  }

  #endregion

  #region MaxCachedMeasurements Constant

  public void MaxCachedMeasurementsShouldBe8()
  {
    LayoutResults.MaxCachedMeasurements.ShouldBe(8);
  }

  #endregion
}
