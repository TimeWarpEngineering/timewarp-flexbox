#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Original C++ source: yoga/node/CachedMeasurement.h
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
#endregion

namespace TimeWarp.Flexbox;

internal struct CachedMeasurement
{
  public float AvailableWidth { get; set; }

  public float AvailableHeight { get; set; }

  public SizingMode WidthSizingMode { get; set; }

  public SizingMode HeightSizingMode { get; set; }

  public float ComputedWidth { get; set; }

  public float ComputedHeight { get; set; }
}
