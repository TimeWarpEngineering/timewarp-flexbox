#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Original C++ source: yoga/algorithm/CalculateLayout.cpp
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
#endregion

namespace TimeWarp.Flexbox;

/// <summary>
/// Provides helper utility functions for the layout algorithm.
/// These are leaf-level functions with minimal dependencies.
/// </summary>
internal static class LayoutHelpers
{
  /// <summary>
  /// Applies max-size constraints to sizing mode and dimension.
  /// Modifies both mode and size by reference.
  /// </summary>
  /// <param name="node">The node being measured.</param>
  /// <param name="direction">The resolved direction.</param>
  /// <param name="flexDirection">The flex direction axis.</param>
  /// <param name="ownerAxisSize">The size of the owner along the axis.</param>
  /// <param name="ownerWidth">The owner width for percentage calculations.</param>
  /// <param name="sizingMode">The sizing mode (modified by reference).</param>
  /// <param name="size">The size dimension (modified by reference).</param>
  /// <remarks>
  /// This corresponds to constrainMaxSizeForMode in CalculateLayout.cpp (lines 38-64).
  /// When a max dimension is defined, StretchFit/FitContent sizes are clamped to the
  /// max (including margin), and MaxContent mode becomes FitContent at the max size.
  /// </remarks>
  public static void ConstrainMaxSizeForMode(
      Node node,
      Direction direction,
      FlexDirection flexDirection,
      float ownerAxisSize,
      float ownerWidth,
      ref SizingMode sizingMode,
      ref float size)
  {
    ArgumentNullException.ThrowIfNull(node);

    FloatOptional maxSizeFloatOptional =
        node.Style.ResolvedMaxDimension(direction, flexDirection.GetDimension(), ownerAxisSize, ownerWidth) +
        new FloatOptional(node.Style.ComputeMarginForAxis(flexDirection, ownerWidth));

    switch (sizingMode)
    {
      case SizingMode.StretchFit:
      case SizingMode.FitContent:
        size = (maxSizeFloatOptional.IsUndefined || size < maxSizeFloatOptional.Unwrap())
            ? size
            : maxSizeFloatOptional.Unwrap();
        break;
      case SizingMode.MaxContent:
        if (maxSizeFloatOptional.IsDefined)
        {
          sizingMode = SizingMode.FitContent;
          size = maxSizeFloatOptional.Unwrap();
        }

        break;
      default:
        break;
    }
  }

  /// <summary>
  /// Checks if a dimension is already fixed (no measurement needed).
  /// </summary>
  /// <param name="dim">The dimension value.</param>
  /// <param name="sizingMode">The sizing mode.</param>
  /// <returns>True if the dimension is fixed and doesn't need measurement.</returns>
  /// <remarks>
  /// This corresponds to isFixedSize in CalculateLayout.cpp (lines 421-425).
  /// A dimension is considered fixed when:
  /// 1. The sizing mode is StretchFit (exact size is known), OR
  /// 2. The dimension is defined, the mode is FitContent, and the dimension is zero or negative
  /// </remarks>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static bool IsFixedSize(float dim, SizingMode sizingMode)
  {
    return sizingMode == SizingMode.StretchFit ||
           (Comparison.IsDefined(dim) && sizingMode == SizingMode.FitContent && dim <= 0.0f);
  }

  /// <summary>
  /// Computes the available inner dimension respecting min/max constraints.
  /// </summary>
  /// <param name="node">The node being measured.</param>
  /// <param name="direction">The resolved direction.</param>
  /// <param name="dimension">The dimension (Width or Height).</param>
  /// <param name="availableDim">The available dimension.</param>
  /// <param name="paddingAndBorder">The total padding and border for the axis.</param>
  /// <param name="ownerDim">The owner dimension.</param>
  /// <param name="ownerWidth">The owner width for percentage calculations.</param>
  /// <returns>The computed available inner dimension.</returns>
  /// <remarks>
  /// This corresponds to calculateAvailableInnerDimension in CalculateLayout.cpp (lines 501-534).
  /// The algorithm:
  /// 1. If available dimension is undefined, return undefined
  /// 2. Calculate the available inner space (available - padding/border)
  /// 3. Apply min/max constraints
  /// 4. Ensure result is not negative
  /// </remarks>
  public static float CalculateAvailableInnerDimension(
      Node node,
      Direction direction,
      Dimension dimension,
      float availableDim,
      float paddingAndBorder,
      float ownerDim,
      float ownerWidth)
  {
    ArgumentNullException.ThrowIfNull(node);

    // If available dimension is undefined, return undefined
    if (Comparison.IsUndefined(availableDim))
    {
      return float.NaN;
    }

    // Calculate the available inner dimension (subtracting padding and border)
    float availableInnerDim = Comparison.MaxOrDefined(availableDim - paddingAndBorder, 0.0f);

    // Get min and max constraints
    FloatOptional minDimFloatOptional = node.Style.ResolvedMinDimension(direction, dimension, ownerDim, ownerWidth);
    FloatOptional maxDimFloatOptional = node.Style.ResolvedMaxDimension(direction, dimension, ownerDim, ownerWidth);

    // Apply min constraint (ensure we're at least as large as min, minus padding/border)
    if (minDimFloatOptional.IsDefined && minDimFloatOptional.Unwrap() >= 0)
    {
      float minInner = Comparison.MaxOrDefined(minDimFloatOptional.Unwrap() - paddingAndBorder, 0.0f);
      availableInnerDim = Comparison.MaxOrDefined(availableInnerDim, minInner);
    }

    // Apply max constraint (ensure we're no larger than max, minus padding/border)
    if (maxDimFloatOptional.IsDefined && maxDimFloatOptional.Unwrap() >= 0)
    {
      float maxInner = Comparison.MaxOrDefined(maxDimFloatOptional.Unwrap() - paddingAndBorder, 0.0f);
      availableInnerDim = Comparison.MinOrDefined(availableInnerDim, maxInner);
    }

    return availableInnerDim;
  }

  /// <summary>
  /// Resets layout for display:none nodes and their descendants.
  /// </summary>
  /// <param name="node">The node to zero out.</param>
  /// <remarks>
  /// This corresponds to zeroOutLayoutRecursively in CalculateLayout.cpp (lines 471-481).
  /// Nodes with display:none should not participate in layout, so their
  /// layout dimensions are set to zero.
  /// </remarks>
  public static void ZeroOutLayoutRecursively(Node node)
  {
    ArgumentNullException.ThrowIfNull(node);

    // The layout is no longer valid: reset all results (positions, margins,
    // paddings, borders, cached measurements) as C++ does with
    // `node->getLayout() = {}`, then pin the dimensions at zero
    node.ResetLayoutResults();
    node.SetLayoutDimension(0, Dimension.Width);
    node.SetLayoutDimension(0, Dimension.Height);

    // Mark as having new layout
    node.HasNewLayout = true;

    // Recursively zero out children
    node.CloneChildrenIfNeeded();
    foreach (Node childNode in node.Children)
    {
      ZeroOutLayoutRecursively(childNode);
    }
  }

  /// <summary>
  /// Handles display:contents nodes by zeroing out their layout while
  /// preserving their children's participation in the parent's layout.
  /// </summary>
  /// <param name="node">The node to process.</param>
  /// <remarks>
  /// This corresponds to cleanupContentsNodesRecursively in CalculateLayout.cpp.
  /// Nodes with display:contents are "invisible" containers - they don't generate
  /// any boxes themselves, but their children are treated as if they were direct
  /// children of the grandparent node for layout purposes.
  /// </remarks>
  /// <param name="didPerformLayout">Whether a full layout pass produced these results.</param>
  public static void CleanupContentsNodesRecursively(Node node, bool didPerformLayout)
  {
    ArgumentNullException.ThrowIfNull(node);

    if (!node.HasContentsChildren)
    {
      return;
    }

    node.CloneContentsChildrenIfNeeded();
    foreach (Node childNode in node.Children)
    {
      if (childNode.Style.Display == Display.Contents)
      {
        // The contents node generates no box: reset its layout entirely and
        // pin the dimensions at zero
        childNode.ResetLayoutResults();
        childNode.SetLayoutDimension(0, Dimension.Width);
        childNode.SetLayoutDimension(0, Dimension.Height);

        if (didPerformLayout)
        {
          childNode.HasNewLayout = true;
        }

        childNode.SetDirty(false);
        childNode.CloneChildrenIfNeeded();

        CleanupContentsNodesRecursively(childNode, didPerformLayout);
      }
    }
  }
}
