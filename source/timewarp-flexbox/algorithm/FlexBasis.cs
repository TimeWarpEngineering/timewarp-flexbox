#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Original C++ source: yoga/algorithm/CalculateLayout.cpp (lines 66-264, 536-616)
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
#endregion

namespace TimeWarp.Flexbox;

/// <summary>
/// Delegate for the internal layout calculation function.
/// Used to avoid circular dependencies while computing flex basis.
/// </summary>
/// <param name="node">The node to layout.</param>
/// <param name="availableWidth">Available width for layout.</param>
/// <param name="availableHeight">Available height for layout.</param>
/// <param name="ownerDirection">The owner's direction.</param>
/// <param name="widthSizingMode">Width sizing mode.</param>
/// <param name="heightSizingMode">Height sizing mode.</param>
/// <param name="ownerWidth">Owner width for percentage calculations.</param>
/// <param name="ownerHeight">Owner height for percentage calculations.</param>
/// <param name="performLayout">Whether to perform full layout or just measurement.</param>
/// <param name="layoutPassReason">The reason for this layout pass.</param>
/// <param name="layoutMarkerLayoutData">Layout statistics tracker.</param>
/// <param name="depth">Current recursion depth.</param>
/// <param name="generationCount">Current generation counter for cache invalidation.</param>
/// <returns>True if the layout was performed, false if cached.</returns>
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

/// <summary>
/// Provides flex basis calculation functions for the layout algorithm.
/// These determine the initial size of flex items before flex grow/shrink is applied.
/// </summary>
internal static class FlexBasis
{
  /// <summary>
  /// The delegate used for internal layout calculations.
  /// Must be set before calling ComputeFlexBasisForChild with measurement.
  /// </summary>
  public static CalculateLayoutInternalFunc? CalculateLayoutInternalFunc { get; set; }

  /// <summary>
  /// Computes the flex basis for a single child node.
  /// </summary>
  /// <param name="node">The parent node.</param>
  /// <param name="childNode">The child node to compute flex basis for.</param>
  /// <param name="width">Available width.</param>
  /// <param name="widthSizingMode">Width sizing mode.</param>
  /// <param name="height">Available height.</param>
  /// <param name="ownerWidth">Owner width for percentage calculations.</param>
  /// <param name="ownerHeight">Owner height for percentage calculations.</param>
  /// <param name="heightSizingMode">Height sizing mode.</param>
  /// <param name="direction">Resolved direction.</param>
  /// <param name="layoutMarkerLayoutData">Layout statistics tracker.</param>
  /// <param name="depth">Current recursion depth.</param>
  /// <param name="generationCount">Current generation counter.</param>
  /// <remarks>
  /// This corresponds to computeFlexBasisForChild in CalculateLayout.cpp (lines 66-264).
  ///
  /// Flex basis resolution priority:
  /// 1. Explicit flex-basis if defined and main axis size is defined
  /// 2. Definite dimension in main axis direction
  /// 3. Measure the content (may recurse into calculateLayoutInternal)
  /// </remarks>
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

    // If flex basis is defined and main axis size is defined, use flex basis directly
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
      // The width is definite, so use that as the flex basis
      FloatOptional paddingAndBorderFloatOptional = new(
          BoundAxis.PaddingAndBorderForAxis(childNode, FlexDirection.Row, direction, ownerWidth));
      childNode.SetLayoutComputedFlexBasis(FloatOptionalExtensions.MaxOrDefined(
          childNode.GetResolvedDimension(direction, Dimension.Width, ownerWidth, ownerWidth),
          paddingAndBorderFloatOptional));
    }
    else if (!isMainAxisRow && isColumnStyleDimDefined)
    {
      // The height is definite, so use that as the flex basis
      FloatOptional paddingAndBorderFloatOptional = new(
          BoundAxis.PaddingAndBorderForAxis(childNode, FlexDirection.Column, direction, ownerWidth));
      childNode.SetLayoutComputedFlexBasis(FloatOptionalExtensions.MaxOrDefined(
          childNode.GetResolvedDimension(direction, Dimension.Height, ownerHeight, ownerWidth),
          paddingAndBorderFloatOptional));
    }
    else
    {
      // Compute the flex basis and hypothetical main size (i.e. the clamped flex
      // basis)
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

      // The W3C spec doesn't say anything about the 'overflow' property, but all
      // major browsers appear to implement the following logic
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

      // Handle aspect ratio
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

      // If child has no defined size in the cross axis and is set to stretch, set
      // the cross axis to be measured exactly with the available inner width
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

      // Apply max size constraints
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

      // Measure the child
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
          false, // performLayout = false for measurement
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

  /// <summary>
  /// Computes the flex basis for all children of a node.
  /// </summary>
  /// <param name="node">The parent node.</param>
  /// <param name="availableInnerWidth">Available inner width.</param>
  /// <param name="availableInnerHeight">Available inner height.</param>
  /// <param name="widthSizingMode">Width sizing mode.</param>
  /// <param name="heightSizingMode">Height sizing mode.</param>
  /// <param name="direction">Resolved direction.</param>
  /// <param name="mainAxisFlexDirection">Main flex direction axis.</param>
  /// <param name="performLayout">Whether to perform full layout (sets initial positions).</param>
  /// <param name="layoutMarkerLayoutData">Layout statistics tracker.</param>
  /// <param name="depth">Current recursion depth.</param>
  /// <param name="generationCount">Current generation counter.</param>
  /// <returns>The total outer flex basis (sum of all children's flex basis + margins).</returns>
  /// <remarks>
  /// This corresponds to computeFlexBasisForChildren in CalculateLayout.cpp (lines 536-616).
  ///
  /// This function:
  /// - Implements single flex child optimization
  /// - Skips display:none and absolute positioned children
  /// - Sets initial positions for children (when performLayout is true)
  /// - Accumulates totalOuterFlexBasis
  /// </remarks>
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

    // Determine sizing mode for main dimension
    SizingMode mainDimSizingMode = isMainAxisRow ? widthSizingMode : heightSizingMode;

    // If we're sizing to the content (StretchFit with defined available space),
    // look for a single flex child optimization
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
            // There is already a flexible child, or this flexible child
            // doesn't have both flexGrow and flexShrink set, so we can't
            // optimize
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
        // Only mutate display:none children during layout passes. Zeroing them
        // out during measure-only passes contributes nothing to the measurement,
        // but sets hasNewLayout on nodes the parent's layout pass may never
        // visit, leaking the flag into lazily-shared clones.
        if (performLayout)
        {
          LayoutHelpers.ZeroOutLayoutRecursively(childNode);
          childNode.HasNewLayout = true;
          childNode.SetDirty(false);
        }

        continue;
      }

      // Set the initial position (relative to the owner) when performing layout
      if (performLayout)
      {
        Direction childDirection = childNode.ResolveDirection(direction);
        childNode.SetPosition(childDirection, availableInnerWidth, availableInnerHeight);
      }

      if (childNode.Style.PositionType == PositionType.Absolute)
      {
        continue;
      }

      // Single flex child optimization: set flex basis to 0
      if (childNode == singleFlexChildNode)
      {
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
