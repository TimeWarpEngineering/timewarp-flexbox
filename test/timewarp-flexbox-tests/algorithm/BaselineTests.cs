#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Tests for Baseline utilities
#endregion

namespace TimeWarp.Flexbox.Tests.Algorithm;

using FlexNode = TimeWarp.Flexbox.Node;

/// <summary>
/// Tests for Baseline utilities.
/// </summary>
public class BaselineTests
{
  #region IsBaselineLayout - Row Direction

  public void IsBaselineLayoutShouldReturnTrueWhenAlignItemsIsBaseline()
  {
    // Arrange
    FlexNode node = new()
    {
      Style =
            {
                FlexDirection = FlexDirection.Row,
                AlignItems = Align.Baseline
            }
    };

    // Act
    bool result = Baseline.IsBaselineLayout(node);

    // Assert
    result.ShouldBeTrue();
  }

  public void IsBaselineLayoutShouldReturnTrueWhenChildHasAlignSelfBaseline()
  {
    // Arrange
    FlexNode parentNode = new()
    {
      Style =
            {
                FlexDirection = FlexDirection.Row,
                AlignItems = Align.FlexStart
            }
    };

    FlexNode childNode = new()
    {
      Style =
            {
                AlignSelf = Align.Baseline,
                PositionType = PositionType.Relative // Not absolute
            }
    };
    parentNode.InsertChild(childNode, parentNode.GetChildCount());

    // Act
    bool result = Baseline.IsBaselineLayout(parentNode);

    // Assert
    result.ShouldBeTrue();
  }

  public void IsBaselineLayoutShouldReturnFalseWhenNoBaselineAlignment()
  {
    // Arrange
    FlexNode node = new()
    {
      Style =
            {
                FlexDirection = FlexDirection.Row,
                AlignItems = Align.FlexStart
            }
    };

    // Act
    bool result = Baseline.IsBaselineLayout(node);

    // Assert
    result.ShouldBeFalse();
  }

  #endregion

  #region IsBaselineLayout - Column Direction

  public void IsBaselineLayoutShouldReturnFalseForColumnDirection()
  {
    // Arrange - Baseline doesn't apply in column direction
    FlexNode node = new()
    {
      Style =
            {
                FlexDirection = FlexDirection.Column,
                AlignItems = Align.Baseline
            }
    };

    // Act
    bool result = Baseline.IsBaselineLayout(node);

    // Assert - Always false for column
    result.ShouldBeFalse();
  }

  public void IsBaselineLayoutShouldReturnFalseForColumnReverseDirection()
  {
    // Arrange
    FlexNode node = new()
    {
      Style =
            {
                FlexDirection = FlexDirection.ColumnReverse,
                AlignItems = Align.Baseline
            }
    };

    // Act
    bool result = Baseline.IsBaselineLayout(node);

    // Assert - Always false for column-reverse
    result.ShouldBeFalse();
  }

  #endregion

  #region IsBaselineLayout - Absolute Children Ignored

  public void IsBaselineLayoutShouldIgnoreAbsolutePositionedChildren()
  {
    // Arrange
    FlexNode parentNode = new()
    {
      Style =
            {
                FlexDirection = FlexDirection.Row,
                AlignItems = Align.FlexStart
            }
    };

    // Absolute child with baseline alignment should be ignored
    FlexNode absoluteChildNode = new()
    {
      Style =
            {
                AlignSelf = Align.Baseline,
                PositionType = PositionType.Absolute
            }
    };
    parentNode.InsertChild(absoluteChildNode, parentNode.GetChildCount());

    // Act
    bool result = Baseline.IsBaselineLayout(parentNode);

    // Assert - Should be false because absolute children are ignored
    result.ShouldBeFalse();
  }

  #endregion

  #region CalculateBaseline - No Children

  public void CalculateBaselineShouldReturnHeightForNodeWithNoChildren()
  {
    // Arrange
    FlexNode node = new();
    node.Layout.SetMeasuredDimension(Dimension.Height, 100f);

    // Act
    float baseline = Baseline.CalculateBaseline(node);

    // Assert - Returns height when no children
    baseline.ShouldBe(100f);
  }

  #endregion

  #region CalculateBaseline - With Custom Baseline Function

  public void CalculateBaselineShouldUseCustomBaselineFunc()
  {
    // Arrange
    FlexNode node = new();
    node.Layout.SetMeasuredDimension(Dimension.Width, 100f);
    node.Layout.SetMeasuredDimension(Dimension.Height, 50f);

    // Set a custom baseline function
    node.BaselineFunc = (_, _, height) => height * 0.8f; // 80% of height

    // Act
    float baseline = Baseline.CalculateBaseline(node);

    // Assert - Should use custom baseline func: 50 * 0.8 = 40
    baseline.ShouldBe(40f);
  }

  #endregion

  #region CalculateBaseline - First Child Without Baseline Alignment

  public void CalculateBaselineShouldUseFirstNonAbsoluteChildAsDefault()
  {
    // Arrange
    FlexNode parentNode = new();
    parentNode.Layout.SetMeasuredDimension(Dimension.Height, 200f);

    FlexNode childNode = new();
    childNode.Layout.SetMeasuredDimension(Dimension.Height, 50f);
    childNode.SetLayoutPosition(10f, PhysicalEdge.Top);
    parentNode.InsertChild(childNode, parentNode.GetChildCount());

    // Act
    float baseline = Baseline.CalculateBaseline(parentNode);

    // Assert - Child baseline (50, its height) + top position (10) = 60
    baseline.ShouldBe(60f);
  }

  #endregion

  #region CalculateBaseline - Child With Baseline Alignment

  public void CalculateBaselineShouldPreferChildWithBaselineAlignment()
  {
    // Arrange
    FlexNode parentNode = new()
    {
      Style =
            {
                FlexDirection = FlexDirection.Row,
                AlignItems = Align.FlexStart
            }
    };
    parentNode.Layout.SetMeasuredDimension(Dimension.Height, 200f);

    // First child without baseline alignment
    FlexNode child1Node = new();
    child1Node.Layout.SetMeasuredDimension(Dimension.Height, 30f);
    child1Node.SetLayoutPosition(0f, PhysicalEdge.Top);
    parentNode.InsertChild(child1Node, parentNode.GetChildCount());

    // Second child with baseline alignment (should be preferred)
    FlexNode child2Node = new()
    {
      Style = { AlignSelf = Align.Baseline }
    };
    child2Node.Layout.SetMeasuredDimension(Dimension.Height, 40f);
    child2Node.SetLayoutPosition(20f, PhysicalEdge.Top);
    parentNode.InsertChild(child2Node, parentNode.GetChildCount());

    // Act
    float baseline = Baseline.CalculateBaseline(parentNode);

    // Assert - Should use child2: height (40) + top (20) = 60
    baseline.ShouldBe(60f);
  }

  #endregion

  #region CalculateBaseline - Skips Absolute Children

  public void CalculateBaselineShouldSkipAbsolutePositionedChildren()
  {
    // Arrange
    FlexNode parentNode = new();
    parentNode.Layout.SetMeasuredDimension(Dimension.Height, 200f);

    // Absolute child should be skipped
    FlexNode absoluteChildNode = new()
    {
      Style = { PositionType = PositionType.Absolute }
    };
    absoluteChildNode.Layout.SetMeasuredDimension(Dimension.Height, 100f);
    absoluteChildNode.SetLayoutPosition(0f, PhysicalEdge.Top);
    parentNode.InsertChild(absoluteChildNode, parentNode.GetChildCount());

    // Relative child should be used
    FlexNode relativeChildNode = new()
    {
      Style = { PositionType = PositionType.Relative }
    };
    relativeChildNode.Layout.SetMeasuredDimension(Dimension.Height, 50f);
    relativeChildNode.SetLayoutPosition(10f, PhysicalEdge.Top);
    parentNode.InsertChild(relativeChildNode, parentNode.GetChildCount());

    // Act
    float baseline = Baseline.CalculateBaseline(parentNode);

    // Assert - Should use relative child: height (50) + top (10) = 60
    baseline.ShouldBe(60f);
  }

  #endregion

  #region CalculateBaseline - Reference Baseline Child

  public void CalculateBaselineShouldPreferReferenceBaselineChild()
  {
    // Arrange
    FlexNode parentNode = new();
    parentNode.Layout.SetMeasuredDimension(Dimension.Height, 200f);

    // First child
    FlexNode child1Node = new();
    child1Node.Layout.SetMeasuredDimension(Dimension.Height, 30f);
    child1Node.SetLayoutPosition(0f, PhysicalEdge.Top);
    parentNode.InsertChild(child1Node, parentNode.GetChildCount());

    // Second child marked as reference baseline
    FlexNode child2Node = new();
    child2Node.IsReferenceBaseline = true;
    child2Node.Layout.SetMeasuredDimension(Dimension.Height, 40f);
    child2Node.SetLayoutPosition(25f, PhysicalEdge.Top);
    parentNode.InsertChild(child2Node, parentNode.GetChildCount());

    // Act
    float baseline = Baseline.CalculateBaseline(parentNode);

    // Assert - Should use reference baseline child: height (40) + top (25) = 65
    baseline.ShouldBe(65f);
  }

  #endregion

  #region CalculateBaseline - Only First Line Children

  public void CalculateBaselineShouldOnlyConsiderFirstLineChildren()
  {
    // Arrange
    FlexNode parentNode = new();
    parentNode.Layout.SetMeasuredDimension(Dimension.Height, 200f);

    // Child on line 0
    FlexNode child1Node = new();
    child1Node.LineIndex = 0;
    child1Node.Layout.SetMeasuredDimension(Dimension.Height, 30f);
    child1Node.SetLayoutPosition(5f, PhysicalEdge.Top);
    parentNode.InsertChild(child1Node, parentNode.GetChildCount());

    // Child on line 1 - should be ignored
    FlexNode child2Node = new();
    child2Node.LineIndex = 1;
    child2Node.Layout.SetMeasuredDimension(Dimension.Height, 100f);
    child2Node.SetLayoutPosition(50f, PhysicalEdge.Top);
    parentNode.InsertChild(child2Node, parentNode.GetChildCount());

    // Act
    float baseline = Baseline.CalculateBaseline(parentNode);

    // Assert - Should use child1 (line 0): height (30) + top (5) = 35
    baseline.ShouldBe(35f);
  }

  #endregion
}
