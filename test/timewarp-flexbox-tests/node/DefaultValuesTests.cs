#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Original C++ tests: tests/YGDefaultValuesTest.cpp
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
//
// Skipped tests:
// - assert_box_sizing_border_box: already covered by NodeTests.Assert_box_sizing_border_box.
#endregion

namespace TimeWarp.Flexbox.Tests.Node_;

using FlexConfig = TimeWarp.Flexbox.Config;
using FlexNode = TimeWarp.Flexbox.Node;
using FlexStyle = TimeWarp.Flexbox.Style;

/// <summary>
/// Tests for default style and layout values.
/// Ported from C++ YGDefaultValuesTest.cpp.
/// </summary>
public class DefaultValuesTests
{
  public void assert_default_values()
  {
    FlexNode rootNode = new();

    rootNode.GetChildCount().ShouldBe(0);
    // Note: C++ asserts YGNodeGetChild(root, 1) == nullptr for out-of-range access.
    // C# GetChild throws ArgumentOutOfRangeException instead, so that assertion is omitted.

    rootNode.Style.Direction.ShouldBe(Direction.Inherit);
    rootNode.Style.FlexDirection.ShouldBe(FlexDirection.Column);
    rootNode.Style.JustifyContent.ShouldBe(Justify.FlexStart);
    rootNode.Style.AlignContent.ShouldBe(Align.FlexStart);
    rootNode.Style.AlignItems.ShouldBe(Align.Stretch);
    rootNode.Style.AlignSelf.ShouldBe(Align.Auto);
    rootNode.Style.PositionType.ShouldBe(PositionType.Relative);
    rootNode.Style.FlexWrap.ShouldBe(Wrap.NoWrap);
    rootNode.Style.Overflow.ShouldBe(Overflow.Visible);
    rootNode.Style.FlexGrow.UnwrapOrDefault(FlexStyle.DefaultFlexGrow).ShouldBe(0f);
    rootNode.Style.FlexShrink.UnwrapOrDefault(FlexStyle.DefaultFlexShrink).ShouldBe(0f);
    rootNode.Style.FlexBasis.IsAuto.ShouldBeTrue();

    rootNode.Style.GetPosition(Edge.Left).IsUndefined.ShouldBeTrue();
    rootNode.Style.GetPosition(Edge.Top).IsUndefined.ShouldBeTrue();
    rootNode.Style.GetPosition(Edge.Right).IsUndefined.ShouldBeTrue();
    rootNode.Style.GetPosition(Edge.Bottom).IsUndefined.ShouldBeTrue();
    rootNode.Style.GetPosition(Edge.Start).IsUndefined.ShouldBeTrue();
    rootNode.Style.GetPosition(Edge.End).IsUndefined.ShouldBeTrue();

    rootNode.Style.GetMargin(Edge.Left).IsUndefined.ShouldBeTrue();
    rootNode.Style.GetMargin(Edge.Top).IsUndefined.ShouldBeTrue();
    rootNode.Style.GetMargin(Edge.Right).IsUndefined.ShouldBeTrue();
    rootNode.Style.GetMargin(Edge.Bottom).IsUndefined.ShouldBeTrue();
    rootNode.Style.GetMargin(Edge.Start).IsUndefined.ShouldBeTrue();
    rootNode.Style.GetMargin(Edge.End).IsUndefined.ShouldBeTrue();

    rootNode.Style.GetPadding(Edge.Left).IsUndefined.ShouldBeTrue();
    rootNode.Style.GetPadding(Edge.Top).IsUndefined.ShouldBeTrue();
    rootNode.Style.GetPadding(Edge.Right).IsUndefined.ShouldBeTrue();
    rootNode.Style.GetPadding(Edge.Bottom).IsUndefined.ShouldBeTrue();
    rootNode.Style.GetPadding(Edge.Start).IsUndefined.ShouldBeTrue();
    rootNode.Style.GetPadding(Edge.End).IsUndefined.ShouldBeTrue();

    rootNode.Style.GetBorder(Edge.Left).IsUndefined.ShouldBeTrue();
    rootNode.Style.GetBorder(Edge.Top).IsUndefined.ShouldBeTrue();
    rootNode.Style.GetBorder(Edge.Right).IsUndefined.ShouldBeTrue();
    rootNode.Style.GetBorder(Edge.Bottom).IsUndefined.ShouldBeTrue();
    rootNode.Style.GetBorder(Edge.Start).IsUndefined.ShouldBeTrue();
    rootNode.Style.GetBorder(Edge.End).IsUndefined.ShouldBeTrue();

    rootNode.Style.GetDimension(Dimension.Width).IsAuto.ShouldBeTrue();
    rootNode.Style.GetDimension(Dimension.Height).IsAuto.ShouldBeTrue();
    rootNode.Style.GetMinDimension(Dimension.Width).IsUndefined.ShouldBeTrue();
    rootNode.Style.GetMinDimension(Dimension.Height).IsUndefined.ShouldBeTrue();
    rootNode.Style.GetMaxDimension(Dimension.Width).IsUndefined.ShouldBeTrue();
    rootNode.Style.GetMaxDimension(Dimension.Height).IsUndefined.ShouldBeTrue();

    rootNode.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootNode.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootNode.Layout.GetPosition(PhysicalEdge.Right).ShouldBe(0f);
    rootNode.Layout.GetPosition(PhysicalEdge.Bottom).ShouldBe(0f);

    rootNode.Layout.GetMargin(PhysicalEdge.Left).ShouldBe(0f);
    rootNode.Layout.GetMargin(PhysicalEdge.Top).ShouldBe(0f);
    rootNode.Layout.GetMargin(PhysicalEdge.Right).ShouldBe(0f);
    rootNode.Layout.GetMargin(PhysicalEdge.Bottom).ShouldBe(0f);

    rootNode.Layout.GetPadding(PhysicalEdge.Left).ShouldBe(0f);
    rootNode.Layout.GetPadding(PhysicalEdge.Top).ShouldBe(0f);
    rootNode.Layout.GetPadding(PhysicalEdge.Right).ShouldBe(0f);
    rootNode.Layout.GetPadding(PhysicalEdge.Bottom).ShouldBe(0f);

    rootNode.Layout.GetBorder(PhysicalEdge.Left).ShouldBe(0f);
    rootNode.Layout.GetBorder(PhysicalEdge.Top).ShouldBe(0f);
    rootNode.Layout.GetBorder(PhysicalEdge.Right).ShouldBe(0f);
    rootNode.Layout.GetBorder(PhysicalEdge.Bottom).ShouldBe(0f);

    float.IsNaN(rootNode.Layout.GetDimension(Dimension.Width)).ShouldBeTrue();
    float.IsNaN(rootNode.Layout.GetDimension(Dimension.Height)).ShouldBeTrue();
    rootNode.Layout.Direction.ShouldBe(Direction.Inherit);
  }

  public void assert_webdefault_values()
  {
    FlexConfig config = new() { UseWebDefaults = true };
    FlexNode rootNode = new(config);

    rootNode.Style.FlexDirection.ShouldBe(FlexDirection.Row);
    rootNode.Style.AlignContent.ShouldBe(Align.Stretch);

    // Equivalent of C++ YGNodeStyleGetFlexShrink, which falls back to the
    // web default when the style value is undefined and web defaults are enabled.
    rootNode.Style.FlexShrink
        .UnwrapOrDefault(rootNode.Config.UseWebDefaults ? FlexStyle.WebDefaultFlexShrink : FlexStyle.DefaultFlexShrink)
        .ShouldBe(1.0f);
  }

  public void assert_webdefault_values_reset()
  {
    FlexConfig config = new() { UseWebDefaults = true };
    FlexNode rootNode = new(config);
    rootNode.Reset();

    rootNode.Style.FlexDirection.ShouldBe(FlexDirection.Row);
    rootNode.Style.AlignContent.ShouldBe(Align.Stretch);
    rootNode.Style.FlexShrink
        .UnwrapOrDefault(rootNode.Config.UseWebDefaults ? FlexStyle.WebDefaultFlexShrink : FlexStyle.DefaultFlexShrink)
        .ShouldBe(1.0f);
  }

  public void assert_legacy_stretch_behaviour()
  {
    FlexConfig config = new();
    config.SetErrata(Errata.StretchFlexBasis);
    FlexNode rootNode = new(config);
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(500f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(500f));

    FlexNode rootChild0Node = new(config);
    rootChild0Node.Style.AlignItems = Align.FlexStart;
    rootNode.InsertChild(rootChild0Node, 0);

    FlexNode rootChild0Child0Node = new(config);
    rootChild0Child0Node.Style.FlexGrow = new FloatOptional(1f);
    rootChild0Child0Node.Style.FlexShrink = new FloatOptional(1f);
    rootChild0Node.InsertChild(rootChild0Child0Node, 0);

    FlexNode rootChild0Child0Child0Node = new(config);
    rootChild0Child0Child0Node.Style.FlexGrow = new FloatOptional(1f);
    rootChild0Child0Child0Node.Style.FlexShrink = new FloatOptional(1f);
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
  }
}
