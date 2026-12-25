#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Tests for YGEnums enum definitions
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
#endregion

namespace TimeWarp.Flexbox.Tests.Enums;

public class YGEnumsTests
{
  #region Errata Flags Tests

  public void ErrataNoneShouldHaveValueZero()
  {
    ((int)Errata.None).ShouldBe(0);
  }

  public void ErrataStretchFlexBasisShouldHaveValueOne()
  {
    ((int)Errata.StretchFlexBasis).ShouldBe(1);
  }

  public void ErrataAllShouldHaveValueMaxInt()
  {
    ((int)Errata.All).ShouldBe(2147483647);
  }

  public void ErrataClassicShouldHaveValueMaxIntMinusOne()
  {
    ((int)Errata.Classic).ShouldBe(2147483646);
  }

  public void ErrataShouldSupportBitwiseOr()
  {
    Errata combinedErrata = Errata.StretchFlexBasis | Errata.AbsolutePercentAgainstInnerSize;
    ((int)combinedErrata).ShouldBe(5);
  }

  public void ErrataShouldSupportHasFlag()
  {
    Errata combinedErrata = Errata.StretchFlexBasis | Errata.AbsolutePercentAgainstInnerSize;
    combinedErrata.HasFlag(Errata.StretchFlexBasis).ShouldBeTrue();
    combinedErrata.HasFlag(Errata.AbsolutePercentAgainstInnerSize).ShouldBeTrue();
    combinedErrata.HasFlag(Errata.AbsolutePositionWithoutInsetsExcludesPadding).ShouldBeFalse();
  }

  #endregion

  #region ToUnderlying Tests

  public void ToUnderlyingFlexDirectionColumnShouldReturnZero()
  {
    YogaEnums.ToUnderlying(FlexDirection.Column).ShouldBe(0);
  }

  public void ToUnderlyingFlexDirectionRowReverseShouldReturnThree()
  {
    YogaEnums.ToUnderlying(FlexDirection.RowReverse).ShouldBe(3);
  }

  public void ToUnderlyingEdgeAllShouldReturnEight()
  {
    YogaEnums.ToUnderlying(Edge.All).ShouldBe(8);
  }

  #endregion
}
