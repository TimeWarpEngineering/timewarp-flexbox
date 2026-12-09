#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Original C++ tests: tests/YGDirtiedTest.cpp
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
#endregion

namespace TimeWarp.Flexbox.Tests.Node_;

using FlexNode = TimeWarp.Flexbox.Node;

/// <summary>
/// Tests for the dirtied callback.
/// Ported from C++ YGDirtiedTest.cpp.
/// </summary>
public class DirtiedTests
{
  public void dirtied()
  {
    FlexNode rootNode = new();
    rootNode.Style.AlignItems = Align.FlexStart;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    int dirtiedCount = 0;
    rootNode.DirtiedFunc = _ => dirtiedCount++;

    dirtiedCount.ShouldBe(0);

    // `dirtied` MUST be called in case of explicit dirtying.
    rootNode.SetDirty(true);
    dirtiedCount.ShouldBe(1);

    // `dirtied` MUST be called ONCE.
    rootNode.SetDirty(true);
    dirtiedCount.ShouldBe(1);
  }

  public void dirtied_propagation()
  {
    FlexNode rootNode = new();
    rootNode.Style.AlignItems = Align.FlexStart;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode rootChild0Node = new();
    rootChild0Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50f));
    rootChild0Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(20f));
    rootNode.InsertChild(rootChild0Node, 0);

    FlexNode rootChild1Node = new();
    rootChild1Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50f));
    rootChild1Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(20f));
    rootNode.InsertChild(rootChild1Node, 1);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    int dirtiedCount = 0;
    rootNode.DirtiedFunc = _ => dirtiedCount++;

    dirtiedCount.ShouldBe(0);

    // `dirtied` MUST be called for the first time.
    rootChild0Node.MarkDirtyAndPropagate();
    dirtiedCount.ShouldBe(1);

    // `dirtied` must NOT be called for the second time.
    rootChild0Node.MarkDirtyAndPropagate();
    dirtiedCount.ShouldBe(1);
  }

  public void dirtied_hierarchy()
  {
    FlexNode rootNode = new();
    rootNode.Style.AlignItems = Align.FlexStart;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode rootChild0Node = new();
    rootChild0Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50f));
    rootChild0Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(20f));
    rootNode.InsertChild(rootChild0Node, 0);

    FlexNode rootChild1Node = new();
    rootChild1Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50f));
    rootChild1Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(20f));
    rootNode.InsertChild(rootChild1Node, 1);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    int dirtiedCount = 0;
    rootChild0Node.DirtiedFunc = _ => dirtiedCount++;

    dirtiedCount.ShouldBe(0);

    // `dirtied` must NOT be called for descendants.
    rootNode.MarkDirtyAndPropagate();
    dirtiedCount.ShouldBe(0);

    // `dirtied` must NOT be called for the sibling node.
    rootChild1Node.MarkDirtyAndPropagate();
    dirtiedCount.ShouldBe(0);

    // `dirtied` MUST be called in case of explicit dirtying.
    rootChild0Node.MarkDirtyAndPropagate();
    dirtiedCount.ShouldBe(1);
  }
}
