#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Original C++ source: tests/OrdinalsTest.cpp
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
#endregion

#region Design
// Ports tests/OrdinalsTest.cpp.
// BitCount: 9 Edge ordinals (0-8) need 4 bits, since the max value 8 is 1000 in binary.
#endregion

namespace TimeWarp.Flexbox.Tests.Enums;

public class OrdinalsTests
{
  public void OrdinalsIterationProducesAllEdgeValuesInOrder()
  {
    Queue<Edge> expectedEdges = new(new[]
    {
            Edge.Left,
            Edge.Top,
            Edge.Right,
            Edge.Bottom,
            Edge.Start,
            Edge.End,
            Edge.Horizontal,
            Edge.Vertical,
            Edge.All
        });

    foreach (Edge edge in YogaEnums.Ordinals<Edge>())
    {
      expectedEdges.Count.ShouldBeGreaterThan(0, "More edges iterated than expected");
      edge.ShouldBe(expectedEdges.Dequeue());
    }

    expectedEdges.Count.ShouldBe(0, "Not all expected edges were iterated");
  }

  public void OrdinalCountEdgeReturns9()
  {
    YogaEnums.OrdinalCount<Edge>().ShouldBe(9);
  }

  public void BitCountEdgeReturns4()
  {
    YogaEnums.BitCount<Edge>().ShouldBe(4);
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

  public void OrdinalCountEnumWithoutAttributeThrows()
  {
    Should.Throw<InvalidOperationException>(() => YogaEnums.OrdinalCount<DayOfWeek>());
  }
}
