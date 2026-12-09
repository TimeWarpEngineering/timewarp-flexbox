#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Hand-ported from yoga/tests/YGHadOverflowTest.cpp
#endregion

namespace TimeWarp.Flexbox.Tests.Algorithm;

using FlexConfig = TimeWarp.Flexbox.Config;
using FlexNode = TimeWarp.Flexbox.Node;

/// <summary>
/// Tests for the HadOverflow layout flag, ported from YGHadOverflowTest.cpp.
/// </summary>
public class HadOverflowTests
{
  // Equivalent of the YogaTest_HadOverflowTests fixture setup.
  private static (FlexConfig Config, FlexNode Root) CreateFixture()
  {
    FlexConfig config = new();
    FlexNode rootNode = new(config);
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(200f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));
    rootNode.Style.FlexDirection = FlexDirection.Column;
    rootNode.Style.FlexWrap = Wrap.NoWrap;
    return (config, rootNode);
  }

  public void children_overflow_no_wrap_and_no_flex_children()
  {
    (FlexConfig config, FlexNode rootNode) = CreateFixture();

    FlexNode child0Node = new(config);
    child0Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(80f));
    child0Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(40f));
    child0Node.Style.SetMargin(Edge.Top, StyleLength.Points(10f));
    child0Node.Style.SetMargin(Edge.Bottom, StyleLength.Points(15f));
    rootNode.InsertChild(child0Node, 0);
    FlexNode child1Node = new(config);
    child1Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(80f));
    child1Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(40f));
    child1Node.Style.SetMargin(Edge.Bottom, StyleLength.Points(5f));
    rootNode.InsertChild(child1Node, 1);

    CalculateLayout.Calculate(rootNode, 200, 100, Direction.LTR);

    rootNode.Layout.HadOverflow.ShouldBeTrue();
  }

  public void spacing_overflow_no_wrap_and_no_flex_children()
  {
    (FlexConfig config, FlexNode rootNode) = CreateFixture();

    FlexNode child0Node = new(config);
    child0Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(80f));
    child0Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(40f));
    child0Node.Style.SetMargin(Edge.Top, StyleLength.Points(10f));
    child0Node.Style.SetMargin(Edge.Bottom, StyleLength.Points(10f));
    rootNode.InsertChild(child0Node, 0);
    FlexNode child1Node = new(config);
    child1Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(80f));
    child1Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(40f));
    child1Node.Style.SetMargin(Edge.Bottom, StyleLength.Points(5f));
    rootNode.InsertChild(child1Node, 1);

    CalculateLayout.Calculate(rootNode, 200, 100, Direction.LTR);

    rootNode.Layout.HadOverflow.ShouldBeTrue();
  }

  public void no_overflow_no_wrap_and_flex_children()
  {
    (FlexConfig config, FlexNode rootNode) = CreateFixture();

    FlexNode child0Node = new(config);
    child0Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(80f));
    child0Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(40f));
    child0Node.Style.SetMargin(Edge.Top, StyleLength.Points(10f));
    child0Node.Style.SetMargin(Edge.Bottom, StyleLength.Points(10f));
    rootNode.InsertChild(child0Node, 0);
    FlexNode child1Node = new(config);
    child1Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(80f));
    child1Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(40f));
    child1Node.Style.SetMargin(Edge.Bottom, StyleLength.Points(5f));
    child1Node.Style.FlexShrink = 1f;
    rootNode.InsertChild(child1Node, 1);

    CalculateLayout.Calculate(rootNode, 200, 100, Direction.LTR);

    rootNode.Layout.HadOverflow.ShouldBeFalse();
  }

  public void hadOverflow_gets_reset_if_not_logger_valid()
  {
    (FlexConfig config, FlexNode rootNode) = CreateFixture();

    FlexNode child0Node = new(config);
    child0Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(80f));
    child0Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(40f));
    child0Node.Style.SetMargin(Edge.Top, StyleLength.Points(10f));
    child0Node.Style.SetMargin(Edge.Bottom, StyleLength.Points(10f));
    rootNode.InsertChild(child0Node, 0);
    FlexNode child1Node = new(config);
    child1Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(80f));
    child1Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(40f));
    child1Node.Style.SetMargin(Edge.Bottom, StyleLength.Points(5f));
    rootNode.InsertChild(child1Node, 1);

    CalculateLayout.Calculate(rootNode, 200, 100, Direction.LTR);

    rootNode.Layout.HadOverflow.ShouldBeTrue();

    child1Node.Style.FlexShrink = 1f;

    CalculateLayout.Calculate(rootNode, 200, 100, Direction.LTR);

    rootNode.Layout.HadOverflow.ShouldBeFalse();
  }

  public void spacing_overflow_in_nested_nodes()
  {
    (FlexConfig config, FlexNode rootNode) = CreateFixture();

    FlexNode child0Node = new(config);
    child0Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(80f));
    child0Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(40f));
    child0Node.Style.SetMargin(Edge.Top, StyleLength.Points(10f));
    child0Node.Style.SetMargin(Edge.Bottom, StyleLength.Points(10f));
    rootNode.InsertChild(child0Node, 0);
    FlexNode child1Node = new(config);
    child1Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(80f));
    child1Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(40f));
    rootNode.InsertChild(child1Node, 1);
    FlexNode child11Node = new(config);
    child11Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(80f));
    child11Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(40f));
    child11Node.Style.SetMargin(Edge.Bottom, StyleLength.Points(5f));
    child1Node.InsertChild(child11Node, 0);

    CalculateLayout.Calculate(rootNode, 200, 100, Direction.LTR);

    rootNode.Layout.HadOverflow.ShouldBeTrue();
  }
}
