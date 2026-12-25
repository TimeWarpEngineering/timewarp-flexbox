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
}
