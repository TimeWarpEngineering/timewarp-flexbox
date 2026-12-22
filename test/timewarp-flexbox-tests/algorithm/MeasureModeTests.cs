#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Hand-ported from yoga/tests/YGMeasureModeTest.cpp
#endregion

#region Design
// The C++ test intentionally returns width for both dimensions when the mode is not Undefined.
#endregion

namespace TimeWarp.Flexbox.Tests.Algorithm;

using FlexNode = TimeWarp.Flexbox.Node;

public class MeasureModeTests
{
  private readonly record struct MeasureConstraint(
      float Width,
      MeasureMode WidthMeasureMode,
      float Height,
      MeasureMode HeightMeasureMode);

  private static MeasureFunc Measure(List<MeasureConstraint> constraintList)
  {
    return (node, width, widthMeasureMode, height, heightMeasureMode) =>
    {
      constraintList.Add(new MeasureConstraint(width, widthMeasureMode, height, heightMeasureMode));

      return new YGSize(
              widthMeasureMode == MeasureMode.Undefined ? 10 : width,
              heightMeasureMode == MeasureMode.Undefined ? 10 : width);
    };
  }

  public void exactly_measure_stretched_child_column()
  {
    List<MeasureConstraint> constraintList = [];

    FlexNode rootNode = new();
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode rootChild0Node = new();
    rootChild0Node.SetMeasureFunc(Measure(constraintList));
    rootNode.InsertChild(rootChild0Node, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    constraintList.Count.ShouldBe(1);

    constraintList[0].Width.ShouldBe(100f);
    constraintList[0].WidthMeasureMode.ShouldBe(MeasureMode.Exactly);
  }

  public void exactly_measure_stretched_child_row()
  {
    List<MeasureConstraint> constraintList = [];

    FlexNode rootNode = new();
    rootNode.Style.FlexDirection = FlexDirection.Row;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode rootChild0Node = new();
    rootChild0Node.SetMeasureFunc(Measure(constraintList));
    rootNode.InsertChild(rootChild0Node, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    constraintList.Count.ShouldBe(1);

    constraintList[0].Height.ShouldBe(100f);
    constraintList[0].HeightMeasureMode.ShouldBe(MeasureMode.Exactly);
  }

  public void at_most_main_axis_column()
  {
    List<MeasureConstraint> constraintList = [];

    FlexNode rootNode = new();
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode rootChild0Node = new();
    rootChild0Node.SetMeasureFunc(Measure(constraintList));
    rootNode.InsertChild(rootChild0Node, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    constraintList.Count.ShouldBe(1);

    constraintList[0].Height.ShouldBe(100f);
    constraintList[0].HeightMeasureMode.ShouldBe(MeasureMode.AtMost);
  }

  public void at_most_cross_axis_column()
  {
    List<MeasureConstraint> constraintList = [];

    FlexNode rootNode = new();
    rootNode.Style.AlignItems = Align.FlexStart;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode rootChild0Node = new();
    rootChild0Node.SetMeasureFunc(Measure(constraintList));
    rootNode.InsertChild(rootChild0Node, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    constraintList.Count.ShouldBe(1);

    constraintList[0].Width.ShouldBe(100f);
    constraintList[0].WidthMeasureMode.ShouldBe(MeasureMode.AtMost);
  }

  public void at_most_main_axis_row()
  {
    List<MeasureConstraint> constraintList = [];

    FlexNode rootNode = new();
    rootNode.Style.FlexDirection = FlexDirection.Row;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode rootChild0Node = new();
    rootChild0Node.SetMeasureFunc(Measure(constraintList));
    rootNode.InsertChild(rootChild0Node, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    constraintList.Count.ShouldBe(1);

    constraintList[0].Width.ShouldBe(100f);
    constraintList[0].WidthMeasureMode.ShouldBe(MeasureMode.AtMost);
  }

  public void at_most_cross_axis_row()
  {
    List<MeasureConstraint> constraintList = [];

    FlexNode rootNode = new();
    rootNode.Style.FlexDirection = FlexDirection.Row;
    rootNode.Style.AlignItems = Align.FlexStart;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode rootChild0Node = new();
    rootChild0Node.SetMeasureFunc(Measure(constraintList));
    rootNode.InsertChild(rootChild0Node, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    constraintList.Count.ShouldBe(1);

    constraintList[0].Height.ShouldBe(100f);
    constraintList[0].HeightMeasureMode.ShouldBe(MeasureMode.AtMost);
  }

  public void flex_child()
  {
    List<MeasureConstraint> constraintList = [];

    FlexNode rootNode = new();
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode rootChild0Node = new();
    rootChild0Node.Style.FlexGrow = 1f;
    rootChild0Node.SetMeasureFunc(Measure(constraintList));
    rootNode.InsertChild(rootChild0Node, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    constraintList.Count.ShouldBe(2);

    constraintList[0].Height.ShouldBe(100f);
    constraintList[0].HeightMeasureMode.ShouldBe(MeasureMode.AtMost);

    constraintList[1].Height.ShouldBe(100f);
    constraintList[1].HeightMeasureMode.ShouldBe(MeasureMode.Exactly);
  }

  public void flex_child_with_flex_basis()
  {
    List<MeasureConstraint> constraintList = [];

    FlexNode rootNode = new();
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode rootChild0Node = new();
    rootChild0Node.Style.FlexGrow = 1f;
    rootChild0Node.Style.FlexBasis = StyleSizeLength.Points(0f);
    rootChild0Node.SetMeasureFunc(Measure(constraintList));
    rootNode.InsertChild(rootChild0Node, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    constraintList.Count.ShouldBe(1);

    constraintList[0].Height.ShouldBe(100f);
    constraintList[0].HeightMeasureMode.ShouldBe(MeasureMode.Exactly);
  }

  public void overflow_scroll_column()
  {
    List<MeasureConstraint> constraintList = [];

    FlexNode rootNode = new();
    rootNode.Style.AlignItems = Align.FlexStart;
    rootNode.Style.Overflow = Overflow.Scroll;
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));

    FlexNode rootChild0Node = new();
    rootChild0Node.SetMeasureFunc(Measure(constraintList));
    rootNode.InsertChild(rootChild0Node, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    constraintList.Count.ShouldBe(1);

    constraintList[0].Width.ShouldBe(100f);
    constraintList[0].WidthMeasureMode.ShouldBe(MeasureMode.AtMost);

    float.IsNaN(constraintList[0].Height).ShouldBeTrue();
    constraintList[0].HeightMeasureMode.ShouldBe(MeasureMode.Undefined);
  }

  public void overflow_scroll_row()
  {
    List<MeasureConstraint> constraintList = [];

    FlexNode rootNode = new();
    rootNode.Style.AlignItems = Align.FlexStart;
    rootNode.Style.FlexDirection = FlexDirection.Row;
    rootNode.Style.Overflow = Overflow.Scroll;
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));

    FlexNode rootChild0Node = new();
    rootChild0Node.SetMeasureFunc(Measure(constraintList));
    rootNode.InsertChild(rootChild0Node, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    constraintList.Count.ShouldBe(1);

    float.IsNaN(constraintList[0].Width).ShouldBeTrue();
    constraintList[0].WidthMeasureMode.ShouldBe(MeasureMode.Undefined);

    constraintList[0].Height.ShouldBe(100f);
    constraintList[0].HeightMeasureMode.ShouldBe(MeasureMode.AtMost);
  }
}
