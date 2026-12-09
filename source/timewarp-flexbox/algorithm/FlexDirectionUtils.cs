#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Original C++ source: yoga/algorithm/FlexDirection.h
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
#endregion

namespace TimeWarp.Flexbox;

internal static class FlexDirectionUtils
{
  public static bool IsRow(this FlexDirection flexDirection)
  {
    return flexDirection is FlexDirection.Row or FlexDirection.RowReverse;
  }

  public static bool IsColumn(this FlexDirection flexDirection)
  {
    return flexDirection is FlexDirection.Column or FlexDirection.ColumnReverse;
  }

  public static FlexDirection ResolveDirection(this FlexDirection flexDirection, Direction direction)
  {
    if (direction == Direction.RTL)
    {
      if (flexDirection == FlexDirection.Row)
      {
        return FlexDirection.RowReverse;
      }
      else if (flexDirection == FlexDirection.RowReverse)
      {
        return FlexDirection.Row;
      }
    }

    return flexDirection;
  }

  public static FlexDirection ResolveCrossDirection(this FlexDirection flexDirection, Direction direction)
  {
    return flexDirection.IsColumn()
        ? FlexDirection.Row.ResolveDirection(direction)
        : FlexDirection.Column;
  }

  public static PhysicalEdge FlexStartEdge(this FlexDirection flexDirection) => flexDirection switch
  {
    FlexDirection.Column => PhysicalEdge.Top,
    FlexDirection.ColumnReverse => PhysicalEdge.Bottom,
    FlexDirection.Row => PhysicalEdge.Left,
    FlexDirection.RowReverse => PhysicalEdge.Right,
    _ => throw new ArgumentOutOfRangeException(nameof(flexDirection), flexDirection, "Invalid FlexDirection")
  };

  public static PhysicalEdge FlexEndEdge(this FlexDirection flexDirection) => flexDirection switch
  {
    FlexDirection.Column => PhysicalEdge.Bottom,
    FlexDirection.ColumnReverse => PhysicalEdge.Top,
    FlexDirection.Row => PhysicalEdge.Right,
    FlexDirection.RowReverse => PhysicalEdge.Left,
    _ => throw new ArgumentOutOfRangeException(nameof(flexDirection), flexDirection, "Invalid FlexDirection")
  };

  public static PhysicalEdge InlineStartEdge(this FlexDirection flexDirection, Direction direction)
  {
    if (flexDirection.IsRow())
    {
      return direction == Direction.RTL ? PhysicalEdge.Right : PhysicalEdge.Left;
    }

    return PhysicalEdge.Top;
  }

  public static PhysicalEdge InlineEndEdge(this FlexDirection flexDirection, Direction direction)
  {
    if (flexDirection.IsRow())
    {
      return direction == Direction.RTL ? PhysicalEdge.Left : PhysicalEdge.Right;
    }

    return PhysicalEdge.Bottom;
  }

  public static Dimension GetDimension(this FlexDirection flexDirection) => flexDirection switch
  {
    FlexDirection.Column or FlexDirection.ColumnReverse => Dimension.Height,
    FlexDirection.Row or FlexDirection.RowReverse => Dimension.Width,
    _ => throw new ArgumentOutOfRangeException(nameof(flexDirection), flexDirection, "Invalid FlexDirection")
  };
}
