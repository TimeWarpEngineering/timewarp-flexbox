#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Original C++ source: yoga/algorithm/CalculateLayout.cpp (lines 2149-2434)
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
#endregion

#region Design
// - Init: the internal layout delegates are set here to break the circular dependency between
//   FlexBasis, AbsoluteLayout and CalculateLayout.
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
  private static int GenerationCount;

  internal static int CurrentGenerationCount => GenerationCount;

  public static void Calculate(
      Node node,
      float ownerWidth,
      float ownerHeight,
      Direction ownerDirection)
  {
    ArgumentNullException.ThrowIfNull(node);

    FlexBasis.CalculateLayoutInternalFunc ??= (node, availableWidth, availableHeight, ownerDirection,
        widthSizingMode, heightSizingMode, ownerWidth, ownerHeight, performLayout, layoutPassReason,
        layoutMarkerLayoutData, depth, generationCount) =>
        CalculateLayoutInternal(node, availableWidth, availableHeight, ownerDirection,
            widthSizingMode, heightSizingMode, ownerWidth, ownerHeight, performLayout, layoutPassReason,
            layoutMarkerLayoutData, depth, (int)generationCount);
    AbsoluteLayout.CalculateLayoutInternal ??= CalculateLayoutInternal;

    YogaEvent.PublishLayoutPassStart(node);
    LayoutData markerLayoutData = new();

    int generationCount = Interlocked.Increment(ref GenerationCount);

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
            LayoutPassReason.Initial,
            markerLayoutData,
            depth: 0,
            generationCount))
    {
      node.SetPosition(node.Layout.Direction, ownerWidth, ownerHeight);
      PixelGrid.RoundLayoutResultsToPixelGrid(node, 0.0f, 0.0f);
    }

    YogaEvent.PublishLayoutPassEnd(node, markerLayoutData);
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
      LayoutPassReason layoutPassReason,
      LayoutData layoutMarkerLayoutData,
      int depth,
      int generationCount)
  {
    LayoutResults layoutResults = node.Layout;

    depth++;

    bool needToVisitNode =
        (node.IsDirty && layoutResults.GenerationCount != generationCount) ||
        layoutResults.ConfigVersion != node.Config.Version ||
        layoutResults.LastOwnerDirection != ownerDirection;

    if (needToVisitNode)
    {
      layoutResults.NextCachedMeasurementsIndex = 0;
      layoutResults.CachedLayoutCachedMeasurement = new CachedMeasurement
      {
        AvailableWidth = -1,
        AvailableHeight = -1,
        WidthSizingMode = SizingMode.MaxContent,
        HeightSizingMode = SizingMode.MaxContent,
        ComputedWidth = -1,
        ComputedHeight = -1
      };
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

      if (performLayout)
      {
        layoutMarkerLayoutData.CachedLayouts++;
      }
      else
      {
        layoutMarkerLayoutData.CachedMeasures++;
      }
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
          layoutPassReason,
          layoutMarkerLayoutData,
          depth,
          generationCount);

      layoutResults.LastOwnerDirection = ownerDirection;
      layoutResults.ConfigVersion = node.Config.Version;

      if (cachedResultsCachedMeasurement is null)
      {
        layoutMarkerLayoutData.MaxMeasureCache = Math.Max(
            layoutMarkerLayoutData.MaxMeasureCache,
            layoutResults.NextCachedMeasurementsIndex + 1);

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

    layoutResults.GenerationCount = (uint)generationCount;

    LayoutType layoutType;
    if (performLayout)
    {
      layoutType = !needToVisitNode && cachedResultsCachedMeasurement?.Equals(layoutResults.CachedLayoutCachedMeasurement) == true
          ? LayoutType.CachedLayout
          : LayoutType.Layout;
    }
    else
    {
      layoutType = cachedResultsCachedMeasurement is not null
          ? LayoutType.CachedMeasure
          : LayoutType.Measure;
    }

    YogaEvent.PublishNodeLayout(node, layoutType);

    return needToVisitNode || cachedResultsCachedMeasurement is null;
  }
}
