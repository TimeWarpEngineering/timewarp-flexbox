#region Purpose
// Keep the examples and expected layouts in skills/flexbox/SKILL.md reproducible.
#endregion

namespace TimeWarp.Flexbox.Tests.Examples;

using Node = TimeWarp.Flexbox.Node;
using Config = TimeWarp.Flexbox.Config;

public class SkillExampleTests
{
  public void GrowSharesAvailableWidth()
  {
    Node rootNode = new();
    rootNode.Style.FlexDirection = FlexDirection.Row;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(300));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(200));

    Node leftNode = new();
    leftNode.Style.FlexGrow = 1;
    rootNode.InsertChild(leftNode, 0);

    Node rightNode = new();
    rightNode.Style.FlexGrow = 2;
    rootNode.InsertChild(rightNode, 1);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    leftNode.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    leftNode.Layout.GetDimension(Dimension.Width).ShouldBe(100f);
    rightNode.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(100f);
    rightNode.Layout.GetDimension(Dimension.Width).ShouldBe(200f);
  }

  public void WebDefaultsApplyToFlexProperties()
  {
    Config config = new() { UseWebDefaults = true };
    Node rootNode = new(config);
    Node childNode = new(config);
    rootNode.InsertChild(childNode, 0);
    rootNode.Style.FlexDirection.ShouldBe(FlexDirection.Row);
    rootNode.Style.AlignContent.ShouldBe(Align.Stretch);
    childNode.ResolveFlexShrink().ShouldBe(1f);
    childNode.Style.PositionType.ShouldBe(PositionType.Relative);
    childNode.Style.BoxSizing.ShouldBe(BoxSizing.BorderBox);
  }

  public void ShellPositionsAreParentRelative()
  {
    Node shellNode = new();
    shellNode.Style.FlexDirection = FlexDirection.Row;
    shellNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(420));
    shellNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(200));
    shellNode.Style.SetPadding(Edge.All, StyleLength.Points(8));
    shellNode.Style.SetGap(Gutter.All, StyleLength.Points(8));

    Node sidebarNode = new();
    sidebarNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(100));
    shellNode.InsertChild(sidebarNode, 0);

    Node contentNode = new();
    contentNode.Style.FlexGrow = 1;
    contentNode.Style.FlexDirection = FlexDirection.Column;
    contentNode.Style.SetGap(Gutter.All, StyleLength.Points(8));
    shellNode.InsertChild(contentNode, 1);

    Node headerNode = new();
    headerNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(48));
    contentNode.InsertChild(headerNode, 0);

    Node mainNode = new();
    mainNode.Style.FlexGrow = 1;
    contentNode.InsertChild(mainNode, 1);

    Node footerNode = new();
    footerNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(32));
    contentNode.InsertChild(footerNode, 2);

    CalculateLayout.Calculate(shellNode, float.NaN, float.NaN, Direction.LTR);
    sidebarNode.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(8f);
    sidebarNode.Layout.GetDimension(Dimension.Width).ShouldBe(100f);
    sidebarNode.Layout.GetDimension(Dimension.Height).ShouldBe(184f);
    contentNode.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(116f);
    contentNode.Layout.GetDimension(Dimension.Width).ShouldBe(296f);
    mainNode.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(56f);
    mainNode.Layout.GetDimension(Dimension.Height).ShouldBe(88f);
    AbsolutePosition(mainNode).ShouldBe((116f, 64f));

    static (float X, float Y) AbsolutePosition(Node node)
    {
      float x = 0, y = 0;
      for (Node? currentNode = node; currentNode is not null; currentNode = currentNode.Owner)
      {
        x += currentNode.Layout.GetPosition(PhysicalEdge.Left);
        y += currentNode.Layout.GetPosition(PhysicalEdge.Top);
      }

      return (x, y);
    }
  }

  public void GridWrapsWithGaps()
  {
    Node gridNode = new();
    gridNode.Style.FlexDirection = FlexDirection.Row;
    gridNode.Style.FlexWrap = Wrap.Wrap;
    gridNode.Style.SetGap(Gutter.All, StyleLength.Points(10));
    gridNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(250));
    gridNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(200));

    for (int i = 0; i < 3; i++)
    {
      Node cardNode = new();
      cardNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(120));
      cardNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(60));
      gridNode.InsertChild(cardNode, i);
    }

    CalculateLayout.Calculate(gridNode, float.NaN, float.NaN, Direction.LTR);
    gridNode.GetChild(0).Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    gridNode.GetChild(0).Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    gridNode.GetChild(1).Layout.GetPosition(PhysicalEdge.Left).ShouldBe(130f);
    gridNode.GetChild(1).Layout.GetPosition(PhysicalEdge.Top).ShouldBe(0f);
    gridNode.GetChild(2).Layout.GetPosition(PhysicalEdge.Left).ShouldBe(0f);
    gridNode.GetChild(2).Layout.GetPosition(PhysicalEdge.Top).ShouldBe(70f);
  }

  public void OverlayUsesRightAndBottomInsets()
  {
    Node rootNode = new();
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(420));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(160));
    Node overlayNode = new();
    overlayNode.Style.PositionType = PositionType.Absolute;
    overlayNode.Style.SetPosition(Edge.Right, StyleLength.Points(20));
    overlayNode.Style.SetPosition(Edge.Bottom, StyleLength.Points(16));
    overlayNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(120));
    overlayNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(48));
    rootNode.InsertChild(overlayNode, rootNode.Children.Count);
    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);
    overlayNode.Layout.GetPosition(PhysicalEdge.Left).ShouldBe(280f);
    overlayNode.Layout.GetPosition(PhysicalEdge.Top).ShouldBe(96f);
  }

  public void RightToLeftRowStartsAtRightEdge()
  {
    Node rootNode = new();
    rootNode.Style.FlexDirection = FlexDirection.Row;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(200));
    for (int i = 0; i < 2; i++)
    {
      Node childNode = new();
      childNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(30));
      childNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(30));
      rootNode.InsertChild(childNode, i);
    }

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.RTL);
    rootNode.GetChild(0).Layout.GetPosition(PhysicalEdge.Left).ShouldBe(170f);
    rootNode.GetChild(1).Layout.GetPosition(PhysicalEdge.Left).ShouldBe(140f);
  }

  public void MeasuredLeafUsesContentWidthWhenUnconstrained()
  {
    Node containerNode = new();
    int calls = 0;
    Node textNode = new();
    textNode.SetMeasureFunc((node, width, widthMeasureMode, height, heightMeasureMode) =>
    {
      calls++;
      if (calls == 1)
      {
        width.ShouldBe(100f);
        widthMeasureMode.ShouldBe(MeasureMode.Exactly);
        height.ShouldBe(100f);
        heightMeasureMode.ShouldBe(MeasureMode.AtMost);
      }

      float measuredWidth = widthMeasureMode == MeasureMode.Undefined ? 80 : Math.Min(80, width);
      return new YGSize(measuredWidth, 20);
    });
    containerNode.InsertChild(textNode, 0);
    CalculateLayout.Calculate(containerNode, 100, 100, Direction.LTR);
    calls.ShouldBe(1);
    textNode.Layout.GetDimension(Dimension.Width).ShouldBe(100f);
    textNode.Layout.GetDimension(Dimension.Height).ShouldBe(20f);

    CalculateLayout.Calculate(containerNode, float.NaN, float.NaN, Direction.LTR);
    textNode.Layout.GetDimension(Dimension.Width).ShouldBe(80f);
    textNode.Layout.GetDimension(Dimension.Height).ShouldBe(20f);
  }

  public void ChangingGrowRedistributesWidth()
  {
    Node rootNode = new();
    rootNode.Style.FlexDirection = FlexDirection.Row;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(200));
    Node firstNode = new();
    Node secondNode = new();
    firstNode.Style.FlexGrow = 1;
    secondNode.Style.FlexGrow = 1;
    rootNode.InsertChild(firstNode, 0);
    rootNode.InsertChild(secondNode, 1);
    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);
    firstNode.Layout.GetDimension(Dimension.Width).ShouldBe(100f);
    secondNode.Layout.GetDimension(Dimension.Width).ShouldBe(100f);

    secondNode.Style.FlexGrow = 3;
    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);
    firstNode.Layout.GetDimension(Dimension.Width).ShouldBe(50f);
    secondNode.Layout.GetDimension(Dimension.Width).ShouldBe(150f);
  }
}
