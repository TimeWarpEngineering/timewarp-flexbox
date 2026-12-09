#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Hand-ported from yoga/tests/YGAspectRatioTest.cpp
#endregion

namespace TimeWarp.Flexbox.Tests.Algorithm;

using FlexConfig = TimeWarp.Flexbox.Config;
using FlexNode = TimeWarp.Flexbox.Node;

/// <summary>
/// Hand-written aspect ratio tests, ported from YGAspectRatioTest.cpp.
/// </summary>
public class AspectRatioTests
{
  private static YGSize Measure(FlexNode node, float width, MeasureMode widthMeasureMode, float height, MeasureMode heightMeasureMode)
  {
    return new YGSize(
        widthMeasureMode == MeasureMode.Exactly ? width : 50,
        heightMeasureMode == MeasureMode.Exactly ? height : 50);
  }

  public void aspect_ratio_cross_defined()
  {
    FlexNode rootNode = new();
    rootNode.Style.AlignItems = Align.FlexStart;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode rootChild0Node = new();
    rootChild0Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50f));
    rootChild0Node.Style.AspectRatio = 1f;
    rootNode.InsertChild(rootChild0Node, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(50f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(50f);
  }

  public void aspect_ratio_main_defined()
  {
    FlexNode rootNode = new();
    rootNode.Style.AlignItems = Align.FlexStart;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode rootChild0Node = new();
    rootChild0Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(50f));
    rootChild0Node.Style.AspectRatio = 1f;
    rootNode.InsertChild(rootChild0Node, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(50f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(50f);
  }

  public void aspect_ratio_both_dimensions_defined_row()
  {
    FlexNode rootNode = new();
    rootNode.Style.FlexDirection = FlexDirection.Row;
    rootNode.Style.AlignItems = Align.FlexStart;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode rootChild0Node = new();
    rootChild0Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootChild0Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(50f));
    rootChild0Node.Style.AspectRatio = 1f;
    rootNode.InsertChild(rootChild0Node, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(100f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(100f);
  }

  public void aspect_ratio_both_dimensions_defined_column()
  {
    FlexNode rootNode = new();
    rootNode.Style.AlignItems = Align.FlexStart;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode rootChild0Node = new();
    rootChild0Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootChild0Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(50f));
    rootChild0Node.Style.AspectRatio = 1f;
    rootNode.InsertChild(rootChild0Node, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(50f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(50f);
  }

  public void aspect_ratio_align_stretch()
  {
    FlexNode rootNode = new();
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode rootChild0Node = new();
    rootChild0Node.Style.AspectRatio = 1f;
    rootNode.InsertChild(rootChild0Node, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(100f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(100f);
  }

  public void aspect_ratio_flex_grow()
  {
    FlexNode rootNode = new();
    rootNode.Style.AlignItems = Align.FlexStart;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode rootChild0Node = new();
    rootChild0Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(50f));
    rootChild0Node.Style.FlexGrow = 1f;
    rootChild0Node.Style.AspectRatio = 1f;
    rootNode.InsertChild(rootChild0Node, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(100f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(100f);
  }

  public void aspect_ratio_flex_shrink()
  {
    FlexNode rootNode = new();
    rootNode.Style.AlignItems = Align.FlexStart;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode rootChild0Node = new();
    rootChild0Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(150f));
    rootChild0Node.Style.FlexShrink = 1f;
    rootChild0Node.Style.AspectRatio = 1f;
    rootNode.InsertChild(rootChild0Node, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(100f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(100f);
  }

  public void aspect_ratio_flex_shrink_2()
  {
    FlexNode rootNode = new();
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode rootChild0Node = new();
    rootChild0Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Percent(100f));
    rootChild0Node.Style.FlexShrink = 1f;
    rootChild0Node.Style.AspectRatio = 1f;
    rootNode.InsertChild(rootChild0Node, 0);

    FlexNode rootChild1Node = new();
    rootChild1Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Percent(100f));
    rootChild1Node.Style.FlexShrink = 1f;
    rootChild1Node.Style.AspectRatio = 1f;
    rootNode.InsertChild(rootChild1Node, 1);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(50f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(50f);

    rootChild1Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild1Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(50f);
    rootChild1Node.Layout.GetDimension(Dimension.Width).ShouldBe(50f);
    rootChild1Node.Layout.GetDimension(Dimension.Height).ShouldBe(50f);
  }

  public void aspect_ratio_basis()
  {
    FlexNode rootNode = new();
    rootNode.Style.AlignItems = Align.FlexStart;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode rootChild0Node = new();
    rootChild0Node.Style.FlexBasis = StyleSizeLength.Points(50f);
    rootChild0Node.Style.AspectRatio = 1f;
    rootNode.InsertChild(rootChild0Node, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(50f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(50f);
  }

  public void aspect_ratio_absolute_layout_width_defined()
  {
    FlexNode rootNode = new();
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode rootChild0Node = new();
    rootChild0Node.Style.PositionType = PositionType.Absolute;
    rootChild0Node.Style.SetPosition(Edge.Left, StyleLength.Points(0f));
    rootChild0Node.Style.SetPosition(Edge.Top, StyleLength.Points(0f));
    rootChild0Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50f));
    rootChild0Node.Style.AspectRatio = 1f;
    rootNode.InsertChild(rootChild0Node, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(50f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(50f);
  }

  public void aspect_ratio_absolute_layout_height_defined()
  {
    FlexNode rootNode = new();
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode rootChild0Node = new();
    rootChild0Node.Style.PositionType = PositionType.Absolute;
    rootChild0Node.Style.SetPosition(Edge.Left, StyleLength.Points(0f));
    rootChild0Node.Style.SetPosition(Edge.Top, StyleLength.Points(0f));
    rootChild0Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(50f));
    rootChild0Node.Style.AspectRatio = 1f;
    rootNode.InsertChild(rootChild0Node, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(50f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(50f);
  }

  public void aspect_ratio_with_max_cross_defined()
  {
    FlexNode rootNode = new();
    rootNode.Style.AlignItems = Align.FlexStart;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode rootChild0Node = new();
    rootChild0Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(50f));
    rootChild0Node.Style.SetMaxDimension(Dimension.Width, StyleSizeLength.Points(40f));
    rootChild0Node.Style.AspectRatio = 1f;
    rootNode.InsertChild(rootChild0Node, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(40f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(50f);
  }

  public void aspect_ratio_with_max_main_defined()
  {
    FlexNode rootNode = new();
    rootNode.Style.AlignItems = Align.FlexStart;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode rootChild0Node = new();
    rootChild0Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50f));
    rootChild0Node.Style.SetMaxDimension(Dimension.Height, StyleSizeLength.Points(40f));
    rootChild0Node.Style.AspectRatio = 1f;
    rootNode.InsertChild(rootChild0Node, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(40f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(40f);
  }

  public void aspect_ratio_with_min_cross_defined()
  {
    FlexNode rootNode = new();
    rootNode.Style.AlignItems = Align.FlexStart;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode rootChild0Node = new();
    rootChild0Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(30f));
    rootChild0Node.Style.SetMinDimension(Dimension.Width, StyleSizeLength.Points(40f));
    rootChild0Node.Style.AspectRatio = 1f;
    rootNode.InsertChild(rootChild0Node, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(40f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(30f);
  }

  public void aspect_ratio_with_min_main_defined()
  {
    FlexNode rootNode = new();
    rootNode.Style.AlignItems = Align.FlexStart;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode rootChild0Node = new();
    rootChild0Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(30f));
    rootChild0Node.Style.SetMinDimension(Dimension.Height, StyleSizeLength.Points(40f));
    rootChild0Node.Style.AspectRatio = 1f;
    rootNode.InsertChild(rootChild0Node, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(40f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(40f);
  }

  public void aspect_ratio_double_cross()
  {
    FlexNode rootNode = new();
    rootNode.Style.AlignItems = Align.FlexStart;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode rootChild0Node = new();
    rootChild0Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(50f));
    rootChild0Node.Style.AspectRatio = 2f;
    rootNode.InsertChild(rootChild0Node, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(100f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(50f);
  }

  public void aspect_ratio_half_cross()
  {
    FlexNode rootNode = new();
    rootNode.Style.AlignItems = Align.FlexStart;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode rootChild0Node = new();
    rootChild0Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));
    rootChild0Node.Style.AspectRatio = 0.5f;
    rootNode.InsertChild(rootChild0Node, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(50f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(100f);
  }

  public void aspect_ratio_double_main()
  {
    FlexNode rootNode = new();
    rootNode.Style.AlignItems = Align.FlexStart;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode rootChild0Node = new();
    rootChild0Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50f));
    rootChild0Node.Style.AspectRatio = 0.5f;
    rootNode.InsertChild(rootChild0Node, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(50f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(100f);
  }

  public void aspect_ratio_half_main()
  {
    FlexNode rootNode = new();
    rootNode.Style.AlignItems = Align.FlexStart;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode rootChild0Node = new();
    rootChild0Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootChild0Node.Style.AspectRatio = 2f;
    rootNode.InsertChild(rootChild0Node, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(100f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(50f);
  }

  public void aspect_ratio_with_measure_func()
  {
    FlexNode rootNode = new();
    rootNode.Style.AlignItems = Align.FlexStart;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode rootChild0Node = new();
    rootChild0Node.SetMeasureFunc(Measure);
    rootChild0Node.Style.AspectRatio = 1f;
    rootNode.InsertChild(rootChild0Node, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(50f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(50f);
  }

  public void aspect_ratio_width_height_flex_grow_row()
  {
    FlexNode rootNode = new();
    rootNode.Style.FlexDirection = FlexDirection.Row;
    rootNode.Style.AlignItems = Align.FlexStart;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(200f));

    FlexNode rootChild0Node = new();
    rootChild0Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50f));
    rootChild0Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(50f));
    rootChild0Node.Style.FlexGrow = 1f;
    rootChild0Node.Style.AspectRatio = 1f;
    rootNode.InsertChild(rootChild0Node, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(100f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(100f);
  }

  public void aspect_ratio_width_height_flex_grow_column()
  {
    FlexNode rootNode = new();
    rootNode.Style.AlignItems = Align.FlexStart;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(200f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode rootChild0Node = new();
    rootChild0Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50f));
    rootChild0Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(50f));
    rootChild0Node.Style.FlexGrow = 1f;
    rootChild0Node.Style.AspectRatio = 1f;
    rootNode.InsertChild(rootChild0Node, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(100f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(100f);
  }

  public void aspect_ratio_height_as_flex_basis()
  {
    FlexNode rootNode = new();
    rootNode.Style.AlignItems = Align.FlexStart;
    rootNode.Style.FlexDirection = FlexDirection.Row;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(200f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(200f));

    FlexNode rootChild0Node = new();
    rootChild0Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(50f));
    rootChild0Node.Style.FlexGrow = 1f;
    rootChild0Node.Style.AspectRatio = 1f;
    rootNode.InsertChild(rootChild0Node, 0);

    FlexNode rootChild1Node = new();
    rootChild1Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));
    rootChild1Node.Style.FlexGrow = 1f;
    rootChild1Node.Style.AspectRatio = 1f;
    rootNode.InsertChild(rootChild1Node, 1);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(75f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(75f);

    rootChild1Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(75f);
    rootChild1Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootChild1Node.Layout.GetDimension(Dimension.Width).ShouldBe(125f);
    rootChild1Node.Layout.GetDimension(Dimension.Height).ShouldBe(125f);
  }

  public void aspect_ratio_width_as_flex_basis()
  {
    FlexNode rootNode = new();
    rootNode.Style.AlignItems = Align.FlexStart;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(200f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(200f));

    FlexNode rootChild0Node = new();
    rootChild0Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50f));
    rootChild0Node.Style.FlexGrow = 1f;
    rootChild0Node.Style.AspectRatio = 1f;
    rootNode.InsertChild(rootChild0Node, 0);

    FlexNode rootChild1Node = new();
    rootChild1Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootChild1Node.Style.FlexGrow = 1f;
    rootChild1Node.Style.AspectRatio = 1f;
    rootNode.InsertChild(rootChild1Node, 1);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(75f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(75f);

    rootChild1Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild1Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(75f);
    rootChild1Node.Layout.GetDimension(Dimension.Width).ShouldBe(125f);
    rootChild1Node.Layout.GetDimension(Dimension.Height).ShouldBe(125f);
  }

  public void aspect_ratio_overrides_flex_grow_row()
  {
    FlexNode rootNode = new();
    rootNode.Style.AlignItems = Align.FlexStart;
    rootNode.Style.FlexDirection = FlexDirection.Row;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode rootChild0Node = new();
    rootChild0Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50f));
    rootChild0Node.Style.FlexGrow = 1f;
    rootChild0Node.Style.AspectRatio = 0.5f;
    rootNode.InsertChild(rootChild0Node, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(100f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(200f);
  }

  public void aspect_ratio_overrides_flex_grow_column()
  {
    FlexNode rootNode = new();
    rootNode.Style.AlignItems = Align.FlexStart;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode rootChild0Node = new();
    rootChild0Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(50f));
    rootChild0Node.Style.FlexGrow = 1f;
    rootChild0Node.Style.AspectRatio = 2f;
    rootNode.InsertChild(rootChild0Node, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(200f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(100f);
  }

  public void aspect_ratio_left_right_absolute()
  {
    FlexNode rootNode = new();
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode rootChild0Node = new();
    rootChild0Node.Style.PositionType = PositionType.Absolute;
    rootChild0Node.Style.SetPosition(Edge.Left, StyleLength.Points(10f));
    rootChild0Node.Style.SetPosition(Edge.Top, StyleLength.Points(10f));
    rootChild0Node.Style.SetPosition(Edge.Right, StyleLength.Points(10f));
    rootChild0Node.Style.AspectRatio = 1f;
    rootNode.InsertChild(rootChild0Node, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(10f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(10f);
    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(80f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(80f);
  }

  public void aspect_ratio_top_bottom_absolute()
  {
    FlexNode rootNode = new();
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode rootChild0Node = new();
    rootChild0Node.Style.PositionType = PositionType.Absolute;
    rootChild0Node.Style.SetPosition(Edge.Left, StyleLength.Points(10f));
    rootChild0Node.Style.SetPosition(Edge.Top, StyleLength.Points(10f));
    rootChild0Node.Style.SetPosition(Edge.Bottom, StyleLength.Points(10f));
    rootChild0Node.Style.AspectRatio = 1f;
    rootNode.InsertChild(rootChild0Node, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(10f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(10f);
    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(80f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(80f);
  }

  public void aspect_ratio_width_overrides_align_stretch_row()
  {
    FlexNode rootNode = new();
    rootNode.Style.FlexDirection = FlexDirection.Row;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode rootChild0Node = new();
    rootChild0Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50f));
    rootChild0Node.Style.AspectRatio = 1f;
    rootNode.InsertChild(rootChild0Node, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(50f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(50f);
  }

  public void aspect_ratio_height_overrides_align_stretch_column()
  {
    FlexNode rootNode = new();
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode rootChild0Node = new();
    rootChild0Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(50f));
    rootChild0Node.Style.AspectRatio = 1f;
    rootNode.InsertChild(rootChild0Node, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(50f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(50f);
  }

  public void aspect_ratio_allow_child_overflow_parent_size()
  {
    FlexNode rootNode = new();
    rootNode.Style.AlignItems = Align.FlexStart;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));

    FlexNode rootChild0Node = new();
    rootChild0Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(50f));
    rootChild0Node.Style.AspectRatio = 4f;
    rootNode.InsertChild(rootChild0Node, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootNode.Layout.GetDimension(Dimension.Width).ShouldBe(100f);
    rootNode.Layout.GetDimension(Dimension.Height).ShouldBe(50f);

    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(200f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(50f);
  }

  public void aspect_ratio_defined_main_with_margin()
  {
    FlexNode rootNode = new();
    rootNode.Style.AlignItems = Align.Center;
    rootNode.Style.JustifyContent = Justify.Center;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode rootChild0Node = new();
    rootChild0Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(50f));
    rootChild0Node.Style.AspectRatio = 1f;
    rootChild0Node.Style.SetMargin(Edge.Left, StyleLength.Points(10f));
    rootChild0Node.Style.SetMargin(Edge.Right, StyleLength.Points(10f));
    rootNode.InsertChild(rootChild0Node, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootNode.Layout.GetDimension(Dimension.Width).ShouldBe(100f);
    rootNode.Layout.GetDimension(Dimension.Height).ShouldBe(100f);

    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(50f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(50f);
  }

  public void aspect_ratio_defined_cross_with_margin()
  {
    FlexNode rootNode = new();
    rootNode.Style.AlignItems = Align.Center;
    rootNode.Style.JustifyContent = Justify.Center;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode rootChild0Node = new();
    rootChild0Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50f));
    rootChild0Node.Style.AspectRatio = 1f;
    rootChild0Node.Style.SetMargin(Edge.Left, StyleLength.Points(10f));
    rootChild0Node.Style.SetMargin(Edge.Right, StyleLength.Points(10f));
    rootNode.InsertChild(rootChild0Node, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootNode.Layout.GetDimension(Dimension.Width).ShouldBe(100f);
    rootNode.Layout.GetDimension(Dimension.Height).ShouldBe(100f);

    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(50f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(50f);
  }

  public void aspect_ratio_defined_cross_with_main_margin()
  {
    FlexNode rootNode = new();
    rootNode.Style.AlignItems = Align.Center;
    rootNode.Style.JustifyContent = Justify.Center;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode rootChild0Node = new();
    rootChild0Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50f));
    rootChild0Node.Style.AspectRatio = 1f;
    rootChild0Node.Style.SetMargin(Edge.Top, StyleLength.Points(10f));
    rootChild0Node.Style.SetMargin(Edge.Bottom, StyleLength.Points(10f));
    rootNode.InsertChild(rootChild0Node, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootNode.Layout.GetDimension(Dimension.Width).ShouldBe(100f);
    rootNode.Layout.GetDimension(Dimension.Height).ShouldBe(100f);

    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(50f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(50f);
  }

  public void aspect_ratio_should_prefer_explicit_height()
  {
    FlexConfig config = new() { UseWebDefaults = true };

    FlexNode rootNode = new(config);
    rootNode.Style.FlexDirection = FlexDirection.Column;

    FlexNode rootChild0Node = new(config);
    rootChild0Node.Style.FlexDirection = FlexDirection.Column;
    rootNode.InsertChild(rootChild0Node, 0);

    FlexNode rootChild0Child0Node = new(config);
    rootChild0Child0Node.Style.FlexDirection = FlexDirection.Column;
    rootChild0Child0Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));
    rootChild0Child0Node.Style.AspectRatio = 2f;
    rootChild0Node.InsertChild(rootChild0Child0Node, 0);

    CalculateLayout.Calculate(rootNode, 100, 200, Direction.LTR);

    rootNode.Layout.GetDimension(Dimension.Width).ShouldBe(100f);
    rootNode.Layout.GetDimension(Dimension.Height).ShouldBe(200f);

    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(100f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(100f);

    rootChild0Child0Node.Layout.GetDimension(Dimension.Width).ShouldBe(200f);
    rootChild0Child0Node.Layout.GetDimension(Dimension.Height).ShouldBe(100f);
  }

  public void aspect_ratio_should_prefer_explicit_width()
  {
    FlexConfig config = new() { UseWebDefaults = true };

    FlexNode rootNode = new(config);
    rootNode.Style.FlexDirection = FlexDirection.Row;

    FlexNode rootChild0Node = new(config);
    rootChild0Node.Style.FlexDirection = FlexDirection.Row;
    rootNode.InsertChild(rootChild0Node, 0);

    FlexNode rootChild0Child0Node = new(config);
    rootChild0Child0Node.Style.FlexDirection = FlexDirection.Row;
    rootChild0Child0Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootChild0Child0Node.Style.AspectRatio = 0.5f;
    rootChild0Node.InsertChild(rootChild0Child0Node, 0);

    CalculateLayout.Calculate(rootNode, 200, 100, Direction.LTR);

    rootNode.Layout.GetDimension(Dimension.Width).ShouldBe(200f);
    rootNode.Layout.GetDimension(Dimension.Height).ShouldBe(100f);

    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(100f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(100f);

    rootChild0Child0Node.Layout.GetDimension(Dimension.Width).ShouldBe(100f);
    rootChild0Child0Node.Layout.GetDimension(Dimension.Height).ShouldBe(200f);
  }

  public void aspect_ratio_should_prefer_flexed_dimension()
  {
    FlexConfig config = new() { UseWebDefaults = true };

    FlexNode rootNode = new(config);

    FlexNode rootChild0Node = new(config);
    rootChild0Node.Style.FlexDirection = FlexDirection.Column;
    rootChild0Node.Style.AspectRatio = 2f;
    rootChild0Node.Style.FlexGrow = 1f;
    rootNode.InsertChild(rootChild0Node, 0);

    FlexNode rootChild0Child0Node = new(config);
    rootChild0Child0Node.Style.AspectRatio = 4f;
    rootChild0Child0Node.Style.FlexGrow = 1f;
    rootChild0Node.InsertChild(rootChild0Child0Node, 0);

    CalculateLayout.Calculate(rootNode, 100, 100, Direction.LTR);

    rootNode.Layout.GetDimension(Dimension.Width).ShouldBe(100f);
    rootNode.Layout.GetDimension(Dimension.Height).ShouldBe(100f);

    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(100f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(50f);

    rootChild0Child0Node.Layout.GetDimension(Dimension.Width).ShouldBe(200f);
    rootChild0Child0Node.Layout.GetDimension(Dimension.Height).ShouldBe(50f);
  }
}
