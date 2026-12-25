#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Original C++ source: yoga/style/Style.h
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
#endregion

#region Design
// - Owner: the node owning this style is marked dirty when a style value changes. In C++ Yoga mutation goes
//   through YGNodeStyleSet* -> updateStyle, which compares old and new and dirties only on change. This port
//   exposes Style directly, so the same compare-and-dirty lives in the setters.
// - Aspect ratio: degenerate values act as auto (https://drafts.csswg.org/css-sizing-4/#valdef-aspect-ratio-ratio).
// - Total margin for an axis does not depend on direction, so it hardcodes LTR to avoid piping direction through.
// - Store typed values directly. Yoga's packed handles would require separate managed pool and buffer
//   objects here, plus encoding and decoding for each access.
#endregion

namespace TimeWarp.Flexbox;

public sealed class Style
{
  public const float DefaultFlexGrow = 0.0f;

  public const float DefaultFlexShrink = 0.0f;

  public const float WebDefaultFlexShrink = 1.0f;

  #region Private Fields

  private static readonly Style DefaultStyle = new();

  private readonly StyleLength[] MarginValues = new StyleLength[YogaEnums.EdgeCount];
  private readonly StyleLength[] PositionValues = new StyleLength[YogaEnums.EdgeCount];
  private readonly StyleLength[] PaddingValues = new StyleLength[YogaEnums.EdgeCount];
  private readonly StyleLength[] BorderValues = new StyleLength[YogaEnums.EdgeCount];
  private readonly StyleLength[] GapValues = new StyleLength[YogaEnums.GutterCount];
  private readonly StyleSizeLength[] DimensionValues = [StyleSizeLength.Auto, StyleSizeLength.Auto];
  private readonly StyleSizeLength[] MinDimensionValues = new StyleSizeLength[YogaEnums.DimensionCount];
  private readonly StyleSizeLength[] MaxDimensionValues = new StyleSizeLength[YogaEnums.DimensionCount];

  internal Node? OwnerNode;

  #endregion

  #region Enum Properties

  public Direction Direction
  {
    get;
    set => Store(ref field, value);
  } = Direction.Inherit;

  public FlexDirection FlexDirection
  {
    get;
    set => Store(ref field, value);
  } = FlexDirection.Column;

  [TypeStemIdentifier("Public Yoga API name; renaming it would break consumers")]
  public Justify JustifyContent
  {
    get;
    set => Store(ref field, value);
  } = Justify.FlexStart;

  [TypeStemIdentifier("Public Yoga API name; renaming it would break consumers")]
  public Align AlignContent
  {
    get;
    set => Store(ref field, value);
  } = Align.FlexStart;

  [TypeStemIdentifier("Public Yoga API name; renaming it would break consumers")]
  public Align AlignItems
  {
    get;
    set => Store(ref field, value);
  } = Align.Stretch;

  [TypeStemIdentifier("Public Yoga API name; renaming it would break consumers")]
  public Align AlignSelf
  {
    get;
    set => Store(ref field, value);
  } = Align.Auto;

  public PositionType PositionType
  {
    get;
    set => Store(ref field, value);
  } = PositionType.Relative;

  public Wrap FlexWrap
  {
    get;
    set => Store(ref field, value);
  } = Wrap.NoWrap;

  public Overflow Overflow
  {
    get;
    set => Store(ref field, value);
  } = Overflow.Visible;

  public Display Display
  {
    get;
    set => Store(ref field, value);
  } = Display.Flex;

  public BoxSizing BoxSizing
  {
    get;
    set => Store(ref field, value);
  } = BoxSizing.BorderBox;

  #endregion

  #region Flex Properties

  [TypeStemIdentifier("Public Yoga API name; renaming it would break consumers")]
  public FloatOptional Flex
  {
    get;
    set => Store(ref field, value);
  } = FloatOptional.Undefined;

  [TypeStemIdentifier("Public Yoga API name; renaming it would break consumers")]
  public FloatOptional FlexGrow
  {
    get;
    set => Store(ref field, value);
  } = FloatOptional.Undefined;

  [TypeStemIdentifier("Public Yoga API name; renaming it would break consumers")]
  public FloatOptional FlexShrink
  {
    get;
    set => Store(ref field, value);
  } = FloatOptional.Undefined;

  [TypeStemIdentifier("Public Yoga API name; renaming it would break consumers")]
  public StyleSizeLength FlexBasis
  {
    get;
    set => Store(ref field, value);
  } = StyleSizeLength.Auto;

  #endregion

  #region Edge Properties (Margin, Position, Padding, Border)

  public StyleLength GetMargin(Edge edge) => MarginValues[YogaEnums.ToUnderlying(edge)];

  public void SetMargin(Edge edge, StyleLength styleLength) => Store(ref MarginValues[YogaEnums.ToUnderlying(edge)], styleLength);

  public StyleLength GetPosition(Edge edge) => PositionValues[YogaEnums.ToUnderlying(edge)];

  public void SetPosition(Edge edge, StyleLength styleLength) => Store(ref PositionValues[YogaEnums.ToUnderlying(edge)], styleLength);

  public StyleLength GetPadding(Edge edge) => PaddingValues[YogaEnums.ToUnderlying(edge)];

  public void SetPadding(Edge edge, StyleLength styleLength) => Store(ref PaddingValues[YogaEnums.ToUnderlying(edge)], styleLength);

  public StyleLength GetBorder(Edge edge) => BorderValues[YogaEnums.ToUnderlying(edge)];

  public void SetBorder(Edge edge, StyleLength styleLength) => Store(ref BorderValues[YogaEnums.ToUnderlying(edge)], styleLength);

  public StyleLength GetGap(Gutter gutter) => GapValues[YogaEnums.ToUnderlying(gutter)];

  public void SetGap(Gutter gutter, StyleLength styleLength) => Store(ref GapValues[YogaEnums.ToUnderlying(gutter)], styleLength);

  #endregion

  #region Dimension Properties

  public StyleSizeLength GetDimension(Dimension dimension) => DimensionValues[YogaEnums.ToUnderlying(dimension)];

  public void SetDimension(Dimension dimension, StyleSizeLength styleSizeLength) => Store(ref DimensionValues[YogaEnums.ToUnderlying(dimension)], styleSizeLength);

  public StyleSizeLength GetMinDimension(Dimension dimension) => MinDimensionValues[YogaEnums.ToUnderlying(dimension)];

  public void SetMinDimension(Dimension dimension, StyleSizeLength styleSizeLength) => Store(ref MinDimensionValues[YogaEnums.ToUnderlying(dimension)], styleSizeLength);

  public StyleSizeLength GetMaxDimension(Dimension dimension) => MaxDimensionValues[YogaEnums.ToUnderlying(dimension)];

  public void SetMaxDimension(Dimension dimension, StyleSizeLength styleSizeLength) => Store(ref MaxDimensionValues[YogaEnums.ToUnderlying(dimension)], styleSizeLength);

  internal FloatOptional ResolvedMinDimension(Direction direction, Dimension dimension, float referenceLength, float ownerWidth)
  {
    FloatOptional floatOptional = GetMinDimension(dimension).Resolve(referenceLength);
    if (BoxSizing == BoxSizing.BorderBox)
    {
      return floatOptional;
    }

    FloatOptional dimensionPaddingAndBorderFloatOptional = new(ComputePaddingAndBorderForDimension(direction, dimension, ownerWidth));
    return floatOptional + (dimensionPaddingAndBorderFloatOptional.IsDefined ? dimensionPaddingAndBorderFloatOptional : new FloatOptional(0.0f));
  }

  internal FloatOptional ResolvedMaxDimension(Direction direction, Dimension dimension, float referenceLength, float ownerWidth)
  {
    FloatOptional floatOptional = GetMaxDimension(dimension).Resolve(referenceLength);
    if (BoxSizing == BoxSizing.BorderBox)
    {
      return floatOptional;
    }

    FloatOptional dimensionPaddingAndBorderFloatOptional = new(ComputePaddingAndBorderForDimension(direction, dimension, ownerWidth));
    return floatOptional + (dimensionPaddingAndBorderFloatOptional.IsDefined ? dimensionPaddingAndBorderFloatOptional : new FloatOptional(0.0f));
  }

  [TypeStemIdentifier("Public Yoga API name; renaming it would break consumers")]
  public FloatOptional AspectRatio
  {
    get;
    set
    {
      FloatOptional normalizedFloatOptional = value == 0.0f || float.IsInfinity(value.Unwrap())
          ? FloatOptional.Undefined
          : value;
      Store(ref field, normalizedFloatOptional);
    }
  } = FloatOptional.Undefined;

  #endregion

  #region Owner Dirtying

  private void Store<T>(ref T target, T value) where T : struct
  {
    if (!EqualityComparer<T>.Default.Equals(target, value))
    {
      target = value;
      OwnerNode?.MarkDirtyAndPropagate();
    }
  }

  #endregion

  #region Copy and Reset

  internal void Reset() => CopyFrom(DefaultStyle);

  internal void CopyFrom(Style otherStyle)
  {
    Direction = otherStyle.Direction;
    FlexDirection = otherStyle.FlexDirection;
    JustifyContent = otherStyle.JustifyContent;
    AlignContent = otherStyle.AlignContent;
    AlignItems = otherStyle.AlignItems;
    AlignSelf = otherStyle.AlignSelf;
    PositionType = otherStyle.PositionType;
    FlexWrap = otherStyle.FlexWrap;
    Overflow = otherStyle.Overflow;
    Display = otherStyle.Display;
    BoxSizing = otherStyle.BoxSizing;
    Flex = otherStyle.Flex;
    FlexGrow = otherStyle.FlexGrow;
    FlexShrink = otherStyle.FlexShrink;
    FlexBasis = otherStyle.FlexBasis;
    AspectRatio = otherStyle.AspectRatio;

    CopyValues(otherStyle.MarginValues, MarginValues);
    CopyValues(otherStyle.PositionValues, PositionValues);
    CopyValues(otherStyle.PaddingValues, PaddingValues);
    CopyValues(otherStyle.BorderValues, BorderValues);
    CopyValues(otherStyle.GapValues, GapValues);
    CopyValues(otherStyle.DimensionValues, DimensionValues);
    CopyValues(otherStyle.MinDimensionValues, MinDimensionValues);
    CopyValues(otherStyle.MaxDimensionValues, MaxDimensionValues);
  }

  private void CopyValues<T>(T[] source, T[] destination) where T : struct
  {
    if (!source.AsSpan().SequenceEqual(destination))
    {
      source.CopyTo(destination, 0);
      OwnerNode?.MarkDirtyAndPropagate();
    }
  }

  #endregion

  #region Inset Query Methods

  internal bool HorizontalInsetsDefined()
  {
    return PositionValues[YogaEnums.ToUnderlying(Edge.Left)].IsDefined ||
           PositionValues[YogaEnums.ToUnderlying(Edge.Right)].IsDefined ||
           PositionValues[YogaEnums.ToUnderlying(Edge.All)].IsDefined ||
           PositionValues[YogaEnums.ToUnderlying(Edge.Horizontal)].IsDefined ||
           PositionValues[YogaEnums.ToUnderlying(Edge.Start)].IsDefined ||
           PositionValues[YogaEnums.ToUnderlying(Edge.End)].IsDefined;
  }

  internal bool VerticalInsetsDefined()
  {
    return PositionValues[YogaEnums.ToUnderlying(Edge.Top)].IsDefined ||
           PositionValues[YogaEnums.ToUnderlying(Edge.Bottom)].IsDefined ||
           PositionValues[YogaEnums.ToUnderlying(Edge.All)].IsDefined ||
           PositionValues[YogaEnums.ToUnderlying(Edge.Vertical)].IsDefined;
  }

  internal bool IsFlexStartPositionDefined(FlexDirection flexDirection, Direction direction)
  {
    return ComputePosition(flexDirection.FlexStartEdge(), direction).IsDefined;
  }

  internal bool IsFlexStartPositionAuto(FlexDirection flexDirection, Direction direction)
  {
    return ComputePosition(flexDirection.FlexStartEdge(), direction).IsAuto;
  }

  internal bool IsInlineStartPositionDefined(FlexDirection flexDirection, Direction direction)
  {
    return ComputePosition(flexDirection.InlineStartEdge(direction), direction).IsDefined;
  }

  internal bool IsInlineStartPositionAuto(FlexDirection flexDirection, Direction direction)
  {
    return ComputePosition(flexDirection.InlineStartEdge(direction), direction).IsAuto;
  }

  internal bool IsFlexEndPositionDefined(FlexDirection flexDirection, Direction direction)
  {
    return ComputePosition(flexDirection.FlexEndEdge(), direction).IsDefined;
  }

  internal bool IsFlexEndPositionAuto(FlexDirection flexDirection, Direction direction)
  {
    return ComputePosition(flexDirection.FlexEndEdge(), direction).IsAuto;
  }

  internal bool IsInlineEndPositionDefined(FlexDirection flexDirection, Direction direction)
  {
    return ComputePosition(flexDirection.InlineEndEdge(direction), direction).IsDefined;
  }

  internal bool IsInlineEndPositionAuto(FlexDirection flexDirection, Direction direction)
  {
    return ComputePosition(flexDirection.InlineEndEdge(direction), direction).IsAuto;
  }

  #endregion

  #region Compute Position Methods

  internal float ComputeFlexStartPosition(FlexDirection flexDirection, Direction direction, float axisSize)
  {
    return ComputePosition(flexDirection.FlexStartEdge(), direction)
        .Resolve(axisSize)
        .UnwrapOrDefault(0.0f);
  }

  internal float ComputeInlineStartPosition(FlexDirection flexDirection, Direction direction, float axisSize)
  {
    return ComputePosition(flexDirection.InlineStartEdge(direction), direction)
        .Resolve(axisSize)
        .UnwrapOrDefault(0.0f);
  }

  internal float ComputeFlexEndPosition(FlexDirection flexDirection, Direction direction, float axisSize)
  {
    return ComputePosition(flexDirection.FlexEndEdge(), direction)
        .Resolve(axisSize)
        .UnwrapOrDefault(0.0f);
  }

  internal float ComputeInlineEndPosition(FlexDirection flexDirection, Direction direction, float axisSize)
  {
    return ComputePosition(flexDirection.InlineEndEdge(direction), direction)
        .Resolve(axisSize)
        .UnwrapOrDefault(0.0f);
  }

  #endregion

  #region Compute Margin Methods

  internal float ComputeFlexStartMargin(FlexDirection flexDirection, Direction direction, float widthSize)
  {
    return ComputeMargin(flexDirection.FlexStartEdge(), direction)
        .Resolve(widthSize)
        .UnwrapOrDefault(0.0f);
  }

  internal float ComputeInlineStartMargin(FlexDirection flexDirection, Direction direction, float widthSize)
  {
    return ComputeMargin(flexDirection.InlineStartEdge(direction), direction)
        .Resolve(widthSize)
        .UnwrapOrDefault(0.0f);
  }

  internal float ComputeFlexEndMargin(FlexDirection flexDirection, Direction direction, float widthSize)
  {
    return ComputeMargin(flexDirection.FlexEndEdge(), direction)
        .Resolve(widthSize)
        .UnwrapOrDefault(0.0f);
  }

  internal float ComputeInlineEndMargin(FlexDirection flexDirection, Direction direction, float widthSize)
  {
    return ComputeMargin(flexDirection.InlineEndEdge(direction), direction)
        .Resolve(widthSize)
        .UnwrapOrDefault(0.0f);
  }

  internal bool FlexStartMarginIsAuto(FlexDirection flexDirection, Direction direction)
  {
    return ComputeMargin(flexDirection.FlexStartEdge(), direction).IsAuto;
  }

  internal bool FlexEndMarginIsAuto(FlexDirection flexDirection, Direction direction)
  {
    return ComputeMargin(flexDirection.FlexEndEdge(), direction).IsAuto;
  }

  #endregion

  #region Compute Border Methods

  internal float ComputeFlexStartBorder(FlexDirection flexDirection, Direction direction)
  {
    return Comparison.MaxOrDefined(
        ComputeBorder(flexDirection.FlexStartEdge(), direction).Resolve(0.0f).Unwrap(),
        0.0f);
  }

  internal float ComputeInlineStartBorder(FlexDirection flexDirection, Direction direction)
  {
    return Comparison.MaxOrDefined(
        ComputeBorder(flexDirection.InlineStartEdge(direction), direction).Resolve(0.0f).Unwrap(),
        0.0f);
  }

  internal float ComputeFlexEndBorder(FlexDirection flexDirection, Direction direction)
  {
    return Comparison.MaxOrDefined(
        ComputeBorder(flexDirection.FlexEndEdge(), direction).Resolve(0.0f).Unwrap(),
        0.0f);
  }

  internal float ComputeInlineEndBorder(FlexDirection flexDirection, Direction direction)
  {
    return Comparison.MaxOrDefined(
        ComputeBorder(flexDirection.InlineEndEdge(direction), direction).Resolve(0.0f).Unwrap(),
        0.0f);
  }

  #endregion

  #region Compute Padding Methods

  internal float ComputeFlexStartPadding(FlexDirection flexDirection, Direction direction, float widthSize)
  {
    return Comparison.MaxOrDefined(
        ComputePadding(flexDirection.FlexStartEdge(), direction).Resolve(widthSize).Unwrap(),
        0.0f);
  }

  internal float ComputeInlineStartPadding(FlexDirection flexDirection, Direction direction, float widthSize)
  {
    return Comparison.MaxOrDefined(
        ComputePadding(flexDirection.InlineStartEdge(direction), direction).Resolve(widthSize).Unwrap(),
        0.0f);
  }

  internal float ComputeFlexEndPadding(FlexDirection flexDirection, Direction direction, float widthSize)
  {
    return Comparison.MaxOrDefined(
        ComputePadding(flexDirection.FlexEndEdge(), direction).Resolve(widthSize).Unwrap(),
        0.0f);
  }

  internal float ComputeInlineEndPadding(FlexDirection flexDirection, Direction direction, float widthSize)
  {
    return Comparison.MaxOrDefined(
        ComputePadding(flexDirection.InlineEndEdge(direction), direction).Resolve(widthSize).Unwrap(),
        0.0f);
  }

  #endregion

  #region Compute Padding+Border Methods

  internal float ComputeInlineStartPaddingAndBorder(FlexDirection flexDirection, Direction direction, float widthSize)
  {
    return ComputeInlineStartPadding(flexDirection, direction, widthSize) +
           ComputeInlineStartBorder(flexDirection, direction);
  }

  internal float ComputeFlexStartPaddingAndBorder(FlexDirection flexDirection, Direction direction, float widthSize)
  {
    return ComputeFlexStartPadding(flexDirection, direction, widthSize) +
           ComputeFlexStartBorder(flexDirection, direction);
  }

  internal float ComputeInlineEndPaddingAndBorder(FlexDirection flexDirection, Direction direction, float widthSize)
  {
    return ComputeInlineEndPadding(flexDirection, direction, widthSize) +
           ComputeInlineEndBorder(flexDirection, direction);
  }

  internal float ComputeFlexEndPaddingAndBorder(FlexDirection flexDirection, Direction direction, float widthSize)
  {
    return ComputeFlexEndPadding(flexDirection, direction, widthSize) +
           ComputeFlexEndBorder(flexDirection, direction);
  }

  internal float ComputePaddingAndBorderForDimension(Direction direction, Dimension dimension, float widthSize)
  {
    FlexDirection forDimensionFlexDirection = dimension == Dimension.Width
        ? FlexDirection.Row
        : FlexDirection.Column;

    return ComputeFlexStartPaddingAndBorder(forDimensionFlexDirection, direction, widthSize) +
           ComputeFlexEndPaddingAndBorder(forDimensionFlexDirection, direction, widthSize);
  }

  internal float ComputeBorderForAxis(FlexDirection flexDirection)
  {
    return ComputeInlineStartBorder(flexDirection, Direction.LTR) +
           ComputeInlineEndBorder(flexDirection, Direction.LTR);
  }

  internal float ComputeMarginForAxis(FlexDirection flexDirection, float widthSize)
  {
    return ComputeInlineStartMargin(flexDirection, Direction.LTR, widthSize) +
           ComputeInlineEndMargin(flexDirection, Direction.LTR, widthSize);
  }

  internal float ComputeGapForAxis(FlexDirection flexDirection, float ownerSize)
  {
    StyleLength gapStyleLength = flexDirection.IsRow() ? ComputeColumnGap() : ComputeRowGap();
    return Comparison.MaxOrDefined(gapStyleLength.Resolve(ownerSize).Unwrap(), 0.0f);
  }

  #endregion

  #region Private Edge Computation Methods

  private StyleLength ComputeColumnGap()
  {
    if (GapValues[YogaEnums.ToUnderlying(Gutter.Column)].IsDefined)
    {
      return GapValues[YogaEnums.ToUnderlying(Gutter.Column)];
    }

    return GapValues[YogaEnums.ToUnderlying(Gutter.All)];
  }

  private StyleLength ComputeRowGap()
  {
    if (GapValues[YogaEnums.ToUnderlying(Gutter.Row)].IsDefined)
    {
      return GapValues[YogaEnums.ToUnderlying(Gutter.Row)];
    }

    return GapValues[YogaEnums.ToUnderlying(Gutter.All)];
  }

  private static StyleLength ComputeLeftEdge(StyleLength[] edges, Direction layoutDirection)
  {
    if (layoutDirection == Direction.LTR && edges[YogaEnums.ToUnderlying(Edge.Start)].IsDefined)
    {
      return edges[YogaEnums.ToUnderlying(Edge.Start)];
    }
    else if (layoutDirection == Direction.RTL && edges[YogaEnums.ToUnderlying(Edge.End)].IsDefined)
    {
      return edges[YogaEnums.ToUnderlying(Edge.End)];
    }
    else if (edges[YogaEnums.ToUnderlying(Edge.Left)].IsDefined)
    {
      return edges[YogaEnums.ToUnderlying(Edge.Left)];
    }
    else if (edges[YogaEnums.ToUnderlying(Edge.Horizontal)].IsDefined)
    {
      return edges[YogaEnums.ToUnderlying(Edge.Horizontal)];
    }

    return edges[YogaEnums.ToUnderlying(Edge.All)];
  }

  private static StyleLength ComputeTopEdge(StyleLength[] edges)
  {
    if (edges[YogaEnums.ToUnderlying(Edge.Top)].IsDefined)
    {
      return edges[YogaEnums.ToUnderlying(Edge.Top)];
    }
    else if (edges[YogaEnums.ToUnderlying(Edge.Vertical)].IsDefined)
    {
      return edges[YogaEnums.ToUnderlying(Edge.Vertical)];
    }

    return edges[YogaEnums.ToUnderlying(Edge.All)];
  }

  private static StyleLength ComputeRightEdge(StyleLength[] edges, Direction layoutDirection)
  {
    if (layoutDirection == Direction.LTR && edges[YogaEnums.ToUnderlying(Edge.End)].IsDefined)
    {
      return edges[YogaEnums.ToUnderlying(Edge.End)];
    }
    else if (layoutDirection == Direction.RTL && edges[YogaEnums.ToUnderlying(Edge.Start)].IsDefined)
    {
      return edges[YogaEnums.ToUnderlying(Edge.Start)];
    }
    else if (edges[YogaEnums.ToUnderlying(Edge.Right)].IsDefined)
    {
      return edges[YogaEnums.ToUnderlying(Edge.Right)];
    }
    else if (edges[YogaEnums.ToUnderlying(Edge.Horizontal)].IsDefined)
    {
      return edges[YogaEnums.ToUnderlying(Edge.Horizontal)];
    }

    return edges[YogaEnums.ToUnderlying(Edge.All)];
  }

  private static StyleLength ComputeBottomEdge(StyleLength[] edges)
  {
    if (edges[YogaEnums.ToUnderlying(Edge.Bottom)].IsDefined)
    {
      return edges[YogaEnums.ToUnderlying(Edge.Bottom)];
    }
    else if (edges[YogaEnums.ToUnderlying(Edge.Vertical)].IsDefined)
    {
      return edges[YogaEnums.ToUnderlying(Edge.Vertical)];
    }

    return edges[YogaEnums.ToUnderlying(Edge.All)];
  }

  private StyleLength ComputePosition(PhysicalEdge physicalEdge, Direction direction) => physicalEdge switch
  {
    PhysicalEdge.Left => ComputeLeftEdge(PositionValues, direction),
    PhysicalEdge.Top => ComputeTopEdge(PositionValues),
    PhysicalEdge.Right => ComputeRightEdge(PositionValues, direction),
    PhysicalEdge.Bottom => ComputeBottomEdge(PositionValues),
    _ => throw new ArgumentOutOfRangeException(nameof(physicalEdge), physicalEdge, "Invalid physical edge")
  };

  private StyleLength ComputeMargin(PhysicalEdge physicalEdge, Direction direction) => physicalEdge switch
  {
    PhysicalEdge.Left => ComputeLeftEdge(MarginValues, direction),
    PhysicalEdge.Top => ComputeTopEdge(MarginValues),
    PhysicalEdge.Right => ComputeRightEdge(MarginValues, direction),
    PhysicalEdge.Bottom => ComputeBottomEdge(MarginValues),
    _ => throw new ArgumentOutOfRangeException(nameof(physicalEdge), physicalEdge, "Invalid physical edge")
  };

  private StyleLength ComputePadding(PhysicalEdge physicalEdge, Direction direction) => physicalEdge switch
  {
    PhysicalEdge.Left => ComputeLeftEdge(PaddingValues, direction),
    PhysicalEdge.Top => ComputeTopEdge(PaddingValues),
    PhysicalEdge.Right => ComputeRightEdge(PaddingValues, direction),
    PhysicalEdge.Bottom => ComputeBottomEdge(PaddingValues),
    _ => throw new ArgumentOutOfRangeException(nameof(physicalEdge), physicalEdge, "Invalid physical edge")
  };

  private StyleLength ComputeBorder(PhysicalEdge physicalEdge, Direction direction) => physicalEdge switch
  {
    PhysicalEdge.Left => ComputeLeftEdge(BorderValues, direction),
    PhysicalEdge.Top => ComputeTopEdge(BorderValues),
    PhysicalEdge.Right => ComputeRightEdge(BorderValues, direction),
    PhysicalEdge.Bottom => ComputeBottomEdge(BorderValues),
    _ => throw new ArgumentOutOfRangeException(nameof(physicalEdge), physicalEdge, "Invalid physical edge")
  };

  #endregion
}
