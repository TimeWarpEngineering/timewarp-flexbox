#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Integration tests for the CalculateLayout public API.
#endregion

namespace TimeWarp.Flexbox.Tests.Algorithm;

using FlexNode = TimeWarp.Flexbox.Node;

public class CalculateLayoutTests
{
  #region Basic Layout Tests

  public void CalculateLayoutShouldSetDimensionsOnSimpleNode()
  {
    FlexNode rootNode = new();
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootNode.Layout.GetDimension(Dimension.Width).ShouldBe(100f);
    rootNode.Layout.GetDimension(Dimension.Height).ShouldBe(100f);
    rootNode.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    rootNode.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
  }

  public void CalculateLayoutShouldSetHasNewLayoutFlag()
  {
    FlexNode rootNode = new();
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));
    rootNode.HasNewLayout = false;

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootNode.HasNewLayout.ShouldBeTrue();
  }

  public void CalculateLayoutShouldClearDirtyFlag()
  {
    FlexNode rootNode = new();
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootNode.IsDirty.ShouldBeFalse();
  }

  public void CalculateLayoutShouldHandleUndefinedDimensions()
  {
    FlexNode rootNode = new();

    CalculateLayout.Calculate(rootNode, 200f, 150f, Direction.LTR);

    rootNode.Layout.GetDimension(Dimension.Width).ShouldBe(200f);
    rootNode.Layout.GetDimension(Dimension.Height).ShouldBe(150f);
  }

  #endregion

  #region Child Layout Tests

  public void CalculateLayoutShouldLayoutChildren()
  {
    FlexNode rootNode = new();
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode childNode = new();
    childNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50f));
    childNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(50f));
    rootNode.InsertChild(childNode, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    childNode.Layout.GetDimension(Dimension.Width).ShouldBe(50f);
    childNode.Layout.GetDimension(Dimension.Height).ShouldBe(50f);
    childNode.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    childNode.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
  }

  public void CalculateLayoutShouldLayoutRowChildren()
  {
    FlexNode rootNode = new();
    rootNode.Style.FlexDirection = FlexDirection.Row;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode child1Node = new();
    child1Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(30f));
    child1Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(50f));
    rootNode.InsertChild(child1Node, 0);

    FlexNode child2Node = new();
    child2Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(40f));
    child2Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(50f));
    rootNode.InsertChild(child2Node, 1);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    child1Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    child2Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(30f);
  }

  public void CalculateLayoutShouldLayoutColumnChildren()
  {
    FlexNode rootNode = new();
    rootNode.Style.FlexDirection = FlexDirection.Column;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode child1Node = new();
    child1Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50f));
    child1Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(30f));
    rootNode.InsertChild(child1Node, 0);

    FlexNode child2Node = new();
    child2Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50f));
    child2Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(40f));
    rootNode.InsertChild(child2Node, 1);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    child1Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    child2Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(30f);
  }

  #endregion

  #region Idempotency Tests

  public void CalculateLayoutShouldBeIdempotent()
  {
    FlexNode rootNode = new();
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode childNode = new();
    childNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50f));
    childNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(50f));
    rootNode.InsertChild(childNode, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);
    float firstWidth = rootNode.Layout.GetDimension(Dimension.Width);
    float firstHeight = rootNode.Layout.GetDimension(Dimension.Height);
    float firstChildLeft = childNode.Layout.GetPosition(PhysicalEdge.Left);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootNode.Layout.GetDimension(Dimension.Width).ShouldBe(firstWidth);
    rootNode.Layout.GetDimension(Dimension.Height).ShouldBe(firstHeight);
    childNode.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(firstChildLeft);
  }

  public void ConsecutiveLayoutsWithNoChangesShouldBeFast()
  {
    FlexNode rootNode = new();
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);
    rootNode.HasNewLayout = false;

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootNode.HasNewLayout.ShouldBeTrue();
  }

  #endregion

  #region RTL Direction Tests
  public void CalculateLayoutShouldHandleRTLDirection()
  {
    FlexNode rootNode = new();
    rootNode.Style.FlexDirection = FlexDirection.Row;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode childNode = new();
    childNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(30f));
    childNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(50f));
    rootNode.InsertChild(childNode, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.RTL);

    childNode.Layout.GetPosition(PhysicalEdge.Right).ShouldBe(0f);
    childNode.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(70f);
  }

  #endregion

  #region Flex Grow/Shrink Tests
  public void CalculateLayoutShouldHandleFlexGrow()
  {
    FlexNode rootNode = new();
    rootNode.Style.FlexDirection = FlexDirection.Row;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode child1Node = new();
    child1Node.Style.FlexGrow = new FloatOptional(1f);
    child1Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(50f));
    rootNode.InsertChild(child1Node, 0);

    FlexNode child2Node = new();
    child2Node.Style.FlexGrow = new FloatOptional(1f);
    child2Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(50f));
    rootNode.InsertChild(child2Node, 1);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    child1Node.Layout.GetDimension(Dimension.Width).ShouldBe(50f);
    child2Node.Layout.GetDimension(Dimension.Width).ShouldBe(50f);
  }
  public void CalculateLayoutShouldHandleFlexShrink()
  {
    FlexNode rootNode = new();
    rootNode.Style.FlexDirection = FlexDirection.Row;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode child1Node = new();
    child1Node.Style.FlexShrink = new FloatOptional(1f);
    child1Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(80f));
    child1Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(50f));
    rootNode.InsertChild(child1Node, 0);

    FlexNode child2Node = new();
    child2Node.Style.FlexShrink = new FloatOptional(1f);
    child2Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(80f));
    child2Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(50f));
    rootNode.InsertChild(child2Node, 1);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    child1Node.Layout.GetDimension(Dimension.Width).ShouldBe(50f);
    child2Node.Layout.GetDimension(Dimension.Width).ShouldBe(50f);
  }

  #endregion

  #region Padding and Margin Tests
  public void CalculateLayoutShouldRespectPadding()
  {
    FlexNode rootNode = new();
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));
    rootNode.Style.SetPadding(Edge.All, StyleLength.Points(10f));

    FlexNode childNode = new();
    childNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50f));
    childNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(50f));
    rootNode.InsertChild(childNode, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    childNode.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(10f);
    childNode.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(10f);
  }
  public void CalculateLayoutShouldRespectMargin()
  {
    FlexNode rootNode = new();
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode childNode = new();
    childNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50f));
    childNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(50f));
    childNode.Style.SetMargin(Edge.Left, StyleLength.Points(10f));
    childNode.Style.SetMargin(Edge.Top, StyleLength.Points(5f));
    rootNode.InsertChild(childNode, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    childNode.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(10f);
    childNode.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(5f);
  }

  #endregion

  #region Justify Content Tests
  public void CalculateLayoutShouldHandleJustifyContentCenter()
  {
    FlexNode rootNode = new();
    rootNode.Style.FlexDirection = FlexDirection.Row;
    rootNode.Style.JustifyContent = Justify.Center;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode childNode = new();
    childNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(20f));
    childNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(50f));
    rootNode.InsertChild(childNode, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    childNode.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(40f);
  }
  public void CalculateLayoutShouldHandleJustifyContentSpaceBetween()
  {
    FlexNode rootNode = new();
    rootNode.Style.FlexDirection = FlexDirection.Row;
    rootNode.Style.JustifyContent = Justify.SpaceBetween;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode child1Node = new();
    child1Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(20f));
    child1Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(50f));
    rootNode.InsertChild(child1Node, 0);

    FlexNode child2Node = new();
    child2Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(20f));
    child2Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(50f));
    rootNode.InsertChild(child2Node, 1);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    child1Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    child2Node.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(80f);
  }

  #endregion

  #region Align Items Tests
  public void CalculateLayoutShouldHandleAlignItemsCenter()
  {
    FlexNode rootNode = new();
    rootNode.Style.FlexDirection = FlexDirection.Row;
    rootNode.Style.AlignItems = Align.Center;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode childNode = new();
    childNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50f));
    childNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(20f));
    rootNode.InsertChild(childNode, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    childNode.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(40f);
  }
  public void CalculateLayoutShouldHandleAlignItemsStretch()
  {
    FlexNode rootNode = new();
    rootNode.Style.FlexDirection = FlexDirection.Row;
    rootNode.Style.AlignItems = Align.Stretch;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode childNode = new();
    childNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(50f));
    rootNode.InsertChild(childNode, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    childNode.Layout.GetDimension(Dimension.Height).ShouldBe(100f);
  }

  #endregion

  #region Absolute Positioning Tests
  public void CalculateLayoutShouldHandleAbsolutePositioning()
  {
    FlexNode rootNode = new();
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    FlexNode childNode = new();
    childNode.Style.PositionType = PositionType.Absolute;
    childNode.Style.SetPosition(Edge.Left, StyleLength.Points(10f));
    childNode.Style.SetPosition(Edge.Top, StyleLength.Points(20f));
    childNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(30f));
    childNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(40f));
    rootNode.InsertChild(childNode, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    childNode.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(10f);
    childNode.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(20f);
  }

  #endregion

  #region Wrap Tests
  public void CalculateLayoutShouldHandleFlexWrap()
  {
    FlexNode rootNode = new();
    rootNode.Style.FlexDirection = FlexDirection.Row;
    rootNode.Style.FlexWrap = Wrap.Wrap;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));

    FlexNode child1Node = new();
    child1Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(60f));
    child1Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(30f));
    rootNode.InsertChild(child1Node, 0);

    FlexNode child2Node = new();
    child2Node.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(60f));
    child2Node.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(30f));
    rootNode.InsertChild(child2Node, 1);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    child1Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    child2Node.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(30f);
  }

  #endregion

  #region Pixel Grid Rounding Tests
  public void CalculateLayoutShouldRoundToPixelGrid()
  {
    TimeWarp.Flexbox.Config config = new() { PointScaleFactor = 2f };
    FlexNode rootNode = new(config);
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100.5f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100.5f));

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootNode.Layout.GetDimension(Dimension.Width).ShouldBe(100.5f);
    rootNode.Layout.GetDimension(Dimension.Height).ShouldBe(100.5f);
  }

  #endregion

  #region Generation Counter Tests

  public void ParallelLayoutsOfSeparateTreesShouldMatchSerialLayouts()
  {
    const int TreeCount = 256;
    FlexNode[] serial = [.. Enumerable.Range(0, TreeCount).Select(LayoutTree)];
    FlexNode[] parallel = new FlexNode[TreeCount];
    Parallel.For(0, TreeCount, index => parallel[index] = LayoutTree(index));

    for (int index = 0; index < TreeCount; index++)
    {
      CompareLayout(serial[index], parallel[index]);
      CompareLayout(serial[index].GetChild(0), parallel[index].GetChild(0));
      CompareLayout(serial[index].GetChild(1), parallel[index].GetChild(1));
    }

    parallel.Select(node => node.Layout.GenerationCount).Distinct().Count().ShouldBe(TreeCount);

    static FlexNode LayoutTree(int index)
    {
      FlexNode rootNode = new();
      rootNode.Style.FlexDirection = FlexDirection.Row;
      FlexNode fixedNode = new();
      fixedNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(10 + index % 31));
      FlexNode growingNode = new();
      growingNode.Style.FlexGrow = new FloatOptional(1f);
      rootNode.InsertChild(fixedNode, 0);
      rootNode.InsertChild(growingNode, 1);

      Direction direction = index % 2 == 0 ? Direction.LTR : Direction.RTL;
      CalculateLayout.Calculate(rootNode, 100 + index, 50 + index % 17, direction);
      return rootNode;
    }

    static void CompareLayout(FlexNode expectedNode, FlexNode actualNode)
    {
      actualNode.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(expectedNode.Layout.GetPosition(PhysicalEdge.Left));
      actualNode.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(expectedNode.Layout.GetPosition(PhysicalEdge.Top));
      actualNode.Layout.GetDimension(Dimension.Width).ShouldBe(expectedNode.Layout.GetDimension(Dimension.Width));
      actualNode.Layout.GetDimension(Dimension.Height).ShouldBe(expectedNode.Layout.GetDimension(Dimension.Height));
    }
  }
  public void CalculateLayoutShouldWorkWithMultipleCallsUpdatingGenerationCount()
  {
    FlexNode rootNode = new();
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100f));

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);
    uint gen1 = rootNode.Layout.GenerationCount;
    rootNode.MarkDirtyAndPropagate();
    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);
    uint gen2 = rootNode.Layout.GenerationCount;

    gen2.ShouldBeGreaterThan(gen1);
  }

  #endregion
}
