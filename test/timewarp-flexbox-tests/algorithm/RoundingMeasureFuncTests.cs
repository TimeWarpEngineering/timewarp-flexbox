#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Hand-ported from yoga/tests/YGRoundingMeasureFuncTest.cpp
#endregion

namespace TimeWarp.Flexbox.Tests.Algorithm;

using FlexConfig = TimeWarp.Flexbox.Config;
using FlexNode = TimeWarp.Flexbox.Node;

public class RoundingMeasureFuncTests
{
  private static YGSize MeasureFloor(FlexNode node, float width, MeasureMode widthMeasureMode, float height, MeasureMode heightMeasureMode)
  {
    return new YGSize(10.2f, 10.2f);
  }

  private static YGSize MeasureCeil(FlexNode node, float width, MeasureMode widthMeasureMode, float height, MeasureMode heightMeasureMode)
  {
    return new YGSize(10.5f, 10.5f);
  }

  private static YGSize MeasureFractial(FlexNode node, float width, MeasureMode widthMeasureMode, float height, MeasureMode heightMeasureMode)
  {
    return new YGSize(0.5f, 0.5f);
  }

  public void rounding_feature_with_custom_measure_func_floor()
  {
    FlexConfig config = new();
    FlexNode rootNode = new(config);

    FlexNode rootChild0Node = new(config);
    rootChild0Node.SetMeasureFunc(MeasureFloor);
    rootNode.InsertChild(rootChild0Node, 0);

    config = new() { PointScaleFactor = 0.0f };
    rootNode.SetConfig(config);
    rootChild0Node.SetConfig(config);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.RTL);

    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(10.2f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(10.2f);

    config = new() { PointScaleFactor = 1.0f };
    rootNode.SetConfig(config);
    rootChild0Node.SetConfig(config);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(11f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(11f);

    config = new() { PointScaleFactor = 2.0f };
    rootNode.SetConfig(config);
    rootChild0Node.SetConfig(config);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.RTL);

    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(10.5f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(10.5f);

    config = new() { PointScaleFactor = 4.0f };
    rootNode.SetConfig(config);
    rootChild0Node.SetConfig(config);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(10.25f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(10.25f);

    config = new() { PointScaleFactor = 1.0f / 3.0f };
    rootNode.SetConfig(config);
    rootChild0Node.SetConfig(config);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.RTL);

    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(12.0f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(12.0f);
  }

  public void rounding_feature_with_custom_measure_func_ceil()
  {
    FlexConfig config = new();
    FlexNode rootNode = new(config);

    FlexNode rootChild0Node = new(config);
    rootChild0Node.SetMeasureFunc(MeasureCeil);
    rootNode.InsertChild(rootChild0Node, 0);

    config = new() { PointScaleFactor = 1.0f };
    rootNode.SetConfig(config);
    rootChild0Node.SetConfig(config);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(11f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(11f);
  }

  public void rounding_feature_with_custom_measure_and_fractial_matching_scale()
  {
    FlexConfig config = new();
    FlexNode rootNode = new(config);
    rootNode.Style.PositionType = PositionType.Absolute;

    FlexNode rootChild0Node = new(config);
    rootChild0Node.Style.SetPosition(Edge.Left, StyleLength.Points(73.625f));
    rootChild0Node.Style.PositionType = PositionType.Relative;
    rootChild0Node.SetMeasureFunc(MeasureFractial);
    rootNode.InsertChild(rootChild0Node, 0);

    config = new() { PointScaleFactor = 2.0f };
    rootNode.SetConfig(config);
    rootChild0Node.SetConfig(config);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(0.5f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(0.5f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(73.5f);
  }
}
