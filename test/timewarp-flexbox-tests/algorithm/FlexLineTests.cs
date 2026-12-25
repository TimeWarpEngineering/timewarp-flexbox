#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Tests for FlexLine and FlexLineRunningLayout
#endregion

namespace TimeWarp.Flexbox.Tests.Algorithm;

using FlexNode = TimeWarp.Flexbox.Node;

public class FlexLineTests
{
  #region FlexLineRunningLayout - Default Values

  public void FlexLineRunningLayoutShouldHaveZeroDefaultValues()
  {
    FlexLineRunningLayout flexLineRunningLayout = new();

    flexLineRunningLayout.TotalFlexGrowFactors.ShouldBe(0f);
    flexLineRunningLayout.TotalFlexShrinkScaledFactors.ShouldBe(0f);
    flexLineRunningLayout.RemainingFreeSpace.ShouldBe(0f);
    flexLineRunningLayout.MainDim.ShouldBe(0f);
    flexLineRunningLayout.CrossDim.ShouldBe(0f);
  }

  #endregion

  #region FlexLine - Default State

  public void FlexLineShouldHaveEmptyItemsInFlowByDefault()
  {
    FlexLine flexLine = new();

    flexLine.ItemsInFlow.Count.ShouldBe(0);
  }

  public void FlexLineShouldHaveZeroSizeConsumedByDefault()
  {
    FlexLine flexLine = new();

    flexLine.SizeConsumed.ShouldBe(0f);
  }

  public void FlexLineShouldHaveZeroAutoMarginsByDefault()
  {
    FlexLine flexLine = new();

    flexLine.NumberOfAutoMargins.ShouldBe(0);
  }

  public void FlexLineShouldHaveDefaultRunningLayout()
  {
    FlexLine flexLine = new();

    flexLine.FlexLineRunningLayout.TotalFlexGrowFactors.ShouldBe(0f);
    flexLine.FlexLineRunningLayout.TotalFlexShrinkScaledFactors.ShouldBe(0f);
    flexLine.FlexLineRunningLayout.RemainingFreeSpace.ShouldBe(0f);
    flexLine.FlexLineRunningLayout.MainDim.ShouldBe(0f);
    flexLine.FlexLineRunningLayout.CrossDim.ShouldBe(0f);
  }

  #endregion

  #region FlexLine - Layout Can Be Modified

  public void FlexLineLayoutCanBeModified()
  {
    FlexLine flexLine = new();

    flexLine.FlexLineRunningLayout = new FlexLineRunningLayout
    {
      TotalFlexGrowFactors = 3.0f,
      RemainingFreeSpace = 50f,
      MainDim = 150f,
      CrossDim = 75f
    };

    flexLine.FlexLineRunningLayout.TotalFlexGrowFactors.ShouldBe(3.0f);
    flexLine.FlexLineRunningLayout.RemainingFreeSpace.ShouldBe(50f);
    flexLine.FlexLineRunningLayout.MainDim.ShouldBe(150f);
    flexLine.FlexLineRunningLayout.CrossDim.ShouldBe(75f);
  }

  #endregion

  public void OversizedPendingChildStartsTheNextLineExactlyOnce()
  {
    FlexNode rootNode = new();
    rootNode.Style.FlexDirection = FlexDirection.Row;
    rootNode.Style.FlexWrap = Wrap.Wrap;
    FlexNode firstNode = new();
    FlexNode secondNode = new();
    rootNode.InsertChild(firstNode, 0);
    rootNode.InsertChild(secondNode, 1);
    firstNode.SetLayoutComputedFlexBasis(new FloatOptional(50f));
    secondNode.SetLayoutComputedFlexBasis(new FloatOptional(120f));
    LayoutableChildren.Enumerator enumerator = rootNode.LayoutLayoutableChildren.GetEnumerator();

    FlexLine firstFlexLine = FlexLine.CalculateFlexLine(
        rootNode, Direction.LTR, 100f, 100f, 100f, 100f, ref enumerator, 0);
    FlexLine secondFlexLine = FlexLine.CalculateFlexLine(
        rootNode, Direction.LTR, 100f, 100f, 100f, 100f, ref enumerator, 1, firstFlexLine.PendingChildNode);

    firstFlexLine.ItemsInFlow.Single().ShouldBeSameAs(firstNode);
    firstFlexLine.PendingChildNode.ShouldBeSameAs(secondNode);
    secondFlexLine.ItemsInFlow.Single().ShouldBeSameAs(secondNode);
    secondFlexLine.PendingChildNode.ShouldBeNull();
    secondFlexLine.SizeConsumed.ShouldBe(120f);
  }
}
