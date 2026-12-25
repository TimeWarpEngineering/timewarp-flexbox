#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Original C++ tests: tests/YGDefaultValuesTest.cpp,
//                     tests/YGNodeChildTest.cpp, tests/YGCloneNodeTest.cpp
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
#endregion

#region Design
// Ports YGDefaultValuesTest.cpp, YGNodeChildTest.cpp and YGCloneNodeTest.cpp.
// ResolveFlexShrink returns 0 for root nodes (no owner). With web defaults the style value is 1, but the resolved value is only observable through a child.
#endregion

namespace TimeWarp.Flexbox.Tests.Node_;

using FlexConfig = TimeWarp.Flexbox.Config;
using FlexNode = TimeWarp.Flexbox.Node;
using FlexStyle = TimeWarp.Flexbox.Style;

public class NodeTests
{
  #region Default Values Tests (from YGDefaultValuesTest.cpp)

  public void Assert_box_sizing_border_box()
  {
    FlexNode rootNode = new();

    rootNode.Style.BoxSizing.ShouldBe(BoxSizing.BorderBox);
  }

  #endregion

  #region Child Management Tests (from YGNodeChildTest.cpp)

  public void InsertChild_adds_child_at_correct_index()
  {
    FlexNode rootNode = new();
    FlexNode child0Node = new();
    FlexNode child1Node = new();
    FlexNode child2Node = new();

    rootNode.InsertChild(child0Node, 0);
    rootNode.InsertChild(child2Node, 1);
    rootNode.InsertChild(child1Node, 1);

    rootNode.ChildCount.ShouldBe(3);
    rootNode.GetChild(0).ShouldBe(child0Node);
    rootNode.GetChild(1).ShouldBe(child1Node);
    rootNode.GetChild(2).ShouldBe(child2Node);
  }

  public void RemoveChild_removes_correct_child()
  {
    FlexNode rootNode = new();
    FlexNode child0Node = new();
    FlexNode child1Node = new();

    rootNode.InsertChild(child0Node, 0);
    rootNode.InsertChild(child1Node, 1);

    bool removed = rootNode.RemoveChild(child0Node);

    removed.ShouldBeTrue();
    rootNode.ChildCount.ShouldBe(1);
    rootNode.GetChild(0).ShouldBe(child1Node);
  }

  public void RemoveChild_returns_false_for_nonexistent_child()
  {
    FlexNode rootNode = new();
    FlexNode child0Node = new();
    FlexNode notAChildNode = new();

    rootNode.InsertChild(child0Node, 0);

    bool removed = rootNode.RemoveChild(notAChildNode);

    removed.ShouldBeFalse();
    rootNode.ChildCount.ShouldBe(1);
  }

  public void RemoveChild_by_index_removes_correct_child()
  {
    FlexNode rootNode = new();
    FlexNode child0Node = new();
    FlexNode child1Node = new();

    rootNode.InsertChild(child0Node, 0);
    rootNode.InsertChild(child1Node, 1);

    rootNode.RemoveChild(0);

    rootNode.ChildCount.ShouldBe(1);
    rootNode.GetChild(0).ShouldBe(child1Node);
  }

  public void ClearChildren_removes_all_children()
  {
    FlexNode rootNode = new();
    rootNode.InsertChild(new FlexNode(), 0);
    rootNode.InsertChild(new FlexNode(), 1);
    rootNode.InsertChild(new FlexNode(), 2);

    rootNode.ClearChildren();

    rootNode.ChildCount.ShouldBe(0);
  }
  #endregion

  #region Display Contents Tests

  public void HasContentsChildren_tracks_display_contents_children()
  {
    FlexNode rootNode = new();

    FlexNode normalChildNode = new();
    normalChildNode.Style.Display = Display.Flex;

    FlexNode contentsChildNode = new();
    contentsChildNode.Style.Display = Display.Contents;

    rootNode.InsertChild(normalChildNode, 0);
    rootNode.InsertChild(contentsChildNode, 1);

    rootNode.HasContentsChildren.ShouldBeTrue();
  }

  public void HasContentsChildren_is_false_after_removal()
  {
    FlexNode rootNode = new();
    FlexNode contentsChildNode = new();
    contentsChildNode.Style.Display = Display.Contents;

    rootNode.InsertChild(contentsChildNode, 0);
    rootNode.HasContentsChildren.ShouldBeTrue();

    rootNode.RemoveChild(contentsChildNode);

    rootNode.HasContentsChildren.ShouldBeFalse();
  }

  #endregion

  #region Clone Tests (from YGCloneNodeTest.cpp)

  public void Clone_creates_independent_copy()
  {
    FlexNode originalNode = new();
    originalNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100));
    originalNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100));
    originalNode.Context = "original";

    FlexNode cloneNode = originalNode.Clone();

    cloneNode.ShouldNotBe(originalNode);
    cloneNode.Context.ShouldBe("original");
    cloneNode.Style.GetDimension(Dimension.Width).ShouldBe(originalNode.Style.GetDimension(Dimension.Width));
  }

  public void Clone_copies_children_references()
  {
    FlexNode originalNode = new();
    FlexNode childNode = new();
    originalNode.InsertChild(childNode, 0);

    FlexNode cloneNode = originalNode.Clone();

    cloneNode.ChildCount.ShouldBe(1);
    cloneNode.GetChild(0).ShouldBe(childNode);
  }

  #endregion

  #region Reset Tests

  public void Reset_fails_with_children()
  {
    FlexNode rootNode = new();
    rootNode.InsertChild(new FlexNode(), 0);

    Should.Throw<YogaAssertException>(rootNode.Reset);
  }

  public void Reset_fails_with_owner()
  {
    FlexNode rootNode = new();
    FlexNode childNode = new();
    childNode.Owner = rootNode;

    Should.Throw<YogaAssertException>(childNode.Reset);
  }

  public void Reset_clears_all_state()
  {
    FlexNode node = new();
    node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100));
    node.Context = "test";
    node.HasNewLayout = false;
    node.NodeType = NodeType.Text;

    node.Reset();

    node.Context.ShouldBeNull();
    node.HasNewLayout.ShouldBeTrue();
    node.NodeType.ShouldBe(NodeType.Default);
    node.Style.GetDimension(Dimension.Width).IsAuto.ShouldBeTrue();
  }

  #endregion

  #region Flex Resolution Tests

  public void ResolveFlexGrow_returns_zero_for_root()
  {
    FlexNode rootNode = new();
    rootNode.Style.FlexGrow = new FloatOptional(2.0f);

    rootNode.ResolveFlexGrow().ShouldBe(0.0f);
  }

  public void ResolveFlexGrow_returns_style_value_for_child()
  {
    FlexNode rootNode = new();
    FlexNode childNode = new();
    childNode.Owner = rootNode;
    childNode.Style.FlexGrow = new FloatOptional(2.0f);

    childNode.ResolveFlexGrow().ShouldBe(2.0f);
  }

  public void ResolveFlexGrow_uses_flex_shorthand()
  {
    FlexNode rootNode = new();
    FlexNode childNode = new();
    childNode.Owner = rootNode;
    childNode.Style.Flex = new FloatOptional(3.0f);

    childNode.ResolveFlexGrow().ShouldBe(3.0f);
  }

  public void ResolveFlexShrink_returns_zero_for_root()
  {
    FlexNode rootNode = new();
    rootNode.Style.FlexShrink = new FloatOptional(2.0f);

    rootNode.ResolveFlexShrink().ShouldBe(0.0f);
  }

  public void ResolveFlexShrink_returns_style_value_for_child()
  {
    FlexNode rootNode = new();
    FlexNode childNode = new();
    childNode.Owner = rootNode;
    childNode.Style.FlexShrink = new FloatOptional(2.0f);

    childNode.ResolveFlexShrink().ShouldBe(2.0f);
  }

  public void ResolveFlexShrink_uses_negative_flex_shorthand()
  {
    FlexNode rootNode = new();
    FlexNode childNode = new();
    childNode.Owner = rootNode;
    childNode.Style.Flex = new FloatOptional(-3.0f);

    childNode.ResolveFlexShrink().ShouldBe(3.0f);
  }

  public void ResolveFlexShrink_web_default()
  {
    FlexConfig config = new() { UseWebDefaults = true };
    FlexNode rootNode = new(config);
    FlexNode childNode = new(config);
    childNode.Owner = rootNode;

    childNode.ResolveFlexShrink().ShouldBe(FlexStyle.WebDefaultFlexShrink);
  }

  public void IsNodeFlexible_returns_true_for_non_zero_flex()
  {
    FlexNode rootNode = new();
    FlexNode childNode = new();
    childNode.Owner = rootNode;
    childNode.Style.FlexGrow = new FloatOptional(1.0f);

    childNode.IsNodeFlexible().ShouldBeTrue();
  }

  public void IsNodeFlexible_returns_false_for_absolute()
  {
    FlexNode rootNode = new();
    FlexNode childNode = new();
    childNode.Owner = rootNode;
    childNode.Style.FlexGrow = new FloatOptional(1.0f);
    childNode.Style.PositionType = PositionType.Absolute;

    childNode.IsNodeFlexible().ShouldBeFalse();
  }

  #endregion

  #region Measure Function Tests

  public void SetMeasureFunc_changes_node_type_to_text()
  {
    FlexNode node = new();
    node.NodeType.ShouldBe(NodeType.Default);

    node.SetMeasureFunc((_, _, _, _, _) => new YGSize(50, 50));

    node.NodeType.ShouldBe(NodeType.Text);
    node.HasMeasureFunc.ShouldBeTrue();
  }

  public void SetMeasureFunc_null_resets_node_type()
  {
    FlexNode node = new();
    node.SetMeasureFunc((_, _, _, _, _) => new YGSize(50, 50));
    node.NodeType.ShouldBe(NodeType.Text);

    node.SetMeasureFunc(null);

    node.NodeType.ShouldBe(NodeType.Default);
    node.HasMeasureFunc.ShouldBeFalse();
  }

  public void SetMeasureFunc_fails_with_children()
  {
    FlexNode node = new();
    node.InsertChild(new FlexNode(), 0);

    Should.Throw<YogaAssertException>(() =>
        node.SetMeasureFunc((_, _, _, _, _) => new YGSize(50, 50)));
  }

  #endregion

  #region Direction Resolution Tests

  public void ResolveDirection_returns_inherit_direction()
  {
    FlexNode node = new();
    node.Style.Direction = Direction.LTR;

    node.ResolveDirection(Direction.RTL).ShouldBe(Direction.LTR);
  }

  public void ResolveDirection_inherits_from_owner()
  {
    FlexNode node = new();
    node.Style.Direction = Direction.Inherit;

    node.ResolveDirection(Direction.RTL).ShouldBe(Direction.RTL);
  }

  public void ResolveDirection_defaults_to_ltr()
  {
    FlexNode node = new();
    node.Style.Direction = Direction.Inherit;

    node.ResolveDirection(Direction.Inherit).ShouldBe(Direction.LTR);
  }

  #endregion

  #region Config Tests

  public void SetConfig_fails_on_null()
  {
    FlexNode node = new();

    Should.Throw<ArgumentNullException>(() => node.SetConfig(null!));
  }

  public void SetConfig_fails_when_web_defaults_differ()
  {
    FlexConfig firstConfig = new() { UseWebDefaults = false };
    FlexConfig secondConfig = new() { UseWebDefaults = true };
    FlexNode node = new(firstConfig);

    Should.Throw<YogaAssertException>(() => node.SetConfig(secondConfig));
  }

  public void SetConfig_dirties_on_layout_invalidating_change()
  {
    FlexConfig firstConfig = new();
    FlexConfig secondConfig = new() { Errata = Errata.StretchFlexBasis };

    FlexNode node = new(firstConfig);
    node.SetDirty(false);

    node.SetConfig(secondConfig);

    node.IsDirty.ShouldBeTrue();
  }

  #endregion

  #region Child Access Tests

  public void GetChild_returns_correct_child()
  {
    FlexNode rootNode = new();
    FlexNode child0Node = new();
    FlexNode child1Node = new();

    rootNode.InsertChild(child0Node, 0);
    rootNode.InsertChild(child1Node, 1);

    FlexNode layoutableNode = rootNode.GetChild(0);
    layoutableNode.ShouldBe(child0Node);

    layoutableNode = rootNode.GetChild(1);
    layoutableNode.ShouldBe(child1Node);
  }

  public void ChildCount_returns_correct_count()
  {
    FlexNode rootNode = new();
    rootNode.InsertChild(new FlexNode(), 0);
    rootNode.InsertChild(new FlexNode(), 1);

    rootNode.ChildCount.ShouldBe(2);
  }

  #endregion

  #region State Properties Tests

  public void HasNewLayout_defaults_to_true()
  {
    FlexNode node = new();

    node.HasNewLayout.ShouldBeTrue();
  }

  public void IsDirty_defaults_to_true()
  {
    FlexNode node = new();

    node.IsDirty.ShouldBeTrue();
  }

  public void IsReferenceBaseline_defaults_to_false()
  {
    FlexNode node = new();

    node.IsReferenceBaseline.ShouldBeFalse();
  }

  public void AlwaysFormsContainingBlock_defaults_to_false()
  {
    FlexNode node = new();

    node.AlwaysFormsContainingBlock.ShouldBeFalse();
  }

  #endregion
}
