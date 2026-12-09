#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Original C++ source: yoga/algorithm/Baseline.h, yoga/algorithm/Baseline.cpp
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
#endregion

namespace TimeWarp.Flexbox;

/// <summary>
/// Provides baseline calculation utilities for the layout algorithm.
/// </summary>
internal static class Baseline
{
  /// <summary>
  /// Calculates the baseline represented as an offset from the top edge of the node.
  /// </summary>
  /// <param name="node">The node to calculate the baseline for.</param>
  /// <returns>The baseline offset from the top of the node.</returns>
  public static float CalculateBaseline(Node node)
  {
    ArgumentNullException.ThrowIfNull(node);

    if (node.HasBaselineFunc)
    {
      YogaEvent.PublishNodeBaselineStart(node);

      float baseline = node.Baseline(
          node.Layout.GetMeasuredDimension(Dimension.Width),
          node.Layout.GetMeasuredDimension(Dimension.Height));

      YogaEvent.PublishNodeBaselineEnd(node);

      YogaAssert.Assert(
          node,
          !float.IsNaN(baseline),
          "Expect custom baseline function to not return NaN");

      return baseline;
    }

    Node? baselineChildNode = null;
    foreach (Node childNode in node.LayoutLayoutableChildren)
    {
      if (childNode.LineIndex > 0)
      {
        break;
      }

      if (childNode.Style.PositionType == PositionType.Absolute)
      {
        continue;
      }

      if (AlignUtils.ResolveChildAlignment(node, childNode) == Align.Baseline ||
          childNode.IsReferenceBaseline)
      {
        baselineChildNode = childNode;
        break;
      }

      if (baselineChildNode is null)
      {
        baselineChildNode = childNode;
      }
    }

    if (baselineChildNode is null)
    {
      return node.Layout.GetMeasuredDimension(Dimension.Height);
    }

    float childBaseline = CalculateBaseline(baselineChildNode);
    return childBaseline + baselineChildNode.Layout.GetPosition(PhysicalEdge.Top);
  }

  /// <summary>
  /// Determines whether any of the children of this node participate in baseline alignment.
  /// </summary>
  /// <param name="node">The node to check.</param>
  /// <returns>True if any children participate in baseline alignment.</returns>
  public static bool IsBaselineLayout(Node node)
  {
    ArgumentNullException.ThrowIfNull(node);

    if (node.Style.FlexDirection.IsColumn())
    {
      return false;
    }

    if (node.Style.AlignItems == Align.Baseline)
    {
      return true;
    }

    foreach (Node childNode in node.LayoutLayoutableChildren)
    {
      if (childNode.Style.PositionType != PositionType.Absolute &&
          childNode.Style.AlignSelf == Align.Baseline)
      {
        return true;
      }
    }

    return false;
  }
}
