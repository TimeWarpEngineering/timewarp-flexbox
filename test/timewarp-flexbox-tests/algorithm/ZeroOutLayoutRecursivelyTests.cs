#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Hand-ported from yoga/tests/YGZeroOutLayoutRecursivelyTest.cpp
#endregion

namespace TimeWarp.Flexbox.Tests.Algorithm;

using FlexNode = TimeWarp.Flexbox.Node;

/// <summary>
/// Tests for zeroing out layout of display:none nodes, ported from YGZeroOutLayoutRecursivelyTest.cpp.
/// </summary>
public class ZeroOutLayoutRecursivelyTests
{
  public void zero_out_layout()
  {
    FlexNode rootNode = new();
    rootNode.Style.FlexDirection = FlexDirection.Row;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(200f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(200f));

    FlexNode childNode = new();
    rootNode.InsertChild(childNode, 0);
    childNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    childNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));
    childNode.Style.SetMargin(Edge.Top, StyleLength.Points(10f));
    childNode.Style.SetPadding(Edge.Top, StyleLength.Points(10f));

    CalculateLayout.Calculate(rootNode, 100, 100, Direction.LTR);

    childNode.Layout.GetMargin(PhysicalEdge.Top).ShouldBe(10f);
    childNode.Layout.GetPadding(PhysicalEdge.Top).ShouldBe(10f);

    childNode.Style.Display = Display.None;

    CalculateLayout.Calculate(rootNode, 100, 100, Direction.LTR);

    childNode.Layout.GetMargin(PhysicalEdge.Top).ShouldBe(0f);
    childNode.Layout.GetPadding(PhysicalEdge.Top).ShouldBe(0f);
  }
}
