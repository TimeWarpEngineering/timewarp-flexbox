#region Purpose
// Benchmarks for FlexBox layout algorithm performance.
#endregion

namespace TimeWarp.Flexbox.Benchmarks;

/// <summary>
/// Benchmarks for FlexBox layout algorithm performance.
/// </summary>
[MemoryDiagnoser]
[SimpleJob]
public class LayoutBenchmarks
{
  private Node SimpleRootNode = null!;
  private Node DeepRootNode = null!;
  private Node WideRootNode = null!;
  private Node FlexGrowRootNode = null!;
  private Node WrappingRootNode = null!;

  [GlobalSetup]
  public void Setup()
  {
    // Simple: root with 3 children
    SimpleRootNode = CreateSimpleLayout();

    // Deep: 10 levels of nesting
    DeepRootNode = CreateDeepLayout(10);

    // Wide: root with 100 children
    WideRootNode = CreateWideLayout(100);

    // FlexGrow: children competing for space
    FlexGrowRootNode = CreateFlexGrowLayout();

    // Wrapping: items that wrap to multiple lines
    WrappingRootNode = CreateWrappingLayout();
  }

  [Benchmark(Baseline = true)]
  public void SimpleLayout()
  {
    SimpleRootNode.MarkDirtyAndPropagate();
    CalculateLayout.Calculate(SimpleRootNode, 800, 600, Direction.LTR);
  }

  [Benchmark]
  public void DeepLayout()
  {
    DeepRootNode.MarkDirtyAndPropagate();
    CalculateLayout.Calculate(DeepRootNode, 800, 600, Direction.LTR);
  }

  [Benchmark]
  public void WideLayout()
  {
    WideRootNode.MarkDirtyAndPropagate();
    CalculateLayout.Calculate(WideRootNode, 800, 600, Direction.LTR);
  }

  [Benchmark]
  public void FlexGrowLayout()
  {
    FlexGrowRootNode.MarkDirtyAndPropagate();
    CalculateLayout.Calculate(FlexGrowRootNode, 800, 600, Direction.LTR);
  }

  [Benchmark]
  public void WrappingLayout()
  {
    WrappingRootNode.MarkDirtyAndPropagate();
    CalculateLayout.Calculate(WrappingRootNode, 800, 600, Direction.LTR);
  }

  [Benchmark]
  public void CachedLayout()
  {
    // Layout already calculated, should hit cache (no dirtying)
    CalculateLayout.Calculate(SimpleRootNode, 800, 600, Direction.LTR);
  }

  private static Node CreateNode(
      float? width = null,
      float? height = null,
      FlexDirection? flexDirection = null,
      float? grow = null,
      Wrap? wrap = null,
      float? padding = null,
      float? gap = null)
  {
    Node node = new();
    Style style = node.Style;
    if (width is float w)
    {
      style.SetDimension(Dimension.Width, StyleSizeLength.Points(w));
    }

    if (height is float h)
    {
      style.SetDimension(Dimension.Height, StyleSizeLength.Points(h));
    }

    if (flexDirection is FlexDirection dFlexDirection)
    {
      style.FlexDirection = dFlexDirection;
    }

    if (grow is float g)
    {
      style.FlexGrow = g;
    }

    if (wrap is Wrap flexWrap)
    {
      style.FlexWrap = flexWrap;
    }

    if (padding is float p)
    {
      style.SetPadding(Edge.All, StyleLength.Points(p));
    }

    if (gap is float gp)
    {
      style.SetGap(Gutter.All, StyleLength.Points(gp));
    }

    return node;
  }

  private static Node CreateSimpleLayout()
  {
    Node rootNode = CreateNode(width: 800, height: 600, flexDirection: FlexDirection.Row);
    rootNode.InsertChild(CreateNode(width: 200, height: 100), 0);
    rootNode.InsertChild(CreateNode(width: 200, height: 100), 1);
    rootNode.InsertChild(CreateNode(width: 200, height: 100), 2);
    return rootNode;
  }

  private static Node CreateDeepLayout(int depth)
  {
    Node rootNode = CreateNode(width: 800, height: 600, flexDirection: FlexDirection.Column);

    Node currentNode = rootNode;
    for (int i = 0; i < depth; i++)
    {
      Node childNode = CreateNode(
          flexDirection: i % 2 == 0 ? FlexDirection.Row : FlexDirection.Column,
          grow: 1,
          padding: 5);

      currentNode.InsertChild(childNode, 0);
      currentNode = childNode;
    }

    // Add leaf nodes at the deepest level
    currentNode.InsertChild(CreateNode(width: 50, height: 50), 0);
    currentNode.InsertChild(CreateNode(width: 50, height: 50), 1);

    return rootNode;
  }

  private static Node CreateWideLayout(int childCount)
  {
    Node rootNode = CreateNode(width: 800, height: 600, flexDirection: FlexDirection.Row, wrap: Wrap.Wrap);

    for (int i = 0; i < childCount; i++)
    {
      rootNode.InsertChild(CreateNode(width: 75, height: 50), i);
    }

    return rootNode;
  }

  private static Node CreateFlexGrowLayout()
  {
    Node rootNode = CreateNode(width: 800, height: 600, flexDirection: FlexDirection.Row);
    rootNode.InsertChild(CreateNode(width: 100, grow: 0), 0);
    rootNode.InsertChild(CreateNode(grow: 1), 1);
    rootNode.InsertChild(CreateNode(grow: 2), 2);
    rootNode.InsertChild(CreateNode(width: 100, grow: 0), 3);
    rootNode.InsertChild(CreateNode(grow: 1), 4);
    return rootNode;
  }

  private static Node CreateWrappingLayout()
  {
    Node rootNode = CreateNode(width: 800, height: 600, flexDirection: FlexDirection.Row, wrap: Wrap.Wrap, gap: 10);

    for (int i = 0; i < 50; i++)
    {
      rootNode.InsertChild(CreateNode(width: 150, height: 100), i);
    }

    return rootNode;
  }
}
