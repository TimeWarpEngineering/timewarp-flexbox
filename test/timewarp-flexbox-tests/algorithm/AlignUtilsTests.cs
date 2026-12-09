#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Tests for AlignUtils utilities
#endregion

namespace TimeWarp.Flexbox.Tests.Algorithm;

using FlexNode = TimeWarp.Flexbox.Node;

public class AlignUtilsTests
{
  #region ResolveChildAlignment - AlignSelf Takes Precedence

  public void AlignSelfFlexStartShouldOverrideParentAlignItems()
  {
    FlexNode parentNode = new() { Style = { AlignItems = Align.Center } };
    FlexNode childNode = new() { Style = { AlignSelf = Align.FlexStart } };

    Align align = AlignUtils.ResolveChildAlignment(parentNode, childNode);

    align.ShouldBe(Align.FlexStart);
  }

  public void AlignSelfCenterShouldOverrideParentAlignItems()
  {
    FlexNode parentNode = new() { Style = { AlignItems = Align.FlexEnd } };
    FlexNode childNode = new() { Style = { AlignSelf = Align.Center } };

    Align align = AlignUtils.ResolveChildAlignment(parentNode, childNode);

    align.ShouldBe(Align.Center);
  }

  #endregion

  #region ResolveChildAlignment - AlignSelf Auto Uses Parent AlignItems

  public void AlignSelfAutoShouldUseParentAlignItems()
  {
    FlexNode parentNode = new() { Style = { AlignItems = Align.Stretch } };
    FlexNode childNode = new() { Style = { AlignSelf = Align.Auto } };

    Align align = AlignUtils.ResolveChildAlignment(parentNode, childNode);

    align.ShouldBe(Align.Stretch);
  }

  public void AlignSelfAutoWithParentBaselineShouldUseBaseline()
  {
    FlexNode parentNode = new() { Style = { FlexDirection = FlexDirection.Row, AlignItems = Align.Baseline } };
    FlexNode childNode = new() { Style = { AlignSelf = Align.Auto } };

    Align align = AlignUtils.ResolveChildAlignment(parentNode, childNode);

    align.ShouldBe(Align.Baseline);
  }

  #endregion

  #region ResolveChildAlignment - Baseline in Column Direction Falls Back to FlexStart

  public void BaselineInColumnDirectionShouldFallBackToFlexStart()
  {
    FlexNode parentNode = new() { Style = { FlexDirection = FlexDirection.Column, AlignItems = Align.Baseline } };
    FlexNode childNode = new() { Style = { AlignSelf = Align.Auto } };

    Align align = AlignUtils.ResolveChildAlignment(parentNode, childNode);

    align.ShouldBe(Align.FlexStart);
  }

  public void AlignSelfBaselineInColumnDirectionShouldFallBackToFlexStart()
  {
    FlexNode parentNode = new() { Style = { FlexDirection = FlexDirection.Column, AlignItems = Align.Center } };
    FlexNode childNode = new() { Style = { AlignSelf = Align.Baseline } };

    Align align = AlignUtils.ResolveChildAlignment(parentNode, childNode);

    align.ShouldBe(Align.FlexStart);
  }

  public void BaselineInColumnReverseShouldFallBackToFlexStart()
  {
    FlexNode parentNode = new() { Style = { FlexDirection = FlexDirection.ColumnReverse, AlignItems = Align.Baseline } };
    FlexNode childNode = new() { Style = { AlignSelf = Align.Auto } };

    Align align = AlignUtils.ResolveChildAlignment(parentNode, childNode);

    align.ShouldBe(Align.FlexStart);
  }

  #endregion

  #region ResolveChildAlignment - Baseline Valid in Row Direction

  public void BaselineInRowDirectionShouldRemainBaseline()
  {
    FlexNode parentNode = new() { Style = { FlexDirection = FlexDirection.Row, AlignItems = Align.Baseline } };
    FlexNode childNode = new() { Style = { AlignSelf = Align.Auto } };

    Align align = AlignUtils.ResolveChildAlignment(parentNode, childNode);

    align.ShouldBe(Align.Baseline);
  }

  public void BaselineInRowReverseDirectionShouldRemainBaseline()
  {
    FlexNode parentNode = new() { Style = { FlexDirection = FlexDirection.RowReverse, AlignItems = Align.Baseline } };
    FlexNode childNode = new() { Style = { AlignSelf = Align.Auto } };

    Align align = AlignUtils.ResolveChildAlignment(parentNode, childNode);

    align.ShouldBe(Align.Baseline);
  }

  #endregion

  #region FallbackAlignment (Align) - Distribution Values Fall Back

  public void SpaceBetweenAlignShouldFallBackToFlexStart()
  {
    Align align = AlignUtils.FallbackAlignment(Align.SpaceBetween);

    align.ShouldBe(Align.FlexStart);
  }

  public void StretchAlignShouldFallBackToFlexStart()
  {
    Align align = AlignUtils.FallbackAlignment(Align.Stretch);

    align.ShouldBe(Align.FlexStart);
  }

  public void SpaceAroundAlignShouldFallBackToFlexStart()
  {
    Align align = AlignUtils.FallbackAlignment(Align.SpaceAround);

    align.ShouldBe(Align.FlexStart);
  }

  public void SpaceEvenlyAlignShouldFallBackToFlexStart()
  {
    Align align = AlignUtils.FallbackAlignment(Align.SpaceEvenly);

    align.ShouldBe(Align.FlexStart);
  }

  #endregion

  #region FallbackAlignment (Align) - Non-Distribution Values Unchanged

  public void FlexStartAlignShouldRemainFlexStart()
  {
    Align align = AlignUtils.FallbackAlignment(Align.FlexStart);

    align.ShouldBe(Align.FlexStart);
  }

  public void FlexEndAlignShouldRemainFlexEnd()
  {
    Align align = AlignUtils.FallbackAlignment(Align.FlexEnd);

    align.ShouldBe(Align.FlexEnd);
  }

  public void CenterAlignShouldRemainCenter()
  {
    Align align = AlignUtils.FallbackAlignment(Align.Center);

    align.ShouldBe(Align.Center);
  }

  public void BaselineAlignShouldRemainBaseline()
  {
    Align align = AlignUtils.FallbackAlignment(Align.Baseline);

    align.ShouldBe(Align.Baseline);
  }

  #endregion

  #region FallbackAlignment (Justify) - Distribution Values Fall Back

  public void SpaceBetweenJustifyShouldFallBackToFlexStart()
  {
    Justify justify = AlignUtils.FallbackAlignment(Justify.SpaceBetween);

    justify.ShouldBe(Justify.FlexStart);
  }

  public void SpaceAroundJustifyShouldFallBackToFlexStart()
  {
    Justify justify = AlignUtils.FallbackAlignment(Justify.SpaceAround);

    justify.ShouldBe(Justify.FlexStart);
  }

  public void SpaceEvenlyJustifyShouldFallBackToFlexStart()
  {
    Justify justify = AlignUtils.FallbackAlignment(Justify.SpaceEvenly);

    justify.ShouldBe(Justify.FlexStart);
  }

  #endregion

  #region FallbackAlignment (Justify) - Non-Distribution Values Unchanged

  public void FlexStartJustifyShouldRemainFlexStart()
  {
    Justify justify = AlignUtils.FallbackAlignment(Justify.FlexStart);

    justify.ShouldBe(Justify.FlexStart);
  }

  public void FlexEndJustifyShouldRemainFlexEnd()
  {
    Justify justify = AlignUtils.FallbackAlignment(Justify.FlexEnd);

    justify.ShouldBe(Justify.FlexEnd);
  }

  public void CenterJustifyShouldRemainCenter()
  {
    Justify justify = AlignUtils.FallbackAlignment(Justify.Center);

    justify.ShouldBe(Justify.Center);
  }

  #endregion
}
