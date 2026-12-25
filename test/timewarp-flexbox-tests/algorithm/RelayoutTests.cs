#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Hand-ported from yoga/tests/YGRelayoutTest.cpp
#endregion

namespace TimeWarp.Flexbox.Tests.Algorithm;

using FlexConfig = TimeWarp.Flexbox.Config;
using FlexNode = TimeWarp.Flexbox.Node;

public class RelayoutTests
{
  public void dont_cache_computed_flex_basis_between_layouts()
  {
    FlexConfig config = new() { EnabledExperiments = new ExperimentalFeatureSet().Set(ExperimentalFeature.WebFlexBasis, true) };

    FlexNode rootNode = new(config);
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Percent(100f));
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Percent(100f));

    FlexNode rootChild0Node = new(config);
    rootChild0Node.Style.FlexBasis = StyleSizeLength.Percent(100f);
    rootNode.InsertChild(rootChild0Node, 0);

    CalculateLayout.Calculate(rootNode, 100f, float.NaN, Direction.LTR);
    CalculateLayout.Calculate(rootNode, 100f, 100f, Direction.LTR);

    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(100f);
  }

  public void single_flex_child_records_basis_generation_on_each_layout()
  {
    FlexConfig config = new() { EnabledExperiments = new ExperimentalFeatureSet().Set(ExperimentalFeature.WebFlexBasis, true) };

    FlexNode rootNode = new(config);
    rootNode.Style.FlexDirection = FlexDirection.Row;

    FlexNode childNode = new(config);
    childNode.Style.FlexGrow = new FloatOptional(1f);
    childNode.Style.FlexShrink = new FloatOptional(1f);
    childNode.Style.FlexBasis = StyleSizeLength.Points(40f);
    rootNode.InsertChild(childNode, 0);

    CalculateLayout.Calculate(rootNode, 100f, 100f, Direction.LTR);
    uint firstGeneration = rootNode.Layout.GenerationCount;
    childNode.Layout.ComputedFlexBasis.Unwrap().ShouldBe(0f);
    childNode.Layout.ComputedFlexBasisGeneration.ShouldBe(firstGeneration);

    CalculateLayout.Calculate(rootNode, 200f, 100f, Direction.LTR);
    rootNode.Layout.GenerationCount.ShouldNotBe(firstGeneration);
    childNode.Layout.ComputedFlexBasis.Unwrap().ShouldBe(0f);
    childNode.Layout.ComputedFlexBasisGeneration.ShouldBe(rootNode.Layout.GenerationCount);
  }

  public void recalculate_resolvedDimonsion_onchange()
  {
    FlexNode rootNode = new();

    FlexNode rootChild0Node = new();
    rootChild0Node.Style.SetMinDimension(Dimension.Height, StyleSizeLength.Points(10f));
    rootChild0Node.Style.SetMaxDimension(Dimension.Height, StyleSizeLength.Points(10f));
    rootNode.InsertChild(rootChild0Node, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(10f);

    rootChild0Node.Style.SetMinDimension(Dimension.Height, StyleSizeLength.Undefined);
    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(0f);
  }

  public void relayout_containing_block_size_changes()
  {
    FlexConfig config = new();

    FlexNode rootNode = new(config);
    rootNode.Style.PositionType = PositionType.Absolute;

    FlexNode rootChild0Node = new(config);
    rootChild0Node.Style.PositionType = PositionType.Relative;
    rootChild0Node.Style.SetMargin(Edge.Left, StyleLength.Points(4f));
    rootChild0Node.Style.SetMargin(Edge.Top, StyleLength.Points(5f));
    rootChild0Node.Style.SetMargin(Edge.Right, StyleLength.Points(9f));
    rootChild0Node.Style.SetMargin(Edge.Bottom, StyleLength.Points(1f));
    rootChild0Node.Style.SetPadding(Edge.Left, StyleLength.Points(2f));
    rootChild0Node.Style.SetPadding(Edge.Top, StyleLength.Points(9f));
    rootChild0Node.Style.SetPadding(Edge.Right, StyleLength.Points(11f));
    rootChild0Node.Style.SetPadding(Edge.Bottom, StyleLength.Points(13f));
    rootChild0Node.Style.SetBorder(Edge.Left, StyleLength.Points(5f));
    rootChild0Node.Style.SetBorder(Edge.Top, StyleLength.Points(6f));
    rootChild0Node.Style.SetBorder(Edge.Right, StyleLength.Points(7f));
    rootChild0Node.Style.SetBorder(Edge.Bottom, StyleLength.Points(8f));
    rootChild0Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(500f));
    rootChild0Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(500f));
    rootNode.InsertChild(rootChild0Node, 0);

    FlexNode rootChild0Child0Node = new(config);
    rootChild0Child0Node.Style.PositionType = PositionType.Static;
    rootChild0Child0Node.Style.SetMargin(Edge.Left, StyleLength.Points(8f));
    rootChild0Child0Node.Style.SetMargin(Edge.Top, StyleLength.Points(6f));
    rootChild0Child0Node.Style.SetMargin(Edge.Right, StyleLength.Points(3f));
    rootChild0Child0Node.Style.SetMargin(Edge.Bottom, StyleLength.Points(9f));
    rootChild0Child0Node.Style.SetPadding(Edge.Left, StyleLength.Points(1f));
    rootChild0Child0Node.Style.SetPadding(Edge.Top, StyleLength.Points(7f));
    rootChild0Child0Node.Style.SetPadding(Edge.Right, StyleLength.Points(9f));
    rootChild0Child0Node.Style.SetPadding(Edge.Bottom, StyleLength.Points(4f));
    rootChild0Child0Node.Style.SetBorder(Edge.Left, StyleLength.Points(8f));
    rootChild0Child0Node.Style.SetBorder(Edge.Top, StyleLength.Points(10f));
    rootChild0Child0Node.Style.SetBorder(Edge.Right, StyleLength.Points(2f));
    rootChild0Child0Node.Style.SetBorder(Edge.Bottom, StyleLength.Points(1f));
    rootChild0Child0Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(200f));
    rootChild0Child0Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(200f));
    rootChild0Node.InsertChild(rootChild0Child0Node, 0);

    FlexNode rootChild0Child0Child0Node = new(config);
    rootChild0Child0Child0Node.Style.PositionType = PositionType.Absolute;
    rootChild0Child0Child0Node.Style.SetPosition(Edge.Left, StyleLength.Points(2f));
    rootChild0Child0Child0Node.Style.SetPosition(Edge.Right, StyleLength.Points(12f));
    rootChild0Child0Child0Node.Style.SetMargin(Edge.Left, StyleLength.Points(9f));
    rootChild0Child0Child0Node.Style.SetMargin(Edge.Top, StyleLength.Points(12f));
    rootChild0Child0Child0Node.Style.SetMargin(Edge.Right, StyleLength.Points(4f));
    rootChild0Child0Child0Node.Style.SetMargin(Edge.Bottom, StyleLength.Points(7f));
    rootChild0Child0Child0Node.Style.SetPadding(Edge.Left, StyleLength.Points(5f));
    rootChild0Child0Child0Node.Style.SetPadding(Edge.Top, StyleLength.Points(3f));
    rootChild0Child0Child0Node.Style.SetPadding(Edge.Right, StyleLength.Points(8f));
    rootChild0Child0Child0Node.Style.SetPadding(Edge.Bottom, StyleLength.Points(10f));
    rootChild0Child0Child0Node.Style.SetBorder(Edge.Left, StyleLength.Points(2f));
    rootChild0Child0Child0Node.Style.SetBorder(Edge.Top, StyleLength.Points(1f));
    rootChild0Child0Child0Node.Style.SetBorder(Edge.Right, StyleLength.Points(5f));
    rootChild0Child0Child0Node.Style.SetBorder(Edge.Bottom, StyleLength.Points(9f));
    rootChild0Child0Child0Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Percent(41f));
    rootChild0Child0Child0Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Percent(63f));
    rootChild0Child0Node.InsertChild(rootChild0Child0Child0Node, 0);
    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootNode.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootNode.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootNode.Layout.GetDimension(Dimension.Width).ShouldBe(513f);
    rootNode.Layout.GetDimension(Dimension.Height).ShouldBe(506f);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(4f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(5f);
    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(500f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(500f);

    rootChild0Child0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(15f);
    rootChild0Child0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(21f);
    rootChild0Child0Node.Layout.GetDimension(Dimension.Width).ShouldBe(200f);
    rootChild0Child0Node.Layout.GetDimension(Dimension.Height).ShouldBe(200f);

    rootChild0Child0Child0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(1f);
    rootChild0Child0Child0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(29f);
    rootChild0Child0Child0Node.Layout.GetDimension(Dimension.Width).ShouldBe(200f);
    rootChild0Child0Child0Node.Layout.GetDimension(Dimension.Height).ShouldBe(306f);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.RTL);

    rootNode.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootNode.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootNode.Layout.GetDimension(Dimension.Width).ShouldBe(513f);
    rootNode.Layout.GetDimension(Dimension.Height).ShouldBe(506f);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(4f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(5f);
    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(500f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(500f);

    rootChild0Child0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(279f);
    rootChild0Child0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(21f);
    rootChild0Child0Node.Layout.GetDimension(Dimension.Width).ShouldBe(200f);
    rootChild0Child0Node.Layout.GetDimension(Dimension.Height).ShouldBe(200f);

    rootChild0Child0Child0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(-2f);
    rootChild0Child0Child0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(29f);
    rootChild0Child0Child0Node.Layout.GetDimension(Dimension.Width).ShouldBe(200f);
    rootChild0Child0Child0Node.Layout.GetDimension(Dimension.Height).ShouldBe(306f);

    rootChild0Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(456f));
    rootChild0Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(432f));

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootNode.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootNode.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootNode.Layout.GetDimension(Dimension.Width).ShouldBe(469f);
    rootNode.Layout.GetDimension(Dimension.Height).ShouldBe(438f);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(4f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(5f);
    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(456f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(432f);

    rootChild0Child0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(15f);
    rootChild0Child0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(21f);
    rootChild0Child0Node.Layout.GetDimension(Dimension.Width).ShouldBe(200f);
    rootChild0Child0Node.Layout.GetDimension(Dimension.Height).ShouldBe(200f);

    rootChild0Child0Child0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(1f);
    rootChild0Child0Child0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(29f);
    rootChild0Child0Child0Node.Layout.GetDimension(Dimension.Width).ShouldBe(182f);
    rootChild0Child0Child0Node.Layout.GetDimension(Dimension.Height).ShouldBe(263f);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.RTL);

    rootNode.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootNode.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootNode.Layout.GetDimension(Dimension.Width).ShouldBe(469f);
    rootNode.Layout.GetDimension(Dimension.Height).ShouldBe(438f);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(4f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(5f);
    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(456f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(432f);

    rootChild0Child0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(235f);
    rootChild0Child0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(21f);
    rootChild0Child0Node.Layout.GetDimension(Dimension.Width).ShouldBe(200f);
    rootChild0Child0Node.Layout.GetDimension(Dimension.Height).ShouldBe(200f);

    rootChild0Child0Child0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(16f);
    rootChild0Child0Child0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(29f);
    rootChild0Child0Child0Node.Layout.GetDimension(Dimension.Width).ShouldBe(182f);
    rootChild0Child0Child0Node.Layout.GetDimension(Dimension.Height).ShouldBe(263f);
  }

  public void has_new_layout_flag_set_static()
  {
    FlexNode rootNode = new();
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode rootChild0Node = new();
    rootChild0Node.Style.PositionType = PositionType.Static;
    rootChild0Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(10f));
    rootChild0Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(10f));
    rootNode.InsertChild(rootChild0Node, 0);

    FlexNode rootChild0Child1Node = new();
    rootChild0Child1Node.Style.PositionType = PositionType.Absolute;
    rootChild0Child1Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(5f));
    rootChild0Child1Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(5f));
    rootChild0Node.InsertChild(rootChild0Child1Node, 0);

    FlexNode rootChild0Child0Node = new();
    rootChild0Child0Node.Style.PositionType = PositionType.Static;
    rootChild0Child0Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(5f));
    rootChild0Child0Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(5f));
    rootChild0Node.InsertChild(rootChild0Child0Node, 1);

    FlexNode rootChild0Child0Child0Node = new();
    rootChild0Child0Child0Node.Style.PositionType = PositionType.Absolute;
    rootChild0Child0Child0Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Percent(1f));
    rootChild0Child0Child0Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(1f));
    rootChild0Child0Node.InsertChild(rootChild0Child0Child0Node, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);
    rootNode.HasNewLayout = false;
    rootChild0Node.HasNewLayout = false;
    rootChild0Child0Node.HasNewLayout = false;
    rootChild0Child0Child0Node.HasNewLayout = false;

    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(110f));
    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootNode.HasNewLayout.ShouldBeTrue();
    rootChild0Node.HasNewLayout.ShouldBeTrue();
    rootChild0Child0Node.HasNewLayout.ShouldBeTrue();
    rootChild0Child0Child0Node.HasNewLayout.ShouldBeTrue();
  }
}
