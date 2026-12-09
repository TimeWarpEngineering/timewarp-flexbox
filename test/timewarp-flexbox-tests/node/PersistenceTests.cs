#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Original C++ tests: tests/YGPersistenceTest.cpp
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
//
// Omitted tests:
// - cloning_and_freeing: free-semantics-specific (asserts node allocation counts
//   around YGNodeFree/YGNodeFreeRecursive, which have no equivalent under GC).
#endregion

namespace TimeWarp.Flexbox.Tests.Node_;

using FlexConfig = TimeWarp.Flexbox.Config;
using FlexNode = TimeWarp.Flexbox.Node;

/// <summary>
/// Tests for persistent (persistent data structure style) node tree behavior.
/// Ported from C++ YGPersistenceTest.cpp.
/// </summary>
public class PersistenceTests
{
  public void cloning_shared_root()
  {
    FlexConfig config = new();

    FlexNode rootNode = new(config);
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode rootChild0Node = new(config);
    rootChild0Node.Style.FlexGrow = new FloatOptional(1f);
    rootChild0Node.Style.FlexBasis = StyleSizeLength.Points(50f);
    rootNode.InsertChild(rootChild0Node, 0);

    FlexNode rootChild1Node = new(config);
    rootChild1Node.Style.FlexGrow = new FloatOptional(1f);
    rootNode.InsertChild(rootChild1Node, 1);
    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootNode.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootNode.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootNode.Layout.GetDimension(Dimension.Width).ShouldBe(100f);
    rootNode.Layout.GetDimension(Dimension.Height).ShouldBe(100f);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(100f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(75f);

    rootChild1Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild1Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(75f);
    rootChild1Node.Layout.GetDimension(Dimension.Width).ShouldBe(100f);
    rootChild1Node.Layout.GetDimension(Dimension.Height).ShouldBe(25f);

    FlexNode root2Node = rootNode.Clone();
    root2Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));

    root2Node.GetChildCount().ShouldBe(2);
    // The children should have referential equality at this point.
    root2Node.GetChild(0).ShouldBeSameAs(rootChild0Node);
    root2Node.GetChild(1).ShouldBeSameAs(rootChild1Node);

    CalculateLayout.Calculate(root2Node, float.NaN, float.NaN, Direction.LTR);

    root2Node.GetChildCount().ShouldBe(2);
    // Relayout with no changed input should result in referential equality.
    root2Node.GetChild(0).ShouldBeSameAs(rootChild0Node);
    root2Node.GetChild(1).ShouldBeSameAs(rootChild1Node);

    root2Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(150f));
    root2Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(200f));
    CalculateLayout.Calculate(root2Node, float.NaN, float.NaN, Direction.LTR);

    root2Node.GetChildCount().ShouldBe(2);
    // Relayout with changed input should result in cloned children.
    FlexNode root2Child0Node = root2Node.GetChild(0);
    FlexNode root2Child1Node = root2Node.GetChild(1);
    root2Child0Node.ShouldNotBeSameAs(rootChild0Node);
    root2Child1Node.ShouldNotBeSameAs(rootChild1Node);

    // Everything in the root should remain unchanged.
    rootNode.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootNode.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootNode.Layout.GetDimension(Dimension.Width).ShouldBe(100f);
    rootNode.Layout.GetDimension(Dimension.Height).ShouldBe(100f);

    rootChild0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    rootChild0Node.Layout.GetDimension(Dimension.Width).ShouldBe(100f);
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(75f);

    rootChild1Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootChild1Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(75f);
    rootChild1Node.Layout.GetDimension(Dimension.Width).ShouldBe(100f);
    rootChild1Node.Layout.GetDimension(Dimension.Height).ShouldBe(25f);

    // The new root now has new layout.
    root2Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    root2Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    root2Node.Layout.GetDimension(Dimension.Width).ShouldBe(150f);
    root2Node.Layout.GetDimension(Dimension.Height).ShouldBe(200f);

    root2Child0Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    root2Child0Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    root2Child0Node.Layout.GetDimension(Dimension.Width).ShouldBe(150f);
    root2Child0Node.Layout.GetDimension(Dimension.Height).ShouldBe(125f);

    root2Child1Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    root2Child1Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(125f);
    root2Child1Node.Layout.GetDimension(Dimension.Width).ShouldBe(150f);
    root2Child1Node.Layout.GetDimension(Dimension.Height).ShouldBe(75f);
  }

  public void mutating_children_of_a_clone_clones_only_after_layout()
  {
    FlexConfig config = new();

    FlexNode rootNode = new(config);
    rootNode.GetChildCount().ShouldBe(0);

    FlexNode root2Node = rootNode.Clone();
    root2Node.GetChildCount().ShouldBe(0);

    FlexNode root2Child0Node = new(config);
    root2Node.InsertChild(root2Child0Node, 0);

    rootNode.GetChildCount().ShouldBe(0);
    root2Node.GetChildCount().ShouldBe(1);

    FlexNode root3Node = root2Node.Clone();
    root2Node.GetChildCount().ShouldBe(1);
    root3Node.GetChildCount().ShouldBe(1);
    root3Node.GetChild(0).ShouldBeSameAs(root2Node.GetChild(0));

    FlexNode root3Child1Node = new(config);
    root3Node.InsertChild(root3Child1Node, 1);
    root2Node.GetChildCount().ShouldBe(1);
    root3Node.GetChildCount().ShouldBe(2);
    root3Node.GetChild(1).ShouldBeSameAs(root3Child1Node);
    root3Node.GetChild(0).ShouldBeSameAs(root2Node.GetChild(0));

    FlexNode root4Node = root3Node.Clone();
    root4Node.GetChild(1).ShouldBeSameAs(root3Child1Node);

    root4Node.RemoveChild(root3Child1Node);
    root3Node.GetChildCount().ShouldBe(2);
    root4Node.GetChildCount().ShouldBe(1);
    root4Node.GetChild(0).ShouldBeSameAs(root3Node.GetChild(0));

    CalculateLayout.Calculate(root4Node, float.NaN, float.NaN, Direction.LTR);
    root4Node.GetChild(0).ShouldNotBeSameAs(root3Node.GetChild(0));
    CalculateLayout.Calculate(root3Node, float.NaN, float.NaN, Direction.LTR);
    root3Node.GetChild(0).ShouldNotBeSameAs(root2Node.GetChild(0));
  }

  public void cloning_two_levels()
  {
    FlexConfig config = new();

    FlexNode rootNode = new(config);
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode rootChild0Node = new(config);
    rootChild0Node.Style.FlexGrow = new FloatOptional(1f);
    rootChild0Node.Style.FlexBasis = StyleSizeLength.Points(15f);
    rootNode.InsertChild(rootChild0Node, 0);

    FlexNode rootChild1Node = new(config);
    rootChild1Node.Style.FlexGrow = new FloatOptional(1f);
    rootNode.InsertChild(rootChild1Node, 1);

    FlexNode rootChild10Node = new(config);
    rootChild10Node.Style.FlexBasis = StyleSizeLength.Points(10f);
    rootChild10Node.Style.FlexGrow = new FloatOptional(1f);
    rootChild1Node.InsertChild(rootChild10Node, 0);

    FlexNode rootChild11Node = new(config);
    rootChild11Node.Style.FlexBasis = StyleSizeLength.Points(25f);
    rootChild1Node.InsertChild(rootChild11Node, 1);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(40f);
    rootChild1Node.Layout.GetDimension(Dimension.Height).ShouldBe(60f);
    rootChild10Node.Layout.GetDimension(Dimension.Height).ShouldBe(35f);
    rootChild11Node.Layout.GetDimension(Dimension.Height).ShouldBe(25f);

    FlexNode root2Child0Node = rootChild0Node.Clone();
    FlexNode root2Child1Node = rootChild1Node.Clone();
    FlexNode root2Node = rootNode.Clone();

    root2Child0Node.Style.FlexGrow = new FloatOptional(0f);
    root2Child0Node.Style.FlexBasis = StyleSizeLength.Points(40f);

    root2Node.ClearChildren();
    root2Node.InsertChild(root2Child0Node, 0);
    root2Node.InsertChild(root2Child1Node, 1);
    root2Node.GetChildCount().ShouldBe(2);

    CalculateLayout.Calculate(root2Node, float.NaN, float.NaN, Direction.LTR);

    // Original root is unchanged
    rootChild0Node.Layout.GetDimension(Dimension.Height).ShouldBe(40f);
    rootChild1Node.Layout.GetDimension(Dimension.Height).ShouldBe(60f);
    rootChild10Node.Layout.GetDimension(Dimension.Height).ShouldBe(35f);
    rootChild11Node.Layout.GetDimension(Dimension.Height).ShouldBe(25f);

    // New root has new layout at the top
    root2Child0Node.Layout.GetDimension(Dimension.Height).ShouldBe(40f);
    root2Child1Node.Layout.GetDimension(Dimension.Height).ShouldBe(60f);

    // The deeper children are untouched.
    root2Child1Node.GetChild(0).ShouldBeSameAs(rootChild10Node);
    root2Child1Node.GetChild(1).ShouldBeSameAs(rootChild11Node);
  }

  public void mixed_shared_and_owned_children()
  {
    // Don't try this at home!

    FlexNode root0Node = new();
    FlexNode root1Node = new();

    FlexNode root0Child0Node = new();
    FlexNode root0Child00Node = new();
    root0Node.InsertChild(root0Child0Node, 0);
    root0Child0Node.InsertChild(root0Child00Node, 0);

    FlexNode root1Child0Node = new();
    FlexNode root1Child2Node = new();
    root1Node.InsertChild(root1Child0Node, 0);
    root1Node.InsertChild(root1Child2Node, 1);

    List<FlexNode> children = [.. root1Node.Children];
    children.Insert(1, root0Child0Node);
    root1Node.SetChildren(children);

    FlexNode secondChildNode = root1Node.GetChild(1);
    secondChildNode.ShouldBeSameAs(root0Node.GetChild(0));
    secondChildNode.GetChild(0).ShouldBeSameAs(root0Child0Node.GetChild(0));

    CalculateLayout.Calculate(root1Node, float.NaN, float.NaN, Direction.LTR);
    secondChildNode = root1Node.GetChild(1);
    secondChildNode.ShouldNotBeSameAs(root0Node.GetChild(0));
    secondChildNode.Owner.ShouldBeSameAs(root1Node);
    secondChildNode.GetChild(0).ShouldNotBeSameAs(root0Child0Node.GetChild(0));
    secondChildNode.GetChild(0).Owner.ShouldBeSameAs(secondChildNode);
  }
}
