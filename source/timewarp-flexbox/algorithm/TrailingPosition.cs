#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Original C++ source: yoga/algorithm/TrailingPosition.h
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
#endregion

#region Design
// - GetPositionOfOppositeEdge: assumes the measured dimensions of both the container and the node are
//   already determined.
#endregion

namespace TimeWarp.Flexbox;

internal static class TrailingPosition
{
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

  public static bool NeedsTrailingPosition(FlexDirection flexDirection)
  {
    return flexDirection is FlexDirection.RowReverse or FlexDirection.ColumnReverse;
  }
}
