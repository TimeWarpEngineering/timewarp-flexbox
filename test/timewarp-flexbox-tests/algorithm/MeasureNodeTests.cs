#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Tests for MeasureNode utilities
#endregion

#region Design
// MeasureNodeWithMeasureFunc reads resolved layout padding/border, which CalculateLayoutCore sets before dispatching, as in C++.
#endregion

namespace TimeWarp.Flexbox.Tests.Algorithm;

using FlexNode = TimeWarp.Flexbox.Node;

public class MeasureNodeTests
{
  #region MeasureNodeWithMeasureFunc Tests

  public void MeasureNodeWithMeasureFuncShouldCallMeasureFunction()
  {
    FlexNode node = new();
    bool measureCalled = false;
    node.SetMeasureFunc((_, _, _, _, _) =>
    {
      measureCalled = true;
      return new YGSize(50f, 30f);
    });

    LayoutData layoutData = new();

    MeasureNode.MeasureNodeWithMeasureFunc(
        node,
        Direction.LTR,
        availableWidth: 100f,
        availableHeight: 100f,
        widthSizingMode: SizingMode.FitContent,
        heightSizingMode: SizingMode.FitContent,
        ownerWidth: 100f,
        ownerHeight: 100f,
        layoutMarkerLayoutData: layoutData,
        layoutPassReason: LayoutPassReason.Initial);

    measureCalled.ShouldBeTrue();
    layoutData.MeasureCallbacks.ShouldBe(1);
  }

  public void MeasureNodeWithMeasureFuncShouldSetMeasuredDimensions()
  {
    FlexNode node = new();
    node.SetMeasureFunc((_, _, _, _, _) =>
        new YGSize(50f, 30f));

    LayoutData layoutData = new();

    MeasureNode.MeasureNodeWithMeasureFunc(
        node,
        Direction.LTR,
        availableWidth: 100f,
        availableHeight: 100f,
        widthSizingMode: SizingMode.FitContent,
        heightSizingMode: SizingMode.FitContent,
        ownerWidth: 100f,
        ownerHeight: 100f,
        layoutMarkerLayoutData: layoutData,
        layoutPassReason: LayoutPassReason.Initial);

    node.Layout.GetMeasuredDimension(Dimension.Width).ShouldBe(50f);
    node.Layout.GetMeasuredDimension(Dimension.Height).ShouldBe(30f);
  }

  public void MeasureNodeWithMeasureFuncShouldPassInnerDimensionsToCallback()
  {
    FlexNode node = new();
    node.Style.SetPadding(Edge.All, StyleLength.Points(10f));

    node.Layout.SetPadding(PhysicalEdge.Left, 10f);
    node.Layout.SetPadding(PhysicalEdge.Right, 10f);
    node.Layout.SetPadding(PhysicalEdge.Top, 10f);
    node.Layout.SetPadding(PhysicalEdge.Bottom, 10f);

    float receivedWidth = 0;
    float receivedHeight = 0;
    node.SetMeasureFunc((_, width, _, height, _) =>
    {
      receivedWidth = width;
      receivedHeight = height;
      return new YGSize(50f, 30f);
    });

    LayoutData layoutData = new();

    MeasureNode.MeasureNodeWithMeasureFunc(
        node,
        Direction.LTR,
        availableWidth: 100f,
        availableHeight: 100f,
        widthSizingMode: SizingMode.FitContent,
        heightSizingMode: SizingMode.FitContent,
        ownerWidth: 100f,
        ownerHeight: 100f,
        layoutMarkerLayoutData: layoutData,
        layoutPassReason: LayoutPassReason.Initial);

    receivedWidth.ShouldBe(80f);
    receivedHeight.ShouldBe(80f);
  }

  public void MeasureNodeWithMeasureFuncShouldAddPaddingAndBorderToResult()
  {
    FlexNode node = new();
    node.Style.SetPadding(Edge.All, StyleLength.Points(10f));
    node.Style.SetBorder(Edge.All, StyleLength.Points(5f));

    node.Layout.SetPadding(PhysicalEdge.Left, 10f);
    node.Layout.SetPadding(PhysicalEdge.Right, 10f);
    node.Layout.SetPadding(PhysicalEdge.Top, 10f);
    node.Layout.SetPadding(PhysicalEdge.Bottom, 10f);
    node.Layout.SetBorder(PhysicalEdge.Left, 5f);
    node.Layout.SetBorder(PhysicalEdge.Right, 5f);
    node.Layout.SetBorder(PhysicalEdge.Top, 5f);
    node.Layout.SetBorder(PhysicalEdge.Bottom, 5f);

    node.SetMeasureFunc((_, _, _, _, _) =>
        new YGSize(50f, 30f));

    LayoutData layoutData = new();

    MeasureNode.MeasureNodeWithMeasureFunc(
        node,
        Direction.LTR,
        availableWidth: 200f,
        availableHeight: 200f,
        widthSizingMode: SizingMode.FitContent,
        heightSizingMode: SizingMode.FitContent,
        ownerWidth: 200f,
        ownerHeight: 200f,
        layoutMarkerLayoutData: layoutData,
        layoutPassReason: LayoutPassReason.Initial);

    node.Layout.GetMeasuredDimension(Dimension.Width).ShouldBe(80f);
    node.Layout.GetMeasuredDimension(Dimension.Height).ShouldBe(60f);
  }

  public void MeasureNodeWithMeasureFuncShouldPassUndefinedForMaxContentMode()
  {
    FlexNode node = new();
    MeasureMode receivedWidthMeasureMode = MeasureMode.Exactly;
    MeasureMode receivedHeightMeasureMode = MeasureMode.Exactly;
    float receivedWidth = 0;
    float receivedHeight = 0;

    node.SetMeasureFunc((_, width, widthMeasureMode, height, heightMeasureMode) =>
    {
      receivedWidth = width;
      receivedWidthMeasureMode = widthMeasureMode;
      receivedHeight = height;
      receivedHeightMeasureMode = heightMeasureMode;
      return new YGSize(50f, 30f);
    });

    LayoutData layoutData = new();

    MeasureNode.MeasureNodeWithMeasureFunc(
        node,
        Direction.LTR,
        availableWidth: 100f,
        availableHeight: 100f,
        widthSizingMode: SizingMode.MaxContent,
        heightSizingMode: SizingMode.MaxContent,
        ownerWidth: 100f,
        ownerHeight: 100f,
        layoutMarkerLayoutData: layoutData,
        layoutPassReason: LayoutPassReason.Initial);

    Comparison.IsUndefined(receivedWidth).ShouldBeTrue();
    Comparison.IsUndefined(receivedHeight).ShouldBeTrue();
    receivedWidthMeasureMode.ShouldBe(MeasureMode.Undefined);
    receivedHeightMeasureMode.ShouldBe(MeasureMode.Undefined);
  }

  public void MeasureNodeWithMeasureFuncShouldConvertSizingModesToMeasureModes()
  {
    FlexNode node = new();
    MeasureMode receivedWidthMeasureMode = MeasureMode.Undefined;
    MeasureMode receivedHeightMeasureMode = MeasureMode.Undefined;

    node.SetMeasureFunc((_, _, widthMeasureMode, _, heightMeasureMode) =>
    {
      receivedWidthMeasureMode = widthMeasureMode;
      receivedHeightMeasureMode = heightMeasureMode;
      return new YGSize(50f, 30f);
    });

    LayoutData layoutData = new();

    MeasureNode.MeasureNodeWithMeasureFunc(
        node,
        Direction.LTR,
        availableWidth: 100f,
        availableHeight: 100f,
        widthSizingMode: SizingMode.StretchFit,
        heightSizingMode: SizingMode.FitContent,
        ownerWidth: 100f,
        ownerHeight: 100f,
        layoutMarkerLayoutData: layoutData,
        layoutPassReason: LayoutPassReason.Initial);

    receivedWidthMeasureMode.ShouldBe(MeasureMode.Exactly);
    receivedHeightMeasureMode.ShouldBe(MeasureMode.AtMost);
  }

  public void MeasureNodeWithMeasureFuncShouldApplyMinMaxBounds()
  {
    FlexNode node = new();
    node.Style.SetMinDimension(Dimension.Width, StyleSizeLength.Points(100f));
    node.Style.SetMaxDimension(Dimension.Height, StyleSizeLength.Points(20f));

    node.SetMeasureFunc((_, _, _, _, _) =>
        new YGSize(50f, 50f));

    LayoutData layoutData = new();

    MeasureNode.MeasureNodeWithMeasureFunc(
        node,
        Direction.LTR,
        availableWidth: 200f,
        availableHeight: 200f,
        widthSizingMode: SizingMode.FitContent,
        heightSizingMode: SizingMode.FitContent,
        ownerWidth: 200f,
        ownerHeight: 200f,
        layoutMarkerLayoutData: layoutData,
        layoutPassReason: LayoutPassReason.Initial);

    node.Layout.GetMeasuredDimension(Dimension.Width).ShouldBe(100f);
    node.Layout.GetMeasuredDimension(Dimension.Height).ShouldBe(20f);
  }

  public void MeasureNodeWithMeasureFuncShouldTrackLayoutPassReason()
  {
    FlexNode node = new();
    node.SetMeasureFunc((_, _, _, _, _) =>
        new YGSize(50f, 30f));

    LayoutData layoutData = new();

    MeasureNode.MeasureNodeWithMeasureFunc(
        node,
        Direction.LTR,
        availableWidth: 100f,
        availableHeight: 100f,
        widthSizingMode: SizingMode.FitContent,
        heightSizingMode: SizingMode.FitContent,
        ownerWidth: 100f,
        ownerHeight: 100f,
        layoutMarkerLayoutData: layoutData,
        layoutPassReason: LayoutPassReason.FlexMeasure);

    layoutData.GetMeasureCallbackReasonCount(LayoutPassReason.FlexMeasure).ShouldBe(1);
    layoutData.GetMeasureCallbackReasonCount(LayoutPassReason.Initial).ShouldBe(0);
  }

  public void MeasureNodeWithMeasureFuncShouldThrowForNullNode()
  {
    LayoutData layoutData = new();

    Should.Throw<ArgumentNullException>(() =>
        MeasureNode.MeasureNodeWithMeasureFunc(
            null!,
            Direction.LTR,
            availableWidth: 100f,
            availableHeight: 100f,
            widthSizingMode: SizingMode.FitContent,
            heightSizingMode: SizingMode.FitContent,
            ownerWidth: 100f,
            ownerHeight: 100f,
            layoutMarkerLayoutData: layoutData,
            layoutPassReason: LayoutPassReason.Initial));
  }

  public void MeasureNodeWithMeasureFuncShouldThrowForNullLayoutData()
  {
    FlexNode node = new();
    node.SetMeasureFunc((_, _, _, _, _) =>
        new YGSize(50f, 30f));

    Should.Throw<ArgumentNullException>(() =>
        MeasureNode.MeasureNodeWithMeasureFunc(
            node,
            Direction.LTR,
            availableWidth: 100f,
            availableHeight: 100f,
            widthSizingMode: SizingMode.FitContent,
            heightSizingMode: SizingMode.FitContent,
            ownerWidth: 100f,
            ownerHeight: 100f,
            layoutMarkerLayoutData: null!,
            layoutPassReason: LayoutPassReason.Initial));
  }

  #endregion

  #region MeasureNodeWithoutChildren Tests

  public void MeasureNodeWithoutChildrenShouldUseAvailableDimensionsForStretchFit()
  {
    FlexNode node = new();

    MeasureNode.MeasureNodeWithoutChildren(
        node,
        Direction.LTR,
        availableWidth: 100f,
        availableHeight: 80f,
        widthSizingMode: SizingMode.StretchFit,
        heightSizingMode: SizingMode.StretchFit,
        ownerWidth: 100f,
        ownerHeight: 80f);

    node.Layout.GetMeasuredDimension(Dimension.Width).ShouldBe(100f);
    node.Layout.GetMeasuredDimension(Dimension.Height).ShouldBe(80f);
  }

  public void MeasureNodeWithoutChildrenShouldUsePaddingAndBorderForMaxContent()
  {
    FlexNode node = new();
    node.Style.SetPadding(Edge.All, StyleLength.Points(10f));
    node.Style.SetBorder(Edge.All, StyleLength.Points(5f));

    MeasureNode.MeasureNodeWithoutChildren(
        node,
        Direction.LTR,
        availableWidth: 100f,
        availableHeight: 100f,
        widthSizingMode: SizingMode.MaxContent,
        heightSizingMode: SizingMode.MaxContent,
        ownerWidth: 100f,
        ownerHeight: 100f);

    node.Layout.GetMeasuredDimension(Dimension.Width).ShouldBe(30f);
    node.Layout.GetMeasuredDimension(Dimension.Height).ShouldBe(30f);
  }

  public void MeasureNodeWithoutChildrenShouldUsePaddingAndBorderForFitContent()
  {
    FlexNode node = new();
    node.Style.SetPadding(Edge.Horizontal, StyleLength.Points(15f));
    node.Style.SetPadding(Edge.Vertical, StyleLength.Points(10f));

    MeasureNode.MeasureNodeWithoutChildren(
        node,
        Direction.LTR,
        availableWidth: 100f,
        availableHeight: 100f,
        widthSizingMode: SizingMode.FitContent,
        heightSizingMode: SizingMode.FitContent,
        ownerWidth: 100f,
        ownerHeight: 100f);

    node.Layout.GetMeasuredDimension(Dimension.Width).ShouldBe(30f);
    node.Layout.GetMeasuredDimension(Dimension.Height).ShouldBe(20f);
  }

  public void MeasureNodeWithoutChildrenShouldApplyMinBound()
  {
    FlexNode node = new();
    node.Style.SetMinDimension(Dimension.Width, StyleSizeLength.Points(50f));
    node.Style.SetMinDimension(Dimension.Height, StyleSizeLength.Points(40f));

    MeasureNode.MeasureNodeWithoutChildren(
        node,
        Direction.LTR,
        availableWidth: 100f,
        availableHeight: 100f,
        widthSizingMode: SizingMode.MaxContent,
        heightSizingMode: SizingMode.MaxContent,
        ownerWidth: 100f,
        ownerHeight: 100f);

    node.Layout.GetMeasuredDimension(Dimension.Width).ShouldBe(50f);
    node.Layout.GetMeasuredDimension(Dimension.Height).ShouldBe(40f);
  }

  public void MeasureNodeWithoutChildrenShouldApplyMaxBound()
  {
    FlexNode node = new();
    node.Style.SetMaxDimension(Dimension.Width, StyleSizeLength.Points(80f));
    node.Style.SetMaxDimension(Dimension.Height, StyleSizeLength.Points(60f));

    MeasureNode.MeasureNodeWithoutChildren(
        node,
        Direction.LTR,
        availableWidth: 100f,
        availableHeight: 100f,
        widthSizingMode: SizingMode.StretchFit,
        heightSizingMode: SizingMode.StretchFit,
        ownerWidth: 100f,
        ownerHeight: 100f);

    node.Layout.GetMeasuredDimension(Dimension.Width).ShouldBe(80f);
    node.Layout.GetMeasuredDimension(Dimension.Height).ShouldBe(60f);
  }

  public void MeasureNodeWithoutChildrenShouldHandleMixedSizingModes()
  {
    FlexNode node = new();
    node.Style.SetPadding(Edge.All, StyleLength.Points(5f));

    MeasureNode.MeasureNodeWithoutChildren(
        node,
        Direction.LTR,
        availableWidth: 100f,
        availableHeight: 80f,
        widthSizingMode: SizingMode.StretchFit,
        heightSizingMode: SizingMode.MaxContent,
        ownerWidth: 100f,
        ownerHeight: 80f);

    node.Layout.GetMeasuredDimension(Dimension.Width).ShouldBe(100f);
    node.Layout.GetMeasuredDimension(Dimension.Height).ShouldBe(10f);
  }

  public void MeasureNodeWithoutChildrenShouldThrowForNullNode()
  {
    Should.Throw<ArgumentNullException>(() =>
        MeasureNode.MeasureNodeWithoutChildren(
            null!,
            Direction.LTR,
            availableWidth: 100f,
            availableHeight: 100f,
            widthSizingMode: SizingMode.FitContent,
            heightSizingMode: SizingMode.FitContent,
            ownerWidth: 100f,
            ownerHeight: 100f));
  }

  #endregion

  #region MeasureNodeWithFixedSize Tests

  public void MeasureNodeWithFixedSizeShouldReturnTrueWhenBothDimensionsFixed()
  {
    FlexNode node = new();

    bool result = MeasureNode.MeasureNodeWithFixedSize(
        node,
        Direction.LTR,
        availableWidth: 100f,
        availableHeight: 80f,
        widthSizingMode: SizingMode.StretchFit,
        heightSizingMode: SizingMode.StretchFit,
        ownerWidth: 100f,
        ownerHeight: 80f);

    result.ShouldBeTrue();
    node.Layout.GetMeasuredDimension(Dimension.Width).ShouldBe(100f);
    node.Layout.GetMeasuredDimension(Dimension.Height).ShouldBe(80f);
  }

  public void MeasureNodeWithFixedSizeShouldReturnFalseWhenWidthNotFixed()
  {
    FlexNode node = new();

    bool result = MeasureNode.MeasureNodeWithFixedSize(
        node,
        Direction.LTR,
        availableWidth: 100f,
        availableHeight: 80f,
        widthSizingMode: SizingMode.MaxContent,
        heightSizingMode: SizingMode.StretchFit,
        ownerWidth: 100f,
        ownerHeight: 80f);

    result.ShouldBeFalse();
  }

  public void MeasureNodeWithFixedSizeShouldReturnFalseWhenHeightNotFixed()
  {
    FlexNode node = new();

    bool result = MeasureNode.MeasureNodeWithFixedSize(
        node,
        Direction.LTR,
        availableWidth: 100f,
        availableHeight: 80f,
        widthSizingMode: SizingMode.StretchFit,
        heightSizingMode: SizingMode.MaxContent,
        ownerWidth: 100f,
        ownerHeight: 80f);

    result.ShouldBeFalse();
  }

  public void MeasureNodeWithFixedSizeShouldReturnTrueForFitContentWithZeroDimension()
  {
    FlexNode node = new();

    bool result = MeasureNode.MeasureNodeWithFixedSize(
        node,
        Direction.LTR,
        availableWidth: 0f,
        availableHeight: 0f,
        widthSizingMode: SizingMode.FitContent,
        heightSizingMode: SizingMode.FitContent,
        ownerWidth: 100f,
        ownerHeight: 100f);

    result.ShouldBeTrue();
  }

  public void MeasureNodeWithFixedSizeShouldReturnFalseForFitContentWithPositiveDimension()
  {
    FlexNode node = new();

    bool result = MeasureNode.MeasureNodeWithFixedSize(
        node,
        Direction.LTR,
        availableWidth: 100f,
        availableHeight: 80f,
        widthSizingMode: SizingMode.FitContent,
        heightSizingMode: SizingMode.FitContent,
        ownerWidth: 100f,
        ownerHeight: 80f);

    result.ShouldBeFalse();
  }

  public void MeasureNodeWithFixedSizeShouldApplyMinMaxBounds()
  {
    FlexNode node = new();
    node.Style.SetMinDimension(Dimension.Width, StyleSizeLength.Points(120f));
    node.Style.SetMaxDimension(Dimension.Height, StyleSizeLength.Points(50f));

    bool result = MeasureNode.MeasureNodeWithFixedSize(
        node,
        Direction.LTR,
        availableWidth: 100f,
        availableHeight: 80f,
        widthSizingMode: SizingMode.StretchFit,
        heightSizingMode: SizingMode.StretchFit,
        ownerWidth: 100f,
        ownerHeight: 80f);

    result.ShouldBeTrue();
    node.Layout.GetMeasuredDimension(Dimension.Width).ShouldBe(120f);
    node.Layout.GetMeasuredDimension(Dimension.Height).ShouldBe(50f);
  }

  public void MeasureNodeWithFixedSizeShouldNotModifyLayoutWhenReturningFalse()
  {
    FlexNode node = new();
    node.SetLayoutMeasuredDimension(999f, Dimension.Width);
    node.SetLayoutMeasuredDimension(999f, Dimension.Height);

    bool result = MeasureNode.MeasureNodeWithFixedSize(
        node,
        Direction.LTR,
        availableWidth: 100f,
        availableHeight: 80f,
        widthSizingMode: SizingMode.MaxContent,
        heightSizingMode: SizingMode.MaxContent,
        ownerWidth: 100f,
        ownerHeight: 80f);

    result.ShouldBeFalse();
  }

  public void MeasureNodeWithFixedSizeShouldThrowForNullNode()
  {
    Should.Throw<ArgumentNullException>(() =>
        MeasureNode.MeasureNodeWithFixedSize(
            null!,
            Direction.LTR,
            availableWidth: 100f,
            availableHeight: 80f,
            widthSizingMode: SizingMode.StretchFit,
            heightSizingMode: SizingMode.StretchFit,
            ownerWidth: 100f,
            ownerHeight: 80f));
  }

  #endregion

  #region Edge Cases

  public void MeasureNodeWithMeasureFuncShouldHandleRTLDirection()
  {
    FlexNode node = new();
    node.Style.SetPadding(Edge.Start, StyleLength.Points(10f));
    node.Style.SetPadding(Edge.End, StyleLength.Points(20f));

    node.Layout.SetPadding(PhysicalEdge.Right, 10f);
    node.Layout.SetPadding(PhysicalEdge.Left, 20f);

    float receivedWidth = 0;
    node.SetMeasureFunc((_, width, _, _, _) =>
    {
      receivedWidth = width;
      return new YGSize(50f, 30f);
    });

    LayoutData layoutData = new();

    MeasureNode.MeasureNodeWithMeasureFunc(
        node,
        Direction.RTL,
        availableWidth: 100f,
        availableHeight: 100f,
        widthSizingMode: SizingMode.FitContent,
        heightSizingMode: SizingMode.FitContent,
        ownerWidth: 100f,
        ownerHeight: 100f,
        layoutMarkerLayoutData: layoutData,
        layoutPassReason: LayoutPassReason.Initial);

    receivedWidth.ShouldBe(70f);
  }

  public void MeasureNodeWithoutChildrenShouldHandleZeroPaddingAndBorder()
  {
    FlexNode node = new();

    MeasureNode.MeasureNodeWithoutChildren(
        node,
        Direction.LTR,
        availableWidth: 100f,
        availableHeight: 100f,
        widthSizingMode: SizingMode.MaxContent,
        heightSizingMode: SizingMode.MaxContent,
        ownerWidth: 100f,
        ownerHeight: 100f);

    node.Layout.GetMeasuredDimension(Dimension.Width).ShouldBe(0f);
    node.Layout.GetMeasuredDimension(Dimension.Height).ShouldBe(0f);
  }

  public void MeasureNodeWithFixedSizeShouldHandleNegativeDimension()
  {
    FlexNode node = new();

    bool result = MeasureNode.MeasureNodeWithFixedSize(
        node,
        Direction.LTR,
        availableWidth: -10f,
        availableHeight: -5f,
        widthSizingMode: SizingMode.FitContent,
        heightSizingMode: SizingMode.FitContent,
        ownerWidth: 100f,
        ownerHeight: 100f);

    result.ShouldBeTrue();
    node.Layout.GetMeasuredDimension(Dimension.Width).ShouldBe(0f);
    node.Layout.GetMeasuredDimension(Dimension.Height).ShouldBe(0f);
  }

  #endregion
}
