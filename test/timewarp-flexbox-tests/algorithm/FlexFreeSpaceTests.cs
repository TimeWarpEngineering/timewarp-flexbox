#region Purpose
// Hand-ported from Yoga's YGFlexTest, YGFirstChildMinWidthTest,
// YGFlexShrinkBorderBugTest and YGFlexShrinkAllFrozenTest.
#endregion

namespace TimeWarp.Flexbox.Tests.Algorithm;

using FlexNode = TimeWarp.Flexbox.Node;

public class FlexFreeSpaceTests
{
  private readonly record struct Item(float Basis, float Expected, float Min = 0, float? Max = null,
      float Grow = 0, float Shrink = 1, float Border = 0);

  private static void CheckRow(float width, params Item[] items)
  {
    TimeWarp.Flexbox.Config config = new() { PointScaleFactor = 0 };
    FlexNode rootNode = new(config);
    rootNode.Style.FlexDirection = FlexDirection.Row;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(width));
    foreach (Item item in items)
    {
      FlexNode childNode = new(config);
      childNode.Style.FlexBasis = StyleSizeLength.Points(item.Basis);
      childNode.Style.FlexGrow = new FloatOptional(item.Grow);
      childNode.Style.FlexShrink = new FloatOptional(item.Shrink);
      childNode.Style.SetMinDimension(Dimension.Width, StyleSizeLength.Points(item.Min));
      if (item.Max is float max)
      {
        childNode.Style.SetMaxDimension(Dimension.Width, StyleSizeLength.Points(max));
      }

      childNode.Style.SetBorder(Edge.All, StyleLength.Points(item.Border));
      rootNode.InsertChild(childNode, rootNode.GetChildCount());
    }

    foreach (Direction direction in new[] { Direction.LTR, Direction.RTL })
    {
      CalculateLayout.Calculate(rootNode, float.NaN, 50, direction);
      for (int i = 0; i < items.Length; i++)
      {
        rootNode.GetChild(i).Layout.GetDimension(Dimension.Width).ShouldBe(items[i].Expected, 0.001f);
      }
    }
  }

  public void GrowingColumnsShareFromZeroBasis()
  {
    CheckRow(200, new(0, 100, 50, Grow: 1), new(0, 100, Grow: 1));
    CheckRow(80, new(0, 40, 20, Grow: 1), new(0, 40, 4, Grow: 1));
  }

  public void ShrinkSharesAreIndependentOfChildOrder()
  {
    Item[] items = [new(60, 55, 55), new(40, 22.5f, 22), new(40, 22.5f, 10)];
    CheckRow(100, items);
    Array.Reverse(items);
    CheckRow(100, items);
  }

  public void LargerMinimumInAnyPositionStillAllowsGrowthToMaximum()
  {
    Item smallItem = new(0, 180, 30, 180, 1);
    Item largeItem = smallItem with { Min = 60 };
    CheckRow(540, largeItem, smallItem, smallItem);
    CheckRow(540, smallItem, largeItem, smallItem);
    CheckRow(540, smallItem, smallItem, largeItem);
    CheckRow(540, smallItem, smallItem, smallItem);
  }

  public void GrowFromFlexBaseSize()
  {
    CheckRow(200, new(0, 100, 50, 120, 1), new(0, 100, Grow: 1));
    CheckRow(200, new(0, 150, 150, Grow: 1), new(0, 50, Grow: 1));
    CheckRow(200, new(300, 100, Max: 100, Grow: 1), new(0, 100, Grow: 1));
    CheckRow(200, new(0, 50, 50), new(0, 150, Grow: 1));
  }

  public void ShrinkFromFlexBaseSize()
  {
    CheckRow(200, new(150, 100, Max: 100), new(150, 100));
    CheckRow(200, new(50, 180, 180), new(100, 20));
    CheckRow(200, new(150, 50, Max: 100), new(150, 150, Shrink: 0));
  }

  public void MixedViolationsFreezeOnlyInDirectionOfTotalViolation()
  {
    CheckRow(110, new(0, 90, 60, Grow: 1), new(0, 20, Max: 20, Grow: 1));
    CheckRow(100, new(200, 50, Max: 60), new(100, 50, 50));
    CheckRow(100, new(0, 60, 60, Grow: 1), new(0, 40, Max: 40, Grow: 1));
    CheckRow(100, new(100, 40, Max: 40), new(100, 60, 60));
  }

  public void InitiallyFrozenItemsLeaveTheFactorTotals()
  {
    CheckRow(200, new(150, 50, Max: 50, Grow: 1), new(0, 110, 110, Grow: 1), new(0, 40, Grow: 1));
    CheckRow(200, new(20, 120, 120, Grow: 1), new(100, 30, Max: 30, Grow: 1), new(100, 50, Grow: 1));
  }

  public void FractionalBordersDoNotInflateZeroBasisItems()
  {
    Item item = new(0, 160, 160, Grow: 1, Border: 0.594442f);
    CheckRow(393, item with { Border = 0.594443f }, item, item, item);
  }

  public void AllFrozenShrinkTotalsDoNotAmplifyRoundingErrors()
  {
    Item aItem = new(100.1f, 90, 90);
    Item bItem = new(200.3f, 190, 190);
    Item cItem = new(300.7f, 290, 290);
    CheckRow(350, aItem, bItem, cItem);
    CheckRow(350, aItem, bItem, cItem, new(0.00001f, 0));
    CheckRow(1000, new(10000.1f, 9950.1f, 9950.1f), new(30000.7f, 29950.7f, 29950.7f),
        new(34567.8f, 34517.8f, 34517.8f));
  }

  public void InfiniteFlexBasisDoesNotProduceNaN()
  {
    FlexNode rootNode = new();
    rootNode.Style.FlexDirection = FlexDirection.Row;
    FlexNode firstNode = new();
    firstNode.Style.FlexShrink = new FloatOptional(1);
    rootNode.InsertChild(firstNode, 0);
    FlexNode secondNode = new();
    secondNode.Style.FlexDirection = FlexDirection.Row;
    secondNode.Style.JustifyContent = Justify.SpaceAround;
    secondNode.Style.SetMinDimension(Dimension.Width, StyleSizeLength.Percent(90));
    secondNode.Style.FlexGrow = new FloatOptional(3);
    secondNode.Style.FlexShrink = new FloatOptional(1);
    rootNode.InsertChild(secondNode, 1);
    FlexNode absoluteNode = new();
    absoluteNode.Style.PositionType = PositionType.Absolute;
    secondNode.InsertChild(absoluteNode, 0);
    secondNode.Style.FlexBasis = StyleSizeLength.Points(0);
    secondNode.SetLayoutComputedFlexBasis(new FloatOptional(float.PositiveInfinity));

    CalculateLayout.Calculate(rootNode, 333.3f, 200, Direction.LTR);
    secondNode.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    secondNode.Layout.GetDimension(Dimension.Width).ShouldBe(300f);
  }

  public void SoleShrinkableItemWithAspectRatio()
  {
    foreach (float shrink in new float[] { 0, 1, 2, 3, 6, 9, 11, 12, 19, 22, 999 })
    {
      FlexNode rootNode = new();
      FlexNode rowNode = new();
      rowNode.Style.FlexDirection = FlexDirection.Row;
      rootNode.InsertChild(rowNode, 0);
      FlexNode boxNode = new();
      boxNode.Style.AspectRatio = new FloatOptional(22f / 24);
      boxNode.Style.FlexShrink = new FloatOptional(shrink);
      rowNode.InsertChild(boxNode, 0);
      FlexNode siblingNode = new();
      siblingNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(600));
      siblingNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(23));
      rowNode.InsertChild(siblingNode, 1);
      CalculateLayout.Calculate(rootNode, 350, 350, Direction.LTR);
      boxNode.Layout.GetDimension(Dimension.Width).ShouldBe(shrink == 0 ? 21f : 0f);
      boxNode.Layout.GetDimension(Dimension.Height).ShouldBe(shrink == 0 ? 23f : 0f);
      siblingNode.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(shrink == 0 ? 21f : 0f);
    }
  }

  public void MeasuredItemsFreezeAtLowerBound()
  {
    TimeWarp.Flexbox.Config config = new() { UseWebDefaults = true, PointScaleFactor = 100 };
    FlexNode rootNode = new(config);
    rootNode.Style.FlexDirection = FlexDirection.Column;
    foreach (float height in new[] { 10.01f, 10.01f, 12.01f })
    {
      FlexNode childNode = new(config);
      childNode.SetMeasureFunc((_, _, _, _, _) => new YGSize(1, height));
      rootNode.InsertChild(childNode, rootNode.GetChildCount());
    }

    rootNode.GetChild(0).Style.SetMargin(Edge.Bottom, StyleLength.Points(100));
    CalculateLayout.Calculate(rootNode, float.NaN, 99, Direction.LTR);
    foreach (FlexNode childNode in rootNode.Children)
    {
      childNode.Layout.GetDimension(Dimension.Height).ShouldBe(0f);
      childNode.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(childNode == rootNode.GetChild(0) ? 0f : 100f);
    }
  }
}
