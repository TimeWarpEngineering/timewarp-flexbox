#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Original C++ source: yoga/numeric/FloatOptional.h
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
#endregion

#region Design
// - Ports yoga/numeric/FloatOptional.h. Undefined is NaN.
// - C++ defaults to NaN but default(FloatOptional) in C# is 0 and a struct cannot define a parameterless constructor, so callers use FloatOptional.Undefined or new FloatOptional(float.NaN).
// - Two undefined values are equal and hash alike, unlike raw NaN comparison.
#endregion

namespace TimeWarp.Flexbox;

[System.Diagnostics.CodeAnalysis.SuppressMessage("Usage", "CA2231:Overload operator equals on overriding value type Equals", Justification = "Operators are implemented below")]
public readonly struct FloatOptional : IEquatable<FloatOptional>, IComparable<FloatOptional>
{
  [TypeStemIdentifier("Public Yoga API name; renaming it would break consumers")]
  public static FloatOptional Undefined => new(float.NaN);

  [TypeStemIdentifier("Public Yoga API name; renaming it would break consumers")]
  public static readonly FloatOptional Zero = new(0f);

  private readonly float Value;

  public FloatOptional(float value)
  {
    Value = value;
  }

  public static FloatOptional FromSingle(float value) => new(value);

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public float Unwrap() => Value;

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public float UnwrapOrDefault(float defaultValue) => IsUndefined ? defaultValue : Value;

  public bool IsUndefined
  {
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    get => Comparison.IsUndefined(Value);
  }

  public bool IsDefined
  {
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    get => Comparison.IsDefined(Value);
  }

  public static FloatOptional Add(FloatOptional leftFloatOptional, FloatOptional rightFloatOptional) => new(leftFloatOptional.Value + rightFloatOptional.Value);

  public int CompareTo(FloatOptional other)
  {
    if (IsUndefined && other.IsUndefined)
    {
      return 0;
    }

    if (IsUndefined)
    {
      return -1;
    }

    if (other.IsUndefined)
    {
      return 1;
    }

    return Value.CompareTo(other.Value);
  }

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public bool Equals(FloatOptional other) =>
      Value == other.Value || (IsUndefined && other.IsUndefined);

  public override bool Equals(object? obj) => obj is FloatOptional otherFloatOptional && Equals(otherFloatOptional);

  public override int GetHashCode() =>
      IsUndefined ? 0 : Value.GetHashCode();

  public override string ToString() => IsUndefined ? "undefined" : Value.ToString(CultureInfo.InvariantCulture);

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static bool operator ==(FloatOptional leftFloatOptional, FloatOptional rightFloatOptional) => leftFloatOptional.Equals(rightFloatOptional);

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static bool operator !=(FloatOptional leftFloatOptional, FloatOptional rightFloatOptional) => !leftFloatOptional.Equals(rightFloatOptional);

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static bool operator ==(FloatOptional leftFloatOptional, float right) => leftFloatOptional.Equals(new FloatOptional(right));

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static bool operator !=(FloatOptional leftFloatOptional, float right) => !leftFloatOptional.Equals(new FloatOptional(right));

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static bool operator ==(float left, FloatOptional rightFloatOptional) => rightFloatOptional.Equals(new FloatOptional(left));

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static bool operator !=(float left, FloatOptional rightFloatOptional) => !rightFloatOptional.Equals(new FloatOptional(left));

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static bool operator >(FloatOptional leftFloatOptional, FloatOptional rightFloatOptional) => leftFloatOptional.Value > rightFloatOptional.Value;

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static bool operator <(FloatOptional leftFloatOptional, FloatOptional rightFloatOptional) => leftFloatOptional.Value < rightFloatOptional.Value;

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static bool operator >=(FloatOptional leftFloatOptional, FloatOptional rightFloatOptional) => leftFloatOptional > rightFloatOptional || leftFloatOptional == rightFloatOptional;

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static bool operator <=(FloatOptional leftFloatOptional, FloatOptional rightFloatOptional) => leftFloatOptional < rightFloatOptional || leftFloatOptional == rightFloatOptional;

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static FloatOptional operator +(FloatOptional leftFloatOptional, FloatOptional rightFloatOptional) => new(leftFloatOptional.Value + rightFloatOptional.Value);

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static implicit operator FloatOptional(float value) => new(value);
}

internal static class FloatOptionalExtensions
{
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static FloatOptional MaxOrDefined(FloatOptional leftFloatOptional, FloatOptional rightFloatOptional) =>
      new(Comparison.MaxOrDefined(leftFloatOptional.Unwrap(), rightFloatOptional.Unwrap()));

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static bool InexactEquals(FloatOptional leftFloatOptional, FloatOptional rightFloatOptional) =>
      Comparison.InexactEquals(leftFloatOptional.Unwrap(), rightFloatOptional.Unwrap());
}
