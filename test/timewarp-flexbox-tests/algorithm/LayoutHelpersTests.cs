#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Tests for LayoutHelpers utilities
#endregion

namespace TimeWarp.Flexbox.Tests.Algorithm;

using FlexNode = TimeWarp.Flexbox.Node;

/// <summary>
/// Tests for LayoutHelpers utilities.
/// </summary>
public class LayoutHelpersTests
{
  #region IsFixedSize Tests

  public void IsFixedSizeShouldReturnTrueForStretchFitMode()
  {
    // Act & Assert - StretchFit is always fixed regardless of dimension
    LayoutHelpers.IsFixedSize(100f, SizingMode.StretchFit).ShouldBeTrue();
    LayoutHelpers.IsFixedSize(0f, SizingMode.StretchFit).ShouldBeTrue();
    LayoutHelpers.IsFixedSize(float.NaN, SizingMode.StretchFit).ShouldBeTrue();
  }

  public void IsFixedSizeShouldReturnFalseForMaxContentMode()
  {
    // Act & Assert - MaxContent requires measurement
    LayoutHelpers.IsFixedSize(100f, SizingMode.MaxContent).ShouldBeFalse();
    LayoutHelpers.IsFixedSize(0f, SizingMode.MaxContent).ShouldBeFalse();
    LayoutHelpers.IsFixedSize(float.NaN, SizingMode.MaxContent).ShouldBeFalse();
  }

  public void IsFixedSizeShouldReturnTrueForFitContentWithZeroOrNegativeDimension()
  {
    // Act & Assert - FitContent is fixed when dimension is 0 or negative
    LayoutHelpers.IsFixedSize(0f, SizingMode.FitContent).ShouldBeTrue();
    LayoutHelpers.IsFixedSize(-10f, SizingMode.FitContent).ShouldBeTrue();
  }

  public void IsFixedSizeShouldReturnFalseForFitContentWithPositiveDimension()
  {
    // Act & Assert - FitContent with positive dimension requires measurement
    LayoutHelpers.IsFixedSize(100f, SizingMode.FitContent).ShouldBeFalse();
    LayoutHelpers.IsFixedSize(0.001f, SizingMode.FitContent).ShouldBeFalse();
  }

  public void IsFixedSizeShouldReturnFalseForFitContentWithUndefinedDimension()
  {
    // Act & Assert - FitContent with undefined dimension requires measurement
    LayoutHelpers.IsFixedSize(float.NaN, SizingMode.FitContent).ShouldBeFalse();
  }

  #endregion

  #region ConstrainMaxSizeForMode Tests

  public void ConstrainMaxSizeForModeShouldNotModifyWhenNoMaxSet()
  {
    // Arrange
    FlexNode node = new();
    SizingMode sizingMode = SizingMode.StretchFit;
    float size = 100f;

    // Act
    LayoutHelpers.ConstrainMaxSizeForMode(
        node,
        Direction.LTR,
        FlexDirection.Row,
        ownerAxisSize: 200f,
        ownerWidth: 200f,
        ref sizingMode,
        ref size);

    // Assert - No max set, so values unchanged
    sizingMode.ShouldBe(SizingMode.StretchFit);
    size.ShouldBe(100f);
  }

  public void ConstrainMaxSizeForModeShouldClampSizeToMax()
  {
    // Arrange
    FlexNode node = new();
    node.Style.SetMaxDimension(Dimension.Width, StyleSizeLength.Points(50f));
    SizingMode sizingMode = SizingMode.StretchFit;
    float size = 100f;

    // Act
    LayoutHelpers.ConstrainMaxSizeForMode(
        node,
        Direction.LTR,
        FlexDirection.Row,
        ownerAxisSize: 200f,
        ownerWidth: 200f,
        ref sizingMode,
        ref size);

    // Assert - Size clamped to max (50); StretchFit mode is preserved
    sizingMode.ShouldBe(SizingMode.StretchFit);
    size.ShouldBe(50f);
  }

  public void ConstrainMaxSizeForModeShouldNotClampWhenSizeBelowMax()
  {
    // Arrange
    FlexNode node = new();
    node.Style.SetMaxDimension(Dimension.Width, StyleSizeLength.Points(150f));
    SizingMode sizingMode = SizingMode.StretchFit;
    float size = 100f;

    // Act
    LayoutHelpers.ConstrainMaxSizeForMode(
        node,
        Direction.LTR,
        FlexDirection.Row,
        ownerAxisSize: 200f,
        ownerWidth: 200f,
        ref sizingMode,
        ref size);

    // Assert - Size is below max, so size and mode are unchanged
    sizingMode.ShouldBe(SizingMode.StretchFit);
    size.ShouldBe(100f);
  }

  public void ConstrainMaxSizeForModeShouldConvertMaxContentToFitContent()
  {
    // Arrange
    FlexNode node = new();
    node.Style.SetMaxDimension(Dimension.Width, StyleSizeLength.Points(50f));
    SizingMode sizingMode = SizingMode.MaxContent;
    float size = 100f;

    // Act
    LayoutHelpers.ConstrainMaxSizeForMode(
        node,
        Direction.LTR,
        FlexDirection.Row,
        ownerAxisSize: 200f,
        ownerWidth: 200f,
        ref sizingMode,
        ref size);

    // Assert - MaxContent with a defined max becomes FitContent at the max size
    sizingMode.ShouldBe(SizingMode.FitContent);
    size.ShouldBe(50f);
  }

  public void ConstrainMaxSizeForModeShouldWorkForColumnAxis()
  {
    // Arrange
    FlexNode node = new();
    node.Style.SetMaxDimension(Dimension.Height, StyleSizeLength.Points(50f));
    SizingMode sizingMode = SizingMode.StretchFit;
    float size = 100f;

    // Act
    LayoutHelpers.ConstrainMaxSizeForMode(
        node,
        Direction.LTR,
        FlexDirection.Column,
        ownerAxisSize: 200f,
        ownerWidth: 200f,
        ref sizingMode,
        ref size);

    // Assert - Size clamped to max height; StretchFit mode is preserved
    sizingMode.ShouldBe(SizingMode.StretchFit);
    size.ShouldBe(50f);
  }

  public void ConstrainMaxSizeForModeShouldHandleUndefinedSize()
  {
    // Arrange
    FlexNode node = new();
    node.Style.SetMaxDimension(Dimension.Width, StyleSizeLength.Points(50f));
    SizingMode sizingMode = SizingMode.StretchFit;
    float size = float.NaN;

    // Act
    LayoutHelpers.ConstrainMaxSizeForMode(
        node,
        Direction.LTR,
        FlexDirection.Row,
        ownerAxisSize: 200f,
        ownerWidth: 200f,
        ref sizingMode,
        ref size);

    // Assert - Undefined size, so use max; StretchFit mode is preserved
    sizingMode.ShouldBe(SizingMode.StretchFit);
    size.ShouldBe(50f);
  }

  #endregion

  #region CalculateAvailableInnerDimension Tests

  public void CalculateAvailableInnerDimensionShouldReturnUndefinedForUndefinedInput()
  {
    // Arrange
    FlexNode node = new();

    // Act
    float result = LayoutHelpers.CalculateAvailableInnerDimension(
        node,
        Direction.LTR,
        Dimension.Width,
        availableDim: float.NaN,
        paddingAndBorder: 10f,
        ownerDim: 100f,
        ownerWidth: 100f);

    // Assert
    Comparison.IsUndefined(result).ShouldBeTrue();
  }

  public void CalculateAvailableInnerDimensionShouldSubtractPaddingAndBorder()
  {
    // Arrange
    FlexNode node = new();

    // Act
    float result = LayoutHelpers.CalculateAvailableInnerDimension(
        node,
        Direction.LTR,
        Dimension.Width,
        availableDim: 100f,
        paddingAndBorder: 20f,
        ownerDim: 100f,
        ownerWidth: 100f);

    // Assert - 100 - 20 = 80
    result.ShouldBe(80f);
  }

  public void CalculateAvailableInnerDimensionShouldRespectMinConstraint()
  {
    // Arrange
    FlexNode node = new();
    node.Style.SetMinDimension(Dimension.Width, StyleSizeLength.Points(90f));

    // Act
    float result = LayoutHelpers.CalculateAvailableInnerDimension(
        node,
        Direction.LTR,
        Dimension.Width,
        availableDim: 100f,
        paddingAndBorder: 20f,
        ownerDim: 100f,
        ownerWidth: 100f);

    // Assert - min (90 - 20 = 70) > available inner (80), so use 80
    // Wait, 80 > 70 so available inner (80) is used
    result.ShouldBe(80f);
  }

  public void CalculateAvailableInnerDimensionShouldRespectMinConstraintWhenLarger()
  {
    // Arrange
    FlexNode node = new();
    node.Style.SetMinDimension(Dimension.Width, StyleSizeLength.Points(110f));

    // Act
    float result = LayoutHelpers.CalculateAvailableInnerDimension(
        node,
        Direction.LTR,
        Dimension.Width,
        availableDim: 100f,
        paddingAndBorder: 20f,
        ownerDim: 100f,
        ownerWidth: 100f);

    // Assert - min inner (110 - 20 = 90) > available inner (80), so use 90
    result.ShouldBe(90f);
  }

  public void CalculateAvailableInnerDimensionShouldRespectMaxConstraint()
  {
    // Arrange
    FlexNode node = new();
    node.Style.SetMaxDimension(Dimension.Width, StyleSizeLength.Points(50f));

    // Act
    float result = LayoutHelpers.CalculateAvailableInnerDimension(
        node,
        Direction.LTR,
        Dimension.Width,
        availableDim: 100f,
        paddingAndBorder: 20f,
        ownerDim: 100f,
        ownerWidth: 100f);

    // Assert - max inner (50 - 20 = 30) < available inner (80), so use 30
    result.ShouldBe(30f);
  }

  public void CalculateAvailableInnerDimensionShouldNotGoNegative()
  {
    // Arrange
    FlexNode node = new();

    // Act
    float result = LayoutHelpers.CalculateAvailableInnerDimension(
        node,
        Direction.LTR,
        Dimension.Width,
        availableDim: 10f,
        paddingAndBorder: 50f,
        ownerDim: 100f,
        ownerWidth: 100f);

    // Assert - 10 - 50 = -40, but should be floored at 0
    result.ShouldBe(0f);
  }

  public void CalculateAvailableInnerDimensionShouldWorkForHeightDimension()
  {
    // Arrange
    FlexNode node = new();
    node.Style.SetMaxDimension(Dimension.Height, StyleSizeLength.Points(60f));

    // Act
    float result = LayoutHelpers.CalculateAvailableInnerDimension(
        node,
        Direction.LTR,
        Dimension.Height,
        availableDim: 100f,
        paddingAndBorder: 10f,
        ownerDim: 100f,
        ownerWidth: 100f);

    // Assert - max inner (60 - 10 = 50) < available inner (90), so use 50
    result.ShouldBe(50f);
  }

  #endregion

  #region ZeroOutLayoutRecursively Tests

  public void ZeroOutLayoutRecursivelyShouldZeroDimensions()
  {
    // Arrange
    FlexNode node = new();
    node.SetLayoutDimension(100f, Dimension.Width);
    node.SetLayoutDimension(200f, Dimension.Height);
    node.SetLayoutMeasuredDimension(100f, Dimension.Width);
    node.SetLayoutMeasuredDimension(200f, Dimension.Height);
    node.HasNewLayout = false;

    // Act
    LayoutHelpers.ZeroOutLayoutRecursively(node);

    // Assert - the C++ resets the whole layout (node->getLayout() = {}) and
    // pins the layout dimensions at zero; measured dimensions become undefined
    node.Layout.GetDimension(Dimension.Width).ShouldBe(0f);
    node.Layout.GetDimension(Dimension.Height).ShouldBe(0f);
    Comparison.IsUndefined(node.Layout.GetMeasuredDimension(Dimension.Width)).ShouldBeTrue();
    Comparison.IsUndefined(node.Layout.GetMeasuredDimension(Dimension.Height)).ShouldBeTrue();
    node.HasNewLayout.ShouldBeTrue();
  }

  public void ZeroOutLayoutRecursivelyShouldZeroChildNodes()
  {
    // Arrange
    FlexNode parentNode = new();
    FlexNode childNode = new();
    childNode.SetLayoutDimension(50f, Dimension.Width);
    childNode.SetLayoutDimension(50f, Dimension.Height);
    childNode.HasNewLayout = false;
    parentNode.InsertChild(childNode, 0);
    childNode.Owner = parentNode;

    // Act
    LayoutHelpers.ZeroOutLayoutRecursively(parentNode);

    // Assert - Child is also zeroed
    childNode.Layout.GetDimension(Dimension.Width).ShouldBe(0f);
    childNode.Layout.GetDimension(Dimension.Height).ShouldBe(0f);
    childNode.HasNewLayout.ShouldBeTrue();
  }

  public void ZeroOutLayoutRecursivelyShouldZeroDeeplyNestedNodes()
  {
    // Arrange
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

    // Act
    LayoutHelpers.ZeroOutLayoutRecursively(rootNode);

    // Assert - Grandchild is also zeroed
    grandchildNode.Layout.GetDimension(Dimension.Width).ShouldBe(0f);
    grandchildNode.Layout.GetDimension(Dimension.Height).ShouldBe(0f);
    grandchildNode.HasNewLayout.ShouldBeTrue();
  }

  #endregion

  #region CleanupContentsNodesRecursively Tests

  public void CleanupContentsNodesRecursivelyShouldZeroContentsNodes()
  {
    // Arrange
    FlexNode parentNode = new();
    FlexNode contentsChildNode = new();
    contentsChildNode.Style.Display = Display.Contents;
    contentsChildNode.SetLayoutDimension(100f, Dimension.Width);
    contentsChildNode.SetLayoutDimension(100f, Dimension.Height);
    contentsChildNode.HasNewLayout = false;
    parentNode.InsertChild(contentsChildNode, 0);
    contentsChildNode.Owner = parentNode;

    // Act
    LayoutHelpers.CleanupContentsNodesRecursively(parentNode, didPerformLayout: true);

    // Assert - Contents node is zeroed
    contentsChildNode.Layout.GetDimension(Dimension.Width).ShouldBe(0f);
    contentsChildNode.Layout.GetDimension(Dimension.Height).ShouldBe(0f);
    contentsChildNode.HasNewLayout.ShouldBeTrue();
  }

  public void CleanupContentsNodesRecursivelyShouldNotZeroRegularNodes()
  {
    // Arrange
    FlexNode parentNode = new();
    FlexNode regularChildNode = new();
    regularChildNode.Style.Display = Display.Flex;
    regularChildNode.SetLayoutDimension(100f, Dimension.Width);
    regularChildNode.SetLayoutDimension(100f, Dimension.Height);
    regularChildNode.HasNewLayout = false;
    parentNode.InsertChild(regularChildNode, 0);
    regularChildNode.Owner = parentNode;

    // Act
    LayoutHelpers.CleanupContentsNodesRecursively(parentNode, didPerformLayout: true);

    // Assert - Regular node is NOT zeroed
    regularChildNode.Layout.GetDimension(Dimension.Width).ShouldBe(100f);
    regularChildNode.Layout.GetDimension(Dimension.Height).ShouldBe(100f);
    regularChildNode.HasNewLayout.ShouldBeFalse();
  }

  public void CleanupContentsNodesRecursivelyShouldProcessNestedContentsNodes()
  {
    // Arrange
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

    // Act
    LayoutHelpers.CleanupContentsNodesRecursively(rootNode, didPerformLayout: true);

    // Assert - Both contents nodes are zeroed
    contentsParentNode.Layout.GetDimension(Dimension.Width).ShouldBe(0f);
    contentsChildNode.Layout.GetDimension(Dimension.Width).ShouldBe(0f);
    contentsParentNode.HasNewLayout.ShouldBeTrue();
    contentsChildNode.HasNewLayout.ShouldBeTrue();
  }

  public void CleanupContentsNodesRecursivelyShouldNotWalkIntoRegularChildren()
  {
    // C++ cleanupContentsNodesRecursively only touches display:contents
    // children of the given node; a regular child's contents children are
    // handled when cleanup runs for that child during its own layout pass.
    // Arrange
    FlexNode rootNode = new();
    FlexNode regularChildNode = new();
    FlexNode contentsGrandchildNode = new();

    regularChildNode.Style.Display = Display.Flex;
    contentsGrandchildNode.Style.Display = Display.Contents;

    contentsGrandchildNode.SetLayoutDimension(50f, Dimension.Width);
    contentsGrandchildNode.HasNewLayout = false;

    regularChildNode.InsertChild(contentsGrandchildNode, 0);
    rootNode.InsertChild(regularChildNode, 0);

    // Act
    LayoutHelpers.CleanupContentsNodesRecursively(rootNode, didPerformLayout: true);

    // Assert - the grandchild under a regular (non-contents) child is untouched
    contentsGrandchildNode.Layout.GetDimension(Dimension.Width).ShouldBe(50f);
    contentsGrandchildNode.HasNewLayout.ShouldBeFalse();
  }

  #endregion

  #region Edge Cases

  public void ConstrainMaxSizeForModeShouldHandleNegativeMax()
  {
    // Arrange - Negative max is applied as-is (matches C++ constrainMaxSizeForMode)
    FlexNode node = new();
    node.Style.SetMaxDimension(Dimension.Width, StyleSizeLength.Points(-10f));
    SizingMode sizingMode = SizingMode.StretchFit;
    float size = 100f;

    // Act
    LayoutHelpers.ConstrainMaxSizeForMode(
        node,
        Direction.LTR,
        FlexDirection.Row,
        ownerAxisSize: 200f,
        ownerWidth: 200f,
        ref sizingMode,
        ref size);

    // Assert - Size is clamped to the negative max, mode unchanged
    sizingMode.ShouldBe(SizingMode.StretchFit);
    size.ShouldBe(-10f);
  }

  public void ConstrainMaxSizeForModeShouldThrowForNullNode()
  {
    // Arrange
    SizingMode sizingMode = SizingMode.StretchFit;
    float size = 100f;

    // Act & Assert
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
    // Act & Assert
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
    // Act & Assert
    Should.Throw<ArgumentNullException>(() =>
        LayoutHelpers.ZeroOutLayoutRecursively(null!));
  }

  public void CleanupContentsNodesRecursivelyShouldThrowForNullNode()
  {
    // Act & Assert
    Should.Throw<ArgumentNullException>(() =>
        LayoutHelpers.CleanupContentsNodesRecursively(null!, didPerformLayout: true));
  }

  #endregion
}
