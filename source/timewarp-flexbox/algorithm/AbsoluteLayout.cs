#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Original C++ source: yoga/algorithm/AbsoluteLayout.h, yoga/algorithm/AbsoluteLayout.cpp
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
#endregion

namespace TimeWarp.Flexbox;

/// <summary>
/// Handles layout of absolutely positioned children.
/// </summary>
/// <remarks>
/// Absolutely positioned nodes do not participate in flex layout and thus their
/// positions can be determined independently from the rest of their siblings.
/// For each axis there are essentially two cases:
/// <list type="number">
/// <item>The node has insets defined. In this case we can just use these to
/// determine the position of the node.</item>
/// <item>The node does not have insets defined. In this case we look at the style
/// of the parent to position the node. Things like justify content and
/// align content will move absolute children around. If none of these
/// special properties are defined, the child is positioned at the start
/// (defined by flex direction) of the leading flex line.</item>
/// </list>
/// See: https://www.w3.org/TR/css-flexbox-1/#abspos-items
/// </remarks>
internal static class AbsoluteLayout
{
  /// <summary>
  /// Delegate for the internal layout calculation function.
  /// This is set by CalculateLayout during initialization.
  /// </summary>
  /// <remarks>
  /// This delegate pattern allows AbsoluteLayout to call back into CalculateLayout
  /// without creating a circular compile-time dependency. The CalculateLayout module
  /// sets this delegate when it initializes.
  /// </remarks>
  public static Func<Node, float, float, Direction, SizingMode, SizingMode, float, float, bool, LayoutPassReason, LayoutData, int, int, bool>?
      CalculateLayoutInternal
  { get; set; }

  /// <summary>
  /// Lays out an absolutely positioned child.
  /// </summary>
  /// <param name="containingNode">The containing block node.</param>
  /// <param name="node">The parent node (may differ from containing block for static positioning).</param>
  /// <param name="childNode">The child to layout.</param>
  /// <param name="containingBlockWidth">Width of the containing block.</param>
  /// <param name="containingBlockHeight">Height of the containing block.</param>
  /// <param name="widthSizingMode">The width sizing mode.</param>
  /// <param name="direction">The resolved direction.</param>
  /// <param name="layoutMarkerLayoutData">Layout tracking data.</param>
  /// <param name="depth">Current recursion depth.</param>
  /// <param name="generationCount">Current generation count for cache invalidation.</param>
  public static void LayoutAbsoluteChild(
      Node containingNode,
      Node node,
      Node childNode,
      float containingBlockWidth,
      float containingBlockHeight,
      SizingMode widthSizingMode,
      Direction direction,
      LayoutData layoutMarkerLayoutData,
      int depth,
      int generationCount)
  {
    ArgumentNullException.ThrowIfNull(containingNode);
    ArgumentNullException.ThrowIfNull(node);
    ArgumentNullException.ThrowIfNull(childNode);

    if (CalculateLayoutInternal is null)
    {
      throw new InvalidOperationException(
          "AbsoluteLayout.CalculateLayoutInternal must be set before calling LayoutAbsoluteChild. " +
          "This is typically done by the CalculateLayout module during initialization.");
    }

    FlexDirection mainAxisFlexDirection = node.Style.FlexDirection.ResolveDirection(direction);
    FlexDirection crossAxisFlexDirection = mainAxisFlexDirection.ResolveCrossDirection(direction);
    bool isMainAxisRow = mainAxisFlexDirection.IsRow();

    float childWidth = float.NaN;
    float childHeight = float.NaN;
    SizingMode childWidthSizingMode = SizingMode.MaxContent;
    SizingMode childHeightSizingMode = SizingMode.MaxContent;

    float marginRow = childNode.Style.ComputeMarginForAxis(FlexDirection.Row, containingBlockWidth);
    float marginColumn = childNode.Style.ComputeMarginForAxis(FlexDirection.Column, containingBlockWidth);

    if (childNode.HasDefiniteLength(Dimension.Width, containingBlockWidth))
    {
      childWidth = childNode.GetResolvedDimension(
          direction,
          Dimension.Width,
          containingBlockWidth,
          containingBlockWidth).Unwrap() + marginRow;
    }
    else
    {
      // If the child doesn't have a specified width, compute the width based on
      // the left/right offsets if they're defined.
      if (childNode.Style.IsFlexStartPositionDefined(FlexDirection.Row, direction) &&
          childNode.Style.IsFlexEndPositionDefined(FlexDirection.Row, direction) &&
          !childNode.Style.IsFlexStartPositionAuto(FlexDirection.Row, direction) &&
          !childNode.Style.IsFlexEndPositionAuto(FlexDirection.Row, direction))
      {
        childWidth =
            containingNode.Layout.GetMeasuredDimension(Dimension.Width) -
            (containingNode.Style.ComputeFlexStartBorder(FlexDirection.Row, direction) +
             containingNode.Style.ComputeFlexEndBorder(FlexDirection.Row, direction)) -
            (childNode.Style.ComputeFlexStartPosition(FlexDirection.Row, direction, containingBlockWidth) +
             childNode.Style.ComputeFlexEndPosition(FlexDirection.Row, direction, containingBlockWidth));
        childWidth = BoundAxis.BoundAxisValue(
            childNode,
            FlexDirection.Row,
            direction,
            childWidth,
            containingBlockWidth,
            containingBlockWidth);
      }
    }

    if (childNode.HasDefiniteLength(Dimension.Height, containingBlockHeight))
    {
      childHeight = childNode.GetResolvedDimension(
          direction,
          Dimension.Height,
          containingBlockHeight,
          containingBlockWidth).Unwrap() + marginColumn;
    }
    else
    {
      // If the child doesn't have a specified height, compute the height based
      // on the top/bottom offsets if they're defined.
      if (childNode.Style.IsFlexStartPositionDefined(FlexDirection.Column, direction) &&
          childNode.Style.IsFlexEndPositionDefined(FlexDirection.Column, direction) &&
          !childNode.Style.IsFlexStartPositionAuto(FlexDirection.Column, direction) &&
          !childNode.Style.IsFlexEndPositionAuto(FlexDirection.Column, direction))
      {
        childHeight =
            containingNode.Layout.GetMeasuredDimension(Dimension.Height) -
            (containingNode.Style.ComputeFlexStartBorder(FlexDirection.Column, direction) +
             containingNode.Style.ComputeFlexEndBorder(FlexDirection.Column, direction)) -
            (childNode.Style.ComputeFlexStartPosition(FlexDirection.Column, direction, containingBlockHeight) +
             childNode.Style.ComputeFlexEndPosition(FlexDirection.Column, direction, containingBlockHeight));
        childHeight = BoundAxis.BoundAxisValue(
            childNode,
            FlexDirection.Column,
            direction,
            childHeight,
            containingBlockHeight,
            containingBlockWidth);
      }
    }

    // Exactly one dimension needs to be defined for us to be able to do aspect
    // ratio calculation. One dimension being the anchor and the other being flexible.
    Style childStyle = childNode.Style;
    if (float.IsNaN(childWidth) ^ float.IsNaN(childHeight))
    {
      if (childStyle.AspectRatio.IsDefined)
      {
        if (float.IsNaN(childWidth))
        {
          childWidth = marginRow +
              (childHeight - marginColumn) * childStyle.AspectRatio.Unwrap();
        }
        else if (float.IsNaN(childHeight))
        {
          childHeight = marginColumn +
              (childWidth - marginRow) / childStyle.AspectRatio.Unwrap();
        }
      }
    }

    // If we're still missing one or the other dimension, measure the content.
    if (float.IsNaN(childWidth) || float.IsNaN(childHeight))
    {
      childWidthSizingMode = float.IsNaN(childWidth)
          ? SizingMode.MaxContent
          : SizingMode.StretchFit;
      childHeightSizingMode = float.IsNaN(childHeight)
          ? SizingMode.MaxContent
          : SizingMode.StretchFit;

      // If the size of the owner is defined then try to constrain the absolute
      // child to that size as well. This allows text within the absolute child
      // to wrap to the size of its owner. This is the same behavior as many
      // browsers implement.
      if (!isMainAxisRow && float.IsNaN(childWidth) &&
          widthSizingMode != SizingMode.MaxContent &&
          !float.IsNaN(containingBlockWidth) && containingBlockWidth > 0)
      {
        childWidth = containingBlockWidth;
        childWidthSizingMode = SizingMode.FitContent;
      }

      CalculateLayoutInternal(
          childNode,
          childWidth,
          childHeight,
          direction,
          childWidthSizingMode,
          childHeightSizingMode,
          containingBlockWidth,
          containingBlockHeight,
          false,
          LayoutPassReason.AbsMeasureChild,
          layoutMarkerLayoutData,
          depth,
          generationCount);

      childWidth = childNode.Layout.GetMeasuredDimension(Dimension.Width) +
          childNode.Style.ComputeMarginForAxis(FlexDirection.Row, containingBlockWidth);
      childHeight = childNode.Layout.GetMeasuredDimension(Dimension.Height) +
          childNode.Style.ComputeMarginForAxis(FlexDirection.Column, containingBlockWidth);
    }

    CalculateLayoutInternal(
        childNode,
        childWidth,
        childHeight,
        direction,
        SizingMode.StretchFit,
        SizingMode.StretchFit,
        containingBlockWidth,
        containingBlockHeight,
        true,
        LayoutPassReason.AbsLayout,
        layoutMarkerLayoutData,
        depth,
        generationCount);

    PositionAbsoluteChild(
        containingNode,
        node,
        childNode,
        direction,
        mainAxisFlexDirection,
        isMainAxis: true,
        containingBlockWidth,
        containingBlockHeight);

    PositionAbsoluteChild(
        containingNode,
        node,
        childNode,
        direction,
        crossAxisFlexDirection,
        isMainAxis: false,
        containingBlockWidth,
        containingBlockHeight);
  }

  /// <summary>
  /// Recursively lays out all absolute descendants.
  /// </summary>
  /// <param name="containingNode">The containing block node.</param>
  /// <param name="currentNode">The current node being processed.</param>
  /// <param name="widthSizingMode">The width sizing mode.</param>
  /// <param name="currentNodeDirection">Direction of the current node.</param>
  /// <param name="layoutMarkerLayoutData">Layout tracking data.</param>
  /// <param name="currentDepth">Current recursion depth.</param>
  /// <param name="generationCount">Current generation count.</param>
  /// <param name="currentNodeLeftOffsetFromContainingBlock">Left offset from containing block.</param>
  /// <param name="currentNodeTopOffsetFromContainingBlock">Top offset from containing block.</param>
  /// <param name="containingNodeAvailableInnerWidth">Available inner width of containing block.</param>
  /// <param name="containingNodeAvailableInnerHeight">Available inner height of containing block.</param>
  /// <returns>True if any absolute descendant has new layout.</returns>
  public static bool LayoutAbsoluteDescendants(
      Node containingNode,
      Node currentNode,
      SizingMode widthSizingMode,
      Direction currentNodeDirection,
      LayoutData layoutMarkerLayoutData,
      int currentDepth,
      int generationCount,
      float currentNodeLeftOffsetFromContainingBlock,
      float currentNodeTopOffsetFromContainingBlock,
      float containingNodeAvailableInnerWidth,
      float containingNodeAvailableInnerHeight)
  {
    ArgumentNullException.ThrowIfNull(containingNode);
    ArgumentNullException.ThrowIfNull(currentNode);

    bool hasNewLayout = false;

    foreach (Node childNode in currentNode.LayoutLayoutableChildren)
    {
      if (childNode.Style.Display == Display.None)
      {
        // Skip hidden nodes
      }
      else if (childNode.Style.PositionType == PositionType.Absolute)
      {
        bool absoluteErrata = currentNode.HasErrata(Errata.AbsolutePercentAgainstInnerSize);
        float containingBlockWidth = absoluteErrata
            ? containingNodeAvailableInnerWidth
            : containingNode.Layout.GetMeasuredDimension(Dimension.Width) -
              containingNode.Style.ComputeBorderForAxis(FlexDirection.Row);
        float containingBlockHeight = absoluteErrata
            ? containingNodeAvailableInnerHeight
            : containingNode.Layout.GetMeasuredDimension(Dimension.Height) -
              containingNode.Style.ComputeBorderForAxis(FlexDirection.Column);

        LayoutAbsoluteChild(
            containingNode,
            currentNode,
            childNode,
            containingBlockWidth,
            containingBlockHeight,
            widthSizingMode,
            currentNodeDirection,
            layoutMarkerLayoutData,
            currentDepth,
            generationCount);

        hasNewLayout = hasNewLayout || childNode.HasNewLayout;

        // At this point the child has its position set but only on its the
        // parent's flexStart edge. Additionally, this position should be
        // interpreted relative to the containing block of the child if it had
        // insets defined. So we need to adjust the position by subtracting the
        // the parents offset from the containing block. However, getting that
        // offset is complicated since the two nodes can have different main/cross
        // axes.
        FlexDirection parentMainAxisFlexDirection = currentNode.Style.FlexDirection.ResolveDirection(currentNodeDirection);
        FlexDirection parentCrossAxisFlexDirection = parentMainAxisFlexDirection.ResolveCrossDirection(currentNodeDirection);

        if (TrailingPosition.NeedsTrailingPosition(parentMainAxisFlexDirection))
        {
          bool mainInsetsDefined = parentMainAxisFlexDirection.IsRow()
              ? childNode.Style.HorizontalInsetsDefined()
              : childNode.Style.VerticalInsetsDefined();
          TrailingPosition.SetChildTrailingPosition(
              mainInsetsDefined ? containingNode : currentNode,
              childNode,
              parentMainAxisFlexDirection);
        }

        if (TrailingPosition.NeedsTrailingPosition(parentCrossAxisFlexDirection))
        {
          bool crossInsetsDefined = parentCrossAxisFlexDirection.IsRow()
              ? childNode.Style.HorizontalInsetsDefined()
              : childNode.Style.VerticalInsetsDefined();
          TrailingPosition.SetChildTrailingPosition(
              crossInsetsDefined ? containingNode : currentNode,
              childNode,
              parentCrossAxisFlexDirection);
        }

        // At this point we know the left and top physical edges of the child are
        // set with positions that are relative to the containing block if insets
        // are defined
        float childLeftPosition = childNode.Layout.GetPosition(PhysicalEdge.Left);
        float childTopPosition = childNode.Layout.GetPosition(PhysicalEdge.Top);

        float childLeftOffsetFromParent = childNode.Style.HorizontalInsetsDefined()
            ? (childLeftPosition - currentNodeLeftOffsetFromContainingBlock)
            : childLeftPosition;
        float childTopOffsetFromParent = childNode.Style.VerticalInsetsDefined()
            ? (childTopPosition - currentNodeTopOffsetFromContainingBlock)
            : childTopPosition;

        childNode.SetLayoutPosition(childLeftOffsetFromParent, PhysicalEdge.Left);
        childNode.SetLayoutPosition(childTopOffsetFromParent, PhysicalEdge.Top);
      }
      else if (childNode.Style.PositionType == PositionType.Static &&
               !childNode.AlwaysFormsContainingBlock)
      {
        // We may write new layout results for absolute descendants of "child"
        // which are positioned relative to the current containing block instead
        // of their parent. "child" may not be dirty, or have new constraints, so
        // absolute positioning may be the first time during this layout pass that
        // we need to mutate these descendents. Make sure the path of
        // nodes to them is mutable before positioning.
        childNode.CloneChildrenIfNeeded();
        Direction childDirection = childNode.ResolveDirection(currentNodeDirection);

        // By now all descendants of the containing block that are not absolute
        // will have their positions set for left and top.
        float childLeftOffsetFromContainingBlock =
            currentNodeLeftOffsetFromContainingBlock +
            childNode.Layout.GetPosition(PhysicalEdge.Left);
        float childTopOffsetFromContainingBlock =
            currentNodeTopOffsetFromContainingBlock +
            childNode.Layout.GetPosition(PhysicalEdge.Top);

        hasNewLayout = LayoutAbsoluteDescendants(
            containingNode,
            childNode,
            widthSizingMode,
            childDirection,
            layoutMarkerLayoutData,
            currentDepth + 1,
            generationCount,
            childLeftOffsetFromContainingBlock,
            childTopOffsetFromContainingBlock,
            containingNodeAvailableInnerWidth,
            containingNodeAvailableInnerHeight) || hasNewLayout;

        if (hasNewLayout)
        {
          childNode.HasNewLayout = hasNewLayout;
        }
      }
    }

    return hasNewLayout;
  }

  #region Private Helper Methods

  private static void SetFlexStartLayoutPosition(
      Node parentNode,
      Node childNode,
      Direction direction,
      FlexDirection flexDirection,
      float containingBlockWidth)
  {
    float position = childNode.Style.ComputeFlexStartMargin(flexDirection, direction, containingBlockWidth) +
        parentNode.Layout.GetBorder(flexDirection.FlexStartEdge());

    if (!childNode.HasErrata(Errata.AbsolutePositionWithoutInsetsExcludesPadding))
    {
      position += parentNode.Layout.GetPadding(flexDirection.FlexStartEdge());
    }

    childNode.SetLayoutPosition(position, flexDirection.FlexStartEdge());
  }

  private static void SetFlexEndLayoutPosition(
      Node parentNode,
      Node childNode,
      Direction direction,
      FlexDirection flexDirection,
      float containingBlockWidth)
  {
    float flexEndPosition = parentNode.Layout.GetBorder(flexDirection.FlexEndEdge()) +
        childNode.Style.ComputeFlexEndMargin(flexDirection, direction, containingBlockWidth);

    if (!childNode.HasErrata(Errata.AbsolutePositionWithoutInsetsExcludesPadding))
    {
      flexEndPosition += parentNode.Layout.GetPadding(flexDirection.FlexEndEdge());
    }

    childNode.SetLayoutPosition(
        TrailingPosition.GetPositionOfOppositeEdge(flexEndPosition, flexDirection, parentNode, childNode),
        flexDirection.FlexStartEdge());
  }

  private static void SetCenterLayoutPosition(
      Node parentNode,
      Node childNode,
      Direction direction,
      FlexDirection flexDirection,
      float containingBlockWidth)
  {
    float parentContentBoxSize =
        parentNode.Layout.GetMeasuredDimension(flexDirection.GetDimension()) -
        parentNode.Layout.GetBorder(flexDirection.FlexStartEdge()) -
        parentNode.Layout.GetBorder(flexDirection.FlexEndEdge());

    if (!childNode.HasErrata(Errata.AbsolutePositionWithoutInsetsExcludesPadding))
    {
      parentContentBoxSize -= parentNode.Layout.GetPadding(flexDirection.FlexStartEdge());
      parentContentBoxSize -= parentNode.Layout.GetPadding(flexDirection.FlexEndEdge());
    }

    float childOuterSize =
        childNode.Layout.GetMeasuredDimension(flexDirection.GetDimension()) +
        childNode.Style.ComputeMarginForAxis(flexDirection, containingBlockWidth);

    float position = (parentContentBoxSize - childOuterSize) / 2.0f +
        parentNode.Layout.GetBorder(flexDirection.FlexStartEdge()) +
        childNode.Style.ComputeFlexStartMargin(flexDirection, direction, containingBlockWidth);

    if (!childNode.HasErrata(Errata.AbsolutePositionWithoutInsetsExcludesPadding))
    {
      position += parentNode.Layout.GetPadding(flexDirection.FlexStartEdge());
    }

    childNode.SetLayoutPosition(position, flexDirection.FlexStartEdge());
  }

  private static void JustifyAbsoluteChild(
      Node parentNode,
      Node childNode,
      Direction direction,
      FlexDirection mainAxisFlexDirection,
      float containingBlockWidth)
  {
    Justify parentJustifyContentJustify = parentNode.Style.JustifyContent;
    switch (parentJustifyContentJustify)
    {
      case Justify.FlexStart:
      case Justify.SpaceBetween:
        SetFlexStartLayoutPosition(parentNode, childNode, direction, mainAxisFlexDirection, containingBlockWidth);
        break;
      case Justify.FlexEnd:
        SetFlexEndLayoutPosition(parentNode, childNode, direction, mainAxisFlexDirection, containingBlockWidth);
        break;
      case Justify.Center:
      case Justify.SpaceAround:
      case Justify.SpaceEvenly:
        SetCenterLayoutPosition(parentNode, childNode, direction, mainAxisFlexDirection, containingBlockWidth);
        break;
      default:
        break;
    }
  }

  private static void AlignAbsoluteChild(
      Node parentNode,
      Node childNode,
      Direction direction,
      FlexDirection crossAxisFlexDirection,
      float containingBlockWidth)
  {
    Align itemAlign = AlignUtils.ResolveChildAlignment(parentNode, childNode);
    Wrap parentWrap = parentNode.Style.FlexWrap;

    if (parentWrap == Wrap.WrapReverse)
    {
      if (itemAlign == Align.FlexEnd)
      {
        itemAlign = Align.FlexStart;
      }
      else if (itemAlign != Align.Center)
      {
        itemAlign = Align.FlexEnd;
      }
    }

    switch (itemAlign)
    {
      case Align.Auto:
      case Align.FlexStart:
      case Align.Baseline:
      case Align.SpaceAround:
      case Align.SpaceBetween:
      case Align.Stretch:
      case Align.SpaceEvenly:
        SetFlexStartLayoutPosition(parentNode, childNode, direction, crossAxisFlexDirection, containingBlockWidth);
        break;
      case Align.FlexEnd:
        SetFlexEndLayoutPosition(parentNode, childNode, direction, crossAxisFlexDirection, containingBlockWidth);
        break;
      case Align.Center:
        SetCenterLayoutPosition(parentNode, childNode, direction, crossAxisFlexDirection, containingBlockWidth);
        break;
      default:
        break;
    }
  }

  private static void PositionAbsoluteChild(
      Node containingNode,
      Node parentNode,
      Node childNode,
      Direction direction,
      FlexDirection flexDirection,
      bool isMainAxis,
      float containingBlockWidth,
      float containingBlockHeight)
  {
    bool isAxisRow = flexDirection.IsRow();
    float containingBlockSize = isAxisRow ? containingBlockWidth : containingBlockHeight;

    // The inline-start position takes priority over the end position in the case
    // that they are both set and the node has a fixed width. Thus we only have 2
    // cases here: if inline-start is defined and if inline-end is defined.
    //
    // Despite checking inline-start to honor prioritization of insets, we write
    // to the flex-start edge because this algorithm works by positioning on the
    // flex-start edge and then filling in the flex-end direction at the end if
    // necessary.
    if (childNode.Style.IsInlineStartPositionDefined(flexDirection, direction) &&
        !childNode.Style.IsInlineStartPositionAuto(flexDirection, direction))
    {
      float positionRelativeToInlineStart =
          childNode.Style.ComputeInlineStartPosition(flexDirection, direction, containingBlockSize) +
          containingNode.Style.ComputeInlineStartBorder(flexDirection, direction) +
          childNode.Style.ComputeInlineStartMargin(flexDirection, direction, containingBlockSize);

      float positionRelativeToFlexStart =
          flexDirection.InlineStartEdge(direction) != flexDirection.FlexStartEdge()
              ? TrailingPosition.GetPositionOfOppositeEdge(
                  positionRelativeToInlineStart, flexDirection, containingNode, childNode)
              : positionRelativeToInlineStart;

      childNode.SetLayoutPosition(positionRelativeToFlexStart, flexDirection.FlexStartEdge());
    }
    else if (childNode.Style.IsInlineEndPositionDefined(flexDirection, direction) &&
             !childNode.Style.IsInlineEndPositionAuto(flexDirection, direction))
    {
      float positionRelativeToInlineStart =
          containingNode.Layout.GetMeasuredDimension(flexDirection.GetDimension()) -
          childNode.Layout.GetMeasuredDimension(flexDirection.GetDimension()) -
          containingNode.Style.ComputeInlineEndBorder(flexDirection, direction) -
          childNode.Style.ComputeInlineEndMargin(flexDirection, direction, containingBlockSize) -
          childNode.Style.ComputeInlineEndPosition(flexDirection, direction, containingBlockSize);

      float positionRelativeToFlexStart =
          flexDirection.InlineStartEdge(direction) != flexDirection.FlexStartEdge()
              ? TrailingPosition.GetPositionOfOppositeEdge(
                  positionRelativeToInlineStart, flexDirection, containingNode, childNode)
              : positionRelativeToInlineStart;

      childNode.SetLayoutPosition(positionRelativeToFlexStart, flexDirection.FlexStartEdge());
    }
    else
    {
      if (isMainAxis)
      {
        JustifyAbsoluteChild(parentNode, childNode, direction, flexDirection, containingBlockWidth);
      }
      else
      {
        AlignAbsoluteChild(parentNode, childNode, direction, flexDirection, containingBlockWidth);
      }
    }
  }

  #endregion
}
