#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Tests for TrailingPosition utilities
#endregion

namespace TimeWarp.Flexbox.Tests.Algorithm;

using FlexNode = TimeWarp.Flexbox.Node;

public class TrailingPositionTests
{
  #region GetPositionOfOppositeEdge - Row Axis

  public void GetPositionOfOppositeEdgeShouldCalculateCorrectlyForRowAxis()
  {
    FlexNode parentNode = new();
    parentNode.Layout.SetMeasuredDimension(Dimension.Width, 200f);

    FlexNode childNode = new();
    childNode.Layout.SetMeasuredDimension(Dimension.Width, 50f);

    float startPosition = 20f;

    float oppositePosition = TrailingPosition.GetPositionOfOppositeEdge(
        startPosition,
        FlexDirection.Row,
        parentNode,
        childNode);

    oppositePosition.ShouldBe(130f);
  }

  public void GetPositionOfOppositeEdgeShouldCalculateCorrectlyForRowReverseAxis()
  {
    FlexNode parentNode = new();
    parentNode.Layout.SetMeasuredDimension(Dimension.Width, 300f);

    FlexNode childNode = new();
    childNode.Layout.SetMeasuredDimension(Dimension.Width, 100f);

    float startPosition = 50f;

    float oppositePosition = TrailingPosition.GetPositionOfOppositeEdge(
        startPosition,
        FlexDirection.RowReverse,
        parentNode,
        childNode);

    oppositePosition.ShouldBe(150f);
  }

  #endregion

  #region GetPositionOfOppositeEdge - Column Axis

  public void GetPositionOfOppositeEdgeShouldCalculateCorrectlyForColumnAxis()
  {
    FlexNode parentNode = new();
    parentNode.Layout.SetMeasuredDimension(Dimension.Height, 400f);

    FlexNode childNode = new();
    childNode.Layout.SetMeasuredDimension(Dimension.Height, 80f);

    float startPosition = 30f;

    float oppositePosition = TrailingPosition.GetPositionOfOppositeEdge(
        startPosition,
        FlexDirection.Column,
        parentNode,
        childNode);

    oppositePosition.ShouldBe(290f);
  }

  public void GetPositionOfOppositeEdgeShouldCalculateCorrectlyForColumnReverseAxis()
  {
    FlexNode parentNode = new();
    parentNode.Layout.SetMeasuredDimension(Dimension.Height, 500f);

    FlexNode childNode = new();
    childNode.Layout.SetMeasuredDimension(Dimension.Height, 150f);

    float startPosition = 100f;

    float oppositePosition = TrailingPosition.GetPositionOfOppositeEdge(
        startPosition,
        FlexDirection.ColumnReverse,
        parentNode,
        childNode);

    oppositePosition.ShouldBe(250f);
  }

  #endregion

  #region GetPositionOfOppositeEdge - Edge Cases

  public void GetPositionOfOppositeEdgeWithZeroStartPositionShouldWork()
  {
    FlexNode parentNode = new();
    parentNode.Layout.SetMeasuredDimension(Dimension.Width, 100f);

    FlexNode childNode = new();
    childNode.Layout.SetMeasuredDimension(Dimension.Width, 40f);

    float oppositePosition = TrailingPosition.GetPositionOfOppositeEdge(
        0f,
        FlexDirection.Row,
        parentNode,
        childNode);

    oppositePosition.ShouldBe(60f);
  }

  public void GetPositionOfOppositeEdgeWithChildFillingShouldReturnZero()
  {
    FlexNode parentNode = new();
    parentNode.Layout.SetMeasuredDimension(Dimension.Width, 100f);

    FlexNode childNode = new();
    childNode.Layout.SetMeasuredDimension(Dimension.Width, 100f);

    float oppositePosition = TrailingPosition.GetPositionOfOppositeEdge(
        0f,
        FlexDirection.Row,
        parentNode,
        childNode);

    oppositePosition.ShouldBe(0f);
  }

  #endregion

  #region SetChildTrailingPosition - Row Axis

  public void SetChildTrailingPositionShouldSetRightEdgeForRowAxis()
  {
    FlexNode parentNode = new();
    parentNode.Layout.SetMeasuredDimension(Dimension.Width, 200f);

    FlexNode childNode = new();
    childNode.Layout.SetMeasuredDimension(Dimension.Width, 50f);
    childNode.SetLayoutPosition(20f, PhysicalEdge.Left);

    TrailingPosition.SetChildTrailingPosition(parentNode, childNode, FlexDirection.Row);

    childNode.Layout.GetPosition(PhysicalEdge.Right).ShouldBe(130f);
  }

  public void SetChildTrailingPositionShouldSetLeftEdgeForRowReverseAxis()
  {
    FlexNode parentNode = new();
    parentNode.Layout.SetMeasuredDimension(Dimension.Width, 200f);

    FlexNode childNode = new();
    childNode.Layout.SetMeasuredDimension(Dimension.Width, 50f);
    childNode.SetLayoutPosition(30f, PhysicalEdge.Right);

    TrailingPosition.SetChildTrailingPosition(parentNode, childNode, FlexDirection.RowReverse);

    childNode.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(120f);
  }

  #endregion

  #region SetChildTrailingPosition - Column Axis

  public void SetChildTrailingPositionShouldSetBottomEdgeForColumnAxis()
  {
    FlexNode parentNode = new();
    parentNode.Layout.SetMeasuredDimension(Dimension.Height, 300f);

    FlexNode childNode = new();
    childNode.Layout.SetMeasuredDimension(Dimension.Height, 60f);
    childNode.SetLayoutPosition(40f, PhysicalEdge.Top);

    TrailingPosition.SetChildTrailingPosition(parentNode, childNode, FlexDirection.Column);

    childNode.Layout.GetPosition(PhysicalEdge.Bottom).ShouldBe(200f);
  }

  public void SetChildTrailingPositionShouldSetTopEdgeForColumnReverseAxis()
  {
    FlexNode parentNode = new();
    parentNode.Layout.SetMeasuredDimension(Dimension.Height, 300f);

    FlexNode childNode = new();
    childNode.Layout.SetMeasuredDimension(Dimension.Height, 60f);
    childNode.SetLayoutPosition(50f, PhysicalEdge.Bottom);

    TrailingPosition.SetChildTrailingPosition(parentNode, childNode, FlexDirection.ColumnReverse);

    childNode.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(190f);
  }

  #endregion

  #region NeedsTrailingPosition - Reversed Axes

  public void NeedsTrailingPositionShouldReturnTrueForRowReverse()
  {
    bool result = TrailingPosition.NeedsTrailingPosition(FlexDirection.RowReverse);

    result.ShouldBeTrue();
  }

  public void NeedsTrailingPositionShouldReturnTrueForColumnReverse()
  {
    bool result = TrailingPosition.NeedsTrailingPosition(FlexDirection.ColumnReverse);

    result.ShouldBeTrue();
  }

  #endregion

  #region NeedsTrailingPosition - Non-Reversed Axes

  public void NeedsTrailingPositionShouldReturnFalseForRow()
  {
    bool result = TrailingPosition.NeedsTrailingPosition(FlexDirection.Row);

    result.ShouldBeFalse();
  }

  public void NeedsTrailingPositionShouldReturnFalseForColumn()
  {
    bool result = TrailingPosition.NeedsTrailingPosition(FlexDirection.Column);

    result.ShouldBeFalse();
  }

  #endregion
}
