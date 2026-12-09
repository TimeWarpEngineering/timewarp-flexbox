#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Original C++ tests: tests/YGPersistentNodeCloningTest.cpp
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
#endregion

#region Design
// Ports YGPersistentNodeCloningTest.cpp.
// NodeWrapper is the C# equivalent of the C++ fixture's NodeWrapper: it pairs a node with its children's wrappers through the node context.
// The static onClone holder mirrors the C++ fixture's static onClone function so the observer can be swapped mid-test.
#endregion

namespace TimeWarp.Flexbox.Tests.Node_;

using FlexConfig = TimeWarp.Flexbox.Config;
using FlexNode = TimeWarp.Flexbox.Node;

public class PersistentNodeCloningTests
{
  private sealed class NodeWrapper
  {
    public FlexNode Node { get; }
    public List<NodeWrapper> Children { get; }

    public NodeWrapper(FlexConfig config, List<NodeWrapper>? children = null)
    {
      Node = new FlexNode(config);
      Node.Context = this;
      Children = children ?? [];
      AttachChildren();
    }

    public NodeWrapper(NodeWrapper otherNodeWrapper)
    {
      Node = otherNodeWrapper.Node.Clone();
      Node.Context = this;
      Node.Owner = null;
      Children = [.. otherNodeWrapper.Children];
    }

    public NodeWrapper(NodeWrapper otherNodeWrapper, List<NodeWrapper> children)
    {
      Node = otherNodeWrapper.Node.Clone();
      Node.Context = this;
      Node.Owner = null;
      Children = children;
      Node.SetDirty(true);
      AttachChildren();
    }

    private void AttachChildren()
    {
      List<FlexNode> childNodes = [];
      foreach (NodeWrapper childNodeWrapper in Children)
      {
        childNodes.Add(childNodeWrapper.Node);
      }

      Node.SetChildren(childNodes);

      foreach (NodeWrapper childNodeWrapper in Children)
      {
        childNodeWrapper.Node.Owner ??= Node;
      }
    }
  }

  private sealed class CloneObserver
  {
    public Action<FlexNode, FlexNode?, int> OnClone { get; set; } = (_, _, _) => { };
  }

  private static FlexConfig CreateConfig(CloneObserver cloneObserver)
  {
    FlexConfig config = new();
    config.SetCloneNodeCallback((oldNode, owner, childIndex) =>
    {
      FlexNode oldFlexNode = (FlexNode)oldNode;
      FlexNode ownerNode = (FlexNode)owner!;
      cloneObserver.OnClone(oldFlexNode, ownerNode, childIndex);

      NodeWrapper ownerNodeWrapper = (NodeWrapper)ownerNode.Context!;
      NodeWrapper oldNodeWrapper = (NodeWrapper)oldFlexNode.Context!;

      ownerNodeWrapper.Children[childIndex] = new NodeWrapper(oldNodeWrapper);
      return ownerNodeWrapper.Children[childIndex].Node;
    });
    return config;
  }

  public void changing_sibling_height_does_not_clone_neighbors()
  {
    CloneObserver cloneObserver = new();
    FlexConfig config = CreateConfig(cloneObserver);

    NodeWrapper siblingNodeWrapper = new(config);
    siblingNodeWrapper.Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(1f));

    NodeWrapper dNodeWrapper = new(config);
    NodeWrapper cNodeWrapper = new(config, [dNodeWrapper]);
    NodeWrapper bNodeWrapper = new(config, [cNodeWrapper]);
    NodeWrapper aNodeWrapper = new(config, [bNodeWrapper]);
    aNodeWrapper.Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(1f));

    NodeWrapper scrollContentViewNodeWrapper = new(config, [siblingNodeWrapper, aNodeWrapper]);
    scrollContentViewNodeWrapper.Node.Style.PositionType = PositionType.Absolute;

    NodeWrapper scrollViewNodeWrapper = new(config, [scrollContentViewNodeWrapper]);
    scrollViewNodeWrapper.Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    scrollViewNodeWrapper.Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    cloneObserver.OnClone = (_, _, _) =>
        throw new ShouldAssertException("Unexpected node clone during first layout");

    CalculateLayout.Calculate(scrollViewNodeWrapper.Node, float.NaN, float.NaN, Direction.LTR);

    NodeWrapper siblingPrimeNodeWrapper = new(config);
    siblingPrimeNodeWrapper.Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(2f));

    NodeWrapper scrollContentViewPrimeNodeWrapper = new(scrollContentViewNodeWrapper, [siblingPrimeNodeWrapper, aNodeWrapper]);
    NodeWrapper scrollViewPrimeNodeWrapper = new(scrollViewNodeWrapper, [scrollContentViewPrimeNodeWrapper]);

    List<NodeWrapper> nodesCloned = [];
    cloneObserver.OnClone = (oldNode, _, _) =>
        nodesCloned.Add((NodeWrapper)oldNode.Context!);

    CalculateLayout.Calculate(scrollViewPrimeNodeWrapper.Node, float.NaN, float.NaN, Direction.LTR);

    nodesCloned.Count.ShouldBe(1);
    nodesCloned[0].ShouldBeSameAs(aNodeWrapper);
  }

  public void clone_leaf_display_contents_node()
  {
    CloneObserver cloneObserver = new();
    FlexConfig config = CreateConfig(cloneObserver);

    NodeWrapper bNodeWrapper = new(config);
    NodeWrapper aNodeWrapper = new(config, [bNodeWrapper]);
    bNodeWrapper.Node.Style.Display = Display.Contents;

    cloneObserver.OnClone = (_, _, _) =>
        throw new ShouldAssertException("Unexpected node clone during first layout");

    CalculateLayout.Calculate(aNodeWrapper.Node, float.NaN, float.NaN, Direction.LTR);

    NodeWrapper aPrimeNodeWrapper = new(config, [bNodeWrapper]);

    List<NodeWrapper> nodesCloned = [];
    cloneObserver.OnClone = (oldNode, _, _) =>
        nodesCloned.Add((NodeWrapper)oldNode.Context!);

    CalculateLayout.Calculate(aPrimeNodeWrapper.Node, 100f, 100f, Direction.LTR);

    nodesCloned.Count.ShouldBe(1);
    nodesCloned[0].ShouldBeSameAs(bNodeWrapper);
  }
}
