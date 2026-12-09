#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Original C++ tests: tests/YGCloneNodeTest.cpp
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
#endregion

namespace TimeWarp.Flexbox.Tests.Node_;

using FlexNode = TimeWarp.Flexbox.Node;

/// <summary>
/// Tests for node cloning ownership behavior.
/// Ported from C++ YGCloneNodeTest.cpp.
/// </summary>
public class CloneNodeTests
{
  private static void RecursivelyAssertProperNodeOwnership(FlexNode node)
  {
    for (int i = 0; i < node.GetChildCount(); ++i)
    {
      FlexNode childNode = node.GetChild(i);
      childNode.Owner.ShouldBeSameAs(node);
      RecursivelyAssertProperNodeOwnership(childNode);
    }
  }

  public void absolute_node_cloned_with_static_parent()
  {
    FlexNode rootNode = new();
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode rootChild0Node = new();
    rootChild0Node.Style.PositionType = PositionType.Static;
    rootChild0Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(10f));
    rootChild0Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(10f));
    rootNode.InsertChild(rootChild0Node, 0);

    FlexNode rootChild0Child0Node = new();
    rootChild0Child0Node.Style.PositionType = PositionType.Absolute;
    rootChild0Child0Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Percent(1f));
    rootChild0Child0Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(1f));
    rootChild0Node.InsertChild(rootChild0Child0Node, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    FlexNode clonedRootNode = rootNode.Clone();
    clonedRootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(110f));
    CalculateLayout.Calculate(clonedRootNode, float.NaN, float.NaN, Direction.LTR);

    RecursivelyAssertProperNodeOwnership(clonedRootNode);
  }

  public void absolute_node_cloned_through_nested_display_contents()
  {
    FlexNode rootNode = new();
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode wrapperNode = new();
    wrapperNode.Style.PositionType = PositionType.Static;
    wrapperNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50f));
    wrapperNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(50f));
    rootNode.InsertChild(wrapperNode, 0);

    FlexNode static1Node = new();
    static1Node.Style.PositionType = PositionType.Static;
    static1Node.Style.FlexGrow = new FloatOptional(1f);
    wrapperNode.InsertChild(static1Node, 0);

    FlexNode contents1Node = new();
    contents1Node.Style.Display = Display.Contents;
    static1Node.InsertChild(contents1Node, 0);

    FlexNode contents2Node = new();
    contents2Node.Style.Display = Display.Contents;
    contents1Node.InsertChild(contents2Node, 0);

    FlexNode absoluteNode = new();
    absoluteNode.Style.PositionType = PositionType.Absolute;
    absoluteNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Percent(50f));
    absoluteNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(1f));
    contents2Node.InsertChild(absoluteNode, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    FlexNode clonedRootNode = rootNode.Clone();
    clonedRootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(200f));
    CalculateLayout.Calculate(clonedRootNode, float.NaN, float.NaN, Direction.LTR);

    RecursivelyAssertProperNodeOwnership(clonedRootNode);
  }

  public void absolute_node_cloned_with_static_ancestors()
  {
    FlexNode rootNode = new();
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode rootChild0Node = new();
    rootChild0Node.Style.PositionType = PositionType.Static;
    rootChild0Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50f));
    rootChild0Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(50f));
    rootNode.InsertChild(rootChild0Node, 0);

    FlexNode rootChild0Child0Node = new();
    rootChild0Child0Node.Style.PositionType = PositionType.Static;
    rootChild0Child0Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(40f));
    rootChild0Child0Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(40f));
    rootChild0Node.InsertChild(rootChild0Child0Node, 0);

    FlexNode rootChild0Child0Child0Node = new();
    rootChild0Child0Child0Node.Style.PositionType = PositionType.Static;
    rootChild0Child0Child0Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(30f));
    rootChild0Child0Child0Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(30f));
    rootChild0Child0Node.InsertChild(rootChild0Child0Child0Node, 0);

    FlexNode rootChild0Child0Child0Child0Node = new();
    rootChild0Child0Child0Child0Node.Style.PositionType = PositionType.Absolute;
    rootChild0Child0Child0Child0Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Percent(1f));
    rootChild0Child0Child0Child0Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(1f));
    rootChild0Child0Child0Node.InsertChild(rootChild0Child0Child0Child0Node, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    FlexNode clonedRootNode = rootNode.Clone();
    clonedRootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(110f));
    CalculateLayout.Calculate(clonedRootNode, float.NaN, float.NaN, Direction.LTR);

    RecursivelyAssertProperNodeOwnership(clonedRootNode);
  }
}
