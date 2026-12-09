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
// - Non-inlinable values live in the StyleValuePool; the handle fields reference it.
#endregion

namespace TimeWarp.Flexbox;

public sealed class Style : IEquatable<Style>
{
  public const float DefaultFlexGrow = 0.0f;

  public const float DefaultFlexShrink = 0.0f;

  public const float WebDefaultFlexShrink = 1.0f;

  #region Private Fields

  private StyleValueHandle FlexStyleValueHandle;
  private StyleValueHandle FlexGrowStyleValueHandle;
  private StyleValueHandle FlexShrinkStyleValueHandle;
  private StyleValueHandle FlexBasisStyleValueHandle = StyleValueHandle.AutoStyleValueHandle;

  private readonly StyleValueHandle[] MarginHandles = new StyleValueHandle[YogaEnums.OrdinalCount<Edge>()];
  private readonly StyleValueHandle[] PositionHandles = new StyleValueHandle[YogaEnums.OrdinalCount<Edge>()];
  private readonly StyleValueHandle[] PaddingHandles = new StyleValueHandle[YogaEnums.OrdinalCount<Edge>()];
  private readonly StyleValueHandle[] BorderHandles = new StyleValueHandle[YogaEnums.OrdinalCount<Edge>()];

  private readonly StyleValueHandle[] GapHandles = new StyleValueHandle[YogaEnums.OrdinalCount<Gutter>()];

  private readonly StyleValueHandle[] DimensionHandles =
  [
      StyleValueHandle.AutoStyleValueHandle,
        StyleValueHandle.AutoStyleValueHandle
  ];
  private readonly StyleValueHandle[] MinDimensionHandles = new StyleValueHandle[YogaEnums.OrdinalCount<Dimension>()];
  private readonly StyleValueHandle[] MaxDimensionHandles = new StyleValueHandle[YogaEnums.OrdinalCount<Dimension>()];

  private StyleValueHandle AspectRatioStyleValueHandle;

  private readonly StyleValuePool StyleValuePool = new();

  internal Node? OwnerNode;

  #endregion

  #region Enum Properties

  public Direction Direction
  {
    get;
    set
    {
      if (field != value)
      {
        field = value;
        OwnerNode?.MarkDirtyAndPropagate();
      }
    }
  } = Direction.Inherit;

  public FlexDirection FlexDirection
  {
    get;
    set
    {
      if (field != value)
      {
        field = value;
        OwnerNode?.MarkDirtyAndPropagate();
      }
    }
  } = FlexDirection.Column;

  [TypeStemIdentifier("Public Yoga API name; renaming it would break consumers")]
  public Justify JustifyContent
  {
    get;
    set
    {
      if (field != value)
      {
        field = value;
        OwnerNode?.MarkDirtyAndPropagate();
      }
    }
  } = Justify.FlexStart;

  [TypeStemIdentifier("Public Yoga API name; renaming it would break consumers")]
  public Align AlignContent
  {
    get;
    set
    {
      if (field != value)
      {
        field = value;
        OwnerNode?.MarkDirtyAndPropagate();
      }
    }
  } = Align.FlexStart;

  [TypeStemIdentifier("Public Yoga API name; renaming it would break consumers")]
  public Align AlignItems
  {
    get;
    set
    {
      if (field != value)
      {
        field = value;
        OwnerNode?.MarkDirtyAndPropagate();
      }
    }
  } = Align.Stretch;

  [TypeStemIdentifier("Public Yoga API name; renaming it would break consumers")]
  public Align AlignSelf
  {
    get;
    set
    {
      if (field != value)
      {
        field = value;
        OwnerNode?.MarkDirtyAndPropagate();
      }
    }
  } = Align.Auto;

  public PositionType PositionType
  {
    get;
    set
    {
      if (field != value)
      {
        field = value;
        OwnerNode?.MarkDirtyAndPropagate();
      }
    }
  } = PositionType.Relative;

  public Wrap FlexWrap
  {
    get;
    set
    {
      if (field != value)
      {
        field = value;
        OwnerNode?.MarkDirtyAndPropagate();
      }
    }
  } = Wrap.NoWrap;

  public Overflow Overflow
  {
    get;
    set
    {
      if (field != value)
      {
        field = value;
        OwnerNode?.MarkDirtyAndPropagate();
      }
    }
  } = Overflow.Visible;

  public Display Display
  {
    get;
    set
    {
      if (field != value)
      {
        field = value;
        OwnerNode?.MarkDirtyAndPropagate();
      }
    }
  } = Display.Flex;

  public BoxSizing BoxSizing
  {
    get;
    set
    {
      if (field != value)
      {
        field = value;
        OwnerNode?.MarkDirtyAndPropagate();
      }
    }
  } = BoxSizing.BorderBox;

  #endregion

  #region Flex Properties

  [TypeStemIdentifier("Public Yoga API name; renaming it would break consumers")]
  public FloatOptional Flex
  {
    get => StyleValuePool.GetNumber(FlexStyleValueHandle);
    set => StoreNumber(ref FlexStyleValueHandle, value);
  }

  [TypeStemIdentifier("Public Yoga API name; renaming it would break consumers")]
  public FloatOptional FlexGrow
  {
    get => StyleValuePool.GetNumber(FlexGrowStyleValueHandle);
    set => StoreNumber(ref FlexGrowStyleValueHandle, value);
  }

  [TypeStemIdentifier("Public Yoga API name; renaming it would break consumers")]
  public FloatOptional FlexShrink
  {
    get => StyleValuePool.GetNumber(FlexShrinkStyleValueHandle);
    set => StoreNumber(ref FlexShrinkStyleValueHandle, value);
  }

  [TypeStemIdentifier("Public Yoga API name; renaming it would break consumers")]
  public StyleSizeLength FlexBasis
  {
    get => StyleValuePool.GetSize(FlexBasisStyleValueHandle);
    set => StoreSize(ref FlexBasisStyleValueHandle, value);
  }

  #endregion

  #region Edge Properties (Margin, Position, Padding, Border)

  public StyleLength GetMargin(Edge edge) => StyleValuePool.GetLength(MarginHandles[YogaEnums.ToUnderlying(edge)]);

  public void SetMargin(Edge edge, StyleLength styleLength) => StoreLength(ref MarginHandles[YogaEnums.ToUnderlying(edge)], styleLength);

  public StyleLength GetPosition(Edge edge) => StyleValuePool.GetLength(PositionHandles[YogaEnums.ToUnderlying(edge)]);

  public void SetPosition(Edge edge, StyleLength styleLength) => StoreLength(ref PositionHandles[YogaEnums.ToUnderlying(edge)], styleLength);

  public StyleLength GetPadding(Edge edge) => StyleValuePool.GetLength(PaddingHandles[YogaEnums.ToUnderlying(edge)]);

  public void SetPadding(Edge edge, StyleLength styleLength) => StoreLength(ref PaddingHandles[YogaEnums.ToUnderlying(edge)], styleLength);

  public StyleLength GetBorder(Edge edge) => StyleValuePool.GetLength(BorderHandles[YogaEnums.ToUnderlying(edge)]);

  public void SetBorder(Edge edge, StyleLength styleLength) => StoreLength(ref BorderHandles[YogaEnums.ToUnderlying(edge)], styleLength);

  public StyleLength GetGap(Gutter gutter) => StyleValuePool.GetLength(GapHandles[YogaEnums.ToUnderlying(gutter)]);

  public void SetGap(Gutter gutter, StyleLength styleLength) => StoreLength(ref GapHandles[YogaEnums.ToUnderlying(gutter)], styleLength);

  #endregion

  #region Dimension Properties

  public StyleSizeLength GetDimension(Dimension dimension) => StyleValuePool.GetSize(DimensionHandles[YogaEnums.ToUnderlying(dimension)]);

  public void SetDimension(Dimension dimension, StyleSizeLength styleSizeLength) => StoreSize(ref DimensionHandles[YogaEnums.ToUnderlying(dimension)], styleSizeLength);

  public StyleSizeLength GetMinDimension(Dimension dimension) => StyleValuePool.GetSize(MinDimensionHandles[YogaEnums.ToUnderlying(dimension)]);

  public void SetMinDimension(Dimension dimension, StyleSizeLength styleSizeLength) => StoreSize(ref MinDimensionHandles[YogaEnums.ToUnderlying(dimension)], styleSizeLength);

  public StyleSizeLength GetMaxDimension(Dimension dimension) => StyleValuePool.GetSize(MaxDimensionHandles[YogaEnums.ToUnderlying(dimension)]);

  public void SetMaxDimension(Dimension dimension, StyleSizeLength styleSizeLength) => StoreSize(ref MaxDimensionHandles[YogaEnums.ToUnderlying(dimension)], styleSizeLength);

  public FloatOptional ResolvedMinDimension(Direction direction, Dimension dimension, float referenceLength, float ownerWidth)
  {
    FloatOptional floatOptional = GetMinDimension(dimension).Resolve(referenceLength);
    if (BoxSizing == BoxSizing.BorderBox)
    {
      return floatOptional;
    }

    FloatOptional dimensionPaddingAndBorderFloatOptional = new(ComputePaddingAndBorderForDimension(direction, dimension, ownerWidth));
    return floatOptional + (dimensionPaddingAndBorderFloatOptional.IsDefined ? dimensionPaddingAndBorderFloatOptional : new FloatOptional(0.0f));
  }

  public FloatOptional ResolvedMaxDimension(Direction direction, Dimension dimension, float referenceLength, float ownerWidth)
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
    get => StyleValuePool.GetNumber(AspectRatioStyleValueHandle);
    set
    {
      FloatOptional normalizedFloatOptional = value == 0.0f || float.IsInfinity(value.Unwrap())
          ? FloatOptional.Undefined
          : value;
      StoreNumber(ref AspectRatioStyleValueHandle, normalizedFloatOptional);
    }
  }

  #endregion

  #region Owner Dirtying

  private void StoreNumber(ref StyleValueHandle styleValueHandle, FloatOptional floatOptional)
  {
    if (StyleValuePool.GetNumber(styleValueHandle) != floatOptional)
    {
      StyleValuePool.Store(ref styleValueHandle, floatOptional);
      OwnerNode?.MarkDirtyAndPropagate();
    }
  }

  private void StoreLength(ref StyleValueHandle styleValueHandle, StyleLength styleLength)
  {
    if (StyleValuePool.GetLength(styleValueHandle) != styleLength)
    {
      StyleValuePool.Store(ref styleValueHandle, styleLength);
      OwnerNode?.MarkDirtyAndPropagate();
    }
  }

  private void StoreSize(ref StyleValueHandle styleValueHandle, StyleSizeLength styleSizeLength)
  {
    if (StyleValuePool.GetSize(styleValueHandle) != styleSizeLength)
    {
      StyleValuePool.Store(ref styleValueHandle, styleSizeLength);
      OwnerNode?.MarkDirtyAndPropagate();
    }
  }

  #endregion

  #region Inset Query Methods

  public bool HorizontalInsetsDefined()
  {
    return PositionHandles[YogaEnums.ToUnderlying(Edge.Left)].IsDefined ||
           PositionHandles[YogaEnums.ToUnderlying(Edge.Right)].IsDefined ||
           PositionHandles[YogaEnums.ToUnderlying(Edge.All)].IsDefined ||
           PositionHandles[YogaEnums.ToUnderlying(Edge.Horizontal)].IsDefined ||
           PositionHandles[YogaEnums.ToUnderlying(Edge.Start)].IsDefined ||
           PositionHandles[YogaEnums.ToUnderlying(Edge.End)].IsDefined;
  }

  public bool VerticalInsetsDefined()
  {
    return PositionHandles[YogaEnums.ToUnderlying(Edge.Top)].IsDefined ||
           PositionHandles[YogaEnums.ToUnderlying(Edge.Bottom)].IsDefined ||
           PositionHandles[YogaEnums.ToUnderlying(Edge.All)].IsDefined ||
           PositionHandles[YogaEnums.ToUnderlying(Edge.Vertical)].IsDefined;
  }

  public bool IsFlexStartPositionDefined(FlexDirection flexDirection, Direction direction)
  {
    return ComputePosition(flexDirection.FlexStartEdge(), direction).IsDefined;
  }

  public bool IsFlexStartPositionAuto(FlexDirection flexDirection, Direction direction)
  {
    return ComputePosition(flexDirection.FlexStartEdge(), direction).IsAuto;
  }

  public bool IsInlineStartPositionDefined(FlexDirection flexDirection, Direction direction)
  {
    return ComputePosition(flexDirection.InlineStartEdge(direction), direction).IsDefined;
  }

  public bool IsInlineStartPositionAuto(FlexDirection flexDirection, Direction direction)
  {
    return ComputePosition(flexDirection.InlineStartEdge(direction), direction).IsAuto;
  }

  public bool IsFlexEndPositionDefined(FlexDirection flexDirection, Direction direction)
  {
    return ComputePosition(flexDirection.FlexEndEdge(), direction).IsDefined;
  }

  public bool IsFlexEndPositionAuto(FlexDirection flexDirection, Direction direction)
  {
    return ComputePosition(flexDirection.FlexEndEdge(), direction).IsAuto;
  }

  public bool IsInlineEndPositionDefined(FlexDirection flexDirection, Direction direction)
  {
    return ComputePosition(flexDirection.InlineEndEdge(direction), direction).IsDefined;
  }

  public bool IsInlineEndPositionAuto(FlexDirection flexDirection, Direction direction)
  {
    return ComputePosition(flexDirection.InlineEndEdge(direction), direction).IsAuto;
  }

  #endregion

  #region Compute Position Methods

  public float ComputeFlexStartPosition(FlexDirection flexDirection, Direction direction, float axisSize)
  {
    return ComputePosition(flexDirection.FlexStartEdge(), direction)
        .Resolve(axisSize)
        .UnwrapOrDefault(0.0f);
  }

  public float ComputeInlineStartPosition(FlexDirection flexDirection, Direction direction, float axisSize)
  {
    return ComputePosition(flexDirection.InlineStartEdge(direction), direction)
        .Resolve(axisSize)
        .UnwrapOrDefault(0.0f);
  }

  public float ComputeFlexEndPosition(FlexDirection flexDirection, Direction direction, float axisSize)
  {
    return ComputePosition(flexDirection.FlexEndEdge(), direction)
        .Resolve(axisSize)
        .UnwrapOrDefault(0.0f);
  }

  public float ComputeInlineEndPosition(FlexDirection flexDirection, Direction direction, float axisSize)
  {
    return ComputePosition(flexDirection.InlineEndEdge(direction), direction)
        .Resolve(axisSize)
        .UnwrapOrDefault(0.0f);
  }

  #endregion

  #region Compute Margin Methods

  public float ComputeFlexStartMargin(FlexDirection flexDirection, Direction direction, float widthSize)
  {
    return ComputeMargin(flexDirection.FlexStartEdge(), direction)
        .Resolve(widthSize)
        .UnwrapOrDefault(0.0f);
  }

  public float ComputeInlineStartMargin(FlexDirection flexDirection, Direction direction, float widthSize)
  {
    return ComputeMargin(flexDirection.InlineStartEdge(direction), direction)
        .Resolve(widthSize)
        .UnwrapOrDefault(0.0f);
  }

  public float ComputeFlexEndMargin(FlexDirection flexDirection, Direction direction, float widthSize)
  {
    return ComputeMargin(flexDirection.FlexEndEdge(), direction)
        .Resolve(widthSize)
        .UnwrapOrDefault(0.0f);
  }

  public float ComputeInlineEndMargin(FlexDirection flexDirection, Direction direction, float widthSize)
  {
    return ComputeMargin(flexDirection.InlineEndEdge(direction), direction)
        .Resolve(widthSize)
        .UnwrapOrDefault(0.0f);
  }

  public bool FlexStartMarginIsAuto(FlexDirection flexDirection, Direction direction)
  {
    return ComputeMargin(flexDirection.FlexStartEdge(), direction).IsAuto;
  }

  public bool FlexEndMarginIsAuto(FlexDirection flexDirection, Direction direction)
  {
    return ComputeMargin(flexDirection.FlexEndEdge(), direction).IsAuto;
  }

  #endregion

  #region Compute Border Methods

  public float ComputeFlexStartBorder(FlexDirection flexDirection, Direction direction)
  {
    return Comparison.MaxOrDefined(
        ComputeBorder(flexDirection.FlexStartEdge(), direction).Resolve(0.0f).Unwrap(),
        0.0f);
  }

  public float ComputeInlineStartBorder(FlexDirection flexDirection, Direction direction)
  {
    return Comparison.MaxOrDefined(
        ComputeBorder(flexDirection.InlineStartEdge(direction), direction).Resolve(0.0f).Unwrap(),
        0.0f);
  }

  public float ComputeFlexEndBorder(FlexDirection flexDirection, Direction direction)
  {
    return Comparison.MaxOrDefined(
        ComputeBorder(flexDirection.FlexEndEdge(), direction).Resolve(0.0f).Unwrap(),
        0.0f);
  }

  public float ComputeInlineEndBorder(FlexDirection flexDirection, Direction direction)
  {
    return Comparison.MaxOrDefined(
        ComputeBorder(flexDirection.InlineEndEdge(direction), direction).Resolve(0.0f).Unwrap(),
        0.0f);
  }

  #endregion

  #region Compute Padding Methods

  public float ComputeFlexStartPadding(FlexDirection flexDirection, Direction direction, float widthSize)
  {
    return Comparison.MaxOrDefined(
        ComputePadding(flexDirection.FlexStartEdge(), direction).Resolve(widthSize).Unwrap(),
        0.0f);
  }

  public float ComputeInlineStartPadding(FlexDirection flexDirection, Direction direction, float widthSize)
  {
    return Comparison.MaxOrDefined(
        ComputePadding(flexDirection.InlineStartEdge(direction), direction).Resolve(widthSize).Unwrap(),
        0.0f);
  }

  public float ComputeFlexEndPadding(FlexDirection flexDirection, Direction direction, float widthSize)
  {
    return Comparison.MaxOrDefined(
        ComputePadding(flexDirection.FlexEndEdge(), direction).Resolve(widthSize).Unwrap(),
        0.0f);
  }

  public float ComputeInlineEndPadding(FlexDirection flexDirection, Direction direction, float widthSize)
  {
    return Comparison.MaxOrDefined(
        ComputePadding(flexDirection.InlineEndEdge(direction), direction).Resolve(widthSize).Unwrap(),
        0.0f);
  }

  #endregion

  #region Compute Padding+Border Methods

  public float ComputeInlineStartPaddingAndBorder(FlexDirection flexDirection, Direction direction, float widthSize)
  {
    return ComputeInlineStartPadding(flexDirection, direction, widthSize) +
           ComputeInlineStartBorder(flexDirection, direction);
  }

  public float ComputeFlexStartPaddingAndBorder(FlexDirection flexDirection, Direction direction, float widthSize)
  {
    return ComputeFlexStartPadding(flexDirection, direction, widthSize) +
           ComputeFlexStartBorder(flexDirection, direction);
  }

  public float ComputeInlineEndPaddingAndBorder(FlexDirection flexDirection, Direction direction, float widthSize)
  {
    return ComputeInlineEndPadding(flexDirection, direction, widthSize) +
           ComputeInlineEndBorder(flexDirection, direction);
  }

  public float ComputeFlexEndPaddingAndBorder(FlexDirection flexDirection, Direction direction, float widthSize)
  {
    return ComputeFlexEndPadding(flexDirection, direction, widthSize) +
           ComputeFlexEndBorder(flexDirection, direction);
  }

  public float ComputePaddingAndBorderForDimension(Direction direction, Dimension dimension, float widthSize)
  {
    FlexDirection forDimensionFlexDirection = dimension == Dimension.Width
        ? FlexDirection.Row
        : FlexDirection.Column;

    return ComputeFlexStartPaddingAndBorder(forDimensionFlexDirection, direction, widthSize) +
           ComputeFlexEndPaddingAndBorder(forDimensionFlexDirection, direction, widthSize);
  }

  public float ComputeBorderForAxis(FlexDirection flexDirection)
  {
    return ComputeInlineStartBorder(flexDirection, Direction.LTR) +
           ComputeInlineEndBorder(flexDirection, Direction.LTR);
  }

  public float ComputeMarginForAxis(FlexDirection flexDirection, float widthSize)
  {
    return ComputeInlineStartMargin(flexDirection, Direction.LTR, widthSize) +
           ComputeInlineEndMargin(flexDirection, Direction.LTR, widthSize);
  }

  public float ComputeGapForAxis(FlexDirection flexDirection, float ownerSize)
  {
    StyleLength gapStyleLength = flexDirection.IsRow() ? ComputeColumnGap() : ComputeRowGap();
    return Comparison.MaxOrDefined(gapStyleLength.Resolve(ownerSize).Unwrap(), 0.0f);
  }

  #endregion

  #region Private Edge Computation Methods

  private StyleLength ComputeColumnGap()
  {
    if (GapHandles[YogaEnums.ToUnderlying(Gutter.Column)].IsDefined)
    {
      return StyleValuePool.GetLength(GapHandles[YogaEnums.ToUnderlying(Gutter.Column)]);
    }

    return StyleValuePool.GetLength(GapHandles[YogaEnums.ToUnderlying(Gutter.All)]);
  }

  private StyleLength ComputeRowGap()
  {
    if (GapHandles[YogaEnums.ToUnderlying(Gutter.Row)].IsDefined)
    {
      return StyleValuePool.GetLength(GapHandles[YogaEnums.ToUnderlying(Gutter.Row)]);
    }

    return StyleValuePool.GetLength(GapHandles[YogaEnums.ToUnderlying(Gutter.All)]);
  }

  private StyleLength ComputeLeftEdge(StyleValueHandle[] edges, Direction layoutDirection)
  {
    if (layoutDirection == Direction.LTR && edges[YogaEnums.ToUnderlying(Edge.Start)].IsDefined)
    {
      return StyleValuePool.GetLength(edges[YogaEnums.ToUnderlying(Edge.Start)]);
    }
    else if (layoutDirection == Direction.RTL && edges[YogaEnums.ToUnderlying(Edge.End)].IsDefined)
    {
      return StyleValuePool.GetLength(edges[YogaEnums.ToUnderlying(Edge.End)]);
    }
    else if (edges[YogaEnums.ToUnderlying(Edge.Left)].IsDefined)
    {
      return StyleValuePool.GetLength(edges[YogaEnums.ToUnderlying(Edge.Left)]);
    }
    else if (edges[YogaEnums.ToUnderlying(Edge.Horizontal)].IsDefined)
    {
      return StyleValuePool.GetLength(edges[YogaEnums.ToUnderlying(Edge.Horizontal)]);
    }

    return StyleValuePool.GetLength(edges[YogaEnums.ToUnderlying(Edge.All)]);
  }

  private StyleLength ComputeTopEdge(StyleValueHandle[] edges)
  {
    if (edges[YogaEnums.ToUnderlying(Edge.Top)].IsDefined)
    {
      return StyleValuePool.GetLength(edges[YogaEnums.ToUnderlying(Edge.Top)]);
    }
    else if (edges[YogaEnums.ToUnderlying(Edge.Vertical)].IsDefined)
    {
      return StyleValuePool.GetLength(edges[YogaEnums.ToUnderlying(Edge.Vertical)]);
    }

    return StyleValuePool.GetLength(edges[YogaEnums.ToUnderlying(Edge.All)]);
  }

  private StyleLength ComputeRightEdge(StyleValueHandle[] edges, Direction layoutDirection)
  {
    if (layoutDirection == Direction.LTR && edges[YogaEnums.ToUnderlying(Edge.End)].IsDefined)
    {
      return StyleValuePool.GetLength(edges[YogaEnums.ToUnderlying(Edge.End)]);
    }
    else if (layoutDirection == Direction.RTL && edges[YogaEnums.ToUnderlying(Edge.Start)].IsDefined)
    {
      return StyleValuePool.GetLength(edges[YogaEnums.ToUnderlying(Edge.Start)]);
    }
    else if (edges[YogaEnums.ToUnderlying(Edge.Right)].IsDefined)
    {
      return StyleValuePool.GetLength(edges[YogaEnums.ToUnderlying(Edge.Right)]);
    }
    else if (edges[YogaEnums.ToUnderlying(Edge.Horizontal)].IsDefined)
    {
      return StyleValuePool.GetLength(edges[YogaEnums.ToUnderlying(Edge.Horizontal)]);
    }

    return StyleValuePool.GetLength(edges[YogaEnums.ToUnderlying(Edge.All)]);
  }

  private StyleLength ComputeBottomEdge(StyleValueHandle[] edges)
  {
    if (edges[YogaEnums.ToUnderlying(Edge.Bottom)].IsDefined)
    {
      return StyleValuePool.GetLength(edges[YogaEnums.ToUnderlying(Edge.Bottom)]);
    }
    else if (edges[YogaEnums.ToUnderlying(Edge.Vertical)].IsDefined)
    {
      return StyleValuePool.GetLength(edges[YogaEnums.ToUnderlying(Edge.Vertical)]);
    }

    return StyleValuePool.GetLength(edges[YogaEnums.ToUnderlying(Edge.All)]);
  }

  private StyleLength ComputePosition(PhysicalEdge physicalEdge, Direction direction) => physicalEdge switch
  {
    PhysicalEdge.Left => ComputeLeftEdge(PositionHandles, direction),
    PhysicalEdge.Top => ComputeTopEdge(PositionHandles),
    PhysicalEdge.Right => ComputeRightEdge(PositionHandles, direction),
    PhysicalEdge.Bottom => ComputeBottomEdge(PositionHandles),
    _ => throw new ArgumentOutOfRangeException(nameof(physicalEdge), physicalEdge, "Invalid physical edge")
  };

  private StyleLength ComputeMargin(PhysicalEdge physicalEdge, Direction direction) => physicalEdge switch
  {
    PhysicalEdge.Left => ComputeLeftEdge(MarginHandles, direction),
    PhysicalEdge.Top => ComputeTopEdge(MarginHandles),
    PhysicalEdge.Right => ComputeRightEdge(MarginHandles, direction),
    PhysicalEdge.Bottom => ComputeBottomEdge(MarginHandles),
    _ => throw new ArgumentOutOfRangeException(nameof(physicalEdge), physicalEdge, "Invalid physical edge")
  };

  private StyleLength ComputePadding(PhysicalEdge physicalEdge, Direction direction) => physicalEdge switch
  {
    PhysicalEdge.Left => ComputeLeftEdge(PaddingHandles, direction),
    PhysicalEdge.Top => ComputeTopEdge(PaddingHandles),
    PhysicalEdge.Right => ComputeRightEdge(PaddingHandles, direction),
    PhysicalEdge.Bottom => ComputeBottomEdge(PaddingHandles),
    _ => throw new ArgumentOutOfRangeException(nameof(physicalEdge), physicalEdge, "Invalid physical edge")
  };

  private StyleLength ComputeBorder(PhysicalEdge physicalEdge, Direction direction) => physicalEdge switch
  {
    PhysicalEdge.Left => ComputeLeftEdge(BorderHandles, direction),
    PhysicalEdge.Top => ComputeTopEdge(BorderHandles),
    PhysicalEdge.Right => ComputeRightEdge(BorderHandles, direction),
    PhysicalEdge.Bottom => ComputeBottomEdge(BorderHandles),
    _ => throw new ArgumentOutOfRangeException(nameof(physicalEdge), physicalEdge, "Invalid physical edge")
  };

  #endregion

  #region Equality

  public bool Equals(Style? other)
  {
    if (other is null)
    {
      return false;
    }

    if (ReferenceEquals(this, other))
    {
      return true;
    }

    return Direction == other.Direction &&
           FlexDirection == other.FlexDirection &&
           JustifyContent == other.JustifyContent &&
           AlignContent == other.AlignContent &&
           AlignItems == other.AlignItems &&
           AlignSelf == other.AlignSelf &&
           PositionType == other.PositionType &&
           FlexWrap == other.FlexWrap &&
           Overflow == other.Overflow &&
           Display == other.Display &&
           BoxSizing == other.BoxSizing &&
           NumbersEqual(FlexStyleValueHandle, StyleValuePool, other.FlexStyleValueHandle, other.StyleValuePool) &&
           NumbersEqual(FlexGrowStyleValueHandle, StyleValuePool, other.FlexGrowStyleValueHandle, other.StyleValuePool) &&
           NumbersEqual(FlexShrinkStyleValueHandle, StyleValuePool, other.FlexShrinkStyleValueHandle, other.StyleValuePool) &&
           LengthsEqual(FlexBasisStyleValueHandle, StyleValuePool, other.FlexBasisStyleValueHandle, other.StyleValuePool) &&
           LengthsEqual(MarginHandles, StyleValuePool, other.MarginHandles, other.StyleValuePool) &&
           LengthsEqual(PositionHandles, StyleValuePool, other.PositionHandles, other.StyleValuePool) &&
           LengthsEqual(PaddingHandles, StyleValuePool, other.PaddingHandles, other.StyleValuePool) &&
           LengthsEqual(BorderHandles, StyleValuePool, other.BorderHandles, other.StyleValuePool) &&
           LengthsEqual(GapHandles, StyleValuePool, other.GapHandles, other.StyleValuePool) &&
           LengthsEqual(DimensionHandles, StyleValuePool, other.DimensionHandles, other.StyleValuePool) &&
           LengthsEqual(MinDimensionHandles, StyleValuePool, other.MinDimensionHandles, other.StyleValuePool) &&
           LengthsEqual(MaxDimensionHandles, StyleValuePool, other.MaxDimensionHandles, other.StyleValuePool) &&
           NumbersEqual(AspectRatioStyleValueHandle, StyleValuePool, other.AspectRatioStyleValueHandle, other.StyleValuePool);
  }

  public override bool Equals(object? obj) => Equals(obj as Style);

  public override int GetHashCode()
  {
    HashCode hashCode = new();
    hashCode.Add(Direction);
    hashCode.Add(FlexDirection);
    hashCode.Add(JustifyContent);
    hashCode.Add(AlignContent);
    hashCode.Add(AlignItems);
    hashCode.Add(AlignSelf);
    hashCode.Add(PositionType);
    hashCode.Add(FlexWrap);
    hashCode.Add(Overflow);
    hashCode.Add(Display);
    hashCode.Add(BoxSizing);
    return hashCode.ToHashCode();
  }

  public static bool operator ==(Style? leftStyle, Style? rightStyle) =>
      leftStyle is null ? rightStyle is null : leftStyle.Equals(rightStyle);

  public static bool operator !=(Style? leftStyle, Style? rightStyle) => !(leftStyle == rightStyle);

  private static bool NumbersEqual(
      StyleValueHandle lhsStyleValueHandle, StyleValuePool lhsStyleValuePool,
      StyleValueHandle rhsStyleValueHandle, StyleValuePool rhsStyleValuePool)
  {
    return (lhsStyleValueHandle.IsUndefined && rhsStyleValueHandle.IsUndefined) ||
           (lhsStyleValuePool.GetNumber(lhsStyleValueHandle) == rhsStyleValuePool.GetNumber(rhsStyleValueHandle));
  }

  private static bool LengthsEqual(
      StyleValueHandle lhsStyleValueHandle, StyleValuePool lhsStyleValuePool,
      StyleValueHandle rhsStyleValueHandle, StyleValuePool rhsStyleValuePool)
  {
    return (lhsStyleValueHandle.IsUndefined && rhsStyleValueHandle.IsUndefined) ||
           (lhsStyleValuePool.GetLength(lhsStyleValueHandle) == rhsStyleValuePool.GetLength(rhsStyleValueHandle));
  }

  private static bool LengthsEqual(
      StyleValueHandle[] lhs, StyleValuePool lhsStyleValuePool,
      StyleValueHandle[] rhs, StyleValuePool rhsStyleValuePool)
  {
    if (lhs.Length != rhs.Length)
    {
      return false;
    }

    for (int i = 0; i < lhs.Length; i++)
    {
      if (!LengthsEqual(lhs[i], lhsStyleValuePool, rhs[i], rhsStyleValuePool))
      {
        return false;
      }
    }

    return true;
  }

  #endregion
}
