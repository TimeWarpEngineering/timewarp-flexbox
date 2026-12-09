#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Original C++ source: yoga/node/Node.h, yoga/node/Node.cpp
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
#endregion

#region Design
// - Node: a single class replaces Yoga's internal Node and public YGNode split.
// - Root nodes always lay out LTR and never have a nonzero flexGrow.
// - Position static resolves to 0 offsets (css-position-3).
// - Detaching a child marks it dirty without firing the dirtied callback, since it leaves the tree.
// - Clone: a clone starts detached (owner cleared, as YGNodeClone does); callers re-parent it. Children of
//   display:contents nodes are cloned too, since they are laid out as children of the contents node's parent.
// - Attaching the dirtied callback happens after construction or cloning so neither dirties the node.
// - When a config is functionally the same, configVersion is aligned so the layout cache is reused.
// - No ChildCount property: it would conflict (CA1721) with GetChildCount from ILayoutableNode.
#endregion

namespace TimeWarp.Flexbox;

public delegate YGSize MeasureFunc(Node node, float width, MeasureMode widthMeasureMode, float height, MeasureMode heightMeasureMode);

public delegate float BaselineFunc(Node node, float width, float height);

public delegate void DirtiedFunc(Node node);

public readonly struct YGSize : IEquatable<YGSize>
{
  public float Width { get; init; }

  public float Height { get; init; }

  public YGSize(float width, float height)
  {
    Width = width;
    Height = height;
  }

  public bool Equals(YGSize other) => Width.Equals(other.Width) && Height.Equals(other.Height);

  public override bool Equals(object? obj) => obj is YGSize otherYGSize && Equals(otherYGSize);

  public override int GetHashCode() => HashCode.Combine(Width, Height);

  public static bool operator ==(YGSize leftYGSize, YGSize rightYGSize) => leftYGSize.Equals(rightYGSize);

  public static bool operator !=(YGSize leftYGSize, YGSize rightYGSize) => !leftYGSize.Equals(rightYGSize);
}

public sealed class Node : ILayoutableNode
{
  #region Private Fields
  private MeasureFunc? MeasureFunc;

  private int ContentsChildrenCount;
  private readonly List<Node> ChildrenInternal = [];

  private readonly StyleSizeLength[] ProcessedDimensions =
  [
      StyleSizeLength.Undefined,
        StyleSizeLength.Undefined
  ];
  #endregion

  #region Constructors
  public Node() : this(Config.Default)
  {
  }

  public Node(Config config)
  {
    YogaAssert.Assert(config is not null, "Attempting to construct Node with null config");
    Config = config;

    if (Config.UseWebDefaults)
    {
      UseWebDefaults();
    }

    Style.OwnerNode = this;

    YogaEvent.PublishNodeAllocation(this, Config);
  }

  private Node(Node otherNode)
  {
    HasNewLayout = otherNode.HasNewLayout;
    IsReferenceBaseline = otherNode.IsReferenceBaseline;
    IsDirty = otherNode.IsDirty;
    AlwaysFormsContainingBlock = otherNode.AlwaysFormsContainingBlock;
    NodeType = otherNode.NodeType;
    Context = otherNode.Context;
    MeasureFunc = otherNode.MeasureFunc;
    BaselineFunc = otherNode.BaselineFunc;
    DirtiedFunc = otherNode.DirtiedFunc;
    LineIndex = otherNode.LineIndex;
    ContentsChildrenCount = otherNode.ContentsChildrenCount;
    Owner = otherNode.Owner;
    Config = otherNode.Config;

    CopyStyleFrom(otherNode.Style);

    CopyLayoutFrom(otherNode.Layout);

    Array.Copy(otherNode.ProcessedDimensions, ProcessedDimensions, 2);

    ChildrenInternal.AddRange(otherNode.ChildrenInternal);

    Style.OwnerNode = this;

    YogaEvent.PublishNodeAllocation(this, Config);
  }
  #endregion

  #region ILayoutableNode Implementation
  ILayoutableNode ILayoutableNode.GetChild(int index) => ChildrenInternal[index];

  public int GetChildCount() => ChildrenInternal.Count;

  Display ILayoutableNode.GetDisplay() => Style.Display;

  public void CalculateLayout(
      float availableWidth = float.NaN,
      float availableHeight = float.NaN,
      Direction ownerDirection = Direction.LTR) =>
    TimeWarp.Flexbox.CalculateLayout.Calculate(this, availableWidth, availableHeight, ownerDirection);
  #endregion

  #region Properties - Getters
  public object? Context { get; set; }

  public bool AlwaysFormsContainingBlock { get; set; }

  public bool HasNewLayout { get; set; } = true;

  public NodeType NodeType { get; set; } = NodeType.Default;

  public bool HasMeasureFunc => MeasureFunc is not null;

  public bool HasBaselineFunc => BaselineFunc is not null;

  public bool HasErrata(Errata errata) => Config.HasErrata(errata);

  public bool HasContentsChildren => ContentsChildrenCount != 0;

  public DirtiedFunc? DirtiedFunc { get; set; }

  public Style Style { get; } = new();

  [TypeStemIdentifier("Public Yoga API name; renaming it would break consumers")]
  public LayoutResults Layout { get; } = new();

  public int LineIndex { get; set; }

  public bool IsReferenceBaseline { get; set; }

  [TypeStemIdentifier("Public Yoga API name; renaming it would break consumers")]
  public Node? Owner { get; set; }

  public IReadOnlyList<Node> Children => ChildrenInternal;

  public Node GetChild(int index) => ChildrenInternal[index];

  internal LayoutableChildren<Node> LayoutLayoutableChildren => new(this);

  public int LayoutChildCount
  {
    get
    {
      if (ContentsChildrenCount == 0)
      {
        return ChildrenInternal.Count;
      }

      int count = 0;
      foreach (Node _ in LayoutLayoutableChildren)
      {
        count++;
      }

      return count;
    }
  }

  public Config Config { get; private set; }

  public bool IsDirty { get; private set; } = true;

  public StyleSizeLength GetProcessedDimension(Dimension dimension) =>
      ProcessedDimensions[YogaEnums.ToUnderlying(dimension)];

  public FloatOptional GetResolvedDimension(
      Direction direction,
      Dimension dimension,
      float referenceLength,
      float ownerWidth)
  {
    FloatOptional floatOptional = GetProcessedDimension(dimension).Resolve(referenceLength);
    if (Style.BoxSizing == BoxSizing.BorderBox)
    {
      return floatOptional;
    }

    FloatOptional dimensionPaddingAndBorderFloatOptional = new(
        Style.ComputePaddingAndBorderForDimension(direction, dimension, ownerWidth));

    return floatOptional + (dimensionPaddingAndBorderFloatOptional.IsDefined ? dimensionPaddingAndBorderFloatOptional : new FloatOptional(0.0f));
  }
  #endregion

  #region Measure and Baseline
  public YGSize Measure(
      float availableWidth,
      MeasureMode widthMeasureMode,
      float availableHeight,
      MeasureMode heightMeasureMode)
  {
    YGSize ygSize = MeasureFunc!(this, availableWidth, widthMeasureMode, availableHeight, heightMeasureMode);

    if (Comparison.IsUndefined(ygSize.Height) || ygSize.Height < 0 ||
        Comparison.IsUndefined(ygSize.Width) || ygSize.Width < 0)
    {
      YogaLog.Log(this, LogLevel.Warn,
          $"Measure function returned an invalid dimension to Yoga: [width={ygSize.Width}, height={ygSize.Height}]");
      return new YGSize
      {
        Width = Comparison.MaxOrDefined(0.0f, ygSize.Width),
        Height = Comparison.MaxOrDefined(0.0f, ygSize.Height)
      };
    }

    return ygSize;
  }

  public float Baseline(float width, float height)
  {
    return BaselineFunc!(this, width, height);
  }

  public float DimensionWithMargin(FlexDirection flexDirection, float widthSize)
  {
    return Layout.GetMeasuredDimension(flexDirection.GetDimension()) +
           Style.ComputeMarginForAxis(flexDirection, widthSize);
  }

  public bool IsLayoutDimensionDefined(FlexDirection flexDirection)
  {
    float value = Layout.GetMeasuredDimension(flexDirection.GetDimension());
    return Comparison.IsDefined(value) && value >= 0.0f;
  }

  public bool HasDefiniteLength(Dimension dimension, float ownerSize)
  {
    FloatOptional usedValueFloatOptional = GetProcessedDimension(dimension).Resolve(ownerSize);
    return usedValueFloatOptional.IsDefined && usedValueFloatOptional.Unwrap() >= 0.0f;
  }
  #endregion

  #region Setters
  public void SetMeasureFunc(MeasureFunc? measureFunc)
  {
    if (measureFunc is null)
    {
      NodeType = NodeType.Default;
    }
    else
    {
      YogaAssert.Assert(this, ChildrenInternal.Count == 0,
          "Cannot set measure function: Nodes with measure functions cannot have children.");
      NodeType = NodeType.Text;
    }

    MeasureFunc = measureFunc;
  }

  public BaselineFunc? BaselineFunc { get; set; }

  public void SetStyle(Style style)
  {
    ArgumentNullException.ThrowIfNull(style);
    CopyStyleFrom(style);
  }

  public void SetLayout(LayoutResults layoutResults)
  {
    ArgumentNullException.ThrowIfNull(layoutResults);
    CopyLayoutFrom(layoutResults);
  }

  public void SetConfig(Config config)
  {
    ArgumentNullException.ThrowIfNull(config);
    YogaAssert.Assert(Config, config.UseWebDefaults == Config.UseWebDefaults,
        "UseWebDefaults may not be changed after constructing a Node");

    if (Config.ConfigUpdateInvalidatesLayout(Config, config))
    {
      MarkDirtyAndPropagate();
      Layout.ConfigVersion = 0;
    }
    else
    {
      Layout.ConfigVersion = config.Version;
    }

    Config = config;
  }

  public void SetDirty(bool isDirty)
  {
    if (isDirty == IsDirty)
    {
      return;
    }

    IsDirty = isDirty;
    if (isDirty && DirtiedFunc is not null)
    {
      DirtiedFunc(this);
    }
  }

  public void SetChildren(IEnumerable<Node> children)
  {
    ChildrenInternal.Clear();
    ChildrenInternal.AddRange(children);

    ContentsChildrenCount = 0;
    foreach (Node childNode in ChildrenInternal)
    {
      if (childNode.Style.Display == Display.Contents)
      {
        ContentsChildrenCount++;
      }
    }
  }

  public void SetLayoutLastOwnerDirection(Direction direction)
  {
    Layout.LastOwnerDirection = direction;
  }

  public void SetLayoutComputedFlexBasis(FloatOptional computedFlexBasisFloatOptional)
  {
    Layout.ComputedFlexBasis = computedFlexBasisFloatOptional;
  }

  public void SetLayoutComputedFlexBasisGeneration(uint generation)
  {
    Layout.ComputedFlexBasisGeneration = generation;
  }

  public void SetLayoutMeasuredDimension(float measuredDimension, Dimension dimension)
  {
    Layout.SetMeasuredDimension(dimension, measuredDimension);
  }

  public void SetLayoutHadOverflow(bool hadOverflow)
  {
    Layout.SetHadOverflow(hadOverflow);
  }

  public void SetLayoutDimension(float lengthValue, Dimension dimension)
  {
    Layout.SetDimension(dimension, lengthValue);
    Layout.SetRawDimension(dimension, lengthValue);
  }

  public void SetLayoutDirection(Direction direction)
  {
    Layout.SetDirection(direction);
  }

  public void SetLayoutMargin(float margin, PhysicalEdge physicalEdge)
  {
    Layout.SetMargin(physicalEdge, margin);
  }

  public void SetLayoutBorder(float border, PhysicalEdge physicalEdge)
  {
    Layout.SetBorder(physicalEdge, border);
  }

  public void SetLayoutPadding(float padding, PhysicalEdge physicalEdge)
  {
    Layout.SetPadding(physicalEdge, padding);
  }

  public void SetLayoutPosition(float position, PhysicalEdge physicalEdge)
  {
    Layout.SetPosition(physicalEdge, position);
  }
  #endregion

  #region Child Management
  public void ReplaceChild(Node childNode, int index)
  {
    ArgumentNullException.ThrowIfNull(childNode);
    Node previousChildNode = ChildrenInternal[index];
    if (previousChildNode.Style.Display == Display.Contents &&
        childNode.Style.Display != Display.Contents)
    {
      ContentsChildrenCount--;
    }
    else if (previousChildNode.Style.Display != Display.Contents &&
             childNode.Style.Display == Display.Contents)
    {
      ContentsChildrenCount++;
    }

    ChildrenInternal[index] = childNode;
    childNode.Owner = this;
  }

  public void ReplaceChild(Node oldChildNode, Node newChildNode)
  {
    ArgumentNullException.ThrowIfNull(oldChildNode);
    ArgumentNullException.ThrowIfNull(newChildNode);
    if (oldChildNode.Style.Display == Display.Contents &&
        newChildNode.Style.Display != Display.Contents)
    {
      ContentsChildrenCount--;
    }
    else if (oldChildNode.Style.Display != Display.Contents &&
             newChildNode.Style.Display == Display.Contents)
    {
      ContentsChildrenCount++;
    }

    int index = ChildrenInternal.IndexOf(oldChildNode);
    if (index >= 0)
    {
      ChildrenInternal[index] = newChildNode;
      newChildNode.Owner = this;
    }
  }

  public void InsertChild(Node childNode, int index)
  {
    ArgumentNullException.ThrowIfNull(childNode);
    YogaAssert.Assert(this, childNode.Owner is null,
        "Child already has a owner, it must be removed first.");
    YogaAssert.Assert(this, !HasMeasureFunc,
        "Cannot add child: Nodes with measure functions cannot have children.");

    if (childNode.Style.Display == Display.Contents)
    {
      ContentsChildrenCount++;
    }

    ChildrenInternal.Insert(index, childNode);
    childNode.Owner = this;
    MarkDirtyAndPropagate();
  }

  public bool RemoveChild(Node childNode)
  {
    ArgumentNullException.ThrowIfNull(childNode);
    if (ChildrenInternal.Count == 0)
    {
      return false;
    }

    Node? childOwnerNode = childNode.Owner;
    int index = ChildrenInternal.IndexOf(childNode);
    if (index >= 0)
    {
      if (childNode.Style.Display == Display.Contents)
      {
        ContentsChildrenCount--;
      }

      ChildrenInternal.RemoveAt(index);

      if (childOwnerNode == this)
      {
        childNode.ResetLayoutResults();
        childNode.Owner = null;

        DirtiedFunc? dirtiedFunc = childNode.DirtiedFunc;
        childNode.DirtiedFunc = null;
        childNode.SetDirty(true);
        childNode.DirtiedFunc = dirtiedFunc;
      }

      MarkDirtyAndPropagate();
      return true;
    }

    return false;
  }

  public void RemoveChild(int index)
  {
    if (ChildrenInternal[index].Style.Display == Display.Contents)
    {
      ContentsChildrenCount--;
    }

    ChildrenInternal.RemoveAt(index);
  }

  public void ClearChildren()
  {
    if (ChildrenInternal.Count == 0)
    {
      return;
    }

    if (ChildrenInternal[0].Owner == this)
    {
      foreach (Node oldChildNode in ChildrenInternal)
      {
        oldChildNode.ResetLayoutResults();
        oldChildNode.Owner = null;

        DirtiedFunc? dirtiedFunc = oldChildNode.DirtiedFunc;
        oldChildNode.DirtiedFunc = null;
        oldChildNode.SetDirty(true);
        oldChildNode.DirtiedFunc = dirtiedFunc;
      }
    }

    ChildrenInternal.Clear();
    ContentsChildrenCount = 0;
    MarkDirtyAndPropagate();
  }
  #endregion

  #region Position Calculation
  public void SetPosition(Direction direction, float ownerWidth, float ownerHeight)
  {
    Direction respectingRootDirection = Owner is not null ? direction : Direction.LTR;
    FlexDirection mainAxisFlexDirection = Style.FlexDirection.ResolveDirection(respectingRootDirection);
    FlexDirection crossAxisFlexDirection = mainAxisFlexDirection.ResolveCrossDirection(respectingRootDirection);

    float relativePositionMain = RelativePosition(
        mainAxisFlexDirection,
        respectingRootDirection,
        mainAxisFlexDirection.IsRow() ? ownerWidth : ownerHeight);
    float relativePositionCross = RelativePosition(
        crossAxisFlexDirection,
        respectingRootDirection,
        mainAxisFlexDirection.IsRow() ? ownerHeight : ownerWidth);

    PhysicalEdge mainAxisLeadingPhysicalEdge = mainAxisFlexDirection.InlineStartEdge(direction);
    PhysicalEdge mainAxisTrailingPhysicalEdge = mainAxisFlexDirection.InlineEndEdge(direction);
    PhysicalEdge crossAxisLeadingPhysicalEdge = crossAxisFlexDirection.InlineStartEdge(direction);
    PhysicalEdge crossAxisTrailingPhysicalEdge = crossAxisFlexDirection.InlineEndEdge(direction);

    SetLayoutPosition(
        Style.ComputeInlineStartMargin(mainAxisFlexDirection, direction, ownerWidth) + relativePositionMain,
        mainAxisLeadingPhysicalEdge);
    SetLayoutPosition(
        Style.ComputeInlineEndMargin(mainAxisFlexDirection, direction, ownerWidth) + relativePositionMain,
        mainAxisTrailingPhysicalEdge);
    SetLayoutPosition(
        Style.ComputeInlineStartMargin(crossAxisFlexDirection, direction, ownerWidth) + relativePositionCross,
        crossAxisLeadingPhysicalEdge);
    SetLayoutPosition(
        Style.ComputeInlineEndMargin(crossAxisFlexDirection, direction, ownerWidth) + relativePositionCross,
        crossAxisTrailingPhysicalEdge);
  }

  private float RelativePosition(FlexDirection flexDirection, Direction direction, float axisSize)
  {
    if (Style.PositionType == PositionType.Static)
    {
      return 0;
    }

    if (Style.IsInlineStartPositionDefined(flexDirection, direction) &&
        !Style.IsInlineStartPositionAuto(flexDirection, direction))
    {
      return Style.ComputeInlineStartPosition(flexDirection, direction, axisSize);
    }

    return -1 * Style.ComputeInlineEndPosition(flexDirection, direction, axisSize);
  }
  #endregion

  #region Flex Basis Processing
  public StyleSizeLength ProcessFlexBasis()
  {
    StyleSizeLength flexBasisStyleSizeLength = Style.FlexBasis;
    if (!flexBasisStyleSizeLength.IsAuto && !flexBasisStyleSizeLength.IsUndefined)
    {
      return flexBasisStyleSizeLength;
    }

    if (Style.Flex.IsDefined && Style.Flex.Unwrap() > 0.0f)
    {
      return Config.UseWebDefaults
          ? StyleSizeLength.Auto
          : StyleSizeLength.Points(0);
    }

    return StyleSizeLength.Auto;
  }

  public FloatOptional ResolveFlexBasis(
      Direction direction,
      FlexDirection flexDirection,
      float referenceLength,
      float ownerWidth)
  {
    FloatOptional floatOptional = ProcessFlexBasis().Resolve(referenceLength);
    if (Style.BoxSizing == BoxSizing.BorderBox)
    {
      return floatOptional;
    }

    Dimension dimension = flexDirection.GetDimension();
    FloatOptional dimensionPaddingAndBorderFloatOptional = new(
        Style.ComputePaddingAndBorderForDimension(direction, dimension, ownerWidth));

    return floatOptional + (dimensionPaddingAndBorderFloatOptional.IsDefined ? dimensionPaddingAndBorderFloatOptional : new FloatOptional(0.0f));
  }

  public void ProcessDimensions()
  {
    foreach (Dimension dimension in new[] { Dimension.Width, Dimension.Height })
    {
      StyleSizeLength maxDimStyleSizeLength = Style.GetMaxDimension(dimension);
      StyleSizeLength minDimStyleSizeLength = Style.GetMinDimension(dimension);

      if (maxDimStyleSizeLength.IsDefined && minDimStyleSizeLength.InexactEquals(maxDimStyleSizeLength))
      {
        ProcessedDimensions[YogaEnums.ToUnderlying(dimension)] = maxDimStyleSizeLength;
      }
      else
      {
        ProcessedDimensions[YogaEnums.ToUnderlying(dimension)] = Style.GetDimension(dimension);
      }
    }
  }
  #endregion

  #region Direction Resolution
  public Direction ResolveDirection(Direction ownerDirection)
  {
    if (Style.Direction == Direction.Inherit)
    {
      return ownerDirection != Direction.Inherit ? ownerDirection : Direction.LTR;
    }

    return Style.Direction;
  }
  #endregion

  #region Dirty Propagation
  public void MarkDirtyAndPropagate()
  {
    if (!IsDirty)
    {
      SetDirty(true);
      SetLayoutComputedFlexBasis(FloatOptional.Undefined);
      Owner?.MarkDirtyAndPropagate();
    }
  }
  #endregion

  #region Flex Resolution
  public float ResolveFlexGrow()
  {
    if (Owner is null)
    {
      return 0.0f;
    }

    if (Style.FlexGrow.IsDefined)
    {
      return Style.FlexGrow.Unwrap();
    }

    if (Style.Flex.IsDefined && Style.Flex.Unwrap() > 0.0f)
    {
      return Style.Flex.Unwrap();
    }

    return Style.DefaultFlexGrow;
  }

  public float ResolveFlexShrink()
  {
    if (Owner is null)
    {
      return 0.0f;
    }

    if (Style.FlexShrink.IsDefined)
    {
      return Style.FlexShrink.Unwrap();
    }

    if (!Config.UseWebDefaults && Style.Flex.IsDefined && Style.Flex.Unwrap() < 0.0f)
    {
      return -Style.Flex.Unwrap();
    }

    return Config.UseWebDefaults ? Style.WebDefaultFlexShrink : Style.DefaultFlexShrink;
  }

  public bool IsNodeFlexible()
  {
    return Style.PositionType != PositionType.Absolute &&
           (ResolveFlexGrow() != 0 || ResolveFlexShrink() != 0);
  }
  #endregion

  #region Cloning
  public void CloneChildrenIfNeeded()
  {
    for (int i = 0; i < ChildrenInternal.Count; i++)
    {
      Node childNode = ChildrenInternal[i];
      if (childNode.Owner != this)
      {
        Node? clonedChildNode = Config.CloneNode(childNode, this, i) as Node;
        clonedChildNode ??= childNode.Clone();
        clonedChildNode.Owner = this;

        if (clonedChildNode.Style.Display == Display.Contents)
        {
          clonedChildNode.CloneChildrenIfNeeded();
        }
        else if (clonedChildNode.HasContentsChildren)
        {
          clonedChildNode.CloneContentsChildrenIfNeeded();
        }

        ChildrenInternal[i] = clonedChildNode;
      }
    }
  }

  public void CloneContentsChildrenIfNeeded()
  {
    for (int i = 0; i < ChildrenInternal.Count; i++)
    {
      Node childNode = ChildrenInternal[i];
      if (childNode.Style.Display == Display.Contents && childNode.Owner != this)
      {
        Node? clonedChildNode = Config.CloneNode(childNode, this, i) as Node;
        clonedChildNode ??= childNode.Clone();
        clonedChildNode.Owner = this;
        clonedChildNode.CloneChildrenIfNeeded();

        ChildrenInternal[i] = clonedChildNode;
      }
    }
  }

  public Node Clone()
  {
    Node cloneNode = new(this);
    cloneNode.Owner = null;
    return cloneNode;
  }

  public void Reset()
  {
    YogaAssert.Assert(this, ChildrenInternal.Count == 0,
        "Cannot reset a node which still has children attached");
    YogaAssert.Assert(this, Owner is null,
        "Cannot reset a node still attached to an owner");

    Config currentConfig = Config;

    HasNewLayout = true;
    IsReferenceBaseline = false;
    IsDirty = true;
    AlwaysFormsContainingBlock = false;
    NodeType = NodeType.Default;
    Context = null;
    MeasureFunc = null;
    BaselineFunc = null;
    DirtiedFunc = null;
    LineIndex = 0;
    ContentsChildrenCount = 0;
    Owner = null;
    ChildrenInternal.Clear();
    Config = currentConfig;

    ResetStyleToDefault();

    ResetLayoutResults();

    ProcessedDimensions[0] = StyleSizeLength.Undefined;
    ProcessedDimensions[1] = StyleSizeLength.Undefined;

    if (Config.UseWebDefaults)
    {
      UseWebDefaults();
    }
  }
  #endregion

  #region Private Helpers
  private void UseWebDefaults()
  {
    Style.FlexDirection = FlexDirection.Row;
    Style.AlignContent = Align.Stretch;
  }

  private void CopyStyleFrom(Style otherStyle)
  {
    Style.Direction = otherStyle.Direction;
    Style.FlexDirection = otherStyle.FlexDirection;
    Style.JustifyContent = otherStyle.JustifyContent;
    Style.AlignContent = otherStyle.AlignContent;
    Style.AlignItems = otherStyle.AlignItems;
    Style.AlignSelf = otherStyle.AlignSelf;
    Style.PositionType = otherStyle.PositionType;
    Style.FlexWrap = otherStyle.FlexWrap;
    Style.Overflow = otherStyle.Overflow;
    Style.Display = otherStyle.Display;
    Style.BoxSizing = otherStyle.BoxSizing;
    Style.Flex = otherStyle.Flex;
    Style.FlexGrow = otherStyle.FlexGrow;
    Style.FlexShrink = otherStyle.FlexShrink;
    Style.FlexBasis = otherStyle.FlexBasis;
    Style.AspectRatio = otherStyle.AspectRatio;

    foreach (Edge edge in YogaEnums.Ordinals<Edge>())
    {
      Style.SetMargin(edge, otherStyle.GetMargin(edge));
      Style.SetPosition(edge, otherStyle.GetPosition(edge));
      Style.SetPadding(edge, otherStyle.GetPadding(edge));
      Style.SetBorder(edge, otherStyle.GetBorder(edge));
    }

    foreach (Gutter gutter in YogaEnums.Ordinals<Gutter>())
    {
      Style.SetGap(gutter, otherStyle.GetGap(gutter));
    }

    foreach (Dimension dimension in YogaEnums.Ordinals<Dimension>())
    {
      Style.SetDimension(dimension, otherStyle.GetDimension(dimension));
      Style.SetMinDimension(dimension, otherStyle.GetMinDimension(dimension));
      Style.SetMaxDimension(dimension, otherStyle.GetMaxDimension(dimension));
    }
  }

  private void CopyLayoutFrom(LayoutResults otherLayoutResults)
  {
    Layout.SetDirection(otherLayoutResults.Direction);
    Layout.SetHadOverflow(otherLayoutResults.HadOverflow);
    Layout.LastOwnerDirection = otherLayoutResults.LastOwnerDirection;
    Layout.ConfigVersion = otherLayoutResults.ConfigVersion;
    Layout.ComputedFlexBasis = otherLayoutResults.ComputedFlexBasis;
    Layout.ComputedFlexBasisGeneration = otherLayoutResults.ComputedFlexBasisGeneration;
    Layout.GenerationCount = otherLayoutResults.GenerationCount;
    Layout.NextCachedMeasurementsIndex = otherLayoutResults.NextCachedMeasurementsIndex;
    Layout.CachedLayoutCachedMeasurement = otherLayoutResults.CachedLayoutCachedMeasurement;

    foreach (PhysicalEdge physicalEdge in YogaEnums.Ordinals<PhysicalEdge>())
    {
      Layout.SetPosition(physicalEdge, otherLayoutResults.GetPosition(physicalEdge));
      Layout.SetMargin(physicalEdge, otherLayoutResults.GetMargin(physicalEdge));
      Layout.SetBorder(physicalEdge, otherLayoutResults.GetBorder(physicalEdge));
      Layout.SetPadding(physicalEdge, otherLayoutResults.GetPadding(physicalEdge));
    }

    foreach (Dimension dimension in YogaEnums.Ordinals<Dimension>())
    {
      Layout.SetDimension(dimension, otherLayoutResults.GetDimension(dimension));
      Layout.SetMeasuredDimension(dimension, otherLayoutResults.GetMeasuredDimension(dimension));
      Layout.SetRawDimension(dimension, otherLayoutResults.GetRawDimension(dimension));
    }

    for (int i = 0; i < LayoutResults.MaxCachedMeasurements; i++)
    {
      Layout.SetCachedMeasurement(i, otherLayoutResults.GetCachedMeasurement(i));
    }
  }

  private void ResetStyleToDefault()
  {
    Style.Direction = Direction.Inherit;
    Style.FlexDirection = FlexDirection.Column;
    Style.JustifyContent = Justify.FlexStart;
    Style.AlignContent = Align.FlexStart;
    Style.AlignItems = Align.Stretch;
    Style.AlignSelf = Align.Auto;
    Style.PositionType = PositionType.Relative;
    Style.FlexWrap = Wrap.NoWrap;
    Style.Overflow = Overflow.Visible;
    Style.Display = Display.Flex;
    Style.BoxSizing = BoxSizing.BorderBox;
    Style.Flex = FloatOptional.Undefined;
    Style.FlexGrow = FloatOptional.Undefined;
    Style.FlexShrink = FloatOptional.Undefined;
    Style.FlexBasis = StyleSizeLength.Auto;
    Style.AspectRatio = FloatOptional.Undefined;

    foreach (Edge edge in YogaEnums.Ordinals<Edge>())
    {
      Style.SetMargin(edge, StyleLength.Undefined);
      Style.SetPosition(edge, StyleLength.Undefined);
      Style.SetPadding(edge, StyleLength.Undefined);
      Style.SetBorder(edge, StyleLength.Undefined);
    }

    foreach (Gutter gutter in YogaEnums.Ordinals<Gutter>())
    {
      Style.SetGap(gutter, StyleLength.Undefined);
    }

    foreach (Dimension dimension in YogaEnums.Ordinals<Dimension>())
    {
      Style.SetDimension(dimension, StyleSizeLength.Auto);
      Style.SetMinDimension(dimension, StyleSizeLength.Undefined);
      Style.SetMaxDimension(dimension, StyleSizeLength.Undefined);
    }
  }

  internal void ResetLayoutResults()
  {
    Layout.SetDirection(Direction.Inherit);
    Layout.SetHadOverflow(false);
    Layout.LastOwnerDirection = Direction.Inherit;
    Layout.ConfigVersion = 0;
    Layout.ComputedFlexBasis = FloatOptional.Undefined;
    Layout.ComputedFlexBasisGeneration = 0;
    Layout.GenerationCount = 0;
    Layout.NextCachedMeasurementsIndex = 0;
    Layout.CachedLayoutCachedMeasurement = default;

    foreach (PhysicalEdge physicalEdge in YogaEnums.Ordinals<PhysicalEdge>())
    {
      Layout.SetPosition(physicalEdge, 0);
      Layout.SetMargin(physicalEdge, 0);
      Layout.SetBorder(physicalEdge, 0);
      Layout.SetPadding(physicalEdge, 0);
    }

    foreach (Dimension dimension in YogaEnums.Ordinals<Dimension>())
    {
      Layout.SetDimension(dimension, float.NaN);
      Layout.SetMeasuredDimension(dimension, float.NaN);
      Layout.SetRawDimension(dimension, float.NaN);
    }

    for (int i = 0; i < LayoutResults.MaxCachedMeasurements; i++)
    {
      Layout.SetCachedMeasurement(i, default);
    }
  }
  #endregion
}
