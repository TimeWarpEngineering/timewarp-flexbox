#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Hand-ported from yoga/tests/YGScaleChangeTest.cpp
#endregion

#region Design
// Configs are immutable. Call SetConfig on each affected node. A different point scale factor or errata marks the node dirty, while an equivalent config preserves the cached layout.
#endregion

namespace TimeWarp.Flexbox.Tests.Algorithm;

using FlexConfig = TimeWarp.Flexbox.Config;
using FlexNode = TimeWarp.Flexbox.Node;

public class ScaleChangeTests
{
  public void scale_change_invalidates_layout()
  {
    FlexConfig config = new();

    FlexNode rootNode = new(config);

    rootNode.Style.FlexDirection = FlexDirection.Row;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(50f));

    FlexNode rootChild0Node = new(config);
    rootChild0Node.Style.FlexGrow = 1f;
    rootNode.InsertChild(rootChild0Node, 0);

    FlexNode rootChild1Node = new(config);
    rootChild1Node.Style.FlexGrow = 1f;
    rootNode.InsertChild(rootChild1Node, 1);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild1Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(25f);

    FlexConfig scaledConfig = new() { PointScaleFactor = 1.5f };
    rootNode.SetConfig(scaledConfig);
    rootChild0Node.SetConfig(scaledConfig);
    rootChild1Node.SetConfig(scaledConfig);
    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild1Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(25.333334f);
  }

  public void errata_config_change_relayout()
  {
    FlexConfig config = new() { Errata = Errata.StretchFlexBasis };
    FlexNode rootNode = new(config);
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(500f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(500f));

    FlexNode rootChild0Node = new(config);
    rootChild0Node.Style.AlignItems = Align.FlexStart;
    rootNode.InsertChild(rootChild0Node, 0);

    FlexNode rootChild0Child0Node = new(config);
    rootChild0Child0Node.Style.FlexGrow = 1f;
    rootChild0Child0Node.Style.FlexShrink = 1f;
    rootChild0Node.InsertChild(rootChild0Child0Node, 0);

    FlexNode rootChild0Child0Child0Node = new(config);
    rootChild0Child0Child0Node.Style.FlexGrow = 1f;
    rootChild0Child0Child0Node.Style.FlexShrink = 1f;
    rootChild0Child0Node.InsertChild(rootChild0Child0Child0Node, 0);
    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootNode.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootNode.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootNode.Layout.GetDimension(Dimension.Width).ShouldBe(500f);
    rootNode.Layout.GetDimension(Dimension.Height).ShouldBe(500f);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(500f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(500f);

    rootChild0Child0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild0Child0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootChild0Child0Node.Layout.GetDimension(Dimension.Width).ShouldBe(0f);
    rootChild0Child0Node.Layout.GetDimension(Dimension.Height).ShouldBe(500f);

    rootChild0Child0Child0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild0Child0Child0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootChild0Child0Child0Node.Layout.GetDimension(Dimension.Width).ShouldBe(0f);
    rootChild0Child0Child0Node.Layout.GetDimension(Dimension.Height).ShouldBe(500f);

    FlexConfig updatedConfig = new();
    rootNode.SetConfig(updatedConfig);
    rootChild0Node.SetConfig(updatedConfig);
    rootChild0Child0Node.SetConfig(updatedConfig);
    rootChild0Child0Child0Node.SetConfig(updatedConfig);
    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootNode.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootNode.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootNode.Layout.GetDimension(Dimension.Width).ShouldBe(500f);
    rootNode.Layout.GetDimension(Dimension.Height).ShouldBe(500f);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(500f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(0f);

    rootChild0Child0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild0Child0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootChild0Child0Node.Layout.GetDimension(Dimension.Width).ShouldBe(0f);
    rootChild0Child0Node.Layout.GetDimension(Dimension.Height).ShouldBe(0f);

    rootChild0Child0Child0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild0Child0Child0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootChild0Child0Child0Node.Layout.GetDimension(Dimension.Width).ShouldBe(0f);
    rootChild0Child0Child0Node.Layout.GetDimension(Dimension.Height).ShouldBe(0f);
  }

  public void setting_compatible_config_maintains_layout_cache()
  {
    int measureCallCount = 0;

    FlexConfig config = new();

    FlexNode rootNode = new(config);

    rootNode.Style.FlexDirection = FlexDirection.Row;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(50f));

    FlexNode rootChild0Node = new(config);
    measureCallCount.ShouldBe(0);

    rootChild0Node.SetMeasureFunc((node, width, widthMeasureMode, height, heightMeasureMode) =>
    {
      measureCallCount++;
      return new YGSize(25.0f, 25.0f);
    });
    rootNode.InsertChild(rootChild0Node, 0);

    FlexNode rootChild1Node = new(config);
    rootChild1Node.Style.FlexGrow = 1f;
    rootNode.InsertChild(rootChild1Node, 1);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);
    measureCallCount.ShouldBe(1);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild1Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(25f);

    FlexConfig secondConfig = new();

    rootNode.SetConfig(secondConfig);
    rootChild0Node.SetConfig(secondConfig);
    rootChild1Node.SetConfig(secondConfig);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    measureCallCount.ShouldBe(1);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild1Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(25f);
  }
}
