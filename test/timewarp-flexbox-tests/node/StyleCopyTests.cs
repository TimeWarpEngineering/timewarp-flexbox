#region Purpose
// Verify dirty tracking, independent clones and reset for each style and layout slot.
#endregion

namespace TimeWarp.Flexbox.Tests.Node_;

using FlexNode = TimeWarp.Flexbox.Node;
using FlexStyle = TimeWarp.Flexbox.Style;

public class StyleCopyTests
{
  public void EveryStyleChangeDirtiesAndSurvivesCloning()
  {
    CheckStyle(style => style.Direction, (style, direction) => style.Direction = direction, Direction.RTL);
    CheckStyle(style => style.FlexDirection, (style, flexDirection) => style.FlexDirection = flexDirection, FlexDirection.Row);
    CheckStyle(style => style.JustifyContent, (style, justify) => style.JustifyContent = justify, Justify.Center);
    CheckStyle(style => style.AlignContent, (style, align) => style.AlignContent = align, Align.Center);
    CheckStyle(style => style.AlignItems, (style, align) => style.AlignItems = align, Align.FlexEnd);
    CheckStyle(style => style.AlignSelf, (style, align) => style.AlignSelf = align, Align.Stretch);
    CheckStyle(style => style.PositionType, (style, positionType) => style.PositionType = positionType, PositionType.Absolute);
    CheckStyle(style => style.FlexWrap, (style, wrap) => style.FlexWrap = wrap, Wrap.Wrap);
    CheckStyle(style => style.Overflow, (style, overflow) => style.Overflow = overflow, Overflow.Hidden);
    CheckStyle(style => style.Display, (style, display) => style.Display = display, Display.None);
    CheckStyle(style => style.BoxSizing, (style, boxSizing) => style.BoxSizing = boxSizing, BoxSizing.ContentBox);
    CheckStyle(style => style.Flex, (style, floatOptional) => style.Flex = floatOptional, new FloatOptional(1.5f));
    CheckStyle(style => style.FlexGrow, (style, floatOptional) => style.FlexGrow = floatOptional, new FloatOptional(2));
    CheckStyle(style => style.FlexShrink, (style, floatOptional) => style.FlexShrink = floatOptional, new FloatOptional(3));
    CheckStyle(style => style.FlexBasis, (style, styleSizeLength) => style.FlexBasis = styleSizeLength, StyleSizeLength.Percent(40));
    CheckStyle(style => style.AspectRatio, (style, floatOptional) => style.AspectRatio = floatOptional, new FloatOptional(1.25f));

    foreach (Edge edge in Enum.GetValues<Edge>())
    {
      CheckStyle(style => style.GetMargin(edge), (style, styleLength) => style.SetMargin(edge, styleLength), StyleLength.Points(2.5f));
      CheckStyle(style => style.GetPosition(edge), (style, styleLength) => style.SetPosition(edge, styleLength), StyleLength.Points(2.5f));
      CheckStyle(style => style.GetBorder(edge), (style, styleLength) => style.SetBorder(edge, styleLength), StyleLength.Points(2.5f));
      CheckStyle(style => style.GetPadding(edge), (style, styleLength) => style.SetPadding(edge, styleLength), StyleLength.Points(2.5f));
    }

    foreach (Gutter gutter in Enum.GetValues<Gutter>())
    {
      CheckStyle(style => style.GetGap(gutter), (style, styleLength) => style.SetGap(gutter, styleLength), StyleLength.Points(2.5f));
    }

    foreach (Dimension dimension in Enum.GetValues<Dimension>())
    {
      CheckStyle(style => style.GetDimension(dimension), (style, styleSizeLength) => style.SetDimension(dimension, styleSizeLength), StyleSizeLength.Points(2.5f));
      CheckStyle(style => style.GetMinDimension(dimension), (style, styleSizeLength) => style.SetMinDimension(dimension, styleSizeLength), StyleSizeLength.Points(2.5f));
      CheckStyle(style => style.GetMaxDimension(dimension), (style, styleSizeLength) => style.SetMaxDimension(dimension, styleSizeLength), StyleSizeLength.Points(2.5f));
    }
  }

  private static void CheckStyle<T>(Func<FlexStyle, T> read, Action<FlexStyle, T> write, T value)
  {
    FlexNode node = new();
    T initial = read(node.Style);
    node.SetDirty(false);
    write(node.Style, value);
    node.IsDirty.ShouldBeTrue();
    node.SetDirty(false);
    write(node.Style, value);
    node.IsDirty.ShouldBeFalse();

    FlexNode cloneNode = node.Clone();
    cloneNode.IsDirty.ShouldBeFalse();
    node.Reset();
    read(node.Style).ShouldBe(initial);
    read(cloneNode.Style).ShouldBe(value);
    write(cloneNode.Style, initial);
    cloneNode.IsDirty.ShouldBeTrue();
  }

  public void UndefinedSlotsStayClean()
  {
    FlexNode node = new();
    node.SetDirty(false);
    node.Style.SetMargin(Edge.Left, StyleLength.Undefined);
    node.Style.SetMinDimension(Dimension.Width, StyleSizeLength.Undefined);
    node.Style.SetPosition(Edge.Top, default);
    node.IsDirty.ShouldBeFalse();
  }

  public void LayoutCloneRetainsEverySlotAfterReset()
  {
    FlexNode node = new();
    LayoutResults layoutResults = node.Layout;
    layoutResults.SetDirection(Direction.RTL);
    layoutResults.SetHadOverflow(true);
    layoutResults.LastOwnerDirection = Direction.LTR;
    layoutResults.ComputedFlexBasis = new FloatOptional(8);
    layoutResults.ComputedFlexBasisGeneration = 2;
    layoutResults.GenerationCount = 3;
    layoutResults.NextCachedMeasurementsIndex = 4;
    layoutResults.CachedLayoutCachedMeasurement = new CachedMeasurement { ComputedWidth = 5 };
    for (int i = 0; i < LayoutResults.MaxCachedMeasurements; i++)
    {
      layoutResults.SetCachedMeasurement(i, new CachedMeasurement { ComputedWidth = i + 1 });
    }

    foreach (PhysicalEdge physicalEdge in Enum.GetValues<PhysicalEdge>())
    {
      layoutResults.SetPosition(physicalEdge, 10 + (int)physicalEdge);
      layoutResults.SetMargin(physicalEdge, 20 + (int)physicalEdge);
      layoutResults.SetBorder(physicalEdge, 30 + (int)physicalEdge);
      layoutResults.SetPadding(physicalEdge, 40 + (int)physicalEdge);
    }

    foreach (Dimension dimension in Enum.GetValues<Dimension>())
    {
      layoutResults.SetDimension(dimension, 50 + (int)dimension);
      layoutResults.SetMeasuredDimension(dimension, 60 + (int)dimension);
      layoutResults.SetRawDimension(dimension, 70 + (int)dimension);
    }

    FlexNode cloneNode = node.Clone();
    node.Reset();
    CheckLayout(node.Layout, false);
    CheckLayout(cloneNode.Layout, true);
  }

  private static void CheckLayout(LayoutResults layoutResults, bool populated)
  {
    layoutResults.Direction.ShouldBe(populated ? Direction.RTL : Direction.Inherit);
    layoutResults.HadOverflow.ShouldBe(populated);
    layoutResults.LastOwnerDirection.ShouldBe(populated ? Direction.LTR : Direction.Inherit);
    layoutResults.ComputedFlexBasis.ShouldBe(populated ? new FloatOptional(8) : FloatOptional.Undefined);
    layoutResults.ComputedFlexBasisGeneration.ShouldBe(populated ? 2u : 0u);
    layoutResults.GenerationCount.ShouldBe(populated ? 3u : 0u);
    layoutResults.NextCachedMeasurementsIndex.ShouldBe(populated ? 4u : 0u);
    layoutResults.CachedLayoutCachedMeasurement.ComputedWidth.ShouldBe(populated ? 5f : -1f);
    for (int i = 0; i < LayoutResults.MaxCachedMeasurements; i++)
    {
      layoutResults.GetCachedMeasurement(i).ComputedWidth.ShouldBe(populated ? i + 1f : 0f);
    }

    foreach (PhysicalEdge physicalEdge in Enum.GetValues<PhysicalEdge>())
    {
      layoutResults.GetPosition(physicalEdge).ShouldBe(populated ? 10f + (int)physicalEdge : 0f);
      layoutResults.GetMargin(physicalEdge).ShouldBe(populated ? 20f + (int)physicalEdge : 0f);
      layoutResults.GetBorder(physicalEdge).ShouldBe(populated ? 30f + (int)physicalEdge : 0f);
      layoutResults.GetPadding(physicalEdge).ShouldBe(populated ? 40f + (int)physicalEdge : 0f);
    }

    foreach (Dimension dimension in Enum.GetValues<Dimension>())
    {
      layoutResults.GetDimension(dimension).ShouldBe(populated ? 50f + (int)dimension : float.NaN);
      layoutResults.GetMeasuredDimension(dimension).ShouldBe(populated ? 60f + (int)dimension : float.NaN);
      layoutResults.GetRawDimension(dimension).ShouldBe(populated ? 70f + (int)dimension : float.NaN);
    }
  }
}
