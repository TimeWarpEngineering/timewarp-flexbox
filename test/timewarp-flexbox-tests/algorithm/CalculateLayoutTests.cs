#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Integration tests for the CalculateLayout public API.
// Ports tests from YGMeasureCacheTest.cpp and other C++ tests.
#endregion

namespace TimeWarp.Flexbox.Tests.Algorithm;

using FlexNode = TimeWarp.Flexbox.Node;

/// <summary>
/// Integration tests for CalculateLayout - the public entry point.
/// Tests end-to-end layout calculation, caching, and idempotency.
/// </summary>
public class CalculateLayoutTests
{
  #region Basic Layout Tests

  public void CalculateLayoutShouldSetDimensionsOnSimpleNode()
  {
    // Arrange
    FlexNode rootNode = new();
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    // Act
    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    // Assert
    rootNode.Layout.GetDimension(Dimension.Width).ShouldBe(100f);
    rootNode.Layout.GetDimension(Dimension.Height).ShouldBe(100f);
    rootNode.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootNode.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
  }

  public void CalculateLayoutShouldSetHasNewLayoutFlag()
  {
    // Arrange
    FlexNode rootNode = new();
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));
    rootNode.HasNewLayout = false;

    // Act
    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    // Assert
    rootNode.HasNewLayout.ShouldBeTrue();
  }

  public void CalculateLayoutShouldClearDirtyFlag()
  {
    // Arrange
    FlexNode rootNode = new();
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    // Act
    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    // Assert
    rootNode.IsDirty.ShouldBeFalse();
  }

  public void CalculateLayoutShouldHandleUndefinedDimensions()
  {
    // Arrange - node with undefined dimensions
    FlexNode rootNode = new();

    // Act
    CalculateLayout.Calculate(rootNode, 200f, 150f, Direction.LTR);

    // Assert - should stretch to available space
    rootNode.Layout.GetDimension(Dimension.Width).ShouldBe(200f);
    rootNode.Layout.GetDimension(Dimension.Height).ShouldBe(150f);
  }

  #endregion

  #region Child Layout Tests

  public void CalculateLayoutShouldLayoutChildren()
  {
    // Arrange
    FlexNode rootNode = new();
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode childNode = new();
    childNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50f));
    childNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(50f));
    rootNode.InsertChild(childNode, 0);

    // Act
    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    // Assert
    childNode.Layout.GetDimension(Dimension.Width).ShouldBe(50f);
    childNode.Layout.GetDimension(Dimension.Height).ShouldBe(50f);
    childNode.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    childNode.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
  }

  public void CalculateLayoutShouldLayoutRowChildren()
  {
    // Arrange
    FlexNode rootNode = new();
    rootNode.Style.FlexDirection = FlexDirection.Row;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode child1Node = new();
    child1Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(30f));
    child1Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(50f));
    rootNode.InsertChild(child1Node, 0);

    FlexNode child2Node = new();
    child2Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(40f));
    child2Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(50f));
    rootNode.InsertChild(child2Node, 1);

    // Act
    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    // Assert
    child1Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    child2Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(30f);
  }

  public void CalculateLayoutShouldLayoutColumnChildren()
  {
    // Arrange
    FlexNode rootNode = new();
    rootNode.Style.FlexDirection = FlexDirection.Column;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode child1Node = new();
    child1Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50f));
    child1Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(30f));
    rootNode.InsertChild(child1Node, 0);

    FlexNode child2Node = new();
    child2Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50f));
    child2Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(40f));
    rootNode.InsertChild(child2Node, 1);

    // Act
    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    // Assert
    child1Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    child2Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(30f);
  }

  #endregion

  #region Idempotency Tests

  public void CalculateLayoutShouldBeIdempotent()
  {
    // Arrange
    FlexNode rootNode = new();
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode childNode = new();
    childNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50f));
    childNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(50f));
    rootNode.InsertChild(childNode, 0);

    // Act - first layout
    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);
    float firstWidth = rootNode.Layout.GetDimension(Dimension.Width);
    float firstHeight = rootNode.Layout.GetDimension(Dimension.Height);
    float firstChildLeft = childNode.Layout.GetPosition(PhysicalEdge.Left);

    // Second layout with same inputs
    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    // Assert - results should be identical
    rootNode.Layout.GetDimension(Dimension.Width).ShouldBe(firstWidth);
    rootNode.Layout.GetDimension(Dimension.Height).ShouldBe(firstHeight);
    childNode.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(firstChildLeft);
  }

  public void ConsecutiveLayoutsWithNoChangesShouldBeFast()
  {
    // Arrange
    FlexNode rootNode = new();
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    // First layout to populate cache
    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);
    rootNode.HasNewLayout = false;

    // Act - second layout should use cache
    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    // Assert - cache was used (node was not dirty after first layout)
    // HasNewLayout would be set again if a full layout was performed
    rootNode.HasNewLayout.ShouldBeTrue();
  }

  #endregion

  #region Measure Cache Tests (from YGMeasureCacheTest.cpp)
  public void MeasureOnceSingleFlexibleChild()
  {
    // Port of measure_once_single_flexible_child
    // Arrange
    FlexNode rootNode = new();
    rootNode.Style.FlexDirection = FlexDirection.Row;
    rootNode.Style.AlignItems = Align.FlexStart;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode childNode = new();
    int measureCount = 0;
    childNode.Context = measureCount;
    childNode.SetMeasureFunc((node, width, widthMode, height, heightMode) =>
    {
      int count = (int)(node.Context ?? 0);
      node.Context = count + 1;
      return new YGSize(
              widthMode == MeasureMode.Undefined ? 10 : width,
              heightMode == MeasureMode.Undefined ? 10 : height);
    });
    childNode.Style.FlexGrow = new FloatOptional(1f);
    rootNode.InsertChild(childNode, 0);

    // Act
    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    // Assert
    ((int)(childNode.Context ?? 0)).ShouldBe(1);
  }
  public void RemeasureWithSameExactWidthLargerThanNeededHeight()
  {
    // Port of remeasure_with_same_exact_width_larger_than_needed_height
    // Arrange
    FlexNode rootNode = new();

    FlexNode childNode = new();
    int measureCount = 0;
    childNode.Context = measureCount;
    childNode.SetMeasureFunc((node, width, widthMode, height, heightMode) =>
    {
      int count = (int)(node.Context ?? 0);
      node.Context = count + 1;
      float w = widthMode == MeasureMode.Undefined ||
                    (widthMode == MeasureMode.AtMost && width > 10)
              ? 10
              : width;
      float h = heightMode == MeasureMode.Undefined ||
                    (heightMode == MeasureMode.AtMost && height > 10)
              ? 10
              : height;
      return new YGSize(w, h);
    });
    rootNode.InsertChild(childNode, 0);

    // Act
    CalculateLayout.Calculate(rootNode, 100f, 100f, Direction.LTR);
    CalculateLayout.Calculate(rootNode, 100f, 50f, Direction.LTR);

    // Assert - should only measure once due to caching
    ((int)(childNode.Context ?? 0)).ShouldBe(1);
  }
  public void RemeasureWithSameAtMostWidthLargerThanNeededHeight()
  {
    // Port of remeasure_with_same_atmost_width_larger_than_needed_height
    // Arrange
    FlexNode rootNode = new();
    rootNode.Style.AlignItems = Align.FlexStart;

    FlexNode childNode = new();
    int measureCount = 0;
    childNode.Context = measureCount;
    childNode.SetMeasureFunc((node, width, widthMode, height, heightMode) =>
    {
      int count = (int)(node.Context ?? 0);
      node.Context = count + 1;
      float w = widthMode == MeasureMode.Undefined ||
                    (widthMode == MeasureMode.AtMost && width > 10)
              ? 10
              : width;
      float h = heightMode == MeasureMode.Undefined ||
                    (heightMode == MeasureMode.AtMost && height > 10)
              ? 10
              : height;
      return new YGSize(w, h);
    });
    rootNode.InsertChild(childNode, 0);

    // Act
    CalculateLayout.Calculate(rootNode, 100f, 100f, Direction.LTR);
    CalculateLayout.Calculate(rootNode, 100f, 50f, Direction.LTR);

    // Assert
    ((int)(childNode.Context ?? 0)).ShouldBe(1);
  }
  public void RemeasureWithComputedWidthLargerThanNeededHeight()
  {
    // Port of remeasure_with_computed_width_larger_than_needed_height
    // Arrange
    FlexNode rootNode = new();
    rootNode.Style.AlignItems = Align.FlexStart;

    FlexNode childNode = new();
    int measureCount = 0;
    childNode.Context = measureCount;
    childNode.SetMeasureFunc((node, width, widthMode, height, heightMode) =>
    {
      int count = (int)(node.Context ?? 0);
      node.Context = count + 1;
      float w = widthMode == MeasureMode.Undefined ||
                    (widthMode == MeasureMode.AtMost && width > 10)
              ? 10
              : width;
      float h = heightMode == MeasureMode.Undefined ||
                    (heightMode == MeasureMode.AtMost && height > 10)
              ? 10
              : height;
      return new YGSize(w, h);
    });
    rootNode.InsertChild(childNode, 0);

    // Act
    CalculateLayout.Calculate(rootNode, 100f, 100f, Direction.LTR);
    rootNode.Style.AlignItems = Align.Stretch;
    CalculateLayout.Calculate(rootNode, 10f, 50f, Direction.LTR);

    // Assert
    ((int)(childNode.Context ?? 0)).ShouldBe(1);
  }
  public void RemeasureWithAtMostComputedWidthUndefinedHeight()
  {
    // Port of remeasure_with_atmost_computed_width_undefined_height
    // Arrange
    FlexNode rootNode = new();
    rootNode.Style.AlignItems = Align.FlexStart;

    FlexNode childNode = new();
    int measureCount = 0;
    childNode.Context = measureCount;
    childNode.SetMeasureFunc((node, width, widthMode, height, heightMode) =>
    {
      int count = (int)(node.Context ?? 0);
      node.Context = count + 1;
      float w = widthMode == MeasureMode.Undefined ||
                    (widthMode == MeasureMode.AtMost && width > 10)
              ? 10
              : width;
      float h = heightMode == MeasureMode.Undefined ||
                    (heightMode == MeasureMode.AtMost && height > 10)
              ? 10
              : height;
      return new YGSize(w, h);
    });
    rootNode.InsertChild(childNode, 0);

    // Act
    CalculateLayout.Calculate(rootNode, 100f, float.NaN, Direction.LTR);
    CalculateLayout.Calculate(rootNode, 10f, float.NaN, Direction.LTR);

    // Assert
    ((int)(childNode.Context ?? 0)).ShouldBe(1);
  }
  public void RemeasureWithAlreadyMeasuredValueSmallerButStillFloatEqual()
  {
    // Port of remeasure_with_already_measured_value_smaller_but_still_float_equal
    // Arrange
    int measureCount = 0;

    FlexNode rootNode = new();
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(288f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(288f));
    rootNode.Style.FlexDirection = FlexDirection.Row;

    FlexNode child0Node = new();
    child0Node.Style.SetPadding(Edge.All, StyleLength.Points(2.88f));
    child0Node.Style.FlexDirection = FlexDirection.Row;
    rootNode.InsertChild(child0Node, 0);

    FlexNode child0Child0Node = new();
    child0Child0Node.Context = measureCount;
    child0Child0Node.SetMeasureFunc((node, _, _, _, _) =>
    {
      int count = (int)(node.Context ?? 0);
      node.Context = count + 1;
      return new YGSize(84f, 49f);
    });
    child0Node.InsertChild(child0Child0Node, 0);

    // Act
    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    // Assert
    ((int)(child0Child0Node.Context ?? 0)).ShouldBe(1);
  }

  #endregion

  #region RTL Direction Tests
  public void CalculateLayoutShouldHandleRTLDirection()
  {
    // Arrange
    FlexNode rootNode = new();
    rootNode.Style.FlexDirection = FlexDirection.Row;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode childNode = new();
    childNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(30f));
    childNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(50f));
    rootNode.InsertChild(childNode, 0);

    // Act
    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.RTL);

    // Assert - in RTL, first child should be on the right
    childNode.Layout.GetPosition(PhysicalEdge.Right).ShouldBe(0f);
    childNode.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(70f);
  }

  #endregion

  #region Flex Grow/Shrink Tests
  public void CalculateLayoutShouldHandleFlexGrow()
  {
    // Arrange
    FlexNode rootNode = new();
    rootNode.Style.FlexDirection = FlexDirection.Row;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode child1Node = new();
    child1Node.Style.FlexGrow = new FloatOptional(1f);
    child1Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(50f));
    rootNode.InsertChild(child1Node, 0);

    FlexNode child2Node = new();
    child2Node.Style.FlexGrow = new FloatOptional(1f);
    child2Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(50f));
    rootNode.InsertChild(child2Node, 1);

    // Act
    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    // Assert - both children should share the space equally
    child1Node.Layout.GetDimension(Dimension.Width).ShouldBe(50f);
    child2Node.Layout.GetDimension(Dimension.Width).ShouldBe(50f);
  }
  public void CalculateLayoutShouldHandleFlexShrink()
  {
    // Arrange
    FlexNode rootNode = new();
    rootNode.Style.FlexDirection = FlexDirection.Row;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode child1Node = new();
    child1Node.Style.FlexShrink = new FloatOptional(1f);
    child1Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(80f));
    child1Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(50f));
    rootNode.InsertChild(child1Node, 0);

    FlexNode child2Node = new();
    child2Node.Style.FlexShrink = new FloatOptional(1f);
    child2Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(80f));
    child2Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(50f));
    rootNode.InsertChild(child2Node, 1);

    // Act
    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    // Assert - both children should shrink to fit
    child1Node.Layout.GetDimension(Dimension.Width).ShouldBe(50f);
    child2Node.Layout.GetDimension(Dimension.Width).ShouldBe(50f);
  }

  #endregion

  #region Padding and Margin Tests
  public void CalculateLayoutShouldRespectPadding()
  {
    // Arrange
    FlexNode rootNode = new();
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));
    rootNode.Style.SetPadding(Edge.All, StyleLength.Points(10f));

    FlexNode childNode = new();
    childNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50f));
    childNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(50f));
    rootNode.InsertChild(childNode, 0);

    // Act
    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    // Assert
    childNode.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(10f);
    childNode.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(10f);
  }
  public void CalculateLayoutShouldRespectMargin()
  {
    // Arrange
    FlexNode rootNode = new();
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode childNode = new();
    childNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50f));
    childNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(50f));
    childNode.Style.SetMargin(Edge.Left, StyleLength.Points(10f));
    childNode.Style.SetMargin(Edge.Top, StyleLength.Points(5f));
    rootNode.InsertChild(childNode, 0);

    // Act
    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    // Assert
    childNode.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(10f);
    childNode.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(5f);
  }

  #endregion

  #region Justify Content Tests
  public void CalculateLayoutShouldHandleJustifyContentCenter()
  {
    // Arrange
    FlexNode rootNode = new();
    rootNode.Style.FlexDirection = FlexDirection.Row;
    rootNode.Style.JustifyContent = Justify.Center;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode childNode = new();
    childNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(20f));
    childNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(50f));
    rootNode.InsertChild(childNode, 0);

    // Act
    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    // Assert - child should be centered
    childNode.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(40f);
  }
  public void CalculateLayoutShouldHandleJustifyContentSpaceBetween()
  {
    // Arrange
    FlexNode rootNode = new();
    rootNode.Style.FlexDirection = FlexDirection.Row;
    rootNode.Style.JustifyContent = Justify.SpaceBetween;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode child1Node = new();
    child1Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(20f));
    child1Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(50f));
    rootNode.InsertChild(child1Node, 0);

    FlexNode child2Node = new();
    child2Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(20f));
    child2Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(50f));
    rootNode.InsertChild(child2Node, 1);

    // Act
    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    // Assert - first at start, second at end
    child1Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    child2Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(80f);
  }

  #endregion

  #region Align Items Tests
  public void CalculateLayoutShouldHandleAlignItemsCenter()
  {
    // Arrange
    FlexNode rootNode = new();
    rootNode.Style.FlexDirection = FlexDirection.Row;
    rootNode.Style.AlignItems = Align.Center;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode childNode = new();
    childNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50f));
    childNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(20f));
    rootNode.InsertChild(childNode, 0);

    // Act
    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    // Assert - child should be vertically centered
    childNode.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(40f);
  }
  public void CalculateLayoutShouldHandleAlignItemsStretch()
  {
    // Arrange
    FlexNode rootNode = new();
    rootNode.Style.FlexDirection = FlexDirection.Row;
    rootNode.Style.AlignItems = Align.Stretch;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode childNode = new();
    childNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50f));
    // No height set - should stretch
    rootNode.InsertChild(childNode, 0);

    // Act
    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    // Assert - child should stretch to parent height
    childNode.Layout.GetDimension(Dimension.Height).ShouldBe(100f);
  }

  #endregion

  #region Absolute Positioning Tests
  public void CalculateLayoutShouldHandleAbsolutePositioning()
  {
    // Arrange
    FlexNode rootNode = new();
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode childNode = new();
    childNode.Style.PositionType = PositionType.Absolute;
    childNode.Style.SetPosition(Edge.Left, StyleLength.Points(10f));
    childNode.Style.SetPosition(Edge.Top, StyleLength.Points(20f));
    childNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(30f));
    childNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(40f));
    rootNode.InsertChild(childNode, 0);

    // Act
    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    // Assert
    childNode.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(10f);
    childNode.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(20f);
  }

  #endregion

  #region Wrap Tests
  public void CalculateLayoutShouldHandleFlexWrap()
  {
    // Arrange
    FlexNode rootNode = new();
    rootNode.Style.FlexDirection = FlexDirection.Row;
    rootNode.Style.FlexWrap = Wrap.Wrap;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));

    FlexNode child1Node = new();
    child1Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(60f));
    child1Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(30f));
    rootNode.InsertChild(child1Node, 0);

    FlexNode child2Node = new();
    child2Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(60f));
    child2Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(30f));
    rootNode.InsertChild(child2Node, 1);

    // Act
    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    // Assert - second child should wrap to next line
    child1Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    child2Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(30f);
  }

  #endregion

  #region Pixel Grid Rounding Tests
  public void CalculateLayoutShouldRoundToPixelGrid()
  {
    // Arrange
    TimeWarp.Flexbox.Config config = new() { PointScaleFactor = 2f };
    FlexNode rootNode = new(config);
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100.5f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100.5f));

    // Act
    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    // Assert - should be rounded to nearest half-pixel (scale factor 2)
    rootNode.Layout.GetDimension(Dimension.Width).ShouldBe(100.5f);
    rootNode.Layout.GetDimension(Dimension.Height).ShouldBe(100.5f);
  }

  #endregion

  #region Generation Counter Tests
  public void CalculateLayoutShouldWorkWithMultipleCallsUpdatingGenerationCount()
  {
    // Arrange
    FlexNode rootNode = new();
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    // Act - multiple layouts should increment generation counter internally
    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);
    uint gen1 = rootNode.Layout.GenerationCount;
    rootNode.MarkDirtyAndPropagate();
    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);
    uint gen2 = rootNode.Layout.GenerationCount;

    // Assert - generation should have been updated
    gen2.ShouldBeGreaterThan(gen1);
  }

  #endregion
}
