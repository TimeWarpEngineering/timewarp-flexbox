#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Original C++ source: yoga/algorithm/CalculateLayout.cpp
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
#endregion

#region Design
// Ports small leaf helpers of yoga CalculateLayout.cpp.
// - ConstrainMaxSizeForMode (constrainMaxSizeForMode): with a max dimension, StretchFit and FitContent sizes are clamped
//   to the max including margin, and MaxContent becomes FitContent at the max size.
// - IsFixedSize (isFixedSize): fixed when the mode is StretchFit, or when FitContent has a defined dimension that is
//   zero or negative.
// - CalculateAvailableInnerDimension (calculateAvailableInnerDimension): undefined stays undefined. Subtract padding
//   and border from the size and both bounds, flooring each at zero. Apply the maximum first, then the minimum,
//   so the minimum wins when the bounds conflict.
// - ZeroOutLayoutRecursively (zeroOutLayoutRecursively): display none nodes do not take part in layout. All results
//   (positions, margins, paddings, borders, cached measurements) are reset as C++ does with node->getLayout() = {},
//   then the dimensions are pinned at zero, and children are zeroed recursively.
// - CleanupContentsNodesRecursively (cleanupContentsNodesRecursively): display contents nodes generate no box, so their
//   own layout is reset and zeroed, while their children are laid out as children of the grandparent.
#endregion

namespace TimeWarp.Flexbox;

internal static class LayoutHelpers
{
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

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static bool IsFixedSize(float dim, SizingMode sizingMode)
  {
    return sizingMode == SizingMode.StretchFit ||
           (Comparison.IsDefined(dim) && sizingMode == SizingMode.FitContent && dim <= 0.0f);
  }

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

    if (Comparison.IsUndefined(availableDim))
    {
      return float.NaN;
    }

    float availableInnerDim = Comparison.MaxOrDefined(availableDim - paddingAndBorder, 0.0f);

    FloatOptional minDimFloatOptional = node.Style.ResolvedMinDimension(direction, dimension, ownerDim, ownerWidth);
    FloatOptional maxDimFloatOptional = node.Style.ResolvedMaxDimension(direction, dimension, ownerDim, ownerWidth);

    if (maxDimFloatOptional.IsDefined && maxDimFloatOptional.Unwrap() >= 0)
    {
      float maxInner = Comparison.MaxOrDefined(maxDimFloatOptional.Unwrap() - paddingAndBorder, 0.0f);
      availableInnerDim = Comparison.MinOrDefined(availableInnerDim, maxInner);
    }

    if (minDimFloatOptional.IsDefined && minDimFloatOptional.Unwrap() >= 0)
    {
      float minInner = Comparison.MaxOrDefined(minDimFloatOptional.Unwrap() - paddingAndBorder, 0.0f);
      availableInnerDim = Comparison.MaxOrDefined(availableInnerDim, minInner);
    }

    return availableInnerDim;
  }

  public static void ZeroOutLayoutRecursively(Node node)
  {
    ArgumentNullException.ThrowIfNull(node);

    node.ResetLayoutResults();
    node.SetLayoutDimension(0, Dimension.Width);
    node.SetLayoutDimension(0, Dimension.Height);

    node.HasNewLayout = true;

    node.CloneChildrenIfNeeded();
    foreach (Node childNode in node.Children)
    {
      ZeroOutLayoutRecursively(childNode);
    }
  }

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
