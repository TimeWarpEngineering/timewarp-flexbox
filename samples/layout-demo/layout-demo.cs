#!/usr/bin/env -S dotnet --
#:property TreatWarningsAsErrors=false
#:property CodeAnalysisTreatWarningsAsErrors=false
#:property TargetFramework=net11.0
#:project $(SourceDirectory)timewarp-flexbox/timewarp-flexbox.csproj
#:property EnablePreviewFeatures=true
#:property NoWarn=CA1303;CA2007;IDE0058

#region Purpose
// ASCII flexbox demo in the terminal, or --html for a browser comparison of the same styles.
//   ./samples/layout-demo/layout-demo.cs [--html out.html]
// dev verify-samples passes --html {out} and checks that file.
// The HTML adds the Yoga defaults CSS lacks (align-content:flex-start, flex-shrink:0).
#endregion

using System.Globalization;
using System.Text;
using TimeWarp.Flexbox;

List<Scenario> scenarios =
[
  new("Row, flexGrow 1:2:1", new BoxSpec
  {
    Width = 420, Height = 120, FlexDirection = FlexDirection.Row, PaddingAll = 10, Gap = 10,
    Children =
    [
      new BoxSpec { Grow = 1 },
      new BoxSpec { Grow = 2 },
      new BoxSpec { Grow = 1 },
    ],
  }),
  new("Wrap with gap, align-content flex-start", new BoxSpec
  {
    Width = 420, Height = 200, FlexDirection = FlexDirection.Row, Wrap = Wrap.Wrap, Gap = 10, PaddingAll = 10,
    Children =
    [
      new BoxSpec { Width = 120, Height = 60 },
      new BoxSpec { Width = 120, Height = 80 },
      new BoxSpec { Width = 120, Height = 60 },
      new BoxSpec { Width = 120, Height = 60 },
      new BoxSpec { Width = 120, Height = 60 },
    ],
  }),
  new("justify-content space-between, align-items center", new BoxSpec
  {
    Width = 420, Height = 140, FlexDirection = FlexDirection.Row,
    Justify = Justify.SpaceBetween, ItemsAlign = Align.Center, PaddingAll = 10,
    Children =
    [
      new BoxSpec { Width = 80, Height = 40 },
      new BoxSpec { Width = 80, Height = 90 },
      new BoxSpec { Width = 80, Height = 60 },
    ],
  }),
  new("Nested: sidebar + content column", new BoxSpec
  {
    Width = 420, Height = 200, FlexDirection = FlexDirection.Row, Gap = 8, PaddingAll = 8,
    Children =
    [
      new BoxSpec { Width = 100 },
      new BoxSpec
      {
        Grow = 1, FlexDirection = FlexDirection.Column, Gap = 8,
        Children =
        [
          new BoxSpec { Height = 48 },
          new BoxSpec { Grow = 1 },
          new BoxSpec { Height = 32 },
        ],
      },
    ],
  }),
  new("Absolute child with insets", new BoxSpec
  {
    Width = 420, Height = 160, FlexDirection = FlexDirection.Row, PaddingAll = 10,
    Children =
    [
      new BoxSpec { Grow = 1 },
      new BoxSpec { Absolute = true, Right = 20, Bottom = 16, Width = 120, Height = 48 },
    ],
  }),
  new("RTL row with margins", new BoxSpec
  {
    Width = 420, Height = 110, FlexDirection = FlexDirection.Row, PaddingAll = 10, Rtl = true,
    Children =
    [
      new BoxSpec { Width = 90, Height = 60, MarginAll = 6 },
      new BoxSpec { Width = 90, Height = 60, MarginAll = 6 },
      new BoxSpec { Grow = 1, Height = 60, MarginAll = 6 },
    ],
  }),
];

string? htmlPath = null;
for (int i = 0; i < args.Length - 1; i++)
{
  if (args[i] == "--html")
  {
    htmlPath = args[i + 1];
  }
}

List<(Scenario Scenario, LaidOutBox Root)> results = [];
foreach (Scenario scenario in scenarios)
{
  Node rootNode = Build(scenario.RootBoxSpec);
  CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, scenario.RootBoxSpec.Rtl ? Direction.RTL : Direction.LTR);
  LaidOutBox laidOutBox = Capture(rootNode, scenario.RootBoxSpec, 0, 0);
  results.Add((scenario, laidOutBox));

  Console.WriteLine();
  Console.WriteLine($"=== {scenario.Name} ===");
  Console.WriteLine(AsciiRender.Render(laidOutBox));
}

if (htmlPath is not null)
{
  File.WriteAllText(htmlPath, HtmlRender.Render(results));
  Console.WriteLine($"\nHTML comparison written to {htmlPath}");
}

return 0;

static Node Build(BoxSpec boxSpec)
{
  Node node = new();
  Style style = node.Style;
  if (boxSpec.Width is float w)
  {
    style.SetDimension(Dimension.Width, StyleSizeLength.Points(w));
  }

  if (boxSpec.Height is float h)
  {
    style.SetDimension(Dimension.Height, StyleSizeLength.Points(h));
  }

  if (boxSpec.FlexDirection is FlexDirection flexDirection)
  {
    style.FlexDirection = flexDirection;
  }

  if (boxSpec.Justify is Justify justify)
  {
    style.JustifyContent = justify;
  }

  if (boxSpec.ItemsAlign is Align align)
  {
    style.AlignItems = align;
  }

  if (boxSpec.Wrap is Wrap wrap)
  {
    style.FlexWrap = wrap;
  }

  if (boxSpec.Grow is float g)
  {
    style.FlexGrow = g;
  }

  if (boxSpec.Gap is float gap)
  {
    style.SetGap(Gutter.All, StyleLength.Points(gap));
  }

  if (boxSpec.PaddingAll is float p)
  {
    style.SetPadding(Edge.All, StyleLength.Points(p));
  }

  if (boxSpec.MarginAll is float m)
  {
    style.SetMargin(Edge.All, StyleLength.Points(m));
  }

  if (boxSpec.Absolute)
  {
    style.PositionType = PositionType.Absolute;
    if (boxSpec.Left is float l)
    {
      style.SetPosition(Edge.Left, StyleLength.Points(l));
    }

    if (boxSpec.Top is float t)
    {
      style.SetPosition(Edge.Top, StyleLength.Points(t));
    }

    if (boxSpec.Right is float r)
    {
      style.SetPosition(Edge.Right, StyleLength.Points(r));
    }

    if (boxSpec.Bottom is float b)
    {
      style.SetPosition(Edge.Bottom, StyleLength.Points(b));
    }
  }

  for (int i = 0; i < boxSpec.Children.Count; i++)
  {
    node.InsertChild(Build(boxSpec.Children[i]), i);
  }

  return node;
}

static LaidOutBox Capture(Node node, BoxSpec boxSpec, float absX, float absY)
{
  float x = absX + node.Layout.GetPosition(PhysicalEdge.Left);
  float y = absY + node.Layout.GetPosition(PhysicalEdge.Top);
  LaidOutBox laidOutBox = new(x, y, node.Layout.GetDimension(Dimension.Width), node.Layout.GetDimension(Dimension.Height), []);
  for (int i = 0; i < node.Children.Count; i++)
  {
    laidOutBox.Children.Add(Capture(node.Children[i], boxSpec.Children[i], x, y));
  }

  return laidOutBox;
}

internal sealed record Scenario(string Name, BoxSpec RootBoxSpec);

internal sealed class BoxSpec
{
  public float? Width { get; init; }
  public float? Height { get; init; }
  public FlexDirection? FlexDirection { get; init; }
  public Justify? Justify { get; init; }
  public Align? ItemsAlign { get; init; }
  public Wrap? Wrap { get; init; }
  public float? Grow { get; init; }
  public float? Gap { get; init; }
  public float? PaddingAll { get; init; }
  public float? MarginAll { get; init; }
  public bool Absolute { get; init; }
  public float? Left { get; init; }
  public float? Top { get; init; }
  public float? Right { get; init; }
  public float? Bottom { get; init; }
  public bool Rtl { get; init; }
  public List<BoxSpec> Children { get; init; } = [];

  public string ToCss(bool isRoot)
  {
    StringBuilder cssStringBuilder = new();
    cssStringBuilder.Append("display:flex;box-sizing:border-box;");
    cssStringBuilder.Append("flex-direction:").Append((FlexDirection ?? TimeWarp.Flexbox.FlexDirection.Column) switch
    {
      TimeWarp.Flexbox.FlexDirection.Row => "row",
      TimeWarp.Flexbox.FlexDirection.RowReverse => "row-reverse",
      TimeWarp.Flexbox.FlexDirection.ColumnReverse => "column-reverse",
      _ => "column",
    }).Append(';');
    cssStringBuilder.Append("align-content:flex-start;flex-shrink:0;");
    if (isRoot)
    {
      cssStringBuilder.Append("position:relative;");
    }

    void Px(string name, float? v)
    {
      if (v is float f)
      {
        cssStringBuilder.Append(CultureInfo.InvariantCulture, $"{name}:{f}px;");
      }
    }

    Px("width", Width);
    Px("height", Height);
    Px("gap", Gap);
    Px("padding", PaddingAll);
    Px("margin", MarginAll);
    if (Justify is Justify justify)
    {
      cssStringBuilder.Append("justify-content:").Append(justify switch
      {
        TimeWarp.Flexbox.Justify.Center => "center",
        TimeWarp.Flexbox.Justify.FlexEnd => "flex-end",
        TimeWarp.Flexbox.Justify.SpaceBetween => "space-between",
        TimeWarp.Flexbox.Justify.SpaceAround => "space-around",
        TimeWarp.Flexbox.Justify.SpaceEvenly => "space-evenly",
        _ => "flex-start",
      }).Append(';');
    }

    if (ItemsAlign is Align align)
    {
      cssStringBuilder.Append("align-items:").Append(align switch
      {
        Align.Center => "center",
        Align.FlexEnd => "flex-end",
        Align.FlexStart => "flex-start",
        Align.Baseline => "baseline",
        _ => "stretch",
      }).Append(';');
    }

    if (Wrap is TimeWarp.Flexbox.Wrap.Wrap)
    {
      cssStringBuilder.Append("flex-wrap:wrap;");
    }

    if (Grow is float gr)
    {
      cssStringBuilder.Append(CultureInfo.InvariantCulture, $"flex-grow:{gr};");
    }

    if (Absolute)
    {
      cssStringBuilder.Append("position:absolute;");
      Px("left", Left);
      Px("top", Top);
      Px("right", Right);
      Px("bottom", Bottom);
    }

    return cssStringBuilder.ToString();
  }
}

internal sealed record LaidOutBox(float X, float Y, float Width, float Height, List<LaidOutBox> Children);

internal static class AsciiRender
{
  private const float ScaleX = 10f;
  private const float ScaleY = 20f;

  public static string Render(LaidOutBox rootLaidOutBox)
  {
    int cols = (int)MathF.Ceiling(rootLaidOutBox.Width / ScaleX) + 1;
    int rows = (int)MathF.Ceiling(rootLaidOutBox.Height / ScaleY) + 1;
    char[][] grid = new char[rows][];
    for (int r = 0; r < rows; r++)
    {
      grid[r] = new char[cols];
      for (int c = 0; c < cols; c++)
      {
        grid[r][c] = ' ';
      }
    }

    int label = 0;
    Draw(grid, rootLaidOutBox, ref label, depth: 0);

    StringBuilder stringBuilder = new();
    for (int r = 0; r < rows; r++)
    {
      for (int c = 0; c < cols; c++)
      {
        stringBuilder.Append(grid[r][c]);
      }

      stringBuilder.AppendLine();
    }

    return stringBuilder.ToString();
  }

  private static void Draw(char[][] grid, LaidOutBox laidOutBox, ref int label, int depth)
  {
    int x0 = (int)MathF.Round(laidOutBox.X / ScaleX);
    int y0 = (int)MathF.Round(laidOutBox.Y / ScaleY);
    int x1 = (int)MathF.Round((laidOutBox.X + laidOutBox.Width) / ScaleX);
    int y1 = (int)MathF.Round((laidOutBox.Y + laidOutBox.Height) / ScaleY);
    x1 = Math.Max(x1, x0 + 1);
    y1 = Math.Max(y1, y0 + 1);

    for (int c = x0; c <= x1 && c < grid[0].Length; c++)
    {
      Put(grid, y0, c, '─');
      Put(grid, y1, c, '─');
    }

    for (int r = y0; r <= y1 && r < grid.Length; r++)
    {
      Put(grid, r, x0, '│');
      Put(grid, r, x1, '│');
    }

    Put(grid, y0, x0, '┌');
    Put(grid, y0, x1, '┐');
    Put(grid, y1, x0, '└');
    Put(grid, y1, x1, '┘');

    if (depth > 0)
    {
      string tag = ((char)('A' + (label % 26))).ToString();
      label++;
      if (y0 + 1 <= y1 - 0 && x0 + 2 < x1)
      {
        Put(grid, y0 == y1 ? y0 : y0 + ((y1 - y0) / 2), x0 + ((x1 - x0) / 2), tag[0]);
      }
    }

    foreach (LaidOutBox childLaidOutBox in laidOutBox.Children)
    {
      Draw(grid, childLaidOutBox, ref label, depth + 1);
    }
  }

  private static void Put(char[][] grid, int r, int c, char ch)
  {
    if (r >= 0 && r < grid.Length && c >= 0 && c < grid[0].Length)
    {
      grid[r][c] = ch;
    }
  }
}

internal static class HtmlRender
{
  private static readonly string[] Palette =
  [
    "#5B8DEF", "#E8843C", "#4CAF7D", "#C75D8A", "#8B6FC9", "#D4A72C", "#4FA3A5", "#B85C4F",
  ];

  public static string Render(List<(Scenario Scenario, LaidOutBox Root)> results)
  {
    StringBuilder htmlStringBuilder = new();
    htmlStringBuilder.AppendLine("<!doctype html><html><head><meta charset=\"utf-8\">");
    htmlStringBuilder.AppendLine("<title>TimeWarp.Flexbox vs browser flexbox</title>");
    htmlStringBuilder.AppendLine("""
      <style>
        body { font-family: system-ui, sans-serif; margin: 2rem; background: #f5f5f4; color: #1c1917; }
        h1 { font-size: 1.3rem; } h2 { font-size: 1rem; margin: 2rem 0 .5rem; } .pair { display: flex; gap: 24px; flex-wrap: wrap; }
        .panel { background: #fff; border: 1px solid #d6d3d1; border-radius: 8px; padding: 12px; }
        .panel h3 { margin: 0 0 8px; font-size: .8rem; font-weight: 600; color: #57534e; text-transform: uppercase; letter-spacing: .05em; }
        .cell { border: 1px dashed #a8a29e; } .engine-root { position: relative; }
        .engine-box { position: absolute; box-sizing: border-box; box-shadow: inset 0 0 0 1px rgba(0,0,0,.35); }
        .css-box { box-sizing: border-box; box-shadow: inset 0 0 0 1px rgba(0,0,0,.35); } p.note { color: #57534e; max-width: 60ch; }
      </style></head><body>
      <h1>TimeWarp.Flexbox vs the browser's native flexbox</h1>
      <p class="note">Each scenario is rendered twice from the same styles: the left panel is the browser's own CSS flexbox; the right panel draws absolutely-positioned boxes at the exact coordinates computed by TimeWarp.Flexbox. If the engine is correct, the panels are identical.</p>
      """);

    foreach ((Scenario scenario, LaidOutBox rootLaidOutBox) in results)
    {
      htmlStringBuilder.AppendLine(CultureInfo.InvariantCulture, $"<h2>{scenario.Name}</h2><div class=\"pair\">");

      htmlStringBuilder.AppendLine("<div class=\"panel\"><h3>Browser CSS flexbox</h3><div class=\"cell\">");
      if (scenario.RootBoxSpec.Rtl)
      {
        htmlStringBuilder.AppendLine("<div dir=\"rtl\">");
      }

      AppendCssBox(htmlStringBuilder, scenario.RootBoxSpec, isRoot: true, colorIndex: 0, counter: new int[1]);
      if (scenario.RootBoxSpec.Rtl)
      {
        htmlStringBuilder.AppendLine("</div>");
      }

      htmlStringBuilder.AppendLine("</div></div>");

      htmlStringBuilder.AppendLine("<div class=\"panel\"><h3>TimeWarp.Flexbox computed</h3><div class=\"cell\">");
      htmlStringBuilder.AppendLine(CultureInfo.InvariantCulture,
          $"<div class=\"engine-root\" style=\"width:{rootLaidOutBox.Width}px;height:{rootLaidOutBox.Height}px\">");
      int[] engineCounter = [0];
      foreach (LaidOutBox childLaidOutBox in rootLaidOutBox.Children)
      {
        AppendEngineBox(htmlStringBuilder, childLaidOutBox, 0, 0, engineCounter);
      }

      htmlStringBuilder.AppendLine("</div></div></div>");
      htmlStringBuilder.AppendLine("</div>");
    }

    htmlStringBuilder.AppendLine("</body></html>");
    return htmlStringBuilder.ToString();
  }

  private static void AppendCssBox(StringBuilder htmlStringBuilder, BoxSpec boxSpec, bool isRoot, int colorIndex, int[] counter)
  {
    string background = isRoot ? "background:#fafaf9;" : $"background:{Palette[colorIndex % Palette.Length]};";
    htmlStringBuilder.AppendLine(CultureInfo.InvariantCulture,
        $"<div class=\"css-box\" style=\"{boxSpec.ToCss(isRoot)}{background}\">");
    foreach (BoxSpec childBoxSpec in boxSpec.Children)
    {
      counter[0]++;
      AppendCssBox(htmlStringBuilder, childBoxSpec, isRoot: false, colorIndex: counter[0], counter);
    }

    htmlStringBuilder.AppendLine("</div>");
  }

  private static void AppendEngineBox(StringBuilder htmlStringBuilder, LaidOutBox laidOutBox, float originX, float originY, int[] counter)
  {
    counter[0]++;
    string color = Palette[counter[0] % Palette.Length];
    htmlStringBuilder.AppendLine(CultureInfo.InvariantCulture,
        $"<div class=\"engine-box\" style=\"left:{laidOutBox.X - originX}px;top:{laidOutBox.Y - originY}px;width:{laidOutBox.Width}px;height:{laidOutBox.Height}px;background:{color}\">");
    foreach (LaidOutBox childLaidOutBox in laidOutBox.Children)
    {
      AppendEngineBox(htmlStringBuilder, childLaidOutBox, laidOutBox.X, laidOutBox.Y, counter);
    }

    htmlStringBuilder.AppendLine("</div>");
  }
}
