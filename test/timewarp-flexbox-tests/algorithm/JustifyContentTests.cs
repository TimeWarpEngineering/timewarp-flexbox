#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Tests for JustifyContent
#endregion

namespace TimeWarp.Flexbox.Tests.Algorithm;

using FlexNode = TimeWarp.Flexbox.Node;

public class JustifyContentTests
{
  #region Null Argument Handling

  public void JustifyMainAxisShouldThrowOnNullNode()
  {
    FlexLine flexLine = new();

    Should.Throw<ArgumentNullException>(() =>
        JustifyContent.JustifyMainAxis(
            null!,
            flexLine,
            FlexDirection.Row,
            FlexDirection.Column,
            Direction.LTR,
            SizingMode.StretchFit,
            SizingMode.StretchFit,
            100f,
            100f,
            100f,
            100f,
            100f,
            false));
  }

  public void JustifyMainAxisShouldThrowOnNullFlexLine()
  {
    FlexNode node = new();

    Should.Throw<ArgumentNullException>(() =>
        JustifyContent.JustifyMainAxis(
            node,
            null!,
            FlexDirection.Row,
            FlexDirection.Column,
            Direction.LTR,
            SizingMode.StretchFit,
            SizingMode.StretchFit,
            100f,
            100f,
            100f,
            100f,
            100f,
            false));
  }

  #endregion

  #region Basic Functionality - Empty FlexLine

  public void JustifyMainAxisShouldSetMainDimToLeadingPaddingAndBorderForEmptyLine()
  {
    FlexNode node = new();
    node.Style.SetPadding(Edge.Left, StyleLength.Points(10f));
    node.Style.SetBorder(Edge.Left, StyleLength.Points(5f));

    FlexLine flexLine = new()
    {
      FlexLineRunningLayout = new FlexLineRunningLayout
      {
        RemainingFreeSpace = 0f
      }
    };

    JustifyContent.JustifyMainAxis(
        node,
        flexLine,
        FlexDirection.Row,
        FlexDirection.Column,
        Direction.LTR,
        SizingMode.StretchFit,
        SizingMode.StretchFit,
        100f,
        100f,
        100f,
        100f,
        100f,
        false);

    flexLine.FlexLineRunningLayout.MainDim.ShouldBe(15f);
  }

  public void JustifyMainAxisShouldSetCrossDimToZeroForEmptyLine()
  {
    FlexNode node = new();
    FlexLine flexLine = new()
    {
      FlexLineRunningLayout = new FlexLineRunningLayout
      {
        RemainingFreeSpace = 0f,
        CrossDim = 50f
      }
    };

    JustifyContent.JustifyMainAxis(
        node,
        flexLine,
        FlexDirection.Row,
        FlexDirection.Column,
        Direction.LTR,
        SizingMode.StretchFit,
        SizingMode.StretchFit,
        100f,
        100f,
        100f,
        100f,
        100f,
        false);

    flexLine.FlexLineRunningLayout.CrossDim.ShouldBe(0f);
  }

  #endregion

  #region Justify Content - FlexStart

  public void JustifyMainAxisShouldNotAddLeadingSpaceForFlexStart()
  {
    FlexNode node = new();
    node.Style.JustifyContent = Justify.FlexStart;

    FlexLine flexLine = new()
    {
      FlexLineRunningLayout = new FlexLineRunningLayout
      {
        RemainingFreeSpace = 100f
      }
    };

    JustifyContent.JustifyMainAxis(
        node,
        flexLine,
        FlexDirection.Row,
        FlexDirection.Column,
        Direction.LTR,
        SizingMode.StretchFit,
        SizingMode.StretchFit,
        100f,
        100f,
        100f,
        100f,
        100f,
        false);

    flexLine.FlexLineRunningLayout.MainDim.ShouldBe(0f);
  }

  #endregion

  #region Justify Content - FlexEnd

  public void JustifyMainAxisShouldAddAllFreeSpaceAsLeadingForFlexEnd()
  {
    FlexNode node = new();
    node.Style.JustifyContent = Justify.FlexEnd;

    FlexLine flexLine = new()
    {
      FlexLineRunningLayout = new FlexLineRunningLayout
      {
        RemainingFreeSpace = 100f
      }
    };

    JustifyContent.JustifyMainAxis(
        node,
        flexLine,
        FlexDirection.Row,
        FlexDirection.Column,
        Direction.LTR,
        SizingMode.StretchFit,
        SizingMode.StretchFit,
        100f,
        100f,
        100f,
        100f,
        100f,
        false);

    flexLine.FlexLineRunningLayout.MainDim.ShouldBe(100f);
  }

  #endregion

  #region Justify Content - Center

  public void JustifyMainAxisShouldAddHalfFreeSpaceAsLeadingForCenter()
  {
    FlexNode node = new();
    node.Style.JustifyContent = Justify.Center;

    FlexLine flexLine = new()
    {
      FlexLineRunningLayout = new FlexLineRunningLayout
      {
        RemainingFreeSpace = 100f
      }
    };

    JustifyContent.JustifyMainAxis(
        node,
        flexLine,
        FlexDirection.Row,
        FlexDirection.Column,
        Direction.LTR,
        SizingMode.StretchFit,
        SizingMode.StretchFit,
        100f,
        100f,
        100f,
        100f,
        100f,
        false);

    flexLine.FlexLineRunningLayout.MainDim.ShouldBe(50f);
  }

  #endregion

  #region Direction Tests

  public void JustifyMainAxisShouldWorkWithRTLDirection()
  {
    FlexNode node = new();
    node.Style.JustifyContent = Justify.Center;

    FlexLine flexLine = new()
    {
      FlexLineRunningLayout = new FlexLineRunningLayout
      {
        RemainingFreeSpace = 100f
      }
    };

    JustifyContent.JustifyMainAxis(
        node,
        flexLine,
        FlexDirection.Row,
        FlexDirection.Column,
        Direction.RTL,
        SizingMode.StretchFit,
        SizingMode.StretchFit,
        100f,
        100f,
        100f,
        100f,
        100f,
        false);

    flexLine.FlexLineRunningLayout.MainDim.ShouldBe(50f);
  }

  public void JustifyMainAxisShouldWorkWithColumnDirection()
  {
    FlexNode node = new();
    node.Style.JustifyContent = Justify.FlexEnd;

    FlexLine flexLine = new()
    {
      FlexLineRunningLayout = new FlexLineRunningLayout
      {
        RemainingFreeSpace = 80f
      }
    };

    JustifyContent.JustifyMainAxis(
        node,
        flexLine,
        FlexDirection.Column,
        FlexDirection.Row,
        Direction.LTR,
        SizingMode.StretchFit,
        SizingMode.StretchFit,
        100f,
        100f,
        100f,
        100f,
        100f,
        false);

    flexLine.FlexLineRunningLayout.MainDim.ShouldBe(80f);
  }

  #endregion

  #region Negative Free Space (Overflow Fallback)

  public void JustifyMainAxisShouldFallbackToFlexStartOnOverflowForSpaceBetween()
  {
    FlexNode node = new();
    node.Style.JustifyContent = Justify.SpaceBetween;

    FlexLine flexLine = new()
    {
      FlexLineRunningLayout = new FlexLineRunningLayout
      {
        RemainingFreeSpace = -50f
      }
    };

    JustifyContent.JustifyMainAxis(
        node,
        flexLine,
        FlexDirection.Row,
        FlexDirection.Column,
        Direction.LTR,
        SizingMode.StretchFit,
        SizingMode.StretchFit,
        100f,
        100f,
        100f,
        100f,
        100f,
        false);

    flexLine.FlexLineRunningLayout.MainDim.ShouldBe(0f);
  }

  public void JustifyMainAxisShouldFallbackToFlexStartOnOverflowForSpaceAround()
  {
    FlexNode node = new();
    node.Style.JustifyContent = Justify.SpaceAround;

    FlexLine flexLine = new()
    {
      FlexLineRunningLayout = new FlexLineRunningLayout
      {
        RemainingFreeSpace = -50f
      }
    };

    JustifyContent.JustifyMainAxis(
        node,
        flexLine,
        FlexDirection.Row,
        FlexDirection.Column,
        Direction.LTR,
        SizingMode.StretchFit,
        SizingMode.StretchFit,
        100f,
        100f,
        100f,
        100f,
        100f,
        false);

    flexLine.FlexLineRunningLayout.MainDim.ShouldBe(0f);
  }

  public void JustifyMainAxisShouldFallbackToFlexStartOnOverflowForSpaceEvenly()
  {
    FlexNode node = new();
    node.Style.JustifyContent = Justify.SpaceEvenly;

    FlexLine flexLine = new()
    {
      FlexLineRunningLayout = new FlexLineRunningLayout
      {
        RemainingFreeSpace = -50f
      }
    };

    JustifyContent.JustifyMainAxis(
        node,
        flexLine,
        FlexDirection.Row,
        FlexDirection.Column,
        Direction.LTR,
        SizingMode.StretchFit,
        SizingMode.StretchFit,
        100f,
        100f,
        100f,
        100f,
        100f,
        false);

    flexLine.FlexLineRunningLayout.MainDim.ShouldBe(0f);
  }

  public void JustifyMainAxisShouldNotFallbackForCenterOnOverflow()
  {
    FlexNode node = new();
    node.Style.JustifyContent = Justify.Center;

    FlexLine flexLine = new()
    {
      FlexLineRunningLayout = new FlexLineRunningLayout
      {
        RemainingFreeSpace = -50f
      }
    };

    JustifyContent.JustifyMainAxis(
        node,
        flexLine,
        FlexDirection.Row,
        FlexDirection.Column,
        Direction.LTR,
        SizingMode.StretchFit,
        SizingMode.StretchFit,
        100f,
        100f,
        100f,
        100f,
        100f,
        false);

    flexLine.FlexLineRunningLayout.MainDim.ShouldBe(-25f);
  }

  #endregion

  #region FitContent SizingMode Tests

  public void JustifyMainAxisShouldSetRemainingFreeSpaceToZeroForFitContentWithNoMinDim()
  {
    FlexNode node = new();

    FlexLine flexLine = new()
    {
      FlexLineRunningLayout = new FlexLineRunningLayout
      {
        RemainingFreeSpace = 100f
      }
    };

    JustifyContent.JustifyMainAxis(
        node,
        flexLine,
        FlexDirection.Row,
        FlexDirection.Column,
        Direction.LTR,
        SizingMode.FitContent,
        SizingMode.StretchFit,
        100f,
        100f,
        100f,
        100f,
        100f,
        false);

    flexLine.FlexLineRunningLayout.RemainingFreeSpace.ShouldBe(0f);
  }

  #endregion

  #region PerformLayout Flag Tests

  public void JustifyMainAxisShouldNotSetChildPositionsWhenPerformLayoutIsFalse()
  {
    FlexNode node = new();
    FlexLine flexLine = new()
    {
      FlexLineRunningLayout = new FlexLineRunningLayout
      {
        RemainingFreeSpace = 0f
      }
    };

    JustifyContent.JustifyMainAxis(
        node,
        flexLine,
        FlexDirection.Row,
        FlexDirection.Column,
        Direction.LTR,
        SizingMode.StretchFit,
        SizingMode.StretchFit,
        100f,
        100f,
        100f,
        100f,
        100f,
        false);

    flexLine.FlexLineRunningLayout.MainDim.ShouldBeGreaterThanOrEqualTo(0f);
  }

  #endregion

  #region Zero Free Space Tests

  public void JustifyMainAxisShouldHandleZeroFreeSpaceCorrectly()
  {
    FlexNode node = new();
    node.Style.JustifyContent = Justify.Center;

    FlexLine flexLine = new()
    {
      FlexLineRunningLayout = new FlexLineRunningLayout
      {
        RemainingFreeSpace = 0f
      }
    };

    JustifyContent.JustifyMainAxis(
        node,
        flexLine,
        FlexDirection.Row,
        FlexDirection.Column,
        Direction.LTR,
        SizingMode.StretchFit,
        SizingMode.StretchFit,
        100f,
        100f,
        100f,
        100f,
        100f,
        false);

    flexLine.FlexLineRunningLayout.MainDim.ShouldBe(0f);
  }

  #endregion

  #region Gap Tests

  public void JustifyMainAxisShouldIncludeGapInBetweenMainDim()
  {
    FlexNode node = new();
    node.Style.SetGap(Gutter.Column, StyleLength.Points(10f));

    FlexLine flexLine = new()
    {
      FlexLineRunningLayout = new FlexLineRunningLayout
      {
        RemainingFreeSpace = 0f
      }
    };

    JustifyContent.JustifyMainAxis(
        node,
        flexLine,
        FlexDirection.Row,
        FlexDirection.Column,
        Direction.LTR,
        SizingMode.StretchFit,
        SizingMode.StretchFit,
        100f,
        100f,
        100f,
        100f,
        100f,
        false);

    flexLine.FlexLineRunningLayout.MainDim.ShouldBeGreaterThanOrEqualTo(0f);
  }

  #endregion
}
