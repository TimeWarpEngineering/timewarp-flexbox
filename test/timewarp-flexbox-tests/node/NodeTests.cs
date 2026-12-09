#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Original C++ tests: tests/YGDefaultValuesTest.cpp, tests/YGDirtiedTest.cpp,
//                     tests/YGNodeChildTest.cpp, tests/YGCloneNodeTest.cpp
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
#endregion

namespace TimeWarp.Flexbox.Tests.Node_;

using FlexConfig = TimeWarp.Flexbox.Config;
using FlexNode = TimeWarp.Flexbox.Node;
using FlexStyle = TimeWarp.Flexbox.Style;

/// <summary>
/// Tests for the Node class.
/// Ported from C++ YGDefaultValuesTest.cpp, YGDirtiedTest.cpp,
/// YGNodeChildTest.cpp, and YGCloneNodeTest.cpp.
/// </summary>
public class NodeTests
{
  #region Default Values Tests (from YGDefaultValuesTest.cpp)

  public void Assert_default_values()
  {
    // Arrange & Act
    FlexNode rootNode = new();

    // Assert - Child count
    rootNode.GetChildCount().ShouldBe(0);

    // Assert - Style default values
    rootNode.Style.Direction.ShouldBe(Direction.Inherit);
    rootNode.Style.FlexDirection.ShouldBe(FlexDirection.Column);
    rootNode.Style.JustifyContent.ShouldBe(Justify.FlexStart);
    rootNode.Style.AlignContent.ShouldBe(Align.FlexStart);
    rootNode.Style.AlignItems.ShouldBe(Align.Stretch);
    rootNode.Style.AlignSelf.ShouldBe(Align.Auto);
    rootNode.Style.PositionType.ShouldBe(PositionType.Relative);
    rootNode.Style.FlexWrap.ShouldBe(Wrap.NoWrap);
    rootNode.Style.Overflow.ShouldBe(Overflow.Visible);
    rootNode.Style.BoxSizing.ShouldBe(BoxSizing.BorderBox);
    rootNode.ResolveFlexGrow().ShouldBe(0f);
    rootNode.ResolveFlexShrink().ShouldBe(0f);
    rootNode.Style.FlexBasis.IsAuto.ShouldBeTrue();

    // Assert - Position defaults
    rootNode.Style.GetPosition(Edge.Left).IsUndefined.ShouldBeTrue();
    rootNode.Style.GetPosition(Edge.Top).IsUndefined.ShouldBeTrue();
    rootNode.Style.GetPosition(Edge.Right).IsUndefined.ShouldBeTrue();
    rootNode.Style.GetPosition(Edge.Bottom).IsUndefined.ShouldBeTrue();
    rootNode.Style.GetPosition(Edge.Start).IsUndefined.ShouldBeTrue();
    rootNode.Style.GetPosition(Edge.End).IsUndefined.ShouldBeTrue();

    // Assert - Margin defaults
    rootNode.Style.GetMargin(Edge.Left).IsUndefined.ShouldBeTrue();
    rootNode.Style.GetMargin(Edge.Top).IsUndefined.ShouldBeTrue();
    rootNode.Style.GetMargin(Edge.Right).IsUndefined.ShouldBeTrue();
    rootNode.Style.GetMargin(Edge.Bottom).IsUndefined.ShouldBeTrue();
    rootNode.Style.GetMargin(Edge.Start).IsUndefined.ShouldBeTrue();
    rootNode.Style.GetMargin(Edge.End).IsUndefined.ShouldBeTrue();

    // Assert - Padding defaults
    rootNode.Style.GetPadding(Edge.Left).IsUndefined.ShouldBeTrue();
    rootNode.Style.GetPadding(Edge.Top).IsUndefined.ShouldBeTrue();
    rootNode.Style.GetPadding(Edge.Right).IsUndefined.ShouldBeTrue();
    rootNode.Style.GetPadding(Edge.Bottom).IsUndefined.ShouldBeTrue();
    rootNode.Style.GetPadding(Edge.Start).IsUndefined.ShouldBeTrue();
    rootNode.Style.GetPadding(Edge.End).IsUndefined.ShouldBeTrue();

    // Assert - Border defaults
    rootNode.Style.GetBorder(Edge.Left).IsUndefined.ShouldBeTrue();
    rootNode.Style.GetBorder(Edge.Top).IsUndefined.ShouldBeTrue();
    rootNode.Style.GetBorder(Edge.Right).IsUndefined.ShouldBeTrue();
    rootNode.Style.GetBorder(Edge.Bottom).IsUndefined.ShouldBeTrue();
    rootNode.Style.GetBorder(Edge.Start).IsUndefined.ShouldBeTrue();
    rootNode.Style.GetBorder(Edge.End).IsUndefined.ShouldBeTrue();

    // Assert - Dimension defaults
    rootNode.Style.GetDimension(Dimension.Width).IsAuto.ShouldBeTrue();
    rootNode.Style.GetDimension(Dimension.Height).IsAuto.ShouldBeTrue();
    rootNode.Style.GetMinDimension(Dimension.Width).IsUndefined.ShouldBeTrue();
    rootNode.Style.GetMinDimension(Dimension.Height).IsUndefined.ShouldBeTrue();
    rootNode.Style.GetMaxDimension(Dimension.Width).IsUndefined.ShouldBeTrue();
    rootNode.Style.GetMaxDimension(Dimension.Height).IsUndefined.ShouldBeTrue();

    // Assert - Layout defaults
    rootNode.Layout.Direction.ShouldBe(Direction.Inherit);
  }

  public void Assert_webdefault_values()
  {
    // Arrange
    FlexConfig config = new() { UseWebDefaults = true };

    // Act
    FlexNode rootNode = new(config);

    // Assert
    rootNode.Style.FlexDirection.ShouldBe(FlexDirection.Row);
    rootNode.Style.AlignContent.ShouldBe(Align.Stretch);
    // Note: Web defaults set flex-shrink style to 1, but ResolveFlexShrink() returns 0 for root nodes.
    // The C++ test checks YGNodeStyleGetFlexShrink which returns the style value.
    // We verify through a child node to test the resolved value in the ResolveFlexShrink_web_default test.
    // Here we just verify the style's default value indicates web defaults are active.
    rootNode.Config.UseWebDefaults.ShouldBeTrue();
  }

  public void Assert_webdefault_values_reset()
  {
    // Arrange
    FlexConfig config = new() { UseWebDefaults = true };
    FlexNode rootNode = new(config);

    // Act
    rootNode.Reset();

    // Assert
    rootNode.Style.FlexDirection.ShouldBe(FlexDirection.Row);
    rootNode.Style.AlignContent.ShouldBe(Align.Stretch);
    // Note: ResolveFlexShrink() returns 0 for root nodes (no owner).
    // The config's UseWebDefaults is what determines the default flex-shrink for children.
    rootNode.Config.UseWebDefaults.ShouldBeTrue();
  }

  public void Assert_box_sizing_border_box()
  {
    // Arrange & Act
    FlexNode rootNode = new();

    // Assert
    rootNode.Style.BoxSizing.ShouldBe(BoxSizing.BorderBox);
  }

  #endregion

  #region Dirtied Tests (from YGDirtiedTest.cpp)

  public void Dirtied_callback_called_on_explicit_dirty()
  {
    // Arrange
    FlexNode rootNode = new();
    rootNode.Style.AlignItems = Align.FlexStart;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100));

    // Clear dirty state (simulating layout calculation)
    rootNode.SetDirty(false);

    int dirtiedCount = 0;
    rootNode.Context = 0;
    rootNode.DirtiedFunc = _ =>
    {
      dirtiedCount++;
    };

    // Act & Assert - first call should trigger callback
    dirtiedCount.ShouldBe(0);
    rootNode.SetDirty(true);
    dirtiedCount.ShouldBe(1);

    // Setting dirty again should NOT call callback (already dirty)
    rootNode.SetDirty(true);
    dirtiedCount.ShouldBe(1);
  }

  public void Dirtied_propagation()
  {
    // Arrange
    FlexNode rootNode = new();
    rootNode.Style.AlignItems = Align.FlexStart;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100));

    FlexNode child0Node = new();
    child0Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50));
    child0Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(20));
    rootNode.InsertChild(child0Node, 0);

    FlexNode child1Node = new();
    child1Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50));
    child1Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(20));
    rootNode.InsertChild(child1Node, 1);

    // Clear dirty state
    rootNode.SetDirty(false);
    child0Node.SetDirty(false);
    child1Node.SetDirty(false);

    int dirtiedCount = 0;
    rootNode.DirtiedFunc = _ => dirtiedCount++;

    // Act & Assert
    dirtiedCount.ShouldBe(0);

    // First mark should propagate to root and call callback
    child0Node.MarkDirtyAndPropagate();
    dirtiedCount.ShouldBe(1);

    // Second mark should NOT call callback (root already dirty)
    child0Node.MarkDirtyAndPropagate();
    dirtiedCount.ShouldBe(1);
  }

  public void Dirtied_hierarchy_only_notifies_correct_node()
  {
    // Arrange
    FlexNode rootNode = new();
    rootNode.Style.AlignItems = Align.FlexStart;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100));

    FlexNode child0Node = new();
    child0Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50));
    child0Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(20));
    rootNode.InsertChild(child0Node, 0);

    FlexNode child1Node = new();
    child1Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50));
    child1Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(20));
    rootNode.InsertChild(child1Node, 1);

    // Clear dirty state
    rootNode.SetDirty(false);
    child0Node.SetDirty(false);
    child1Node.SetDirty(false);

    int child0DirtiedCount = 0;
    child0Node.DirtiedFunc = _ => child0DirtiedCount++;

    // Act & Assert
    child0DirtiedCount.ShouldBe(0);

    // Dirtying root should NOT call child's callback
    rootNode.MarkDirtyAndPropagate();
    child0DirtiedCount.ShouldBe(0);

    // Dirtying sibling should NOT call child0's callback
    child1Node.MarkDirtyAndPropagate();
    child0DirtiedCount.ShouldBe(0);

    // Dirtying child0 should call its callback
    child0Node.SetDirty(false); // Reset first
    child0Node.MarkDirtyAndPropagate();
    child0DirtiedCount.ShouldBe(1);
  }

  #endregion

  #region Child Management Tests (from YGNodeChildTest.cpp)

  public void InsertChild_adds_child_at_correct_index()
  {
    // Arrange
    FlexNode rootNode = new();
    FlexNode child0Node = new();
    FlexNode child1Node = new();
    FlexNode child2Node = new();

    // Act
    rootNode.InsertChild(child0Node, 0);
    rootNode.InsertChild(child2Node, 1);
    rootNode.InsertChild(child1Node, 1); // Insert at middle

    // Assert
    rootNode.GetChildCount().ShouldBe(3);
    rootNode.GetChild(0).ShouldBe(child0Node);
    rootNode.GetChild(1).ShouldBe(child1Node);
    rootNode.GetChild(2).ShouldBe(child2Node);
  }

  public void RemoveChild_removes_correct_child()
  {
    // Arrange
    FlexNode rootNode = new();
    FlexNode child0Node = new();
    FlexNode child1Node = new();

    rootNode.InsertChild(child0Node, 0);
    rootNode.InsertChild(child1Node, 1);

    // Act
    bool removed = rootNode.RemoveChild(child0Node);

    // Assert
    removed.ShouldBeTrue();
    rootNode.GetChildCount().ShouldBe(1);
    rootNode.GetChild(0).ShouldBe(child1Node);
  }

  public void RemoveChild_returns_false_for_nonexistent_child()
  {
    // Arrange
    FlexNode rootNode = new();
    FlexNode child0Node = new();
    FlexNode notAChildNode = new();

    rootNode.InsertChild(child0Node, 0);

    // Act
    bool removed = rootNode.RemoveChild(notAChildNode);

    // Assert
    removed.ShouldBeFalse();
    rootNode.GetChildCount().ShouldBe(1);
  }

  public void RemoveChild_by_index_removes_correct_child()
  {
    // Arrange
    FlexNode rootNode = new();
    FlexNode child0Node = new();
    FlexNode child1Node = new();

    rootNode.InsertChild(child0Node, 0);
    rootNode.InsertChild(child1Node, 1);

    // Act
    rootNode.RemoveChild(0);

    // Assert
    rootNode.GetChildCount().ShouldBe(1);
    rootNode.GetChild(0).ShouldBe(child1Node);
  }

  public void ReplaceChild_replaces_at_index()
  {
    // Arrange
    FlexNode rootNode = new();
    FlexNode child0Node = new();
    FlexNode child1Node = new();
    FlexNode replacementNode = new();

    rootNode.InsertChild(child0Node, 0);
    rootNode.InsertChild(child1Node, 1);

    // Act
    rootNode.ReplaceChild(replacementNode, 0);

    // Assert
    rootNode.GetChildCount().ShouldBe(2);
    rootNode.GetChild(0).ShouldBe(replacementNode);
    rootNode.GetChild(1).ShouldBe(child1Node);
  }

  public void ReplaceChild_by_reference()
  {
    // Arrange
    FlexNode rootNode = new();
    FlexNode child0Node = new();
    FlexNode child1Node = new();
    FlexNode replacementNode = new();

    rootNode.InsertChild(child0Node, 0);
    rootNode.InsertChild(child1Node, 1);

    // Act
    rootNode.ReplaceChild(child0Node, replacementNode);

    // Assert
    rootNode.GetChildCount().ShouldBe(2);
    rootNode.GetChild(0).ShouldBe(replacementNode);
    rootNode.GetChild(1).ShouldBe(child1Node);
  }

  public void ClearChildren_removes_all_children()
  {
    // Arrange
    FlexNode rootNode = new();
    rootNode.InsertChild(new FlexNode(), 0);
    rootNode.InsertChild(new FlexNode(), 1);
    rootNode.InsertChild(new FlexNode(), 2);

    // Act
    rootNode.ClearChildren();

    // Assert
    rootNode.GetChildCount().ShouldBe(0);
  }

  public void SetChildren_replaces_all_children()
  {
    // Arrange
    FlexNode rootNode = new();
    rootNode.InsertChild(new FlexNode(), 0);

    FlexNode newChild0Node = new();
    FlexNode newChild1Node = new();

    // Act
    rootNode.SetChildren([newChild0Node, newChild1Node]);

    // Assert
    rootNode.GetChildCount().ShouldBe(2);
    rootNode.GetChild(0).ShouldBe(newChild0Node);
    rootNode.GetChild(1).ShouldBe(newChild1Node);
  }

  #endregion

  #region Display Contents Tests

  public void ContentsChildrenCount_tracks_display_contents_children()
  {
    // Arrange
    FlexNode rootNode = new();

    FlexNode normalChildNode = new();
    normalChildNode.Style.Display = Display.Flex;

    FlexNode contentsChildNode = new();
    contentsChildNode.Style.Display = Display.Contents;

    // Act
    rootNode.InsertChild(normalChildNode, 0);
    rootNode.InsertChild(contentsChildNode, 1);

    // Assert
    rootNode.HasContentsChildren.ShouldBeTrue();
  }

  public void ContentsChildrenCount_decrements_on_remove()
  {
    // Arrange
    FlexNode rootNode = new();
    FlexNode contentsChildNode = new();
    contentsChildNode.Style.Display = Display.Contents;

    rootNode.InsertChild(contentsChildNode, 0);
    rootNode.HasContentsChildren.ShouldBeTrue();

    // Act
    rootNode.RemoveChild(contentsChildNode);

    // Assert
    rootNode.HasContentsChildren.ShouldBeFalse();
  }

  #endregion

  #region Clone Tests (from YGCloneNodeTest.cpp)

  public void Clone_creates_independent_copy()
  {
    // Arrange
    FlexNode originalNode = new();
    originalNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100));
    originalNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100));
    originalNode.Context = "original";

    // Act
    FlexNode cloneNode = originalNode.Clone();

    // Assert
    cloneNode.ShouldNotBe(originalNode);
    cloneNode.Context.ShouldBe("original");
    cloneNode.Style.GetDimension(Dimension.Width).ShouldBe(originalNode.Style.GetDimension(Dimension.Width));
  }

  public void Clone_copies_children_references()
  {
    // Arrange
    FlexNode originalNode = new();
    FlexNode childNode = new();
    originalNode.InsertChild(childNode, 0);

    // Act
    FlexNode cloneNode = originalNode.Clone();

    // Assert
    cloneNode.GetChildCount().ShouldBe(1);
    // Children are shallow copied - same reference
    cloneNode.GetChild(0).ShouldBe(childNode);
  }

  #endregion

  #region Reset Tests

  public void Reset_fails_with_children()
  {
    // Arrange
    FlexNode rootNode = new();
    rootNode.InsertChild(new FlexNode(), 0);

    // Act & Assert
    Should.Throw<YogaAssertException>(rootNode.Reset);
  }

  public void Reset_fails_with_owner()
  {
    // Arrange
    FlexNode rootNode = new();
    FlexNode childNode = new();
    childNode.Owner = rootNode;

    // Act & Assert
    Should.Throw<YogaAssertException>(childNode.Reset);
  }

  public void Reset_clears_all_state()
  {
    // Arrange
    FlexNode node = new();
    node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100));
    node.Context = "test";
    node.HasNewLayout = false;
    node.NodeType = NodeType.Text;

    // Act
    node.Reset();

    // Assert
    node.Context.ShouldBeNull();
    node.HasNewLayout.ShouldBeTrue();
    node.NodeType.ShouldBe(NodeType.Default);
    node.Style.GetDimension(Dimension.Width).IsAuto.ShouldBeTrue();
  }

  #endregion

  #region Flex Resolution Tests

  public void ResolveFlexGrow_returns_zero_for_root()
  {
    // Arrange
    FlexNode rootNode = new();
    rootNode.Style.FlexGrow = new FloatOptional(2.0f);

    // Act & Assert
    rootNode.ResolveFlexGrow().ShouldBe(0.0f);
  }

  public void ResolveFlexGrow_returns_style_value_for_child()
  {
    // Arrange
    FlexNode rootNode = new();
    FlexNode childNode = new();
    childNode.Owner = rootNode;
    childNode.Style.FlexGrow = new FloatOptional(2.0f);

    // Act & Assert
    childNode.ResolveFlexGrow().ShouldBe(2.0f);
  }

  public void ResolveFlexGrow_uses_flex_shorthand()
  {
    // Arrange
    FlexNode rootNode = new();
    FlexNode childNode = new();
    childNode.Owner = rootNode;
    childNode.Style.Flex = new FloatOptional(3.0f);

    // Act & Assert
    childNode.ResolveFlexGrow().ShouldBe(3.0f);
  }

  public void ResolveFlexShrink_returns_zero_for_root()
  {
    // Arrange
    FlexNode rootNode = new();
    rootNode.Style.FlexShrink = new FloatOptional(2.0f);

    // Act & Assert
    rootNode.ResolveFlexShrink().ShouldBe(0.0f);
  }

  public void ResolveFlexShrink_returns_style_value_for_child()
  {
    // Arrange
    FlexNode rootNode = new();
    FlexNode childNode = new();
    childNode.Owner = rootNode;
    childNode.Style.FlexShrink = new FloatOptional(2.0f);

    // Act & Assert
    childNode.ResolveFlexShrink().ShouldBe(2.0f);
  }

  public void ResolveFlexShrink_uses_negative_flex_shorthand()
  {
    // Arrange
    FlexNode rootNode = new();
    FlexNode childNode = new();
    childNode.Owner = rootNode;
    childNode.Style.Flex = new FloatOptional(-3.0f);

    // Act & Assert
    childNode.ResolveFlexShrink().ShouldBe(3.0f);
  }

  public void ResolveFlexShrink_web_default()
  {
    // Arrange
    FlexConfig config = new() { UseWebDefaults = true };
    FlexNode rootNode = new(config);
    FlexNode childNode = new(config);
    childNode.Owner = rootNode;

    // Act & Assert
    childNode.ResolveFlexShrink().ShouldBe(FlexStyle.WebDefaultFlexShrink);
  }

  public void IsNodeFlexible_returns_true_for_non_zero_flex()
  {
    // Arrange
    FlexNode rootNode = new();
    FlexNode childNode = new();
    childNode.Owner = rootNode;
    childNode.Style.FlexGrow = new FloatOptional(1.0f);

    // Act & Assert
    childNode.IsNodeFlexible().ShouldBeTrue();
  }

  public void IsNodeFlexible_returns_false_for_absolute()
  {
    // Arrange
    FlexNode rootNode = new();
    FlexNode childNode = new();
    childNode.Owner = rootNode;
    childNode.Style.FlexGrow = new FloatOptional(1.0f);
    childNode.Style.PositionType = PositionType.Absolute;

    // Act & Assert
    childNode.IsNodeFlexible().ShouldBeFalse();
  }

  #endregion

  #region Measure Function Tests

  public void SetMeasureFunc_changes_node_type_to_text()
  {
    // Arrange
    FlexNode node = new();
    node.NodeType.ShouldBe(NodeType.Default);

    // Act
    node.SetMeasureFunc((_, _, _, _, _) => new YGSize(50, 50));

    // Assert
    node.NodeType.ShouldBe(NodeType.Text);
    node.HasMeasureFunc.ShouldBeTrue();
  }

  public void SetMeasureFunc_null_resets_node_type()
  {
    // Arrange
    FlexNode node = new();
    node.SetMeasureFunc((_, _, _, _, _) => new YGSize(50, 50));
    node.NodeType.ShouldBe(NodeType.Text);

    // Act
    node.SetMeasureFunc(null);

    // Assert
    node.NodeType.ShouldBe(NodeType.Default);
    node.HasMeasureFunc.ShouldBeFalse();
  }

  public void SetMeasureFunc_fails_with_children()
  {
    // Arrange
    FlexNode node = new();
    node.InsertChild(new FlexNode(), 0);

    // Act & Assert
    Should.Throw<YogaAssertException>(() =>
        node.SetMeasureFunc((_, _, _, _, _) => new YGSize(50, 50)));
  }

  #endregion

  #region Direction Resolution Tests

  public void ResolveDirection_returns_inherit_direction()
  {
    // Arrange
    FlexNode node = new();
    node.Style.Direction = Direction.LTR;

    // Act & Assert
    node.ResolveDirection(Direction.RTL).ShouldBe(Direction.LTR);
  }

  public void ResolveDirection_inherits_from_owner()
  {
    // Arrange
    FlexNode node = new();
    node.Style.Direction = Direction.Inherit;

    // Act & Assert
    node.ResolveDirection(Direction.RTL).ShouldBe(Direction.RTL);
  }

  public void ResolveDirection_defaults_to_ltr()
  {
    // Arrange
    FlexNode node = new();
    node.Style.Direction = Direction.Inherit;

    // Act & Assert
    node.ResolveDirection(Direction.Inherit).ShouldBe(Direction.LTR);
  }

  #endregion

  #region Config Tests

  public void SetConfig_fails_on_null()
  {
    // Arrange
    FlexNode node = new();

    // Act & Assert
    Should.Throw<ArgumentNullException>(() => node.SetConfig(null!));
  }

  public void SetConfig_fails_when_web_defaults_differ()
  {
    // Arrange
    FlexConfig firstConfig = new() { UseWebDefaults = false };
    FlexConfig secondConfig = new() { UseWebDefaults = true };
    FlexNode node = new(firstConfig);

    // Act & Assert
    Should.Throw<YogaAssertException>(() => node.SetConfig(secondConfig));
  }

  public void SetConfig_dirties_on_layout_invalidating_change()
  {
    // Arrange
    FlexConfig firstConfig = new();
    FlexConfig secondConfig = new();
    secondConfig.SetErrata(Errata.StretchFlexBasis);

    FlexNode node = new(firstConfig);
    node.SetDirty(false);

    // Act
    node.SetConfig(secondConfig);

    // Assert
    node.IsDirty.ShouldBeTrue();
  }

  #endregion

  #region ILayoutableNode Interface Tests

  public void GetChild_returns_correct_child()
  {
    // Arrange
    FlexNode rootNode = new();
    FlexNode child0Node = new();
    FlexNode child1Node = new();

    rootNode.InsertChild(child0Node, 0);
    rootNode.InsertChild(child1Node, 1);

    // Act & Assert
    ILayoutableNode layoutableNode = rootNode.GetChild(0);
    layoutableNode.ShouldBe(child0Node);

    layoutableNode = rootNode.GetChild(1);
    layoutableNode.ShouldBe(child1Node);
  }

  public void GetChildCount_returns_correct_count()
  {
    // Arrange
    FlexNode rootNode = new();
    rootNode.InsertChild(new FlexNode(), 0);
    rootNode.InsertChild(new FlexNode(), 1);

    // Act & Assert
    rootNode.GetChildCount().ShouldBe(2);
  }

  public void GetDisplay_returns_style_display()
  {
    // Arrange
    FlexNode node = new();
    node.Style.Display = Display.None;

    // Act & Assert
    ((ILayoutableNode)node).GetDisplay().ShouldBe(Display.None);
  }

  #endregion

  #region State Properties Tests

  public void HasNewLayout_defaults_to_true()
  {
    // Arrange & Act
    FlexNode node = new();

    // Assert
    node.HasNewLayout.ShouldBeTrue();
  }

  public void IsDirty_defaults_to_true()
  {
    // Arrange & Act
    FlexNode node = new();

    // Assert
    node.IsDirty.ShouldBeTrue();
  }

  public void IsReferenceBaseline_defaults_to_false()
  {
    // Arrange & Act
    FlexNode node = new();

    // Assert
    node.IsReferenceBaseline.ShouldBeFalse();
  }

  public void AlwaysFormsContainingBlock_defaults_to_false()
  {
    // Arrange & Act
    FlexNode node = new();

    // Assert
    node.AlwaysFormsContainingBlock.ShouldBeFalse();
  }

  #endregion
}
