#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Original C++ source: yoga/algorithm/Baseline.h, yoga/algorithm/Baseline.cpp
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
#endregion

#region Design
// - CalculateBaseline: a custom baseline function wins. Otherwise the baseline comes from the first
//   child on the first line that aligns to baseline or is the reference baseline, falling back to the
//   first non-absolute child, and finally to the measured height. Absolute children are skipped.
// - IsBaselineLayout: always false for column containers, because baseline alignment is a row concept.
#endregion

namespace TimeWarp.Flexbox;

internal static class Baseline
{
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
