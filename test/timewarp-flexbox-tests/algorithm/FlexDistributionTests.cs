#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Tests for FlexDistribution
#endregion

namespace TimeWarp.Flexbox.Tests.Algorithm;

using FlexNode = TimeWarp.Flexbox.Node;

public class FlexDistributionTests
{
  #region DistributeFreeSpaceFirstPass - Null Argument Handling

  public void DistributeFreeSpaceFirstPassShouldThrowOnNullFlexLine()
  {
    Should.Throw<ArgumentNullException>(() =>
        FlexDistribution.DistributeFreeSpaceFirstPass(
            null!,
            Direction.LTR,
            FlexDirection.Row,
            100f,
            100f,
            100f,
            100f));
  }

  #endregion

  #region DistributeFreeSpaceFirstPass - Basic Functionality

  public void DistributeFreeSpaceFirstPassShouldNotModifyEmptyFlexLine()
  {
    FlexLine flexLine = new()
    {
      FlexLineRunningLayout = new FlexLineRunningLayout
      {
        RemainingFreeSpace = 50f,
        TotalFlexGrowFactors = 0f,
        TotalFlexShrinkScaledFactors = 0f
      }
    };

    FlexDistribution.DistributeFreeSpaceFirstPass(
        flexLine,
        Direction.LTR,
        FlexDirection.Row,
        100f,
        100f,
        100f,
        100f);

    flexLine.FlexLineRunningLayout.RemainingFreeSpace.ShouldBe(50f);
  }

  #endregion

  #region DistributeFreeSpaceSecondPass - Null Argument Handling

  public void DistributeFreeSpaceSecondPassShouldThrowOnNullFlexLine()
  {
    FlexNode node = new();

    Should.Throw<ArgumentNullException>(() =>
        FlexDistribution.DistributeFreeSpaceSecondPass(
            null!,
            node,
            FlexDirection.Row,
            FlexDirection.Column,
            Direction.LTR,
            100f,
            100f,
            100f,
            100f,
            100f,
            100f,
            false,
            SizingMode.StretchFit,
            false,
            new LayoutData(),
            0,
            1));
  }

  public void DistributeFreeSpaceSecondPassShouldThrowOnNullNode()
  {
    FlexLine flexLine = new();

    Should.Throw<ArgumentNullException>(() =>
        FlexDistribution.DistributeFreeSpaceSecondPass(
            flexLine,
            null!,
            FlexDirection.Row,
            FlexDirection.Column,
            Direction.LTR,
            100f,
            100f,
            100f,
            100f,
            100f,
            100f,
            false,
            SizingMode.StretchFit,
            false,
            new LayoutData(),
            0,
            1));
  }

  #endregion

  #region DistributeFreeSpaceSecondPass - Basic Functionality

  public void DistributeFreeSpaceSecondPassShouldReturnZeroDeltaForEmptyFlexLine()
  {
    FlexNode node = new();
    FlexLine flexLine = new();

    float deltaFreeSpace = FlexDistribution.DistributeFreeSpaceSecondPass(
        flexLine,
        node,
        FlexDirection.Row,
        FlexDirection.Column,
        Direction.LTR,
        100f,
        100f,
        100f,
        100f,
        100f,
        100f,
        false,
        SizingMode.StretchFit,
        false,
        new LayoutData(),
        0,
        1);

    deltaFreeSpace.ShouldBe(0f);
  }

  #endregion

  #region ResolveFlexibleLength - Null Argument Handling

  public void ResolveFlexibleLengthShouldThrowOnNullNode()
  {
    FlexLine flexLine = new();

    Should.Throw<ArgumentNullException>(() =>
        FlexDistribution.ResolveFlexibleLength(
            null!,
            flexLine,
            FlexDirection.Row,
            FlexDirection.Column,
            Direction.LTR,
            100f,
            100f,
            100f,
            100f,
            100f,
            100f,
            false,
            SizingMode.StretchFit,
            false,
            new LayoutData(),
            0,
            1));
  }

  public void ResolveFlexibleLengthShouldThrowOnNullFlexLine()
  {
    FlexNode node = new();

    Should.Throw<ArgumentNullException>(() =>
        FlexDistribution.ResolveFlexibleLength(
            node,
            null!,
            FlexDirection.Row,
            FlexDirection.Column,
            Direction.LTR,
            100f,
            100f,
            100f,
            100f,
            100f,
            100f,
            false,
            SizingMode.StretchFit,
            false,
            new LayoutData(),
            0,
            1));
  }

  #endregion

  #region ResolveFlexibleLength - Basic Functionality

  public void ResolveFlexibleLengthShouldNotModifyEmptyFlexLine()
  {
    FlexNode node = new();
    FlexLine flexLine = new()
    {
      FlexLineRunningLayout = new FlexLineRunningLayout
      {
        RemainingFreeSpace = 50f,
        TotalFlexGrowFactors = 0f,
        TotalFlexShrinkScaledFactors = 0f
      }
    };

    FlexDistribution.ResolveFlexibleLength(
        node,
        flexLine,
        FlexDirection.Row,
        FlexDirection.Column,
        Direction.LTR,
        100f,
        100f,
        100f,
        100f,
        100f,
        100f,
        false,
        SizingMode.StretchFit,
        false,
        new LayoutData(),
        0,
        1);

    flexLine.FlexLineRunningLayout.RemainingFreeSpace.ShouldBe(50f);
  }

  #endregion

  #region Direction Tests

  public void DistributeFreeSpaceFirstPassShouldWorkWithRTLDirection()
  {
    FlexLine flexLine = new()
    {
      FlexLineRunningLayout = new FlexLineRunningLayout
      {
        RemainingFreeSpace = 100f,
        TotalFlexGrowFactors = 0f,
        TotalFlexShrinkScaledFactors = 0f
      }
    };

    FlexDistribution.DistributeFreeSpaceFirstPass(
        flexLine,
        Direction.RTL,
        FlexDirection.Row,
        100f,
        100f,
        100f,
        100f);

    flexLine.FlexLineRunningLayout.RemainingFreeSpace.ShouldBe(100f);
  }

  public void DistributeFreeSpaceFirstPassShouldWorkWithColumnDirection()
  {
    FlexLine flexLine = new()
    {
      FlexLineRunningLayout = new FlexLineRunningLayout
      {
        RemainingFreeSpace = 100f,
        TotalFlexGrowFactors = 0f,
        TotalFlexShrinkScaledFactors = 0f
      }
    };

    FlexDistribution.DistributeFreeSpaceFirstPass(
        flexLine,
        Direction.LTR,
        FlexDirection.Column,
        100f,
        100f,
        100f,
        100f);

    flexLine.FlexLineRunningLayout.RemainingFreeSpace.ShouldBe(100f);
  }

  public void DistributeFreeSpaceFirstPassShouldWorkWithColumnReverseDirection()
  {
    FlexLine flexLine = new()
    {
      FlexLineRunningLayout = new FlexLineRunningLayout
      {
        RemainingFreeSpace = 100f,
        TotalFlexGrowFactors = 0f,
        TotalFlexShrinkScaledFactors = 0f
      }
    };

    FlexDistribution.DistributeFreeSpaceFirstPass(
        flexLine,
        Direction.LTR,
        FlexDirection.ColumnReverse,
        100f,
        100f,
        100f,
        100f);

    flexLine.FlexLineRunningLayout.RemainingFreeSpace.ShouldBe(100f);
  }

  #endregion

  #region Negative Free Space (Shrink Case)

  public void DistributeFreeSpaceFirstPassShouldHandleNegativeRemainingFreeSpace()
  {
    FlexLine flexLine = new()
    {
      FlexLineRunningLayout = new FlexLineRunningLayout
      {
        RemainingFreeSpace = -50f,
        TotalFlexGrowFactors = 0f,
        TotalFlexShrinkScaledFactors = 0f
      }
    };

    FlexDistribution.DistributeFreeSpaceFirstPass(
        flexLine,
        Direction.LTR,
        FlexDirection.Row,
        100f,
        100f,
        100f,
        100f);

    flexLine.FlexLineRunningLayout.RemainingFreeSpace.ShouldBe(-50f);
  }

  #endregion

  #region Positive Free Space (Grow Case)

  public void DistributeFreeSpaceFirstPassShouldHandlePositiveRemainingFreeSpace()
  {
    FlexLine flexLine = new()
    {
      FlexLineRunningLayout = new FlexLineRunningLayout
      {
        RemainingFreeSpace = 100f,
        TotalFlexGrowFactors = 0f,
        TotalFlexShrinkScaledFactors = 0f
      }
    };

    FlexDistribution.DistributeFreeSpaceFirstPass(
        flexLine,
        Direction.LTR,
        FlexDirection.Row,
        100f,
        100f,
        100f,
        100f);

    flexLine.FlexLineRunningLayout.RemainingFreeSpace.ShouldBe(100f);
  }

  #endregion

  #region Zero Free Space

  public void DistributeFreeSpaceFirstPassShouldHandleZeroRemainingFreeSpace()
  {
    FlexLine flexLine = new()
    {
      FlexLineRunningLayout = new FlexLineRunningLayout
      {
        RemainingFreeSpace = 0f,
        TotalFlexGrowFactors = 0f,
        TotalFlexShrinkScaledFactors = 0f
      }
    };

    FlexDistribution.DistributeFreeSpaceFirstPass(
        flexLine,
        Direction.LTR,
        FlexDirection.Row,
        100f,
        100f,
        100f,
        100f);

    flexLine.FlexLineRunningLayout.RemainingFreeSpace.ShouldBe(0f);
  }

  #endregion

  #region ResolveFlexibleLength - Orchestration

  public void ResolveFlexibleLengthShouldPreserveOriginalFreeSpaceCalculation()
  {
    FlexNode node = new();
    FlexLine flexLine = new()
    {
      FlexLineRunningLayout = new FlexLineRunningLayout
      {
        RemainingFreeSpace = 100f,
        TotalFlexGrowFactors = 0f,
        TotalFlexShrinkScaledFactors = 0f
      }
    };

    FlexDistribution.ResolveFlexibleLength(
        node,
        flexLine,
        FlexDirection.Row,
        FlexDirection.Column,
        Direction.LTR,
        100f,
        100f,
        100f,
        100f,
        100f,
        100f,
        false,
        SizingMode.StretchFit,
        false,
        new LayoutData(),
        0,
        1);

    flexLine.FlexLineRunningLayout.RemainingFreeSpace.ShouldBe(100f);
  }

  #endregion

  #region SizingMode Tests

  public void DistributeFreeSpaceSecondPassShouldWorkWithFitContentMode()
  {
    FlexNode node = new();
    FlexLine flexLine = new();

    float deltaFreeSpace = FlexDistribution.DistributeFreeSpaceSecondPass(
        flexLine,
        node,
        FlexDirection.Row,
        FlexDirection.Column,
        Direction.LTR,
        100f,
        100f,
        100f,
        100f,
        100f,
        100f,
        false,
        SizingMode.FitContent,
        false,
        new LayoutData(),
        0,
        1);

    deltaFreeSpace.ShouldBe(0f);
  }

  public void DistributeFreeSpaceSecondPassShouldWorkWithMaxContentMode()
  {
    FlexNode node = new();
    FlexLine flexLine = new();

    float deltaFreeSpace = FlexDistribution.DistributeFreeSpaceSecondPass(
        flexLine,
        node,
        FlexDirection.Row,
        FlexDirection.Column,
        Direction.LTR,
        100f,
        100f,
        100f,
        100f,
        100f,
        100f,
        false,
        SizingMode.MaxContent,
        false,
        new LayoutData(),
        0,
        1);

    deltaFreeSpace.ShouldBe(0f);
  }

  #endregion

  #region Overflow Tests

  public void DistributeFreeSpaceSecondPassShouldHandleMainAxisOverflow()
  {
    FlexNode node = new();
    FlexLine flexLine = new();

    float deltaFreeSpace = FlexDistribution.DistributeFreeSpaceSecondPass(
        flexLine,
        node,
        FlexDirection.Row,
        FlexDirection.Column,
        Direction.LTR,
        100f,
        100f,
        100f,
        100f,
        100f,
        100f,
        true,
        SizingMode.StretchFit,
        false,
        new LayoutData(),
        0,
        1);

    deltaFreeSpace.ShouldBe(0f);
  }

  #endregion

  #region Perform Layout Tests

  public void DistributeFreeSpaceSecondPassShouldHandlePerformLayoutTrue()
  {
    FlexNode node = new();
    FlexLine flexLine = new();

    float deltaFreeSpace = FlexDistribution.DistributeFreeSpaceSecondPass(
        flexLine,
        node,
        FlexDirection.Row,
        FlexDirection.Column,
        Direction.LTR,
        100f,
        100f,
        100f,
        100f,
        100f,
        100f,
        false,
        SizingMode.StretchFit,
        true,
        new LayoutData(),
        0,
        1);

    deltaFreeSpace.ShouldBe(0f);
  }

  #endregion
}
