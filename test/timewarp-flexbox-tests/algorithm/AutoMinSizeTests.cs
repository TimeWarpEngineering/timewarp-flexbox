#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Hand-ported from yoga/tests/YGAutoMinSizeTest.cpp
//
// Only the default-config test is ported. The remaining tests in the C++ file
// exercise the CSS auto-min-size feature (clearing the
// YGErrataMinSizeUndefinedInsteadOfAuto errata bit) and the min-content
// measure APIs (YGNodeSetMinContentMeasureFunc, YGNodeSetMinContentWidth/
// Height, YGNodeHasMinContentMeasureFunc), none of which exist in the C# port.
// Omitted tests: auto_min_floors_text_at_min_content_width,
// auto_min_includes_leaf_padding_and_border_width,
// auto_min_includes_leaf_padding_height, flex_basis_zero_floors_at_min_content,
// content_smaller_than_specified_shrinks_to_content, auto_min_capped_by_max_size,
// explicit_min_width_zero_opts_out, aspect_ratio_transferred_size_floors_main,
// nested_flexbox_recurses_into_min_content, overflow_hidden_disables_auto_min,
// min_content_measure_func_preferred_during_probe,
// has_min_content_measure_func_tracks_setter,
// static_min_content_width_short_circuits_probe,
// static_min_content_short_circuits_container_recursion,
// static_min_content_getter_setter_round_trip, errata_bit_round_trips.
#endregion

#region Design
// The test measure function mimics a min-content-aware text engine: asked for less than the longest word on the main axis, it returns the longest-word width.
// With auto-min off (default), shrink takes text below its content size, which is the legacy Yoga behavior.
#endregion

namespace TimeWarp.Flexbox.Tests.Algorithm;

using FlexConfig = TimeWarp.Flexbox.Config;
using FlexNode = TimeWarp.Flexbox.Node;

public class AutoMinSizeTests
{
  private const float WordWidth = 30.0f;
  private const float NaturalWidth = 90.0f;
  private const float LineHeight = 16.0f;

  private static YGSize MeasureWordWrappingText(FlexNode node, float width, MeasureMode widthMeasureMode, float height, MeasureMode heightMeasureMode)
  {
    if (widthMeasureMode == MeasureMode.AtMost)
    {
      if (width < WordWidth)
      {
        return new YGSize(WordWidth, LineHeight * 3);
      }

      if (width < NaturalWidth)
      {
        return new YGSize(width, LineHeight * 2);
      }

      return new YGSize(NaturalWidth, LineHeight);
    }

    if (widthMeasureMode == MeasureMode.Exactly)
    {
      return new YGSize(width, LineHeight);
    }

    return new YGSize(NaturalWidth, LineHeight);
  }

  public void default_config_preserves_existing_shrink()
  {
    FlexConfig config = new() { UseWebDefaults = true };

    FlexNode rootNode = new(config);
    rootNode.Style.FlexDirection = FlexDirection.Row;
    rootNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(20f));
    rootNode.Style.SetDimension(Dimension.Height, StyleSizeLength.Points(50f));

    FlexNode textNode = new(config);
    textNode.SetMeasureFunc(MeasureWordWrappingText);
    textNode.Style.FlexBasis = StyleSizeLength.Points(NaturalWidth);
    textNode.Style.FlexGrow = 0f;
    textNode.Style.FlexShrink = 1f;
    rootNode.InsertChild(textNode, 0);

    FlexNode spacerNode = new(config);
    spacerNode.Style.SetDimension(Dimension.Width, StyleSizeLength.Points(10f));
    spacerNode.Style.FlexShrink = 0f;
    rootNode.InsertChild(spacerNode, 1);

    CalculateLayout.Calculate(rootNode, float.NaN, float.NaN, Direction.LTR);

    textNode.Layout.GetDimension(Dimension.Width).ShouldBe(10.0f);
  }
}
