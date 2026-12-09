#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Hand-ported from yoga/tests/YGAlignBaselineTest.cpp
#endregion

namespace TimeWarp.Flexbox.Tests.Algorithm;

using FlexConfig = TimeWarp.Flexbox.Config;
using FlexNode = TimeWarp.Flexbox.Node;

/// <summary>
/// Hand-written align-baseline tests, ported from YGAlignBaselineTest.cpp.
/// </summary>
public class AlignBaselineTests
{
  private static float HalfHeightBaseline(FlexNode node, float width, float height)
  {
    return height / 2;
  }

  private static YGSize Measure1(FlexNode node, float width, MeasureMode widthMeasureMode, float height, MeasureMode heightMeasureMode)
  {
    return new YGSize(42, 50);
  }

  private static YGSize Measure2(FlexNode node, float width, MeasureMode widthMeasureMode, float height, MeasureMode heightMeasureMode)
  {
    return new YGSize(279, 126);
  }

  private static FlexNode CreateNode(FlexConfig config, FlexDirection flexDirection, int width, int height, bool alignBaseline)
  {
    FlexNode node = new(config);
    node.Style.FlexDirection = flexDirection;
    if (alignBaseline)
    {
      node.Style.AlignItems = Align.Baseline;
    }

    node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(width));
    node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(height));
    return node;
  }

  // Test case for bug in T32999822
  public void align_baseline_parent_ht_not_specified()
  {
    FlexConfig config = new();

    FlexNode rootNode = new(config);
    rootNode.Style.FlexDirection = FlexDirection.Row;
    rootNode.Style.AlignContent = Align.Stretch;
    rootNode.Style.AlignItems = Align.Baseline;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(340f));
    rootNode.Style.SetMaxDimension(Dimension.Height, StyleSizeLength.Points(170f));
    rootNode.Style.SetMinDimension(Dimension.Height, StyleSizeLength.Points(0f));

    FlexNode rootChild0Node = new(config);
    rootChild0Node.Style.FlexGrow = 0f;
    rootChild0Node.Style.FlexShrink = 1f;
    rootChild0Node.SetMeasureFunc(Measure1);
    rootNode.InsertChild(rootChild0Node, 0);

    FlexNode rootChild1Node = new(config);
    rootChild1Node.Style.FlexGrow = 0f;
    rootChild1Node.Style.FlexShrink = 1f;
    rootChild1Node.SetMeasureFunc(Measure2);
    rootNode.InsertChild(rootChild1Node, 1);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootNode.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootNode.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootNode.Layout.GetDimension(Dimension.Width).ShouldBe(340f);
    rootNode.Layout.GetDimension(Dimension.Height).ShouldBe(126f);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(42f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(50f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(76f);

    rootChild1Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(42f);
    rootChild1Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootChild1Node.Layout.GetDimension(Dimension.Width).ShouldBe(279f);
    rootChild1Node.Layout.GetDimension(Dimension.Height).ShouldBe(126f);
  }

  public void align_baseline_with_no_parent_ht()
  {
    FlexConfig config = new();

    FlexNode rootNode = new(config);
    rootNode.Style.FlexDirection = FlexDirection.Row;
    rootNode.Style.AlignItems = Align.Baseline;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(150f));

    FlexNode rootChild0Node = new(config);
    rootChild0Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50f));
    rootChild0Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(50f));
    rootNode.InsertChild(rootChild0Node, 0);

    FlexNode rootChild1Node = new(config);
    rootChild1Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50f));
    rootChild1Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(40f));
    rootChild1Node.BaselineFunc = HalfHeightBaseline;
    rootNode.InsertChild(rootChild1Node, 1);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootNode.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootNode.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootNode.Layout.GetDimension(Dimension.Width).ShouldBe(150f);
    rootNode.Layout.GetDimension(Dimension.Height).ShouldBe(70f);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(50f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(50f);

    rootChild1Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(50f);
    rootChild1Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(30f);
    rootChild1Node.Layout.GetDimension(Dimension.Width).ShouldBe(50f);
    rootChild1Node.Layout.GetDimension(Dimension.Height).ShouldBe(40f);
  }

  public void align_baseline_with_no_baseline_func_and_no_parent_ht()
  {
    FlexConfig config = new();

    FlexNode rootNode = new(config);
    rootNode.Style.FlexDirection = FlexDirection.Row;
    rootNode.Style.AlignItems = Align.Baseline;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(150f));

    FlexNode rootChild0Node = new(config);
    rootChild0Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50f));
    rootChild0Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(80f));
    rootNode.InsertChild(rootChild0Node, 0);

    FlexNode rootChild1Node = new(config);
    rootChild1Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50f));
    rootChild1Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(50f));
    rootNode.InsertChild(rootChild1Node, 1);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootNode.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootNode.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootNode.Layout.GetDimension(Dimension.Width).ShouldBe(150f);
    rootNode.Layout.GetDimension(Dimension.Height).ShouldBe(80f);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(50f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(80f);

    rootChild1Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(50f);
    rootChild1Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(30f);
    rootChild1Node.Layout.GetDimension(Dimension.Width).ShouldBe(50f);
    rootChild1Node.Layout.GetDimension(Dimension.Height).ShouldBe(50f);
  }

  public void align_baseline_parent_using_child_in_column_as_reference()
  {
    FlexConfig config = new();

    FlexNode rootNode = CreateNode(config, FlexDirection.Row, 1000, 1000, true);

    FlexNode rootChild0Node = CreateNode(config, FlexDirection.Column, 500, 600, false);
    rootNode.InsertChild(rootChild0Node, 0);

    FlexNode rootChild1Node = CreateNode(config, FlexDirection.Column, 500, 800, false);
    rootNode.InsertChild(rootChild1Node, 1);

    FlexNode rootChild1Child0Node = CreateNode(config, FlexDirection.Column, 500, 300, false);
    rootChild1Node.InsertChild(rootChild1Child0Node, 0);

    FlexNode rootChild1Child1Node = CreateNode(config, FlexDirection.Column, 500, 400, false);
    rootChild1Child1Node.BaselineFunc = HalfHeightBaseline;
    rootChild1Child1Node.IsReferenceBaseline = true;
    rootChild1Node.InsertChild(rootChild1Child1Node, 1);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);

    rootChild1Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(500f);
    rootChild1Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(100f);

    rootChild1Child0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild1Child0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);

    rootChild1Child1Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild1Child1Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(300f);
  }

  public void align_baseline_parent_using_child_with_padding_in_column_as_reference()
  {
    FlexConfig config = new();

    FlexNode rootNode = CreateNode(config, FlexDirection.Row, 1000, 1000, true);

    FlexNode rootChild0Node = CreateNode(config, FlexDirection.Column, 500, 600, false);
    rootNode.InsertChild(rootChild0Node, 0);

    FlexNode rootChild1Node = CreateNode(config, FlexDirection.Column, 500, 800, false);
    rootNode.InsertChild(rootChild1Node, 1);

    FlexNode rootChild1Child0Node = CreateNode(config, FlexDirection.Column, 500, 300, false);
    rootChild1Node.InsertChild(rootChild1Child0Node, 0);

    FlexNode rootChild1Child1Node = CreateNode(config, FlexDirection.Column, 500, 400, false);
    rootChild1Child1Node.BaselineFunc = HalfHeightBaseline;
    rootChild1Child1Node.IsReferenceBaseline = true;
    rootChild1Child1Node.Style.SetPadding(Edge.Left, StyleLength.Points(100f));
    rootChild1Child1Node.Style.SetPadding(Edge.Right, StyleLength.Points(100f));
    rootChild1Child1Node.Style.SetPadding(Edge.Top, StyleLength.Points(100f));
    rootChild1Child1Node.Style.SetPadding(Edge.Bottom, StyleLength.Points(100f));
    rootChild1Node.InsertChild(rootChild1Child1Node, 1);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);

    rootChild1Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(500f);
    rootChild1Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(100f);

    rootChild1Child0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild1Child0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);

    rootChild1Child1Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild1Child1Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(300f);
  }

  public void align_baseline_parent_with_padding_using_child_in_column_as_reference()
  {
    FlexConfig config = new();

    FlexNode rootNode = CreateNode(config, FlexDirection.Row, 1000, 1000, true);

    FlexNode rootChild0Node = CreateNode(config, FlexDirection.Column, 500, 600, false);
    rootNode.InsertChild(rootChild0Node, 0);

    FlexNode rootChild1Node = CreateNode(config, FlexDirection.Column, 500, 800, false);
    rootChild1Node.Style.SetPadding(Edge.Left, StyleLength.Points(100f));
    rootChild1Node.Style.SetPadding(Edge.Right, StyleLength.Points(100f));
    rootChild1Node.Style.SetPadding(Edge.Top, StyleLength.Points(100f));
    rootChild1Node.Style.SetPadding(Edge.Bottom, StyleLength.Points(100f));
    rootNode.InsertChild(rootChild1Node, 1);

    FlexNode rootChild1Child0Node = CreateNode(config, FlexDirection.Column, 500, 300, false);
    rootChild1Node.InsertChild(rootChild1Child0Node, 0);

    FlexNode rootChild1Child1Node = CreateNode(config, FlexDirection.Column, 500, 400, false);
    rootChild1Child1Node.BaselineFunc = HalfHeightBaseline;
    rootChild1Child1Node.IsReferenceBaseline = true;
    rootChild1Node.InsertChild(rootChild1Child1Node, 1);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);

    rootChild1Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(500f);
    rootChild1Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);

    rootChild1Child0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(100f);
    rootChild1Child0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(100f);

    rootChild1Child1Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(100f);
    rootChild1Child1Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(400f);
  }

  public void align_baseline_parent_with_margin_using_child_in_column_as_reference()
  {
    FlexConfig config = new();

    FlexNode rootNode = CreateNode(config, FlexDirection.Row, 1000, 1000, true);

    FlexNode rootChild0Node = CreateNode(config, FlexDirection.Column, 500, 600, false);
    rootNode.InsertChild(rootChild0Node, 0);

    FlexNode rootChild1Node = CreateNode(config, FlexDirection.Column, 500, 800, false);
    rootChild1Node.Style.SetMargin(Edge.Left, StyleLength.Points(100f));
    rootChild1Node.Style.SetMargin(Edge.Right, StyleLength.Points(100f));
    rootChild1Node.Style.SetMargin(Edge.Top, StyleLength.Points(100f));
    rootChild1Node.Style.SetMargin(Edge.Bottom, StyleLength.Points(100f));
    rootNode.InsertChild(rootChild1Node, 1);

    FlexNode rootChild1Child0Node = CreateNode(config, FlexDirection.Column, 500, 300, false);
    rootChild1Node.InsertChild(rootChild1Child0Node, 0);

    FlexNode rootChild1Child1Node = CreateNode(config, FlexDirection.Column, 500, 400, false);
    rootChild1Child1Node.BaselineFunc = HalfHeightBaseline;
    rootChild1Child1Node.IsReferenceBaseline = true;
    rootChild1Node.InsertChild(rootChild1Child1Node, 1);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);

    rootChild1Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(600f);
    rootChild1Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(100f);

    rootChild1Child0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild1Child0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);

    rootChild1Child1Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild1Child1Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(300f);
  }

  public void align_baseline_parent_using_child_with_margin_in_column_as_reference()
  {
    FlexConfig config = new();

    FlexNode rootNode = CreateNode(config, FlexDirection.Row, 1000, 1000, true);

    FlexNode rootChild0Node = CreateNode(config, FlexDirection.Column, 500, 600, false);
    rootNode.InsertChild(rootChild0Node, 0);

    FlexNode rootChild1Node = CreateNode(config, FlexDirection.Column, 500, 800, false);
    rootNode.InsertChild(rootChild1Node, 1);

    FlexNode rootChild1Child0Node = CreateNode(config, FlexDirection.Column, 500, 300, false);
    rootChild1Node.InsertChild(rootChild1Child0Node, 0);

    FlexNode rootChild1Child1Node = CreateNode(config, FlexDirection.Column, 500, 400, false);
    rootChild1Child1Node.BaselineFunc = HalfHeightBaseline;
    rootChild1Child1Node.IsReferenceBaseline = true;
    rootChild1Child1Node.Style.SetMargin(Edge.Left, StyleLength.Points(100f));
    rootChild1Child1Node.Style.SetMargin(Edge.Right, StyleLength.Points(100f));
    rootChild1Child1Node.Style.SetMargin(Edge.Top, StyleLength.Points(100f));
    rootChild1Child1Node.Style.SetMargin(Edge.Bottom, StyleLength.Points(100f));
    rootChild1Node.InsertChild(rootChild1Child1Node, 1);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);

    rootChild1Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(500f);
    rootChild1Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);

    rootChild1Child0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild1Child0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);

    rootChild1Child1Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(100f);
    rootChild1Child1Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(400f);
  }

  public void align_baseline_parent_using_child_in_row_as_reference()
  {
    FlexConfig config = new();

    FlexNode rootNode = CreateNode(config, FlexDirection.Row, 1000, 1000, true);

    FlexNode rootChild0Node = CreateNode(config, FlexDirection.Column, 500, 600, false);
    rootNode.InsertChild(rootChild0Node, 0);

    FlexNode rootChild1Node = CreateNode(config, FlexDirection.Row, 500, 800, true);
    rootNode.InsertChild(rootChild1Node, 1);

    FlexNode rootChild1Child0Node = CreateNode(config, FlexDirection.Column, 500, 500, false);
    rootChild1Node.InsertChild(rootChild1Child0Node, 0);

    FlexNode rootChild1Child1Node = CreateNode(config, FlexDirection.Column, 500, 400, false);
    rootChild1Child1Node.BaselineFunc = HalfHeightBaseline;
    rootChild1Child1Node.IsReferenceBaseline = true;
    rootChild1Node.InsertChild(rootChild1Child1Node, 1);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);

    rootChild1Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(500f);
    rootChild1Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(100f);

    rootChild1Child0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild1Child0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);

    rootChild1Child1Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(500f);
    rootChild1Child1Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(300f);
  }

  public void align_baseline_parent_using_child_with_padding_in_row_as_reference()
  {
    FlexConfig config = new();

    FlexNode rootNode = CreateNode(config, FlexDirection.Row, 1000, 1000, true);

    FlexNode rootChild0Node = CreateNode(config, FlexDirection.Column, 500, 600, false);
    rootNode.InsertChild(rootChild0Node, 0);

    FlexNode rootChild1Node = CreateNode(config, FlexDirection.Row, 500, 800, true);
    rootNode.InsertChild(rootChild1Node, 1);

    FlexNode rootChild1Child0Node = CreateNode(config, FlexDirection.Column, 500, 500, false);
    rootChild1Node.InsertChild(rootChild1Child0Node, 0);

    FlexNode rootChild1Child1Node = CreateNode(config, FlexDirection.Column, 500, 400, false);
    rootChild1Child1Node.BaselineFunc = HalfHeightBaseline;
    rootChild1Child1Node.IsReferenceBaseline = true;
    rootChild1Child1Node.Style.SetPadding(Edge.Left, StyleLength.Points(100f));
    rootChild1Child1Node.Style.SetPadding(Edge.Right, StyleLength.Points(100f));
    rootChild1Child1Node.Style.SetPadding(Edge.Top, StyleLength.Points(100f));
    rootChild1Child1Node.Style.SetPadding(Edge.Bottom, StyleLength.Points(100f));
    rootChild1Node.InsertChild(rootChild1Child1Node, 1);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);

    rootChild1Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(500f);
    rootChild1Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(100f);

    rootChild1Child0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild1Child0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);

    rootChild1Child1Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(500f);
    rootChild1Child1Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(300f);
  }

  public void align_baseline_parent_using_child_with_margin_in_row_as_reference()
  {
    FlexConfig config = new();

    FlexNode rootNode = CreateNode(config, FlexDirection.Row, 1000, 1000, true);

    FlexNode rootChild0Node = CreateNode(config, FlexDirection.Column, 500, 600, false);
    rootNode.InsertChild(rootChild0Node, 0);

    FlexNode rootChild1Node = CreateNode(config, FlexDirection.Row, 500, 800, true);
    rootNode.InsertChild(rootChild1Node, 1);

    FlexNode rootChild1Child0Node = CreateNode(config, FlexDirection.Column, 500, 500, false);
    rootChild1Node.InsertChild(rootChild1Child0Node, 0);

    FlexNode rootChild1Child1Node = CreateNode(config, FlexDirection.Column, 500, 400, false);
    rootChild1Child1Node.BaselineFunc = HalfHeightBaseline;
    rootChild1Child1Node.IsReferenceBaseline = true;
    rootChild1Child1Node.Style.SetMargin(Edge.Left, StyleLength.Points(100f));
    rootChild1Child1Node.Style.SetMargin(Edge.Right, StyleLength.Points(100f));
    rootChild1Child1Node.Style.SetMargin(Edge.Top, StyleLength.Points(100f));
    rootChild1Child1Node.Style.SetMargin(Edge.Bottom, StyleLength.Points(100f));
    rootChild1Node.InsertChild(rootChild1Child1Node, 1);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);

    rootChild1Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(500f);
    rootChild1Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(100f);

    rootChild1Child0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild1Child0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);

    rootChild1Child1Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(600f);
    rootChild1Child1Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(300f);
  }

  public void align_baseline_parent_using_child_in_column_as_reference_with_no_baseline_func()
  {
    FlexConfig config = new();

    FlexNode rootNode = CreateNode(config, FlexDirection.Row, 1000, 1000, true);

    FlexNode rootChild0Node = CreateNode(config, FlexDirection.Column, 500, 600, false);
    rootNode.InsertChild(rootChild0Node, 0);

    FlexNode rootChild1Node = CreateNode(config, FlexDirection.Column, 500, 800, false);
    rootNode.InsertChild(rootChild1Node, 1);

    FlexNode rootChild1Child0Node = CreateNode(config, FlexDirection.Column, 500, 300, false);
    rootChild1Node.InsertChild(rootChild1Child0Node, 0);

    FlexNode rootChild1Child1Node = CreateNode(config, FlexDirection.Column, 500, 400, false);
    rootChild1Child1Node.IsReferenceBaseline = true;
    rootChild1Node.InsertChild(rootChild1Child1Node, 1);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(100f);

    rootChild1Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(500f);
    rootChild1Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);

    rootChild1Child0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild1Child0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);

    rootChild1Child1Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild1Child1Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(300f);
  }

  public void align_baseline_parent_using_child_in_row_as_reference_with_no_baseline_func()
  {
    FlexConfig config = new();

    FlexNode rootNode = CreateNode(config, FlexDirection.Row, 1000, 1000, true);

    FlexNode rootChild0Node = CreateNode(config, FlexDirection.Column, 500, 600, false);
    rootNode.InsertChild(rootChild0Node, 0);

    FlexNode rootChild1Node = CreateNode(config, FlexDirection.Row, 500, 800, true);
    rootNode.InsertChild(rootChild1Node, 1);

    FlexNode rootChild1Child0Node = CreateNode(config, FlexDirection.Column, 500, 500, false);
    rootChild1Node.InsertChild(rootChild1Child0Node, 0);

    FlexNode rootChild1Child1Node = CreateNode(config, FlexDirection.Column, 500, 400, false);
    rootChild1Child1Node.IsReferenceBaseline = true;
    rootChild1Node.InsertChild(rootChild1Child1Node, 1);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);

    rootChild1Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(500f);
    rootChild1Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(100f);

    rootChild1Child0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild1Child0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);

    rootChild1Child1Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(500f);
    rootChild1Child1Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(100f);
  }

  public void align_baseline_parent_using_child_in_column_as_reference_with_height_not_specified()
  {
    FlexConfig config = new();

    FlexNode rootNode = new(config);
    rootNode.Style.FlexDirection = FlexDirection.Row;
    rootNode.Style.AlignItems = Align.Baseline;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(1000f));

    FlexNode rootChild0Node = CreateNode(config, FlexDirection.Column, 500, 600, false);
    rootNode.InsertChild(rootChild0Node, 0);

    FlexNode rootChild1Node = new(config);
    rootChild1Node.Style.FlexDirection = FlexDirection.Column;
    rootChild1Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(500f));
    rootNode.InsertChild(rootChild1Node, 1);

    FlexNode rootChild1Child0Node = CreateNode(config, FlexDirection.Column, 500, 300, false);
    rootChild1Node.InsertChild(rootChild1Child0Node, 0);

    FlexNode rootChild1Child1Node = CreateNode(config, FlexDirection.Column, 500, 400, false);
    rootChild1Child1Node.BaselineFunc = HalfHeightBaseline;
    rootChild1Child1Node.IsReferenceBaseline = true;
    rootChild1Node.InsertChild(rootChild1Child1Node, 1);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootNode.Layout.GetDimension(Dimension.Height).ShouldBe(800f);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);

    rootChild1Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(500f);
    rootChild1Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(100f);
    rootChild1Node.Layout.GetDimension(Dimension.Height).ShouldBe(700f);

    rootChild1Child0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild1Child0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);

    rootChild1Child1Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild1Child1Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(300f);
  }

  public void align_baseline_parent_using_child_in_row_as_reference_with_height_not_specified()
  {
    FlexConfig config = new();

    FlexNode rootNode = new(config);
    rootNode.Style.FlexDirection = FlexDirection.Row;
    rootNode.Style.AlignItems = Align.Baseline;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(1000f));

    FlexNode rootChild0Node = CreateNode(config, FlexDirection.Column, 500, 600, false);
    rootNode.InsertChild(rootChild0Node, 0);

    FlexNode rootChild1Node = new(config);
    rootChild1Node.Style.FlexDirection = FlexDirection.Row;
    rootChild1Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(500f));
    rootNode.InsertChild(rootChild1Node, 1);

    FlexNode rootChild1Child0Node = CreateNode(config, FlexDirection.Column, 500, 500, false);
    rootChild1Node.InsertChild(rootChild1Child0Node, 0);

    FlexNode rootChild1Child1Node = CreateNode(config, FlexDirection.Column, 500, 400, false);
    rootChild1Child1Node.BaselineFunc = HalfHeightBaseline;
    rootChild1Child1Node.IsReferenceBaseline = true;
    rootChild1Node.InsertChild(rootChild1Child1Node, 1);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootNode.Layout.GetDimension(Dimension.Height).ShouldBe(900f);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);

    rootChild1Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(500f);
    rootChild1Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(400f);
    rootChild1Node.Layout.GetDimension(Dimension.Height).ShouldBe(500f);

    rootChild1Child0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild1Child0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);

    rootChild1Child1Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(500f);
    rootChild1Child1Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
  }

  public void align_baseline_parent_using_child_in_column_as_reference_with_no_baseline_func_and_height_not_specified()
  {
    FlexConfig config = new();

    FlexNode rootNode = new(config);
    rootNode.Style.FlexDirection = FlexDirection.Row;
    rootNode.Style.AlignItems = Align.Baseline;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(1000f));

    FlexNode rootChild0Node = CreateNode(config, FlexDirection.Column, 500, 600, false);
    rootNode.InsertChild(rootChild0Node, 0);

    FlexNode rootChild1Node = new(config);
    rootChild1Node.Style.FlexDirection = FlexDirection.Column;
    rootChild1Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(500f));
    rootNode.InsertChild(rootChild1Node, 1);

    FlexNode rootChild1Child0Node = CreateNode(config, FlexDirection.Column, 500, 300, false);
    rootChild1Node.InsertChild(rootChild1Child0Node, 0);

    FlexNode rootChild1Child1Node = CreateNode(config, FlexDirection.Column, 500, 400, false);
    rootChild1Child1Node.IsReferenceBaseline = true;
    rootChild1Node.InsertChild(rootChild1Child1Node, 1);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootNode.Layout.GetDimension(Dimension.Height).ShouldBe(700f);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(100f);

    rootChild1Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(500f);
    rootChild1Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootChild1Node.Layout.GetDimension(Dimension.Height).ShouldBe(700f);

    rootChild1Child0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild1Child0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);

    rootChild1Child1Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild1Child1Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(300f);
  }

  public void align_baseline_parent_using_child_in_row_as_reference_with_no_baseline_func_and_height_not_specified()
  {
    FlexConfig config = new();

    FlexNode rootNode = new(config);
    rootNode.Style.FlexDirection = FlexDirection.Row;
    rootNode.Style.AlignItems = Align.Baseline;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(1000f));

    FlexNode rootChild0Node = CreateNode(config, FlexDirection.Column, 500, 600, false);
    rootNode.InsertChild(rootChild0Node, 0);

    FlexNode rootChild1Node = new(config);
    rootChild1Node.Style.FlexDirection = FlexDirection.Row;
    rootChild1Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(500f));
    rootNode.InsertChild(rootChild1Node, 1);

    FlexNode rootChild1Child0Node = CreateNode(config, FlexDirection.Column, 500, 500, false);
    rootChild1Node.InsertChild(rootChild1Child0Node, 0);

    FlexNode rootChild1Child1Node = CreateNode(config, FlexDirection.Column, 500, 400, false);
    rootChild1Child1Node.IsReferenceBaseline = true;
    rootChild1Node.InsertChild(rootChild1Child1Node, 1);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootNode.Layout.GetDimension(Dimension.Height).ShouldBe(700f);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);

    rootChild1Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(500f);
    rootChild1Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(200f);
    rootChild1Node.Layout.GetDimension(Dimension.Height).ShouldBe(500f);

    rootChild1Child0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild1Child0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);

    rootChild1Child1Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(500f);
    rootChild1Child1Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
  }
}
