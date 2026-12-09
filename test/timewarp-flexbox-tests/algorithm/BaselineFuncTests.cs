#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Hand-ported from yoga/tests/YGBaselineFuncTest.cpp
#endregion

namespace TimeWarp.Flexbox.Tests.Algorithm;

using FlexNode = TimeWarp.Flexbox.Node;

/// <summary>
/// Tests for custom baseline functions, ported from YGBaselineFuncTest.cpp.
/// </summary>
public class BaselineFuncTests
{
  public void align_baseline_customer_func()
  {
    FlexNode rootNode = new();
    rootNode.Style.FlexDirection = FlexDirection.Row;
    rootNode.Style.AlignItems = Align.Baseline;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode rootChild0Node = new();
    rootChild0Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50f));
    rootChild0Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(50f));
    rootNode.InsertChild(rootChild0Node, 0);

    FlexNode rootChild1Node = new();
    rootChild1Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50f));
    rootChild1Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(20f));
    rootNode.InsertChild(rootChild1Node, 1);

    float baselineValue = 10;
    FlexNode rootChild1Child0Node = new();
    rootChild1Child0Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50f));
    rootChild1Child0Node.BaselineFunc = (node, width, height) => baselineValue;
    rootChild1Child0Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(20f));
    rootChild1Node.InsertChild(rootChild1Child0Node, 0);
    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootNode.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootNode.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootNode.Layout.GetDimension(Dimension.Width).ShouldBe(100f);
    rootNode.Layout.GetDimension(Dimension.Height).ShouldBe(100f);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(50f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(50f);

    rootChild1Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(50f);
    rootChild1Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(40f);
    rootChild1Node.Layout.GetDimension(Dimension.Width).ShouldBe(50f);
    rootChild1Node.Layout.GetDimension(Dimension.Height).ShouldBe(20f);

    rootChild1Child0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild1Child0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootChild1Child0Node.Layout.GetDimension(Dimension.Width).ShouldBe(50f);
    rootChild1Child0Node.Layout.GetDimension(Dimension.Height).ShouldBe(20f);
  }
}
