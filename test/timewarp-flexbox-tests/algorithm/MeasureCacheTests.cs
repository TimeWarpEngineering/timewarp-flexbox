#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Hand-ported from yoga/tests/YGMeasureCacheTest.cpp
#endregion

namespace TimeWarp.Flexbox.Tests.Algorithm;

using FlexNode = TimeWarp.Flexbox.Node;

/// <summary>
/// Tests for measure caching, ported from YGMeasureCacheTest.cpp.
/// </summary>
public class MeasureCacheTests
{
  private static MeasureFunc MeasureMax(Counter counter)
  {
    return (node, width, widthMode, height, heightMode) =>
    {
      counter.Count++;

      return new YGSize(
              widthMode == MeasureMode.Undefined ? 10 : width,
              heightMode == MeasureMode.Undefined ? 10 : height);
    };
  }

  private static MeasureFunc MeasureMin(Counter counter)
  {
    return (node, width, widthMode, height, heightMode) =>
    {
      counter.Count++;
      return new YGSize(
              widthMode == MeasureMode.Undefined ||
                      (widthMode == MeasureMode.AtMost && width > 10)
                  ? 10
                  : width,
              heightMode == MeasureMode.Undefined ||
                      (heightMode == MeasureMode.AtMost && height > 10)
                  ? 10
                  : height);
    };
  }

  private static MeasureFunc Measure84x49(Counter counter)
  {
    return (node, width, widthMode, height, heightMode) =>
    {
      counter.Count++;

      return new YGSize(84f, 49f);
    };
  }

  private sealed class Counter
  {
    public int Count;
  }

  public void measure_once_single_flexible_child()
  {
    FlexNode rootNode = new();
    rootNode.Style.FlexDirection = FlexDirection.Row;
    rootNode.Style.AlignItems = Align.FlexStart;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode rootChild0Node = new();
    Counter measureCountCounter = new();
    rootChild0Node.SetMeasureFunc(MeasureMax(measureCountCounter));
    rootChild0Node.Style.FlexGrow = 1f;
    rootNode.InsertChild(rootChild0Node, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    measureCountCounter.Count.ShouldBe(1);
  }

  public void remeasure_with_same_exact_width_larger_than_needed_height()
  {
    FlexNode rootNode = new();

    FlexNode rootChild0Node = new();
    Counter measureCountCounter = new();
    rootChild0Node.SetMeasureFunc(MeasureMin(measureCountCounter));
    rootNode.InsertChild(rootChild0Node, 0);

    CalculateLayout.Calculate(rootNode, 100f, 100f, Direction.LTR);
    CalculateLayout.Calculate(rootNode, 100f, 50f, Direction.LTR);

    measureCountCounter.Count.ShouldBe(1);
  }

  public void remeasure_with_same_atmost_width_larger_than_needed_height()
  {
    FlexNode rootNode = new();
    rootNode.Style.AlignItems = Align.FlexStart;

    FlexNode rootChild0Node = new();
    Counter measureCountCounter = new();
    rootChild0Node.SetMeasureFunc(MeasureMin(measureCountCounter));
    rootNode.InsertChild(rootChild0Node, 0);

    CalculateLayout.Calculate(rootNode, 100f, 100f, Direction.LTR);
    CalculateLayout.Calculate(rootNode, 100f, 50f, Direction.LTR);

    measureCountCounter.Count.ShouldBe(1);
  }

  public void remeasure_with_computed_width_larger_than_needed_height()
  {
    FlexNode rootNode = new();
    rootNode.Style.AlignItems = Align.FlexStart;

    FlexNode rootChild0Node = new();
    Counter measureCountCounter = new();
    rootChild0Node.SetMeasureFunc(MeasureMin(measureCountCounter));
    rootNode.InsertChild(rootChild0Node, 0);

    CalculateLayout.Calculate(rootNode, 100f, 100f, Direction.LTR);
    rootNode.Style.AlignItems = Align.Stretch;
    CalculateLayout.Calculate(rootNode, 10f, 50f, Direction.LTR);

    measureCountCounter.Count.ShouldBe(1);
  }

  public void remeasure_with_atmost_computed_width_undefined_height()
  {
    FlexNode rootNode = new();
    rootNode.Style.AlignItems = Align.FlexStart;

    FlexNode rootChild0Node = new();
    Counter measureCountCounter = new();
    rootChild0Node.SetMeasureFunc(MeasureMin(measureCountCounter));
    rootNode.InsertChild(rootChild0Node, 0);

    CalculateLayout.Calculate(rootNode, 100f, float.NaN, Direction.LTR);
    CalculateLayout.Calculate(rootNode, 10f, float.NaN, Direction.LTR);

    measureCountCounter.Count.ShouldBe(1);
  }

  public void remeasure_with_already_measured_value_smaller_but_still_float_equal()
  {
    Counter measureCountCounter = new();

    FlexNode rootNode = new();
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(288f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(288f));
    rootNode.Style.FlexDirection = FlexDirection.Row;

    FlexNode rootChild0Node = new();
    rootChild0Node.Style.SetPadding(Edge.All, StyleLength.Points(2.88f));
    rootChild0Node.Style.FlexDirection = FlexDirection.Row;
    rootNode.InsertChild(rootChild0Node, 0);

    FlexNode rootChild0Child0Node = new();
    rootChild0Child0Node.SetMeasureFunc(Measure84x49(measureCountCounter));
    rootChild0Node.InsertChild(rootChild0Child0Node, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    measureCountCounter.Count.ShouldBe(1);
  }
}
