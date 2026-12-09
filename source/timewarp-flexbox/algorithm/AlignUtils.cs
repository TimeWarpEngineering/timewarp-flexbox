#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Original C++ source: yoga/algorithm/Align.h
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
#endregion

#region Design
// Ports yoga/algorithm/Align.h.
// - ResolveChildAlignment: baseline alignment in a column flex direction defaults to flex-start.
// - FallbackAlignment (Align and Justify overloads): overflow fallback per https://www.w3.org/TR/css-align-3/#distribution-values.
//   Space distribution values fall back to flex-start; safe center falls back to flex-start rather than start, which
//   differs for row-reverse containers in Yoga. Justify stretch is not supported.
#endregion

namespace TimeWarp.Flexbox;

internal static class AlignUtils
{
  public static Align ResolveChildAlignment(Node node, Node childNode)
  {
    ArgumentNullException.ThrowIfNull(node);
    ArgumentNullException.ThrowIfNull(childNode);

    Align align = childNode.Style.AlignSelf == Align.Auto
        ? node.Style.AlignItems
        : childNode.Style.AlignSelf;

    if (align == Align.Baseline && node.Style.FlexDirection.IsColumn())
    {
      return Align.FlexStart;
    }

    return align;
  }

  public static Align FallbackAlignment(Align align)
  {
    return align switch
    {
      Align.SpaceBetween or Align.Stretch => Align.FlexStart,

      Align.SpaceAround or Align.SpaceEvenly => Align.FlexStart,

      Align.Auto or Align.FlexStart or Align.Center or Align.FlexEnd or Align.Baseline => align,

      _ => align
    };
  }

  public static Justify FallbackAlignment(Justify justify)
  {
    return justify switch
    {
      Justify.SpaceBetween => Justify.FlexStart,

      Justify.SpaceAround or Justify.SpaceEvenly => Justify.FlexStart,

      Justify.FlexStart or Justify.Center or Justify.FlexEnd => justify,

      _ => justify
    };
  }
}
