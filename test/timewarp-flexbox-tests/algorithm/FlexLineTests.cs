#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Tests for FlexLine and FlexLineRunningLayout
#endregion

namespace TimeWarp.Flexbox.Tests.Algorithm;

public class FlexLineTests
{
  #region FlexLineRunningLayout - Equality

  public void FlexLineRunningLayoutShouldBeEqualWhenAllValuesMatch()
  {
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

    (firstFlexLineRunningLayout == secondFlexLineRunningLayout).ShouldBeTrue();
    firstFlexLineRunningLayout.Equals(secondFlexLineRunningLayout).ShouldBeTrue();
  }

  public void FlexLineRunningLayoutShouldNotBeEqualWhenTotalFlexGrowFactorsDiffers()
  {
    FlexLineRunningLayout firstFlexLineRunningLayout = new() { TotalFlexGrowFactors = 1.0f };
    FlexLineRunningLayout secondFlexLineRunningLayout = new() { TotalFlexGrowFactors = 2.0f };

    (firstFlexLineRunningLayout != secondFlexLineRunningLayout).ShouldBeTrue();
  }

  public void FlexLineRunningLayoutShouldNotBeEqualWhenTotalFlexShrinkScaledFactorsDiffers()
  {
    FlexLineRunningLayout firstFlexLineRunningLayout = new() { TotalFlexShrinkScaledFactors = 1.0f };
    FlexLineRunningLayout secondFlexLineRunningLayout = new() { TotalFlexShrinkScaledFactors = 2.0f };

    (firstFlexLineRunningLayout != secondFlexLineRunningLayout).ShouldBeTrue();
  }

  public void FlexLineRunningLayoutShouldNotBeEqualWhenRemainingFreeSpaceDiffers()
  {
    FlexLineRunningLayout firstFlexLineRunningLayout = new() { RemainingFreeSpace = 50f };
    FlexLineRunningLayout secondFlexLineRunningLayout = new() { RemainingFreeSpace = 100f };

    (firstFlexLineRunningLayout != secondFlexLineRunningLayout).ShouldBeTrue();
  }

  public void FlexLineRunningLayoutShouldNotBeEqualWhenMainDimDiffers()
  {
    FlexLineRunningLayout firstFlexLineRunningLayout = new() { MainDim = 100f };
    FlexLineRunningLayout secondFlexLineRunningLayout = new() { MainDim = 200f };

    (firstFlexLineRunningLayout != secondFlexLineRunningLayout).ShouldBeTrue();
  }

  public void FlexLineRunningLayoutShouldNotBeEqualWhenCrossDimDiffers()
  {
    FlexLineRunningLayout firstFlexLineRunningLayout = new() { CrossDim = 30f };
    FlexLineRunningLayout secondFlexLineRunningLayout = new() { CrossDim = 60f };

    (firstFlexLineRunningLayout != secondFlexLineRunningLayout).ShouldBeTrue();
  }

  #endregion

  #region FlexLineRunningLayout - GetHashCode

  public void FlexLineRunningLayoutShouldHaveSameHashCodeWhenEqual()
  {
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

    firstFlexLineRunningLayout.GetHashCode().ShouldBe(secondFlexLineRunningLayout.GetHashCode());
  }

  public void FlexLineRunningLayoutShouldHaveDifferentHashCodeWhenDifferent()
  {
    FlexLineRunningLayout firstFlexLineRunningLayout = new() { TotalFlexGrowFactors = 1.0f };
    FlexLineRunningLayout secondFlexLineRunningLayout = new() { TotalFlexGrowFactors = 2.0f };

    (firstFlexLineRunningLayout.GetHashCode() != secondFlexLineRunningLayout.GetHashCode()).ShouldBeTrue();
  }

  #endregion

  #region FlexLineRunningLayout - Default Values

  public void FlexLineRunningLayoutShouldHaveZeroDefaultValues()
  {
    FlexLineRunningLayout flexLineRunningLayout = new();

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
    FlexLine flexLine = new();

    flexLine.ItemsInFlowReadOnlyCollection.Count.ShouldBe(0);
  }

  public void FlexLineShouldHaveZeroSizeConsumedByDefault()
  {
    FlexLine flexLine = new();

    flexLine.SizeConsumed.ShouldBe(0f);
  }

  public void FlexLineShouldHaveZeroAutoMarginsByDefault()
  {
    FlexLine flexLine = new();

    flexLine.NumberOfAutoMargins.ShouldBe(0);
  }

  public void FlexLineShouldHaveDefaultRunningLayout()
  {
    FlexLine flexLine = new();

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
    FlexLine flexLine = new();

    flexLine.FlexLineRunningLayout = new FlexLineRunningLayout
    {
      TotalFlexGrowFactors = 3.0f,
      RemainingFreeSpace = 50f,
      MainDim = 150f,
      CrossDim = 75f
    };

    flexLine.FlexLineRunningLayout.TotalFlexGrowFactors.ShouldBe(3.0f);
    flexLine.FlexLineRunningLayout.RemainingFreeSpace.ShouldBe(50f);
    flexLine.FlexLineRunningLayout.MainDim.ShouldBe(150f);
    flexLine.FlexLineRunningLayout.CrossDim.ShouldBe(75f);
  }

  #endregion

  #region FlexLineRunningLayout - Object Equals

  public void FlexLineRunningLayoutObjectEqualsShouldReturnTrueForEqualLayouts()
  {
    FlexLineRunningLayout firstFlexLineRunningLayout = new() { MainDim = 100f };
    object layout2 = new FlexLineRunningLayout { MainDim = 100f };

    firstFlexLineRunningLayout.Equals(layout2).ShouldBeTrue();
  }

  public void FlexLineRunningLayoutObjectEqualsShouldReturnFalseForNull()
  {
    FlexLineRunningLayout flexLineRunningLayout = new() { MainDim = 100f };

    flexLineRunningLayout.Equals(null).ShouldBeFalse();
  }

  public void FlexLineRunningLayoutObjectEqualsShouldReturnFalseForDifferentType()
  {
    FlexLineRunningLayout flexLineRunningLayout = new() { MainDim = 100f };
    object other = "not a layout";

    flexLineRunningLayout.Equals(other).ShouldBeFalse();
  }

  #endregion
}
