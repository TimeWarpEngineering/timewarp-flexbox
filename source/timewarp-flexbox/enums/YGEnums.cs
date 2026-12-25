#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Original C++ source: yoga/YGEnums.h, yoga/YGEnums.cpp
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
#endregion

#region Design
// - Edge: Start and End resolve to Left or Right by Direction; Horizontal, Vertical and All are shorthands for setting several edges at once.
// - Align.Stretch is the default for align-items; Align.Auto is only valid for align-self and defers to the parent's align-items.
// - Errata.Classic is every flag except StretchFlexBasis, and Errata.All is every flag; Errata is a bitmask.
// - Gutter.All sets both the column and row gaps.
// - Display.Contents treats the node's children as direct children of the node's parent.
// - MeasureMode.AtMost bounds the size without forcing it; Exactly forces it.
// - Ordinal helpers cast through Unsafe.As, which is valid because every enum uses an int underlying type.
#endregion

namespace TimeWarp.Flexbox;

#region Enums

[OrdinalCount(10)]
public enum Align
{
  Auto = 0,

  FlexStart = 1,

  Center = 2,

  FlexEnd = 3,

  Stretch = 4,

  Baseline = 5,

  SpaceBetween = 6,

  SpaceAround = 7,

  SpaceEvenly = 8
}

[OrdinalCount(2)]
public enum BoxSizing
{
  BorderBox = 0,

  ContentBox = 1
}

[OrdinalCount(2)]
public enum Dimension
{
  Width = 0,

  Height = 1
}

[OrdinalCount(3)]
public enum Direction
{
  Inherit = 0,

  LTR = 1,

  RTL = 2
}

[OrdinalCount(3)]
public enum Display
{
  Flex = 0,

  None = 1,

  Contents = 2
}

[OrdinalCount(9)]
public enum Edge
{
  Left = 0,

  Top = 1,

  Right = 2,

  Bottom = 3,

  Start = 4,

  End = 5,

  Horizontal = 6,

  Vertical = 7,

  All = 8
}

[Flags]
[OrdinalCount(6)]
[System.Diagnostics.CodeAnalysis.SuppressMessage("Usage", "CA2217:Do not mark enums with FlagsAttribute", Justification = "Intentionally uses All/Classic values matching C++ Yoga")]
public enum Errata
{
  None = 0,

  StretchFlexBasis = 1,

  AbsolutePositionWithoutInsetsExcludesPadding = 2,

  AbsolutePercentAgainstInnerSize = 4,

  All = 2147483647,

  Classic = 2147483646
}

[OrdinalCount(1)]
public enum ExperimentalFeature
{
  WebFlexBasis = 0
}

[OrdinalCount(4)]
public enum FlexDirection
{
  Column = 0,

  ColumnReverse = 1,

  Row = 2,

  RowReverse = 3
}

[OrdinalCount(3)]
public enum Gutter
{
  Column = 0,

  Row = 1,

  All = 2
}

[OrdinalCount(6)]
public enum Justify
{
  FlexStart = 0,

  Center = 1,

  FlexEnd = 2,

  SpaceBetween = 3,

  SpaceAround = 4,

  SpaceEvenly = 5
}

[OrdinalCount(6)]
public enum LogLevel
{
  Error = 0,

  Warn = 1,

  Info = 2,

  Debug = 3,

  Verbose = 4,

  Fatal = 5
}

[OrdinalCount(3)]
public enum MeasureMode
{
  Undefined = 0,

  Exactly = 1,

  AtMost = 2
}

[OrdinalCount(2)]
public enum NodeType
{
  Default = 0,

  Text = 1
}

[OrdinalCount(3)]
public enum Overflow
{
  Visible = 0,

  Hidden = 1,

  Scroll = 2
}

[OrdinalCount(3)]
public enum PositionType
{
  Static = 0,

  Relative = 1,

  Absolute = 2
}

[OrdinalCount(7)]
public enum Unit
{
  Undefined = 0,

  Point = 1,

  Percent = 2,

  Auto = 3,

  MaxContent = 4,

  FitContent = 5,

  Stretch = 6
}

[OrdinalCount(3)]
public enum Wrap
{
  NoWrap = 0,

  Wrap = 1,

  WrapReverse = 2
}

[OrdinalCount(4)]
public enum PhysicalEdge
{
  Left = 0,

  Top = 1,

  Right = 2,

  Bottom = 3
}

#endregion

#region YogaEnums Utilities

internal static class YogaEnums
{
  public static int OrdinalCount<TEnum>() where TEnum : struct, Enum
  {
    OrdinalCountAttribute? ordinalCountAttribute = typeof(TEnum).GetCustomAttributes(typeof(OrdinalCountAttribute), false)
        .FirstOrDefault() as OrdinalCountAttribute;

    return ordinalCountAttribute?.Count ?? throw new InvalidOperationException(
        $"Enum {typeof(TEnum).Name} does not have an OrdinalCountAttribute. " +
        "Only Yoga enums with defined ordinal counts can use this method.");
  }

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static int ToUnderlying<TEnum>(TEnum value) where TEnum : struct, Enum
  {
    return Unsafe.As<TEnum, int>(ref value);
  }

  public static IEnumerable<TEnum> Ordinals<TEnum>() where TEnum : struct, Enum
  {
    int count = OrdinalCount<TEnum>();
    for (int i = 0; i < count; i++)
    {
      yield return Unsafe.As<int, TEnum>(ref i);
    }
  }
}

[AttributeUsage(AttributeTargets.Enum, Inherited = false, AllowMultiple = false)]
internal sealed class OrdinalCountAttribute : Attribute
{
  public int Count { get; }

  public OrdinalCountAttribute(int count)
  {
    Count = count;
  }
}

#endregion
