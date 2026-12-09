#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Original C++ tests: tests/YGNodeChildTest.cpp
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
#endregion

namespace TimeWarp.Flexbox.Tests.Node_;

using FlexNode = TimeWarp.Flexbox.Node;

/// <summary>
/// Tests for child removal layout behavior.
/// Ported from C++ YGNodeChildTest.cpp.
/// </summary>
public class NodeChildTests
{
  public void reset_layout_when_child_removed()
  {
    FlexNode rootNode = new();

    FlexNode rootChild0Node = new();
    rootChild0Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootChild0Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));
    rootNode.InsertChild(rootChild0Node, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(100f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(100f);

    rootNode.RemoveChild(rootChild0Node);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    float.IsNaN(rootChild0Node.Layout.GetDimension(Dimension.Width)).ShouldBeTrue();
    float.IsNaN(rootChild0Node.Layout.GetDimension(Dimension.Height)).ShouldBeTrue();
  }

  public void removed_child_can_be_reused_with_valid_layout()
  {
    FlexNode rootNode = new();
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(200f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(200f));

    FlexNode childNode = new();
    childNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    childNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));
    rootNode.InsertChild(childNode, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    childNode.Layout.GetDimension(Dimension.Width).ShouldBe(100f);
    childNode.Layout.GetDimension(Dimension.Height).ShouldBe(100f);

    // Remove child - layout should be cleared and child marked dirty
    rootNode.RemoveChild(childNode);

    float.IsNaN(childNode.Layout.GetDimension(Dimension.Width)).ShouldBeTrue();
    float.IsNaN(childNode.Layout.GetDimension(Dimension.Height)).ShouldBeTrue();
    childNode.IsDirty.ShouldBeTrue();

    // Reinsert the child and recalculate - layout should be valid again
    rootNode.InsertChild(childNode, 0);
    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    childNode.Layout.GetDimension(Dimension.Width).ShouldBe(100f);
    childNode.Layout.GetDimension(Dimension.Height).ShouldBe(100f);
    childNode.IsDirty.ShouldBeFalse();
  }
}
