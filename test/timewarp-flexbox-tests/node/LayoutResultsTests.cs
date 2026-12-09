#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Tests for LayoutResults class
#endregion

namespace TimeWarp.Flexbox.Tests.Node;

/// <summary>
/// Tests for LayoutResults class.
/// </summary>
public class LayoutResultsTests
{
  #region Default Values

  public void DefaultValuesShouldBeCorrect()
  {
    // Arrange & Act
    LayoutResults layoutResults = new();

    // Assert - Cache fields
    layoutResults.ComputedFlexBasisGeneration.ShouldBe(0u);
    layoutResults.ComputedFlexBasis.IsUndefined.ShouldBeTrue();
    layoutResults.GenerationCount.ShouldBe(0u);
    layoutResults.ConfigVersion.ShouldBe(0u);
    layoutResults.LastOwnerDirection.ShouldBe(Direction.Inherit);
    layoutResults.NextCachedMeasurementsIndex.ShouldBe(0u);

    // Assert - Direction and overflow
    layoutResults.Direction.ShouldBe(Direction.Inherit);
    layoutResults.HadOverflow.ShouldBeFalse();

    // Assert - Dimensions should be NaN (undefined)
    Comparison.IsUndefined(layoutResults.GetDimension(Dimension.Width)).ShouldBeTrue();
    Comparison.IsUndefined(layoutResults.GetDimension(Dimension.Height)).ShouldBeTrue();
    Comparison.IsUndefined(layoutResults.GetMeasuredDimension(Dimension.Width)).ShouldBeTrue();
    Comparison.IsUndefined(layoutResults.GetMeasuredDimension(Dimension.Height)).ShouldBeTrue();
    Comparison.IsUndefined(layoutResults.GetRawDimension(Dimension.Width)).ShouldBeTrue();
    Comparison.IsUndefined(layoutResults.GetRawDimension(Dimension.Height)).ShouldBeTrue();

    // Assert - Position, margin, border, padding should be 0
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
    // Arrange
    LayoutResults layoutResults = new();

    // Act
    layoutResults.ComputedFlexBasisGeneration = 42;

    // Assert
    layoutResults.ComputedFlexBasisGeneration.ShouldBe(42u);
  }

  public void ComputedFlexBasisShouldGetSet()
  {
    // Arrange
    LayoutResults layoutResults = new();

    // Act
    layoutResults.ComputedFlexBasis = new FloatOptional(100.5f);

    // Assert
    layoutResults.ComputedFlexBasis.IsDefined.ShouldBeTrue();
    layoutResults.ComputedFlexBasis.Unwrap().ShouldBe(100.5f);
  }

  public void GenerationCountShouldGetSet()
  {
    // Arrange
    LayoutResults layoutResults = new();

    // Act
    layoutResults.GenerationCount = 123;

    // Assert
    layoutResults.GenerationCount.ShouldBe(123u);
  }

  public void ConfigVersionShouldGetSet()
  {
    // Arrange
    LayoutResults layoutResults = new();

    // Act
    layoutResults.ConfigVersion = 456;

    // Assert
    layoutResults.ConfigVersion.ShouldBe(456u);
  }

  public void LastOwnerDirectionShouldGetSet()
  {
    // Arrange
    LayoutResults layoutResults = new();

    // Act
    layoutResults.LastOwnerDirection = Direction.LTR;

    // Assert
    layoutResults.LastOwnerDirection.ShouldBe(Direction.LTR);
  }

  public void NextCachedMeasurementsIndexShouldGetSet()
  {
    // Arrange
    LayoutResults layoutResults = new();

    // Act
    layoutResults.NextCachedMeasurementsIndex = 5;

    // Assert
    layoutResults.NextCachedMeasurementsIndex.ShouldBe(5u);
  }

  public void CachedMeasurementsShouldGetSet()
  {
    // Arrange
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

    // Act
    layoutResults.SetCachedMeasurement(3, cachedMeasurement);

    // Assert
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
    // Arrange
    LayoutResults layoutResults = new();
    CachedMeasurement cachedLayoutCachedMeasurement = new()
    {
      AvailableWidth = 500,
      AvailableHeight = 600,
      ComputedWidth = 500,
      ComputedHeight = 600
    };

    // Act
    layoutResults.CachedLayoutCachedMeasurement = cachedLayoutCachedMeasurement;

    // Assert
    layoutResults.CachedLayoutCachedMeasurement.AvailableWidth.ShouldBe(500f);
    layoutResults.CachedLayoutCachedMeasurement.AvailableHeight.ShouldBe(600f);
  }

  #endregion

  #region Direction Get/Set

  public void DirectionShouldGetSetViaMethod()
  {
    // Arrange
    LayoutResults layoutResults = new();

    // Act
    layoutResults.SetDirection(Direction.RTL);

    // Assert
    layoutResults.Direction.ShouldBe(Direction.RTL);
  }

  #endregion

  #region HadOverflow Get/Set

  public void HadOverflowShouldGetSetViaMethod()
  {
    // Arrange
    LayoutResults layoutResults = new();

    // Act
    layoutResults.SetHadOverflow(true);

    // Assert
    layoutResults.HadOverflow.ShouldBeTrue();
  }

  #endregion

  #region Dimension Get/Set

  public void DimensionWidthShouldGetSet()
  {
    // Arrange
    LayoutResults layoutResults = new();

    // Act
    layoutResults.SetDimension(Dimension.Width, 200f);

    // Assert
    layoutResults.GetDimension(Dimension.Width).ShouldBe(200f);
  }

  public void DimensionHeightShouldGetSet()
  {
    // Arrange
    LayoutResults layoutResults = new();

    // Act
    layoutResults.SetDimension(Dimension.Height, 300f);

    // Assert
    layoutResults.GetDimension(Dimension.Height).ShouldBe(300f);
  }

  public void MeasuredDimensionWidthShouldGetSet()
  {
    // Arrange
    LayoutResults layoutResults = new();

    // Act
    layoutResults.SetMeasuredDimension(Dimension.Width, 150f);

    // Assert
    layoutResults.GetMeasuredDimension(Dimension.Width).ShouldBe(150f);
  }

  public void MeasuredDimensionHeightShouldGetSet()
  {
    // Arrange
    LayoutResults layoutResults = new();

    // Act
    layoutResults.SetMeasuredDimension(Dimension.Height, 250f);

    // Assert
    layoutResults.GetMeasuredDimension(Dimension.Height).ShouldBe(250f);
  }

  public void RawDimensionWidthShouldGetSet()
  {
    // Arrange
    LayoutResults layoutResults = new();

    // Act
    layoutResults.SetRawDimension(Dimension.Width, 175.5f);

    // Assert
    layoutResults.GetRawDimension(Dimension.Width).ShouldBe(175.5f);
  }

  public void RawDimensionHeightShouldGetSet()
  {
    // Arrange
    LayoutResults layoutResults = new();

    // Act
    layoutResults.SetRawDimension(Dimension.Height, 275.5f);

    // Assert
    layoutResults.GetRawDimension(Dimension.Height).ShouldBe(275.5f);
  }

  #endregion

  #region Position Get/Set

  public void PositionLeftShouldGetSet()
  {
    // Arrange
    LayoutResults layoutResults = new();

    // Act
    layoutResults.SetPosition(PhysicalEdge.Left, 10f);

    // Assert
    layoutResults.GetPosition(PhysicalEdge.Left).ShouldBe(10f);
  }

  public void PositionTopShouldGetSet()
  {
    // Arrange
    LayoutResults layoutResults = new();

    // Act
    layoutResults.SetPosition(PhysicalEdge.Top, 20f);

    // Assert
    layoutResults.GetPosition(PhysicalEdge.Top).ShouldBe(20f);
  }

  public void PositionRightShouldGetSet()
  {
    // Arrange
    LayoutResults layoutResults = new();

    // Act
    layoutResults.SetPosition(PhysicalEdge.Right, 30f);

    // Assert
    layoutResults.GetPosition(PhysicalEdge.Right).ShouldBe(30f);
  }

  public void PositionBottomShouldGetSet()
  {
    // Arrange
    LayoutResults layoutResults = new();

    // Act
    layoutResults.SetPosition(PhysicalEdge.Bottom, 40f);

    // Assert
    layoutResults.GetPosition(PhysicalEdge.Bottom).ShouldBe(40f);
  }

  #endregion

  #region Margin Get/Set

  public void MarginAllEdgesShouldGetSet()
  {
    // Arrange
    LayoutResults layoutResults = new();

    // Act
    layoutResults.SetMargin(PhysicalEdge.Left, 5f);
    layoutResults.SetMargin(PhysicalEdge.Top, 10f);
    layoutResults.SetMargin(PhysicalEdge.Right, 15f);
    layoutResults.SetMargin(PhysicalEdge.Bottom, 20f);

    // Assert
    layoutResults.GetMargin(PhysicalEdge.Left).ShouldBe(5f);
    layoutResults.GetMargin(PhysicalEdge.Top).ShouldBe(10f);
    layoutResults.GetMargin(PhysicalEdge.Right).ShouldBe(15f);
    layoutResults.GetMargin(PhysicalEdge.Bottom).ShouldBe(20f);
  }

  #endregion

  #region Border Get/Set

  public void BorderAllEdgesShouldGetSet()
  {
    // Arrange
    LayoutResults layoutResults = new();

    // Act
    layoutResults.SetBorder(PhysicalEdge.Left, 1f);
    layoutResults.SetBorder(PhysicalEdge.Top, 2f);
    layoutResults.SetBorder(PhysicalEdge.Right, 3f);
    layoutResults.SetBorder(PhysicalEdge.Bottom, 4f);

    // Assert
    layoutResults.GetBorder(PhysicalEdge.Left).ShouldBe(1f);
    layoutResults.GetBorder(PhysicalEdge.Top).ShouldBe(2f);
    layoutResults.GetBorder(PhysicalEdge.Right).ShouldBe(3f);
    layoutResults.GetBorder(PhysicalEdge.Bottom).ShouldBe(4f);
  }

  #endregion

  #region Padding Get/Set

  public void PaddingAllEdgesShouldGetSet()
  {
    // Arrange
    LayoutResults layoutResults = new();

    // Act
    layoutResults.SetPadding(PhysicalEdge.Left, 8f);
    layoutResults.SetPadding(PhysicalEdge.Top, 16f);
    layoutResults.SetPadding(PhysicalEdge.Right, 24f);
    layoutResults.SetPadding(PhysicalEdge.Bottom, 32f);

    // Assert
    layoutResults.GetPadding(PhysicalEdge.Left).ShouldBe(8f);
    layoutResults.GetPadding(PhysicalEdge.Top).ShouldBe(16f);
    layoutResults.GetPadding(PhysicalEdge.Right).ShouldBe(24f);
    layoutResults.GetPadding(PhysicalEdge.Bottom).ShouldBe(32f);
  }

  #endregion

  #region Equality

  public void EqualitySameValuesShouldBeEqual()
  {
    // Arrange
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

    // Assert
    firstLayoutResults.Equals(secondLayoutResults).ShouldBeTrue();
    (firstLayoutResults == secondLayoutResults).ShouldBeTrue();
    (firstLayoutResults != secondLayoutResults).ShouldBeFalse();
  }

  public void EqualityDifferentDimensionsShouldNotBeEqual()
  {
    // Arrange
    LayoutResults firstLayoutResults = new();
    firstLayoutResults.SetDimension(Dimension.Width, 100f);

    LayoutResults secondLayoutResults = new();
    secondLayoutResults.SetDimension(Dimension.Width, 150f);

    // Assert
    firstLayoutResults.Equals(secondLayoutResults).ShouldBeFalse();
    (firstLayoutResults == secondLayoutResults).ShouldBeFalse();
    (firstLayoutResults != secondLayoutResults).ShouldBeTrue();
  }

  public void EqualityDifferentDirectionShouldNotBeEqual()
  {
    // Arrange
    LayoutResults firstLayoutResults = new();
    firstLayoutResults.SetDirection(Direction.LTR);

    LayoutResults secondLayoutResults = new();
    secondLayoutResults.SetDirection(Direction.RTL);

    // Assert
    firstLayoutResults.Equals(secondLayoutResults).ShouldBeFalse();
  }

  public void EqualityDifferentOverflowShouldNotBeEqual()
  {
    // Arrange
    LayoutResults firstLayoutResults = new();
    firstLayoutResults.SetHadOverflow(false);

    LayoutResults secondLayoutResults = new();
    secondLayoutResults.SetHadOverflow(true);

    // Assert
    firstLayoutResults.Equals(secondLayoutResults).ShouldBeFalse();
  }

  public void EqualityNullShouldNotBeEqual()
  {
    // Arrange
    LayoutResults layoutResults = new();
    LayoutResults? nullLayoutResults = GetNullLayout();

    // Assert
    layoutResults.Equals(nullLayoutResults).ShouldBeFalse();
    (layoutResults == nullLayoutResults).ShouldBeFalse();
    (nullLayoutResults == layoutResults).ShouldBeFalse();
  }

  public void EqualitySameReferenceShouldBeEqual()
  {
    // Arrange
    LayoutResults layoutResults = new();

    // Assert
    layoutResults.Equals(layoutResults).ShouldBeTrue();
#pragma warning disable CS1718 // Comparison made to same variable
    (layoutResults == layoutResults).ShouldBeTrue();
#pragma warning restore CS1718
  }

  public void EqualityBothNullShouldBeEqual()
  {
    // Arrange
    LayoutResults? firstLayoutResults = GetNullLayout();
    LayoutResults? secondLayoutResults = GetNullLayout();

    // Assert
    (firstLayoutResults == secondLayoutResults).ShouldBeTrue();
  }

  // Helper to avoid dead code analysis warnings
  private static LayoutResults? GetNullLayout() => null;

  public void EqualityInexactFloatsShouldBeEqual()
  {
    // Arrange - Values within tolerance (0.0001f)
    LayoutResults firstLayoutResults = new();
    firstLayoutResults.SetDimension(Dimension.Width, 100.00001f);

    LayoutResults secondLayoutResults = new();
    secondLayoutResults.SetDimension(Dimension.Width, 100.00002f);

    // Assert - Should be equal due to inexact comparison
    firstLayoutResults.Equals(secondLayoutResults).ShouldBeTrue();
  }

  public void EqualityMeasuredDimensionsUndefinedShouldBeEqual()
  {
    // Arrange - Both have undefined measured dimensions (default)
    LayoutResults firstLayoutResults = new();
    LayoutResults secondLayoutResults = new();

    // Assert
    firstLayoutResults.Equals(secondLayoutResults).ShouldBeTrue();
  }

  public void EqualityMeasuredDimensionsDifferentShouldNotBeEqual()
  {
    // Arrange
    LayoutResults firstLayoutResults = new();
    firstLayoutResults.SetMeasuredDimension(Dimension.Width, 100f);

    LayoutResults secondLayoutResults = new();
    secondLayoutResults.SetMeasuredDimension(Dimension.Width, 200f);

    // Assert
    firstLayoutResults.Equals(secondLayoutResults).ShouldBeFalse();
  }

  public void EqualityOneUndefinedMeasuredDimensionShouldNotBeEqual()
  {
    // Arrange
    LayoutResults firstLayoutResults = new();
    firstLayoutResults.SetMeasuredDimension(Dimension.Width, 100f);

    LayoutResults secondLayoutResults = new();
    // layout2 measured dimension is undefined (NaN by default)

    // Assert
    firstLayoutResults.Equals(secondLayoutResults).ShouldBeFalse();
  }

  #endregion

  #region HashCode

  public void HashCodeSameValuesShouldBeSame()
  {
    // Arrange
    LayoutResults firstLayoutResults = new();
    firstLayoutResults.SetDimension(Dimension.Width, 100f);
    firstLayoutResults.SetDirection(Direction.LTR);

    LayoutResults secondLayoutResults = new();
    secondLayoutResults.SetDimension(Dimension.Width, 100f);
    secondLayoutResults.SetDirection(Direction.LTR);

    // Assert
    firstLayoutResults.GetHashCode().ShouldBe(secondLayoutResults.GetHashCode());
  }

  public void HashCodeDifferentValuesShouldGenerallyBeDifferent()
  {
    // Arrange
    LayoutResults firstLayoutResults = new();
    firstLayoutResults.SetDimension(Dimension.Width, 100f);

    LayoutResults secondLayoutResults = new();
    secondLayoutResults.SetDimension(Dimension.Width, 200f);

    // Assert - Different values should generally produce different hash codes
    // Note: This is not guaranteed but is highly likely for different numeric values
    firstLayoutResults.GetHashCode().ShouldNotBe(secondLayoutResults.GetHashCode());
  }

  #endregion

  #region MaxCachedMeasurements Constant

  public void MaxCachedMeasurementsShouldBe8()
  {
    // Assert
    LayoutResults.MaxCachedMeasurements.ShouldBe(8);
  }

  #endregion
}
