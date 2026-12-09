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

public sealed class LayoutResults : IEquatable<LayoutResults>
{
  public const int MaxCachedMeasurements = 8;

  #region Cache Fields
  public uint ComputedFlexBasisGeneration { get; set; }

  [TypeStemIdentifier("Public Yoga API name; renaming it would break consumers")]
  public FloatOptional ComputedFlexBasis { get; set; } = FloatOptional.Undefined;

  public uint GenerationCount { get; set; }

  public uint ConfigVersion { get; set; }

  public Direction LastOwnerDirection { get; set; } = Direction.Inherit;

  public uint NextCachedMeasurementsIndex { get; set; }

  private readonly CachedMeasurement[] CachedMeasurements = new CachedMeasurement[MaxCachedMeasurements];

  internal CachedMeasurement GetCachedMeasurement(int index) => CachedMeasurements[index];

  internal void SetCachedMeasurement(int index, CachedMeasurement cachedMeasurement) => CachedMeasurements[index] = cachedMeasurement;

  internal CachedMeasurement CachedLayoutCachedMeasurement { get; set; }
  #endregion

  #region Layout Direction
  public Direction Direction { get; private set; } = Direction.Inherit;

  public void SetDirection(Direction direction) => Direction = direction;
  #endregion

  #region Overflow Flag
  public bool HadOverflow { get; private set; }

  public void SetHadOverflow(bool hadOverflow) => HadOverflow = hadOverflow;
  #endregion

  #region Dimensions
  private readonly float[] Dimensions = [float.NaN, float.NaN];
  private readonly float[] MeasuredDimensions = [float.NaN, float.NaN];
  private readonly float[] RawDimensions = [float.NaN, float.NaN];

  public float GetDimension(Dimension dimension) => Dimensions[YogaEnums.ToUnderlying(dimension)];

  public void SetDimension(Dimension dimension, float value) => Dimensions[YogaEnums.ToUnderlying(dimension)] = value;

  public float GetMeasuredDimension(Dimension dimension) => MeasuredDimensions[YogaEnums.ToUnderlying(dimension)];

  public void SetMeasuredDimension(Dimension dimension, float value) => MeasuredDimensions[YogaEnums.ToUnderlying(dimension)] = value;

  public float GetRawDimension(Dimension dimension) => RawDimensions[YogaEnums.ToUnderlying(dimension)];

  public void SetRawDimension(Dimension dimension, float value) => RawDimensions[YogaEnums.ToUnderlying(dimension)] = value;
  #endregion

  #region Position
  private readonly float[] Position = new float[4];

  public float GetPosition(PhysicalEdge physicalEdge) => Position[YogaEnums.ToUnderlying(physicalEdge)];

  public void SetPosition(PhysicalEdge physicalEdge, float dimension) => Position[YogaEnums.ToUnderlying(physicalEdge)] = dimension;
  #endregion

  #region Margin
  private readonly float[] Margin = new float[4];

  public float GetMargin(PhysicalEdge physicalEdge) => Margin[YogaEnums.ToUnderlying(physicalEdge)];

  public void SetMargin(PhysicalEdge physicalEdge, float dimension) => Margin[YogaEnums.ToUnderlying(physicalEdge)] = dimension;
  #endregion

  #region Border
  private readonly float[] Border = new float[4];

  public float GetBorder(PhysicalEdge physicalEdge) => Border[YogaEnums.ToUnderlying(physicalEdge)];

  public void SetBorder(PhysicalEdge physicalEdge, float dimension) => Border[YogaEnums.ToUnderlying(physicalEdge)] = dimension;
  #endregion

  #region Padding
  private readonly float[] Padding = new float[4];

  public float GetPadding(PhysicalEdge physicalEdge) => Padding[YogaEnums.ToUnderlying(physicalEdge)];

  public void SetPadding(PhysicalEdge physicalEdge, float dimension) => Padding[YogaEnums.ToUnderlying(physicalEdge)] = dimension;
  #endregion

  #region Equality
  public bool Equals(LayoutResults? other)
  {
    if (other is null)
    {
      return false;
    }

    if (ReferenceEquals(this, other))
    {
      return true;
    }

    bool isEqual = Comparison.InexactEquals(Position, other.Position) &&
                   Comparison.InexactEquals(Dimensions, other.Dimensions) &&
                   Comparison.InexactEquals(Margin, other.Margin) &&
                   Comparison.InexactEquals(Border, other.Border) &&
                   Comparison.InexactEquals(Padding, other.Padding) &&
                   Direction == other.Direction &&
                   HadOverflow == other.HadOverflow &&
                   LastOwnerDirection == other.LastOwnerDirection &&
                   ConfigVersion == other.ConfigVersion &&
                   NextCachedMeasurementsIndex == other.NextCachedMeasurementsIndex &&
                   CachedLayoutCachedMeasurement == other.CachedLayoutCachedMeasurement &&
                   ComputedFlexBasis == other.ComputedFlexBasis;

    for (int i = 0; i < MaxCachedMeasurements && isEqual; i++)
    {
      isEqual = isEqual && CachedMeasurements[i] == other.CachedMeasurements[i];
    }

    if (!Comparison.IsUndefined(MeasuredDimensions[0]) ||
        !Comparison.IsUndefined(other.MeasuredDimensions[0]))
    {
      isEqual = isEqual && (MeasuredDimensions[0] == other.MeasuredDimensions[0]);
    }

    if (!Comparison.IsUndefined(MeasuredDimensions[1]) ||
        !Comparison.IsUndefined(other.MeasuredDimensions[1]))
    {
      isEqual = isEqual && (MeasuredDimensions[1] == other.MeasuredDimensions[1]);
    }

    return isEqual;
  }

  public override bool Equals(object? obj) => obj is LayoutResults otherLayoutResults && Equals(otherLayoutResults);

  public override int GetHashCode()
  {
    HashCode hashCode = new();
    hashCode.Add(Direction);
    hashCode.Add(HadOverflow);
    hashCode.Add(LastOwnerDirection);
    hashCode.Add(ConfigVersion);
    hashCode.Add(NextCachedMeasurementsIndex);
    hashCode.Add(CachedLayoutCachedMeasurement);
    hashCode.Add(ComputedFlexBasis);

    foreach (float value in Position)
    {
      hashCode.Add(value);
    }

    foreach (float value in Dimensions)
    {
      hashCode.Add(value);
    }

    return hashCode.ToHashCode();
  }

  public static bool operator ==(LayoutResults? leftLayoutResults, LayoutResults? rightLayoutResults)
  {
    if (leftLayoutResults is null)
    {
      return rightLayoutResults is null;
    }

    return leftLayoutResults.Equals(rightLayoutResults);
  }

  public static bool operator !=(LayoutResults? leftLayoutResults, LayoutResults? rightLayoutResults) => !(leftLayoutResults == rightLayoutResults);
  #endregion
}
