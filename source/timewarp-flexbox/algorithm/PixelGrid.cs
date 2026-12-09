#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Original C++ source: yoga/algorithm/PixelGrid.h, yoga/algorithm/PixelGrid.cpp
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
#endregion

#region Design
// - RoundValueToPixelGrid: fractional is chosen so floor(scaledValue) = scaledValue - fractional. C# % keeps the sign of
//   the dividend, so for negative values 1 is added to the remainder (-2.2 % 1 = -0.2, so fractional = 0.8, and
//   -2.2 - 0.8 = -3 = floor(-2.2)). Already-rounded values return unchanged, then forced ceil or floor applies,
//   then round to nearest.
// - RoundLayoutResultsToPixelGrid: a node with a custom measure function is never rounded down, which would truncate
//   text; fractional sizes round up. A scaled value counts as whole when it is close to either its floor or its ceil.
#endregion

namespace TimeWarp.Flexbox;

internal static class PixelGrid
{
  public static float RoundValueToPixelGrid(
      double value,
      double pointScaleFactor,
      bool forceCeil,
      bool forceFloor)
  {
    double scaledValue = value * pointScaleFactor;

    double fractional = scaledValue % 1.0;

    if (fractional < 0)
    {
      ++fractional;
    }

    if (Comparison.InexactEquals(fractional, 0.0))
    {
      scaledValue -= fractional;
    }
    else if (Comparison.InexactEquals(fractional, 1.0))
    {
      scaledValue = scaledValue - fractional + 1.0;
    }
    else if (forceCeil)
    {
      scaledValue = scaledValue - fractional + 1.0;
    }
    else if (forceFloor)
    {
      scaledValue -= fractional;
    }
    else
    {
      scaledValue = scaledValue - fractional +
          (!double.IsNaN(fractional) &&
           (fractional > 0.5 || Comparison.InexactEquals(fractional, 0.5))
              ? 1.0
              : 0.0);
    }

    return (double.IsNaN(scaledValue) || double.IsNaN(pointScaleFactor))
        ? float.NaN
        : (float)(scaledValue / pointScaleFactor);
  }

  public static void RoundLayoutResultsToPixelGrid(
      Node node,
      double absoluteLeft,
      double absoluteTop)
  {
    ArgumentNullException.ThrowIfNull(node);

    double pointScaleFactor = node.Config.PointScaleFactor;

    double nodeLeft = node.Layout.GetPosition(PhysicalEdge.Left);
    double nodeTop = node.Layout.GetPosition(PhysicalEdge.Top);

    double nodeWidth = node.Layout.GetDimension(Dimension.Width);
    double nodeHeight = node.Layout.GetDimension(Dimension.Height);

    double absoluteNodeLeft = absoluteLeft + nodeLeft;
    double absoluteNodeTop = absoluteTop + nodeTop;

    double absoluteNodeRight = absoluteNodeLeft + nodeWidth;
    double absoluteNodeBottom = absoluteNodeTop + nodeHeight;

    if (pointScaleFactor != 0.0)
    {
      bool textRounding = node.NodeType == NodeType.Text;

      node.SetLayoutPosition(
          RoundValueToPixelGrid(nodeLeft, pointScaleFactor, false, textRounding),
          PhysicalEdge.Left);

      node.SetLayoutPosition(
          RoundValueToPixelGrid(nodeTop, pointScaleFactor, false, textRounding),
          PhysicalEdge.Top);

      double scaledNodeWidth = nodeWidth * pointScaleFactor;
      bool hasFractionalWidth = !Comparison.InexactEquals(Math.Round(scaledNodeWidth), scaledNodeWidth);

      double scaledNodeHeight = nodeHeight * pointScaleFactor;
      bool hasFractionalHeight = !Comparison.InexactEquals(Math.Round(scaledNodeHeight), scaledNodeHeight);

      node.Layout.SetDimension(
          Dimension.Width,
          RoundValueToPixelGrid(
              absoluteNodeRight,
              pointScaleFactor,
              textRounding && hasFractionalWidth,
              textRounding && !hasFractionalWidth) -
          RoundValueToPixelGrid(
              absoluteNodeLeft,
              pointScaleFactor,
              false,
              textRounding));

      node.Layout.SetDimension(
          Dimension.Height,
          RoundValueToPixelGrid(
              absoluteNodeBottom,
              pointScaleFactor,
              textRounding && hasFractionalHeight,
              textRounding && !hasFractionalHeight) -
          RoundValueToPixelGrid(
              absoluteNodeTop,
              pointScaleFactor,
              false,
              textRounding));
    }

    foreach (Node childNode in node.Children)
    {
      RoundLayoutResultsToPixelGrid(childNode, absoluteNodeLeft, absoluteNodeTop);
    }
  }
}
