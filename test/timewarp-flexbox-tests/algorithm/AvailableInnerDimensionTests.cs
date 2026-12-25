#region Purpose
// Tests for the space available to children after applying size constraints.
#endregion

namespace TimeWarp.Flexbox.Tests.Algorithm;

using FlexNode = TimeWarp.Flexbox.Node;

public class AvailableInnerDimensionTests
{
  public void CalculateAvailableInnerDimensionShouldReturnUndefinedForUndefinedInput()
  {
    FlexNode node = new();

    float result = LayoutHelpers.CalculateAvailableInnerDimension(
        node,
        Direction.LTR,
        Dimension.Width,
        availableDim: float.NaN,
        paddingAndBorder: 10f,
        ownerDim: 100f,
        ownerWidth: 100f);

    Comparison.IsUndefined(result).ShouldBeTrue();
  }

  public void CalculateAvailableInnerDimensionShouldSubtractPaddingAndBorder()
  {
    FlexNode node = new();

    float result = LayoutHelpers.CalculateAvailableInnerDimension(
        node,
        Direction.LTR,
        Dimension.Width,
        availableDim: 100f,
        paddingAndBorder: 20f,
        ownerDim: 100f,
        ownerWidth: 100f);

    result.ShouldBe(80f);
  }

  public void CalculateAvailableInnerDimensionShouldRespectMinConstraint()
  {
    FlexNode node = new();
    node.Style.SetMinDimension(Dimension.Width, StyleSizeLength.Points(90f));

    float result = LayoutHelpers.CalculateAvailableInnerDimension(
        node,
        Direction.LTR,
        Dimension.Width,
        availableDim: 100f,
        paddingAndBorder: 20f,
        ownerDim: 100f,
        ownerWidth: 100f);

    result.ShouldBe(80f);
  }

  public void CalculateAvailableInnerDimensionShouldRespectMinConstraintWhenLarger()
  {
    FlexNode node = new();
    node.Style.SetMinDimension(Dimension.Width, StyleSizeLength.Points(110f));

    float result = LayoutHelpers.CalculateAvailableInnerDimension(
        node,
        Direction.LTR,
        Dimension.Width,
        availableDim: 100f,
        paddingAndBorder: 20f,
        ownerDim: 100f,
        ownerWidth: 100f);

    result.ShouldBe(90f);
  }

  public void CalculateAvailableInnerDimensionShouldRespectMaxConstraint()
  {
    FlexNode node = new();
    node.Style.SetMaxDimension(Dimension.Width, StyleSizeLength.Points(50f));

    float result = LayoutHelpers.CalculateAvailableInnerDimension(
        node,
        Direction.LTR,
        Dimension.Width,
        availableDim: 100f,
        paddingAndBorder: 20f,
        ownerDim: 100f,
        ownerWidth: 100f);

    result.ShouldBe(30f);
  }

  public void CalculateAvailableInnerDimensionShouldPreferMinimumWhenItExceedsMaximum()
  {
    FlexNode node = new();
    node.Style.SetMinDimension(Dimension.Width, StyleSizeLength.Points(100f));
    node.Style.SetMaxDimension(Dimension.Width, StyleSizeLength.Points(50f));

    float result = LayoutHelpers.CalculateAvailableInnerDimension(
        node,
        Direction.LTR,
        Dimension.Width,
        availableDim: 40f,
        paddingAndBorder: 10f,
        ownerDim: 100f,
        ownerWidth: 100f);

    result.ShouldBe(90f);
  }

  public void CalculateAvailableInnerDimensionShouldNotGoNegative()
  {
    FlexNode node = new();

    float result = LayoutHelpers.CalculateAvailableInnerDimension(
        node,
        Direction.LTR,
        Dimension.Width,
        availableDim: 10f,
        paddingAndBorder: 50f,
        ownerDim: 100f,
        ownerWidth: 100f);

    result.ShouldBe(0f);
  }

  public void CalculateAvailableInnerDimensionShouldWorkForHeightDimension()
  {
    FlexNode node = new();
    node.Style.SetMaxDimension(Dimension.Height, StyleSizeLength.Points(60f));

    float result = LayoutHelpers.CalculateAvailableInnerDimension(
        node,
        Direction.LTR,
        Dimension.Height,
        availableDim: 100f,
        paddingAndBorder: 10f,
        ownerDim: 100f,
        ownerWidth: 100f);

    result.ShouldBe(50f);
  }
}
