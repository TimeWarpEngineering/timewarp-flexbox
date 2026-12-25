#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Hand-ported from yoga/tests/YGMeasureTest.cpp
#endregion

namespace TimeWarp.Flexbox.Tests.Algorithm;

using FlexConfig = TimeWarp.Flexbox.Config;
using FlexNode = TimeWarp.Flexbox.Node;

public class MeasureTests
{
  private static YGSize SimulateWrappingText(FlexNode node, float width, MeasureMode widthMeasureMode, float height, MeasureMode heightMeasureMode)
  {
    if (widthMeasureMode == MeasureMode.Undefined || width >= 68)
    {
      return new YGSize(68, 16);
    }

    return new YGSize(50, 32);
  }

  private static YGSize MeasureAssertNegative(FlexNode node, float width, MeasureMode widthMeasureMode, float height, MeasureMode heightMeasureMode)
  {
    width.ShouldBeGreaterThanOrEqualTo(0f);
    height.ShouldBeGreaterThanOrEqualTo(0f);

    return new YGSize(0, 0);
  }

  private static YGSize Measure90x10(FlexNode node, float width, MeasureMode widthMeasureMode, float height, MeasureMode heightMeasureMode)
  {
    return new YGSize(90, 10);
  }

  private static YGSize Measure100x100(FlexNode node, float width, MeasureMode widthMeasureMode, float height, MeasureMode heightMeasureMode)
  {
    return new YGSize(100, 100);
  }

  public void dont_measure_single_grow_shrink_child()
  {
    FlexNode rootNode = new();
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    int measureCount = 0;

    FlexNode rootChild0Node = new();
    rootChild0Node.SetMeasureFunc((node, width, widthMeasureMode, height, heightMeasureMode) =>
    {
      measureCount++;
      return new YGSize(10, 10);
    });
    rootChild0Node.Style.FlexGrow = 1f;
    rootChild0Node.Style.FlexShrink = 1f;
    rootNode.InsertChild(rootChild0Node, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    measureCount.ShouldBe(0);
  }

  public void measure_absolute_child_with_no_constraints()
  {
    FlexNode rootNode = new();

    FlexNode rootChild0Node = new();
    rootNode.InsertChild(rootChild0Node, 0);

    int measureCount = 0;

    FlexNode rootChild0Child0Node = new();
    rootChild0Child0Node.Style.PositionType = PositionType.Absolute;
    rootChild0Child0Node.SetMeasureFunc((node, width, widthMeasureMode, height, heightMeasureMode) =>
    {
      measureCount++;
      return new YGSize(10, 10);
    });
    rootChild0Node.InsertChild(rootChild0Child0Node, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    measureCount.ShouldBe(1);
  }

  public void dont_measure_when_min_equals_max()
  {
    FlexNode rootNode = new();
    rootNode.Style.AlignItems = Align.FlexStart;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    int measureCount = 0;

    FlexNode rootChild0Node = new();
    rootChild0Node.SetMeasureFunc((node, width, widthMeasureMode, height, heightMeasureMode) =>
    {
      measureCount++;
      return new YGSize(10, 10);
    });
    rootChild0Node.Style.SetMinDimension(Dimension.Width, StyleSizeLength.Points(10f));
    rootChild0Node.Style.SetMaxDimension(Dimension.Width, StyleSizeLength.Points(10f));
    rootChild0Node.Style.SetMinDimension(Dimension.Height, StyleSizeLength.Points(10f));
    rootChild0Node.Style.SetMaxDimension(Dimension.Height, StyleSizeLength.Points(10f));
    rootNode.InsertChild(rootChild0Node, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    measureCount.ShouldBe(0);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(10f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(10f);
  }

  public void dont_measure_when_min_equals_max_percentages()
  {
    FlexNode rootNode = new();
    rootNode.Style.AlignItems = Align.FlexStart;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    int measureCount = 0;

    FlexNode rootChild0Node = new();
    rootChild0Node.SetMeasureFunc((node, width, widthMeasureMode, height, heightMeasureMode) =>
    {
      measureCount++;
      return new YGSize(10, 10);
    });
    rootChild0Node.Style.SetMinDimension(Dimension.Width, StyleSizeLength.Percent(10f));
    rootChild0Node.Style.SetMaxDimension(Dimension.Width, StyleSizeLength.Percent(10f));
    rootChild0Node.Style.SetMinDimension(Dimension.Height, StyleSizeLength.Percent(10f));
    rootChild0Node.Style.SetMaxDimension(Dimension.Height, StyleSizeLength.Percent(10f));
    rootNode.InsertChild(rootChild0Node, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    measureCount.ShouldBe(0);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(10f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(10f);
  }

  public void measure_nodes_with_margin_auto_and_stretch()
  {
    FlexNode rootNode = new();
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(500f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(500f));

    FlexNode rootChild0Node = new();
    rootChild0Node.SetMeasureFunc((node, width, widthMeasureMode, height, heightMeasureMode) => new YGSize(10, 10));
    rootChild0Node.Style.SetMargin(Edge.Left, StyleLength.Auto);
    rootNode.InsertChild(rootChild0Node, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(490f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(10f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(10f);
  }

  public void dont_measure_when_min_equals_max_mixed_width_percent()
  {
    FlexNode rootNode = new();
    rootNode.Style.AlignItems = Align.FlexStart;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    int measureCount = 0;

    FlexNode rootChild0Node = new();
    rootChild0Node.SetMeasureFunc((node, width, widthMeasureMode, height, heightMeasureMode) =>
    {
      measureCount++;
      return new YGSize(10, 10);
    });
    rootChild0Node.Style.SetMinDimension(Dimension.Width, StyleSizeLength.Percent(10f));
    rootChild0Node.Style.SetMaxDimension(Dimension.Width, StyleSizeLength.Percent(10f));
    rootChild0Node.Style.SetMinDimension(Dimension.Height, StyleSizeLength.Points(10f));
    rootChild0Node.Style.SetMaxDimension(Dimension.Height, StyleSizeLength.Points(10f));
    rootNode.InsertChild(rootChild0Node, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    measureCount.ShouldBe(0);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(10f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(10f);
  }

  public void dont_measure_when_min_equals_max_mixed_height_percent()
  {
    FlexNode rootNode = new();
    rootNode.Style.AlignItems = Align.FlexStart;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    int measureCount = 0;

    FlexNode rootChild0Node = new();
    rootChild0Node.SetMeasureFunc((node, width, widthMeasureMode, height, heightMeasureMode) =>
    {
      measureCount++;
      return new YGSize(10, 10);
    });
    rootChild0Node.Style.SetMinDimension(Dimension.Width, StyleSizeLength.Points(10f));
    rootChild0Node.Style.SetMaxDimension(Dimension.Width, StyleSizeLength.Points(10f));
    rootChild0Node.Style.SetMinDimension(Dimension.Height, StyleSizeLength.Percent(10f));
    rootChild0Node.Style.SetMaxDimension(Dimension.Height, StyleSizeLength.Percent(10f));
    rootNode.InsertChild(rootChild0Node, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    measureCount.ShouldBe(0);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(10f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(10f);
  }

  public void measure_enough_size_should_be_in_single_line()
  {
    FlexNode rootNode = new();
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));

    FlexNode rootChild0Node = new();
    rootChild0Node.Style.AlignSelf = Align.FlexStart;
    rootChild0Node.SetMeasureFunc(SimulateWrappingText);

    rootNode.InsertChild(rootChild0Node, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(68f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(16f);
  }

  public void measure_not_enough_size_should_wrap()
  {
    FlexNode rootNode = new();
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(55f));

    FlexNode rootChild0Node = new();
    rootChild0Node.Style.AlignSelf = Align.FlexStart;
    rootChild0Node.SetMeasureFunc(SimulateWrappingText);
    rootNode.InsertChild(rootChild0Node, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(50f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(32f);
  }

  public void measure_zero_space_should_grow()
  {
    FlexNode rootNode = new();
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(200f));
    rootNode.Style.FlexDirection = FlexDirection.Column;
    rootNode.Style.FlexGrow = 0f;

    int measureCount = 0;

    FlexNode rootChild0Node = new();
    rootChild0Node.Style.FlexDirection = FlexDirection.Column;
    rootChild0Node.Style.SetPadding(Edge.All, StyleLength.Points(100f));
    rootChild0Node.SetMeasureFunc((node, width, widthMeasureMode, height, heightMeasureMode) =>
    {
      measureCount++;
      return new YGSize(10, 10);
    });

    rootNode.InsertChild(rootChild0Node, 0);

    CalculateLayout.Calculate(rootNode, 282f, float.NaN, Direction.LTR);

    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(282f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
  }

  public void measure_flex_direction_row_and_padding()
  {
    FlexConfig config = new();

    FlexNode rootNode = new(config);
    rootNode.Style.FlexDirection = FlexDirection.Row;
    rootNode.Style.SetPadding(Edge.Left, StyleLength.Points(25f));
    rootNode.Style.SetPadding(Edge.Top, StyleLength.Points(25f));
    rootNode.Style.SetPadding(Edge.Right, StyleLength.Points(25f));
    rootNode.Style.SetPadding(Edge.Bottom, StyleLength.Points(25f));
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(50f));

    FlexNode rootChild0Node = new(config);
    rootChild0Node.SetMeasureFunc(SimulateWrappingText);
    rootNode.InsertChild(rootChild0Node, 0);

    FlexNode rootChild1Node = new(config);
    rootChild1Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(5f));
    rootChild1Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(5f));
    rootNode.InsertChild(rootChild1Node, 1);
    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootNode.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootNode.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootNode.Layout.GetDimension(Dimension.Width).ShouldBe(50f);
    rootNode.Layout.GetDimension(Dimension.Height).ShouldBe(50f);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(25f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(25f);
    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(50f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(0f);

    rootChild1Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(75f);
    rootChild1Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(25f);
    rootChild1Node.Layout.GetDimension(Dimension.Width).ShouldBe(5f);
    rootChild1Node.Layout.GetDimension(Dimension.Height).ShouldBe(5f);
  }

  public void measure_flex_direction_column_and_padding()
  {
    FlexConfig config = new();

    FlexNode rootNode = new(config);
    rootNode.Style.SetMargin(Edge.Top, StyleLength.Points(20f));
    rootNode.Style.SetPadding(Edge.All, StyleLength.Points(25f));
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(50f));

    FlexNode rootChild0Node = new(config);
    rootChild0Node.SetMeasureFunc(SimulateWrappingText);
    rootNode.InsertChild(rootChild0Node, 0);

    FlexNode rootChild1Node = new(config);
    rootChild1Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(5f));
    rootChild1Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(5f));
    rootNode.InsertChild(rootChild1Node, 1);
    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootNode.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootNode.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(20f);
    rootNode.Layout.GetDimension(Dimension.Width).ShouldBe(50f);
    rootNode.Layout.GetDimension(Dimension.Height).ShouldBe(50f);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(25f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(25f);
    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(0f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(32f);

    rootChild1Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(25f);
    rootChild1Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(57f);
    rootChild1Node.Layout.GetDimension(Dimension.Width).ShouldBe(5f);
    rootChild1Node.Layout.GetDimension(Dimension.Height).ShouldBe(5f);
  }

  public void measure_flex_direction_row_no_padding()
  {
    FlexConfig config = new();

    FlexNode rootNode = new(config);
    rootNode.Style.FlexDirection = FlexDirection.Row;
    rootNode.Style.SetMargin(Edge.Top, StyleLength.Points(20f));
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(50f));

    FlexNode rootChild0Node = new(config);
    rootChild0Node.SetMeasureFunc(SimulateWrappingText);
    rootNode.InsertChild(rootChild0Node, 0);

    FlexNode rootChild1Node = new(config);
    rootChild1Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(5f));
    rootChild1Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(5f));
    rootNode.InsertChild(rootChild1Node, 1);
    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootNode.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootNode.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(20f);
    rootNode.Layout.GetDimension(Dimension.Width).ShouldBe(50f);
    rootNode.Layout.GetDimension(Dimension.Height).ShouldBe(50f);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(50f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(50f);

    rootChild1Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(50f);
    rootChild1Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootChild1Node.Layout.GetDimension(Dimension.Width).ShouldBe(5f);
    rootChild1Node.Layout.GetDimension(Dimension.Height).ShouldBe(5f);
  }

  public void measure_flex_direction_row_no_padding_align_items_flexstart()
  {
    FlexConfig config = new();

    FlexNode rootNode = new(config);
    rootNode.Style.FlexDirection = FlexDirection.Row;
    rootNode.Style.SetMargin(Edge.Top, StyleLength.Points(20f));
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(50f));
    rootNode.Style.AlignItems = Align.FlexStart;

    FlexNode rootChild0Node = new(config);
    rootChild0Node.SetMeasureFunc(SimulateWrappingText);
    rootNode.InsertChild(rootChild0Node, 0);

    FlexNode rootChild1Node = new(config);
    rootChild1Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(5f));
    rootChild1Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(5f));
    rootNode.InsertChild(rootChild1Node, 1);
    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootNode.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootNode.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(20f);
    rootNode.Layout.GetDimension(Dimension.Width).ShouldBe(50f);
    rootNode.Layout.GetDimension(Dimension.Height).ShouldBe(50f);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(50f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(32f);

    rootChild1Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(50f);
    rootChild1Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootChild1Node.Layout.GetDimension(Dimension.Width).ShouldBe(5f);
    rootChild1Node.Layout.GetDimension(Dimension.Height).ShouldBe(5f);
  }

  public void measure_with_fixed_size()
  {
    FlexConfig config = new();

    FlexNode rootNode = new(config);
    rootNode.Style.SetMargin(Edge.Top, StyleLength.Points(20f));
    rootNode.Style.SetPadding(Edge.All, StyleLength.Points(25f));
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(50f));

    FlexNode rootChild0Node = new(config);
    rootChild0Node.SetMeasureFunc(SimulateWrappingText);
    rootChild0Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(10f));
    rootChild0Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(10f));
    rootNode.InsertChild(rootChild0Node, 0);

    FlexNode rootChild1Node = new(config);
    rootChild1Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(5f));
    rootChild1Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(5f));
    rootNode.InsertChild(rootChild1Node, 1);
    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootNode.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootNode.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(20f);
    rootNode.Layout.GetDimension(Dimension.Width).ShouldBe(50f);
    rootNode.Layout.GetDimension(Dimension.Height).ShouldBe(50f);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(25f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(25f);
    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(10f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(10f);

    rootChild1Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(25f);
    rootChild1Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(35f);
    rootChild1Node.Layout.GetDimension(Dimension.Width).ShouldBe(5f);
    rootChild1Node.Layout.GetDimension(Dimension.Height).ShouldBe(5f);
  }

  public void measure_with_flex_shrink()
  {
    FlexConfig config = new();

    FlexNode rootNode = new(config);
    rootNode.Style.SetMargin(Edge.Top, StyleLength.Points(20f));
    rootNode.Style.SetPadding(Edge.All, StyleLength.Points(25f));
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(50f));

    FlexNode rootChild0Node = new(config);
    rootChild0Node.SetMeasureFunc(SimulateWrappingText);
    rootChild0Node.Style.FlexShrink = 1f;
    rootNode.InsertChild(rootChild0Node, 0);

    FlexNode rootChild1Node = new(config);
    rootChild1Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(5f));
    rootChild1Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(5f));
    rootNode.InsertChild(rootChild1Node, 1);
    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootNode.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootNode.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(20f);
    rootNode.Layout.GetDimension(Dimension.Width).ShouldBe(50f);
    rootNode.Layout.GetDimension(Dimension.Height).ShouldBe(50f);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(25f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(25f);
    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(0f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(0f);

    rootChild1Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(25f);
    rootChild1Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(25f);
    rootChild1Node.Layout.GetDimension(Dimension.Width).ShouldBe(5f);
    rootChild1Node.Layout.GetDimension(Dimension.Height).ShouldBe(5f);
  }

  public void measure_no_padding()
  {
    FlexConfig config = new();

    FlexNode rootNode = new(config);
    rootNode.Style.SetMargin(Edge.Top, StyleLength.Points(20f));
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(50f));

    FlexNode rootChild0Node = new(config);
    rootChild0Node.SetMeasureFunc(SimulateWrappingText);
    rootChild0Node.Style.FlexShrink = 1f;
    rootNode.InsertChild(rootChild0Node, 0);

    FlexNode rootChild1Node = new(config);
    rootChild1Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(5f));
    rootChild1Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(5f));
    rootNode.InsertChild(rootChild1Node, 1);
    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootNode.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootNode.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(20f);
    rootNode.Layout.GetDimension(Dimension.Width).ShouldBe(50f);
    rootNode.Layout.GetDimension(Dimension.Height).ShouldBe(50f);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(50f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(32f);

    rootChild1Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild1Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(32f);
    rootChild1Node.Layout.GetDimension(Dimension.Width).ShouldBe(5f);
    rootChild1Node.Layout.GetDimension(Dimension.Height).ShouldBe(5f);
  }

  public void cannot_add_child_to_node_with_measure_func()
  {
    FlexNode rootNode = new();
    rootNode.SetMeasureFunc((node, width, widthMeasureMode, height, heightMeasureMode) => new YGSize(10, 10));

    FlexNode rootChild0Node = new();
    Should.Throw<YogaAssertException>(() => rootNode.InsertChild(rootChild0Node, 0));
  }

  public void cannot_add_nonnull_measure_func_to_non_leaf_node()
  {
    FlexNode rootNode = new();
    FlexNode rootChild0Node = new();
    rootNode.InsertChild(rootChild0Node, 0);
    Should.Throw<YogaAssertException>(() =>
        rootNode.SetMeasureFunc((node, width, widthMeasureMode, height, heightMeasureMode) => new YGSize(10, 10)));
  }

  public void can_nullify_measure_func_on_any_node()
  {
    FlexNode rootNode = new();
    rootNode.InsertChild(new FlexNode(), 0);
    rootNode.SetMeasureFunc(null);
    rootNode.HasMeasureFunc.ShouldBeFalse();
  }

  public void cant_call_negative_measure()
  {
    FlexConfig config = new();

    FlexNode rootNode = new(config);
    rootNode.Style.FlexDirection = FlexDirection.Column;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(10f));

    FlexNode rootChild0Node = new(config);
    rootChild0Node.SetMeasureFunc(MeasureAssertNegative);
    rootChild0Node.Style.SetMargin(Edge.Top, StyleLength.Points(20f));
    rootNode.InsertChild(rootChild0Node, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);
  }

  public void cant_call_negative_measure_horizontal()
  {
    FlexConfig config = new();

    FlexNode rootNode = new(config);
    rootNode.Style.FlexDirection = FlexDirection.Row;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(10f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(20f));

    FlexNode rootChild0Node = new(config);
    rootChild0Node.SetMeasureFunc(MeasureAssertNegative);
    rootChild0Node.Style.SetMargin(Edge.Start, StyleLength.Points(20f));
    rootNode.InsertChild(rootChild0Node, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);
  }

  public void percent_with_text_node()
  {
    FlexConfig config = new();

    FlexNode rootNode = new(config);
    rootNode.Style.FlexDirection = FlexDirection.Row;
    rootNode.Style.JustifyContent = Justify.SpaceBetween;
    rootNode.Style.AlignItems = Align.Center;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(80f));

    FlexNode rootChild0Node = new(config);
    rootNode.InsertChild(rootChild0Node, 0);

    FlexNode rootChild1Node = new(config);
    rootChild1Node.SetMeasureFunc(Measure90x10);
    rootChild1Node.Style.SetMaxDimension(Dimension.Width, StyleSizeLength.Percent(50f));
    rootChild1Node.Style.SetPadding(Edge.Top, StyleLength.Percent(50f));
    rootNode.InsertChild(rootChild1Node, 1);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootNode.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootNode.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootNode.Layout.GetDimension(Dimension.Width).ShouldBe(100f);
    rootNode.Layout.GetDimension(Dimension.Height).ShouldBe(80f);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(40f);
    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(0f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(0f);

    rootChild1Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(50f);
    rootChild1Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(10f);
    rootChild1Node.Layout.GetDimension(Dimension.Width).ShouldBe(50f);
    rootChild1Node.Layout.GetDimension(Dimension.Height).ShouldBe(60f);
  }

  public void percent_margin_with_measure_func()
  {
    FlexConfig config = new();

    FlexNode rootNode = new(config);
    rootNode.Style.FlexDirection = FlexDirection.Row;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(500f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(500f));

    FlexNode rootChild0Node = new(config);
    rootChild0Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootChild0Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));
    rootChild0Node.Style.SetMargin(Edge.Top, StyleLength.Points(0f));
    rootChild0Node.SetMeasureFunc(Measure100x100);
    rootNode.InsertChild(rootChild0Node, 0);

    FlexNode rootChild1Node = new(config);
    rootChild1Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootChild1Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));
    rootChild1Node.Style.SetMargin(Edge.Top, StyleLength.Points(100f));
    rootChild1Node.SetMeasureFunc(Measure100x100);
    rootNode.InsertChild(rootChild1Node, 1);

    FlexNode rootChild2Node = new(config);
    rootChild2Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootChild2Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));
    rootChild2Node.Style.SetMargin(Edge.Top, StyleLength.Percent(10f));
    rootChild2Node.SetMeasureFunc(Measure100x100);
    rootNode.InsertChild(rootChild2Node, 2);

    FlexNode rootChild3Node = new(config);
    rootChild3Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootChild3Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));
    rootChild3Node.Style.SetMargin(Edge.Top, StyleLength.Percent(20f));
    rootChild3Node.SetMeasureFunc(Measure100x100);
    rootNode.InsertChild(rootChild3Node, 3);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootNode.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootNode.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootNode.Layout.GetDimension(Dimension.Width).ShouldBe(500f);
    rootNode.Layout.GetDimension(Dimension.Height).ShouldBe(500f);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(100f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(100f);

    rootChild1Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(100f);
    rootChild1Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(100f);
    rootChild1Node.Layout.GetDimension(Dimension.Width).ShouldBe(100f);
    rootChild1Node.Layout.GetDimension(Dimension.Height).ShouldBe(100f);

    rootChild2Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(200f);
    rootChild2Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(50f);
    rootChild2Node.Layout.GetDimension(Dimension.Width).ShouldBe(100f);
    rootChild2Node.Layout.GetDimension(Dimension.Height).ShouldBe(100f);

    rootChild3Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(300f);
    rootChild3Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(100f);
    rootChild3Node.Layout.GetDimension(Dimension.Width).ShouldBe(100f);
    rootChild3Node.Layout.GetDimension(Dimension.Height).ShouldBe(100f);
  }

  public void percent_padding_with_measure_func()
  {
    FlexConfig config = new();

    FlexNode rootNode = new(config);
    rootNode.Style.FlexDirection = FlexDirection.Row;
    rootNode.Style.AlignItems = Align.FlexStart;
    rootNode.Style.AlignContent = Align.FlexStart;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(500f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(500f));

    FlexNode rootChild0Node = new(config);
    rootChild0Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootChild0Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));
    rootChild0Node.Style.SetPadding(Edge.Top, StyleLength.Points(0f));
    rootChild0Node.SetMeasureFunc(Measure100x100);
    rootNode.InsertChild(rootChild0Node, 0);

    FlexNode rootChild1Node = new(config);
    rootChild1Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootChild1Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));
    rootChild1Node.Style.SetPadding(Edge.Top, StyleLength.Points(100f));
    rootChild1Node.SetMeasureFunc(Measure100x100);
    rootNode.InsertChild(rootChild1Node, 1);

    FlexNode rootChild2Node = new(config);
    rootChild2Node.Style.SetPadding(Edge.Top, StyleLength.Percent(10f));
    rootChild2Node.SetMeasureFunc(Measure100x100);
    rootNode.InsertChild(rootChild2Node, 2);

    FlexNode rootChild3Node = new(config);
    rootChild3Node.Style.SetPadding(Edge.Top, StyleLength.Percent(20f));
    rootChild3Node.SetMeasureFunc(Measure100x100);
    rootNode.InsertChild(rootChild3Node, 3);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootNode.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootNode.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootNode.Layout.GetDimension(Dimension.Width).ShouldBe(500f);
    rootNode.Layout.GetDimension(Dimension.Height).ShouldBe(500f);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(100f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(100f);

    rootChild1Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(100f);
    rootChild1Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootChild1Node.Layout.GetDimension(Dimension.Width).ShouldBe(100f);
    rootChild1Node.Layout.GetDimension(Dimension.Height).ShouldBe(100f);

    rootChild2Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(200f);
    rootChild2Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootChild2Node.Layout.GetDimension(Dimension.Width).ShouldBe(100f);
    rootChild2Node.Layout.GetDimension(Dimension.Height).ShouldBe(150f);

    rootChild3Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(300f);
    rootChild3Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootChild3Node.Layout.GetDimension(Dimension.Width).ShouldBe(100f);
    rootChild3Node.Layout.GetDimension(Dimension.Height).ShouldBe(200f);
  }

  public void percent_padding_and_percent_margin_with_measure_func()
  {
    FlexConfig config = new();

    FlexNode rootNode = new(config);
    rootNode.Style.FlexDirection = FlexDirection.Row;
    rootNode.Style.AlignItems = Align.FlexStart;
    rootNode.Style.AlignContent = Align.FlexStart;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(500f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(500f));

    FlexNode rootChild0Node = new(config);
    rootChild0Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootChild0Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));
    rootChild0Node.Style.SetPadding(Edge.Top, StyleLength.Points(0f));
    rootChild0Node.SetMeasureFunc(Measure100x100);
    rootNode.InsertChild(rootChild0Node, 0);

    FlexNode rootChild1Node = new(config);
    rootChild1Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootChild1Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));
    rootChild1Node.Style.SetPadding(Edge.Top, StyleLength.Points(100f));
    rootChild1Node.SetMeasureFunc(Measure100x100);
    rootNode.InsertChild(rootChild1Node, 1);

    FlexNode rootChild2Node = new(config);
    rootChild2Node.Style.SetPadding(Edge.Top, StyleLength.Percent(10f));
    rootChild2Node.Style.SetMargin(Edge.Top, StyleLength.Percent(10f));
    rootChild2Node.SetMeasureFunc(Measure100x100);
    rootNode.InsertChild(rootChild2Node, 2);

    FlexNode rootChild3Node = new(config);
    rootChild3Node.Style.SetPadding(Edge.Top, StyleLength.Percent(20f));
    rootChild3Node.Style.SetMargin(Edge.Top, StyleLength.Percent(20f));
    rootChild3Node.SetMeasureFunc(Measure100x100);
    rootNode.InsertChild(rootChild3Node, 3);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootNode.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootNode.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootNode.Layout.GetDimension(Dimension.Width).ShouldBe(500f);
    rootNode.Layout.GetDimension(Dimension.Height).ShouldBe(500f);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(100f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(100f);

    rootChild1Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(100f);
    rootChild1Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootChild1Node.Layout.GetDimension(Dimension.Width).ShouldBe(100f);
    rootChild1Node.Layout.GetDimension(Dimension.Height).ShouldBe(100f);

    rootChild2Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(200f);
    rootChild2Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(50f);
    rootChild2Node.Layout.GetDimension(Dimension.Width).ShouldBe(100f);
    rootChild2Node.Layout.GetDimension(Dimension.Height).ShouldBe(150f);

    rootChild3Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(300f);
    rootChild3Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(100f);
    rootChild3Node.Layout.GetDimension(Dimension.Width).ShouldBe(100f);
    rootChild3Node.Layout.GetDimension(Dimension.Height).ShouldBe(200f);
  }

  public void measure_content_box()
  {
    FlexNode rootNode = new();
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(200f));
    rootNode.Style.BoxSizing = BoxSizing.ContentBox;
    rootNode.Style.SetPadding(Edge.All, StyleLength.Points(5f));
    rootNode.Style.SetBorder(Edge.All, StyleLength.Points(10f));

    int measureCount = 0;

    FlexNode rootChild0Node = new();
    rootChild0Node.SetMeasureFunc((node, width, widthMeasureMode, height, heightMeasureMode) =>
    {
      measureCount++;
      return new YGSize(0.5f * width, 0.5f * height);
    });
    rootNode.InsertChild(rootChild0Node, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    measureCount.ShouldBe(1);

    rootNode.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootNode.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootNode.Layout.GetDimension(Dimension.Width).ShouldBe(130f);
    rootNode.Layout.GetDimension(Dimension.Height).ShouldBe(230f);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(15f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(15f);
    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(100f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(100f);
  }

  public void measure_border_box()
  {
    FlexNode rootNode = new();
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(200f));
    rootNode.Style.BoxSizing = BoxSizing.BorderBox;
    rootNode.Style.SetPadding(Edge.All, StyleLength.Points(5f));
    rootNode.Style.SetBorder(Edge.All, StyleLength.Points(10f));

    int measureCount = 0;

    FlexNode rootChild0Node = new();
    rootChild0Node.SetMeasureFunc((node, width, widthMeasureMode, height, heightMeasureMode) =>
    {
      measureCount++;
      return new YGSize(0.5f * width, 0.5f * height);
    });
    rootNode.InsertChild(rootChild0Node, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    measureCount.ShouldBe(1);

    rootNode.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootNode.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootNode.Layout.GetDimension(Dimension.Width).ShouldBe(100f);
    rootNode.Layout.GetDimension(Dimension.Height).ShouldBe(200f);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(15f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(15f);
    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(70f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(85f);
  }

  public void min_width_larger_than_width_propagates_to_auto_parent()
  {
    FlexNode rootNode = new();

    FlexNode rootChild0Node = new();
    rootChild0Node.Style.FlexDirection = FlexDirection.Row;
    rootChild0Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(50f));
    rootNode.InsertChild(rootChild0Node, 0);

    FlexNode rootChild0Child0Node = new();
    rootChild0Child0Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50f));
    rootChild0Child0Node.Style.SetMinDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootChild0Child0Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(50f));
    rootChild0Node.InsertChild(rootChild0Child0Node, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootNode.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootNode.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootNode.Layout.GetDimension(Dimension.Width).ShouldBe(100f);
    rootNode.Layout.GetDimension(Dimension.Height).ShouldBe(50f);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(100f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(50f);

    rootChild0Child0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild0Child0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootChild0Child0Node.Layout.GetDimension(Dimension.Width).ShouldBe(100f);
    rootChild0Child0Node.Layout.GetDimension(Dimension.Height).ShouldBe(50f);
  }
}
