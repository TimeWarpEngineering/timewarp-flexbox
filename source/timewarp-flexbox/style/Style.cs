#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Original C++ source: yoga/style/Style.h
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
#endregion

namespace TimeWarp.Flexbox;

/// <summary>
/// Style represents all the styling properties for a flex node.
/// This is a direct port of C++ yoga/style/Style.h.
/// </summary>
/// <remarks>
/// Design Decision: In C++, Style uses bit-fields for enum storage to minimize memory.
/// In C#, we use regular properties since bit-field optimization would require unsafe code.
/// The StyleValuePool is used for efficient storage of length/number values.
/// </remarks>
public sealed class Style : IEquatable<Style>
{
  /// <summary>Default flex-grow value (0.0f).</summary>
  public const float DefaultFlexGrow = 0.0f;

  /// <summary>Default flex-shrink value (0.0f).</summary>
  public const float DefaultFlexShrink = 0.0f;

  /// <summary>Web-compatible default flex-shrink value (1.0f).</summary>
  public const float WebDefaultFlexShrink = 1.0f;

  #region Private Fields

  // StyleValueHandle fields for pooled values
  private StyleValueHandle FlexStyleValueHandle;
  private StyleValueHandle FlexGrowStyleValueHandle;
  private StyleValueHandle FlexShrinkStyleValueHandle;
  private StyleValueHandle FlexBasisStyleValueHandle = StyleValueHandle.AutoStyleValueHandle;

  // Edge arrays (margin, position, padding, border)
  private readonly StyleValueHandle[] MarginHandles = new StyleValueHandle[YogaEnums.OrdinalCount<Edge>()];
  private readonly StyleValueHandle[] PositionHandles = new StyleValueHandle[YogaEnums.OrdinalCount<Edge>()];
  private readonly StyleValueHandle[] PaddingHandles = new StyleValueHandle[YogaEnums.OrdinalCount<Edge>()];
  private readonly StyleValueHandle[] BorderHandles = new StyleValueHandle[YogaEnums.OrdinalCount<Edge>()];

  // Gutter array (gap)
  private readonly StyleValueHandle[] GapHandles = new StyleValueHandle[YogaEnums.OrdinalCount<Gutter>()];

  // Dimension arrays
  private readonly StyleValueHandle[] DimensionHandles =
  [
      StyleValueHandle.AutoStyleValueHandle, // Width
        StyleValueHandle.AutoStyleValueHandle  // Height
  ];
  private readonly StyleValueHandle[] MinDimensionHandles = new StyleValueHandle[YogaEnums.OrdinalCount<Dimension>()];
  private readonly StyleValueHandle[] MaxDimensionHandles = new StyleValueHandle[YogaEnums.OrdinalCount<Dimension>()];

  // Aspect ratio
  private StyleValueHandle AspectRatioStyleValueHandle;

  // The value pool for storing non-inlinable values
  private readonly StyleValuePool StyleValuePool = new();

  // The node owning this style, marked dirty when a style value changes.
  // In C++ Yoga, mutation goes through YGNodeStyleSet* -> updateStyle, which
  // compares the new value to the old one and calls markDirtyAndPropagate
  // only on change. The C# port exposes Style directly, so the same
  // compare-and-dirty behavior lives in the setters themselves.
  internal Node? OwnerNode;

  #endregion

  #region Enum Properties

  /// <summary>Gets or sets the text direction.</summary>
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

  /// <summary>Gets or sets the flex direction.</summary>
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

  /// <summary>Gets or sets how content is justified along the main axis.</summary>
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

  /// <summary>Gets or sets how lines are aligned along the cross axis.</summary>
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

  /// <summary>Gets or sets how items are aligned along the cross axis.</summary>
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

  /// <summary>Gets or sets how this item is aligned (overrides parent's align-items).</summary>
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

  /// <summary>Gets or sets the position type (static, relative, absolute).</summary>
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

  /// <summary>Gets or sets the flex wrap behavior.</summary>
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

  /// <summary>Gets or sets the overflow behavior.</summary>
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

  /// <summary>Gets or sets the display type.</summary>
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

  /// <summary>Gets or sets the box-sizing mode.</summary>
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

  /// <summary>Gets or sets the flex shorthand value.</summary>
  [TypeStemIdentifier("Public Yoga API name; renaming it would break consumers")]
  public FloatOptional Flex
  {
    get => StyleValuePool.GetNumber(FlexStyleValueHandle);
    set => StoreNumber(ref FlexStyleValueHandle, value);
  }

  /// <summary>Gets or sets the flex-grow value.</summary>
  [TypeStemIdentifier("Public Yoga API name; renaming it would break consumers")]
  public FloatOptional FlexGrow
  {
    get => StyleValuePool.GetNumber(FlexGrowStyleValueHandle);
    set => StoreNumber(ref FlexGrowStyleValueHandle, value);
  }

  /// <summary>Gets or sets the flex-shrink value.</summary>
  [TypeStemIdentifier("Public Yoga API name; renaming it would break consumers")]
  public FloatOptional FlexShrink
  {
    get => StyleValuePool.GetNumber(FlexShrinkStyleValueHandle);
    set => StoreNumber(ref FlexShrinkStyleValueHandle, value);
  }

  /// <summary>Gets or sets the flex-basis value.</summary>
  [TypeStemIdentifier("Public Yoga API name; renaming it would break consumers")]
  public StyleSizeLength FlexBasis
  {
    get => StyleValuePool.GetSize(FlexBasisStyleValueHandle);
    set => StoreSize(ref FlexBasisStyleValueHandle, value);
  }

  #endregion

  #region Edge Properties (Margin, Position, Padding, Border)

  /// <summary>Gets the margin for the specified edge.</summary>
  public StyleLength GetMargin(Edge edge) => StyleValuePool.GetLength(MarginHandles[YogaEnums.ToUnderlying(edge)]);

  /// <summary>Sets the margin for the specified edge.</summary>
  public void SetMargin(Edge edge, StyleLength styleLength) => StoreLength(ref MarginHandles[YogaEnums.ToUnderlying(edge)], styleLength);

  /// <summary>Gets the position for the specified edge.</summary>
  public StyleLength GetPosition(Edge edge) => StyleValuePool.GetLength(PositionHandles[YogaEnums.ToUnderlying(edge)]);

  /// <summary>Sets the position for the specified edge.</summary>
  public void SetPosition(Edge edge, StyleLength styleLength) => StoreLength(ref PositionHandles[YogaEnums.ToUnderlying(edge)], styleLength);

  /// <summary>Gets the padding for the specified edge.</summary>
  public StyleLength GetPadding(Edge edge) => StyleValuePool.GetLength(PaddingHandles[YogaEnums.ToUnderlying(edge)]);

  /// <summary>Sets the padding for the specified edge.</summary>
  public void SetPadding(Edge edge, StyleLength styleLength) => StoreLength(ref PaddingHandles[YogaEnums.ToUnderlying(edge)], styleLength);

  /// <summary>Gets the border for the specified edge.</summary>
  public StyleLength GetBorder(Edge edge) => StyleValuePool.GetLength(BorderHandles[YogaEnums.ToUnderlying(edge)]);

  /// <summary>Sets the border for the specified edge.</summary>
  public void SetBorder(Edge edge, StyleLength styleLength) => StoreLength(ref BorderHandles[YogaEnums.ToUnderlying(edge)], styleLength);

  /// <summary>Gets the gap for the specified gutter.</summary>
  public StyleLength GetGap(Gutter gutter) => StyleValuePool.GetLength(GapHandles[YogaEnums.ToUnderlying(gutter)]);

  /// <summary>Sets the gap for the specified gutter.</summary>
  public void SetGap(Gutter gutter, StyleLength styleLength) => StoreLength(ref GapHandles[YogaEnums.ToUnderlying(gutter)], styleLength);

  #endregion

  #region Dimension Properties

  /// <summary>Gets the dimension (width or height) for the specified axis.</summary>
  public StyleSizeLength GetDimension(Dimension dimension) => StyleValuePool.GetSize(DimensionHandles[YogaEnums.ToUnderlying(dimension)]);

  /// <summary>Sets the dimension (width or height) for the specified axis.</summary>
  public void SetDimension(Dimension dimension, StyleSizeLength styleSizeLength) => StoreSize(ref DimensionHandles[YogaEnums.ToUnderlying(dimension)], styleSizeLength);

  /// <summary>Gets the minimum dimension for the specified axis.</summary>
  public StyleSizeLength GetMinDimension(Dimension dimension) => StyleValuePool.GetSize(MinDimensionHandles[YogaEnums.ToUnderlying(dimension)]);

  /// <summary>Sets the minimum dimension for the specified axis.</summary>
  public void SetMinDimension(Dimension dimension, StyleSizeLength styleSizeLength) => StoreSize(ref MinDimensionHandles[YogaEnums.ToUnderlying(dimension)], styleSizeLength);

  /// <summary>Gets the maximum dimension for the specified axis.</summary>
  public StyleSizeLength GetMaxDimension(Dimension dimension) => StyleValuePool.GetSize(MaxDimensionHandles[YogaEnums.ToUnderlying(dimension)]);

  /// <summary>Sets the maximum dimension for the specified axis.</summary>
  public void SetMaxDimension(Dimension dimension, StyleSizeLength styleSizeLength) => StoreSize(ref MaxDimensionHandles[YogaEnums.ToUnderlying(dimension)], styleSizeLength);

  /// <summary>
  /// Gets the resolved minimum dimension, accounting for box-sizing.
  /// </summary>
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

  /// <summary>
  /// Gets the resolved maximum dimension, accounting for box-sizing.
  /// </summary>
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

  /// <summary>Gets or sets the aspect ratio.</summary>
  [TypeStemIdentifier("Public Yoga API name; renaming it would break consumers")]
  public FloatOptional AspectRatio
  {
    get => StyleValuePool.GetNumber(AspectRatioStyleValueHandle);
    set
    {
      // Degenerate aspect ratios act as auto.
      // See https://drafts.csswg.org/css-sizing-4/#valdef-aspect-ratio-ratio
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

  /// <summary>Returns true if any horizontal position inset is defined.</summary>
  public bool HorizontalInsetsDefined()
  {
    return PositionHandles[YogaEnums.ToUnderlying(Edge.Left)].IsDefined ||
           PositionHandles[YogaEnums.ToUnderlying(Edge.Right)].IsDefined ||
           PositionHandles[YogaEnums.ToUnderlying(Edge.All)].IsDefined ||
           PositionHandles[YogaEnums.ToUnderlying(Edge.Horizontal)].IsDefined ||
           PositionHandles[YogaEnums.ToUnderlying(Edge.Start)].IsDefined ||
           PositionHandles[YogaEnums.ToUnderlying(Edge.End)].IsDefined;
  }

  /// <summary>Returns true if any vertical position inset is defined.</summary>
  public bool VerticalInsetsDefined()
  {
    return PositionHandles[YogaEnums.ToUnderlying(Edge.Top)].IsDefined ||
           PositionHandles[YogaEnums.ToUnderlying(Edge.Bottom)].IsDefined ||
           PositionHandles[YogaEnums.ToUnderlying(Edge.All)].IsDefined ||
           PositionHandles[YogaEnums.ToUnderlying(Edge.Vertical)].IsDefined;
  }

  /// <summary>Returns true if flex-start position is defined.</summary>
  public bool IsFlexStartPositionDefined(FlexDirection flexDirection, Direction direction)
  {
    return ComputePosition(flexDirection.FlexStartEdge(), direction).IsDefined;
  }

  /// <summary>Returns true if flex-start position is auto.</summary>
  public bool IsFlexStartPositionAuto(FlexDirection flexDirection, Direction direction)
  {
    return ComputePosition(flexDirection.FlexStartEdge(), direction).IsAuto;
  }

  /// <summary>Returns true if inline-start position is defined.</summary>
  public bool IsInlineStartPositionDefined(FlexDirection flexDirection, Direction direction)
  {
    return ComputePosition(flexDirection.InlineStartEdge(direction), direction).IsDefined;
  }

  /// <summary>Returns true if inline-start position is auto.</summary>
  public bool IsInlineStartPositionAuto(FlexDirection flexDirection, Direction direction)
  {
    return ComputePosition(flexDirection.InlineStartEdge(direction), direction).IsAuto;
  }

  /// <summary>Returns true if flex-end position is defined.</summary>
  public bool IsFlexEndPositionDefined(FlexDirection flexDirection, Direction direction)
  {
    return ComputePosition(flexDirection.FlexEndEdge(), direction).IsDefined;
  }

  /// <summary>Returns true if flex-end position is auto.</summary>
  public bool IsFlexEndPositionAuto(FlexDirection flexDirection, Direction direction)
  {
    return ComputePosition(flexDirection.FlexEndEdge(), direction).IsAuto;
  }

  /// <summary>Returns true if inline-end position is defined.</summary>
  public bool IsInlineEndPositionDefined(FlexDirection flexDirection, Direction direction)
  {
    return ComputePosition(flexDirection.InlineEndEdge(direction), direction).IsDefined;
  }

  /// <summary>Returns true if inline-end position is auto.</summary>
  public bool IsInlineEndPositionAuto(FlexDirection flexDirection, Direction direction)
  {
    return ComputePosition(flexDirection.InlineEndEdge(direction), direction).IsAuto;
  }

  #endregion

  #region Compute Position Methods

  /// <summary>Computes the flex-start position value.</summary>
  public float ComputeFlexStartPosition(FlexDirection flexDirection, Direction direction, float axisSize)
  {
    return ComputePosition(flexDirection.FlexStartEdge(), direction)
        .Resolve(axisSize)
        .UnwrapOrDefault(0.0f);
  }

  /// <summary>Computes the inline-start position value.</summary>
  public float ComputeInlineStartPosition(FlexDirection flexDirection, Direction direction, float axisSize)
  {
    return ComputePosition(flexDirection.InlineStartEdge(direction), direction)
        .Resolve(axisSize)
        .UnwrapOrDefault(0.0f);
  }

  /// <summary>Computes the flex-end position value.</summary>
  public float ComputeFlexEndPosition(FlexDirection flexDirection, Direction direction, float axisSize)
  {
    return ComputePosition(flexDirection.FlexEndEdge(), direction)
        .Resolve(axisSize)
        .UnwrapOrDefault(0.0f);
  }

  /// <summary>Computes the inline-end position value.</summary>
  public float ComputeInlineEndPosition(FlexDirection flexDirection, Direction direction, float axisSize)
  {
    return ComputePosition(flexDirection.InlineEndEdge(direction), direction)
        .Resolve(axisSize)
        .UnwrapOrDefault(0.0f);
  }

  #endregion

  #region Compute Margin Methods

  /// <summary>Computes the flex-start margin value.</summary>
  public float ComputeFlexStartMargin(FlexDirection flexDirection, Direction direction, float widthSize)
  {
    return ComputeMargin(flexDirection.FlexStartEdge(), direction)
        .Resolve(widthSize)
        .UnwrapOrDefault(0.0f);
  }

  /// <summary>Computes the inline-start margin value.</summary>
  public float ComputeInlineStartMargin(FlexDirection flexDirection, Direction direction, float widthSize)
  {
    return ComputeMargin(flexDirection.InlineStartEdge(direction), direction)
        .Resolve(widthSize)
        .UnwrapOrDefault(0.0f);
  }

  /// <summary>Computes the flex-end margin value.</summary>
  public float ComputeFlexEndMargin(FlexDirection flexDirection, Direction direction, float widthSize)
  {
    return ComputeMargin(flexDirection.FlexEndEdge(), direction)
        .Resolve(widthSize)
        .UnwrapOrDefault(0.0f);
  }

  /// <summary>Computes the inline-end margin value.</summary>
  public float ComputeInlineEndMargin(FlexDirection flexDirection, Direction direction, float widthSize)
  {
    return ComputeMargin(flexDirection.InlineEndEdge(direction), direction)
        .Resolve(widthSize)
        .UnwrapOrDefault(0.0f);
  }

  /// <summary>Returns true if flex-start margin is auto.</summary>
  public bool FlexStartMarginIsAuto(FlexDirection flexDirection, Direction direction)
  {
    return ComputeMargin(flexDirection.FlexStartEdge(), direction).IsAuto;
  }

  /// <summary>Returns true if flex-end margin is auto.</summary>
  public bool FlexEndMarginIsAuto(FlexDirection flexDirection, Direction direction)
  {
    return ComputeMargin(flexDirection.FlexEndEdge(), direction).IsAuto;
  }

  #endregion

  #region Compute Border Methods

  /// <summary>Computes the flex-start border value.</summary>
  public float ComputeFlexStartBorder(FlexDirection flexDirection, Direction direction)
  {
    return Comparison.MaxOrDefined(
        ComputeBorder(flexDirection.FlexStartEdge(), direction).Resolve(0.0f).Unwrap(),
        0.0f);
  }

  /// <summary>Computes the inline-start border value.</summary>
  public float ComputeInlineStartBorder(FlexDirection flexDirection, Direction direction)
  {
    return Comparison.MaxOrDefined(
        ComputeBorder(flexDirection.InlineStartEdge(direction), direction).Resolve(0.0f).Unwrap(),
        0.0f);
  }

  /// <summary>Computes the flex-end border value.</summary>
  public float ComputeFlexEndBorder(FlexDirection flexDirection, Direction direction)
  {
    return Comparison.MaxOrDefined(
        ComputeBorder(flexDirection.FlexEndEdge(), direction).Resolve(0.0f).Unwrap(),
        0.0f);
  }

  /// <summary>Computes the inline-end border value.</summary>
  public float ComputeInlineEndBorder(FlexDirection flexDirection, Direction direction)
  {
    return Comparison.MaxOrDefined(
        ComputeBorder(flexDirection.InlineEndEdge(direction), direction).Resolve(0.0f).Unwrap(),
        0.0f);
  }

  #endregion

  #region Compute Padding Methods

  /// <summary>Computes the flex-start padding value.</summary>
  public float ComputeFlexStartPadding(FlexDirection flexDirection, Direction direction, float widthSize)
  {
    return Comparison.MaxOrDefined(
        ComputePadding(flexDirection.FlexStartEdge(), direction).Resolve(widthSize).Unwrap(),
        0.0f);
  }

  /// <summary>Computes the inline-start padding value.</summary>
  public float ComputeInlineStartPadding(FlexDirection flexDirection, Direction direction, float widthSize)
  {
    return Comparison.MaxOrDefined(
        ComputePadding(flexDirection.InlineStartEdge(direction), direction).Resolve(widthSize).Unwrap(),
        0.0f);
  }

  /// <summary>Computes the flex-end padding value.</summary>
  public float ComputeFlexEndPadding(FlexDirection flexDirection, Direction direction, float widthSize)
  {
    return Comparison.MaxOrDefined(
        ComputePadding(flexDirection.FlexEndEdge(), direction).Resolve(widthSize).Unwrap(),
        0.0f);
  }

  /// <summary>Computes the inline-end padding value.</summary>
  public float ComputeInlineEndPadding(FlexDirection flexDirection, Direction direction, float widthSize)
  {
    return Comparison.MaxOrDefined(
        ComputePadding(flexDirection.InlineEndEdge(direction), direction).Resolve(widthSize).Unwrap(),
        0.0f);
  }

  #endregion

  #region Compute Padding+Border Methods

  /// <summary>Computes inline-start padding plus border.</summary>
  public float ComputeInlineStartPaddingAndBorder(FlexDirection flexDirection, Direction direction, float widthSize)
  {
    return ComputeInlineStartPadding(flexDirection, direction, widthSize) +
           ComputeInlineStartBorder(flexDirection, direction);
  }

  /// <summary>Computes flex-start padding plus border.</summary>
  public float ComputeFlexStartPaddingAndBorder(FlexDirection flexDirection, Direction direction, float widthSize)
  {
    return ComputeFlexStartPadding(flexDirection, direction, widthSize) +
           ComputeFlexStartBorder(flexDirection, direction);
  }

  /// <summary>Computes inline-end padding plus border.</summary>
  public float ComputeInlineEndPaddingAndBorder(FlexDirection flexDirection, Direction direction, float widthSize)
  {
    return ComputeInlineEndPadding(flexDirection, direction, widthSize) +
           ComputeInlineEndBorder(flexDirection, direction);
  }

  /// <summary>Computes flex-end padding plus border.</summary>
  public float ComputeFlexEndPaddingAndBorder(FlexDirection flexDirection, Direction direction, float widthSize)
  {
    return ComputeFlexEndPadding(flexDirection, direction, widthSize) +
           ComputeFlexEndBorder(flexDirection, direction);
  }

  /// <summary>Computes padding and border for a dimension.</summary>
  public float ComputePaddingAndBorderForDimension(Direction direction, Dimension dimension, float widthSize)
  {
    FlexDirection forDimensionFlexDirection = dimension == Dimension.Width
        ? FlexDirection.Row
        : FlexDirection.Column;

    return ComputeFlexStartPaddingAndBorder(forDimensionFlexDirection, direction, widthSize) +
           ComputeFlexEndPaddingAndBorder(forDimensionFlexDirection, direction, widthSize);
  }

  /// <summary>Computes the total border for an axis.</summary>
  public float ComputeBorderForAxis(FlexDirection flexDirection)
  {
    return ComputeInlineStartBorder(flexDirection, Direction.LTR) +
           ComputeInlineEndBorder(flexDirection, Direction.LTR);
  }

  /// <summary>Computes the total margin for an axis.</summary>
  public float ComputeMarginForAxis(FlexDirection flexDirection, float widthSize)
  {
    // The total margin for a given axis does not depend on the direction
    // so hardcoding LTR here to avoid piping direction to this function
    return ComputeInlineStartMargin(flexDirection, Direction.LTR, widthSize) +
           ComputeInlineEndMargin(flexDirection, Direction.LTR, widthSize);
  }

  /// <summary>Computes the gap for an axis.</summary>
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

  /// <summary>
  /// Checks equality with another Style.
  /// </summary>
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

  /// <inheritdoc />
  public override bool Equals(object? obj) => Equals(obj as Style);

  /// <inheritdoc />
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

  /// <summary>Equality operator.</summary>
  public static bool operator ==(Style? leftStyle, Style? rightStyle) =>
      leftStyle is null ? rightStyle is null : leftStyle.Equals(rightStyle);

  /// <summary>Inequality operator.</summary>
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
