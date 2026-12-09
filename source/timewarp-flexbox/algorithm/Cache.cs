#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Original C++ source: yoga/algorithm/Cache.h, yoga/algorithm/Cache.cpp
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
#endregion

namespace TimeWarp.Flexbox;

/// <summary>
/// Provides utilities for determining if cached layout measurements can be reused.
/// </summary>
internal static class Cache
{
  /// <summary>
  /// Determines if a cached measurement can be reused based on the current sizing constraints.
  /// </summary>
  /// <param name="widthSizingMode">The current width sizing mode.</param>
  /// <param name="availableWidth">The current available width.</param>
  /// <param name="heightSizingMode">The current height sizing mode.</param>
  /// <param name="availableHeight">The current available height.</param>
  /// <param name="lastWidthSizingMode">The width sizing mode from the cached measurement.</param>
  /// <param name="lastAvailableWidth">The available width from the cached measurement.</param>
  /// <param name="lastHeightSizingMode">The height sizing mode from the cached measurement.</param>
  /// <param name="lastAvailableHeight">The available height from the cached measurement.</param>
  /// <param name="lastComputedWidth">The computed width from the cached measurement.</param>
  /// <param name="lastComputedHeight">The computed height from the cached measurement.</param>
  /// <param name="marginRow">The horizontal margin (start + end).</param>
  /// <param name="marginColumn">The vertical margin (top + bottom).</param>
  /// <param name="config">The configuration to use for pixel grid rounding.</param>
  /// <returns>True if the cached measurement can be reused.</returns>
  public static bool CanUseCachedMeasurement(
      SizingMode widthSizingMode,
      float availableWidth,
      SizingMode heightSizingMode,
      float availableHeight,
      SizingMode lastWidthSizingMode,
      float lastAvailableWidth,
      SizingMode lastHeightSizingMode,
      float lastAvailableHeight,
      float lastComputedWidth,
      float lastComputedHeight,
      float marginRow,
      float marginColumn,
      Config? config)
  {
    // Return false if either computed dimension is negative
    if ((Comparison.IsDefined(lastComputedHeight) && lastComputedHeight < 0) ||
        (Comparison.IsDefined(lastComputedWidth) && lastComputedWidth < 0))
    {
      return false;
    }

    float pointScaleFactor = config?.PointScaleFactor ?? 0.0f;

    bool useRoundedComparison = config is not null && pointScaleFactor != 0;
    float effectiveWidth = useRoundedComparison
        ? PixelGrid.RoundValueToPixelGrid(availableWidth, pointScaleFactor, false, false)
        : availableWidth;
    float effectiveHeight = useRoundedComparison
        ? PixelGrid.RoundValueToPixelGrid(availableHeight, pointScaleFactor, false, false)
        : availableHeight;
    float effectiveLastWidth = useRoundedComparison
        ? PixelGrid.RoundValueToPixelGrid(lastAvailableWidth, pointScaleFactor, false, false)
        : lastAvailableWidth;
    float effectiveLastHeight = useRoundedComparison
        ? PixelGrid.RoundValueToPixelGrid(lastAvailableHeight, pointScaleFactor, false, false)
        : lastAvailableHeight;

    bool hasSameWidthSpec = lastWidthSizingMode == widthSizingMode &&
        Comparison.InexactEquals(effectiveLastWidth, effectiveWidth);
    bool hasSameHeightSpec = lastHeightSizingMode == heightSizingMode &&
        Comparison.InexactEquals(effectiveLastHeight, effectiveHeight);

    bool widthIsCompatible =
        hasSameWidthSpec ||
        SizeIsExactAndMatchesOldMeasuredSize(
            widthSizingMode, availableWidth - marginRow, lastComputedWidth) ||
        OldSizeIsMaxContentAndStillFits(
            widthSizingMode,
            availableWidth - marginRow,
            lastWidthSizingMode,
            lastComputedWidth) ||
        NewSizeIsStricterAndStillValid(
            widthSizingMode,
            availableWidth - marginRow,
            lastWidthSizingMode,
            lastAvailableWidth,
            lastComputedWidth);

    bool heightIsCompatible = hasSameHeightSpec ||
        SizeIsExactAndMatchesOldMeasuredSize(
            heightSizingMode,
            availableHeight - marginColumn,
            lastComputedHeight) ||
        OldSizeIsMaxContentAndStillFits(
            heightSizingMode,
            availableHeight - marginColumn,
            lastHeightSizingMode,
            lastComputedHeight) ||
        NewSizeIsStricterAndStillValid(
            heightSizingMode,
            availableHeight - marginColumn,
            lastHeightSizingMode,
            lastAvailableHeight,
            lastComputedHeight);

    return widthIsCompatible && heightIsCompatible;
  }

  /// <summary>
  /// Checks if the current size is exact (StretchFit) and matches the old measured size.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  private static bool SizeIsExactAndMatchesOldMeasuredSize(
      SizingMode sizeSizingMode,
      float size,
      float lastComputedSize)
  {
    return sizeSizingMode == SizingMode.StretchFit &&
           Comparison.InexactEquals(size, lastComputedSize);
  }

  /// <summary>
  /// Checks if the old measurement was MaxContent and the new size still fits.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  private static bool OldSizeIsMaxContentAndStillFits(
      SizingMode sizeSizingMode,
      float size,
      SizingMode lastSizeSizingMode,
      float lastComputedSize)
  {
    return sizeSizingMode == SizingMode.FitContent &&
           lastSizeSizingMode == SizingMode.MaxContent &&
           (size >= lastComputedSize || Comparison.InexactEquals(size, lastComputedSize));
  }

  /// <summary>
  /// Checks if the new size is stricter but still valid for the cached measurement.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  private static bool NewSizeIsStricterAndStillValid(
      SizingMode sizeSizingMode,
      float size,
      SizingMode lastSizeSizingMode,
      float lastSize,
      float lastComputedSize)
  {
    return lastSizeSizingMode == SizingMode.FitContent &&
           sizeSizingMode == SizingMode.FitContent &&
           Comparison.IsDefined(lastSize) &&
           Comparison.IsDefined(size) &&
           Comparison.IsDefined(lastComputedSize) &&
           lastSize > size &&
           (lastComputedSize <= size || Comparison.InexactEquals(size, lastComputedSize));
  }
}
