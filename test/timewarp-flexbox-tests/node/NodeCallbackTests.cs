#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Original C++ tests: tests/YGNodeCallbackTest.cpp
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
#endregion

namespace TimeWarp.Flexbox.Tests.Node_;

using FlexNode = TimeWarp.Flexbox.Node;

/// <summary>
/// Tests for measure and baseline callbacks.
/// Ported from C++ YGNodeCallbackTest.cpp.
/// </summary>
public class NodeCallbackTests
{
  public void hasMeasureFunc_initial()
  {
    FlexNode node = new();
    node.HasMeasureFunc.ShouldBeFalse();
  }

  public void hasMeasureFunc_with_measure_fn()
  {
    FlexNode node = new();
    node.SetMeasureFunc((_, _, _, _, _) => new YGSize());
    node.HasMeasureFunc.ShouldBeTrue();
  }

  public void measure_with_measure_fn()
  {
    FlexNode node = new();

    node.SetMeasureFunc((_, w, wm, h, hm) =>
        new YGSize(w * (int)wm, h / (int)hm));

    node.Measure(23f, MeasureMode.Exactly, 24f, MeasureMode.AtMost)
        .ShouldBe(new YGSize(23f, 12f));
  }

  public void hasMeasureFunc_after_unset()
  {
    FlexNode node = new();
    node.SetMeasureFunc((_, _, _, _, _) => new YGSize());

    node.SetMeasureFunc(null);
    node.HasMeasureFunc.ShouldBeFalse();
  }

  public void hasBaselineFunc_initial()
  {
    FlexNode node = new();
    node.HasBaselineFunc.ShouldBeFalse();
  }

  public void hasBaselineFunc_with_baseline_fn()
  {
    FlexNode node = new();
    node.BaselineFunc = (_, _, _) => 0.0f;
    node.HasBaselineFunc.ShouldBeTrue();
  }

  public void baseline_with_baseline_fn()
  {
    FlexNode node = new();
    node.BaselineFunc = (_, w, h) => w + h;

    node.Baseline(1.25f, 2.5f).ShouldBe(3.75f);
  }

  public void hasBaselineFunc_after_unset()
  {
    FlexNode node = new();
    node.BaselineFunc = (_, _, _) => 0.0f;

    node.BaselineFunc = null;
    node.HasBaselineFunc.ShouldBeFalse();
  }
}
