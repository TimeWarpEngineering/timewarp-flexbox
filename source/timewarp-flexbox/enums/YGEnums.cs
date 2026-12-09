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
// - Errata.Classic is every flag except None, and Errata.All is every flag; Errata is a bitmask.
// - Gutter.All sets both the column and row gaps.
// - Display.Contents treats the node's children as direct children of the node's parent.
// - MeasureMode.AtMost bounds the size without forcing it; Exactly forces it.
// - ToCssString conversions return the CSS keyword for CSS-derived enums.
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

  public static int BitCount<TEnum>() where TEnum : struct, Enum
  {
    int count = OrdinalCount<TEnum>();
    if (count <= 1)
    {
      return 0;
    }

    return BitWidth((uint)(count - 1));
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

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  private static int BitWidth(uint value)
  {
    if (value == 0)
    {
      return 0;
    }

    return 32 - System.Numerics.BitOperations.LeadingZeroCount(value);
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

#region String Conversion Extensions

internal static class YogaEnumExtensions
{
  public static string ToCssString(this Align align) => align switch
  {
    Align.Auto => "auto",
    Align.FlexStart => "flex-start",
    Align.Center => "center",
    Align.FlexEnd => "flex-end",
    Align.Stretch => "stretch",
    Align.Baseline => "baseline",
    Align.SpaceBetween => "space-between",
    Align.SpaceAround => "space-around",
    Align.SpaceEvenly => "space-evenly",
    _ => "unknown"
  };

  public static string ToCssString(this BoxSizing boxSizing) => boxSizing switch
  {
    BoxSizing.BorderBox => "border-box",
    BoxSizing.ContentBox => "content-box",
    _ => "unknown"
  };

  public static string ToCssString(this Dimension dimension) => dimension switch
  {
    Dimension.Width => "width",
    Dimension.Height => "height",
    _ => "unknown"
  };

  public static string ToCssString(this Direction direction) => direction switch
  {
    Direction.Inherit => "inherit",
    Direction.LTR => "ltr",
    Direction.RTL => "rtl",
    _ => "unknown"
  };

  public static string ToCssString(this Display display) => display switch
  {
    Display.Flex => "flex",
    Display.None => "none",
    Display.Contents => "contents",
    _ => "unknown"
  };

  public static string ToCssString(this Edge edge) => edge switch
  {
    Edge.Left => "left",
    Edge.Top => "top",
    Edge.Right => "right",
    Edge.Bottom => "bottom",
    Edge.Start => "start",
    Edge.End => "end",
    Edge.Horizontal => "horizontal",
    Edge.Vertical => "vertical",
    Edge.All => "all",
    _ => "unknown"
  };

  public static string ToCssString(this Errata errata) => errata switch
  {
    Errata.None => "none",
    Errata.StretchFlexBasis => "stretch-flex-basis",
    Errata.AbsolutePositionWithoutInsetsExcludesPadding => "absolute-position-without-insets-excludes-padding",
    Errata.AbsolutePercentAgainstInnerSize => "absolute-percent-against-inner-size",
    Errata.All => "all",
    Errata.Classic => "classic",
    _ => "unknown"
  };

  public static string ToCssString(this ExperimentalFeature experimentalFeature) => experimentalFeature switch
  {
    ExperimentalFeature.WebFlexBasis => "web-flex-basis",
    _ => "unknown"
  };

  public static string ToCssString(this FlexDirection flexDirection) => flexDirection switch
  {
    FlexDirection.Column => "column",
    FlexDirection.ColumnReverse => "column-reverse",
    FlexDirection.Row => "row",
    FlexDirection.RowReverse => "row-reverse",
    _ => "unknown"
  };

  public static string ToCssString(this Gutter gutter) => gutter switch
  {
    Gutter.Column => "column",
    Gutter.Row => "row",
    Gutter.All => "all",
    _ => "unknown"
  };

  public static string ToCssString(this Justify justify) => justify switch
  {
    Justify.FlexStart => "flex-start",
    Justify.Center => "center",
    Justify.FlexEnd => "flex-end",
    Justify.SpaceBetween => "space-between",
    Justify.SpaceAround => "space-around",
    Justify.SpaceEvenly => "space-evenly",
    _ => "unknown"
  };

  public static string ToCssString(this LogLevel logLevel) => logLevel switch
  {
    LogLevel.Error => "error",
    LogLevel.Warn => "warn",
    LogLevel.Info => "info",
    LogLevel.Debug => "debug",
    LogLevel.Verbose => "verbose",
    LogLevel.Fatal => "fatal",
    _ => "unknown"
  };

  public static string ToCssString(this MeasureMode measureMode) => measureMode switch
  {
    MeasureMode.Undefined => "undefined",
    MeasureMode.Exactly => "exactly",
    MeasureMode.AtMost => "at-most",
    _ => "unknown"
  };

  public static string ToCssString(this NodeType nodeType) => nodeType switch
  {
    NodeType.Default => "default",
    NodeType.Text => "text",
    _ => "unknown"
  };

  public static string ToCssString(this Overflow overflow) => overflow switch
  {
    Overflow.Visible => "visible",
    Overflow.Hidden => "hidden",
    Overflow.Scroll => "scroll",
    _ => "unknown"
  };

  public static string ToCssString(this PositionType positionType) => positionType switch
  {
    PositionType.Static => "static",
    PositionType.Relative => "relative",
    PositionType.Absolute => "absolute",
    _ => "unknown"
  };

  public static string ToCssString(this Unit unit) => unit switch
  {
    Unit.Undefined => "undefined",
    Unit.Point => "point",
    Unit.Percent => "percent",
    Unit.Auto => "auto",
    Unit.MaxContent => "max-content",
    Unit.FitContent => "fit-content",
    Unit.Stretch => "stretch",
    _ => "unknown"
  };

  public static string ToCssString(this Wrap wrap) => wrap switch
  {
    Wrap.NoWrap => "no-wrap",
    Wrap.Wrap => "wrap",
    Wrap.WrapReverse => "wrap-reverse",
    _ => "unknown"
  };

  public static string ToCssString(this PhysicalEdge physicalEdge) => physicalEdge switch
  {
    PhysicalEdge.Left => "left",
    PhysicalEdge.Top => "top",
    PhysicalEdge.Right => "right",
    PhysicalEdge.Bottom => "bottom",
    _ => "unknown"
  };
}

#endregion
