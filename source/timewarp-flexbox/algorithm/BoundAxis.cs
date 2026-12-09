#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Original C++ source: yoga/algorithm/BoundAxis.h
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
#endregion

namespace TimeWarp.Flexbox;

/// <summary>
/// Provides axis bounding utilities for the layout algorithm.
/// </summary>
internal static class BoundAxis
{
  /// <summary>
  /// Gets the total padding and border for the specified axis.
  /// </summary>
  /// <param name="node">The node.</param>
  /// <param name="flexDirection">The flex direction axis.</param>
  /// <param name="direction">The resolved direction.</param>
  /// <param name="widthSize">The width for percentage calculations.</param>
  /// <returns>The total padding and border for the axis.</returns>
  public static float PaddingAndBorderForAxis(
      Node node,
      FlexDirection flexDirection,
      Direction direction,
      float widthSize)
  {
    ArgumentNullException.ThrowIfNull(node);

    return node.Style.ComputeInlineStartPaddingAndBorder(flexDirection, direction, widthSize) +
           node.Style.ComputeInlineEndPaddingAndBorder(flexDirection, direction, widthSize);
  }

  /// <summary>
  /// Bounds a value within the min and max dimensions for the specified axis.
  /// </summary>
  /// <param name="node">The node.</param>
  /// <param name="direction">The resolved direction.</param>
  /// <param name="flexDirection">The flex direction axis.</param>
  /// <param name="floatOptional">The value to bound.</param>
  /// <param name="axisSize">The size of the container along the axis.</param>
  /// <param name="widthSize">The width for percentage calculations.</param>
  /// <returns>The bounded value.</returns>
  public static FloatOptional BoundAxisWithinMinAndMax(
      Node node,
      Direction direction,
      FlexDirection flexDirection,
      FloatOptional floatOptional,
      float axisSize,
      float widthSize)
  {
    ArgumentNullException.ThrowIfNull(node);

    FloatOptional minFloatOptional;
    FloatOptional maxFloatOptional;

    if (flexDirection.IsColumn())
    {
      minFloatOptional = node.Style.ResolvedMinDimension(direction, Dimension.Height, axisSize, widthSize);
      maxFloatOptional = node.Style.ResolvedMaxDimension(direction, Dimension.Height, axisSize, widthSize);
    }
    else // isRow
    {
      minFloatOptional = node.Style.ResolvedMinDimension(direction, Dimension.Width, axisSize, widthSize);
      maxFloatOptional = node.Style.ResolvedMaxDimension(direction, Dimension.Width, axisSize, widthSize);
    }

    if (maxFloatOptional >= new FloatOptional(0) && floatOptional > maxFloatOptional)
    {
      return maxFloatOptional;
    }

    if (minFloatOptional >= new FloatOptional(0) && floatOptional < minFloatOptional)
    {
      return minFloatOptional;
    }

    return floatOptional;
  }

  /// <summary>
  /// Like BoundAxisWithinMinAndMax but also ensures that the value doesn't
  /// go below the padding and border amount.
  /// </summary>
  /// <param name="node">The node.</param>
  /// <param name="flexDirection">The flex direction axis.</param>
  /// <param name="direction">The resolved direction.</param>
  /// <param name="value">The value to bound.</param>
  /// <param name="axisSize">The size of the container along the axis.</param>
  /// <param name="widthSize">The width for percentage calculations.</param>
  /// <returns>The bounded value.</returns>
  public static float BoundAxisValue(
      Node node,
      FlexDirection flexDirection,
      Direction direction,
      float value,
      float axisSize,
      float widthSize)
  {
    ArgumentNullException.ThrowIfNull(node);

    return Comparison.MaxOrDefined(
        BoundAxisWithinMinAndMax(
            node,
            direction,
            flexDirection,
            new FloatOptional(value),
            axisSize,
            widthSize).Unwrap(),
        PaddingAndBorderForAxis(node, flexDirection, direction, widthSize));
  }
}
