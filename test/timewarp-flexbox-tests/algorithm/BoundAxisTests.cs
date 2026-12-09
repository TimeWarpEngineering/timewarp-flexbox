#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Tests for BoundAxis utilities
#endregion

namespace TimeWarp.Flexbox.Tests.Algorithm;

using FlexNode = TimeWarp.Flexbox.Node;

public class BoundAxisTests
{
  #region PaddingAndBorderForAxis - Row Direction

  public void PaddingAndBorderForAxisShouldReturnZeroForDefaultNode()
  {
    FlexNode node = new();

    float result = BoundAxis.PaddingAndBorderForAxis(
        node,
        FlexDirection.Row,
        Direction.LTR,
        widthSize: 100f);

    result.ShouldBe(0f);
  }

  public void PaddingAndBorderForAxisShouldIncludePaddingForRowAxis()
  {
    FlexNode node = new();
    node.Style.SetPadding(Edge.Left, StyleLength.Points(10f));
    node.Style.SetPadding(Edge.Right, StyleLength.Points(20f));

    float result = BoundAxis.PaddingAndBorderForAxis(
        node,
        FlexDirection.Row,
        Direction.LTR,
        widthSize: 100f);

    result.ShouldBe(30f);
  }

  public void PaddingAndBorderForAxisShouldIncludeBorderForRowAxis()
  {
    FlexNode node = new();
    node.Style.SetBorder(Edge.Left, StyleLength.Points(5f));
    node.Style.SetBorder(Edge.Right, StyleLength.Points(15f));

    float result = BoundAxis.PaddingAndBorderForAxis(
        node,
        FlexDirection.Row,
        Direction.LTR,
        widthSize: 100f);

    result.ShouldBe(20f);
  }

  public void PaddingAndBorderForAxisShouldIncludeBothPaddingAndBorder()
  {
    FlexNode node = new();
    node.Style.SetPadding(Edge.Left, StyleLength.Points(10f));
    node.Style.SetPadding(Edge.Right, StyleLength.Points(10f));
    node.Style.SetBorder(Edge.Left, StyleLength.Points(5f));
    node.Style.SetBorder(Edge.Right, StyleLength.Points(5f));

    float result = BoundAxis.PaddingAndBorderForAxis(
        node,
        FlexDirection.Row,
        Direction.LTR,
        widthSize: 100f);

    result.ShouldBe(30f);
  }

  #endregion

  #region PaddingAndBorderForAxis - Column Direction

  public void PaddingAndBorderForAxisShouldWorkForColumnAxis()
  {
    FlexNode node = new();
    node.Style.SetPadding(Edge.Top, StyleLength.Points(15f));
    node.Style.SetPadding(Edge.Bottom, StyleLength.Points(25f));

    float result = BoundAxis.PaddingAndBorderForAxis(
        node,
        FlexDirection.Column,
        Direction.LTR,
        widthSize: 100f);

    result.ShouldBe(40f);
  }

  #endregion

  #region PaddingAndBorderForAxis - RTL Direction

  public void PaddingAndBorderForAxisShouldRespectRTLDirection()
  {
    FlexNode node = new();
    node.Style.SetPadding(Edge.Start, StyleLength.Points(10f));
    node.Style.SetPadding(Edge.End, StyleLength.Points(20f));

    float result = BoundAxis.PaddingAndBorderForAxis(
        node,
        FlexDirection.Row,
        Direction.RTL,
        widthSize: 100f);

    result.ShouldBe(30f);
  }

  #endregion

  #region PaddingAndBorderForAxis - Percentage Padding

  public void PaddingAndBorderForAxisShouldResolvePercentagePadding()
  {
    FlexNode node = new();
    node.Style.SetPadding(Edge.Left, StyleLength.Percent(10f));
    node.Style.SetPadding(Edge.Right, StyleLength.Percent(20f));

    float result = BoundAxis.PaddingAndBorderForAxis(
        node,
        FlexDirection.Row,
        Direction.LTR,
        widthSize: 100f);

    result.ShouldBe(30f);
  }

  #endregion

  #region BoundAxisWithinMinAndMax - No Constraints

  public void BoundAxisWithinMinAndMaxShouldReturnValueWhenNoConstraints()
  {
    FlexNode node = new();
    FloatOptional valueFloatOptional = new(50f);

    FloatOptional resultFloatOptional = BoundAxis.BoundAxisWithinMinAndMax(
        node,
        Direction.LTR,
        FlexDirection.Row,
        valueFloatOptional,
        axisSize: 100f,
        widthSize: 100f);

    resultFloatOptional.Unwrap().ShouldBe(50f);
  }

  #endregion

  #region BoundAxisWithinMinAndMax - Max Constraint

  public void BoundAxisWithinMinAndMaxShouldClampToMaxWhenValueExceeds()
  {
    FlexNode node = new();
    node.Style.SetMaxDimension(Dimension.Width, StyleSizeLength.Points(40f));
    FloatOptional valueFloatOptional = new(50f);

    FloatOptional resultFloatOptional = BoundAxis.BoundAxisWithinMinAndMax(
        node,
        Direction.LTR,
        FlexDirection.Row,
        valueFloatOptional,
        axisSize: 100f,
        widthSize: 100f);

    resultFloatOptional.Unwrap().ShouldBe(40f);
  }

  public void BoundAxisWithinMinAndMaxShouldNotClampWhenBelowMax()
  {
    FlexNode node = new();
    node.Style.SetMaxDimension(Dimension.Width, StyleSizeLength.Points(60f));
    FloatOptional valueFloatOptional = new(50f);

    FloatOptional resultFloatOptional = BoundAxis.BoundAxisWithinMinAndMax(
        node,
        Direction.LTR,
        FlexDirection.Row,
        valueFloatOptional,
        axisSize: 100f,
        widthSize: 100f);

    resultFloatOptional.Unwrap().ShouldBe(50f);
  }

  #endregion

  #region BoundAxisWithinMinAndMax - Min Constraint

  public void BoundAxisWithinMinAndMaxShouldClampToMinWhenValueBelowMin()
  {
    FlexNode node = new();
    node.Style.SetMinDimension(Dimension.Width, StyleSizeLength.Points(60f));
    FloatOptional valueFloatOptional = new(50f);

    FloatOptional resultFloatOptional = BoundAxis.BoundAxisWithinMinAndMax(
        node,
        Direction.LTR,
        FlexDirection.Row,
        valueFloatOptional,
        axisSize: 100f,
        widthSize: 100f);

    resultFloatOptional.Unwrap().ShouldBe(60f);
  }

  public void BoundAxisWithinMinAndMaxShouldNotClampWhenAboveMin()
  {
    FlexNode node = new();
    node.Style.SetMinDimension(Dimension.Width, StyleSizeLength.Points(30f));
    FloatOptional valueFloatOptional = new(50f);

    FloatOptional resultFloatOptional = BoundAxis.BoundAxisWithinMinAndMax(
        node,
        Direction.LTR,
        FlexDirection.Row,
        valueFloatOptional,
        axisSize: 100f,
        widthSize: 100f);

    resultFloatOptional.Unwrap().ShouldBe(50f);
  }

  #endregion

  #region BoundAxisWithinMinAndMax - Column Axis

  public void BoundAxisWithinMinAndMaxShouldWorkForColumnAxis()
  {
    FlexNode node = new();
    node.Style.SetMaxDimension(Dimension.Height, StyleSizeLength.Points(80f));
    FloatOptional valueFloatOptional = new(100f);

    FloatOptional resultFloatOptional = BoundAxis.BoundAxisWithinMinAndMax(
        node,
        Direction.LTR,
        FlexDirection.Column,
        valueFloatOptional,
        axisSize: 200f,
        widthSize: 100f);

    resultFloatOptional.Unwrap().ShouldBe(80f);
  }

  #endregion

  #region BoundAxisValue - Basic Usage

  public void BoundAxisValueShouldReturnValueWhenNoConstraints()
  {
    FlexNode node = new();

    float result = BoundAxis.BoundAxisValue(
        node,
        FlexDirection.Row,
        Direction.LTR,
        value: 50f,
        axisSize: 100f,
        widthSize: 100f);

    result.ShouldBe(50f);
  }

  #endregion

  #region BoundAxisValue - Padding Floor

  public void BoundAxisValueShouldNotGoBelowPaddingAndBorder()
  {
    FlexNode node = new();
    node.Style.SetPadding(Edge.Left, StyleLength.Points(20f));
    node.Style.SetPadding(Edge.Right, StyleLength.Points(20f));

    float result = BoundAxis.BoundAxisValue(
        node,
        FlexDirection.Row,
        Direction.LTR,
        value: 10f,
        axisSize: 100f,
        widthSize: 100f);

    result.ShouldBe(40f);
  }

  public void BoundAxisValueShouldAllowValueAbovePaddingAndBorder()
  {
    FlexNode node = new();
    node.Style.SetPadding(Edge.Left, StyleLength.Points(10f));
    node.Style.SetPadding(Edge.Right, StyleLength.Points(10f));

    float result = BoundAxis.BoundAxisValue(
        node,
        FlexDirection.Row,
        Direction.LTR,
        value: 50f,
        axisSize: 100f,
        widthSize: 100f);

    result.ShouldBe(50f);
  }

  #endregion

  #region BoundAxisValue - Combined Min/Max and Padding Floor

  public void BoundAxisValueShouldApplyMinMaxThenPaddingFloor()
  {
    FlexNode node = new();
    node.Style.SetMaxDimension(Dimension.Width, StyleSizeLength.Points(30f));
    node.Style.SetPadding(Edge.Left, StyleLength.Points(20f));
    node.Style.SetPadding(Edge.Right, StyleLength.Points(20f));

    float result = BoundAxis.BoundAxisValue(
        node,
        FlexDirection.Row,
        Direction.LTR,
        value: 100f,
        axisSize: 100f,
        widthSize: 100f);

    result.ShouldBe(40f);
  }

  #endregion
}
