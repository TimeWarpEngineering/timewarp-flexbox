#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Tests for LayoutHelpers utilities
#endregion

#region Design
// C++ cleanupContentsNodesRecursively only touches display:contents children of the given node; a regular child's contents children are handled when cleanup runs for that child during its own layout pass.
#endregion

namespace TimeWarp.Flexbox.Tests.Algorithm;

using FlexNode = TimeWarp.Flexbox.Node;

public class LayoutHelpersTests
{
  #region IsFixedSize Tests

  public void IsFixedSizeShouldReturnTrueForStretchFitMode()
  {
    LayoutHelpers.IsFixedSize(100f, SizingMode.StretchFit).ShouldBeTrue();
    LayoutHelpers.IsFixedSize(0f, SizingMode.StretchFit).ShouldBeTrue();
    LayoutHelpers.IsFixedSize(float.NaN, SizingMode.StretchFit).ShouldBeTrue();
  }

  public void IsFixedSizeShouldReturnFalseForMaxContentMode()
  {
    LayoutHelpers.IsFixedSize(100f, SizingMode.MaxContent).ShouldBeFalse();
    LayoutHelpers.IsFixedSize(0f, SizingMode.MaxContent).ShouldBeFalse();
    LayoutHelpers.IsFixedSize(float.NaN, SizingMode.MaxContent).ShouldBeFalse();
  }

  public void IsFixedSizeShouldReturnTrueForFitContentWithZeroOrNegativeDimension()
  {
    LayoutHelpers.IsFixedSize(0f, SizingMode.FitContent).ShouldBeTrue();
    LayoutHelpers.IsFixedSize(-10f, SizingMode.FitContent).ShouldBeTrue();
  }

  public void IsFixedSizeShouldReturnFalseForFitContentWithPositiveDimension()
  {
    LayoutHelpers.IsFixedSize(100f, SizingMode.FitContent).ShouldBeFalse();
    LayoutHelpers.IsFixedSize(0.001f, SizingMode.FitContent).ShouldBeFalse();
  }

  public void IsFixedSizeShouldReturnFalseForFitContentWithUndefinedDimension()
  {
    LayoutHelpers.IsFixedSize(float.NaN, SizingMode.FitContent).ShouldBeFalse();
  }

  #endregion

  #region ConstrainMaxSizeForMode Tests

  public void ConstrainMaxSizeForModeShouldNotModifyWhenNoMaxSet()
  {
    FlexNode node = new();
    SizingMode sizingMode = SizingMode.StretchFit;
    float size = 100f;

    LayoutHelpers.ConstrainMaxSizeForMode(
        node,
        Direction.LTR,
        FlexDirection.Row,
        ownerAxisSize: 200f,
        ownerWidth: 200f,
        ref sizingMode,
        ref size);

    sizingMode.ShouldBe(SizingMode.StretchFit);
    size.ShouldBe(100f);
  }

  public void ConstrainMaxSizeForModeShouldClampSizeToMax()
  {
    FlexNode node = new();
    node.Style.SetMaxDimension(Dimension.Width, StyleSizeLength.Points(50f));
    SizingMode sizingMode = SizingMode.StretchFit;
    float size = 100f;

    LayoutHelpers.ConstrainMaxSizeForMode(
        node,
        Direction.LTR,
        FlexDirection.Row,
        ownerAxisSize: 200f,
        ownerWidth: 200f,
        ref sizingMode,
        ref size);

    sizingMode.ShouldBe(SizingMode.StretchFit);
    size.ShouldBe(50f);
  }

  public void ConstrainMaxSizeForModeShouldNotClampWhenSizeBelowMax()
  {
    FlexNode node = new();
    node.Style.SetMaxDimension(Dimension.Width, StyleSizeLength.Points(150f));
    SizingMode sizingMode = SizingMode.StretchFit;
    float size = 100f;

    LayoutHelpers.ConstrainMaxSizeForMode(
        node,
        Direction.LTR,
        FlexDirection.Row,
        ownerAxisSize: 200f,
        ownerWidth: 200f,
        ref sizingMode,
        ref size);

    sizingMode.ShouldBe(SizingMode.StretchFit);
    size.ShouldBe(100f);
  }

  public void ConstrainMaxSizeForModeShouldConvertMaxContentToFitContent()
  {
    FlexNode node = new();
    node.Style.SetMaxDimension(Dimension.Width, StyleSizeLength.Points(50f));
    SizingMode sizingMode = SizingMode.MaxContent;
    float size = 100f;

    LayoutHelpers.ConstrainMaxSizeForMode(
        node,
        Direction.LTR,
        FlexDirection.Row,
        ownerAxisSize: 200f,
        ownerWidth: 200f,
        ref sizingMode,
        ref size);

    sizingMode.ShouldBe(SizingMode.FitContent);
    size.ShouldBe(50f);
  }

  public void ConstrainMaxSizeForModeShouldWorkForColumnAxis()
  {
    FlexNode node = new();
    node.Style.SetMaxDimension(Dimension.Height, StyleSizeLength.Points(50f));
    SizingMode sizingMode = SizingMode.StretchFit;
    float size = 100f;

    LayoutHelpers.ConstrainMaxSizeForMode(
        node,
        Direction.LTR,
        FlexDirection.Column,
        ownerAxisSize: 200f,
        ownerWidth: 200f,
        ref sizingMode,
        ref size);

    sizingMode.ShouldBe(SizingMode.StretchFit);
    size.ShouldBe(50f);
  }

  public void ConstrainMaxSizeForModeShouldHandleUndefinedSize()
  {
    FlexNode node = new();
    node.Style.SetMaxDimension(Dimension.Width, StyleSizeLength.Points(50f));
    SizingMode sizingMode = SizingMode.StretchFit;
    float size = float.NaN;

    LayoutHelpers.ConstrainMaxSizeForMode(
        node,
        Direction.LTR,
        FlexDirection.Row,
        ownerAxisSize: 200f,
        ownerWidth: 200f,
        ref sizingMode,
        ref size);

    sizingMode.ShouldBe(SizingMode.StretchFit);
    size.ShouldBe(50f);
  }

  #endregion

  #region CalculateAvailableInnerDimension Tests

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

  #endregion

  #region ZeroOutLayoutRecursively Tests

  public void ZeroOutLayoutRecursivelyShouldZeroDimensions()
  {
    FlexNode node = new();
    node.SetLayoutDimension(100f, Dimension.Width);
    node.SetLayoutDimension(200f, Dimension.Height);
    node.SetLayoutMeasuredDimension(100f, Dimension.Width);
    node.SetLayoutMeasuredDimension(200f, Dimension.Height);
    node.HasNewLayout = false;

    LayoutHelpers.ZeroOutLayoutRecursively(node);

    node.Layout.GetDimension(Dimension.Width).ShouldBe(0f);
    node.Layout.GetDimension(Dimension.Height).ShouldBe(0f);
    Comparison.IsUndefined(node.Layout.GetMeasuredDimension(Dimension.Width)).ShouldBeTrue();
    Comparison.IsUndefined(node.Layout.GetMeasuredDimension(Dimension.Height)).ShouldBeTrue();
    node.HasNewLayout.ShouldBeTrue();
  }

  public void ZeroOutLayoutRecursivelyShouldZeroChildNodes()
  {
    FlexNode parentNode = new();
    FlexNode childNode = new();
    childNode.SetLayoutDimension(50f, Dimension.Width);
    childNode.SetLayoutDimension(50f, Dimension.Height);
    childNode.HasNewLayout = false;
    parentNode.InsertChild(childNode, 0);
    childNode.Owner = parentNode;

    LayoutHelpers.ZeroOutLayoutRecursively(parentNode);

    childNode.Layout.GetDimension(Dimension.Width).ShouldBe(0f);
    childNode.Layout.GetDimension(Dimension.Height).ShouldBe(0f);
    childNode.HasNewLayout.ShouldBeTrue();
  }

  public void ZeroOutLayoutRecursivelyShouldZeroDeeplyNestedNodes()
  {
    FlexNode rootNode = new();
    FlexNode childNode = new();
    FlexNode grandchildNode = new();

    grandchildNode.SetLayoutDimension(25f, Dimension.Width);
    grandchildNode.SetLayoutDimension(25f, Dimension.Height);
    grandchildNode.HasNewLayout = false;

    childNode.InsertChild(grandchildNode, 0);
    grandchildNode.Owner = childNode;
    rootNode.InsertChild(childNode, 0);
    childNode.Owner = rootNode;

    LayoutHelpers.ZeroOutLayoutRecursively(rootNode);

    grandchildNode.Layout.GetDimension(Dimension.Width).ShouldBe(0f);
    grandchildNode.Layout.GetDimension(Dimension.Height).ShouldBe(0f);
    grandchildNode.HasNewLayout.ShouldBeTrue();
  }

  #endregion

  #region CleanupContentsNodesRecursively Tests

  public void CleanupContentsNodesRecursivelyShouldZeroContentsNodes()
  {
    FlexNode parentNode = new();
    FlexNode contentsChildNode = new();
    contentsChildNode.Style.Display = Display.Contents;
    contentsChildNode.SetLayoutDimension(100f, Dimension.Width);
    contentsChildNode.SetLayoutDimension(100f, Dimension.Height);
    contentsChildNode.HasNewLayout = false;
    parentNode.InsertChild(contentsChildNode, 0);
    contentsChildNode.Owner = parentNode;

    LayoutHelpers.CleanupContentsNodesRecursively(parentNode, didPerformLayout: true);

    contentsChildNode.Layout.GetDimension(Dimension.Width).ShouldBe(0f);
    contentsChildNode.Layout.GetDimension(Dimension.Height).ShouldBe(0f);
    contentsChildNode.HasNewLayout.ShouldBeTrue();
  }

  public void CleanupContentsNodesRecursivelyShouldNotZeroRegularNodes()
  {
    FlexNode parentNode = new();
    FlexNode regularChildNode = new();
    regularChildNode.Style.Display = Display.Flex;
    regularChildNode.SetLayoutDimension(100f, Dimension.Width);
    regularChildNode.SetLayoutDimension(100f, Dimension.Height);
    regularChildNode.HasNewLayout = false;
    parentNode.InsertChild(regularChildNode, 0);
    regularChildNode.Owner = parentNode;

    LayoutHelpers.CleanupContentsNodesRecursively(parentNode, didPerformLayout: true);

    regularChildNode.Layout.GetDimension(Dimension.Width).ShouldBe(100f);
    regularChildNode.Layout.GetDimension(Dimension.Height).ShouldBe(100f);
    regularChildNode.HasNewLayout.ShouldBeFalse();
  }

  public void CleanupContentsNodesRecursivelyShouldProcessNestedContentsNodes()
  {
    FlexNode rootNode = new();
    FlexNode contentsParentNode = new();
    FlexNode contentsChildNode = new();

    contentsParentNode.Style.Display = Display.Contents;
    contentsChildNode.Style.Display = Display.Contents;

    contentsParentNode.SetLayoutDimension(100f, Dimension.Width);
    contentsChildNode.SetLayoutDimension(50f, Dimension.Width);

    contentsChildNode.HasNewLayout = false;
    contentsParentNode.HasNewLayout = false;

    contentsParentNode.InsertChild(contentsChildNode, 0);
    contentsChildNode.Owner = contentsParentNode;
    rootNode.InsertChild(contentsParentNode, 0);
    contentsParentNode.Owner = rootNode;

    LayoutHelpers.CleanupContentsNodesRecursively(rootNode, didPerformLayout: true);

    contentsParentNode.Layout.GetDimension(Dimension.Width).ShouldBe(0f);
    contentsChildNode.Layout.GetDimension(Dimension.Width).ShouldBe(0f);
    contentsParentNode.HasNewLayout.ShouldBeTrue();
    contentsChildNode.HasNewLayout.ShouldBeTrue();
  }

  public void CleanupContentsNodesRecursivelyShouldNotWalkIntoRegularChildren()
  {
    FlexNode rootNode = new();
    FlexNode regularChildNode = new();
    FlexNode contentsGrandchildNode = new();

    regularChildNode.Style.Display = Display.Flex;
    contentsGrandchildNode.Style.Display = Display.Contents;

    contentsGrandchildNode.SetLayoutDimension(50f, Dimension.Width);
    contentsGrandchildNode.HasNewLayout = false;

    regularChildNode.InsertChild(contentsGrandchildNode, 0);
    rootNode.InsertChild(regularChildNode, 0);

    LayoutHelpers.CleanupContentsNodesRecursively(rootNode, didPerformLayout: true);

    contentsGrandchildNode.Layout.GetDimension(Dimension.Width).ShouldBe(50f);
    contentsGrandchildNode.HasNewLayout.ShouldBeFalse();
  }

  #endregion

  #region Edge Cases

  public void ConstrainMaxSizeForModeShouldHandleNegativeMax()
  {
    FlexNode node = new();
    node.Style.SetMaxDimension(Dimension.Width, StyleSizeLength.Points(-10f));
    SizingMode sizingMode = SizingMode.StretchFit;
    float size = 100f;

    LayoutHelpers.ConstrainMaxSizeForMode(
        node,
        Direction.LTR,
        FlexDirection.Row,
        ownerAxisSize: 200f,
        ownerWidth: 200f,
        ref sizingMode,
        ref size);

    sizingMode.ShouldBe(SizingMode.StretchFit);
    size.ShouldBe(-10f);
  }

  public void ConstrainMaxSizeForModeShouldThrowForNullNode()
  {
    SizingMode sizingMode = SizingMode.StretchFit;
    float size = 100f;

    Should.Throw<ArgumentNullException>(() =>
        LayoutHelpers.ConstrainMaxSizeForMode(
            null!,
            Direction.LTR,
            FlexDirection.Row,
            ownerAxisSize: 200f,
            ownerWidth: 200f,
            ref sizingMode,
            ref size));
  }

  public void CalculateAvailableInnerDimensionShouldThrowForNullNode()
  {
    Should.Throw<ArgumentNullException>(() =>
        LayoutHelpers.CalculateAvailableInnerDimension(
            null!,
            Direction.LTR,
            Dimension.Width,
            availableDim: 100f,
            paddingAndBorder: 10f,
            ownerDim: 100f,
            ownerWidth: 100f));
  }

  public void ZeroOutLayoutRecursivelyShouldThrowForNullNode()
  {
    Should.Throw<ArgumentNullException>(() =>
        LayoutHelpers.ZeroOutLayoutRecursively(null!));
  }

  public void CleanupContentsNodesRecursivelyShouldThrowForNullNode()
  {
    Should.Throw<ArgumentNullException>(() =>
        LayoutHelpers.CleanupContentsNodesRecursively(null!, didPerformLayout: true));
  }

  #endregion
}
