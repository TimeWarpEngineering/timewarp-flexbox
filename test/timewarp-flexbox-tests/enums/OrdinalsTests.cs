#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Original C++ source: tests/OrdinalsTest.cpp
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
#endregion

#region Design
// Ports tests/OrdinalsTest.cpp.
#endregion

namespace TimeWarp.Flexbox.Tests.Enums;

public class OrdinalsTests
{
  public void ArrayCountsCoverAllOrdinals()
  {
    YogaEnums.EdgeCount.ShouldBe(Enum.GetValues<Edge>().Length);
    YogaEnums.GutterCount.ShouldBe(Enum.GetValues<Gutter>().Length);
    YogaEnums.DimensionCount.ShouldBe(Enum.GetValues<Dimension>().Length);
    YogaEnums.PhysicalEdgeCount.ShouldBe(Enum.GetValues<PhysicalEdge>().Length);
  }

  public void ToUnderlyingEdgeValuesReturnsCorrectIntegers()
  {
    YogaEnums.ToUnderlying(Edge.Left).ShouldBe(0);
    YogaEnums.ToUnderlying(Edge.Top).ShouldBe(1);
    YogaEnums.ToUnderlying(Edge.Right).ShouldBe(2);
    YogaEnums.ToUnderlying(Edge.Bottom).ShouldBe(3);
    YogaEnums.ToUnderlying(Edge.Start).ShouldBe(4);
    YogaEnums.ToUnderlying(Edge.End).ShouldBe(5);
    YogaEnums.ToUnderlying(Edge.Horizontal).ShouldBe(6);
    YogaEnums.ToUnderlying(Edge.Vertical).ShouldBe(7);
    YogaEnums.ToUnderlying(Edge.All).ShouldBe(8);
  }
}
