#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Hand-ported from yoga/tests/FlexGapTest.cpp
#endregion

namespace TimeWarp.Flexbox.Tests.Algorithm;

using FlexConfig = TimeWarp.Flexbox.Config;
using FlexNode = TimeWarp.Flexbox.Node;

/// <summary>
/// Hand-written flex gap tests, ported from FlexGapTest.cpp.
/// </summary>
public class FlexGapTests
{
  public void gap_negative_value()
  {
    FlexConfig config = new();

    FlexNode rootNode = new(config);
    rootNode.Style.FlexDirection = FlexDirection.Row;
    rootNode.Style.SetGap(Gutter.All, StyleLength.Points(-20f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(200f));

    FlexNode rootChild0Node = new(config);
    rootChild0Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(20f));
    rootNode.InsertChild(rootChild0Node, 0);

    FlexNode rootChild1Node = new(config);
    rootChild1Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(20f));
    rootNode.InsertChild(rootChild1Node, 1);

    FlexNode rootChild2Node = new(config);
    rootChild2Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(20f));
    rootNode.InsertChild(rootChild2Node, 2);

    FlexNode rootChild3Node = new(config);
    rootChild3Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(20f));
    rootNode.InsertChild(rootChild3Node, 3);
    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootNode.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootNode.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootNode.Layout.GetDimension(Dimension.Width).ShouldBe(80f);
    rootNode.Layout.GetDimension(Dimension.Height).ShouldBe(200f);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(20f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(200f);

    rootChild1Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(20f);
    rootChild1Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootChild1Node.Layout.GetDimension(Dimension.Width).ShouldBe(20f);
    rootChild1Node.Layout.GetDimension(Dimension.Height).ShouldBe(200f);

    rootChild2Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(40f);
    rootChild2Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootChild2Node.Layout.GetDimension(Dimension.Width).ShouldBe(20f);
    rootChild2Node.Layout.GetDimension(Dimension.Height).ShouldBe(200f);

    rootChild3Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(60f);
    rootChild3Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootChild3Node.Layout.GetDimension(Dimension.Width).ShouldBe(20f);
    rootChild3Node.Layout.GetDimension(Dimension.Height).ShouldBe(200f);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.RTL);

    rootNode.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootNode.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootNode.Layout.GetDimension(Dimension.Width).ShouldBe(80f);
    rootNode.Layout.GetDimension(Dimension.Height).ShouldBe(200f);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(60f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(20f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(200f);

    rootChild1Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(40f);
    rootChild1Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootChild1Node.Layout.GetDimension(Dimension.Width).ShouldBe(20f);
    rootChild1Node.Layout.GetDimension(Dimension.Height).ShouldBe(200f);

    rootChild2Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(20f);
    rootChild2Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootChild2Node.Layout.GetDimension(Dimension.Width).ShouldBe(20f);
    rootChild2Node.Layout.GetDimension(Dimension.Height).ShouldBe(200f);

    rootChild3Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild3Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootChild3Node.Layout.GetDimension(Dimension.Width).ShouldBe(20f);
    rootChild3Node.Layout.GetDimension(Dimension.Height).ShouldBe(200f);
  }
}
