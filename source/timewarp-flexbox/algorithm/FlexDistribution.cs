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
// - CSS Flexbox §9.7 uses hypothetical sizes to choose growth or shrinkage. Flexible items then start at
//   their basis, while frozen items keep their clamped size and leave the factor totals.
// - First pass: use the original total for each tentative share. Freeze only violations with the same
//   sign as the total violation. Equal infinities must not contribute NaN to that sum.
// - Removing frozen factors can leave a rounding residual. A real scaled shrink total is never positive.
// - Second pass: distributes the remaining space with the adjusted totals and recursively lays out each child with the
//   updated main size. A child with an aspect ratio derives its cross size from its main size. A stretch-aligned child
//   takes the available cross dimension. A child with no definite cross dimension is measured from its content.
// - ResolveFlexibleLength: after it runs the children have their final main sizes; the delta consumed by the second
//   pass is subtracted from the line's remaining free space.
#endregion

namespace TimeWarp.Flexbox;

internal static class FlexDistribution
{
  private static (float Start, float Hypothetical, bool StartsFrozenWithFlexFactor) FlexStartSize(
      Node childNode, Direction direction, FlexDirection mainAxisFlexDirection,
      float mainAxisOwnerSize, float ownerWidth, FlexFactorInUse flexFactorInUse)
  {
    float basis = childNode.Layout.ComputedFlexBasis.Unwrap();
    float hypothetical = BoundAxis.BoundAxisWithinMinAndMax(
        childNode, direction, mainAxisFlexDirection, childNode.Layout.ComputedFlexBasis,
        mainAxisOwnerSize, ownerWidth).Unwrap();
    bool grows = flexFactorInUse == FlexFactorInUse.Grow;
    float factor = grows ? childNode.ResolveFlexGrow() : childNode.ResolveFlexShrink();
    if (flexFactorInUse == FlexFactorInUse.None || float.IsNaN(factor) || factor == 0)
    {
      return (hypothetical, hypothetical, false);
    }

    bool frozen = grows ? basis > hypothetical : basis < hypothetical;
    return (frozen ? hypothetical : basis, hypothetical, frozen);
  }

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

    FlexLineRunningLayout flexLineRunningLayout = flexLine.FlexLineRunningLayout;
    float freeSpace = flexLineRunningLayout.RemainingFreeSpace;
    bool shrinks = freeSpace < 0;
    if (!shrinks && !(freeSpace > 0))
    {
      return;
    }

    float originalTotal = shrinks ? flexLineRunningLayout.TotalFlexShrinkScaledFactors
                                  : flexLineRunningLayout.TotalFlexGrowFactors;
    FlexFactorInUse flexFactorInUse = flexLineRunningLayout.FlexFactorInUse;
    (float Violation, float Delta, float Factor) FlexedSizes(Node childNode)
    {
      (float basis, _, bool frozen) = FlexStartSize(childNode, direction, mainAxisFlexDirection,
          mainAxisOwnerSize, ownerWidth, flexFactorInUse);
      float factor = shrinks ? -childNode.ResolveFlexShrink() * basis : childNode.ResolveFlexGrow();
      if (frozen || float.IsNaN(factor) || factor == 0)
      {
        return default;
      }

      float baseMainSize = basis + freeSpace / originalTotal * factor;
      float boundMainSize = BoundAxis.BoundAxisValue(childNode, mainAxisFlexDirection,
          direction, baseMainSize, availableInnerMainDim, availableInnerWidth);
      if (float.IsNaN(baseMainSize) || float.IsNaN(boundMainSize) || baseMainSize == boundMainSize)
      {
        return default;
      }

      return (boundMainSize - baseMainSize, boundMainSize - basis, factor);
    }

    float totalViolation = 0;
    foreach (Node childNode in flexLine.ItemsInFlowReadOnlyCollection)
    {
      totalViolation += FlexedSizes(childNode).Violation;
    }

    if (totalViolation == 0)
    {
      return;
    }

    float deltaFreeSpace = 0;
    foreach (Node childNode in flexLine.ItemsInFlowReadOnlyCollection)
    {
      (float violation, float delta, float factor) = FlexedSizes(childNode);
      if (violation == 0 || violation * totalViolation < 0)
      {
        continue;
      }

      deltaFreeSpace += delta;
      if (shrinks)
      {
        flexLineRunningLayout.TotalFlexShrinkScaledFactors -= factor;
      }
      else
      {
        flexLineRunningLayout.TotalFlexGrowFactors -= factor;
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
      childFlexBasis = FlexStartSize(currentLineChildNode, direction, mainAxisFlexDirection,
          mainAxisOwnerSize, ownerWidth, flexLineRunningLayout.FlexFactorInUse).Start;

      float updatedMainSize = childFlexBasis;

      if (Comparison.IsDefined(flexLineRunningLayout.RemainingFreeSpace) &&
          flexLineRunningLayout.RemainingFreeSpace < 0)
      {
        flexShrinkScaledFactor = -currentLineChildNode.ResolveFlexShrink() * childFlexBasis;

        if (flexShrinkScaledFactor != 0)
        {
          float childSize;

          float total = flexLineRunningLayout.TotalFlexShrinkScaledFactors;
          if (MathF.Abs(total) < 1e-6f || total > 0)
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

    FlexLineRunningLayout flexLineRunningLayout = flexLine.FlexLineRunningLayout;
    flexLineRunningLayout.FlexFactorInUse = flexLineRunningLayout.RemainingFreeSpace switch
    {
      > 0 => FlexFactorInUse.Grow,
      < 0 => FlexFactorInUse.Shrink,
      _ => FlexFactorInUse.None
    };

    foreach (Node childNode in flexLine.ItemsInFlowReadOnlyCollection)
    {
      (float start, float hypothetical, bool frozen) = FlexStartSize(childNode, direction,
          mainAxisFlexDirection, mainAxisOwnerSize, ownerWidth, flexLineRunningLayout.FlexFactorInUse);
      if (frozen)
      {
        if (flexLineRunningLayout.FlexFactorInUse == FlexFactorInUse.Grow)
        {
          flexLineRunningLayout.TotalFlexGrowFactors -= childNode.ResolveFlexGrow();
        }
        else
        {
          flexLineRunningLayout.TotalFlexShrinkScaledFactors -=
              -childNode.ResolveFlexShrink() * childNode.Layout.ComputedFlexBasis.Unwrap();
        }
      }

      if (start != hypothetical)
      {
        flexLineRunningLayout.RemainingFreeSpace += hypothetical - start;
      }
    }

    flexLine.FlexLineRunningLayout = flexLineRunningLayout;
    float originalFreeSpace = flexLineRunningLayout.RemainingFreeSpace;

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

    flexLineRunningLayout = flexLine.FlexLineRunningLayout;
    flexLineRunningLayout.RemainingFreeSpace = originalFreeSpace - distributedFreeSpace;
    flexLine.FlexLineRunningLayout = flexLineRunningLayout;
  }
}
