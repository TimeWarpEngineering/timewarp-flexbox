#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Original C++ source: yoga/algorithm/FlexLine.h, yoga/algorithm/FlexLine.cpp
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
#endregion

namespace TimeWarp.Flexbox;

/// <summary>
/// Running layout state for a flex line during layout calculation.
/// </summary>
internal struct FlexLineRunningLayout : IEquatable<FlexLineRunningLayout>
{
  /// <summary>
  /// Total flex grow factors of flex items which are to be laid in the current
  /// line. This is decremented as free space is distributed.
  /// </summary>
  public float TotalFlexGrowFactors { get; set; }

  /// <summary>
  /// Total flex shrink factors of flex items which are to be laid in the current
  /// line. This is decremented as free space is distributed.
  /// </summary>
  public float TotalFlexShrinkScaledFactors { get; set; }

  /// <summary>
  /// The amount of available space within inner dimensions of the line which may
  /// still be distributed.
  /// </summary>
  public float RemainingFreeSpace { get; set; }

  /// <summary>
  /// The size of the mainDim for the row after considering size, padding, margin
  /// and border of flex items. This is used to calculate maxLineDim after going
  /// through all the rows to decide on the main axis size of owner.
  /// </summary>
  public float MainDim { get; set; }

  /// <summary>
  /// The size of the crossDim for the row after considering size, padding,
  /// margin and border of flex items. Used for calculating containers crossSize.
  /// </summary>
  public float CrossDim { get; set; }

  /// <inheritdoc />
  public readonly bool Equals(FlexLineRunningLayout other)
  {
    return TotalFlexGrowFactors.Equals(other.TotalFlexGrowFactors) &&
           TotalFlexShrinkScaledFactors.Equals(other.TotalFlexShrinkScaledFactors) &&
           RemainingFreeSpace.Equals(other.RemainingFreeSpace) &&
           MainDim.Equals(other.MainDim) &&
           CrossDim.Equals(other.CrossDim);
  }

  /// <inheritdoc />
  public override readonly bool Equals(object? obj) => obj is FlexLineRunningLayout otherFlexLineRunningLayout && Equals(otherFlexLineRunningLayout);

  /// <inheritdoc />
  public override readonly int GetHashCode() =>
      HashCode.Combine(TotalFlexGrowFactors, TotalFlexShrinkScaledFactors, RemainingFreeSpace, MainDim, CrossDim);

  /// <summary>Equality operator.</summary>
  public static bool operator ==(FlexLineRunningLayout leftFlexLineRunningLayout, FlexLineRunningLayout rightFlexLineRunningLayout) => leftFlexLineRunningLayout.Equals(rightFlexLineRunningLayout);

  /// <summary>Inequality operator.</summary>
  public static bool operator !=(FlexLineRunningLayout leftFlexLineRunningLayout, FlexLineRunningLayout rightFlexLineRunningLayout) => !leftFlexLineRunningLayout.Equals(rightFlexLineRunningLayout);
}

/// <summary>
/// Represents a flex line containing items that flow together.
/// </summary>
internal sealed class FlexLine
{
  private readonly List<Node> InFlowItems = [];

  /// <summary>
  /// List of children which are part of the line flow. This means they are not
  /// positioned absolutely, or with `display: "none"`, and do not overflow the
  /// available dimensions.
  /// </summary>
  public ReadOnlyCollection<Node> ItemsInFlowReadOnlyCollection => InFlowItems.AsReadOnly();

  /// <summary>
  /// Accumulation of the dimensions and margin of all the children on the
  /// current line. This will be used in order to either set the dimensions of
  /// the node if none already exist or to compute the remaining space left for
  /// the flexible children.
  /// </summary>
  public float SizeConsumed { get; init; }

  /// <summary>
  /// Number of edges along the line flow with an auto margin.
  /// </summary>
  public int NumberOfAutoMargins { get; init; }

  /// <summary>
  /// Layout information about the line computed in steps after line-breaking.
  /// </summary>
  public FlexLineRunningLayout FlexLineRunningLayout { get; set; }

  /// <summary>
  /// The child that triggered the line break and needs to be processed in the next line.
  /// This is null if the line ended because we ran out of children or if it's the last line.
  /// </summary>
  /// <remarks>
  /// This property exists because the C# iterator pattern (MoveNext/Current) consumes items
  /// before we can determine if they fit on the current line. Unlike C++, where the iterator
  /// is advanced at the end of each loop iteration, C# advances at the beginning. When we
  /// detect that a child doesn't fit, we've already consumed it from the iterator.
  /// The calling code must check this property and process the pending child first when
  /// calculating the next line.
  /// </remarks>
  public Node? PendingChildNode { get; init; }

  /// <summary>
  /// Adds an item to the items in flow.
  /// </summary>
  internal void AddItemInFlow(Node node)
  {
    InFlowItems.Add(node);
  }

  /// <summary>
  /// Calculates where a line starting at a given index should break, returning
  /// information about the collective children on the line.
  /// </summary>
  /// <remarks>
  /// <para>
  /// This function assumes that all the children of node have their
  /// computedFlexBasis properly computed (To do this use
  /// computeFlexBasisForChildren function).
  /// </para>
  /// <para>
  /// Due to differences between C++ and C# iterator patterns, when a child triggers
  /// a line break, it is stored in the returned FlexLine's <see cref="PendingChildNode"/>
  /// property. The caller must pass this pending child to the next call via the
  /// <paramref name="pendingChildNode"/> parameter.
  /// </para>
  /// </remarks>
  /// <param name="node">The parent node.</param>
  /// <param name="ownerDirection">The owner's direction.</param>
  /// <param name="ownerWidth">The owner's width.</param>
  /// <param name="mainAxisOwnerSize">The main axis size of the owner.</param>
  /// <param name="availableInnerWidth">Available inner width.</param>
  /// <param name="availableInnerMainDim">Available inner main dimension.</param>
  /// <param name="enumerator">Iterator over layoutable children.</param>
  /// <param name="lineCount">The current line count.</param>
  /// <param name="pendingChildNode">A child from the previous line that didn't fit and needs to start this line.</param>
  /// <returns>A new FlexLine with the calculated line break.</returns>
  public static FlexLine CalculateFlexLine(
      Node node,
      Direction ownerDirection,
      float ownerWidth,
      float mainAxisOwnerSize,
      float availableInnerWidth,
      float availableInnerMainDim,
      ref LayoutableChildren<Node>.Enumerator enumerator,
      int lineCount,
      Node? pendingChildNode = null)
  {
    ArgumentNullException.ThrowIfNull(node);

    float sizeConsumed = 0.0f;
    float totalFlexGrowFactors = 0.0f;
    float totalFlexShrinkScaledFactors = 0.0f;
    int numberOfAutoMargins = 0;
    Node? firstElementInLineNode = null;
    List<Node> itemsInFlow = [];
    Node? childThatCausedBreakNode = null;

    float sizeConsumedIncludingMinConstraint = 0;
    Direction direction = node.ResolveDirection(ownerDirection);
    FlexDirection mainAxisFlexDirection = node.Style.FlexDirection.ResolveDirection(direction);
    bool isNodeFlexWrap = node.Style.FlexWrap != Wrap.NoWrap;
    float gap = node.Style.ComputeGapForAxis(mainAxisFlexDirection, availableInnerMainDim);

    // Helper function to process a single child
    bool ProcessChild(Node child)
    {
      if (child.Style.Display == Display.None ||
          child.Style.PositionType == PositionType.Absolute)
      {
        return true; // Continue to next child
      }

      if (firstElementInLineNode is null)
      {
        firstElementInLineNode = child;
      }

      if (child.Style.FlexStartMarginIsAuto(mainAxisFlexDirection, ownerDirection))
      {
        numberOfAutoMargins++;
      }

      if (child.Style.FlexEndMarginIsAuto(mainAxisFlexDirection, ownerDirection))
      {
        numberOfAutoMargins++;
      }

      child.LineIndex = lineCount;
      float childMarginMainAxis = child.Style.ComputeMarginForAxis(mainAxisFlexDirection, availableInnerWidth);
      float childLeadingGapMainAxis = child == firstElementInLineNode ? 0.0f : gap;
      float flexBasisWithMinAndMaxConstraints =
          BoundAxis.BoundAxisWithinMinAndMax(
              child,
              direction,
              mainAxisFlexDirection,
              child.Layout.ComputedFlexBasis,
              mainAxisOwnerSize,
              ownerWidth).Unwrap();

      // If this is a multi-line flow and this item pushes us over the available
      // size, we've hit the end of the current line. Break out of the loop and
      // lay out the current line.
      if (sizeConsumedIncludingMinConstraint + flexBasisWithMinAndMaxConstraints +
              childMarginMainAxis + childLeadingGapMainAxis >
              availableInnerMainDim &&
          isNodeFlexWrap && itemsInFlow.Count > 0)
      {
        // Store this child to be processed in the next line
        childThatCausedBreakNode = child;
        return false; // Stop processing
      }

      sizeConsumedIncludingMinConstraint += flexBasisWithMinAndMaxConstraints +
          childMarginMainAxis + childLeadingGapMainAxis;
      sizeConsumed += flexBasisWithMinAndMaxConstraints + childMarginMainAxis +
          childLeadingGapMainAxis;

      if (child.IsNodeFlexible())
      {
        totalFlexGrowFactors += child.ResolveFlexGrow();

        // Unlike the grow factor, the shrink factor is scaled relative to the
        // child dimension.
        totalFlexShrinkScaledFactors += -child.ResolveFlexShrink() *
            child.Layout.ComputedFlexBasis.Unwrap();
      }

      itemsInFlow.Add(child);
      return true; // Continue to next child
    }

    // First, process the pending child from the previous line if any
    if (pendingChildNode is not null)
    {
      if (!ProcessChild(pendingChildNode))
      {
        // The pending child itself caused a break (shouldn't happen normally,
        // but handle it for robustness)
        goto Finalize;
      }
    }

    // Add items to the current line until it's full or we run out of items.
    while (enumerator.MoveNext())
    {
      Node childNode = enumerator.Current;
      if (!ProcessChild(childNode))
      {
        break;
      }
    }

  Finalize:
    // The total flex factor needs to be floored to 1.
    if (totalFlexGrowFactors is > 0 and < 1)
    {
      totalFlexGrowFactors = 1;
    }

    // The total flex shrink factor needs to be floored to 1.
    if (totalFlexShrinkScaledFactors is > 0 and < 1)
    {
      totalFlexShrinkScaledFactors = 1;
    }

    FlexLine flexLine = new()
    {
      SizeConsumed = sizeConsumed,
      NumberOfAutoMargins = numberOfAutoMargins,
      PendingChildNode = childThatCausedBreakNode,
      FlexLineRunningLayout = new FlexLineRunningLayout
      {
        TotalFlexGrowFactors = totalFlexGrowFactors,
        TotalFlexShrinkScaledFactors = totalFlexShrinkScaledFactors
      }
    };

    // Copy items to the result's internal list
    foreach (Node itemNode in itemsInFlow)
    {
      flexLine.AddItemInFlow(itemNode);
    }

    return flexLine;
  }
}
