#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Tests for FlexBasis calculation functions.
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
#endregion

namespace TimeWarp.Flexbox.Tests.Algorithm;

using FlexNode = TimeWarp.Flexbox.Node;

/// <summary>
/// Tests for <see cref="FlexBasis"/> class.
/// </summary>
public sealed class FlexBasisTests : IDisposable
{
  /// <summary>
  /// Mock implementation of calculateLayoutInternal for testing.
  /// Sets measured dimensions based on the sizing modes.
  /// </summary>
  private static bool MockCalculateLayoutInternal(
      FlexNode node,
      float availableWidth,
      float availableHeight,
      Direction ownerDirection,
      SizingMode widthSizingMode,
      SizingMode heightSizingMode,
      float ownerWidth,
      float ownerHeight,
      bool performLayout,
      LayoutPassReason layoutPassReason,
      LayoutData layoutMarkerLayoutData,
      int depth,
      uint generationCount)
  {
    // Simple mock: use available dimensions if in StretchFit, otherwise use a default size
    float width = widthSizingMode == SizingMode.StretchFit ? availableWidth : 50;
    float height = heightSizingMode == SizingMode.StretchFit ? availableHeight : 50;

    // Handle undefined dimensions
    if (Comparison.IsUndefined(width))
    {
      width = 50;
    }

    if (Comparison.IsUndefined(height))
    {
      height = 50;
    }

    node.SetLayoutMeasuredDimension(width, Dimension.Width);
    node.SetLayoutMeasuredDimension(height, Dimension.Height);

    layoutMarkerLayoutData.Measures++;
    return true;
  }

  public FlexBasisTests()
  {
    // Set up the mock delegate before each test
    FlexBasis.CalculateLayoutInternalFunc = MockCalculateLayoutInternal;
  }

  public void Dispose()
  {
    // Clean up the delegate after each test
    FlexBasis.CalculateLayoutInternalFunc = null;
    GC.SuppressFinalize(this);
  }

  #region ComputeFlexBasisForChild Tests

  public void ComputeFlexBasisForChildShouldThrowForNullNode()
  {
    FlexNode childNode = new();
    LayoutData layoutData = new();

    Should.Throw<ArgumentNullException>(() =>
        FlexBasis.ComputeFlexBasisForChild(
            null!,
            childNode,
            100,
            SizingMode.StretchFit,
            100,
            100,
            100,
            SizingMode.StretchFit,
            Direction.LTR,
            layoutData,
            0,
            1));
  }

  public void ComputeFlexBasisForChildShouldThrowForNullChild()
  {
    FlexNode node = new();
    LayoutData layoutData = new();

    Should.Throw<ArgumentNullException>(() =>
        FlexBasis.ComputeFlexBasisForChild(
            node,
            null!,
            100,
            SizingMode.StretchFit,
            100,
            100,
            100,
            SizingMode.StretchFit,
            Direction.LTR,
            layoutData,
            0,
            1));
  }

  public void ComputeFlexBasisForChildShouldThrowForNullLayoutData()
  {
    FlexNode node = new();
    FlexNode childNode = new();

    Should.Throw<ArgumentNullException>(() =>
        FlexBasis.ComputeFlexBasisForChild(
            node,
            childNode,
            100,
            SizingMode.StretchFit,
            100,
            100,
            100,
            SizingMode.StretchFit,
            Direction.LTR,
            null!,
            0,
            1));
  }

  public void ComputeFlexBasisForChildShouldUseExplicitFlexBasis()
  {
    FlexNode node = new();
    node.Style.FlexDirection = FlexDirection.Row;

    FlexNode childNode = new();
    childNode.Style.FlexBasis = StyleSizeLength.Points(75);
    node.InsertChild(childNode, 0);
    childNode.Owner = node;

    LayoutData layoutData = new();

    FlexBasis.ComputeFlexBasisForChild(
        node,
        childNode,
        200, // width
        SizingMode.StretchFit,
        100, // height
        200, // ownerWidth
        100, // ownerHeight
        SizingMode.StretchFit,
        Direction.LTR,
        layoutData,
        0,
        1);

    childNode.Layout.ComputedFlexBasis.IsDefined.ShouldBeTrue();
    childNode.Layout.ComputedFlexBasis.Unwrap().ShouldBe(75);
  }

  public void ComputeFlexBasisForChildShouldUseDefiniteWidthForRowDirection()
  {
    FlexNode node = new();
    node.Style.FlexDirection = FlexDirection.Row;

    FlexNode childNode = new();
    childNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(80));
    node.InsertChild(childNode, 0);
    childNode.Owner = node;
    childNode.ProcessDimensions();

    LayoutData layoutData = new();

    FlexBasis.ComputeFlexBasisForChild(
        node,
        childNode,
        200,
        SizingMode.StretchFit,
        100,
        200,
        100,
        SizingMode.StretchFit,
        Direction.LTR,
        layoutData,
        0,
        1);

    childNode.Layout.ComputedFlexBasis.IsDefined.ShouldBeTrue();
    childNode.Layout.ComputedFlexBasis.Unwrap().ShouldBe(80);
  }

  public void ComputeFlexBasisForChildShouldUseDefiniteHeightForColumnDirection()
  {
    FlexNode node = new();
    node.Style.FlexDirection = FlexDirection.Column;

    FlexNode childNode = new();
    childNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(60));
    node.InsertChild(childNode, 0);
    childNode.Owner = node;
    childNode.ProcessDimensions();

    LayoutData layoutData = new();

    FlexBasis.ComputeFlexBasisForChild(
        node,
        childNode,
        200,
        SizingMode.StretchFit,
        100,
        200,
        100,
        SizingMode.StretchFit,
        Direction.LTR,
        layoutData,
        0,
        1);

    childNode.Layout.ComputedFlexBasis.IsDefined.ShouldBeTrue();
    childNode.Layout.ComputedFlexBasis.Unwrap().ShouldBe(60);
  }

  public void ComputeFlexBasisForChildShouldMeasureWhenAutoFlexBasis()
  {
    FlexNode node = new();
    node.Style.FlexDirection = FlexDirection.Row;

    FlexNode childNode = new();
    // FlexBasis is Auto by default, no width/height set
    node.InsertChild(childNode, 0);
    childNode.Owner = node;
    childNode.ProcessDimensions();

    LayoutData layoutData = new();

    FlexBasis.ComputeFlexBasisForChild(
        node,
        childNode,
        float.NaN, // undefined width
        SizingMode.MaxContent,
        float.NaN, // undefined height
        200,
        100,
        SizingMode.MaxContent,
        Direction.LTR,
        layoutData,
        0,
        1);

    // The mock sets 50 as the default measured dimension
    childNode.Layout.ComputedFlexBasis.IsDefined.ShouldBeTrue();
    childNode.Layout.ComputedFlexBasis.Unwrap().ShouldBe(50);
    layoutData.Measures.ShouldBe(1);
  }

  public void ComputeFlexBasisForChildShouldSetGenerationCount()
  {
    FlexNode node = new();
    node.Style.FlexDirection = FlexDirection.Row;

    FlexNode childNode = new();
    childNode.Style.FlexBasis = StyleSizeLength.Points(100);
    node.InsertChild(childNode, 0);
    childNode.Owner = node;

    LayoutData layoutData = new();
    uint generationCount = 42;

    FlexBasis.ComputeFlexBasisForChild(
        node,
        childNode,
        200,
        SizingMode.StretchFit,
        100,
        200,
        100,
        SizingMode.StretchFit,
        Direction.LTR,
        layoutData,
        0,
        generationCount);

    childNode.Layout.ComputedFlexBasisGeneration.ShouldBe(generationCount);
  }

  public void ComputeFlexBasisForChildShouldHandlePercentageFlexBasis()
  {
    FlexNode node = new();
    node.Style.FlexDirection = FlexDirection.Row;

    FlexNode childNode = new();
    childNode.Style.FlexBasis = StyleSizeLength.Percent(50);
    node.InsertChild(childNode, 0);
    childNode.Owner = node;

    LayoutData layoutData = new();

    FlexBasis.ComputeFlexBasisForChild(
        node,
        childNode,
        200, // width
        SizingMode.StretchFit,
        100, // height
        200, // ownerWidth (used for percentage calculation)
        100, // ownerHeight
        SizingMode.StretchFit,
        Direction.LTR,
        layoutData,
        0,
        1);

    childNode.Layout.ComputedFlexBasis.IsDefined.ShouldBeTrue();
    // 50% of 200 = 100
    childNode.Layout.ComputedFlexBasis.Unwrap().ShouldBe(100);
  }

  public void ComputeFlexBasisForChildShouldRespectMinPaddingAndBorder()
  {
    FlexNode node = new();
    node.Style.FlexDirection = FlexDirection.Row;

    FlexNode childNode = new();
    childNode.Style.FlexBasis = StyleSizeLength.Points(10); // Small flex basis
    childNode.Style.SetPadding(Edge.Left, StyleLength.Points(15));
    childNode.Style.SetPadding(Edge.Right, StyleLength.Points(15));
    childNode.Style.SetBorder(Edge.Left, StyleLength.Points(5));
    childNode.Style.SetBorder(Edge.Right, StyleLength.Points(5));
    // Total padding + border = 40
    node.InsertChild(childNode, 0);
    childNode.Owner = node;

    LayoutData layoutData = new();

    FlexBasis.ComputeFlexBasisForChild(
        node,
        childNode,
        200,
        SizingMode.StretchFit,
        100,
        200,
        100,
        SizingMode.StretchFit,
        Direction.LTR,
        layoutData,
        0,
        1);

    // Flex basis should be at least padding + border = 40
    childNode.Layout.ComputedFlexBasis.IsDefined.ShouldBeTrue();
    childNode.Layout.ComputedFlexBasis.Unwrap().ShouldBeGreaterThanOrEqualTo(40);
  }

  #endregion

  #region ComputeFlexBasisForChildren Tests

  public void ComputeFlexBasisForChildrenShouldThrowForNullNode()
  {
    LayoutData layoutData = new();

    Should.Throw<ArgumentNullException>(() =>
        FlexBasis.ComputeFlexBasisForChildren(
            null!,
            200,
            100,
            SizingMode.StretchFit,
            SizingMode.StretchFit,
            Direction.LTR,
            FlexDirection.Row,
            false,
            layoutData,
            0,
            1));
  }

  public void ComputeFlexBasisForChildrenShouldThrowForNullLayoutData()
  {
    FlexNode node = new();

    Should.Throw<ArgumentNullException>(() =>
        FlexBasis.ComputeFlexBasisForChildren(
            node,
            200,
            100,
            SizingMode.StretchFit,
            SizingMode.StretchFit,
            Direction.LTR,
            FlexDirection.Row,
            false,
            null!,
            0,
            1));
  }

  public void ComputeFlexBasisForChildrenShouldReturnZeroForNodeWithNoChildren()
  {
    FlexNode node = new();
    LayoutData layoutData = new();

    float result = FlexBasis.ComputeFlexBasisForChildren(
        node,
        200,
        100,
        SizingMode.StretchFit,
        SizingMode.StretchFit,
        Direction.LTR,
        FlexDirection.Row,
        false,
        layoutData,
        0,
        1);

    result.ShouldBe(0);
  }

  public void ComputeFlexBasisForChildrenShouldComputeTotalOuterFlexBasis()
  {
    FlexNode node = new();
    node.Style.FlexDirection = FlexDirection.Row;

    // Add three children with different flex basis values
    FlexNode child1Node = new();
    child1Node.Style.FlexBasis = StyleSizeLength.Points(50);
    node.InsertChild(child1Node, 0);
    child1Node.Owner = node;

    FlexNode child2Node = new();
    child2Node.Style.FlexBasis = StyleSizeLength.Points(75);
    node.InsertChild(child2Node, 1);
    child2Node.Owner = node;

    FlexNode child3Node = new();
    child3Node.Style.FlexBasis = StyleSizeLength.Points(25);
    node.InsertChild(child3Node, 2);
    child3Node.Owner = node;

    LayoutData layoutData = new();

    float result = FlexBasis.ComputeFlexBasisForChildren(
        node,
        300,
        100,
        SizingMode.StretchFit,
        SizingMode.StretchFit,
        Direction.LTR,
        FlexDirection.Row,
        false,
        layoutData,
        0,
        1);

    // Total should be 50 + 75 + 25 = 150 (plus any margins, which are 0)
    result.ShouldBe(150);
  }

  public void ComputeFlexBasisForChildrenShouldSkipDisplayNoneChildren()
  {
    FlexNode node = new();
    node.Style.FlexDirection = FlexDirection.Row;

    FlexNode child1Node = new();
    child1Node.Style.FlexBasis = StyleSizeLength.Points(50);
    node.InsertChild(child1Node, 0);
    child1Node.Owner = node;

    FlexNode hiddenChildNode = new();
    hiddenChildNode.Style.Display = Display.None;
    hiddenChildNode.Style.FlexBasis = StyleSizeLength.Points(100);
    node.InsertChild(hiddenChildNode, 1);
    hiddenChildNode.Owner = node;

    FlexNode child2Node = new();
    child2Node.Style.FlexBasis = StyleSizeLength.Points(50);
    node.InsertChild(child2Node, 2);
    child2Node.Owner = node;

    LayoutData layoutData = new();

    float result = FlexBasis.ComputeFlexBasisForChildren(
        node,
        300,
        100,
        SizingMode.StretchFit,
        SizingMode.StretchFit,
        Direction.LTR,
        FlexDirection.Row,
        false,
        layoutData,
        0,
        1);

    // Hidden child should be skipped: 50 + 50 = 100
    result.ShouldBe(100);
  }

  public void ComputeFlexBasisForChildrenShouldSkipAbsolutePositionedChildren()
  {
    FlexNode node = new();
    node.Style.FlexDirection = FlexDirection.Row;

    FlexNode child1Node = new();
    child1Node.Style.FlexBasis = StyleSizeLength.Points(50);
    node.InsertChild(child1Node, 0);
    child1Node.Owner = node;

    FlexNode absoluteChildNode = new();
    absoluteChildNode.Style.PositionType = PositionType.Absolute;
    absoluteChildNode.Style.FlexBasis = StyleSizeLength.Points(100);
    node.InsertChild(absoluteChildNode, 1);
    absoluteChildNode.Owner = node;

    FlexNode child2Node = new();
    child2Node.Style.FlexBasis = StyleSizeLength.Points(50);
    node.InsertChild(child2Node, 2);
    child2Node.Owner = node;

    LayoutData layoutData = new();

    float result = FlexBasis.ComputeFlexBasisForChildren(
        node,
        300,
        100,
        SizingMode.StretchFit,
        SizingMode.StretchFit,
        Direction.LTR,
        FlexDirection.Row,
        false,
        layoutData,
        0,
        1);

    // Absolute child should be skipped: 50 + 50 = 100
    result.ShouldBe(100);
  }

  public void ComputeFlexBasisForChildrenShouldApplySingleFlexChildOptimization()
  {
    FlexNode node = new();
    node.Style.FlexDirection = FlexDirection.Row;

    // Single flexible child with both grow and shrink
    FlexNode flexChildNode = new();
    flexChildNode.Style.FlexGrow = new FloatOptional(1.0f);
    flexChildNode.Style.FlexShrink = new FloatOptional(1.0f);
    flexChildNode.Style.FlexBasis = StyleSizeLength.Points(100);
    node.InsertChild(flexChildNode, 0);
    flexChildNode.Owner = node;

    LayoutData layoutData = new();

    FlexBasis.ComputeFlexBasisForChildren(
        node,
        300,
        100,
        SizingMode.StretchFit,
        SizingMode.StretchFit,
        Direction.LTR,
        FlexDirection.Row,
        false,
        layoutData,
        0,
        1);

    // Single flex child optimization should set flex basis to 0
    flexChildNode.Layout.ComputedFlexBasis.IsDefined.ShouldBeTrue();
    flexChildNode.Layout.ComputedFlexBasis.Unwrap().ShouldBe(0);
  }

  public void ComputeFlexBasisForChildrenShouldNotApplySingleFlexChildOptimizationWithMultipleFlexChildren()
  {
    FlexNode node = new();
    node.Style.FlexDirection = FlexDirection.Row;

    // Two flexible children - optimization should not apply
    FlexNode flexChild1Node = new();
    flexChild1Node.Style.FlexGrow = new FloatOptional(1.0f);
    flexChild1Node.Style.FlexShrink = new FloatOptional(1.0f);
    flexChild1Node.Style.FlexBasis = StyleSizeLength.Points(50);
    node.InsertChild(flexChild1Node, 0);
    flexChild1Node.Owner = node;

    FlexNode flexChild2Node = new();
    flexChild2Node.Style.FlexGrow = new FloatOptional(1.0f);
    flexChild2Node.Style.FlexShrink = new FloatOptional(1.0f);
    flexChild2Node.Style.FlexBasis = StyleSizeLength.Points(50);
    node.InsertChild(flexChild2Node, 1);
    flexChild2Node.Owner = node;

    LayoutData layoutData = new();

    FlexBasis.ComputeFlexBasisForChildren(
        node,
        300,
        100,
        SizingMode.StretchFit,
        SizingMode.StretchFit,
        Direction.LTR,
        FlexDirection.Row,
        false,
        layoutData,
        0,
        1);

    // Multiple flex children - optimization should NOT apply
    // Each should use its explicit flex basis
    flexChild1Node.Layout.ComputedFlexBasis.Unwrap().ShouldBe(50);
    flexChild2Node.Layout.ComputedFlexBasis.Unwrap().ShouldBe(50);
  }

  public void ComputeFlexBasisForChildrenShouldIncludeMargins()
  {
    FlexNode node = new();
    node.Style.FlexDirection = FlexDirection.Row;

    FlexNode childNode = new();
    childNode.Style.FlexBasis = StyleSizeLength.Points(100);
    childNode.Style.SetMargin(Edge.Left, StyleLength.Points(10));
    childNode.Style.SetMargin(Edge.Right, StyleLength.Points(10));
    node.InsertChild(childNode, 0);
    childNode.Owner = node;

    LayoutData layoutData = new();

    float result = FlexBasis.ComputeFlexBasisForChildren(
        node,
        300,
        100,
        SizingMode.StretchFit,
        SizingMode.StretchFit,
        Direction.LTR,
        FlexDirection.Row,
        false,
        layoutData,
        0,
        1);

    // FlexBasis (100) + left margin (10) + right margin (10) = 120
    result.ShouldBe(120);
  }

  public void ComputeFlexBasisForChildrenShouldZeroOutDisplayNoneChildLayout()
  {
    FlexNode node = new();
    node.Style.FlexDirection = FlexDirection.Row;

    FlexNode hiddenChildNode = new();
    hiddenChildNode.Style.Display = Display.None;
    hiddenChildNode.Style.FlexBasis = StyleSizeLength.Points(100);
    node.InsertChild(hiddenChildNode, 0);
    hiddenChildNode.Owner = node;

    // Pre-set some layout values
    hiddenChildNode.SetLayoutMeasuredDimension(500, Dimension.Width);
    hiddenChildNode.SetLayoutMeasuredDimension(500, Dimension.Height);

    LayoutData layoutData = new();

    // display:none children are only mutated during layout passes (C++ guards
    // zeroOutLayoutRecursively with performLayout to avoid leaking hasNewLayout
    // from measure-only passes)
    FlexBasis.ComputeFlexBasisForChildren(
        node,
        300,
        100,
        SizingMode.StretchFit,
        SizingMode.StretchFit,
        Direction.LTR,
        FlexDirection.Row,
        true,
        layoutData,
        0,
        1);

    // Display:none children get their layout fully reset (measured dimensions
    // become undefined) with layout dimensions pinned at zero
    Comparison.IsUndefined(hiddenChildNode.Layout.GetMeasuredDimension(Dimension.Width)).ShouldBeTrue();
    Comparison.IsUndefined(hiddenChildNode.Layout.GetMeasuredDimension(Dimension.Height)).ShouldBeTrue();
    hiddenChildNode.Layout.GetDimension(Dimension.Width).ShouldBe(0f);
    hiddenChildNode.Layout.GetDimension(Dimension.Height).ShouldBe(0f);
    hiddenChildNode.HasNewLayout.ShouldBeTrue();
  }

  public void ComputeFlexBasisForChildrenShouldWorkWithColumnDirection()
  {
    FlexNode node = new();
    node.Style.FlexDirection = FlexDirection.Column;

    FlexNode child1Node = new();
    child1Node.Style.FlexBasis = StyleSizeLength.Points(40);
    node.InsertChild(child1Node, 0);
    child1Node.Owner = node;

    FlexNode child2Node = new();
    child2Node.Style.FlexBasis = StyleSizeLength.Points(60);
    node.InsertChild(child2Node, 1);
    child2Node.Owner = node;

    LayoutData layoutData = new();

    float result = FlexBasis.ComputeFlexBasisForChildren(
        node,
        100, // width
        200, // height
        SizingMode.StretchFit,
        SizingMode.StretchFit,
        Direction.LTR,
        FlexDirection.Column, // main axis is vertical
        false,
        layoutData,
        0,
        1);

    result.ShouldBe(100); // 40 + 60
  }

  #endregion

  #region Edge Case Tests

  public void ComputeFlexBasisForChildShouldThrowWhenDelegateNotSet()
  {
    // Remove the delegate
    FlexBasis.CalculateLayoutInternalFunc = null;

    FlexNode node = new();
    node.Style.FlexDirection = FlexDirection.Row;

    FlexNode childNode = new();
    // No explicit flex basis or dimensions - will need to measure
    node.InsertChild(childNode, 0);
    childNode.Owner = node;
    childNode.ProcessDimensions();

    LayoutData layoutData = new();

    // Should throw because delegate is null and measurement is needed
    Should.Throw<YogaAssertException>(() =>
        FlexBasis.ComputeFlexBasisForChild(
            node,
            childNode,
            float.NaN,
            SizingMode.MaxContent,
            float.NaN,
            200,
            100,
            SizingMode.MaxContent,
            Direction.LTR,
            layoutData,
            0,
            1));
  }

  public void ComputeFlexBasisForChildShouldHandleRTLDirection()
  {
    FlexNode node = new();
    node.Style.FlexDirection = FlexDirection.Row;

    FlexNode childNode = new();
    childNode.Style.FlexBasis = StyleSizeLength.Points(100);
    node.InsertChild(childNode, 0);
    childNode.Owner = node;

    LayoutData layoutData = new();

    FlexBasis.ComputeFlexBasisForChild(
        node,
        childNode,
        200,
        SizingMode.StretchFit,
        100,
        200,
        100,
        SizingMode.StretchFit,
        Direction.RTL,
        layoutData,
        0,
        1);

    childNode.Layout.ComputedFlexBasis.IsDefined.ShouldBeTrue();
    childNode.Layout.ComputedFlexBasis.Unwrap().ShouldBe(100);
  }

  public void ComputeFlexBasisForChildShouldHandleAspectRatio()
  {
    FlexNode node = new();
    node.Style.FlexDirection = FlexDirection.Column; // Main axis is vertical

    FlexNode childNode = new();
    childNode.Style.AspectRatio = new FloatOptional(2.0f); // width = 2 * height
    childNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100));
    node.InsertChild(childNode, 0);
    childNode.Owner = node;
    childNode.ProcessDimensions();

    LayoutData layoutData = new();

    FlexBasis.ComputeFlexBasisForChild(
        node,
        childNode,
        200, // available width
        SizingMode.StretchFit,
        300, // available height
        200,
        300,
        SizingMode.StretchFit,
        Direction.LTR,
        layoutData,
        0,
        1);

    // With column direction and width set, the flex basis should be derived from aspect ratio
    childNode.Layout.ComputedFlexBasis.IsDefined.ShouldBeTrue();
  }

  #endregion
}
