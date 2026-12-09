#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Hand-ported from yoga/tests/YGEdgeTest.cpp
#endregion

namespace TimeWarp.Flexbox.Tests.Algorithm;

using FlexNode = TimeWarp.Flexbox.Node;

/// <summary>
/// Tests for edge precedence (start/end/horizontal/vertical/all overrides), ported from YGEdgeTest.cpp.
/// </summary>
public class EdgeTests
{
  public void start_overrides()
  {
    FlexNode rootNode = new();
    rootNode.Style.FlexDirection = FlexDirection.Row;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode rootChild0Node = new();
    rootChild0Node.Style.FlexGrow = 1f;
    rootChild0Node.Style.SetMargin(Edge.Start, StyleLength.Points(10f));
    rootChild0Node.Style.SetMargin(Edge.Left, StyleLength.Points(20f));
    rootChild0Node.Style.SetMargin(Edge.Right, StyleLength.Points(20f));
    rootNode.InsertChild(rootChild0Node, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(10f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Right).ShouldBe(20f);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.RTL);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(20f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Right).ShouldBe(10f);
  }

  public void end_overrides()
  {
    FlexNode rootNode = new();
    rootNode.Style.FlexDirection = FlexDirection.Row;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode rootChild0Node = new();
    rootChild0Node.Style.FlexGrow = 1f;
    rootChild0Node.Style.SetMargin(Edge.End, StyleLength.Points(10f));
    rootChild0Node.Style.SetMargin(Edge.Left, StyleLength.Points(20f));
    rootChild0Node.Style.SetMargin(Edge.Right, StyleLength.Points(20f));
    rootNode.InsertChild(rootChild0Node, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(20f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Right).ShouldBe(10f);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.RTL);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(10f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Right).ShouldBe(20f);
  }

  public void horizontal_overridden()
  {
    FlexNode rootNode = new();
    rootNode.Style.FlexDirection = FlexDirection.Row;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode rootChild0Node = new();
    rootChild0Node.Style.FlexGrow = 1f;
    rootChild0Node.Style.SetMargin(Edge.Horizontal, StyleLength.Points(10f));
    rootChild0Node.Style.SetMargin(Edge.Left, StyleLength.Points(20f));
    rootNode.InsertChild(rootChild0Node, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(20f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Right).ShouldBe(10f);
  }

  public void vertical_overridden()
  {
    FlexNode rootNode = new();
    rootNode.Style.FlexDirection = FlexDirection.Column;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode rootChild0Node = new();
    rootChild0Node.Style.FlexGrow = 1f;
    rootChild0Node.Style.SetMargin(Edge.Vertical, StyleLength.Points(10f));
    rootChild0Node.Style.SetMargin(Edge.Top, StyleLength.Points(20f));
    rootNode.InsertChild(rootChild0Node, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(20f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Bottom).ShouldBe(10f);
  }

  public void horizontal_overrides_all()
  {
    FlexNode rootNode = new();
    rootNode.Style.FlexDirection = FlexDirection.Column;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode rootChild0Node = new();
    rootChild0Node.Style.FlexGrow = 1f;
    rootChild0Node.Style.SetMargin(Edge.Horizontal, StyleLength.Points(10f));
    rootChild0Node.Style.SetMargin(Edge.All, StyleLength.Points(20f));
    rootNode.InsertChild(rootChild0Node, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(10f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(20f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Right).ShouldBe(10f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Bottom).ShouldBe(20f);
  }

  public void vertical_overrides_all()
  {
    FlexNode rootNode = new();
    rootNode.Style.FlexDirection = FlexDirection.Column;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode rootChild0Node = new();
    rootChild0Node.Style.FlexGrow = 1f;
    rootChild0Node.Style.SetMargin(Edge.Vertical, StyleLength.Points(10f));
    rootChild0Node.Style.SetMargin(Edge.All, StyleLength.Points(20f));
    rootNode.InsertChild(rootChild0Node, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(20f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(10f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Right).ShouldBe(20f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Bottom).ShouldBe(10f);
  }

  public void all_overridden()
  {
    FlexNode rootNode = new();
    rootNode.Style.FlexDirection = FlexDirection.Column;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode rootChild0Node = new();
    rootChild0Node.Style.FlexGrow = 1f;
    rootChild0Node.Style.SetMargin(Edge.Left, StyleLength.Points(10f));
    rootChild0Node.Style.SetMargin(Edge.Top, StyleLength.Points(10f));
    rootChild0Node.Style.SetMargin(Edge.Right, StyleLength.Points(10f));
    rootChild0Node.Style.SetMargin(Edge.Bottom, StyleLength.Points(10f));
    rootChild0Node.Style.SetMargin(Edge.All, StyleLength.Points(20f));
    rootNode.InsertChild(rootChild0Node, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(10f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(10f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Right).ShouldBe(10f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Bottom).ShouldBe(10f);
  }
}
