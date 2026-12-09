#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Original C++ source: yoga/algorithm/BoundAxis.h
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
#endregion

#region Design
// Ports yoga/algorithm/BoundAxis.h.
// - BoundAxisWithinMinAndMax clamps a value to the axis min and max; BoundAxisValue additionally keeps the value from going
//   below padding plus border. Percentages resolve against widthSize.
#endregion

namespace TimeWarp.Flexbox;

internal static class BoundAxis
{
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
    else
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
