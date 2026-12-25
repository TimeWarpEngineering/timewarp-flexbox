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
  #region Ordinal Count Tests

  public void AlignShouldHaveCorrectOrdinalCount()
  {
    YogaEnums.OrdinalCount<Align>().ShouldBe(10);
  }

  public void BoxSizingShouldHaveCorrectOrdinalCount()
  {
    YogaEnums.OrdinalCount<BoxSizing>().ShouldBe(2);
  }

  public void DimensionShouldHaveCorrectOrdinalCount()
  {
    YogaEnums.OrdinalCount<Dimension>().ShouldBe(2);
  }

  public void DirectionShouldHaveCorrectOrdinalCount()
  {
    YogaEnums.OrdinalCount<Direction>().ShouldBe(3);
  }

  public void DisplayShouldHaveCorrectOrdinalCount()
  {
    YogaEnums.OrdinalCount<Display>().ShouldBe(3);
  }

  public void EdgeShouldHaveCorrectOrdinalCount()
  {
    YogaEnums.OrdinalCount<Edge>().ShouldBe(9);
  }

  public void ErrataShouldHaveCorrectOrdinalCount()
  {
    YogaEnums.OrdinalCount<Errata>().ShouldBe(6);
  }

  public void ExperimentalFeatureShouldHaveCorrectOrdinalCount()
  {
    YogaEnums.OrdinalCount<ExperimentalFeature>().ShouldBe(1);
  }

  public void FlexDirectionShouldHaveCorrectOrdinalCount()
  {
    YogaEnums.OrdinalCount<FlexDirection>().ShouldBe(4);
  }

  public void GutterShouldHaveCorrectOrdinalCount()
  {
    YogaEnums.OrdinalCount<Gutter>().ShouldBe(3);
  }

  public void JustifyShouldHaveCorrectOrdinalCount()
  {
    YogaEnums.OrdinalCount<Justify>().ShouldBe(6);
  }

  public void LogLevelShouldHaveCorrectOrdinalCount()
  {
    YogaEnums.OrdinalCount<LogLevel>().ShouldBe(6);
  }

  public void MeasureModeShouldHaveCorrectOrdinalCount()
  {
    YogaEnums.OrdinalCount<MeasureMode>().ShouldBe(3);
  }

  public void NodeTypeShouldHaveCorrectOrdinalCount()
  {
    YogaEnums.OrdinalCount<NodeType>().ShouldBe(2);
  }

  public void OverflowShouldHaveCorrectOrdinalCount()
  {
    YogaEnums.OrdinalCount<Overflow>().ShouldBe(3);
  }

  public void PositionTypeShouldHaveCorrectOrdinalCount()
  {
    YogaEnums.OrdinalCount<PositionType>().ShouldBe(3);
  }

  public void UnitShouldHaveCorrectOrdinalCount()
  {
    YogaEnums.OrdinalCount<Unit>().ShouldBe(7);
  }

  public void WrapShouldHaveCorrectOrdinalCount()
  {
    YogaEnums.OrdinalCount<Wrap>().ShouldBe(3);
  }

  #endregion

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

  #region Ordinals Iteration Tests

  public void FlexDirectionOrdinalsShouldIterateAllValues()
  {
    List<FlexDirection> values = [.. YogaEnums.Ordinals<FlexDirection>()];
    values.Count.ShouldBe(4);
    values[0].ShouldBe(FlexDirection.Column);
    values[1].ShouldBe(FlexDirection.ColumnReverse);
    values[2].ShouldBe(FlexDirection.Row);
    values[3].ShouldBe(FlexDirection.RowReverse);
  }

  public void DisplayOrdinalsShouldIterateAllValues()
  {
    List<Display> values = [.. YogaEnums.Ordinals<Display>()];
    values.Count.ShouldBe(3);
    values[0].ShouldBe(Display.Flex);
    values[1].ShouldBe(Display.None);
    values[2].ShouldBe(Display.Contents);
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
