#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Original C++ tests: tests/YGNodeChildTest.cpp
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
#endregion

#region Design
// Ports YGNodeChildTest.cpp. Removing a child clears its layout and marks it dirty.
#endregion

namespace TimeWarp.Flexbox.Tests.Node_;

using FlexNode = TimeWarp.Flexbox.Node;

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

    rootNode.RemoveChild(childNode);

    float.IsNaN(childNode.Layout.GetDimension(Dimension.Width)).ShouldBeTrue();
    float.IsNaN(childNode.Layout.GetDimension(Dimension.Height)).ShouldBeTrue();
    childNode.IsDirty.ShouldBeTrue();

    rootNode.InsertChild(childNode, 0);
    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    childNode.Layout.GetDimension(Dimension.Width).ShouldBe(100f);
    childNode.Layout.GetDimension(Dimension.Height).ShouldBe(100f);
    childNode.IsDirty.ShouldBeFalse();
  }

  public void layout_tracks_insertion_removal_and_clear()
  {
    FlexNode rootNode = new();
    FlexNode childNode = new();
    childNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(20f));
    CheckHeight(rootNode, 0f);

    rootNode.InsertChild(childNode, 0);
    CheckHeight(rootNode, 20f);
    rootNode.RemoveChild(0);
    childNode.Owner.ShouldBeNull();
    childNode.IsDirty.ShouldBeTrue();
    float.IsNaN(childNode.Layout.GetDimension(Dimension.Height)).ShouldBeTrue();
    CheckHeight(rootNode, 0f);

    rootNode.InsertChild(childNode, 0);
    CheckHeight(rootNode, 20f);
    rootNode.RemoveChild(childNode).ShouldBeTrue();
    CheckHeight(rootNode, 0f);

    rootNode.InsertChild(childNode, 0);
    CheckHeight(rootNode, 20f);
    rootNode.ClearChildren();
    childNode.Owner.ShouldBeNull();
    CheckHeight(rootNode, 0f);
  }

  public void clear_detaches_only_owned_children_in_either_order()
  {
    foreach (int index in new[] { 0, 1 })
    {
      FlexNode rootNode = new();
      FlexNode sharedNode = new();
      sharedNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(20f));
      rootNode.InsertChild(sharedNode, 0);
      CheckHeight(rootNode, 20f);

      FlexNode cloneNode = rootNode.Clone();
      FlexNode ownedNode = new();
      cloneNode.InsertChild(ownedNode, index);
      cloneNode.ClearChildren();

      ownedNode.Owner.ShouldBeNull();
      sharedNode.Owner.ShouldBeSameAs(rootNode);
      sharedNode.IsDirty.ShouldBeFalse();
      CheckHeight(cloneNode, 0f);
      CheckHeight(rootNode, 20f);
      sharedNode.Layout.GetDimension(Dimension.Height).ShouldBe(20f);
    }
  }

  public void contents_propagates_changes_whether_set_before_or_after_insertion()
  {
    foreach (bool beforeInsertion in new[] { true, false })
    {
      FlexNode rootNode = new();
      FlexNode wrapperNode = new();
      FlexNode leafNode = new();
      leafNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(10f));
      wrapperNode.InsertChild(leafNode, 0);
      wrapperNode.InsertChild(new FlexNode(), 1);
      if (beforeInsertion)
      {
        wrapperNode.Style.Display = Display.Contents;
      }

      rootNode.InsertChild(wrapperNode, 0);
      if (!beforeInsertion)
      {
        CheckHeight(rootNode, 10f);
        wrapperNode.Style.Display = Display.Contents;
      }

      rootNode.LayoutChildCount.ShouldBe(2);
      CheckHeight(rootNode, 10f);
      leafNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(30f));
      CheckHeight(rootNode, 30f);

      wrapperNode.Style.Display = Display.Flex;
      rootNode.HasContentsChildren.ShouldBeFalse();
      rootNode.LayoutChildCount.ShouldBe(1);
      CheckHeight(rootNode, 30f);
    }
  }

  public void changing_reference_baseline_repositions_aligned_sibling()
  {
    FlexNode rootNode = new();
    rootNode.Style.FlexDirection = FlexDirection.Row;
    rootNode.Style.AlignItems = Align.Baseline;
    FlexNode columnNode = new();
    FlexNode firstNode = new();
    FlexNode secondNode = new();
    FlexNode siblingNode = new();
    firstNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(10f));
    secondNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(20f));
    siblingNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(10f));
    columnNode.InsertChild(firstNode, 0);
    columnNode.InsertChild(secondNode, 1);
    rootNode.InsertChild(columnNode, 0);
    rootNode.InsertChild(siblingNode, 1);

    CheckHeight(rootNode, 30f);
    siblingNode.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    secondNode.IsReferenceBaseline = true;
    CheckHeight(rootNode, 30f);
    siblingNode.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(20f);
    secondNode.IsReferenceBaseline = true;
    rootNode.IsDirty.ShouldBeFalse();
    secondNode.IsReferenceBaseline = false;
    CheckHeight(rootNode, 30f);
    siblingNode.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
  }

  private static void CheckHeight(FlexNode rootNode, float expected)
  {
    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);
    rootNode.Layout.GetDimension(Dimension.Height).ShouldBe(expected);
  }
}
