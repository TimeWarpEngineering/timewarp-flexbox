#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Original C++ source: tests/FloatOptionalTest.cpp
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
#endregion

#region Design
// Ports tests/FloatOptionalTest.cpp. The CS1718 and CA2242 pragmas stay because the tests deliberately compare a value to itself and test NaN through the custom type.
#endregion

namespace TimeWarp.Flexbox.Tests.Numeric;

#pragma warning disable CS1718
#pragma warning disable CA2242
public class FloatOptionalTests
{
  private static readonly FloatOptional EmptyFloatOptional = FloatOptional.Undefined;
  private static readonly FloatOptional ZeroFloatOptional = new(0.0f);
  private static readonly FloatOptional OneFloatOptional = new(1.0f);
  private static readonly FloatOptional PositiveFloatOptional = new(1234.5f);
  private static readonly FloatOptional NegativeFloatOptional = new(-9876.5f);

  public void ValueEmptyIsUndefined()
  {
    Comparison.IsUndefined(EmptyFloatOptional.Unwrap()).ShouldBeTrue();
  }

  public void ValueZeroIsZero()
  {
    ZeroFloatOptional.Unwrap().ShouldBe(0.0f);
  }

  public void ValueOneIsOne()
  {
    OneFloatOptional.Unwrap().ShouldBe(1.0f);
  }

  public void ValuePositiveIsPositive()
  {
    PositiveFloatOptional.Unwrap().ShouldBe(1234.5f);
  }

  public void ValueNegativeIsNegative()
  {
    NegativeFloatOptional.Unwrap().ShouldBe(-9876.5f);
  }

  public void IsUndefinedForEmpty()
  {
    EmptyFloatOptional.IsUndefined.ShouldBeTrue();
  }

  public void IsUndefinedFalseForDefined()
  {
    ZeroFloatOptional.IsUndefined.ShouldBeFalse();
    OneFloatOptional.IsUndefined.ShouldBeFalse();
    PositiveFloatOptional.IsUndefined.ShouldBeFalse();
    NegativeFloatOptional.IsUndefined.ShouldBeFalse();
  }

  public void EqualityEmptyEqualsEmpty()
  {
    (EmptyFloatOptional == EmptyFloatOptional).ShouldBeTrue();
  }

  public void EqualityEmptyEqualsNaN()
  {
    (EmptyFloatOptional == float.NaN).ShouldBeTrue();
  }

  public void EqualityEmptyNotEqualsZero()
  {
    (EmptyFloatOptional == ZeroFloatOptional).ShouldBeFalse();
  }

  public void EqualityEmptyNotEqualsNegative()
  {
    (EmptyFloatOptional == NegativeFloatOptional).ShouldBeFalse();
  }

  public void EqualityEmptyNotEqualsFloat()
  {
    (EmptyFloatOptional == 12.3f).ShouldBeFalse();
  }

  public void EqualityZeroEqualsZero()
  {
    (ZeroFloatOptional == ZeroFloatOptional).ShouldBeTrue();
  }

  public void EqualityZeroEqualsFloat()
  {
    (ZeroFloatOptional == 0.0f).ShouldBeTrue();
  }

  public void EqualityZeroNotEqualsPositive()
  {
    (ZeroFloatOptional == PositiveFloatOptional).ShouldBeFalse();
  }

  public void EqualityOneEqualsOne()
  {
    (OneFloatOptional == OneFloatOptional).ShouldBeTrue();
  }

  public void EqualityOneEqualsFloat()
  {
    (OneFloatOptional == 1.0f).ShouldBeTrue();
  }

  public void EqualityPositiveEqualsPositive()
  {
    (PositiveFloatOptional == PositiveFloatOptional).ShouldBeTrue();
  }

  public void EqualityPositiveEqualsUnwrap()
  {
    (PositiveFloatOptional == PositiveFloatOptional.Unwrap()).ShouldBeTrue();
  }

  public void InequalityEmptyNotNotEqualsEmpty()
  {
    (EmptyFloatOptional != EmptyFloatOptional).ShouldBeFalse();
  }

  public void InequalityEmptyNotNotEqualsNaN()
  {
    (EmptyFloatOptional != float.NaN).ShouldBeFalse();
  }

  public void InequalityEmptyNotEqualsZero()
  {
    (EmptyFloatOptional != ZeroFloatOptional).ShouldBeTrue();
  }

  public void GreaterThanEmptyNotGreaterThanEmpty()
  {
    (EmptyFloatOptional > EmptyFloatOptional).ShouldBeFalse();
  }

  public void GreaterThanEmptyNotGreaterThanZero()
  {
    (EmptyFloatOptional > ZeroFloatOptional).ShouldBeFalse();
  }

  public void GreaterThanZeroNotGreaterThanEmpty()
  {
    (ZeroFloatOptional > EmptyFloatOptional).ShouldBeFalse();
  }

  public void GreaterThanZeroGreaterThanNegative()
  {
    (ZeroFloatOptional > NegativeFloatOptional).ShouldBeTrue();
  }

  public void GreaterThanZeroNotGreaterThanZero()
  {
    (ZeroFloatOptional > ZeroFloatOptional).ShouldBeFalse();
  }

  public void GreaterThanOneGreaterThanNegative()
  {
    (OneFloatOptional > NegativeFloatOptional).ShouldBeTrue();
  }

  public void GreaterThanOneGreaterThanZero()
  {
    (OneFloatOptional > ZeroFloatOptional).ShouldBeTrue();
  }

  public void GreaterThanNegativeGreaterThanNegativeInfinity()
  {
    (NegativeFloatOptional > new FloatOptional(float.NegativeInfinity)).ShouldBeTrue();
  }

  public void LessThanEmptyNotLessThanEmpty()
  {
    (EmptyFloatOptional < EmptyFloatOptional).ShouldBeFalse();
  }

  public void LessThanZeroNotLessThanEmpty()
  {
    (ZeroFloatOptional < EmptyFloatOptional).ShouldBeFalse();
  }

  public void LessThanNegativeLessThanZero()
  {
    (NegativeFloatOptional < ZeroFloatOptional).ShouldBeTrue();
  }

  public void LessThanZeroNotLessThanZero()
  {
    (ZeroFloatOptional < ZeroFloatOptional).ShouldBeFalse();
  }

  public void LessThanNegativeInfinityLessThanNegative()
  {
    (new FloatOptional(float.NegativeInfinity) < NegativeFloatOptional).ShouldBeTrue();
  }

  public void GreaterThanOrEqualsEmptyGreaterThanOrEqualsEmpty()
  {
    (EmptyFloatOptional >= EmptyFloatOptional).ShouldBeTrue();
  }

  public void GreaterThanOrEqualsEmptyNotGreaterThanOrEqualsZero()
  {
    (EmptyFloatOptional >= ZeroFloatOptional).ShouldBeFalse();
  }

  public void GreaterThanOrEqualsZeroNotGreaterThanOrEqualsEmpty()
  {
    (ZeroFloatOptional >= EmptyFloatOptional).ShouldBeFalse();
  }

  public void GreaterThanOrEqualsZeroGreaterThanOrEqualsNegative()
  {
    (ZeroFloatOptional >= NegativeFloatOptional).ShouldBeTrue();
  }

  public void GreaterThanOrEqualsZeroGreaterThanOrEqualsZero()
  {
    (ZeroFloatOptional >= ZeroFloatOptional).ShouldBeTrue();
  }

  public void LessThanOrEqualsEmptyLessThanOrEqualsEmpty()
  {
    (EmptyFloatOptional <= EmptyFloatOptional).ShouldBeTrue();
  }

  public void LessThanOrEqualsZeroNotLessThanOrEqualsEmpty()
  {
    (ZeroFloatOptional <= EmptyFloatOptional).ShouldBeFalse();
  }

  public void LessThanOrEqualsNegativeLessThanOrEqualsZero()
  {
    (NegativeFloatOptional <= ZeroFloatOptional).ShouldBeTrue();
  }

  public void LessThanOrEqualsZeroLessThanOrEqualsZero()
  {
    (ZeroFloatOptional <= ZeroFloatOptional).ShouldBeTrue();
  }

  public void AdditionZeroPlusOne()
  {
    (ZeroFloatOptional + OneFloatOptional).ShouldBe(OneFloatOptional);
  }

  public void AdditionNegativePlusPositive()
  {
    float n = NegativeFloatOptional.Unwrap();
    float p = PositiveFloatOptional.Unwrap();
    (NegativeFloatOptional + PositiveFloatOptional).ShouldBe(new FloatOptional(n + p));
  }

  public void AdditionEmptyPlusZero()
  {
    (EmptyFloatOptional + ZeroFloatOptional).ShouldBe(EmptyFloatOptional);
  }

  public void AdditionEmptyPlusEmpty()
  {
    (EmptyFloatOptional + EmptyFloatOptional).ShouldBe(EmptyFloatOptional);
  }

  public void AdditionNegativePlusEmpty()
  {
    (NegativeFloatOptional + EmptyFloatOptional).ShouldBe(EmptyFloatOptional);
  }

  public void MaxOrDefinedEmptyAndEmpty()
  {
    FloatOptionalExtensions.MaxOrDefined(EmptyFloatOptional, EmptyFloatOptional).ShouldBe(EmptyFloatOptional);
  }

  public void MaxOrDefinedEmptyAndPositive()
  {
    FloatOptionalExtensions.MaxOrDefined(EmptyFloatOptional, PositiveFloatOptional).ShouldBe(PositiveFloatOptional);
  }

  public void MaxOrDefinedNegativeAndEmpty()
  {
    FloatOptionalExtensions.MaxOrDefined(NegativeFloatOptional, EmptyFloatOptional).ShouldBe(NegativeFloatOptional);
  }

  public void MaxOrDefinedComparesValues()
  {
    FloatOptionalExtensions.MaxOrDefined(new FloatOptional(1.0f), new FloatOptional(1.125f))
        .ShouldBe(new FloatOptional(1.125f));
  }

  public void UnwrapEmpty()
  {
    Comparison.IsUndefined(EmptyFloatOptional.Unwrap()).ShouldBeTrue();
  }

  public void UnwrapZero()
  {
    ZeroFloatOptional.Unwrap().ShouldBe(0.0f);
  }

  public void UnwrapValue()
  {
    new FloatOptional(123456.78f).Unwrap().ShouldBe(123456.78f);
  }
}
#pragma warning restore CA2242
#pragma warning restore CS1718
