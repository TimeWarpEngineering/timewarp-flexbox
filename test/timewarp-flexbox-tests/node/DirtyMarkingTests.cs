#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Original C++ tests: tests/YGDirtyMarkingTest.cpp
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
//
// Omitted tests (free-semantics-specific, no equivalent in a garbage-collected port):
// - dirty_parent_when_child_freed (relies on YGNodeFree detaching the child)
// - dirty_parent_when_subtree_freed_recursive (relies on YGNodeFreeRecursive detaching the subtree)
#endregion

namespace TimeWarp.Flexbox.Tests.Node_;

using FlexConfig = TimeWarp.Flexbox.Config;
using FlexNode = TimeWarp.Flexbox.Node;

/// <summary>
/// Tests for dirty marking behavior.
/// Ported from C++ YGDirtyMarkingTest.cpp.
/// </summary>
public class DirtyMarkingTests
{
  public void dirty_propagation()
  {
    FlexNode rootNode = new();
    rootNode.Style.AlignItems = Align.FlexStart;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode rootChild0Node = new();
    rootChild0Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50f));
    rootChild0Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(20f));
    rootNode.InsertChild(rootChild0Node, 0);

    FlexNode rootChild1Node = new();
    rootChild1Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50f));
    rootChild1Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(20f));
    rootNode.InsertChild(rootChild1Node, 1);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootChild0Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(20f));

    rootChild0Node.IsDirty.ShouldBeTrue();
    rootChild1Node.IsDirty.ShouldBeFalse();
    rootNode.IsDirty.ShouldBeTrue();

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootChild0Node.IsDirty.ShouldBeFalse();
    rootChild1Node.IsDirty.ShouldBeFalse();
    rootNode.IsDirty.ShouldBeFalse();
  }

  public void dirty_propagation_only_if_prop_changed()
  {
    FlexNode rootNode = new();
    rootNode.Style.AlignItems = Align.FlexStart;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode rootChild0Node = new();
    rootChild0Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50f));
    rootChild0Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(20f));
    rootNode.InsertChild(rootChild0Node, 0);

    FlexNode rootChild1Node = new();
    rootChild1Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50f));
    rootChild1Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(20f));
    rootNode.InsertChild(rootChild1Node, 1);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootChild0Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50f));

    rootChild0Node.IsDirty.ShouldBeFalse();
    rootChild1Node.IsDirty.ShouldBeFalse();
    rootNode.IsDirty.ShouldBeFalse();
  }

  public void dirty_propagation_changing_layout_config()
  {
    FlexNode rootNode = new();
    rootNode.Style.AlignItems = Align.FlexStart;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode rootChild0Node = new();
    rootChild0Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50f));
    rootChild0Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(20f));
    rootNode.InsertChild(rootChild0Node, 0);

    FlexNode rootChild1Node = new();
    rootChild1Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50f));
    rootChild1Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(20f));
    rootNode.InsertChild(rootChild1Node, 1);

    FlexNode rootChild0Child0Node = new();
    rootChild0Child0Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(25f));
    rootChild0Child0Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(20f));
    rootNode.InsertChild(rootChild0Child0Node, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootNode.IsDirty.ShouldBeFalse();
    rootChild0Node.IsDirty.ShouldBeFalse();
    rootChild1Node.IsDirty.ShouldBeFalse();
    rootChild0Child0Node.IsDirty.ShouldBeFalse();

    FlexConfig newConfig = new();
    newConfig.SetErrata(Errata.StretchFlexBasis);
    rootChild0Node.SetConfig(newConfig);

    rootNode.IsDirty.ShouldBeTrue();
    rootChild0Node.IsDirty.ShouldBeTrue();
    rootChild1Node.IsDirty.ShouldBeFalse();
    rootChild0Child0Node.IsDirty.ShouldBeFalse();

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootNode.IsDirty.ShouldBeFalse();
    rootChild0Node.IsDirty.ShouldBeFalse();
    rootChild1Node.IsDirty.ShouldBeFalse();
    rootChild0Child0Node.IsDirty.ShouldBeFalse();
  }

  public void dirty_propagation_changing_benign_config()
  {
    FlexNode rootNode = new();
    rootNode.Style.AlignItems = Align.FlexStart;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode rootChild0Node = new();
    rootChild0Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50f));
    rootChild0Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(20f));
    rootNode.InsertChild(rootChild0Node, 0);

    FlexNode rootChild1Node = new();
    rootChild1Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50f));
    rootChild1Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(20f));
    rootNode.InsertChild(rootChild1Node, 1);

    FlexNode rootChild0Child0Node = new();
    rootChild0Child0Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(25f));
    rootChild0Child0Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(20f));
    rootNode.InsertChild(rootChild0Child0Node, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootNode.IsDirty.ShouldBeFalse();
    rootChild0Node.IsDirty.ShouldBeFalse();
    rootChild1Node.IsDirty.ShouldBeFalse();
    rootChild0Child0Node.IsDirty.ShouldBeFalse();

    FlexConfig newConfig = new();
    newConfig.SetLogger((context, level, message) => { });
    rootChild0Node.SetConfig(newConfig);

    rootNode.IsDirty.ShouldBeFalse();
    rootChild0Node.IsDirty.ShouldBeFalse();
    rootChild1Node.IsDirty.ShouldBeFalse();
    rootChild0Child0Node.IsDirty.ShouldBeFalse();
  }

  public void dirty_mark_all_children_as_dirty_when_display_changes()
  {
    FlexNode rootNode = new();
    rootNode.Style.FlexDirection = FlexDirection.Row;
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode child0Node = new();
    child0Node.Style.FlexGrow = new FloatOptional(1f);
    FlexNode child1Node = new();
    child1Node.Style.FlexGrow = new FloatOptional(1f);

    FlexNode child1Child0Node = new();
    FlexNode child1Child0Child0Node = new();
    child1Child0Child0Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(8f));
    child1Child0Child0Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(16f));

    child1Child0Node.InsertChild(child1Child0Child0Node, 0);

    child1Node.InsertChild(child1Child0Node, 0);
    rootNode.InsertChild(child0Node, 0);
    rootNode.InsertChild(child1Node, 0);

    child0Node.Style.Display = Display.Flex;
    child1Node.Style.Display = Display.None;
    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);
    child1Child0Child0Node.Layout.GetDimension(Dimension.Width).ShouldBe(0f);
    child1Child0Child0Node.Layout.GetDimension(Dimension.Height).ShouldBe(0f);

    child0Node.Style.Display = Display.None;
    child1Node.Style.Display = Display.Flex;
    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);
    child1Child0Child0Node.Layout.GetDimension(Dimension.Width).ShouldBe(8f);
    child1Child0Child0Node.Layout.GetDimension(Dimension.Height).ShouldBe(16f);

    child0Node.Style.Display = Display.Flex;
    child1Node.Style.Display = Display.None;
    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);
    child1Child0Child0Node.Layout.GetDimension(Dimension.Width).ShouldBe(0f);
    child1Child0Child0Node.Layout.GetDimension(Dimension.Height).ShouldBe(0f);

    child0Node.Style.Display = Display.None;
    child1Node.Style.Display = Display.Flex;
    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);
    child1Child0Child0Node.Layout.GetDimension(Dimension.Width).ShouldBe(8f);
    child1Child0Child0Node.Layout.GetDimension(Dimension.Height).ShouldBe(16f);
  }

  public void dirty_node_only_if_children_are_actually_removed()
  {
    FlexNode rootNode = new();
    rootNode.Style.AlignItems = Align.FlexStart;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(50f));

    FlexNode child0Node = new();
    child0Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50f));
    child0Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(25f));
    rootNode.InsertChild(child0Node, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    FlexNode child1Node = new();
    rootNode.RemoveChild(child1Node);
    rootNode.IsDirty.ShouldBeFalse();

    rootNode.RemoveChild(child0Node);
    rootNode.IsDirty.ShouldBeTrue();
  }

  public void dirty_node_only_if_undefined_values_gets_set_to_undefined()
  {
    FlexNode rootNode = new();
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(50f));
    rootNode.Style.SetMinDimension(Dimension.Width, StyleSizeLength.Points(float.NaN));

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);
    rootNode.IsDirty.ShouldBeFalse();

    rootNode.Style.SetMinDimension(Dimension.Width, StyleSizeLength.Points(float.NaN));

    rootNode.IsDirty.ShouldBeFalse();
  }

  public void dirty_removed_child_node()
  {
    FlexNode rootNode = new();
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode childNode = new();
    childNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50f));
    childNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(50f));
    rootNode.InsertChild(childNode, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    childNode.IsDirty.ShouldBeFalse();

    rootNode.RemoveChild(childNode);

    // Child should be marked dirty after removal so layout is recalculated
    // when the child is reused (e.g., in a recycling view system)
    childNode.IsDirty.ShouldBeTrue();
  }

  public void dirty_removed_child_nodes_when_removing_all()
  {
    FlexNode rootNode = new();
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode child0Node = new();
    child0Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50f));
    child0Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(25f));
    rootNode.InsertChild(child0Node, 0);

    FlexNode child1Node = new();
    child1Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50f));
    child1Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(25f));
    rootNode.InsertChild(child1Node, 1);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    child0Node.IsDirty.ShouldBeFalse();
    child1Node.IsDirty.ShouldBeFalse();

    rootNode.ClearChildren();

    // All children should be marked dirty after removal
    child0Node.IsDirty.ShouldBeTrue();
    child1Node.IsDirty.ShouldBeTrue();
  }
}
