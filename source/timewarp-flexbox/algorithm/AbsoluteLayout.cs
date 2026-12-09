#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Original C++ source: yoga/algorithm/AbsoluteLayout.h, yoga/algorithm/AbsoluteLayout.cpp
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
#endregion

#region Design
// Absolutely positioned nodes do not participate in flex layout, so their position is resolved
// independently of siblings. Per axis there are two cases (https://www.w3.org/TR/css-flexbox-1/#abspos-items):
// - Insets defined: use them to position the node.
// - No insets: use the parent's justify-content and align-content; with neither set, the child sits at
//   the start (by flex direction) of the leading flex line.
// - Layout delegate: set by CalculateLayout at initialization so AbsoluteLayout can call back into it
//   without a circular compile-time dependency.
// - Width and height without a specified size derive from the opposing offsets when both are defined.
// - Aspect ratio needs exactly one dimension defined (anchor) and the other flexible.
// - A still-missing dimension is measured; if the owner size is defined, the child is constrained to it
//   so text wraps to the owner, matching many browsers.
// - Recursive pass: hidden nodes are skipped. The child's position is only set on the parent's
//   flex-start edge, so with insets it is adjusted by the parent's offset from the containing block;
//   the two nodes can have different main and cross axes, which makes that offset non-trivial.
// - Absolute descendants positioned relative to the current containing block may be written for the
//   first time in this pass even when the child is not dirty, so the path to them is made mutable
//   first.
// - Inline-start inset takes priority over inline-end when both are set and the node has a fixed size,
//   leaving two cases. The position is still written to the flex-start edge, because the algorithm
//   positions on flex-start and fills flex-end at the end if needed.
#endregion

namespace TimeWarp.Flexbox;

internal static class AbsoluteLayout
{
  public static Func<Node, float, float, Direction, SizingMode, SizingMode, float, float, bool, LayoutPassReason, LayoutData, int, int, bool>?
      CalculateLayoutInternal
  { get; set; }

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

    if (float.IsNaN(childWidth) || float.IsNaN(childHeight))
    {
      childWidthSizingMode = float.IsNaN(childWidth)
          ? SizingMode.MaxContent
          : SizingMode.StretchFit;
      childHeightSizingMode = float.IsNaN(childHeight)
          ? SizingMode.MaxContent
          : SizingMode.StretchFit;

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
        childNode.CloneChildrenIfNeeded();
        Direction childDirection = childNode.ResolveDirection(currentNodeDirection);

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
