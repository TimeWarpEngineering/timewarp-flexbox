#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Original C++ tests: tests/YGDefaultValuesTest.cpp, tests/YGDirtiedTest.cpp,
//                     tests/YGNodeChildTest.cpp, tests/YGCloneNodeTest.cpp
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
#endregion

#region Design
// Ports YGDefaultValuesTest.cpp, YGDirtiedTest.cpp, YGNodeChildTest.cpp and YGCloneNodeTest.cpp.
// ResolveFlexShrink returns 0 for root nodes (no owner). With web defaults the style value is 1, but the resolved value is only observable through a child.
#endregion

namespace TimeWarp.Flexbox.Tests.Node_;

using FlexConfig = TimeWarp.Flexbox.Config;
using FlexNode = TimeWarp.Flexbox.Node;
using FlexStyle = TimeWarp.Flexbox.Style;

public class NodeTests
{
  #region Default Values Tests (from YGDefaultValuesTest.cpp)

  public void Assert_default_values()
  {
    FlexNode rootNode = new();

    rootNode.GetChildCount().ShouldBe(0);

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

    rootNode.Layout.Direction.ShouldBe(Direction.Inherit);
  }

  public void Assert_webdefault_values()
  {
    FlexConfig config = new() { UseWebDefaults = true };

    FlexNode rootNode = new(config);

    rootNode.Style.FlexDirection.ShouldBe(FlexDirection.Row);
    rootNode.Style.AlignContent.ShouldBe(Align.Stretch);
    rootNode.Config.UseWebDefaults.ShouldBeTrue();
  }

  public void Assert_webdefault_values_reset()
  {
    FlexConfig config = new() { UseWebDefaults = true };
    FlexNode rootNode = new(config);

    rootNode.Reset();

    rootNode.Style.FlexDirection.ShouldBe(FlexDirection.Row);
    rootNode.Style.AlignContent.ShouldBe(Align.Stretch);
    rootNode.Config.UseWebDefaults.ShouldBeTrue();
  }

  public void Assert_box_sizing_border_box()
  {
    FlexNode rootNode = new();

    rootNode.Style.BoxSizing.ShouldBe(BoxSizing.BorderBox);
  }

  #endregion

  #region Dirtied Tests (from YGDirtiedTest.cpp)

  public void Dirtied_callback_called_on_explicit_dirty()
  {
    FlexNode rootNode = new();
    rootNode.Style.AlignItems = Align.FlexStart;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100));

    rootNode.SetDirty(false);

    int dirtiedCount = 0;
    rootNode.Context = 0;
    rootNode.DirtiedFunc = _ =>
    {
      dirtiedCount++;
    };

    dirtiedCount.ShouldBe(0);
    rootNode.SetDirty(true);
    dirtiedCount.ShouldBe(1);

    rootNode.SetDirty(true);
    dirtiedCount.ShouldBe(1);
  }

  public void Dirtied_propagation()
  {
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

    rootNode.SetDirty(false);
    child0Node.SetDirty(false);
    child1Node.SetDirty(false);

    int dirtiedCount = 0;
    rootNode.DirtiedFunc = _ => dirtiedCount++;

    dirtiedCount.ShouldBe(0);

    child0Node.MarkDirtyAndPropagate();
    dirtiedCount.ShouldBe(1);

    child0Node.MarkDirtyAndPropagate();
    dirtiedCount.ShouldBe(1);
  }

  public void Dirtied_hierarchy_only_notifies_correct_node()
  {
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

    rootNode.SetDirty(false);
    child0Node.SetDirty(false);
    child1Node.SetDirty(false);

    int child0DirtiedCount = 0;
    child0Node.DirtiedFunc = _ => child0DirtiedCount++;

    child0DirtiedCount.ShouldBe(0);

    rootNode.MarkDirtyAndPropagate();
    child0DirtiedCount.ShouldBe(0);

    child1Node.MarkDirtyAndPropagate();
    child0DirtiedCount.ShouldBe(0);

    child0Node.SetDirty(false);
    child0Node.MarkDirtyAndPropagate();
    child0DirtiedCount.ShouldBe(1);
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

    rootNode.GetChildCount().ShouldBe(3);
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
    rootNode.GetChildCount().ShouldBe(1);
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
    rootNode.GetChildCount().ShouldBe(1);
  }

  public void RemoveChild_by_index_removes_correct_child()
  {
    FlexNode rootNode = new();
    FlexNode child0Node = new();
    FlexNode child1Node = new();

    rootNode.InsertChild(child0Node, 0);
    rootNode.InsertChild(child1Node, 1);

    rootNode.RemoveChild(0);

    rootNode.GetChildCount().ShouldBe(1);
    rootNode.GetChild(0).ShouldBe(child1Node);
  }

  public void ReplaceChild_replaces_at_index()
  {
    FlexNode rootNode = new();
    FlexNode child0Node = new();
    FlexNode child1Node = new();
    FlexNode replacementNode = new();

    rootNode.InsertChild(child0Node, 0);
    rootNode.InsertChild(child1Node, 1);

    rootNode.ReplaceChild(replacementNode, 0);

    rootNode.GetChildCount().ShouldBe(2);
    rootNode.GetChild(0).ShouldBe(replacementNode);
    rootNode.GetChild(1).ShouldBe(child1Node);
  }

  public void ReplaceChild_by_reference()
  {
    FlexNode rootNode = new();
    FlexNode child0Node = new();
    FlexNode child1Node = new();
    FlexNode replacementNode = new();

    rootNode.InsertChild(child0Node, 0);
    rootNode.InsertChild(child1Node, 1);

    rootNode.ReplaceChild(child0Node, replacementNode);

    rootNode.GetChildCount().ShouldBe(2);
    rootNode.GetChild(0).ShouldBe(replacementNode);
    rootNode.GetChild(1).ShouldBe(child1Node);
  }

  public void ClearChildren_removes_all_children()
  {
    FlexNode rootNode = new();
    rootNode.InsertChild(new FlexNode(), 0);
    rootNode.InsertChild(new FlexNode(), 1);
    rootNode.InsertChild(new FlexNode(), 2);

    rootNode.ClearChildren();

    rootNode.GetChildCount().ShouldBe(0);
  }

  public void SetChildren_replaces_all_children()
  {
    FlexNode rootNode = new();
    rootNode.InsertChild(new FlexNode(), 0);

    FlexNode newChild0Node = new();
    FlexNode newChild1Node = new();

    rootNode.SetChildren([newChild0Node, newChild1Node]);

    rootNode.GetChildCount().ShouldBe(2);
    rootNode.GetChild(0).ShouldBe(newChild0Node);
    rootNode.GetChild(1).ShouldBe(newChild1Node);
  }

  #endregion

  #region Display Contents Tests

  public void ContentsChildrenCount_tracks_display_contents_children()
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

  public void ContentsChildrenCount_decrements_on_remove()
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

    cloneNode.GetChildCount().ShouldBe(1);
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
    FlexConfig secondConfig = new();
    secondConfig.SetErrata(Errata.StretchFlexBasis);

    FlexNode node = new(firstConfig);
    node.SetDirty(false);

    node.SetConfig(secondConfig);

    node.IsDirty.ShouldBeTrue();
  }

  #endregion

  #region ILayoutableNode Interface Tests

  public void GetChild_returns_correct_child()
  {
    FlexNode rootNode = new();
    FlexNode child0Node = new();
    FlexNode child1Node = new();

    rootNode.InsertChild(child0Node, 0);
    rootNode.InsertChild(child1Node, 1);

    ILayoutableNode layoutableNode = rootNode.GetChild(0);
    layoutableNode.ShouldBe(child0Node);

    layoutableNode = rootNode.GetChild(1);
    layoutableNode.ShouldBe(child1Node);
  }

  public void GetChildCount_returns_correct_count()
  {
    FlexNode rootNode = new();
    rootNode.InsertChild(new FlexNode(), 0);
    rootNode.InsertChild(new FlexNode(), 1);

    rootNode.GetChildCount().ShouldBe(2);
  }

  public void GetDisplay_returns_style_display()
  {
    FlexNode node = new();
    node.Style.Display = Display.None;

    ((ILayoutableNode)node).GetDisplay().ShouldBe(Display.None);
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
