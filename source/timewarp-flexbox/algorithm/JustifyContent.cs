#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Original C++ source: yoga/algorithm/CalculateLayout.cpp (lines 982-1156)
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
#endregion

#region Design
// Ports the justify-content, cross-dimension and auto-margin steps of yoga CalculateLayout.cpp.
// - With an at-most main size, remaining free space is forced to 0 when no min main dimension is given. When a min
//   dimension exists, remaining free space is recomputed from it; minAvailableMainDim excludes padding and border.
// - Main-axis positioning has two controls: the leading offset before the first item and the spacing between items.
//   Negative free space (overflow) uses the fallback justify so items do not overflow in both directions.
//   Space-around and space-evenly distribute the spacing evenly across items; space-around puts half the between-item
//   space on the edges.
// - When the flex step was skipped, measured dimensions were never computed, so DimensionWithMargin cannot be used.
// - The main dimension of a line is the sum of the item dimensions plus the spacing. The cross dimension of a
//   baseline-aligned line is maxAscent plus maxDescent; otherwise it is the maximum item dimension, since only one
//   item fits in the cross dimension.
// - The layout struct is copied, modified and reassigned because it is a value type.
#endregion

namespace TimeWarp.Flexbox;

internal static class JustifyContent
{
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

    float leadingMainDim = 0;
    float betweenMainDim = gap;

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
          leadingMainDim = flexLine.FlexLineRunningLayout.RemainingFreeSpace /
              (flexLine.ItemsInFlowReadOnlyCollection.Count + 1);
          betweenMainDim += leadingMainDim;
          break;
        case Justify.SpaceAround:
          leadingMainDim = 0.5f * flexLine.FlexLineRunningLayout.RemainingFreeSpace /
              flexLine.ItemsInFlowReadOnlyCollection.Count;
          betweenMainDim += leadingMainDim * 2;
          break;
        case Justify.FlexStart:
        default:
          break;
      }
    }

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
        flexLineRunningLayout = flexLine.FlexLineRunningLayout;
        flexLineRunningLayout.MainDim +=
            childNode.DimensionWithMargin(mainAxisFlexDirection, availableInnerWidth);

        if (isNodeBaselineLayout)
        {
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
