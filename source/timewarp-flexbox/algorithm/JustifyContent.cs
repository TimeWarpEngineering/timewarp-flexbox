#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Original C++ source: yoga/algorithm/CalculateLayout.cpp (lines 982-1156)
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
#endregion

namespace TimeWarp.Flexbox;

/// <summary>
/// Provides justify-content positioning along the main axis.
/// </summary>
internal static class JustifyContent
{
  /// <summary>
  /// Positions items along the main axis according to justify-content,
  /// handles auto margins, and calculates cross dimension based on item sizes.
  /// </summary>
  /// <param name="node">The parent flex container node.</param>
  /// <param name="flexLine">The flex line being justified.</param>
  /// <param name="mainAxisFlexDirection">The main axis direction.</param>
  /// <param name="crossAxisFlexDirection">The cross axis direction.</param>
  /// <param name="direction">The resolved direction (LTR/RTL).</param>
  /// <param name="mainDimSizingMode">The sizing mode for the main dimension.</param>
  /// <param name="crossDimSizingMode">The sizing mode for the cross dimension.</param>
  /// <param name="mainAxisOwnerSize">The owner's size along the main axis.</param>
  /// <param name="ownerWidth">The owner's width (used for percentage resolution).</param>
  /// <param name="availableInnerMainDim">Available inner space along main axis.</param>
  /// <param name="availableInnerCrossDim">Available inner space along cross axis.</param>
  /// <param name="availableInnerWidth">Available inner width.</param>
  /// <param name="performLayout">Whether to actually set positions (true) or just measure (false).</param>
  public static void JustifyMainAxis(
      Node node,
      FlexLine flexLine,
      FlexDirection mainAxisFlexDirection,
      FlexDirection crossAxisFlexDirection,
      Direction direction,
      SizingMode mainDimSizingMode,
      SizingMode crossDimSizingMode,
      float mainAxisOwnerSize,
      float ownerWidth,
      float availableInnerMainDim,
      float availableInnerCrossDim,
      float availableInnerWidth,
      bool performLayout)
  {
    ArgumentNullException.ThrowIfNull(node);
    ArgumentNullException.ThrowIfNull(flexLine);

    Style style = node.Style;

    float leadingPaddingAndBorderMain = style.ComputeFlexStartPaddingAndBorder(
        mainAxisFlexDirection, direction, ownerWidth);
    float trailingPaddingAndBorderMain = style.ComputeFlexEndPaddingAndBorder(
        mainAxisFlexDirection, direction, ownerWidth);

    float gap = style.ComputeGapForAxis(mainAxisFlexDirection, availableInnerMainDim);

    // If we are using "at most" rules in the main axis, make sure that
    // remainingFreeSpace is 0 when min main dimension is not given
    if (mainDimSizingMode == SizingMode.FitContent &&
        flexLine.FlexLineRunningLayout.RemainingFreeSpace > 0)
    {
      Dimension mainDimension = mainAxisFlexDirection.GetDimension();
      StyleSizeLength minDimensionStyleSizeLength = style.GetMinDimension(mainDimension);

      if (minDimensionStyleSizeLength.IsDefined)
      {
        FloatOptional resolvedMinDimensionFloatOptional = style.ResolvedMinDimension(
            direction, mainDimension, mainAxisOwnerSize, ownerWidth);

        if (resolvedMinDimensionFloatOptional.IsDefined)
        {
          // This condition makes sure that if the size of main dimension(after
          // considering child nodes main dim, leading and trailing padding etc)
          // falls below min dimension, then the remainingFreeSpace is reassigned
          // considering the min dimension

          // `minAvailableMainDim` denotes minimum available space in which child
          // can be laid out, it will exclude space consumed by padding and border.
          float minAvailableMainDim = resolvedMinDimensionFloatOptional.Unwrap() -
              leadingPaddingAndBorderMain - trailingPaddingAndBorderMain;
          float occupiedSpaceByChildNodes =
              availableInnerMainDim - flexLine.FlexLineRunningLayout.RemainingFreeSpace;

          FlexLineRunningLayout updatedFlexLineRunningLayout = flexLine.FlexLineRunningLayout;
          updatedFlexLineRunningLayout.RemainingFreeSpace = Comparison.MaxOrDefined(
              0.0f, minAvailableMainDim - occupiedSpaceByChildNodes);
          flexLine.FlexLineRunningLayout = updatedFlexLineRunningLayout;
        }
        else
        {
          FlexLineRunningLayout updatedFlexLineRunningLayout = flexLine.FlexLineRunningLayout;
          updatedFlexLineRunningLayout.RemainingFreeSpace = 0;
          flexLine.FlexLineRunningLayout = updatedFlexLineRunningLayout;
        }
      }
      else
      {
        FlexLineRunningLayout updatedFlexLineRunningLayout = flexLine.FlexLineRunningLayout;
        updatedFlexLineRunningLayout.RemainingFreeSpace = 0;
        flexLine.FlexLineRunningLayout = updatedFlexLineRunningLayout;
      }
    }

    // In order to position the elements in the main axis, we have two controls.
    // The space between the beginning and the first element and the space between
    // each two elements.
    float leadingMainDim = 0;
    float betweenMainDim = gap;

    // Use fallback alignment when there's negative free space (overflow)
    Justify contentJustify = flexLine.FlexLineRunningLayout.RemainingFreeSpace >= 0
        ? style.JustifyContent
        : AlignUtils.FallbackAlignment(style.JustifyContent);

    if (flexLine.NumberOfAutoMargins == 0)
    {
      switch (contentJustify)
      {
        case Justify.Center:
          leadingMainDim = flexLine.FlexLineRunningLayout.RemainingFreeSpace / 2;
          break;
        case Justify.FlexEnd:
          leadingMainDim = flexLine.FlexLineRunningLayout.RemainingFreeSpace;
          break;
        case Justify.SpaceBetween:
          if (flexLine.ItemsInFlowReadOnlyCollection.Count > 1)
          {
            betweenMainDim += flexLine.FlexLineRunningLayout.RemainingFreeSpace /
                (flexLine.ItemsInFlowReadOnlyCollection.Count - 1);
          }

          break;
        case Justify.SpaceEvenly:
          // Space is distributed evenly across all elements
          leadingMainDim = flexLine.FlexLineRunningLayout.RemainingFreeSpace /
              (flexLine.ItemsInFlowReadOnlyCollection.Count + 1);
          betweenMainDim += leadingMainDim;
          break;
        case Justify.SpaceAround:
          // Space on the edges is half of the space between elements
          leadingMainDim = 0.5f * flexLine.FlexLineRunningLayout.RemainingFreeSpace /
              flexLine.ItemsInFlowReadOnlyCollection.Count;
          betweenMainDim += leadingMainDim * 2;
          break;
        case Justify.FlexStart:
        default:
          break;
      }
    }

    // Update the layout struct - must copy, modify, reassign since it's a struct
    FlexLineRunningLayout flexLineRunningLayout = flexLine.FlexLineRunningLayout;
    flexLineRunningLayout.MainDim = leadingPaddingAndBorderMain + leadingMainDim;
    flexLineRunningLayout.CrossDim = 0;
    flexLine.FlexLineRunningLayout = flexLineRunningLayout;

    float maxAscentForCurrentLine = 0;
    float maxDescentForCurrentLine = 0;
    bool isNodeBaselineLayout = Baseline.IsBaselineLayout(node);

    for (int i = 0; i < flexLine.ItemsInFlowReadOnlyCollection.Count; i++)
    {
      Node childNode = flexLine.ItemsInFlowReadOnlyCollection[i];
      LayoutResults childLayoutResults = childNode.Layout;

      if (childNode.Style.FlexStartMarginIsAuto(mainAxisFlexDirection, direction) &&
          flexLine.FlexLineRunningLayout.RemainingFreeSpace > 0.0f)
      {
        flexLineRunningLayout = flexLine.FlexLineRunningLayout;
        flexLineRunningLayout.MainDim += flexLine.FlexLineRunningLayout.RemainingFreeSpace /
            flexLine.NumberOfAutoMargins;
        flexLine.FlexLineRunningLayout = flexLineRunningLayout;
      }

      if (performLayout)
      {
        childNode.Layout.SetPosition(
            mainAxisFlexDirection.FlexStartEdge(),
            childLayoutResults.GetPosition(mainAxisFlexDirection.FlexStartEdge()) +
                flexLine.FlexLineRunningLayout.MainDim);
      }

      if (i != flexLine.ItemsInFlowReadOnlyCollection.Count - 1)
      {
        flexLineRunningLayout = flexLine.FlexLineRunningLayout;
        flexLineRunningLayout.MainDim += betweenMainDim;
        flexLine.FlexLineRunningLayout = flexLineRunningLayout;
      }

      if (childNode.Style.FlexEndMarginIsAuto(mainAxisFlexDirection, direction) &&
          flexLine.FlexLineRunningLayout.RemainingFreeSpace > 0.0f)
      {
        flexLineRunningLayout = flexLine.FlexLineRunningLayout;
        flexLineRunningLayout.MainDim += flexLine.FlexLineRunningLayout.RemainingFreeSpace /
            flexLine.NumberOfAutoMargins;
        flexLine.FlexLineRunningLayout = flexLineRunningLayout;
      }

      bool canSkipFlex = !performLayout && crossDimSizingMode == SizingMode.StretchFit;
      if (canSkipFlex)
      {
        // If we skipped the flex step, then we can't rely on the measuredDims
        // because they weren't computed. This means we can't call
        // dimensionWithMargin.
        flexLineRunningLayout = flexLine.FlexLineRunningLayout;
        flexLineRunningLayout.MainDim +=
            childNode.Style.ComputeMarginForAxis(mainAxisFlexDirection, availableInnerWidth) +
            BoundAxis.BoundAxisWithinMinAndMax(
                childNode,
                direction,
                mainAxisFlexDirection,
                childLayoutResults.ComputedFlexBasis,
                mainAxisOwnerSize,
                ownerWidth).Unwrap();
        flexLineRunningLayout.CrossDim = availableInnerCrossDim;
        flexLine.FlexLineRunningLayout = flexLineRunningLayout;
      }
      else
      {
        // The main dimension is the sum of all the elements dimension plus
        // the spacing.
        flexLineRunningLayout = flexLine.FlexLineRunningLayout;
        flexLineRunningLayout.MainDim +=
            childNode.DimensionWithMargin(mainAxisFlexDirection, availableInnerWidth);

        if (isNodeBaselineLayout)
        {
          // If the child is baseline aligned then the cross dimension is
          // calculated by adding maxAscent and maxDescent from the baseline.
          float ascent = Baseline.CalculateBaseline(childNode) +
              childNode.Style.ComputeFlexStartMargin(
                  FlexDirection.Column, direction, availableInnerWidth);
          float descent =
              childNode.Layout.GetMeasuredDimension(Dimension.Height) +
              childNode.Style.ComputeMarginForAxis(
                  FlexDirection.Column, availableInnerWidth) -
              ascent;

          maxAscentForCurrentLine = Comparison.MaxOrDefined(maxAscentForCurrentLine, ascent);
          maxDescentForCurrentLine = Comparison.MaxOrDefined(maxDescentForCurrentLine, descent);
        }
        else
        {
          // The cross dimension is the max of the elements dimension since
          // there can only be one element in that cross dimension in the case
          // when the items are not baseline aligned
          flexLineRunningLayout.CrossDim = Comparison.MaxOrDefined(
              flexLineRunningLayout.CrossDim,
              childNode.DimensionWithMargin(crossAxisFlexDirection, availableInnerWidth));
        }

        flexLine.FlexLineRunningLayout = flexLineRunningLayout;
      }
    }

    flexLineRunningLayout = flexLine.FlexLineRunningLayout;
    flexLineRunningLayout.MainDim += trailingPaddingAndBorderMain;

    if (isNodeBaselineLayout)
    {
      flexLineRunningLayout.CrossDim = maxAscentForCurrentLine + maxDescentForCurrentLine;
    }

    flexLine.FlexLineRunningLayout = flexLineRunningLayout;
  }
}
