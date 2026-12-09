#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Original C++ source: yoga/numeric/Comparison.h
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
#endregion

#region Design
// - Ports yoga/numeric/Comparison.h.
#endregion

namespace TimeWarp.Flexbox;

public static class Comparison
{
  public const float Tolerance = 0.0001f;

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static bool IsUndefined(float value) => float.IsNaN(value);

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static bool IsUndefined(double value) => double.IsNaN(value);

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static bool IsDefined(float value) => !float.IsNaN(value);

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static bool IsDefined(double value) => !double.IsNaN(value);

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static bool IsInfinity(float value) => float.IsInfinity(value);

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static bool IsInfinity(double value) => double.IsInfinity(value);

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static float MaxOrDefined(float a, float b)
  {
    if (IsDefined(a) && IsDefined(b))
    {
      return MathF.Max(a, b);
    }

    return IsUndefined(a) ? b : a;
  }

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static double MaxOrDefined(double a, double b)
  {
    if (IsDefined(a) && IsDefined(b))
    {
      return Math.Max(a, b);
    }

    return IsUndefined(a) ? b : a;
  }

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static float MinOrDefined(float a, float b)
  {
    if (IsDefined(a) && IsDefined(b))
    {
      return MathF.Min(a, b);
    }

    return IsUndefined(a) ? b : a;
  }

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static double MinOrDefined(double a, double b)
  {
    if (IsDefined(a) && IsDefined(b))
    {
      return Math.Min(a, b);
    }

    return IsUndefined(a) ? b : a;
  }

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static bool InexactEquals(float a, float b)
  {
    if (IsDefined(a) && IsDefined(b))
    {
      return MathF.Abs(a - b) < Tolerance;
    }

    return IsUndefined(a) && IsUndefined(b);
  }

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static bool InexactEquals(double a, double b)
  {
    if (IsDefined(a) && IsDefined(b))
    {
      return Math.Abs(a - b) < Tolerance;
    }

    return IsUndefined(a) && IsUndefined(b);
  }

  public static bool InexactEquals(ReadOnlySpan<float> span1, ReadOnlySpan<float> span2)
  {
    if (span1.Length != span2.Length)
    {
      return false;
    }

    for (int i = 0; i < span1.Length; i++)
    {
      if (!InexactEquals(span1[i], span2[i]))
      {
        return false;
      }
    }

    return true;
  }

  public static bool InexactEquals(float[] array1, float[] array2)
  {
    return InexactEquals(array1.AsSpan(), array2.AsSpan());
  }
}
