#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Original C++ tests: tests/YGPersistentNodeCloningTest.cpp
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
#endregion

namespace TimeWarp.Flexbox.Tests.Node_;

using FlexConfig = TimeWarp.Flexbox.Config;
using FlexNode = TimeWarp.Flexbox.Node;

/// <summary>
/// Tests for persistent node cloning via the clone node callback.
/// Ported from C++ YGPersistentNodeCloningTest.cpp.
/// </summary>
public class PersistentNodeCloningTests
{
  /// <summary>
  /// C# equivalent of the C++ test fixture's NodeWrapper: pairs a yoga node with
  /// the wrapper objects of its children, wiring the wrapper into the node context.
  /// </summary>
  private sealed class NodeWrapper
  {
    public FlexNode Node { get; }
    public List<NodeWrapper> Children { get; }

    // Fresh node, optionally with children.
    public NodeWrapper(FlexConfig config, List<NodeWrapper>? children = null)
    {
      Node = new FlexNode(config);
      Node.Context = this;
      Children = children ?? [];
      AttachChildren();
    }

    // Clone, with current children, for mutation.
    public NodeWrapper(NodeWrapper otherNodeWrapper)
    {
      Node = otherNodeWrapper.Node.Clone();
      Node.Context = this;
      Node.Owner = null;
      Children = [.. otherNodeWrapper.Children];
    }

    // Clone, with new children.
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

      // Claim first ownership of not yet owned nodes, to avoid immediately
      // cloning them.
      foreach (NodeWrapper childNodeWrapper in Children)
      {
        childNodeWrapper.Node.Owner ??= Node;
      }
    }
  }

  /// <summary>
  /// Holds the per-test onClone observer so it can be swapped mid-test,
  /// mirroring the C++ fixture's static onClone function.
  /// </summary>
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
    // <ScrollView>
    //   <View id="Sibling" style={{ height: 1 }} />
    //   <View id="A" style={{ height: 1 }}>
    //     <View id="B">
    //       <View id="C">
    //         <View id="D"/>
    //       </View>
    //     </View>
    //   </View>
    // </ScrollView>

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

    // We don't expect any cloning during the first layout
    cloneObserver.OnClone = (_, _, _) =>
        throw new ShouldAssertException("Unexpected node clone during first layout");

    CalculateLayout.Calculate(scrollViewNodeWrapper.Node, float.NaN, float.NaN, Direction.LTR);

    NodeWrapper siblingPrimeNodeWrapper = new(config);
    siblingPrimeNodeWrapper.Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(2f));

    NodeWrapper scrollContentViewPrimeNodeWrapper = new(scrollContentViewNodeWrapper, [siblingPrimeNodeWrapper, aNodeWrapper]);
    NodeWrapper scrollViewPrimeNodeWrapper = new(scrollViewNodeWrapper, [scrollContentViewPrimeNodeWrapper]);

    List<NodeWrapper> nodesCloned = [];
    // We should only need to clone "A"
    cloneObserver.OnClone = (oldNode, _, _) =>
        nodesCloned.Add((NodeWrapper)oldNode.Context!);

    CalculateLayout.Calculate(scrollViewPrimeNodeWrapper.Node, float.NaN, float.NaN, Direction.LTR);

    nodesCloned.Count.ShouldBe(1);
    nodesCloned[0].ShouldBeSameAs(aNodeWrapper);
  }

  public void clone_leaf_display_contents_node()
  {
    // <View id="A">
    //   <View id="B" style={{ display: 'contents' }} />
    // </View>

    CloneObserver cloneObserver = new();
    FlexConfig config = CreateConfig(cloneObserver);

    NodeWrapper bNodeWrapper = new(config);
    NodeWrapper aNodeWrapper = new(config, [bNodeWrapper]);
    bNodeWrapper.Node.Style.Display = Display.Contents;

    // We don't expect any cloning during the first layout
    cloneObserver.OnClone = (_, _, _) =>
        throw new ShouldAssertException("Unexpected node clone during first layout");

    CalculateLayout.Calculate(aNodeWrapper.Node, float.NaN, float.NaN, Direction.LTR);

    NodeWrapper aPrimeNodeWrapper = new(config, [bNodeWrapper]);

    List<NodeWrapper> nodesCloned = [];
    // We should clone "B"
    cloneObserver.OnClone = (oldNode, _, _) =>
        nodesCloned.Add((NodeWrapper)oldNode.Context!);

    CalculateLayout.Calculate(aPrimeNodeWrapper.Node, 100f, 100f, Direction.LTR);

    nodesCloned.Count.ShouldBe(1);
    nodesCloned[0].ShouldBeSameAs(bNodeWrapper);
  }
}
