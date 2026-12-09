#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Original C++ source: yoga/algorithm/CalculateLayout.cpp (lines 622-980)
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
#endregion

#region Design
// Ports distributeFreeSpaceFirstPass, distributeFreeSpaceSecondPass and resolveFlexibleLength from yoga CalculateLayout.cpp.
// - Two fixed passes deviate from the W3C resolve-flexible-lengths loop, which repeats until no item violates its
//   min/max. Yoga does exactly two passes: simpler, and the pass count is known so performance is bounded.
//   It does not handle every case the spec does.
// - First pass: items whose min/max constraint triggers are frozen at the clamped size, and their size and flex factor
//   are removed from the remaining free space and factor totals. Excluding them lets the same constraint trigger in
//   the second pass, giving an identical size in both passes.
// - Second pass: distributes the remaining space with the adjusted totals and recursively lays out each child with the
//   updated main size. A child with an aspect ratio derives its cross size from its main size. A stretch-aligned child
//   takes the available cross dimension. A child with no definite cross dimension is measured from its content.
// - ResolveFlexibleLength: after it runs the children have their final main sizes; the delta consumed by the second
//   pass is subtracted from the line's remaining free space.
#endregion

namespace TimeWarp.Flexbox;

internal static class FlexDistribution
{
  public static void DistributeFreeSpaceFirstPass(
      FlexLine flexLine,
      Direction direction,
      FlexDirection mainAxisFlexDirection,
      float ownerWidth,
      float mainAxisOwnerSize,
      float availableInnerMainDim,
      float availableInnerWidth)
  {
    ArgumentNullException.ThrowIfNull(flexLine);

    float flexShrinkScaledFactor = 0;
    float flexGrowFactor = 0;
    float baseMainSize = 0;
    float boundMainSize = 0;
    float deltaFreeSpace = 0;

    FlexLineRunningLayout flexLineRunningLayout = flexLine.FlexLineRunningLayout;

    foreach (Node currentLineChildNode in flexLine.ItemsInFlowReadOnlyCollection)
    {
      float childFlexBasis = BoundAxis.BoundAxisWithinMinAndMax(
          currentLineChildNode,
          direction,
          mainAxisFlexDirection,
          currentLineChildNode.Layout.ComputedFlexBasis,
          mainAxisOwnerSize,
          ownerWidth).Unwrap();

      if (flexLineRunningLayout.RemainingFreeSpace < 0)
      {
        flexShrinkScaledFactor = -currentLineChildNode.ResolveFlexShrink() * childFlexBasis;

        if (Comparison.IsDefined(flexShrinkScaledFactor) && flexShrinkScaledFactor != 0)
        {
          baseMainSize = childFlexBasis +
              flexLineRunningLayout.RemainingFreeSpace /
              flexLineRunningLayout.TotalFlexShrinkScaledFactors *
              flexShrinkScaledFactor;

          boundMainSize = BoundAxis.BoundAxisValue(
              currentLineChildNode,
              mainAxisFlexDirection,
              direction,
              baseMainSize,
              availableInnerMainDim,
              availableInnerWidth);

          if (Comparison.IsDefined(baseMainSize) && Comparison.IsDefined(boundMainSize) &&
              !Comparison.InexactEquals(baseMainSize, boundMainSize))
          {
            deltaFreeSpace += boundMainSize - childFlexBasis;
            flexLineRunningLayout.TotalFlexShrinkScaledFactors -=
                (-currentLineChildNode.ResolveFlexShrink() *
                 currentLineChildNode.Layout.ComputedFlexBasis.Unwrap());
          }
        }
      }
      else if (Comparison.IsDefined(flexLineRunningLayout.RemainingFreeSpace) &&
               flexLineRunningLayout.RemainingFreeSpace > 0)
      {
        flexGrowFactor = currentLineChildNode.ResolveFlexGrow();

        if (Comparison.IsDefined(flexGrowFactor) && flexGrowFactor != 0)
        {
          baseMainSize = childFlexBasis +
              flexLineRunningLayout.RemainingFreeSpace /
              flexLineRunningLayout.TotalFlexGrowFactors * flexGrowFactor;

          boundMainSize = BoundAxis.BoundAxisValue(
              currentLineChildNode,
              mainAxisFlexDirection,
              direction,
              baseMainSize,
              availableInnerMainDim,
              availableInnerWidth);

          if (Comparison.IsDefined(baseMainSize) && Comparison.IsDefined(boundMainSize) &&
              !Comparison.InexactEquals(baseMainSize, boundMainSize))
          {
            deltaFreeSpace += boundMainSize - childFlexBasis;
            flexLineRunningLayout.TotalFlexGrowFactors -= flexGrowFactor;
          }
        }
      }
    }

    flexLineRunningLayout.RemainingFreeSpace -= deltaFreeSpace;
    flexLine.FlexLineRunningLayout = flexLineRunningLayout;
  }

  public static float DistributeFreeSpaceSecondPass(
      FlexLine flexLine,
      Node node,
      FlexDirection mainAxisFlexDirection,
      FlexDirection crossAxisFlexDirection,
      Direction direction,
      float ownerWidth,
      float mainAxisOwnerSize,
      float availableInnerMainDim,
      float availableInnerCrossDim,
      float availableInnerWidth,
      float availableInnerHeight,
      bool mainAxisOverflows,
      SizingMode crossDimSizingMode,
      bool performLayout,
      LayoutData layoutMarkerLayoutData,
      int depth,
      uint generationCount)
  {
    ArgumentNullException.ThrowIfNull(flexLine);
    ArgumentNullException.ThrowIfNull(node);

    float childFlexBasis = 0;
    float flexShrinkScaledFactor = 0;
    float flexGrowFactor = 0;
    float deltaFreeSpace = 0;
    bool isMainAxisRow = mainAxisFlexDirection.IsRow();
    bool isNodeFlexWrap = node.Style.FlexWrap != Wrap.NoWrap;

    FlexLineRunningLayout flexLineRunningLayout = flexLine.FlexLineRunningLayout;

    foreach (Node currentLineChildNode in flexLine.ItemsInFlowReadOnlyCollection)
    {
      childFlexBasis = BoundAxis.BoundAxisWithinMinAndMax(
          currentLineChildNode,
          direction,
          mainAxisFlexDirection,
          currentLineChildNode.Layout.ComputedFlexBasis,
          mainAxisOwnerSize,
          ownerWidth).Unwrap();

      float updatedMainSize = childFlexBasis;

      if (Comparison.IsDefined(flexLineRunningLayout.RemainingFreeSpace) &&
          flexLineRunningLayout.RemainingFreeSpace < 0)
      {
        flexShrinkScaledFactor = -currentLineChildNode.ResolveFlexShrink() * childFlexBasis;

        if (flexShrinkScaledFactor != 0)
        {
          float childSize;

          if (Comparison.IsDefined(flexLineRunningLayout.TotalFlexShrinkScaledFactors) &&
              flexLineRunningLayout.TotalFlexShrinkScaledFactors == 0)
          {
            childSize = childFlexBasis + flexShrinkScaledFactor;
          }
          else
          {
            childSize = childFlexBasis +
                (flexLineRunningLayout.RemainingFreeSpace /
                 flexLineRunningLayout.TotalFlexShrinkScaledFactors) *
                flexShrinkScaledFactor;
          }

          updatedMainSize = BoundAxis.BoundAxisValue(
              currentLineChildNode,
              mainAxisFlexDirection,
              direction,
              childSize,
              availableInnerMainDim,
              availableInnerWidth);
        }
      }
      else if (Comparison.IsDefined(flexLineRunningLayout.RemainingFreeSpace) &&
               flexLineRunningLayout.RemainingFreeSpace > 0)
      {
        flexGrowFactor = currentLineChildNode.ResolveFlexGrow();

        if (!float.IsNaN(flexGrowFactor) && flexGrowFactor != 0)
        {
          updatedMainSize = BoundAxis.BoundAxisValue(
              currentLineChildNode,
              mainAxisFlexDirection,
              direction,
              childFlexBasis +
                  flexLineRunningLayout.RemainingFreeSpace /
                  flexLineRunningLayout.TotalFlexGrowFactors * flexGrowFactor,
              availableInnerMainDim,
              availableInnerWidth);
        }
      }

      deltaFreeSpace += updatedMainSize - childFlexBasis;

      float marginMain = currentLineChildNode.Style.ComputeMarginForAxis(mainAxisFlexDirection, availableInnerWidth);
      float marginCross = currentLineChildNode.Style.ComputeMarginForAxis(crossAxisFlexDirection, availableInnerWidth);

      float childCrossSize = float.NaN;
      float childMainSize = updatedMainSize + marginMain;
      SizingMode childCrossSizingMode;
      SizingMode childMainSizingMode = SizingMode.StretchFit;

      Style childStyle = currentLineChildNode.Style;

      if (childStyle.AspectRatio.IsDefined)
      {
        childCrossSize = isMainAxisRow
            ? (childMainSize - marginMain) / childStyle.AspectRatio.Unwrap()
            : (childMainSize - marginMain) * childStyle.AspectRatio.Unwrap();
        childCrossSizingMode = SizingMode.StretchFit;
        childCrossSize += marginCross;
      }
      else if (!float.IsNaN(availableInnerCrossDim) &&
               !currentLineChildNode.HasDefiniteLength(crossAxisFlexDirection.GetDimension(), availableInnerCrossDim) &&
               crossDimSizingMode == SizingMode.StretchFit &&
               !(isNodeFlexWrap && mainAxisOverflows) &&
               AlignUtils.ResolveChildAlignment(node, currentLineChildNode) == Align.Stretch &&
               !currentLineChildNode.Style.FlexStartMarginIsAuto(crossAxisFlexDirection, direction) &&
               !currentLineChildNode.Style.FlexEndMarginIsAuto(crossAxisFlexDirection, direction))
      {
        childCrossSize = availableInnerCrossDim;
        childCrossSizingMode = SizingMode.StretchFit;
      }
      else if (!currentLineChildNode.HasDefiniteLength(crossAxisFlexDirection.GetDimension(), availableInnerCrossDim))
      {
        childCrossSize = availableInnerCrossDim;
        childCrossSizingMode = Comparison.IsUndefined(childCrossSize)
            ? SizingMode.MaxContent
            : SizingMode.FitContent;
      }
      else
      {
        childCrossSize = currentLineChildNode
            .GetResolvedDimension(direction, crossAxisFlexDirection.GetDimension(), availableInnerCrossDim, availableInnerWidth)
            .Unwrap() + marginCross;

        bool isLoosePercentageMeasurement =
            currentLineChildNode.GetProcessedDimension(crossAxisFlexDirection.GetDimension()).IsPercent &&
            crossDimSizingMode != SizingMode.StretchFit;

        childCrossSizingMode = Comparison.IsUndefined(childCrossSize) || isLoosePercentageMeasurement
            ? SizingMode.MaxContent
            : SizingMode.StretchFit;
      }

      LayoutHelpers.ConstrainMaxSizeForMode(
          currentLineChildNode,
          direction,
          mainAxisFlexDirection,
          availableInnerMainDim,
          availableInnerWidth,
          ref childMainSizingMode,
          ref childMainSize);

      LayoutHelpers.ConstrainMaxSizeForMode(
          currentLineChildNode,
          direction,
          crossAxisFlexDirection,
          availableInnerCrossDim,
          availableInnerWidth,
          ref childCrossSizingMode,
          ref childCrossSize);

      bool requiresStretchLayout =
          !currentLineChildNode.HasDefiniteLength(crossAxisFlexDirection.GetDimension(), availableInnerCrossDim) &&
          AlignUtils.ResolveChildAlignment(node, currentLineChildNode) == Align.Stretch &&
          !currentLineChildNode.Style.FlexStartMarginIsAuto(crossAxisFlexDirection, direction) &&
          !currentLineChildNode.Style.FlexEndMarginIsAuto(crossAxisFlexDirection, direction);

      float childWidth = isMainAxisRow ? childMainSize : childCrossSize;
      float childHeight = !isMainAxisRow ? childMainSize : childCrossSize;

      SizingMode childWidthSizingMode = isMainAxisRow ? childMainSizingMode : childCrossSizingMode;
      SizingMode childHeightSizingMode = !isMainAxisRow ? childMainSizingMode : childCrossSizingMode;

      bool isLayoutPass = performLayout && !requiresStretchLayout;

      if (FlexBasis.CalculateLayoutInternalFunc is not null)
      {
        FlexBasis.CalculateLayoutInternalFunc(
            currentLineChildNode,
            childWidth,
            childHeight,
            node.Layout.Direction,
            childWidthSizingMode,
            childHeightSizingMode,
            availableInnerWidth,
            availableInnerHeight,
            isLayoutPass,
            isLayoutPass ? LayoutPassReason.FlexLayout : LayoutPassReason.FlexMeasure,
            layoutMarkerLayoutData,
            depth,
            generationCount);

        node.SetLayoutHadOverflow(
            node.Layout.HadOverflow ||
            currentLineChildNode.Layout.HadOverflow);
      }
    }

    return deltaFreeSpace;
  }

  public static void ResolveFlexibleLength(
      Node node,
      FlexLine flexLine,
      FlexDirection mainAxisFlexDirection,
      FlexDirection crossAxisFlexDirection,
      Direction direction,
      float ownerWidth,
      float mainAxisOwnerSize,
      float availableInnerMainDim,
      float availableInnerCrossDim,
      float availableInnerWidth,
      float availableInnerHeight,
      bool mainAxisOverflows,
      SizingMode crossDimSizingMode,
      bool performLayout,
      LayoutData layoutMarkerLayoutData,
      int depth,
      uint generationCount)
  {
    ArgumentNullException.ThrowIfNull(node);
    ArgumentNullException.ThrowIfNull(flexLine);

    float originalFreeSpace = flexLine.FlexLineRunningLayout.RemainingFreeSpace;

    DistributeFreeSpaceFirstPass(
        flexLine,
        direction,
        mainAxisFlexDirection,
        ownerWidth,
        mainAxisOwnerSize,
        availableInnerMainDim,
        availableInnerWidth);

    float distributedFreeSpace = DistributeFreeSpaceSecondPass(
        flexLine,
        node,
        mainAxisFlexDirection,
        crossAxisFlexDirection,
        direction,
        ownerWidth,
        mainAxisOwnerSize,
        availableInnerMainDim,
        availableInnerCrossDim,
        availableInnerWidth,
        availableInnerHeight,
        mainAxisOverflows,
        crossDimSizingMode,
        performLayout,
        layoutMarkerLayoutData,
        depth,
        generationCount);

    FlexLineRunningLayout flexLineRunningLayout = flexLine.FlexLineRunningLayout;
    flexLineRunningLayout.RemainingFreeSpace = originalFreeSpace - distributedFreeSpace;
    flexLine.FlexLineRunningLayout = flexLineRunningLayout;
  }
}
