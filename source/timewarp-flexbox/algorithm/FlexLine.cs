#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Original C++ source: yoga/algorithm/FlexLine.h, yoga/algorithm/FlexLine.cpp
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
#endregion

#region Design
// Ports yoga/algorithm/FlexLine.cpp.
// - FlexLineRunningLayout: grow and shrink-scaled factor totals are decremented as free space is distributed.
//   MainDim and CrossDim include margin, padding and border of the items; MainDim feeds the owner's main size.
// - FlexLine.ItemsInFlow: children that are not absolutely positioned, not display none, and do not overflow the line.
// - FlexLine.SizeConsumed: dimensions plus margins of the line's children, used to size the node or compute remaining space.
// - FlexLine.PendingChildNode: the C# enumerator consumes a child before it is known to fit, unlike the C++ iterator that
//   advances at the end of each iteration. The child that broke the line is returned here and the caller must pass it back
//   as pendingChildNode on the next call so it starts the next line.
// - CalculateFlexLine: assumes every child already has its computed flex basis. A multi-line container breaks when an item
//   would exceed the available main size. Shrink factors are scaled by the child's flex basis, unlike grow factors.
//   Total grow and shrink factors between 0 and 1 are floored to 1 so a fractional total does not under-fill the line.
#endregion

namespace TimeWarp.Flexbox;

internal enum FlexFactorInUse
{
  None,
  Grow,
  Shrink
}

internal struct FlexLineRunningLayout
{
  public FlexFactorInUse FlexFactorInUse { get; set; }

  public float TotalFlexGrowFactors { get; set; }

  public float TotalFlexShrinkScaledFactors { get; set; }

  public float RemainingFreeSpace { get; set; }

  public float MainDim { get; set; }

  public float CrossDim { get; set; }
}

internal sealed class FlexLine
{
  public List<Node> ItemsInFlow { get; } = [];

  public float SizeConsumed { get; private set; }

  public int NumberOfAutoMargins { get; private set; }

  public FlexLineRunningLayout FlexLineRunningLayout;

  public Node? PendingChildNode { get; private set; }

  public static FlexLine CalculateFlexLine(
      Node node,
      Direction ownerDirection,
      float ownerWidth,
      float mainAxisOwnerSize,
      float availableInnerWidth,
      float availableInnerMainDim,
      ref LayoutableChildren.Enumerator enumerator,
      int lineCount,
      Node? pendingChildNode = null)
  {
    float sizeConsumed = 0.0f;
    float totalFlexGrowFactors = 0.0f;
    float totalFlexShrinkScaledFactors = 0.0f;
    int numberOfAutoMargins = 0;
    Node? firstElementInLineNode = null;
    FlexLine flexLine = new();

    float sizeConsumedIncludingMinConstraint = 0;
    Direction direction = node.ResolveDirection(ownerDirection);
    FlexDirection mainAxisFlexDirection = node.Style.FlexDirection.ResolveDirection(direction);
    bool isNodeFlexWrap = node.Style.FlexWrap != Wrap.NoWrap;
    float gap = node.Style.ComputeGapForAxis(mainAxisFlexDirection, availableInnerMainDim);

    while (pendingChildNode is not null || enumerator.MoveNext())
    {
      Node childNode = pendingChildNode ?? enumerator.Current;
      pendingChildNode = null;

      if (childNode.Style.Display == Display.None ||
          childNode.Style.PositionType == PositionType.Absolute)
      {
        continue;
      }

      if (firstElementInLineNode is null)
      {
        firstElementInLineNode = childNode;
      }

      if (childNode.Style.FlexStartMarginIsAuto(mainAxisFlexDirection, ownerDirection))
      {
        numberOfAutoMargins++;
      }

      if (childNode.Style.FlexEndMarginIsAuto(mainAxisFlexDirection, ownerDirection))
      {
        numberOfAutoMargins++;
      }

      childNode.LineIndex = lineCount;
      float childMarginMainAxis = childNode.Style.ComputeMarginForAxis(mainAxisFlexDirection, availableInnerWidth);
      float childLeadingGapMainAxis = childNode == firstElementInLineNode ? 0.0f : gap;
      float flexBasisWithMinAndMaxConstraints =
          BoundAxis.BoundAxisWithinMinAndMax(
              childNode,
              direction,
              mainAxisFlexDirection,
              childNode.Layout.ComputedFlexBasis,
              mainAxisOwnerSize,
              ownerWidth).Unwrap();

      if (sizeConsumedIncludingMinConstraint + flexBasisWithMinAndMaxConstraints +
              childMarginMainAxis + childLeadingGapMainAxis >
              availableInnerMainDim &&
          isNodeFlexWrap && flexLine.ItemsInFlow.Count > 0)
      {
        flexLine.PendingChildNode = childNode;
        break;
      }

      sizeConsumedIncludingMinConstraint += flexBasisWithMinAndMaxConstraints +
          childMarginMainAxis + childLeadingGapMainAxis;
      sizeConsumed += flexBasisWithMinAndMaxConstraints + childMarginMainAxis +
          childLeadingGapMainAxis;

      if (childNode.IsNodeFlexible())
      {
        totalFlexGrowFactors += childNode.ResolveFlexGrow();

        totalFlexShrinkScaledFactors += -childNode.ResolveFlexShrink() *
            childNode.Layout.ComputedFlexBasis.Unwrap();
      }

      flexLine.ItemsInFlow.Add(childNode);
    }

    if (totalFlexGrowFactors is > 0 and < 1)
    {
      totalFlexGrowFactors = 1;
    }

    if (totalFlexShrinkScaledFactors is > 0 and < 1)
    {
      totalFlexShrinkScaledFactors = 1;
    }

    flexLine.SizeConsumed = sizeConsumed;
    flexLine.NumberOfAutoMargins = numberOfAutoMargins;
    flexLine.FlexLineRunningLayout.TotalFlexGrowFactors = totalFlexGrowFactors;
    flexLine.FlexLineRunningLayout.TotalFlexShrinkScaledFactors = totalFlexShrinkScaledFactors;
    return flexLine;
  }
}
