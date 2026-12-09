#region Purpose
// Native AOT smoke test: exercises the engine end-to-end in a PublishAot-compiled binary and asserts computed layout values.
#endregion

namespace TimeWarp.Flexbox.AotSmoke;

/// <summary>
/// Native AOT smoke test: exercises the engine end-to-end in a
/// PublishAot-compiled binary and asserts computed layout values.
/// Exit code 0 = all checks pass.
/// </summary>
internal static class Program
{
  private static int Failures;

  /// <summary>
  /// Runs the smoke scenarios and returns a process exit code.
  /// </summary>
  internal static int Main()
  {
    GrowScenario();
    RowPositionsScenario();
    RtlScenario();
    AbsoluteScenario();
    WrapScenario();

    if (Failures == 0)
    {
      Console.WriteLine("AOT smoke: PASS (all layout checks)");
      return 0;
    }

    Console.Error.WriteLine($"AOT smoke: FAIL ({Failures} check(s))");
    return 1;
  }

  private static void GrowScenario()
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

    Check("grow left width", 100, leftNode.Layout.GetDimension(Dimension.Width));
    Check("grow right x", 100, rightNode.Layout.GetPosition(PhysicalEdge.Left));
    Check("grow right width", 200, rightNode.Layout.GetDimension(Dimension.Width));
  }

  private static void RowPositionsScenario()
  {
    Node rootNode = new();
    rootNode.Style.FlexDirection = FlexDirection.Row;
    rootNode.Style.AlignItems = Align.FlexStart;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(200));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100));

    for (int i = 0; i < 2; i++)
    {
      Node childNode = new();
      childNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(30));
      childNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(30));
      rootNode.InsertChild(childNode, i);
    }

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    Check("row c1 x", 0, rootNode.Children[0].Layout.GetPosition(PhysicalEdge.Left));
    Check("row c2 x", 30, rootNode.Children[1].Layout.GetPosition(PhysicalEdge.Left));
  }

  private static void RtlScenario()
  {
    Node rootNode = new();
    rootNode.Style.FlexDirection = FlexDirection.Row;
    rootNode.Style.AlignItems = Align.FlexStart;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(200));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(100));

    for (int i = 0; i < 2; i++)
    {
      Node childNode = new();
      childNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(30));
      childNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(30));
      rootNode.InsertChild(childNode, i);
    }

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.RTL);

    Check("rtl c1 x", 170, rootNode.Children[0].Layout.GetPosition(PhysicalEdge.Left));
    Check("rtl c2 x", 140, rootNode.Children[1].Layout.GetPosition(PhysicalEdge.Left));
  }

  private static void AbsoluteScenario()
  {
    Node rootNode = new();
    rootNode.Style.FlexDirection = FlexDirection.Row;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(420));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(160));

    Node overlayNode = new();
    overlayNode.Style.PositionType = PositionType.Absolute;
    overlayNode.Style.SetPosition(Edge.Right, StyleLength.Points(20));
    overlayNode.Style.SetPosition(Edge.Bottom, StyleLength.Points(16));
    overlayNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(120));
    overlayNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(48));
    rootNode.InsertChild(overlayNode, 0);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    Check("absolute x", 280, overlayNode.Layout.GetPosition(PhysicalEdge.Left));
    Check("absolute y", 96, overlayNode.Layout.GetPosition(PhysicalEdge.Top));
  }

  private static void WrapScenario()
  {
    Node rootNode = new();
    rootNode.Style.FlexDirection = FlexDirection.Row;
    rootNode.Style.FlexWrap = Wrap.Wrap;
    rootNode.Style.SetGap(Gutter.All, StyleLength.Points(10));
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(250));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(200));

    for (int i = 0; i < 3; i++)
    {
      Node childNode = new();
      childNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(120));
      childNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(60));
      rootNode.InsertChild(childNode, i);
    }

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    // 250 wide fits 120 + 10 + 120 = 250 on line one; third child wraps.
    Check("wrap c2 x", 130, rootNode.Children[1].Layout.GetPosition(PhysicalEdge.Left));
    Check("wrap c3 x", 0, rootNode.Children[2].Layout.GetPosition(PhysicalEdge.Left));
    Check("wrap c3 y", 70, rootNode.Children[2].Layout.GetPosition(PhysicalEdge.Top));
  }

  private static void Check(string name, float expected, float actual)
  {
    if (Math.Abs(expected - actual) > 0.001f)
    {
      Console.Error.WriteLine($"FAIL {name}: expected {expected}, got {actual}");
      Failures++;
    }
  }
}
