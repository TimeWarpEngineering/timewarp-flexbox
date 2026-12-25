#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Original C++ source: yoga/node/LayoutResults.h, yoga/node/LayoutResults.cpp
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
#endregion

#region Design
// - MaxCachedMeasurements is 8: 98% of analyzed layouts need fewer than 8 entries.
// - GenerationCount lets layout break early when nothing changed instead of recomputing everything.
#endregion

namespace TimeWarp.Flexbox;

public sealed class LayoutResults
{
  public const int MaxCachedMeasurements = 8;

  #region Cache Fields
  public uint ComputedFlexBasisGeneration { get; internal set; }

  [TypeStemIdentifier("Public Yoga API name; renaming it would break consumers")]
  public FloatOptional ComputedFlexBasis { get; internal set; } = FloatOptional.Undefined;

  public uint GenerationCount { get; internal set; }

  public Direction LastOwnerDirection { get; internal set; } = Direction.Inherit;

  public uint NextCachedMeasurementsIndex { get; internal set; }

  private readonly CachedMeasurement[] CachedMeasurements = new CachedMeasurement[MaxCachedMeasurements];

  internal CachedMeasurement GetCachedMeasurement(int index) => CachedMeasurements[index];

  internal void SetCachedMeasurement(int index, CachedMeasurement cachedMeasurement) => CachedMeasurements[index] = cachedMeasurement;

  internal CachedMeasurement CachedLayoutCachedMeasurement { get; set; } = CachedMeasurement.EmptyCachedMeasurement;
  #endregion

  #region Layout Direction
  public Direction Direction { get; private set; } = Direction.Inherit;

  internal void SetDirection(Direction direction) => Direction = direction;
  #endregion

  #region Overflow Flag
  public bool HadOverflow { get; private set; }

  internal void SetHadOverflow(bool hadOverflow) => HadOverflow = hadOverflow;
  #endregion

  #region Dimensions
  private readonly float[] Dimensions = [float.NaN, float.NaN];
  private readonly float[] MeasuredDimensions = [float.NaN, float.NaN];
  private readonly float[] RawDimensions = [float.NaN, float.NaN];

  public float GetDimension(Dimension dimension) => Dimensions[YogaEnums.ToUnderlying(dimension)];

  internal void SetDimension(Dimension dimension, float value) => Dimensions[YogaEnums.ToUnderlying(dimension)] = value;

  public float GetMeasuredDimension(Dimension dimension) => MeasuredDimensions[YogaEnums.ToUnderlying(dimension)];

  internal void SetMeasuredDimension(Dimension dimension, float value) => MeasuredDimensions[YogaEnums.ToUnderlying(dimension)] = value;

  public float GetRawDimension(Dimension dimension) => RawDimensions[YogaEnums.ToUnderlying(dimension)];

  internal void SetRawDimension(Dimension dimension, float value) => RawDimensions[YogaEnums.ToUnderlying(dimension)] = value;
  #endregion

  #region Position
  private readonly float[] Position = new float[YogaEnums.PhysicalEdgeCount];

  public float GetPosition(PhysicalEdge physicalEdge) => Position[YogaEnums.ToUnderlying(physicalEdge)];

  internal void SetPosition(PhysicalEdge physicalEdge, float dimension) => Position[YogaEnums.ToUnderlying(physicalEdge)] = dimension;
  #endregion

  #region Margin
  private readonly float[] Margin = new float[YogaEnums.PhysicalEdgeCount];

  public float GetMargin(PhysicalEdge physicalEdge) => Margin[YogaEnums.ToUnderlying(physicalEdge)];

  internal void SetMargin(PhysicalEdge physicalEdge, float dimension) => Margin[YogaEnums.ToUnderlying(physicalEdge)] = dimension;
  #endregion

  #region Border
  private readonly float[] Border = new float[YogaEnums.PhysicalEdgeCount];

  public float GetBorder(PhysicalEdge physicalEdge) => Border[YogaEnums.ToUnderlying(physicalEdge)];

  internal void SetBorder(PhysicalEdge physicalEdge, float dimension) => Border[YogaEnums.ToUnderlying(physicalEdge)] = dimension;
  #endregion

  #region Padding
  private readonly float[] Padding = new float[YogaEnums.PhysicalEdgeCount];

  public float GetPadding(PhysicalEdge physicalEdge) => Padding[YogaEnums.ToUnderlying(physicalEdge)];

  internal void SetPadding(PhysicalEdge physicalEdge, float dimension) => Padding[YogaEnums.ToUnderlying(physicalEdge)] = dimension;
  #endregion

  private static readonly LayoutResults DefaultLayoutResults = new();

  internal void Reset() => CopyFrom(DefaultLayoutResults);

  internal void CopyFrom(LayoutResults otherLayoutResults)
  {
    Direction = otherLayoutResults.Direction;
    HadOverflow = otherLayoutResults.HadOverflow;
    LastOwnerDirection = otherLayoutResults.LastOwnerDirection;
    ComputedFlexBasis = otherLayoutResults.ComputedFlexBasis;
    ComputedFlexBasisGeneration = otherLayoutResults.ComputedFlexBasisGeneration;
    GenerationCount = otherLayoutResults.GenerationCount;
    NextCachedMeasurementsIndex = otherLayoutResults.NextCachedMeasurementsIndex;
    CachedLayoutCachedMeasurement = otherLayoutResults.CachedLayoutCachedMeasurement;

    otherLayoutResults.Position.CopyTo(Position, 0);
    otherLayoutResults.Margin.CopyTo(Margin, 0);
    otherLayoutResults.Border.CopyTo(Border, 0);
    otherLayoutResults.Padding.CopyTo(Padding, 0);
    otherLayoutResults.Dimensions.CopyTo(Dimensions, 0);
    otherLayoutResults.MeasuredDimensions.CopyTo(MeasuredDimensions, 0);
    otherLayoutResults.RawDimensions.CopyTo(RawDimensions, 0);
    otherLayoutResults.CachedMeasurements.CopyTo(CachedMeasurements, 0);
  }
}
