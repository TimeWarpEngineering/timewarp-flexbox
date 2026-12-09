#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Hand-ported from yoga/tests/YGRoundingFunctionTest.cpp
#endregion

namespace TimeWarp.Flexbox.Tests.Algorithm;

using FlexConfig = TimeWarp.Flexbox.Config;
using FlexNode = TimeWarp.Flexbox.Node;

/// <summary>
/// Tests for pixel grid rounding, ported from YGRoundingFunctionTest.cpp.
/// </summary>
public class RoundingFunctionTests
{
  public void rounding_value()
  {
    // Test that whole numbers are rounded to whole despite ceil/floor flags
    PixelGrid.RoundValueToPixelGrid(6.000001, 2.0, false, false).ShouldBe(6.0f);
    PixelGrid.RoundValueToPixelGrid(6.000001, 2.0, true, false).ShouldBe(6.0f);
    PixelGrid.RoundValueToPixelGrid(6.000001, 2.0, false, true).ShouldBe(6.0f);
    PixelGrid.RoundValueToPixelGrid(5.999999, 2.0, false, false).ShouldBe(6.0f);
    PixelGrid.RoundValueToPixelGrid(5.999999, 2.0, true, false).ShouldBe(6.0f);
    PixelGrid.RoundValueToPixelGrid(5.999999, 2.0, false, true).ShouldBe(6.0f);
    // Same tests for negative numbers
    PixelGrid.RoundValueToPixelGrid(-6.000001, 2.0, false, false).ShouldBe(-6.0f);
    PixelGrid.RoundValueToPixelGrid(-6.000001, 2.0, true, false).ShouldBe(-6.0f);
    PixelGrid.RoundValueToPixelGrid(-6.000001, 2.0, false, true).ShouldBe(-6.0f);
    PixelGrid.RoundValueToPixelGrid(-5.999999, 2.0, false, false).ShouldBe(-6.0f);
    PixelGrid.RoundValueToPixelGrid(-5.999999, 2.0, true, false).ShouldBe(-6.0f);
    PixelGrid.RoundValueToPixelGrid(-5.999999, 2.0, false, true).ShouldBe(-6.0f);

    // Test that numbers with fraction are rounded correctly accounting for
    // ceil/floor flags
    PixelGrid.RoundValueToPixelGrid(6.01, 2.0, false, false).ShouldBe(6.0f);
    PixelGrid.RoundValueToPixelGrid(6.01, 2.0, true, false).ShouldBe(6.5f);
    PixelGrid.RoundValueToPixelGrid(6.01, 2.0, false, true).ShouldBe(6.0f);
    PixelGrid.RoundValueToPixelGrid(5.99, 2.0, false, false).ShouldBe(6.0f);
    PixelGrid.RoundValueToPixelGrid(5.99, 2.0, true, false).ShouldBe(6.0f);
    PixelGrid.RoundValueToPixelGrid(5.99, 2.0, false, true).ShouldBe(5.5f);
    // Same tests for negative numbers
    PixelGrid.RoundValueToPixelGrid(-6.01, 2.0, false, false).ShouldBe(-6.0f);
    PixelGrid.RoundValueToPixelGrid(-6.01, 2.0, true, false).ShouldBe(-6.0f);
    PixelGrid.RoundValueToPixelGrid(-6.01, 2.0, false, true).ShouldBe(-6.5f);
    PixelGrid.RoundValueToPixelGrid(-5.99, 2.0, false, false).ShouldBe(-6.0f);
    PixelGrid.RoundValueToPixelGrid(-5.99, 2.0, true, false).ShouldBe(-5.5f);
    PixelGrid.RoundValueToPixelGrid(-5.99, 2.0, false, true).ShouldBe(-6.0f);

    // Rounding up/down halfway values is as expected for both positive and
    // negative numbers
    PixelGrid.RoundValueToPixelGrid(-3.5, 1.0, false, false).ShouldBe(-3f);
    PixelGrid.RoundValueToPixelGrid(-3.4, 1.0, false, false).ShouldBe(-3f);
    PixelGrid.RoundValueToPixelGrid(-3.6, 1.0, false, false).ShouldBe(-4f);
    PixelGrid.RoundValueToPixelGrid(-3.499999, 1.0, false, false).ShouldBe(-3f);
    PixelGrid.RoundValueToPixelGrid(-3.500001, 1.0, false, false).ShouldBe(-3f);
    PixelGrid.RoundValueToPixelGrid(-3.5001, 1.0, false, false).ShouldBe(-4f);

    PixelGrid.RoundValueToPixelGrid(-3.5, 1.0, true, false).ShouldBe(-3f);
    PixelGrid.RoundValueToPixelGrid(-3.4, 1.0, true, false).ShouldBe(-3f);
    PixelGrid.RoundValueToPixelGrid(-3.6, 1.0, true, false).ShouldBe(-3f);
    PixelGrid.RoundValueToPixelGrid(-3.499999, 1.0, true, false).ShouldBe(-3f);
    PixelGrid.RoundValueToPixelGrid(-3.500001, 1.0, true, false).ShouldBe(-3f);
    PixelGrid.RoundValueToPixelGrid(-3.5001, 1.0, true, false).ShouldBe(-3f);
    PixelGrid.RoundValueToPixelGrid(-3.00001, 1.0, true, false).ShouldBe(-3f);
    PixelGrid.RoundValueToPixelGrid(-3, 1.0, true, false).ShouldBe(-3f);

    PixelGrid.RoundValueToPixelGrid(-3.5, 1.0, false, true).ShouldBe(-4f);
    PixelGrid.RoundValueToPixelGrid(-3.4, 1.0, false, true).ShouldBe(-4f);
    PixelGrid.RoundValueToPixelGrid(-3.6, 1.0, false, true).ShouldBe(-4f);
    PixelGrid.RoundValueToPixelGrid(-3.499999, 1.0, false, true).ShouldBe(-4f);
    PixelGrid.RoundValueToPixelGrid(-3.500001, 1.0, false, true).ShouldBe(-4f);
    PixelGrid.RoundValueToPixelGrid(-3.5001, 1.0, false, true).ShouldBe(-4f);
    PixelGrid.RoundValueToPixelGrid(-3.00001, 1.0, false, true).ShouldBe(-3f);
    PixelGrid.RoundValueToPixelGrid(-3, 1.0, false, true).ShouldBe(-3f);

    // NAN is treated as expected:
    float.IsNaN(PixelGrid.RoundValueToPixelGrid(double.NaN, 1.5, false, false)).ShouldBeTrue();
    float.IsNaN(PixelGrid.RoundValueToPixelGrid(1.5, double.NaN, false, false)).ShouldBeTrue();
    float.IsNaN(PixelGrid.RoundValueToPixelGrid(double.NaN, double.NaN, false, false)).ShouldBeTrue();
  }

  // Regression test for https://github.com/facebook/yoga/issues/824
  public void consistent_rounding_during_repeated_layouts()
  {
    FlexConfig config = new();
    config.PointScaleFactor = 2f;

    FlexNode rootNode = new(config);
    rootNode.Style.SetMargin(Edge.Top, StyleLength.Points(-1.49f));
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(500f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(500f));

    FlexNode zerothNode = new(config);
    rootNode.InsertChild(zerothNode, 0);

    FlexNode firstNode = new(config);
    firstNode.SetMeasureFunc((node, width, widthMode, height, heightMode) => new YGSize(10, 10));
    zerothNode.InsertChild(firstNode, 0);

    for (int i = 0; i < 5; i++)
    {
      // Dirty the tree so RoundLayoutResultsToPixelGrid runs again
      rootNode.Style.SetMargin(Edge.Left, StyleLength.Points(i + 1));

      CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);
      firstNode.Layout.GetDimension(Dimension.Height).ShouldBe(10f);
    }
  }

  public void per_node_point_scale_factor()
  {
    FlexConfig firstConfig = new();
    firstConfig.PointScaleFactor = 2f;

    FlexConfig secondConfig = new();
    secondConfig.PointScaleFactor = 1f;

    FlexConfig thirdConfig = new();
    thirdConfig.PointScaleFactor = 0.5f;

    FlexNode rootNode = new(firstConfig);
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(11.5f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(11.5f));

    FlexNode zerothNode = new(secondConfig);
    zerothNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(9.5f));
    zerothNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(9.5f));
    rootNode.InsertChild(zerothNode, 0);

    FlexNode firstNode = new(thirdConfig);
    firstNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(7f));
    firstNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(7f));
    zerothNode.InsertChild(firstNode, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootNode.Layout.GetDimension(Dimension.Width).ShouldBe(11.5f);
    rootNode.Layout.GetDimension(Dimension.Height).ShouldBe(11.5f);

    zerothNode.Layout.GetDimension(Dimension.Width).ShouldBe(10f);
    zerothNode.Layout.GetDimension(Dimension.Height).ShouldBe(10f);

    firstNode.Layout.GetDimension(Dimension.Width).ShouldBe(8f);
    firstNode.Layout.GetDimension(Dimension.Height).ShouldBe(8f);
  }

  public void raw_layout_dimensions()
  {
    FlexConfig config = new();
    config.PointScaleFactor = 0.5f;

    FlexNode rootNode = new(config);
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(11.5f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(9.5f));

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    rootNode.Layout.GetDimension(Dimension.Width).ShouldBe(12.0f);
    rootNode.Layout.GetDimension(Dimension.Height).ShouldBe(10.0f);
    rootNode.Layout.GetRawDimension(Dimension.Width).ShouldBe(11.5f);
    rootNode.Layout.GetRawDimension(Dimension.Height).ShouldBe(9.5f);
  }
}
