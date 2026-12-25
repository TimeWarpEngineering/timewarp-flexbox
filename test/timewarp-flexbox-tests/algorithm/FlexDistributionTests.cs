#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Tests for FlexDistribution
#endregion

namespace TimeWarp.Flexbox.Tests.Algorithm;

using FlexNode = TimeWarp.Flexbox.Node;

public class FlexDistributionTests
{
  public void DistributingFreeSpaceLaysOutTheGrowingChild()
  {
    FlexNode rootNode = new();
    rootNode.Style.FlexDirection = FlexDirection.Row;
    FlexNode childNode = new();
    childNode.Style.FlexGrow = new FloatOptional(1f);
    childNode.Style.FlexBasis = StyleSizeLength.Points(20f);
    rootNode.InsertChild(childNode, 0);

    CalculateLayout.Calculate(rootNode, 120f, 40f, Direction.LTR);

    childNode.Layout.GetDimension(Dimension.Width).ShouldBe(120f);
    childNode.Layout.GetDimension(Dimension.Height).ShouldBe(40f);
  }
}
