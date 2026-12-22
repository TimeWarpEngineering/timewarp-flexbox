#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Integration tests for the CalculateLayout public API.
// Ports tests from YGMeasureCacheTest.cpp and other C++ tests.
#endregion

namespace TimeWarp.Flexbox.Tests.Algorithm;

using FlexNode = TimeWarp.Flexbox.Node;

public class CalculateLayoutTests
{
  #region Basic Layout Tests

  public void CalculateLayoutShouldSetDimensionsOnSimpleNode()
  {
    FlexNode rootNode = new();
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootNode.Layout.GetDimension(Dimension.Width).ShouldBe(100f);
    rootNode.Layout.GetDimension(Dimension.Height).ShouldBe(100f);
    rootNode.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootNode.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
  }

  public void CalculateLayoutShouldSetHasNewLayoutFlag()
  {
    FlexNode rootNode = new();
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));
    rootNode.HasNewLayout = false;

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootNode.HasNewLayout.ShouldBeTrue();
  }

  public void CalculateLayoutShouldClearDirtyFlag()
  {
    FlexNode rootNode = new();
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootNode.IsDirty.ShouldBeFalse();
  }

  public void CalculateLayoutShouldHandleUndefinedDimensions()
  {
    FlexNode rootNode = new();

    CalculateLayout.Calculate(rootNode, 200f, 150f, Direction.LTR);

    rootNode.Layout.GetDimension(Dimension.Width).ShouldBe(200f);
    rootNode.Layout.GetDimension(Dimension.Height).ShouldBe(150f);
  }

  #endregion

  #region Child Layout Tests

  public void CalculateLayoutShouldLayoutChildren()
  {
    FlexNode rootNode = new();
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode childNode = new();
    childNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50f));
    childNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(50f));
    rootNode.InsertChild(childNode, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    childNode.Layout.GetDimension(Dimension.Width).ShouldBe(50f);
    childNode.Layout.GetDimension(Dimension.Height).ShouldBe(50f);
    childNode.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    childNode.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
  }

  public void CalculateLayoutShouldLayoutRowChildren()
  {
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

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    child1Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    child2Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(30f);
  }

  public void CalculateLayoutShouldLayoutColumnChildren()
  {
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

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    child1Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    child2Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(30f);
  }

  #endregion

  #region Idempotency Tests

  public void CalculateLayoutShouldBeIdempotent()
  {
    FlexNode rootNode = new();
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode childNode = new();
    childNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50f));
    childNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(50f));
    rootNode.InsertChild(childNode, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);
    float firstWidth = rootNode.Layout.GetDimension(Dimension.Width);
    float firstHeight = rootNode.Layout.GetDimension(Dimension.Height);
    float firstChildLeft = childNode.Layout.GetPosition(PhysicalEdge.Left);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootNode.Layout.GetDimension(Dimension.Width).ShouldBe(firstWidth);
    rootNode.Layout.GetDimension(Dimension.Height).ShouldBe(firstHeight);
    childNode.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(firstChildLeft);
  }

  public void ConsecutiveLayoutsWithNoChangesShouldBeFast()
  {
    FlexNode rootNode = new();
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);
    rootNode.HasNewLayout = false;

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootNode.HasNewLayout.ShouldBeTrue();
  }

  #endregion

  #region Measure Cache Tests (from YGMeasureCacheTest.cpp)
  public void MeasureOnceSingleFlexibleChild()
  {
    FlexNode rootNode = new();
    rootNode.Style.FlexDirection = FlexDirection.Row;
    rootNode.Style.AlignItems = Align.FlexStart;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode childNode = new();
    int measureCount = 0;
    childNode.Context = measureCount;
    childNode.SetMeasureFunc((node, width, widthMeasureMode, height, heightMeasureMode) =>
    {
      int count = (int)(node.Context ?? 0);
      node.Context = count + 1;
      return new YGSize(
              widthMeasureMode == MeasureMode.Undefined ? 10 : width,
              heightMeasureMode == MeasureMode.Undefined ? 10 : height);
    });
    childNode.Style.FlexGrow = new FloatOptional(1f);
    rootNode.InsertChild(childNode, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    ((int)(childNode.Context ?? 0)).ShouldBe(1);
  }
  public void RemeasureWithSameExactWidthLargerThanNeededHeight()
  {
    FlexNode rootNode = new();

    FlexNode childNode = new();
    int measureCount = 0;
    childNode.Context = measureCount;
    childNode.SetMeasureFunc((node, width, widthMeasureMode, height, heightMeasureMode) =>
    {
      int count = (int)(node.Context ?? 0);
      node.Context = count + 1;
      float w = widthMeasureMode == MeasureMode.Undefined ||
                    (widthMeasureMode == MeasureMode.AtMost && width > 10)
              ? 10
              : width;
      float h = heightMeasureMode == MeasureMode.Undefined ||
                    (heightMeasureMode == MeasureMode.AtMost && height > 10)
              ? 10
              : height;
      return new YGSize(w, h);
    });
    rootNode.InsertChild(childNode, 0);

    CalculateLayout.Calculate(rootNode, 100f, 100f, Direction.LTR);
    CalculateLayout.Calculate(rootNode, 100f, 50f, Direction.LTR);

    ((int)(childNode.Context ?? 0)).ShouldBe(1);
  }
  public void RemeasureWithSameAtMostWidthLargerThanNeededHeight()
  {
    FlexNode rootNode = new();
    rootNode.Style.AlignItems = Align.FlexStart;

    FlexNode childNode = new();
    int measureCount = 0;
    childNode.Context = measureCount;
    childNode.SetMeasureFunc((node, width, widthMeasureMode, height, heightMeasureMode) =>
    {
      int count = (int)(node.Context ?? 0);
      node.Context = count + 1;
      float w = widthMeasureMode == MeasureMode.Undefined ||
                    (widthMeasureMode == MeasureMode.AtMost && width > 10)
              ? 10
              : width;
      float h = heightMeasureMode == MeasureMode.Undefined ||
                    (heightMeasureMode == MeasureMode.AtMost && height > 10)
              ? 10
              : height;
      return new YGSize(w, h);
    });
    rootNode.InsertChild(childNode, 0);

    CalculateLayout.Calculate(rootNode, 100f, 100f, Direction.LTR);
    CalculateLayout.Calculate(rootNode, 100f, 50f, Direction.LTR);

    ((int)(childNode.Context ?? 0)).ShouldBe(1);
  }
  public void RemeasureWithComputedWidthLargerThanNeededHeight()
  {
    FlexNode rootNode = new();
    rootNode.Style.AlignItems = Align.FlexStart;

    FlexNode childNode = new();
    int measureCount = 0;
    childNode.Context = measureCount;
    childNode.SetMeasureFunc((node, width, widthMeasureMode, height, heightMeasureMode) =>
    {
      int count = (int)(node.Context ?? 0);
      node.Context = count + 1;
      float w = widthMeasureMode == MeasureMode.Undefined ||
                    (widthMeasureMode == MeasureMode.AtMost && width > 10)
              ? 10
              : width;
      float h = heightMeasureMode == MeasureMode.Undefined ||
                    (heightMeasureMode == MeasureMode.AtMost && height > 10)
              ? 10
              : height;
      return new YGSize(w, h);
    });
    rootNode.InsertChild(childNode, 0);

    CalculateLayout.Calculate(rootNode, 100f, 100f, Direction.LTR);
    rootNode.Style.AlignItems = Align.Stretch;
    CalculateLayout.Calculate(rootNode, 10f, 50f, Direction.LTR);

    ((int)(childNode.Context ?? 0)).ShouldBe(1);
  }
  public void RemeasureWithAtMostComputedWidthUndefinedHeight()
  {
    FlexNode rootNode = new();
    rootNode.Style.AlignItems = Align.FlexStart;

    FlexNode childNode = new();
    int measureCount = 0;
    childNode.Context = measureCount;
    childNode.SetMeasureFunc((node, width, widthMeasureMode, height, heightMeasureMode) =>
    {
      int count = (int)(node.Context ?? 0);
      node.Context = count + 1;
      float w = widthMeasureMode == MeasureMode.Undefined ||
                    (widthMeasureMode == MeasureMode.AtMost && width > 10)
              ? 10
              : width;
      float h = heightMeasureMode == MeasureMode.Undefined ||
                    (heightMeasureMode == MeasureMode.AtMost && height > 10)
              ? 10
              : height;
      return new YGSize(w, h);
    });
    rootNode.InsertChild(childNode, 0);

    CalculateLayout.Calculate(rootNode, 100f, float.NaN, Direction.LTR);
    CalculateLayout.Calculate(rootNode, 10f, float.NaN, Direction.LTR);

    ((int)(childNode.Context ?? 0)).ShouldBe(1);
  }
  public void RemeasureWithAlreadyMeasuredValueSmallerButStillFloatEqual()
  {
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

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    ((int)(child0Child0Node.Context ?? 0)).ShouldBe(1);
  }

  #endregion

  #region RTL Direction Tests
  public void CalculateLayoutShouldHandleRTLDirection()
  {
    FlexNode rootNode = new();
    rootNode.Style.FlexDirection = FlexDirection.Row;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode childNode = new();
    childNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(30f));
    childNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(50f));
    rootNode.InsertChild(childNode, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.RTL);

    childNode.Layout.GetPosition(PhysicalEdge.Right).ShouldBe(0f);
    childNode.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(70f);
  }

  #endregion

  #region Flex Grow/Shrink Tests
  public void CalculateLayoutShouldHandleFlexGrow()
  {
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

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    child1Node.Layout.GetDimension(Dimension.Width).ShouldBe(50f);
    child2Node.Layout.GetDimension(Dimension.Width).ShouldBe(50f);
  }
  public void CalculateLayoutShouldHandleFlexShrink()
  {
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

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    child1Node.Layout.GetDimension(Dimension.Width).ShouldBe(50f);
    child2Node.Layout.GetDimension(Dimension.Width).ShouldBe(50f);
  }

  #endregion

  #region Padding and Margin Tests
  public void CalculateLayoutShouldRespectPadding()
  {
    FlexNode rootNode = new();
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));
    rootNode.Style.SetPadding(Edge.All, StyleLength.Points(10f));

    FlexNode childNode = new();
    childNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50f));
    childNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(50f));
    rootNode.InsertChild(childNode, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    childNode.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(10f);
    childNode.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(10f);
  }
  public void CalculateLayoutShouldRespectMargin()
  {
    FlexNode rootNode = new();
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode childNode = new();
    childNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50f));
    childNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(50f));
    childNode.Style.SetMargin(Edge.Left, StyleLength.Points(10f));
    childNode.Style.SetMargin(Edge.Top, StyleLength.Points(5f));
    rootNode.InsertChild(childNode, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    childNode.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(10f);
    childNode.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(5f);
  }

  #endregion

  #region Justify Content Tests
  public void CalculateLayoutShouldHandleJustifyContentCenter()
  {
    FlexNode rootNode = new();
    rootNode.Style.FlexDirection = FlexDirection.Row;
    rootNode.Style.JustifyContent = Justify.Center;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode childNode = new();
    childNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(20f));
    childNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(50f));
    rootNode.InsertChild(childNode, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    childNode.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(40f);
  }
  public void CalculateLayoutShouldHandleJustifyContentSpaceBetween()
  {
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

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    child1Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    child2Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(80f);
  }

  #endregion

  #region Align Items Tests
  public void CalculateLayoutShouldHandleAlignItemsCenter()
  {
    FlexNode rootNode = new();
    rootNode.Style.FlexDirection = FlexDirection.Row;
    rootNode.Style.AlignItems = Align.Center;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode childNode = new();
    childNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50f));
    childNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(20f));
    rootNode.InsertChild(childNode, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    childNode.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(40f);
  }
  public void CalculateLayoutShouldHandleAlignItemsStretch()
  {
    FlexNode rootNode = new();
    rootNode.Style.FlexDirection = FlexDirection.Row;
    rootNode.Style.AlignItems = Align.Stretch;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode childNode = new();
    childNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50f));
    rootNode.InsertChild(childNode, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    childNode.Layout.GetDimension(Dimension.Height).ShouldBe(100f);
  }

  #endregion

  #region Absolute Positioning Tests
  public void CalculateLayoutShouldHandleAbsolutePositioning()
  {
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

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    childNode.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(10f);
    childNode.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(20f);
  }

  #endregion

  #region Wrap Tests
  public void CalculateLayoutShouldHandleFlexWrap()
  {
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

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    child1Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    child2Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(30f);
  }

  #endregion

  #region Pixel Grid Rounding Tests
  public void CalculateLayoutShouldRoundToPixelGrid()
  {
    TimeWarp.Flexbox.Config config = new() { PointScaleFactor = 2f };
    FlexNode rootNode = new(config);
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100.5f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100.5f));

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootNode.Layout.GetDimension(Dimension.Width).ShouldBe(100.5f);
    rootNode.Layout.GetDimension(Dimension.Height).ShouldBe(100.5f);
  }

  #endregion

  #region Generation Counter Tests
  public void CalculateLayoutShouldWorkWithMultipleCallsUpdatingGenerationCount()
  {
    FlexNode rootNode = new();
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);
    uint gen1 = rootNode.Layout.GenerationCount;
    rootNode.MarkDirtyAndPropagate();
    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);
    uint gen2 = rootNode.Layout.GenerationCount;

    gen2.ShouldBeGreaterThan(gen1);
  }

  #endregion
}
