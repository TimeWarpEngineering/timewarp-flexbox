#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Tests for FlexLine and FlexLineRunningLayout
#endregion

namespace TimeWarp.Flexbox.Tests.Algorithm;

/// <summary>
/// Tests for FlexLine and FlexLineRunningLayout.
/// </summary>
public class FlexLineTests
{
  #region FlexLineRunningLayout - Equality

  public void FlexLineRunningLayoutShouldBeEqualWhenAllValuesMatch()
  {
    // Arrange
    FlexLineRunningLayout firstFlexLineRunningLayout = new()
    {
      TotalFlexGrowFactors = 2.0f,
      TotalFlexShrinkScaledFactors = 1.5f,
      RemainingFreeSpace = 100f,
      MainDim = 200f,
      CrossDim = 50f
    };

    FlexLineRunningLayout secondFlexLineRunningLayout = new()
    {
      TotalFlexGrowFactors = 2.0f,
      TotalFlexShrinkScaledFactors = 1.5f,
      RemainingFreeSpace = 100f,
      MainDim = 200f,
      CrossDim = 50f
    };

    // Act & Assert
    (firstFlexLineRunningLayout == secondFlexLineRunningLayout).ShouldBeTrue();
    firstFlexLineRunningLayout.Equals(secondFlexLineRunningLayout).ShouldBeTrue();
  }

  public void FlexLineRunningLayoutShouldNotBeEqualWhenTotalFlexGrowFactorsDiffers()
  {
    // Arrange
    FlexLineRunningLayout firstFlexLineRunningLayout = new() { TotalFlexGrowFactors = 1.0f };
    FlexLineRunningLayout secondFlexLineRunningLayout = new() { TotalFlexGrowFactors = 2.0f };

    // Act & Assert
    (firstFlexLineRunningLayout != secondFlexLineRunningLayout).ShouldBeTrue();
  }

  public void FlexLineRunningLayoutShouldNotBeEqualWhenTotalFlexShrinkScaledFactorsDiffers()
  {
    // Arrange
    FlexLineRunningLayout firstFlexLineRunningLayout = new() { TotalFlexShrinkScaledFactors = 1.0f };
    FlexLineRunningLayout secondFlexLineRunningLayout = new() { TotalFlexShrinkScaledFactors = 2.0f };

    // Act & Assert
    (firstFlexLineRunningLayout != secondFlexLineRunningLayout).ShouldBeTrue();
  }

  public void FlexLineRunningLayoutShouldNotBeEqualWhenRemainingFreeSpaceDiffers()
  {
    // Arrange
    FlexLineRunningLayout firstFlexLineRunningLayout = new() { RemainingFreeSpace = 50f };
    FlexLineRunningLayout secondFlexLineRunningLayout = new() { RemainingFreeSpace = 100f };

    // Act & Assert
    (firstFlexLineRunningLayout != secondFlexLineRunningLayout).ShouldBeTrue();
  }

  public void FlexLineRunningLayoutShouldNotBeEqualWhenMainDimDiffers()
  {
    // Arrange
    FlexLineRunningLayout firstFlexLineRunningLayout = new() { MainDim = 100f };
    FlexLineRunningLayout secondFlexLineRunningLayout = new() { MainDim = 200f };

    // Act & Assert
    (firstFlexLineRunningLayout != secondFlexLineRunningLayout).ShouldBeTrue();
  }

  public void FlexLineRunningLayoutShouldNotBeEqualWhenCrossDimDiffers()
  {
    // Arrange
    FlexLineRunningLayout firstFlexLineRunningLayout = new() { CrossDim = 30f };
    FlexLineRunningLayout secondFlexLineRunningLayout = new() { CrossDim = 60f };

    // Act & Assert
    (firstFlexLineRunningLayout != secondFlexLineRunningLayout).ShouldBeTrue();
  }

  #endregion

  #region FlexLineRunningLayout - GetHashCode

  public void FlexLineRunningLayoutShouldHaveSameHashCodeWhenEqual()
  {
    // Arrange
    FlexLineRunningLayout firstFlexLineRunningLayout = new()
    {
      TotalFlexGrowFactors = 2.0f,
      TotalFlexShrinkScaledFactors = 1.5f,
      RemainingFreeSpace = 100f,
      MainDim = 200f,
      CrossDim = 50f
    };

    FlexLineRunningLayout secondFlexLineRunningLayout = new()
    {
      TotalFlexGrowFactors = 2.0f,
      TotalFlexShrinkScaledFactors = 1.5f,
      RemainingFreeSpace = 100f,
      MainDim = 200f,
      CrossDim = 50f
    };

    // Act & Assert
    firstFlexLineRunningLayout.GetHashCode().ShouldBe(secondFlexLineRunningLayout.GetHashCode());
  }

  public void FlexLineRunningLayoutShouldHaveDifferentHashCodeWhenDifferent()
  {
    // Arrange
    FlexLineRunningLayout firstFlexLineRunningLayout = new() { TotalFlexGrowFactors = 1.0f };
    FlexLineRunningLayout secondFlexLineRunningLayout = new() { TotalFlexGrowFactors = 2.0f };

    // Act & Assert - Hash codes may collide but usually differ
    // This test documents the behavior, not a strict requirement
    (firstFlexLineRunningLayout.GetHashCode() != secondFlexLineRunningLayout.GetHashCode()).ShouldBeTrue();
  }

  #endregion

  #region FlexLineRunningLayout - Default Values

  public void FlexLineRunningLayoutShouldHaveZeroDefaultValues()
  {
    // Arrange & Act
    FlexLineRunningLayout flexLineRunningLayout = new();

    // Assert
    flexLineRunningLayout.TotalFlexGrowFactors.ShouldBe(0f);
    flexLineRunningLayout.TotalFlexShrinkScaledFactors.ShouldBe(0f);
    flexLineRunningLayout.RemainingFreeSpace.ShouldBe(0f);
    flexLineRunningLayout.MainDim.ShouldBe(0f);
    flexLineRunningLayout.CrossDim.ShouldBe(0f);
  }

  #endregion

  #region FlexLine - Default State

  public void FlexLineShouldHaveEmptyItemsInFlowByDefault()
  {
    // Arrange & Act
    FlexLine flexLine = new();

    // Assert
    flexLine.ItemsInFlowReadOnlyCollection.Count.ShouldBe(0);
  }

  public void FlexLineShouldHaveZeroSizeConsumedByDefault()
  {
    // Arrange & Act
    FlexLine flexLine = new();

    // Assert
    flexLine.SizeConsumed.ShouldBe(0f);
  }

  public void FlexLineShouldHaveZeroAutoMarginsByDefault()
  {
    // Arrange & Act
    FlexLine flexLine = new();

    // Assert
    flexLine.NumberOfAutoMargins.ShouldBe(0);
  }

  public void FlexLineShouldHaveDefaultRunningLayout()
  {
    // Arrange & Act
    FlexLine flexLine = new();

    // Assert
    flexLine.FlexLineRunningLayout.TotalFlexGrowFactors.ShouldBe(0f);
    flexLine.FlexLineRunningLayout.TotalFlexShrinkScaledFactors.ShouldBe(0f);
    flexLine.FlexLineRunningLayout.RemainingFreeSpace.ShouldBe(0f);
    flexLine.FlexLineRunningLayout.MainDim.ShouldBe(0f);
    flexLine.FlexLineRunningLayout.CrossDim.ShouldBe(0f);
  }

  #endregion

  #region FlexLine - Layout Can Be Modified

  public void FlexLineLayoutCanBeModified()
  {
    // Arrange
    FlexLine flexLine = new();

    // Act
    flexLine.FlexLineRunningLayout = new FlexLineRunningLayout
    {
      TotalFlexGrowFactors = 3.0f,
      RemainingFreeSpace = 50f,
      MainDim = 150f,
      CrossDim = 75f
    };

    // Assert
    flexLine.FlexLineRunningLayout.TotalFlexGrowFactors.ShouldBe(3.0f);
    flexLine.FlexLineRunningLayout.RemainingFreeSpace.ShouldBe(50f);
    flexLine.FlexLineRunningLayout.MainDim.ShouldBe(150f);
    flexLine.FlexLineRunningLayout.CrossDim.ShouldBe(75f);
  }

  #endregion

  #region FlexLineRunningLayout - Object Equals

  public void FlexLineRunningLayoutObjectEqualsShouldReturnTrueForEqualLayouts()
  {
    // Arrange
    FlexLineRunningLayout firstFlexLineRunningLayout = new() { MainDim = 100f };
    object layout2 = new FlexLineRunningLayout { MainDim = 100f };

    // Act & Assert
    firstFlexLineRunningLayout.Equals(layout2).ShouldBeTrue();
  }

  public void FlexLineRunningLayoutObjectEqualsShouldReturnFalseForNull()
  {
    // Arrange
    FlexLineRunningLayout flexLineRunningLayout = new() { MainDim = 100f };

    // Act & Assert
    flexLineRunningLayout.Equals(null).ShouldBeFalse();
  }

  public void FlexLineRunningLayoutObjectEqualsShouldReturnFalseForDifferentType()
  {
    // Arrange
    FlexLineRunningLayout flexLineRunningLayout = new() { MainDim = 100f };
    object other = "not a layout";

    // Act & Assert
    flexLineRunningLayout.Equals(other).ShouldBeFalse();
  }

  #endregion
}
