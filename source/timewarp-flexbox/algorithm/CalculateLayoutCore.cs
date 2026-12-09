#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Original C++ source: yoga/algorithm/CalculateLayout.cpp (lines 1214-2139)
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
#endregion

namespace TimeWarp.Flexbox;

/// <summary>
/// The core layout algorithm implementation.
/// Implements all 11 steps of the flexbox layout algorithm.
/// </summary>
internal static class CalculateLayoutCore
{
  /// <summary>
  /// The main recursive layout function that implements the 11-step flexbox algorithm.
  /// </summary>
  public static void Calculate(
      Node node,
      float availableWidth,
      float availableHeight,
      Direction ownerDirection,
      SizingMode widthSizingMode,
      SizingMode heightSizingMode,
      float ownerWidth,
      float ownerHeight,
      bool performLayout,
      LayoutPassReason layoutPassReason,
      LayoutData layoutMarkerLayoutData,
      int depth,
      int generationCount)
  {
    ArgumentNullException.ThrowIfNull(node);
    ArgumentNullException.ThrowIfNull(layoutMarkerLayoutData);

    // Assertions
    YogaAssert.Assert(
        node,
        !float.IsNaN(availableWidth) || widthSizingMode == SizingMode.MaxContent,
        "availableWidth is indefinite so widthSizingMode must be SizingMode.MaxContent");
    YogaAssert.Assert(
        node,
        !float.IsNaN(availableHeight) || heightSizingMode == SizingMode.MaxContent,
        "availableHeight is indefinite so heightSizingMode must be SizingMode.MaxContent");

    if (performLayout)
    {
      layoutMarkerLayoutData.Layouts++;
    }
    else
    {
      layoutMarkerLayoutData.Measures++;
    }

    // Set the resolved direction in the node's layout.
    Direction direction = node.ResolveDirection(ownerDirection);
    node.Layout.SetDirection(direction);

    FlexDirection flexRowFlexDirection = FlexDirection.Row.ResolveDirection(direction);
    FlexDirection flexColumnFlexDirection = FlexDirection.Column.ResolveDirection(direction);

    PhysicalEdge startPhysicalEdge = direction == Direction.LTR ? PhysicalEdge.Left : PhysicalEdge.Right;
    PhysicalEdge endPhysicalEdge = direction == Direction.LTR ? PhysicalEdge.Right : PhysicalEdge.Left;

    // Set margins
    float marginRowLeading = node.Style.ComputeInlineStartMargin(flexRowFlexDirection, direction, ownerWidth);
    node.Layout.SetMargin(startPhysicalEdge, marginRowLeading);
    float marginRowTrailing = node.Style.ComputeInlineEndMargin(flexRowFlexDirection, direction, ownerWidth);
    node.Layout.SetMargin(endPhysicalEdge, marginRowTrailing);
    float marginColumnLeading = node.Style.ComputeInlineStartMargin(flexColumnFlexDirection, direction, ownerWidth);
    node.Layout.SetMargin(PhysicalEdge.Top, marginColumnLeading);
    float marginColumnTrailing = node.Style.ComputeInlineEndMargin(flexColumnFlexDirection, direction, ownerWidth);
    node.Layout.SetMargin(PhysicalEdge.Bottom, marginColumnTrailing);

    float marginAxisRow = marginRowLeading + marginRowTrailing;
    float marginAxisColumn = marginColumnLeading + marginColumnTrailing;

    // Set borders
    node.Layout.SetBorder(startPhysicalEdge, node.Style.ComputeInlineStartBorder(flexRowFlexDirection, direction));
    node.Layout.SetBorder(endPhysicalEdge, node.Style.ComputeInlineEndBorder(flexRowFlexDirection, direction));
    node.Layout.SetBorder(PhysicalEdge.Top, node.Style.ComputeInlineStartBorder(flexColumnFlexDirection, direction));
    node.Layout.SetBorder(PhysicalEdge.Bottom, node.Style.ComputeInlineEndBorder(flexColumnFlexDirection, direction));

    // Set paddings
    node.Layout.SetPadding(startPhysicalEdge, node.Style.ComputeInlineStartPadding(flexRowFlexDirection, direction, ownerWidth));
    node.Layout.SetPadding(endPhysicalEdge, node.Style.ComputeInlineEndPadding(flexRowFlexDirection, direction, ownerWidth));
    node.Layout.SetPadding(PhysicalEdge.Top, node.Style.ComputeInlineStartPadding(flexColumnFlexDirection, direction, ownerWidth));
    node.Layout.SetPadding(PhysicalEdge.Bottom, node.Style.ComputeInlineEndPadding(flexColumnFlexDirection, direction, ownerWidth));

    // Early return: node has measure function
    if (node.HasMeasureFunc)
    {
      MeasureNode.MeasureNodeWithMeasureFunc(
          node,
          direction,
          availableWidth - marginAxisRow,
          availableHeight - marginAxisColumn,
          widthSizingMode,
          heightSizingMode,
          ownerWidth,
          ownerHeight,
          layoutMarkerLayoutData,
          layoutPassReason);

      LayoutHelpers.CleanupContentsNodesRecursively(node, performLayout);
      return;
    }

    int childCount = node.LayoutChildCount;

    // Early return: no children
    if (childCount == 0)
    {
      MeasureNode.MeasureNodeWithoutChildren(
          node,
          direction,
          availableWidth - marginAxisRow,
          availableHeight - marginAxisColumn,
          widthSizingMode,
          heightSizingMode,
          ownerWidth,
          ownerHeight);

      LayoutHelpers.CleanupContentsNodesRecursively(node, performLayout);
      return;
    }

    // Early return: fixed size optimization (measure only)
    if (!performLayout &&
        MeasureNode.MeasureNodeWithFixedSize(
            node,
            direction,
            availableWidth - marginAxisRow,
            availableHeight - marginAxisColumn,
            widthSizingMode,
            heightSizingMode,
            ownerWidth,
            ownerHeight))
    {
      LayoutHelpers.CleanupContentsNodesRecursively(node, didPerformLayout: false);
      return;
    }

    // At this point we know we're going to perform work.
    node.CloneChildrenIfNeeded();
    node.Layout.SetHadOverflow(false);
    LayoutHelpers.CleanupContentsNodesRecursively(node, performLayout);

    // STEP 1: CALCULATE VALUES FOR REMAINDER OF ALGORITHM
    FlexDirection mainAxisFlexDirection = node.Style.FlexDirection.ResolveDirection(direction);
    FlexDirection crossAxisFlexDirection = mainAxisFlexDirection.ResolveCrossDirection(direction);
    bool isMainAxisRow = mainAxisFlexDirection.IsRow();
    bool isNodeFlexWrap = node.Style.FlexWrap != Wrap.NoWrap;

    float mainAxisOwnerSize = isMainAxisRow ? ownerWidth : ownerHeight;
    float crossAxisOwnerSize = isMainAxisRow ? ownerHeight : ownerWidth;

    float paddingAndBorderAxisMain = BoundAxis.PaddingAndBorderForAxis(node, mainAxisFlexDirection, direction, ownerWidth);
    float paddingAndBorderAxisCross = BoundAxis.PaddingAndBorderForAxis(node, crossAxisFlexDirection, direction, ownerWidth);
    float leadingPaddingAndBorderCross = node.Style.ComputeFlexStartPaddingAndBorder(crossAxisFlexDirection, direction, ownerWidth);

    SizingMode mainDimSizingMode = isMainAxisRow ? widthSizingMode : heightSizingMode;
    SizingMode crossDimSizingMode = isMainAxisRow ? heightSizingMode : widthSizingMode;

    float paddingAndBorderAxisRow = isMainAxisRow ? paddingAndBorderAxisMain : paddingAndBorderAxisCross;
    float paddingAndBorderAxisColumn = isMainAxisRow ? paddingAndBorderAxisCross : paddingAndBorderAxisMain;

    // STEP 2: DETERMINE AVAILABLE SIZE IN MAIN AND CROSS DIRECTIONS
    float availableInnerWidth = LayoutHelpers.CalculateAvailableInnerDimension(
        node, direction, Dimension.Width,
        availableWidth - marginAxisRow, paddingAndBorderAxisRow,
        ownerWidth, ownerWidth);

    float availableInnerHeight = LayoutHelpers.CalculateAvailableInnerDimension(
        node, direction, Dimension.Height,
        availableHeight - marginAxisColumn, paddingAndBorderAxisColumn,
        ownerHeight, ownerWidth);

    float availableInnerMainDim = isMainAxisRow ? availableInnerWidth : availableInnerHeight;
    float availableInnerCrossDim = isMainAxisRow ? availableInnerHeight : availableInnerWidth;

    // STEP 3: DETERMINE FLEX BASIS FOR EACH ITEM
    float totalMainDim = FlexBasis.ComputeFlexBasisForChildren(
        node, availableInnerWidth, availableInnerHeight,
        widthSizingMode, heightSizingMode,
        direction, mainAxisFlexDirection, performLayout,
        layoutMarkerLayoutData, depth, (uint)generationCount);

    if (childCount > 1)
    {
      totalMainDim += node.Style.ComputeGapForAxis(mainAxisFlexDirection, availableInnerMainDim) * (childCount - 1);
    }

    bool mainAxisOverflows = mainDimSizingMode != SizingMode.MaxContent && totalMainDim > availableInnerMainDim;

    if (isNodeFlexWrap && mainAxisOverflows && mainDimSizingMode == SizingMode.FitContent)
    {
      mainDimSizingMode = SizingMode.StretchFit;
    }

    // STEP 4: COLLECT FLEX ITEMS INTO FLEX LINES
    LayoutableChildren<Node>.Enumerator enumerator = node.LayoutLayoutableChildren.GetEnumerator();
    int lineCount = 0;
    float totalLineCrossDim = 0;
    float crossAxisGap = node.Style.ComputeGapForAxis(crossAxisFlexDirection, availableInnerCrossDim);
    float maxLineMainDim = 0;
    Node? pendingChildNode = null;

    // Process all flex lines
    bool hasMoreChildren = true;
    while (hasMoreChildren)
    {
      FlexLine flexLine = FlexLine.CalculateFlexLine(
          node, ownerDirection, ownerWidth, mainAxisOwnerSize,
          availableInnerWidth, availableInnerMainDim,
          ref enumerator, lineCount, pendingChildNode);

      pendingChildNode = flexLine.PendingChildNode;

      // If line has no items and no pending child, we're done
      if (flexLine.ItemsInFlowReadOnlyCollection.Count == 0 && pendingChildNode is null)
      {
        hasMoreChildren = false;
        continue;
      }

      bool canSkipFlex = !performLayout && crossDimSizingMode == SizingMode.StretchFit;

      // STEP 5: RESOLVING FLEXIBLE LENGTHS ON MAIN AXIS
      bool sizeBasedOnContent = false;

      if (mainDimSizingMode != SizingMode.StretchFit)
      {
        Style style = node.Style;
        float minInnerWidth = style.ResolvedMinDimension(direction, Dimension.Width, ownerWidth, ownerWidth).Unwrap() - paddingAndBorderAxisRow;
        float maxInnerWidth = style.ResolvedMaxDimension(direction, Dimension.Width, ownerWidth, ownerWidth).Unwrap() - paddingAndBorderAxisRow;
        float minInnerHeight = style.ResolvedMinDimension(direction, Dimension.Height, ownerHeight, ownerWidth).Unwrap() - paddingAndBorderAxisColumn;
        float maxInnerHeight = style.ResolvedMaxDimension(direction, Dimension.Height, ownerHeight, ownerWidth).Unwrap() - paddingAndBorderAxisColumn;

        float minInnerMainDim = isMainAxisRow ? minInnerWidth : minInnerHeight;
        float maxInnerMainDim = isMainAxisRow ? maxInnerWidth : maxInnerHeight;

        if (!float.IsNaN(minInnerMainDim) && flexLine.SizeConsumed < minInnerMainDim)
        {
          availableInnerMainDim = minInnerMainDim;
        }
        else if (!float.IsNaN(maxInnerMainDim) && flexLine.SizeConsumed > maxInnerMainDim)
        {
          availableInnerMainDim = maxInnerMainDim;
        }
        else
        {
          bool useLegacyStretchBehaviour = node.HasErrata(Errata.StretchFlexBasis);

          if (!useLegacyStretchBehaviour &&
              ((!float.IsNaN(flexLine.FlexLineRunningLayout.TotalFlexGrowFactors) && flexLine.FlexLineRunningLayout.TotalFlexGrowFactors == 0) ||
               (!float.IsNaN(node.ResolveFlexGrow()) && node.ResolveFlexGrow() == 0)))
          {
            availableInnerMainDim = flexLine.SizeConsumed;
          }

          sizeBasedOnContent = !useLegacyStretchBehaviour;
        }
      }

      if (!sizeBasedOnContent && !float.IsNaN(availableInnerMainDim))
      {
        FlexLineRunningLayout flexLineRunningLayout = flexLine.FlexLineRunningLayout;
        flexLineRunningLayout.RemainingFreeSpace = availableInnerMainDim - flexLine.SizeConsumed;
        flexLine.FlexLineRunningLayout = flexLineRunningLayout;
      }
      else if (flexLine.SizeConsumed < 0)
      {
        FlexLineRunningLayout flexLineRunningLayout = flexLine.FlexLineRunningLayout;
        flexLineRunningLayout.RemainingFreeSpace = -flexLine.SizeConsumed;
        flexLine.FlexLineRunningLayout = flexLineRunningLayout;
      }

      if (!canSkipFlex)
      {
        FlexDistribution.ResolveFlexibleLength(
            node, flexLine, mainAxisFlexDirection, crossAxisFlexDirection, direction,
            ownerWidth, mainAxisOwnerSize, availableInnerMainDim, availableInnerCrossDim,
            availableInnerWidth, availableInnerHeight, mainAxisOverflows, crossDimSizingMode,
            performLayout, layoutMarkerLayoutData, depth, (uint)generationCount);
      }

      node.Layout.SetHadOverflow(node.Layout.HadOverflow || flexLine.FlexLineRunningLayout.RemainingFreeSpace < 0);

      // STEP 6: MAIN-AXIS JUSTIFICATION & CROSS-AXIS SIZE DETERMINATION
      JustifyContent.JustifyMainAxis(
          node, flexLine, mainAxisFlexDirection, crossAxisFlexDirection, direction,
          mainDimSizingMode, crossDimSizingMode, mainAxisOwnerSize, ownerWidth,
          availableInnerMainDim, availableInnerCrossDim, availableInnerWidth, performLayout);

      float containerCrossAxis = availableInnerCrossDim;
      if (crossDimSizingMode is SizingMode.MaxContent or SizingMode.FitContent)
      {
        containerCrossAxis = BoundAxis.BoundAxisValue(node, crossAxisFlexDirection, direction,
            flexLine.FlexLineRunningLayout.CrossDim + paddingAndBorderAxisCross, crossAxisOwnerSize, ownerWidth) - paddingAndBorderAxisCross;
      }

      if (!isNodeFlexWrap && crossDimSizingMode == SizingMode.StretchFit)
      {
        FlexLineRunningLayout flexLineRunningLayout = flexLine.FlexLineRunningLayout;
        flexLineRunningLayout.CrossDim = availableInnerCrossDim;
        flexLine.FlexLineRunningLayout = flexLineRunningLayout;
      }

      if (!isNodeFlexWrap)
      {
        FlexLineRunningLayout flexLineRunningLayout = flexLine.FlexLineRunningLayout;
        flexLineRunningLayout.CrossDim = BoundAxis.BoundAxisValue(node, crossAxisFlexDirection, direction,
            flexLine.FlexLineRunningLayout.CrossDim + paddingAndBorderAxisCross, crossAxisOwnerSize, ownerWidth) - paddingAndBorderAxisCross;
        flexLine.FlexLineRunningLayout = flexLineRunningLayout;
      }

      // STEP 7: CROSS-AXIS ALIGNMENT
      if (performLayout)
      {
        PerformCrossAxisAlignment(
            node, flexLine, mainAxisFlexDirection, crossAxisFlexDirection, direction, isMainAxisRow, isNodeFlexWrap,
            availableInnerMainDim, availableInnerCrossDim, availableInnerWidth, availableInnerHeight,
            containerCrossAxis, leadingPaddingAndBorderCross, totalLineCrossDim,
            layoutMarkerLayoutData, depth, generationCount);
      }

      float appliedCrossGap = lineCount != 0 ? crossAxisGap : 0.0f;
      totalLineCrossDim += flexLine.FlexLineRunningLayout.CrossDim + appliedCrossGap;
      maxLineMainDim = Comparison.MaxOrDefined(maxLineMainDim, flexLine.FlexLineRunningLayout.MainDim);

      lineCount++;
      hasMoreChildren = pendingChildNode is not null;
    }

    // STEP 8: MULTI-LINE CONTENT ALIGNMENT
    if (performLayout && (isNodeFlexWrap || Baseline.IsBaselineLayout(node)))
    {
      PerformMultiLineContentAlignment(
          node, direction, mainAxisFlexDirection, crossAxisFlexDirection, isMainAxisRow,
          crossDimSizingMode, availableInnerWidth, availableInnerHeight, availableInnerCrossDim,
          paddingAndBorderAxisCross, crossAxisOwnerSize, ownerWidth,
          leadingPaddingAndBorderCross, crossAxisGap, totalLineCrossDim, lineCount,
          layoutMarkerLayoutData, depth, generationCount);
    }

    // STEP 9: COMPUTING FINAL DIMENSIONS
    node.Layout.SetMeasuredDimension(Dimension.Width,
        BoundAxis.BoundAxisValue(node, FlexDirection.Row, direction,
            availableWidth - marginAxisRow, ownerWidth, ownerWidth));

    node.Layout.SetMeasuredDimension(Dimension.Height,
        BoundAxis.BoundAxisValue(node, FlexDirection.Column, direction,
            availableHeight - marginAxisColumn, ownerHeight, ownerWidth));

    if (mainDimSizingMode == SizingMode.MaxContent ||
        (node.Style.Overflow != Overflow.Scroll && mainDimSizingMode == SizingMode.FitContent))
    {
      node.Layout.SetMeasuredDimension(mainAxisFlexDirection.GetDimension(),
          BoundAxis.BoundAxisValue(node, mainAxisFlexDirection, direction, maxLineMainDim, mainAxisOwnerSize, ownerWidth));
    }
    else if (mainDimSizingMode == SizingMode.FitContent && node.Style.Overflow == Overflow.Scroll)
    {
      node.Layout.SetMeasuredDimension(mainAxisFlexDirection.GetDimension(),
          Comparison.MaxOrDefined(
              Comparison.MinOrDefined(
                  availableInnerMainDim + paddingAndBorderAxisMain,
                  BoundAxis.BoundAxisWithinMinAndMax(node, direction, mainAxisFlexDirection,
                      new FloatOptional(maxLineMainDim), mainAxisOwnerSize, ownerWidth).Unwrap()),
              paddingAndBorderAxisMain));
    }

    if (crossDimSizingMode == SizingMode.MaxContent ||
        (node.Style.Overflow != Overflow.Scroll && crossDimSizingMode == SizingMode.FitContent))
    {
      node.Layout.SetMeasuredDimension(crossAxisFlexDirection.GetDimension(),
          BoundAxis.BoundAxisValue(node, crossAxisFlexDirection, direction,
              totalLineCrossDim + paddingAndBorderAxisCross, crossAxisOwnerSize, ownerWidth));
    }
    else if (crossDimSizingMode == SizingMode.FitContent && node.Style.Overflow == Overflow.Scroll)
    {
      node.Layout.SetMeasuredDimension(crossAxisFlexDirection.GetDimension(),
          Comparison.MaxOrDefined(
              Comparison.MinOrDefined(
                  availableInnerCrossDim + paddingAndBorderAxisCross,
                  BoundAxis.BoundAxisWithinMinAndMax(node, direction, crossAxisFlexDirection,
                      new FloatOptional(totalLineCrossDim + paddingAndBorderAxisCross),
                      crossAxisOwnerSize, ownerWidth).Unwrap()),
              paddingAndBorderAxisCross));
    }

    // Reverse positions on wrap-reverse
    if (performLayout && node.Style.FlexWrap == Wrap.WrapReverse)
    {
      foreach (Node childNode in node.LayoutLayoutableChildren)
      {
        if (childNode.Style.PositionType != PositionType.Absolute)
        {
          childNode.Layout.SetPosition(crossAxisFlexDirection.FlexStartEdge(),
              node.Layout.GetMeasuredDimension(crossAxisFlexDirection.GetDimension()) -
              childNode.Layout.GetPosition(crossAxisFlexDirection.FlexStartEdge()) -
              childNode.Layout.GetMeasuredDimension(crossAxisFlexDirection.GetDimension()));
        }
      }
    }

    if (performLayout)
    {
      // STEP 10: SETTING TRAILING POSITIONS FOR CHILDREN
      bool needsMainTrailingPos = TrailingPosition.NeedsTrailingPosition(mainAxisFlexDirection);
      bool needsCrossTrailingPos = TrailingPosition.NeedsTrailingPosition(crossAxisFlexDirection);

      if (needsMainTrailingPos || needsCrossTrailingPos)
      {
        foreach (Node childNode in node.LayoutLayoutableChildren)
        {
          if (childNode.Style.Display == Display.None || childNode.Style.PositionType == PositionType.Absolute)
          {
            continue;
          }

          if (needsMainTrailingPos)
          {
            TrailingPosition.SetChildTrailingPosition(node, childNode, mainAxisFlexDirection);
          }

          if (needsCrossTrailingPos)
          {
            TrailingPosition.SetChildTrailingPosition(node, childNode, crossAxisFlexDirection);
          }
        }
      }

      // STEP 11: SIZING AND POSITIONING ABSOLUTE CHILDREN
      if (node.Style.PositionType != PositionType.Static || node.AlwaysFormsContainingBlock || depth == 1)
      {
        AbsoluteLayout.LayoutAbsoluteDescendants(
            node, node,
            isMainAxisRow ? mainDimSizingMode : crossDimSizingMode,
            direction, layoutMarkerLayoutData, depth, generationCount,
            0.0f, 0.0f, availableInnerWidth, availableInnerHeight);
      }
    }
  }

  private static void PerformCrossAxisAlignment(
      Node node, FlexLine flexLine,
      FlexDirection mainAxisFlexDirection, FlexDirection crossAxisFlexDirection, Direction direction,
      bool isMainAxisRow, bool isNodeFlexWrap,
      float availableInnerMainDim, float availableInnerCrossDim,
      float availableInnerWidth, float availableInnerHeight,
      float containerCrossAxis, float leadingPaddingAndBorderCross, float totalLineCrossDim,
      LayoutData layoutMarkerLayoutData, int depth, int generationCount)
  {
    for (int i = 0; i < flexLine.ItemsInFlowReadOnlyCollection.Count; i++)
    {
      Node childNode = flexLine.ItemsInFlowReadOnlyCollection[i];
      float leadingCrossDim = leadingPaddingAndBorderCross;
      Align itemAlign = AlignUtils.ResolveChildAlignment(node, childNode);

      if (itemAlign == Align.Stretch &&
          !childNode.Style.FlexStartMarginIsAuto(crossAxisFlexDirection, direction) &&
          !childNode.Style.FlexEndMarginIsAuto(crossAxisFlexDirection, direction))
      {
        if (!childNode.HasDefiniteLength(crossAxisFlexDirection.GetDimension(), availableInnerCrossDim))
        {
          float childMainSize = childNode.Layout.GetMeasuredDimension(mainAxisFlexDirection.GetDimension());
          Style childStyle = childNode.Style;
          float childCrossSize = childStyle.AspectRatio.IsDefined
              ? childNode.Style.ComputeMarginForAxis(crossAxisFlexDirection, availableInnerWidth) +
                (isMainAxisRow
                    ? childMainSize / childStyle.AspectRatio.Unwrap()
                    : childMainSize * childStyle.AspectRatio.Unwrap())
              : flexLine.FlexLineRunningLayout.CrossDim;

          childMainSize += childNode.Style.ComputeMarginForAxis(mainAxisFlexDirection, availableInnerWidth);

          SizingMode childMainSizingMode = SizingMode.StretchFit;
          SizingMode childCrossSizingMode = SizingMode.StretchFit;

          LayoutHelpers.ConstrainMaxSizeForMode(childNode, direction, mainAxisFlexDirection,
              availableInnerMainDim, availableInnerWidth, ref childMainSizingMode, ref childMainSize);
          LayoutHelpers.ConstrainMaxSizeForMode(childNode, direction, crossAxisFlexDirection,
              availableInnerCrossDim, availableInnerWidth, ref childCrossSizingMode, ref childCrossSize);

          float childWidth = isMainAxisRow ? childMainSize : childCrossSize;
          float childHeight = !isMainAxisRow ? childMainSize : childCrossSize;

          Align contentAlign = node.Style.AlignContent;
          bool crossAxisDoesNotGrow = contentAlign != Align.Stretch && isNodeFlexWrap;

          SizingMode childWidthSizingMode = float.IsNaN(childWidth) || (!isMainAxisRow && crossAxisDoesNotGrow)
              ? SizingMode.MaxContent : SizingMode.StretchFit;
          SizingMode childHeightSizingMode = float.IsNaN(childHeight) || (isMainAxisRow && crossAxisDoesNotGrow)
              ? SizingMode.MaxContent : SizingMode.StretchFit;

          CalculateLayoutInternal(childNode, childWidth, childHeight, direction,
              childWidthSizingMode, childHeightSizingMode,
              availableInnerWidth, availableInnerHeight, true, LayoutPassReason.Stretch,
              layoutMarkerLayoutData, depth, generationCount);
        }
      }
      else
      {
        float remainingCrossDim = containerCrossAxis - childNode.DimensionWithMargin(crossAxisFlexDirection, availableInnerWidth);

        if (childNode.Style.FlexStartMarginIsAuto(crossAxisFlexDirection, direction) &&
            childNode.Style.FlexEndMarginIsAuto(crossAxisFlexDirection, direction))
        {
          leadingCrossDim += Comparison.MaxOrDefined(0.0f, remainingCrossDim / 2);
        }
        else if (childNode.Style.FlexEndMarginIsAuto(crossAxisFlexDirection, direction))
        {
          // No-Op
        }
        else if (childNode.Style.FlexStartMarginIsAuto(crossAxisFlexDirection, direction))
        {
          leadingCrossDim += Comparison.MaxOrDefined(0.0f, remainingCrossDim);
        }
        else if (itemAlign == Align.FlexStart)
        {
          // No-Op
        }
        else if (itemAlign == Align.Center)
        {
          leadingCrossDim += remainingCrossDim / 2;
        }
        else
        {
          leadingCrossDim += remainingCrossDim;
        }
      }

      childNode.Layout.SetPosition(crossAxisFlexDirection.FlexStartEdge(),
          childNode.Layout.GetPosition(crossAxisFlexDirection.FlexStartEdge()) + totalLineCrossDim + leadingCrossDim);
    }
  }

  private static void PerformMultiLineContentAlignment(
      Node node, Direction direction,
      FlexDirection mainAxisFlexDirection, FlexDirection crossAxisFlexDirection, bool isMainAxisRow,
      SizingMode crossDimSizingMode,
      float availableInnerWidth, float availableInnerHeight, float availableInnerCrossDim,
      float paddingAndBorderAxisCross, float crossAxisOwnerSize, float ownerWidth,
      float leadingPaddingAndBorderCross, float crossAxisGap, float totalLineCrossDim, int lineCount,
      LayoutData layoutMarkerLayoutData, int depth, int generationCount)
  {
    float leadPerLine = 0;
    float currentLead = leadingPaddingAndBorderCross;
    float extraSpacePerLine = 0;

    float unclampedCrossDim = crossDimSizingMode == SizingMode.StretchFit
        ? availableInnerCrossDim + paddingAndBorderAxisCross
        : node.HasDefiniteLength(crossAxisFlexDirection.GetDimension(), crossAxisOwnerSize)
            ? node.GetResolvedDimension(direction, crossAxisFlexDirection.GetDimension(), crossAxisOwnerSize, ownerWidth).Unwrap()
            : totalLineCrossDim + paddingAndBorderAxisCross;

    float innerCrossDim = BoundAxis.BoundAxisValue(node, crossAxisFlexDirection, direction,
        unclampedCrossDim, crossAxisOwnerSize, ownerWidth) - paddingAndBorderAxisCross;

    float remainingAlignContentDim = innerCrossDim - totalLineCrossDim;

    Align contentAlign = remainingAlignContentDim >= 0
        ? node.Style.AlignContent
        : AlignUtils.FallbackAlignment(node.Style.AlignContent);

    switch (contentAlign)
    {
      case Align.FlexEnd:
        currentLead += remainingAlignContentDim;
        break;
      case Align.Center:
        currentLead += remainingAlignContentDim / 2;
        break;
      case Align.Stretch:
        extraSpacePerLine = remainingAlignContentDim / lineCount;
        break;
      case Align.SpaceAround:
        currentLead += remainingAlignContentDim / (2 * lineCount);
        leadPerLine = remainingAlignContentDim / lineCount;
        break;
      case Align.SpaceEvenly:
        currentLead += remainingAlignContentDim / (lineCount + 1);
        leadPerLine = remainingAlignContentDim / (lineCount + 1);
        break;
      case Align.SpaceBetween:
        if (lineCount > 1)
        {
          leadPerLine = remainingAlignContentDim / (lineCount - 1);
        }

        break;
      case Align.Auto:
      case Align.FlexStart:
      case Align.Baseline:
      default:
        break;
    }

    List<Node> children = [.. node.LayoutLayoutableChildren];
    int endIndex = 0;

    for (int i = 0; i < lineCount; i++)
    {
      int startIndex = endIndex;
      int childIndex = startIndex;

      // compute the line's height and find the endIndex
      float lineHeight = 0;
      float maxAscentForCurrentLine = 0;
      float maxDescentForCurrentLine = 0;

      for (; childIndex < children.Count; childIndex++)
      {
        Node childNode = children[childIndex];
        if (childNode.Style.Display == Display.None)
        {
          continue;
        }

        if (childNode.Style.PositionType != PositionType.Absolute)
        {
          if (childNode.LineIndex != i)
          {
            break;
          }

          if (childNode.IsLayoutDimensionDefined(crossAxisFlexDirection))
          {
            lineHeight = Comparison.MaxOrDefined(lineHeight,
                childNode.Layout.GetMeasuredDimension(crossAxisFlexDirection.GetDimension()) +
                childNode.Style.ComputeMarginForAxis(crossAxisFlexDirection, availableInnerWidth));
          }

          if (AlignUtils.ResolveChildAlignment(node, childNode) == Align.Baseline)
          {
            float ascent = Baseline.CalculateBaseline(childNode) +
                childNode.Style.ComputeFlexStartMargin(FlexDirection.Column, direction, availableInnerWidth);
            float descent = childNode.Layout.GetMeasuredDimension(Dimension.Height) +
                childNode.Style.ComputeMarginForAxis(FlexDirection.Column, availableInnerWidth) - ascent;
            maxAscentForCurrentLine = Comparison.MaxOrDefined(maxAscentForCurrentLine, ascent);
            maxDescentForCurrentLine = Comparison.MaxOrDefined(maxDescentForCurrentLine, descent);
            lineHeight = Comparison.MaxOrDefined(lineHeight,
                maxAscentForCurrentLine + maxDescentForCurrentLine);
          }
        }
      }

      endIndex = childIndex;
      currentLead += i != 0 ? crossAxisGap : 0;
      lineHeight += extraSpacePerLine;

      for (childIndex = startIndex; childIndex < endIndex; childIndex++)
      {
        Node childNode = children[childIndex];
        if (childNode.Style.Display == Display.None)
        {
          continue;
        }

        if (childNode.Style.PositionType != PositionType.Absolute)
        {
          switch (AlignUtils.ResolveChildAlignment(node, childNode))
          {
            case Align.FlexStart:
              childNode.Layout.SetPosition(crossAxisFlexDirection.FlexStartEdge(),
                  currentLead + childNode.Style.ComputeFlexStartPosition(crossAxisFlexDirection, direction, availableInnerWidth));
              break;

            case Align.FlexEnd:
              childNode.Layout.SetPosition(crossAxisFlexDirection.FlexStartEdge(),
                  currentLead + lineHeight -
                  childNode.Style.ComputeFlexEndMargin(crossAxisFlexDirection, direction, availableInnerWidth) -
                  childNode.Layout.GetMeasuredDimension(crossAxisFlexDirection.GetDimension()));
              break;

            case Align.Center:
              float childHeight = childNode.Layout.GetMeasuredDimension(crossAxisFlexDirection.GetDimension());
              childNode.Layout.SetPosition(crossAxisFlexDirection.FlexStartEdge(),
                  currentLead + (lineHeight - childHeight) / 2);
              break;

            case Align.Stretch:
              childNode.Layout.SetPosition(crossAxisFlexDirection.FlexStartEdge(),
                  currentLead + childNode.Style.ComputeFlexStartMargin(crossAxisFlexDirection, direction, availableInnerWidth));

              // Remeasure child with the line height as it as been only
              // measured with the owners height yet.
              if (!childNode.HasDefiniteLength(crossAxisFlexDirection.GetDimension(), availableInnerCrossDim))
              {
                float stretchChildWidth = isMainAxisRow
                    ? childNode.Layout.GetMeasuredDimension(Dimension.Width) +
                      childNode.Style.ComputeMarginForAxis(mainAxisFlexDirection, availableInnerWidth)
                    : leadPerLine + lineHeight;

                float stretchChildHeight = !isMainAxisRow
                    ? childNode.Layout.GetMeasuredDimension(Dimension.Height) +
                      childNode.Style.ComputeMarginForAxis(crossAxisFlexDirection, availableInnerWidth)
                    : leadPerLine + lineHeight;

                if (!(Comparison.InexactEquals(stretchChildWidth, childNode.Layout.GetMeasuredDimension(Dimension.Width)) &&
                      Comparison.InexactEquals(stretchChildHeight, childNode.Layout.GetMeasuredDimension(Dimension.Height))))
                {
                  CalculateLayoutInternal(childNode, stretchChildWidth, stretchChildHeight, direction,
                      SizingMode.StretchFit, SizingMode.StretchFit,
                      availableInnerWidth, availableInnerHeight, true, LayoutPassReason.MultilineStretch,
                      layoutMarkerLayoutData, depth, generationCount);
                }
              }

              break;

            case Align.Baseline:
              childNode.Layout.SetPosition(PhysicalEdge.Top,
                  currentLead + maxAscentForCurrentLine - Baseline.CalculateBaseline(childNode) +
                  childNode.Style.ComputeFlexStartPosition(FlexDirection.Column, direction, availableInnerCrossDim));
              break;

            case Align.Auto:
            case Align.SpaceBetween:
            case Align.SpaceAround:
            case Align.SpaceEvenly:
            default:
              break;
          }
        }
      }

      currentLead += leadPerLine + lineHeight;
    }
  }

  /// <summary>
  /// Wrapper that determines whether the layout request is redundant and can be skipped.
  /// This delegates to CalculateLayout.CalculateLayoutInternal for proper caching.
  /// </summary>
  public static bool CalculateLayoutInternal(
      Node node,
      float availableWidth,
      float availableHeight,
      Direction ownerDirection,
      SizingMode widthSizingMode,
      SizingMode heightSizingMode,
      float ownerWidth,
      float ownerHeight,
      bool performLayout,
      LayoutPassReason layoutPassReason,
      LayoutData layoutMarkerLayoutData,
      int depth,
      int generationCount)
  {
    ArgumentNullException.ThrowIfNull(node);
    ArgumentNullException.ThrowIfNull(layoutMarkerLayoutData);

    // Delegate to the main CalculateLayout module for proper caching
    return CalculateLayout.CalculateLayoutInternal(
        node, availableWidth, availableHeight, ownerDirection,
        widthSizingMode, heightSizingMode, ownerWidth, ownerHeight,
        performLayout, layoutPassReason, layoutMarkerLayoutData, depth, generationCount);
  }
}
