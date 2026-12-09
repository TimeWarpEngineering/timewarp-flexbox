#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Original C++ source: yoga/node/CachedMeasurement.h
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
#endregion

namespace TimeWarp.Flexbox;

internal struct CachedMeasurement : IEquatable<CachedMeasurement>
{
  public float AvailableWidth { get; set; }

  public float AvailableHeight { get; set; }

  public SizingMode WidthSizingMode { get; set; }

  public SizingMode HeightSizingMode { get; set; }

  public float ComputedWidth { get; set; }

  public float ComputedHeight { get; set; }

  public static CachedMeasurement DefaultCachedMeasurement => new()
  {
    AvailableWidth = -1,
    AvailableHeight = -1,
    WidthSizingMode = SizingMode.MaxContent,
    HeightSizingMode = SizingMode.MaxContent,
    ComputedWidth = -1,
    ComputedHeight = -1
  };

  public readonly bool Equals(CachedMeasurement other)
  {
    bool isEqual = WidthSizingMode == other.WidthSizingMode &&
                   HeightSizingMode == other.HeightSizingMode;

    if (!Comparison.IsUndefined(AvailableWidth) ||
        !Comparison.IsUndefined(other.AvailableWidth))
    {
      isEqual = isEqual && AvailableWidth == other.AvailableWidth;
    }

    if (!Comparison.IsUndefined(AvailableHeight) ||
        !Comparison.IsUndefined(other.AvailableHeight))
    {
      isEqual = isEqual && AvailableHeight == other.AvailableHeight;
    }

    if (!Comparison.IsUndefined(ComputedWidth) ||
        !Comparison.IsUndefined(other.ComputedWidth))
    {
      isEqual = isEqual && ComputedWidth == other.ComputedWidth;
    }

    if (!Comparison.IsUndefined(ComputedHeight) ||
        !Comparison.IsUndefined(other.ComputedHeight))
    {
      isEqual = isEqual && ComputedHeight == other.ComputedHeight;
    }

    return isEqual;
  }

  public override readonly bool Equals(object? obj) => obj is CachedMeasurement otherCachedMeasurement && Equals(otherCachedMeasurement);

  public override readonly int GetHashCode() =>
      HashCode.Combine(AvailableWidth, AvailableHeight, WidthSizingMode, HeightSizingMode, ComputedWidth, ComputedHeight);

  public static bool operator ==(CachedMeasurement leftCachedMeasurement, CachedMeasurement rightCachedMeasurement) => leftCachedMeasurement.Equals(rightCachedMeasurement);

  public static bool operator !=(CachedMeasurement leftCachedMeasurement, CachedMeasurement rightCachedMeasurement) => !leftCachedMeasurement.Equals(rightCachedMeasurement);
}
