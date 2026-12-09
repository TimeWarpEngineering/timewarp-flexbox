#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Tests for Baseline utilities
#endregion

namespace TimeWarp.Flexbox.Tests.Algorithm;

using FlexNode = TimeWarp.Flexbox.Node;

public class BaselineTests
{
  #region IsBaselineLayout - Row Direction

  public void IsBaselineLayoutShouldReturnTrueWhenAlignItemsIsBaseline()
  {
    FlexNode node = new()
    {
      Style =
            {
                FlexDirection = FlexDirection.Row,
                AlignItems = Align.Baseline
            }
    };

    bool result = Baseline.IsBaselineLayout(node);

    result.ShouldBeTrue();
  }

  public void IsBaselineLayoutShouldReturnTrueWhenChildHasAlignSelfBaseline()
  {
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
                PositionType = PositionType.Relative
            }
    };
    parentNode.InsertChild(childNode, parentNode.GetChildCount());

    bool result = Baseline.IsBaselineLayout(parentNode);

    result.ShouldBeTrue();
  }

  public void IsBaselineLayoutShouldReturnFalseWhenNoBaselineAlignment()
  {
    FlexNode node = new()
    {
      Style =
            {
                FlexDirection = FlexDirection.Row,
                AlignItems = Align.FlexStart
            }
    };

    bool result = Baseline.IsBaselineLayout(node);

    result.ShouldBeFalse();
  }

  #endregion

  #region IsBaselineLayout - Column Direction

  public void IsBaselineLayoutShouldReturnFalseForColumnDirection()
  {
    FlexNode node = new()
    {
      Style =
            {
                FlexDirection = FlexDirection.Column,
                AlignItems = Align.Baseline
            }
    };

    bool result = Baseline.IsBaselineLayout(node);

    result.ShouldBeFalse();
  }

  public void IsBaselineLayoutShouldReturnFalseForColumnReverseDirection()
  {
    FlexNode node = new()
    {
      Style =
            {
                FlexDirection = FlexDirection.ColumnReverse,
                AlignItems = Align.Baseline
            }
    };

    bool result = Baseline.IsBaselineLayout(node);

    result.ShouldBeFalse();
  }

  #endregion

  #region IsBaselineLayout - Absolute Children Ignored

  public void IsBaselineLayoutShouldIgnoreAbsolutePositionedChildren()
  {
    FlexNode parentNode = new()
    {
      Style =
            {
                FlexDirection = FlexDirection.Row,
                AlignItems = Align.FlexStart
            }
    };

    FlexNode absoluteChildNode = new()
    {
      Style =
            {
                AlignSelf = Align.Baseline,
                PositionType = PositionType.Absolute
            }
    };
    parentNode.InsertChild(absoluteChildNode, parentNode.GetChildCount());

    bool result = Baseline.IsBaselineLayout(parentNode);

    result.ShouldBeFalse();
  }

  #endregion

  #region CalculateBaseline - No Children

  public void CalculateBaselineShouldReturnHeightForNodeWithNoChildren()
  {
    FlexNode node = new();
    node.Layout.SetMeasuredDimension(Dimension.Height, 100f);

    float baseline = Baseline.CalculateBaseline(node);

    baseline.ShouldBe(100f);
  }

  #endregion

  #region CalculateBaseline - With Custom Baseline Function

  public void CalculateBaselineShouldUseCustomBaselineFunc()
  {
    FlexNode node = new();
    node.Layout.SetMeasuredDimension(Dimension.Width, 100f);
    node.Layout.SetMeasuredDimension(Dimension.Height, 50f);

    node.BaselineFunc = (_, _, height) => height * 0.8f;

    float baseline = Baseline.CalculateBaseline(node);

    baseline.ShouldBe(40f);
  }

  #endregion

  #region CalculateBaseline - First Child Without Baseline Alignment

  public void CalculateBaselineShouldUseFirstNonAbsoluteChildAsDefault()
  {
    FlexNode parentNode = new();
    parentNode.Layout.SetMeasuredDimension(Dimension.Height, 200f);

    FlexNode childNode = new();
    childNode.Layout.SetMeasuredDimension(Dimension.Height, 50f);
    childNode.SetLayoutPosition(10f, PhysicalEdge.Top);
    parentNode.InsertChild(childNode, parentNode.GetChildCount());

    float baseline = Baseline.CalculateBaseline(parentNode);

    baseline.ShouldBe(60f);
  }

  #endregion

  #region CalculateBaseline - Child With Baseline Alignment

  public void CalculateBaselineShouldPreferChildWithBaselineAlignment()
  {
    FlexNode parentNode = new()
    {
      Style =
            {
                FlexDirection = FlexDirection.Row,
                AlignItems = Align.FlexStart
            }
    };
    parentNode.Layout.SetMeasuredDimension(Dimension.Height, 200f);

    FlexNode child1Node = new();
    child1Node.Layout.SetMeasuredDimension(Dimension.Height, 30f);
    child1Node.SetLayoutPosition(0f, PhysicalEdge.Top);
    parentNode.InsertChild(child1Node, parentNode.GetChildCount());

    FlexNode child2Node = new()
    {
      Style = { AlignSelf = Align.Baseline }
    };
    child2Node.Layout.SetMeasuredDimension(Dimension.Height, 40f);
    child2Node.SetLayoutPosition(20f, PhysicalEdge.Top);
    parentNode.InsertChild(child2Node, parentNode.GetChildCount());

    float baseline = Baseline.CalculateBaseline(parentNode);

    baseline.ShouldBe(60f);
  }

  #endregion

  #region CalculateBaseline - Skips Absolute Children

  public void CalculateBaselineShouldSkipAbsolutePositionedChildren()
  {
    FlexNode parentNode = new();
    parentNode.Layout.SetMeasuredDimension(Dimension.Height, 200f);

    FlexNode absoluteChildNode = new()
    {
      Style = { PositionType = PositionType.Absolute }
    };
    absoluteChildNode.Layout.SetMeasuredDimension(Dimension.Height, 100f);
    absoluteChildNode.SetLayoutPosition(0f, PhysicalEdge.Top);
    parentNode.InsertChild(absoluteChildNode, parentNode.GetChildCount());

    FlexNode relativeChildNode = new()
    {
      Style = { PositionType = PositionType.Relative }
    };
    relativeChildNode.Layout.SetMeasuredDimension(Dimension.Height, 50f);
    relativeChildNode.SetLayoutPosition(10f, PhysicalEdge.Top);
    parentNode.InsertChild(relativeChildNode, parentNode.GetChildCount());

    float baseline = Baseline.CalculateBaseline(parentNode);

    baseline.ShouldBe(60f);
  }

  #endregion

  #region CalculateBaseline - Reference Baseline Child

  public void CalculateBaselineShouldPreferReferenceBaselineChild()
  {
    FlexNode parentNode = new();
    parentNode.Layout.SetMeasuredDimension(Dimension.Height, 200f);

    FlexNode child1Node = new();
    child1Node.Layout.SetMeasuredDimension(Dimension.Height, 30f);
    child1Node.SetLayoutPosition(0f, PhysicalEdge.Top);
    parentNode.InsertChild(child1Node, parentNode.GetChildCount());

    FlexNode child2Node = new();
    child2Node.IsReferenceBaseline = true;
    child2Node.Layout.SetMeasuredDimension(Dimension.Height, 40f);
    child2Node.SetLayoutPosition(25f, PhysicalEdge.Top);
    parentNode.InsertChild(child2Node, parentNode.GetChildCount());

    float baseline = Baseline.CalculateBaseline(parentNode);

    baseline.ShouldBe(65f);
  }

  #endregion

  #region CalculateBaseline - Only First Line Children

  public void CalculateBaselineShouldOnlyConsiderFirstLineChildren()
  {
    FlexNode parentNode = new();
    parentNode.Layout.SetMeasuredDimension(Dimension.Height, 200f);

    FlexNode child1Node = new();
    child1Node.LineIndex = 0;
    child1Node.Layout.SetMeasuredDimension(Dimension.Height, 30f);
    child1Node.SetLayoutPosition(5f, PhysicalEdge.Top);
    parentNode.InsertChild(child1Node, parentNode.GetChildCount());

    FlexNode child2Node = new();
    child2Node.LineIndex = 1;
    child2Node.Layout.SetMeasuredDimension(Dimension.Height, 100f);
    child2Node.SetLayoutPosition(50f, PhysicalEdge.Top);
    parentNode.InsertChild(child2Node, parentNode.GetChildCount());

    float baseline = Baseline.CalculateBaseline(parentNode);

    baseline.ShouldBe(35f);
  }

  #endregion
}
