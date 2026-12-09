#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Original C++ source: yoga/algorithm/SizingMode.h
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
#endregion

#region Design
// SizingMode corresponds to the CSS auto box sizes; min-content is missing because Yoga has no
// automatic minimum sizes. See https://www.w3.org/TR/css-sizing-3/#auto-box-sizes and
// https://www.w3.org/TR/css-flexbox-1/#min-size-auto.
// - StretchFit: the size a box takes if its outer size fills the available space; undefined when that
//   space is indefinite. Maps to MeasureMode.Exactly.
// - MaxContent: the ideal size given infinite space, usually the smallest size that fits the contents.
//   Maps to MeasureMode.Undefined.
// - FitContent: when available space is definite, clamp(min-content, stretch-fit, max-content);
//   otherwise max-content. Maps to MeasureMode.AtMost.
// - ToMeasureMode and ToSizingMode throw ArgumentOutOfRangeException for undefined enum values.
#endregion

namespace TimeWarp.Flexbox;

internal enum SizingMode
{
  StretchFit,

  MaxContent,

  FitContent
}

internal static class SizingModeExtensions
{
  public static MeasureMode ToMeasureMode(this SizingMode sizingMode) => sizingMode switch
  {
    SizingMode.StretchFit => MeasureMode.Exactly,
    SizingMode.MaxContent => MeasureMode.Undefined,
    SizingMode.FitContent => MeasureMode.AtMost,
    _ => throw new ArgumentOutOfRangeException(nameof(sizingMode), sizingMode, "Invalid SizingMode")
  };

  public static SizingMode ToSizingMode(this MeasureMode measureMode) => measureMode switch
  {
    MeasureMode.Exactly => SizingMode.StretchFit,
    MeasureMode.Undefined => SizingMode.MaxContent,
    MeasureMode.AtMost => SizingMode.FitContent,
    _ => throw new ArgumentOutOfRangeException(nameof(measureMode), measureMode, "Invalid MeasureMode")
  };
}
