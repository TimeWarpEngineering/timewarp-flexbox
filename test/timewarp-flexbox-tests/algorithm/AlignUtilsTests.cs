#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Tests for AlignUtils utilities
#endregion

namespace TimeWarp.Flexbox.Tests.Algorithm;

using FlexNode = TimeWarp.Flexbox.Node;

/// <summary>
/// Tests for AlignUtils utilities.
/// </summary>
public class AlignUtilsTests
{
  #region ResolveChildAlignment - AlignSelf Takes Precedence

  public void AlignSelfFlexStartShouldOverrideParentAlignItems()
  {
    // Arrange
    FlexNode parentNode = new() { Style = { AlignItems = Align.Center } };
    FlexNode childNode = new() { Style = { AlignSelf = Align.FlexStart } };

    // Act
    Align align = AlignUtils.ResolveChildAlignment(parentNode, childNode);

    // Assert
    align.ShouldBe(Align.FlexStart);
  }

  public void AlignSelfCenterShouldOverrideParentAlignItems()
  {
    // Arrange
    FlexNode parentNode = new() { Style = { AlignItems = Align.FlexEnd } };
    FlexNode childNode = new() { Style = { AlignSelf = Align.Center } };

    // Act
    Align align = AlignUtils.ResolveChildAlignment(parentNode, childNode);

    // Assert
    align.ShouldBe(Align.Center);
  }

  #endregion

  #region ResolveChildAlignment - AlignSelf Auto Uses Parent AlignItems

  public void AlignSelfAutoShouldUseParentAlignItems()
  {
    // Arrange
    FlexNode parentNode = new() { Style = { AlignItems = Align.Stretch } };
    FlexNode childNode = new() { Style = { AlignSelf = Align.Auto } };

    // Act
    Align align = AlignUtils.ResolveChildAlignment(parentNode, childNode);

    // Assert
    align.ShouldBe(Align.Stretch);
  }

  public void AlignSelfAutoWithParentBaselineShouldUseBaseline()
  {
    // Arrange - Row direction (baseline is valid)
    FlexNode parentNode = new() { Style = { FlexDirection = FlexDirection.Row, AlignItems = Align.Baseline } };
    FlexNode childNode = new() { Style = { AlignSelf = Align.Auto } };

    // Act
    Align align = AlignUtils.ResolveChildAlignment(parentNode, childNode);

    // Assert
    align.ShouldBe(Align.Baseline);
  }

  #endregion

  #region ResolveChildAlignment - Baseline in Column Direction Falls Back to FlexStart

  public void BaselineInColumnDirectionShouldFallBackToFlexStart()
  {
    // Arrange - Column direction with baseline alignment
    FlexNode parentNode = new() { Style = { FlexDirection = FlexDirection.Column, AlignItems = Align.Baseline } };
    FlexNode childNode = new() { Style = { AlignSelf = Align.Auto } };

    // Act
    Align align = AlignUtils.ResolveChildAlignment(parentNode, childNode);

    // Assert - Baseline doesn't make sense in column, falls back to FlexStart
    align.ShouldBe(Align.FlexStart);
  }

  public void AlignSelfBaselineInColumnDirectionShouldFallBackToFlexStart()
  {
    // Arrange - Column direction with child explicitly using baseline
    FlexNode parentNode = new() { Style = { FlexDirection = FlexDirection.Column, AlignItems = Align.Center } };
    FlexNode childNode = new() { Style = { AlignSelf = Align.Baseline } };

    // Act
    Align align = AlignUtils.ResolveChildAlignment(parentNode, childNode);

    // Assert
    align.ShouldBe(Align.FlexStart);
  }

  public void BaselineInColumnReverseShouldFallBackToFlexStart()
  {
    // Arrange - ColumnReverse is also a column direction
    FlexNode parentNode = new() { Style = { FlexDirection = FlexDirection.ColumnReverse, AlignItems = Align.Baseline } };
    FlexNode childNode = new() { Style = { AlignSelf = Align.Auto } };

    // Act
    Align align = AlignUtils.ResolveChildAlignment(parentNode, childNode);

    // Assert
    align.ShouldBe(Align.FlexStart);
  }

  #endregion

  #region ResolveChildAlignment - Baseline Valid in Row Direction

  public void BaselineInRowDirectionShouldRemainBaseline()
  {
    // Arrange
    FlexNode parentNode = new() { Style = { FlexDirection = FlexDirection.Row, AlignItems = Align.Baseline } };
    FlexNode childNode = new() { Style = { AlignSelf = Align.Auto } };

    // Act
    Align align = AlignUtils.ResolveChildAlignment(parentNode, childNode);

    // Assert
    align.ShouldBe(Align.Baseline);
  }

  public void BaselineInRowReverseDirectionShouldRemainBaseline()
  {
    // Arrange
    FlexNode parentNode = new() { Style = { FlexDirection = FlexDirection.RowReverse, AlignItems = Align.Baseline } };
    FlexNode childNode = new() { Style = { AlignSelf = Align.Auto } };

    // Act
    Align align = AlignUtils.ResolveChildAlignment(parentNode, childNode);

    // Assert
    align.ShouldBe(Align.Baseline);
  }

  #endregion

  #region FallbackAlignment (Align) - Distribution Values Fall Back

  public void SpaceBetweenAlignShouldFallBackToFlexStart()
  {
    // Act
    Align align = AlignUtils.FallbackAlignment(Align.SpaceBetween);

    // Assert
    align.ShouldBe(Align.FlexStart);
  }

  public void StretchAlignShouldFallBackToFlexStart()
  {
    // Act
    Align align = AlignUtils.FallbackAlignment(Align.Stretch);

    // Assert
    align.ShouldBe(Align.FlexStart);
  }

  public void SpaceAroundAlignShouldFallBackToFlexStart()
  {
    // Act
    Align align = AlignUtils.FallbackAlignment(Align.SpaceAround);

    // Assert
    align.ShouldBe(Align.FlexStart);
  }

  public void SpaceEvenlyAlignShouldFallBackToFlexStart()
  {
    // Act
    Align align = AlignUtils.FallbackAlignment(Align.SpaceEvenly);

    // Assert
    align.ShouldBe(Align.FlexStart);
  }

  #endregion

  #region FallbackAlignment (Align) - Non-Distribution Values Unchanged

  public void FlexStartAlignShouldRemainFlexStart()
  {
    // Act
    Align align = AlignUtils.FallbackAlignment(Align.FlexStart);

    // Assert
    align.ShouldBe(Align.FlexStart);
  }

  public void FlexEndAlignShouldRemainFlexEnd()
  {
    // Act
    Align align = AlignUtils.FallbackAlignment(Align.FlexEnd);

    // Assert
    align.ShouldBe(Align.FlexEnd);
  }

  public void CenterAlignShouldRemainCenter()
  {
    // Act
    Align align = AlignUtils.FallbackAlignment(Align.Center);

    // Assert
    align.ShouldBe(Align.Center);
  }

  public void BaselineAlignShouldRemainBaseline()
  {
    // Act
    Align align = AlignUtils.FallbackAlignment(Align.Baseline);

    // Assert
    align.ShouldBe(Align.Baseline);
  }

  #endregion

  #region FallbackAlignment (Justify) - Distribution Values Fall Back

  public void SpaceBetweenJustifyShouldFallBackToFlexStart()
  {
    // Act
    Justify justify = AlignUtils.FallbackAlignment(Justify.SpaceBetween);

    // Assert
    justify.ShouldBe(Justify.FlexStart);
  }

  public void SpaceAroundJustifyShouldFallBackToFlexStart()
  {
    // Act
    Justify justify = AlignUtils.FallbackAlignment(Justify.SpaceAround);

    // Assert
    justify.ShouldBe(Justify.FlexStart);
  }

  public void SpaceEvenlyJustifyShouldFallBackToFlexStart()
  {
    // Act
    Justify justify = AlignUtils.FallbackAlignment(Justify.SpaceEvenly);

    // Assert
    justify.ShouldBe(Justify.FlexStart);
  }

  #endregion

  #region FallbackAlignment (Justify) - Non-Distribution Values Unchanged

  public void FlexStartJustifyShouldRemainFlexStart()
  {
    // Act
    Justify justify = AlignUtils.FallbackAlignment(Justify.FlexStart);

    // Assert
    justify.ShouldBe(Justify.FlexStart);
  }

  public void FlexEndJustifyShouldRemainFlexEnd()
  {
    // Act
    Justify justify = AlignUtils.FallbackAlignment(Justify.FlexEnd);

    // Assert
    justify.ShouldBe(Justify.FlexEnd);
  }

  public void CenterJustifyShouldRemainCenter()
  {
    // Act
    Justify justify = AlignUtils.FallbackAlignment(Justify.Center);

    // Assert
    justify.ShouldBe(Justify.Center);
  }

  #endregion
}
