#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Original C++ source: yoga/algorithm/CalculateLayout.cpp (lines 2149-2434)
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
#endregion

#region Design
// - Flex basis, free space distribution and absolute positioning recurse through CalculateLayoutInternal.
// - Separate trees may be laid out in parallel. Never run concurrent layouts on the same tree
//   or overlapping subtrees. Each pass writes node positions, dimensions and caches.
//   The only mutable state shared by the layout algorithm across trees is the atomic generation counter.
// - Generation count: incremented per layout pass so every dirty node is visited at least once;
//   later visits are skipped when the inputs do not change. Exposed for tests.
// - Cache: layout and measurement results are cached separately. A layout writes positions and
//   dimensions for a subtree and each node is laid out at most once per tree layout, but several
//   measurements may be needed to resolve flex dimensions. Nodes with measure functions are the most
//   expensive to measure, so redundant measurements are avoided there first.
// - The layout cache is tried first, then the measurement cache. With no hit, a single layout cache
//   entry is used for layout; measurements allocate a new entry.
#endregion

namespace TimeWarp.Flexbox;

public static class CalculateLayout
{
  private static uint GenerationCount;

  internal static uint CurrentGenerationCount => GenerationCount;

  public static void Calculate(
      Node node,
      float ownerWidth,
      float ownerHeight,
      Direction ownerDirection)
  {
    ArgumentNullException.ThrowIfNull(node);

    uint generationCount = Interlocked.Increment(ref GenerationCount);

    node.ProcessDimensions();
    Direction direction = node.ResolveDirection(ownerDirection);

    float width = float.NaN;
    SizingMode widthSizingMode = SizingMode.MaxContent;
    Style style = node.Style;

    if (node.HasDefiniteLength(Dimension.Width, ownerWidth))
    {
      width = node.GetResolvedDimension(
                  direction,
                  FlexDirection.Row.GetDimension(),
                  ownerWidth,
                  ownerWidth).Unwrap() +
              style.ComputeMarginForAxis(FlexDirection.Row, ownerWidth);
      widthSizingMode = SizingMode.StretchFit;
    }
    else if (style.ResolvedMaxDimension(direction, Dimension.Width, ownerWidth, ownerWidth).IsDefined)
    {
      width = style.ResolvedMaxDimension(direction, Dimension.Width, ownerWidth, ownerWidth).Unwrap();
      widthSizingMode = SizingMode.FitContent;
    }
    else
    {
      width = ownerWidth;
      widthSizingMode = Comparison.IsUndefined(width) ? SizingMode.MaxContent : SizingMode.StretchFit;
    }

    float height = float.NaN;
    SizingMode heightSizingMode = SizingMode.MaxContent;

    if (node.HasDefiniteLength(Dimension.Height, ownerHeight))
    {
      height = node.GetResolvedDimension(
                   direction,
                   FlexDirection.Column.GetDimension(),
                   ownerHeight,
                   ownerWidth).Unwrap() +
               style.ComputeMarginForAxis(FlexDirection.Column, ownerWidth);
      heightSizingMode = SizingMode.StretchFit;
    }
    else if (style.ResolvedMaxDimension(direction, Dimension.Height, ownerHeight, ownerWidth).IsDefined)
    {
      height = style.ResolvedMaxDimension(direction, Dimension.Height, ownerHeight, ownerWidth).Unwrap();
      heightSizingMode = SizingMode.FitContent;
    }
    else
    {
      height = ownerHeight;
      heightSizingMode = Comparison.IsUndefined(height) ? SizingMode.MaxContent : SizingMode.StretchFit;
    }

    if (CalculateLayoutInternal(
            node,
            width,
            height,
            ownerDirection,
            widthSizingMode,
            heightSizingMode,
            ownerWidth,
            ownerHeight,
            performLayout: true,
            depth: 0,
            generationCount))
    {
      node.SetPosition(node.Layout.Direction, ownerWidth, ownerHeight);
      PixelGrid.RoundLayoutResultsToPixelGrid(node, 0.0f, 0.0f);
    }
  }

  internal static bool CalculateLayoutInternal(
      Node node,
      float availableWidth,
      float availableHeight,
      Direction ownerDirection,
      SizingMode widthSizingMode,
      SizingMode heightSizingMode,
      float ownerWidth,
      float ownerHeight,
      bool performLayout,
      int depth,
      uint generationCount)
  {
    LayoutResults layoutResults = node.Layout;

    depth++;

    bool needToVisitNode =
        (node.IsDirty && layoutResults.GenerationCount != generationCount) ||
        layoutResults.LastOwnerDirection != ownerDirection;

    if (needToVisitNode)
    {
      layoutResults.NextCachedMeasurementsIndex = 0;
      layoutResults.CachedLayoutCachedMeasurement = CachedMeasurement.EmptyCachedMeasurement;
    }

    CachedMeasurement? cachedResultsCachedMeasurement = null;

    if (node.HasMeasureFunc)
    {
      float marginAxisRow = node.Style.ComputeMarginForAxis(FlexDirection.Row, ownerWidth);
      float marginAxisColumn = node.Style.ComputeMarginForAxis(FlexDirection.Column, ownerWidth);

      if (Cache.CanUseCachedMeasurement(
              widthSizingMode,
              availableWidth,
              heightSizingMode,
              availableHeight,
              layoutResults.CachedLayoutCachedMeasurement.WidthSizingMode,
              layoutResults.CachedLayoutCachedMeasurement.AvailableWidth,
              layoutResults.CachedLayoutCachedMeasurement.HeightSizingMode,
              layoutResults.CachedLayoutCachedMeasurement.AvailableHeight,
              layoutResults.CachedLayoutCachedMeasurement.ComputedWidth,
              layoutResults.CachedLayoutCachedMeasurement.ComputedHeight,
              marginAxisRow,
              marginAxisColumn,
              node.Config))
      {
        cachedResultsCachedMeasurement = layoutResults.CachedLayoutCachedMeasurement;
      }
      else
      {
        for (int i = 0; i < layoutResults.NextCachedMeasurementsIndex; i++)
        {
          CachedMeasurement cachedMeasurement = layoutResults.GetCachedMeasurement(i);
          if (Cache.CanUseCachedMeasurement(
                  widthSizingMode,
                  availableWidth,
                  heightSizingMode,
                  availableHeight,
                  cachedMeasurement.WidthSizingMode,
                  cachedMeasurement.AvailableWidth,
                  cachedMeasurement.HeightSizingMode,
                  cachedMeasurement.AvailableHeight,
                  cachedMeasurement.ComputedWidth,
                  cachedMeasurement.ComputedHeight,
                  marginAxisRow,
                  marginAxisColumn,
                  node.Config))
          {
            cachedResultsCachedMeasurement = cachedMeasurement;
            break;
          }
        }
      }
    }
    else if (performLayout)
    {
      if (Comparison.InexactEquals(layoutResults.CachedLayoutCachedMeasurement.AvailableWidth, availableWidth) &&
          Comparison.InexactEquals(layoutResults.CachedLayoutCachedMeasurement.AvailableHeight, availableHeight) &&
          layoutResults.CachedLayoutCachedMeasurement.WidthSizingMode == widthSizingMode &&
          layoutResults.CachedLayoutCachedMeasurement.HeightSizingMode == heightSizingMode)
      {
        cachedResultsCachedMeasurement = layoutResults.CachedLayoutCachedMeasurement;
      }
    }
    else
    {
      for (int i = 0; i < layoutResults.NextCachedMeasurementsIndex; i++)
      {
        CachedMeasurement cachedMeasurement = layoutResults.GetCachedMeasurement(i);
        if (Comparison.InexactEquals(cachedMeasurement.AvailableWidth, availableWidth) &&
            Comparison.InexactEquals(cachedMeasurement.AvailableHeight, availableHeight) &&
            cachedMeasurement.WidthSizingMode == widthSizingMode &&
            cachedMeasurement.HeightSizingMode == heightSizingMode)
        {
          cachedResultsCachedMeasurement = cachedMeasurement;
          break;
        }
      }
    }

    if (!needToVisitNode && cachedResultsCachedMeasurement is not null)
    {
      layoutResults.SetMeasuredDimension(Dimension.Width, cachedResultsCachedMeasurement.Value.ComputedWidth);
      layoutResults.SetMeasuredDimension(Dimension.Height, cachedResultsCachedMeasurement.Value.ComputedHeight);
    }
    else
    {
      CalculateLayoutCore.Calculate(
          node,
          availableWidth,
          availableHeight,
          ownerDirection,
          widthSizingMode,
          heightSizingMode,
          ownerWidth,
          ownerHeight,
          performLayout,
          depth,
          generationCount);

      layoutResults.LastOwnerDirection = ownerDirection;

      if (cachedResultsCachedMeasurement is null)
      {
        if (layoutResults.NextCachedMeasurementsIndex == LayoutResults.MaxCachedMeasurements)
        {
          layoutResults.NextCachedMeasurementsIndex = 0;
        }

        CachedMeasurement newCacheEntryCachedMeasurement = new()
        {
          AvailableWidth = availableWidth,
          AvailableHeight = availableHeight,
          WidthSizingMode = widthSizingMode,
          HeightSizingMode = heightSizingMode,
          ComputedWidth = layoutResults.GetMeasuredDimension(Dimension.Width),
          ComputedHeight = layoutResults.GetMeasuredDimension(Dimension.Height)
        };

        if (performLayout)
        {
          layoutResults.CachedLayoutCachedMeasurement = newCacheEntryCachedMeasurement;
        }
        else
        {
          int index = (int)layoutResults.NextCachedMeasurementsIndex;
          layoutResults.SetCachedMeasurement(index, newCacheEntryCachedMeasurement);
          layoutResults.NextCachedMeasurementsIndex++;
        }
      }
    }

    if (performLayout)
    {
      node.SetLayoutDimension(
          node.Layout.GetMeasuredDimension(Dimension.Width),
          Dimension.Width);
      node.SetLayoutDimension(
          node.Layout.GetMeasuredDimension(Dimension.Height),
          Dimension.Height);

      node.HasNewLayout = true;
      node.SetDirty(false);
    }

    layoutResults.GenerationCount = generationCount;

    return needToVisitNode || cachedResultsCachedMeasurement is null;
  }
}
