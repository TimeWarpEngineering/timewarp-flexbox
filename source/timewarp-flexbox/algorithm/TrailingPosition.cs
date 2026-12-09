#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Original C++ source: yoga/algorithm/TrailingPosition.h
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
#endregion

namespace TimeWarp.Flexbox;

/// <summary>
/// Provides trailing position calculation utilities for the layout algorithm.
/// </summary>
internal static class TrailingPosition
{
  /// <summary>
  /// Given an offset to an edge, returns the offset to the opposite edge on the
  /// same axis. This assumes that the width/height of both nodes is determined at
  /// this point.
  /// </summary>
  /// <param name="position">The position offset from the start edge.</param>
  /// <param name="flexDirection">The flex direction axis.</param>
  /// <param name="containingNode">The containing (parent) node.</param>
  /// <param name="node">The child node.</param>
  /// <returns>The position offset from the end edge.</returns>
  public static float GetPositionOfOppositeEdge(
      float position,
      FlexDirection flexDirection,
      Node containingNode,
      Node node)
  {
    ArgumentNullException.ThrowIfNull(containingNode);
    ArgumentNullException.ThrowIfNull(node);

    return containingNode.Layout.GetMeasuredDimension(flexDirection.GetDimension()) -
           node.Layout.GetMeasuredDimension(flexDirection.GetDimension()) -
           position;
  }

  /// <summary>
  /// Sets the trailing position for a child node along the specified axis.
  /// </summary>
  /// <param name="node">The parent node.</param>
  /// <param name="childNode">The child node.</param>
  /// <param name="flexDirection">The flex direction axis.</param>
  public static void SetChildTrailingPosition(
      Node node,
      Node childNode,
      FlexDirection flexDirection)
  {
    ArgumentNullException.ThrowIfNull(node);
    ArgumentNullException.ThrowIfNull(childNode);

    childNode.SetLayoutPosition(
        GetPositionOfOppositeEdge(
            childNode.Layout.GetPosition(flexDirection.FlexStartEdge()),
            flexDirection,
            node,
            childNode),
        flexDirection.FlexEndEdge());
  }

  /// <summary>
  /// Determines whether the axis needs trailing position calculation.
  /// </summary>
  /// <param name="flexDirection">The flex direction axis.</param>
  /// <returns>True if the axis is reversed (RowReverse or ColumnReverse).</returns>
  public static bool NeedsTrailingPosition(FlexDirection flexDirection)
  {
    return flexDirection is FlexDirection.RowReverse or FlexDirection.ColumnReverse;
  }
}
