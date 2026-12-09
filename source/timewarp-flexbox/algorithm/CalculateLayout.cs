#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Original C++ source: yoga/algorithm/CalculateLayout.cpp (lines 2149-2434)
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
#endregion

namespace TimeWarp.Flexbox;

/// <summary>
/// Provides the public entry point and caching wrapper for the layout algorithm.
/// </summary>
public static class CalculateLayout
{
  /// <summary>
  /// Global generation counter used to detect when layout needs recalculation.
  /// Each layout pass increments this counter, forcing dirty nodes to be revisited.
  /// </summary>
  private static int GenerationCount;

  /// <summary>
  /// Gets the current generation count (for testing purposes).
  /// </summary>
  internal static int CurrentGenerationCount => GenerationCount;

  /// <summary>
  /// The public entry point for calculating layout on a node tree.
  /// </summary>
  /// <param name="node">The root node of the tree to lay out.</param>
  /// <param name="ownerWidth">The available width from the owner (may be NaN for undefined).</param>
  /// <param name="ownerHeight">The available height from the owner (may be NaN for undefined).</param>
  /// <param name="ownerDirection">The direction of the owner.</param>
  public static void Calculate(
      Node node,
      float ownerWidth,
      float ownerHeight,
      Direction ownerDirection)
  {
    ArgumentNullException.ThrowIfNull(node);

    // Initialize the internal layout callbacks to break circular dependencies.
    // These delegates allow FlexBasis and AbsoluteLayout to call back into CalculateLayout.
    FlexBasis.CalculateLayoutInternalFunc ??= (node, availableWidth, availableHeight, ownerDirection,
        widthSizingMode, heightSizingMode, ownerWidth, ownerHeight, performLayout, reason,
        layoutMarkerData, depth, generationCount) =>
        CalculateLayoutInternal(node, availableWidth, availableHeight, ownerDirection,
            widthSizingMode, heightSizingMode, ownerWidth, ownerHeight, performLayout, reason,
            layoutMarkerData, depth, (int)generationCount);
    AbsoluteLayout.CalculateLayoutInternal ??= CalculateLayoutInternal;

    YogaEvent.PublishLayoutPassStart(node);
    LayoutData markerLayoutData = new();

    // Increment the generation count. This will force the recursive routine to
    // visit all dirty nodes at least once. Subsequent visits will be skipped if
    // the input parameters don't change.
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

  /// <summary>
  /// Cache wrapper that checks if layout can be skipped based on cached results.
  /// </summary>
  /// <param name="node">The node to lay out.</param>
  /// <param name="availableWidth">The available width.</param>
  /// <param name="availableHeight">The available height.</param>
  /// <param name="ownerDirection">The direction of the owner.</param>
  /// <param name="widthSizingMode">The width sizing mode.</param>
  /// <param name="heightSizingMode">The height sizing mode.</param>
  /// <param name="ownerWidth">The owner's width.</param>
  /// <param name="ownerHeight">The owner's height.</param>
  /// <param name="performLayout">True to perform layout, false for measurement only.</param>
  /// <param name="layoutPassReason">The reason for this layout pass.</param>
  /// <param name="layoutMarkerLayoutData">Statistics about the layout pass.</param>
  /// <param name="depth">The current depth in the tree.</param>
  /// <param name="generationCount">The current generation count.</param>
  /// <returns>True if layout was performed, false if skipped.</returns>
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
      // Invalidate the cached results.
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

    // Determine whether the results are already cached. We maintain a separate
    // cache for layouts and measurements. A layout operation modifies the
    // positions and dimensions for nodes in the subtree. The algorithm assumes
    // that each node gets laid out a maximum of one time per tree layout, but
    // multiple measurements may be required to resolve all of the flex
    // dimensions. We handle nodes with measure functions specially here because
    // they are the most expensive to measure, so it's worth avoiding redundant
    // measurements if at all possible.
    if (node.HasMeasureFunc)
    {
      float marginAxisRow = node.Style.ComputeMarginForAxis(FlexDirection.Row, ownerWidth);
      float marginAxisColumn = node.Style.ComputeMarginForAxis(FlexDirection.Column, ownerWidth);

      // First, try to use the layout cache.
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
        // Try to use the measurement cache.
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
          // Use the single layout cache entry.
          layoutResults.CachedLayoutCachedMeasurement = newCacheEntryCachedMeasurement;
        }
        else
        {
          // Allocate a new measurement cache entry.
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
