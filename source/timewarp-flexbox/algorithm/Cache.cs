#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Original C++ source: yoga/algorithm/Cache.h, yoga/algorithm/Cache.cpp
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
#endregion

#region Design
// Ports yoga/algorithm/Cache.cpp.
// - CanUseCachedMeasurement: a cached entry with a negative computed width or height is never reused. Reuse is allowed
//   when sizes match exactly, when the cached size was MaxContent and the new size still fits, when the new size is
//   stricter but still valid for the cached measurement, or when the current size is exact (StretchFit) and equals
//   the cached measured size.
#endregion

namespace TimeWarp.Flexbox;

internal static class Cache
{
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

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  private static bool SizeIsExactAndMatchesOldMeasuredSize(
      SizingMode sizeSizingMode,
      float size,
      float lastComputedSize)
  {
    return sizeSizingMode == SizingMode.StretchFit &&
           Comparison.InexactEquals(size, lastComputedSize);
  }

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
