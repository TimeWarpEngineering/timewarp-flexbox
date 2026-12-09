#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Hand-ported from yoga/tests/YGComputedMarginTest.cpp
#endregion

namespace TimeWarp.Flexbox.Tests.Algorithm;

using FlexNode = TimeWarp.Flexbox.Node;

/// <summary>
/// Tests for computed layout margins, ported from YGComputedMarginTest.cpp.
/// </summary>
public class ComputedMarginTests
{
  // Equivalent of C++ YGNodeLayoutGetMargin, which resolves Start/End to
  // physical edges based on the computed layout direction.
  private static float LayoutGetMargin(FlexNode node, Edge edge)
  {
    bool isRtl = node.Layout.Direction == Direction.RTL;
    return edge switch
    {
      Edge.Start => node.Layout.GetMargin(isRtl ? PhysicalEdge.Right : PhysicalEdge.Left),
      Edge.End => node.Layout.GetMargin(isRtl ? PhysicalEdge.Left : PhysicalEdge.Right),
      Edge.Left => node.Layout.GetMargin(PhysicalEdge.Left),
      Edge.Top => node.Layout.GetMargin(PhysicalEdge.Top),
      Edge.Right => node.Layout.GetMargin(PhysicalEdge.Right),
      Edge.Bottom => node.Layout.GetMargin(PhysicalEdge.Bottom),
      Edge.Horizontal or Edge.Vertical or Edge.All or _ => throw new ArgumentOutOfRangeException(nameof(edge)),
    };
  }

  public void computed_layout_margin()
  {
    FlexNode rootNode = new();
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));
    rootNode.Style.SetMargin(Edge.Start, StyleLength.Percent(10f));

    CalculateLayout.Calculate(rootNode, 100, 100, Direction.LTR);

    rootNode.Layout.GetMargin(PhysicalEdge.Left).ShouldBe(10f);
    rootNode.Layout.GetMargin(PhysicalEdge.Right).ShouldBe(0f);

    CalculateLayout.Calculate(rootNode, 100, 100, Direction.RTL);

    rootNode.Layout.GetMargin(PhysicalEdge.Left).ShouldBe(0f);
    rootNode.Layout.GetMargin(PhysicalEdge.Right).ShouldBe(10f);
  }

  public void margin_side_overrides_horizontal_and_vertical()
  {
    Edge[] edges = [Edge.Top, Edge.Bottom, Edge.Start, Edge.End, Edge.Left, Edge.Right];

    for (float edgeValue = 0; edgeValue < 2; ++edgeValue)
    {
      foreach (Edge edge in edges)
      {
        Edge horizontalOrVerticalEdge = edge is Edge.Top or Edge.Bottom
            ? Edge.Vertical
            : Edge.Horizontal;

        FlexNode rootNode = new();
        rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
        rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));
        rootNode.Style.SetMargin(horizontalOrVerticalEdge, StyleLength.Points(10f));
        rootNode.Style.SetMargin(edge, StyleLength.Points(edgeValue));

        CalculateLayout.Calculate(rootNode, 100, 100, Direction.LTR);

        LayoutGetMargin(rootNode, edge).ShouldBe(edgeValue);
      }
    }
  }

  public void margin_side_overrides_all()
  {
    Edge[] edges = [Edge.Top, Edge.Bottom, Edge.Start, Edge.End, Edge.Left, Edge.Right];

    for (float edgeValue = 0; edgeValue < 2; ++edgeValue)
    {
      foreach (Edge edge in edges)
      {
        FlexNode rootNode = new();
        rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
        rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));
        rootNode.Style.SetMargin(Edge.All, StyleLength.Points(10f));
        rootNode.Style.SetMargin(edge, StyleLength.Points(edgeValue));

        CalculateLayout.Calculate(rootNode, 100, 100, Direction.LTR);

        LayoutGetMargin(rootNode, edge).ShouldBe(edgeValue);
      }
    }
  }

  public void margin_horizontal_and_vertical_overrides_all()
  {
    Edge[] directions = [Edge.Horizontal, Edge.Vertical];

    for (float directionValue = 0; directionValue < 2; ++directionValue)
    {
      foreach (Edge edge in directions)
      {
        FlexNode rootNode = new();
        rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
        rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));
        rootNode.Style.SetMargin(Edge.All, StyleLength.Points(10f));
        rootNode.Style.SetMargin(edge, StyleLength.Points(directionValue));

        CalculateLayout.Calculate(rootNode, 100, 100, Direction.LTR);

        if (edge == Edge.Vertical)
        {
          LayoutGetMargin(rootNode, Edge.Top).ShouldBe(directionValue);
          LayoutGetMargin(rootNode, Edge.Bottom).ShouldBe(directionValue);
        }
        else
        {
          LayoutGetMargin(rootNode, Edge.Start).ShouldBe(directionValue);
          LayoutGetMargin(rootNode, Edge.End).ShouldBe(directionValue);
          LayoutGetMargin(rootNode, Edge.Left).ShouldBe(directionValue);
          LayoutGetMargin(rootNode, Edge.Right).ShouldBe(directionValue);
        }
      }
    }
  }
}
