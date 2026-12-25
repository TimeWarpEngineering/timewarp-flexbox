#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Original C++ source: yoga/algorithm/CalculateLayout.cpp (lines 66-264, 536-616)
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
#endregion

#region Design
// - ComputeFlexBasisForChild (CalculateLayout.cpp, computeFlexBasisForChild) resolves in priority order:
//   1 explicit flex-basis when the main axis size is defined, 2 a definite dimension in the main
//   direction, 3 measuring the content, which may recurse into the layout function.
// - Hypothetical main size is the flex basis clamped by min and max.
// - Overflow: the W3C spec says nothing about the overflow property, but all major browsers implement
//   the logic used here.
// - A child with no defined cross size that stretches is measured exactly at the available inner
//   size on the cross axis. Aspect ratio is handled before measuring.
// - ComputeFlexBasisForChildren (computeFlexBasisForChildren) skips display:none and absolute children,
//   sets initial positions only when performing layout, and accumulates totalOuterFlexBasis.
// - Single flex child optimization: when sizing to content with a defined available space and exactly
//   one child has both flex grow and shrink, its flex basis is set to 0. A second flexible child, or one
//   lacking either, disables it.
// - display:none children are only mutated during layout passes. Zeroing them in a measure-only pass
//   adds nothing to the measurement but sets hasNewLayout on nodes the parent may never visit, leaking
//   the flag into lazily shared clones.
// - Delegate: avoids a circular dependency; it must be set before measuring.
#endregion

namespace TimeWarp.Flexbox;

internal delegate bool CalculateLayoutInternalFunc(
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
    uint generationCount);

internal static class FlexBasis
{
  public static CalculateLayoutInternalFunc? CalculateLayoutInternalFunc { get; set; }

  public static void ComputeFlexBasisForChild(
      Node node,
      Node childNode,
      float width,
      SizingMode widthSizingMode,
      float height,
      float ownerWidth,
      float ownerHeight,
      SizingMode heightSizingMode,
      Direction direction,
      LayoutData layoutMarkerLayoutData,
      int depth,
      uint generationCount)
  {
    ArgumentNullException.ThrowIfNull(node);
    ArgumentNullException.ThrowIfNull(childNode);
    ArgumentNullException.ThrowIfNull(layoutMarkerLayoutData);

    FlexDirection mainAxisFlexDirection = node.Style.FlexDirection.ResolveDirection(direction);
    bool isMainAxisRow = mainAxisFlexDirection.IsRow();
    float mainAxisSize = isMainAxisRow ? width : height;
    float mainAxisOwnerSize = isMainAxisRow ? ownerWidth : ownerHeight;

    float childWidth;
    float childHeight;
    SizingMode childWidthSizingMode;
    SizingMode childHeightSizingMode;

    FloatOptional resolvedFlexBasisFloatOptional = childNode.ResolveFlexBasis(
        direction,
        mainAxisFlexDirection,
        mainAxisOwnerSize,
        ownerWidth);

    bool isRowStyleDimDefined = childNode.HasDefiniteLength(Dimension.Width, ownerWidth);
    bool isColumnStyleDimDefined = childNode.HasDefiniteLength(Dimension.Height, ownerHeight);

    if (resolvedFlexBasisFloatOptional.IsDefined && Comparison.IsDefined(mainAxisSize))
    {
      if (!childNode.Layout.ComputedFlexBasis.IsDefined ||
          (childNode.Config.IsExperimentalFeatureEnabled(ExperimentalFeature.WebFlexBasis) &&
           childNode.Layout.ComputedFlexBasisGeneration != generationCount))
      {
        FloatOptional paddingAndBorderFloatOptional = new(
            BoundAxis.PaddingAndBorderForAxis(childNode, mainAxisFlexDirection, direction, ownerWidth));
        childNode.SetLayoutComputedFlexBasis(
            FloatOptionalExtensions.MaxOrDefined(resolvedFlexBasisFloatOptional, paddingAndBorderFloatOptional));
      }
    }
    else if (isMainAxisRow && isRowStyleDimDefined)
    {
      FloatOptional paddingAndBorderFloatOptional = new(
          BoundAxis.PaddingAndBorderForAxis(childNode, FlexDirection.Row, direction, ownerWidth));
      childNode.SetLayoutComputedFlexBasis(FloatOptionalExtensions.MaxOrDefined(
          childNode.GetResolvedDimension(direction, Dimension.Width, ownerWidth, ownerWidth),
          paddingAndBorderFloatOptional));
    }
    else if (!isMainAxisRow && isColumnStyleDimDefined)
    {
      FloatOptional paddingAndBorderFloatOptional = new(
          BoundAxis.PaddingAndBorderForAxis(childNode, FlexDirection.Column, direction, ownerWidth));
      childNode.SetLayoutComputedFlexBasis(FloatOptionalExtensions.MaxOrDefined(
          childNode.GetResolvedDimension(direction, Dimension.Height, ownerHeight, ownerWidth),
          paddingAndBorderFloatOptional));
    }
    else
    {
      childWidth = float.NaN;
      childHeight = float.NaN;
      childWidthSizingMode = SizingMode.MaxContent;
      childHeightSizingMode = SizingMode.MaxContent;

      float marginRow = childNode.Style.ComputeMarginForAxis(FlexDirection.Row, ownerWidth);
      float marginColumn = childNode.Style.ComputeMarginForAxis(FlexDirection.Column, ownerWidth);

      if (isRowStyleDimDefined)
      {
        childWidth = childNode.GetResolvedDimension(direction, Dimension.Width, ownerWidth, ownerWidth).Unwrap() +
                     marginRow;
        childWidthSizingMode = SizingMode.StretchFit;
      }

      if (isColumnStyleDimDefined)
      {
        childHeight = childNode.GetResolvedDimension(direction, Dimension.Height, ownerHeight, ownerWidth).Unwrap() +
                      marginColumn;
        childHeightSizingMode = SizingMode.StretchFit;
      }

      if ((!isMainAxisRow && node.Style.Overflow == Overflow.Scroll) ||
          node.Style.Overflow != Overflow.Scroll)
      {
        if (Comparison.IsUndefined(childWidth) && Comparison.IsDefined(width))
        {
          childWidth = width;
          childWidthSizingMode = SizingMode.FitContent;
        }
      }

      if ((isMainAxisRow && node.Style.Overflow == Overflow.Scroll) ||
          node.Style.Overflow != Overflow.Scroll)
      {
        if (Comparison.IsUndefined(childHeight) && Comparison.IsDefined(height))
        {
          childHeight = height;
          childHeightSizingMode = SizingMode.FitContent;
        }
      }

      FloatOptional childAspectRatioFloatOptional = childNode.Style.AspectRatio;
      if (childAspectRatioFloatOptional.IsDefined)
      {
        if (!isMainAxisRow && childWidthSizingMode == SizingMode.StretchFit)
        {
          childHeight = marginColumn +
                        (childWidth - marginRow) / childAspectRatioFloatOptional.Unwrap();
          childHeightSizingMode = SizingMode.StretchFit;
        }
        else if (isMainAxisRow && childHeightSizingMode == SizingMode.StretchFit)
        {
          childWidth = marginRow +
                       (childHeight - marginColumn) * childAspectRatioFloatOptional.Unwrap();
          childWidthSizingMode = SizingMode.StretchFit;
        }
      }

      bool hasExactWidth = Comparison.IsDefined(width) && widthSizingMode == SizingMode.StretchFit;
      bool childWidthStretch =
          AlignUtils.ResolveChildAlignment(node, childNode) == Align.Stretch &&
          childWidthSizingMode != SizingMode.StretchFit;
      if (!isMainAxisRow && !isRowStyleDimDefined && hasExactWidth && childWidthStretch)
      {
        childWidth = width;
        childWidthSizingMode = SizingMode.StretchFit;
        if (childAspectRatioFloatOptional.IsDefined)
        {
          childHeight = (childWidth - marginRow) / childAspectRatioFloatOptional.Unwrap();
          childHeightSizingMode = SizingMode.StretchFit;
        }
      }

      bool hasExactHeight = Comparison.IsDefined(height) && heightSizingMode == SizingMode.StretchFit;
      bool childHeightStretch =
          AlignUtils.ResolveChildAlignment(node, childNode) == Align.Stretch &&
          childHeightSizingMode != SizingMode.StretchFit;
      if (isMainAxisRow && !isColumnStyleDimDefined && hasExactHeight && childHeightStretch)
      {
        childHeight = height;
        childHeightSizingMode = SizingMode.StretchFit;

        if (childAspectRatioFloatOptional.IsDefined)
        {
          childWidth = (childHeight - marginColumn) * childAspectRatioFloatOptional.Unwrap();
          childWidthSizingMode = SizingMode.StretchFit;
        }
      }

      LayoutHelpers.ConstrainMaxSizeForMode(
          childNode,
          direction,
          FlexDirection.Row,
          ownerWidth,
          ownerWidth,
          ref childWidthSizingMode,
          ref childWidth);
      LayoutHelpers.ConstrainMaxSizeForMode(
          childNode,
          direction,
          FlexDirection.Column,
          ownerHeight,
          ownerWidth,
          ref childHeightSizingMode,
          ref childHeight);

      YogaAssert.Assert(
          CalculateLayoutInternalFunc is not null,
          "CalculateLayoutInternal delegate must be set before computing flex basis");

      CalculateLayoutInternalFunc(
          childNode,
          childWidth,
          childHeight,
          direction,
          childWidthSizingMode,
          childHeightSizingMode,
          ownerWidth,
          ownerHeight,
          false,
          LayoutPassReason.MeasureChild,
          layoutMarkerLayoutData,
          depth,
          generationCount);

      childNode.SetLayoutComputedFlexBasis(new FloatOptional(
          Comparison.MaxOrDefined(
              childNode.Layout.GetMeasuredDimension(mainAxisFlexDirection.GetDimension()),
              BoundAxis.PaddingAndBorderForAxis(childNode, mainAxisFlexDirection, direction, ownerWidth))));
    }

    childNode.SetLayoutComputedFlexBasisGeneration(generationCount);
  }

  public static float ComputeFlexBasisForChildren(
      Node node,
      float availableInnerWidth,
      float availableInnerHeight,
      SizingMode widthSizingMode,
      SizingMode heightSizingMode,
      Direction direction,
      FlexDirection mainAxisFlexDirection,
      bool performLayout,
      LayoutData layoutMarkerLayoutData,
      int depth,
      uint generationCount)
  {
    ArgumentNullException.ThrowIfNull(node);
    ArgumentNullException.ThrowIfNull(layoutMarkerLayoutData);

    float totalOuterFlexBasis = 0.0f;
    Node? singleFlexChildNode = null;
    bool isMainAxisRow = mainAxisFlexDirection.IsRow();
    float mainAxisAvailableSize = isMainAxisRow ? availableInnerWidth : availableInnerHeight;

    SizingMode mainDimSizingMode = isMainAxisRow ? widthSizingMode : heightSizingMode;

    if (mainDimSizingMode == SizingMode.StretchFit)
    {
      foreach (Node childNode in node.LayoutLayoutableChildren)
      {
        if (childNode.Style.Display == Display.None)
        {
          continue;
        }

        if (childNode.IsNodeFlexible())
        {
          if (singleFlexChildNode is not null ||
              Comparison.InexactEquals(childNode.ResolveFlexGrow(), 0.0f) ||
              Comparison.InexactEquals(childNode.ResolveFlexShrink(), 0.0f))
          {
            singleFlexChildNode = null;
            break;
          }
          else
          {
            singleFlexChildNode = childNode;
          }
        }
      }
    }

    float ownerWidth = isMainAxisRow ? availableInnerWidth : availableInnerHeight;
    float ownerHeight = isMainAxisRow ? availableInnerHeight : availableInnerWidth;

    foreach (Node childNode in node.LayoutLayoutableChildren)
    {
      childNode.ProcessDimensions();

      if (childNode.Style.Display == Display.None)
      {
        if (performLayout)
        {
          LayoutHelpers.ZeroOutLayoutRecursively(childNode);
          childNode.HasNewLayout = true;
          childNode.SetDirty(false);
        }

        continue;
      }

      if (performLayout)
      {
        Direction childDirection = childNode.ResolveDirection(direction);
        childNode.SetPosition(childDirection, availableInnerWidth, availableInnerHeight);
      }

      if (childNode.Style.PositionType == PositionType.Absolute)
      {
        continue;
      }

      if (childNode == singleFlexChildNode)
      {
        childNode.SetLayoutComputedFlexBasisGeneration(generationCount);
        childNode.SetLayoutComputedFlexBasis(new FloatOptional(0));
      }
      else
      {
        ComputeFlexBasisForChild(
            node,
            childNode,
            availableInnerWidth,
            widthSizingMode,
            availableInnerHeight,
            availableInnerWidth,
            availableInnerHeight,
            heightSizingMode,
            direction,
            layoutMarkerLayoutData,
            depth + 1,
            generationCount);
      }

      totalOuterFlexBasis +=
          BoundAxis.BoundAxisWithinMinAndMax(
              childNode,
              direction,
              mainAxisFlexDirection,
              childNode.Layout.ComputedFlexBasis,
              mainAxisAvailableSize,
              availableInnerWidth).Unwrap() +
          childNode.Style.ComputeMarginForAxis(mainAxisFlexDirection, availableInnerWidth);
    }

    return totalOuterFlexBasis;
  }
}
