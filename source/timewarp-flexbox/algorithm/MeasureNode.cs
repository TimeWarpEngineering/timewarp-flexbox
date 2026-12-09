#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Original C++ source: yoga/algorithm/CalculateLayout.cpp (lines 266-469)
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
#endregion

#region Design
// - MeasureNodeWithMeasureFunc (measureNodeWithMeasureFunc): the measure function receives inner
//   dimensions (padding and border subtracted) and never a negative size; the result is bounded by
//   min and max. Measuring is skipped when both dimensions are already defined.
// - MeasureNodeWithoutChildren (measureNodeWithoutChildren): StretchFit uses the available size;
//   MaxContent and FitContent use padding plus border as the minimum. Min and max bounds apply last.
// - MeasureNodeWithFixedSize (measureNodeWithFixedSize) is a fast path returning true when handled.
//   A dimension is fixed when the mode is StretchFit, or when it is FitContent with a defined
//   dimension that is zero or negative. Otherwise regular measurement is needed.
#endregion

namespace TimeWarp.Flexbox;

internal static class MeasureNode
{
  public static void MeasureNodeWithMeasureFunc(
      Node node,
      Direction direction,
      float availableWidth,
      float availableHeight,
      SizingMode widthSizingMode,
      SizingMode heightSizingMode,
      float ownerWidth,
      float ownerHeight,
      LayoutData layoutMarkerLayoutData,
      LayoutPassReason layoutPassReason)
  {
    ArgumentNullException.ThrowIfNull(node);
    ArgumentNullException.ThrowIfNull(layoutMarkerLayoutData);

    YogaAssert.Assert(
        node.HasMeasureFunc,
        "Expected node to have custom measure function");

    if (widthSizingMode == SizingMode.MaxContent)
    {
      availableWidth = float.NaN;
    }

    if (heightSizingMode == SizingMode.MaxContent)
    {
      availableHeight = float.NaN;
    }

    LayoutResults layoutResults = node.Layout;
    float paddingAndBorderAxisRow =
        layoutResults.GetPadding(PhysicalEdge.Left) + layoutResults.GetPadding(PhysicalEdge.Right) +
        layoutResults.GetBorder(PhysicalEdge.Left) + layoutResults.GetBorder(PhysicalEdge.Right);
    float paddingAndBorderAxisColumn =
        layoutResults.GetPadding(PhysicalEdge.Top) + layoutResults.GetPadding(PhysicalEdge.Bottom) +
        layoutResults.GetBorder(PhysicalEdge.Top) + layoutResults.GetBorder(PhysicalEdge.Bottom);

    float innerWidth = Comparison.IsUndefined(availableWidth)
        ? availableWidth
        : Comparison.MaxOrDefined(0.0f, availableWidth - paddingAndBorderAxisRow);
    float innerHeight = Comparison.IsUndefined(availableHeight)
        ? availableHeight
        : Comparison.MaxOrDefined(0.0f, availableHeight - paddingAndBorderAxisColumn);

    if (widthSizingMode == SizingMode.StretchFit && heightSizingMode == SizingMode.StretchFit)
    {
      node.SetLayoutMeasuredDimension(
          BoundAxis.BoundAxisValue(
              node,
              FlexDirection.Row,
              direction,
              availableWidth,
              ownerWidth,
              ownerWidth),
          Dimension.Width);
      node.SetLayoutMeasuredDimension(
          BoundAxis.BoundAxisValue(
              node,
              FlexDirection.Column,
              direction,
              availableHeight,
              ownerHeight,
              ownerWidth),
          Dimension.Height);
    }
    else
    {
      YogaEvent.PublishMeasureCallbackStart(node);

      YGSize measuredYGSize = node.Measure(
          innerWidth,
          widthSizingMode.ToMeasureMode(),
          innerHeight,
          heightSizingMode.ToMeasureMode());

      layoutMarkerLayoutData.MeasureCallbacks++;
      layoutMarkerLayoutData.IncrementMeasureCallbackReasonCount(layoutPassReason);

      YogaEvent.PublishMeasureCallbackEnd(
          node,
          innerWidth,
          widthSizingMode.ToMeasureMode(),
          innerHeight,
          heightSizingMode.ToMeasureMode(),
          measuredYGSize.Width,
          measuredYGSize.Height,
          layoutPassReason);

      node.SetLayoutMeasuredDimension(
          BoundAxis.BoundAxisValue(
              node,
              FlexDirection.Row,
              direction,
              widthSizingMode is SizingMode.MaxContent or SizingMode.FitContent
                  ? measuredYGSize.Width + paddingAndBorderAxisRow
                  : availableWidth,
              ownerWidth,
              ownerWidth),
          Dimension.Width);

      node.SetLayoutMeasuredDimension(
          BoundAxis.BoundAxisValue(
              node,
              FlexDirection.Column,
              direction,
              heightSizingMode is SizingMode.MaxContent or SizingMode.FitContent
                  ? measuredYGSize.Height + paddingAndBorderAxisColumn
                  : availableHeight,
              ownerHeight,
              ownerWidth),
          Dimension.Height);
    }
  }

  public static void MeasureNodeWithoutChildren(
      Node node,
      Direction direction,
      float availableWidth,
      float availableHeight,
      SizingMode widthSizingMode,
      SizingMode heightSizingMode,
      float ownerWidth,
      float ownerHeight)
  {
    ArgumentNullException.ThrowIfNull(node);

    float paddingAndBorderAxisRow = BoundAxis.PaddingAndBorderForAxis(
        node, FlexDirection.Row, direction, ownerWidth);
    float paddingAndBorderAxisColumn = BoundAxis.PaddingAndBorderForAxis(
        node, FlexDirection.Column, direction, ownerWidth);

    float width;
    if (widthSizingMode == SizingMode.StretchFit)
    {
      width = availableWidth;
    }
    else
    {
      width = paddingAndBorderAxisRow;
    }

    float boundedWidth = BoundAxis.BoundAxisValue(
        node,
        FlexDirection.Row,
        direction,
        width,
        ownerWidth,
        ownerWidth);

    float height;
    if (heightSizingMode == SizingMode.StretchFit)
    {
      height = availableHeight;
    }
    else
    {
      height = paddingAndBorderAxisColumn;
    }

    float boundedHeight = BoundAxis.BoundAxisValue(
        node,
        FlexDirection.Column,
        direction,
        height,
        ownerHeight,
        ownerWidth);

    node.SetLayoutMeasuredDimension(boundedWidth, Dimension.Width);
    node.SetLayoutMeasuredDimension(boundedHeight, Dimension.Height);
  }

  public static bool MeasureNodeWithFixedSize(
      Node node,
      Direction direction,
      float availableWidth,
      float availableHeight,
      SizingMode widthSizingMode,
      SizingMode heightSizingMode,
      float ownerWidth,
      float ownerHeight)
  {
    ArgumentNullException.ThrowIfNull(node);

    bool widthIsFixed = LayoutHelpers.IsFixedSize(availableWidth, widthSizingMode);
    bool heightIsFixed = LayoutHelpers.IsFixedSize(availableHeight, heightSizingMode);

    if (!widthIsFixed || !heightIsFixed)
    {
      return false;
    }

    float boundedWidth = BoundAxis.BoundAxisValue(
        node,
        FlexDirection.Row,
        direction,
        availableWidth,
        ownerWidth,
        ownerWidth);

    float boundedHeight = BoundAxis.BoundAxisValue(
        node,
        FlexDirection.Column,
        direction,
        availableHeight,
        ownerHeight,
        ownerWidth);

    node.SetLayoutMeasuredDimension(boundedWidth, Dimension.Width);
    node.SetLayoutMeasuredDimension(boundedHeight, Dimension.Height);

    return true;
  }
}
