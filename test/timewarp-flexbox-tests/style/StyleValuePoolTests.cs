#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Original C++ test: tests/StyleValuePoolTest.cpp
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
#endregion

namespace TimeWarp.Flexbox.Tests;

public class StyleValuePoolTests
{
  public void UndefinedAtInit()
  {
    StyleValuePool styleValuePool = new();
    StyleValueHandle styleValueHandle = new();

    styleValueHandle.IsUndefined.ShouldBeTrue();
    styleValueHandle.IsDefined.ShouldBeFalse();
    styleValuePool.GetLength(styleValueHandle).ShouldBe(StyleLength.Undefined);
    styleValuePool.GetNumber(styleValueHandle).ShouldBe(FloatOptional.Undefined);
  }

  public void AutoAtInit()
  {
    StyleValuePool styleValuePool = new();
    StyleValueHandle styleValueHandle = StyleValueHandle.AutoStyleValueHandle;

    styleValueHandle.IsAuto.ShouldBeTrue();
    styleValuePool.GetLength(styleValueHandle).ShouldBe(StyleLength.Auto);
  }

  public void StoreSmallIntPoints()
  {
    StyleValuePool styleValuePool = new();
    StyleValueHandle styleValueHandle = new();

    styleValuePool.Store(ref styleValueHandle, StyleLength.Points(10));

    styleValuePool.GetLength(styleValueHandle).ShouldBe(StyleLength.Points(10));
  }

  public void StoreSmallNegativeIntPoints()
  {
    StyleValuePool styleValuePool = new();
    StyleValueHandle styleValueHandle = new();

    styleValuePool.Store(ref styleValueHandle, StyleLength.Points(-10));

    styleValuePool.GetLength(styleValueHandle).ShouldBe(StyleLength.Points(-10));
  }

  public void StoreSmallIntPercent()
  {
    StyleValuePool styleValuePool = new();
    StyleValueHandle styleValueHandle = new();

    styleValuePool.Store(ref styleValueHandle, StyleLength.Percent(10));

    styleValuePool.GetLength(styleValueHandle).ShouldBe(StyleLength.Percent(10));
  }

  public void StoreLargeIntPercent()
  {
    StyleValuePool styleValuePool = new();
    StyleValueHandle styleValueHandle = new();

    styleValuePool.Store(ref styleValueHandle, StyleLength.Percent(262144));

    styleValuePool.GetLength(styleValueHandle).ShouldBe(StyleLength.Percent(262144));
  }

  public void StoreLargeIntAfterSmallInt()
  {
    StyleValuePool styleValuePool = new();
    StyleValueHandle styleValueHandle = new();

    styleValuePool.Store(ref styleValueHandle, StyleLength.Percent(10));
    styleValuePool.Store(ref styleValueHandle, StyleLength.Percent(262144));

    styleValuePool.GetLength(styleValueHandle).ShouldBe(StyleLength.Percent(262144));
  }

  public void StoreSmallIntAfterLargeInt()
  {
    StyleValuePool styleValuePool = new();
    StyleValueHandle styleValueHandle = new();

    styleValuePool.Store(ref styleValueHandle, StyleLength.Percent(262144));
    styleValuePool.Store(ref styleValueHandle, StyleLength.Percent(10));

    styleValuePool.GetLength(styleValueHandle).ShouldBe(StyleLength.Percent(10));
  }

  public void StoreSmallIntNumber()
  {
    StyleValuePool styleValuePool = new();
    StyleValueHandle styleValueHandle = new();

    styleValuePool.Store(ref styleValueHandle, new FloatOptional(10.0f));

    styleValuePool.GetNumber(styleValueHandle).ShouldBe(new FloatOptional(10.0f));
  }

  public void StoreUndefined()
  {
    StyleValuePool styleValuePool = new();
    StyleValueHandle styleValueHandle = new();

    styleValuePool.Store(ref styleValueHandle, StyleLength.Undefined);

    styleValueHandle.IsUndefined.ShouldBeTrue();
    styleValueHandle.IsDefined.ShouldBeFalse();
    styleValuePool.GetLength(styleValueHandle).ShouldBe(StyleLength.Undefined);
  }

  public void StoreUndefinedAfterSmallInt()
  {
    StyleValuePool styleValuePool = new();
    StyleValueHandle styleValueHandle = new();

    styleValuePool.Store(ref styleValueHandle, StyleLength.Points(10));
    styleValuePool.Store(ref styleValueHandle, StyleLength.Undefined);

    styleValueHandle.IsUndefined.ShouldBeTrue();
    styleValueHandle.IsDefined.ShouldBeFalse();
    styleValuePool.GetLength(styleValueHandle).ShouldBe(StyleLength.Undefined);
  }

  public void StoreUndefinedAfterLargeInt()
  {
    StyleValuePool styleValuePool = new();
    StyleValueHandle styleValueHandle = new();

    styleValuePool.Store(ref styleValueHandle, StyleLength.Points(262144));
    styleValuePool.Store(ref styleValueHandle, StyleLength.Undefined);

    styleValueHandle.IsUndefined.ShouldBeTrue();
    styleValueHandle.IsDefined.ShouldBeFalse();
    styleValuePool.GetLength(styleValueHandle).ShouldBe(StyleLength.Undefined);
  }

  public void StoreKeywords()
  {
    StyleValuePool styleValuePool = new();
    StyleValueHandle handleMaxContentStyleValueHandle = new();
    StyleValueHandle handleFitContentStyleValueHandle = new();
    StyleValueHandle handleStretchStyleValueHandle = new();

    styleValuePool.Store(ref handleMaxContentStyleValueHandle, StyleSizeLength.MaxContent);
    styleValuePool.Store(ref handleFitContentStyleValueHandle, StyleSizeLength.FitContent);
    styleValuePool.Store(ref handleStretchStyleValueHandle, StyleSizeLength.Stretch);

    styleValuePool.GetSize(handleMaxContentStyleValueHandle).ShouldBe(StyleSizeLength.MaxContent);
    styleValuePool.GetSize(handleFitContentStyleValueHandle).ShouldBe(StyleSizeLength.FitContent);
    styleValuePool.GetSize(handleStretchStyleValueHandle).ShouldBe(StyleSizeLength.Stretch);
  }

  public void StoreAutoSize()
  {
    StyleValuePool styleValuePool = new();
    StyleValueHandle styleValueHandle = new();

    styleValuePool.Store(ref styleValueHandle, StyleSizeLength.Auto);

    styleValuePool.GetSize(styleValueHandle).ShouldBe(StyleSizeLength.Auto);
  }

  public void StorePointsSize()
  {
    StyleValuePool styleValuePool = new();
    StyleValueHandle styleValueHandle = new();

    styleValuePool.Store(ref styleValueHandle, StyleSizeLength.Points(100));

    styleValuePool.GetSize(styleValueHandle).ShouldBe(StyleSizeLength.Points(100));
  }

  public void StorePercentSize()
  {
    StyleValuePool styleValuePool = new();
    StyleValueHandle styleValueHandle = new();

    styleValuePool.Store(ref styleValueHandle, StyleSizeLength.Percent(50));

    styleValuePool.GetSize(styleValueHandle).ShouldBe(StyleSizeLength.Percent(50));
  }

  // Additional edge cases

  public void StoreMaxInlineValue()
  {
    StyleValuePool styleValuePool = new();
    StyleValueHandle styleValueHandle = new();

    // Max inline value is 2047
    styleValuePool.Store(ref styleValueHandle, StyleLength.Points(2047));

    styleValuePool.GetLength(styleValueHandle).ShouldBe(StyleLength.Points(2047));
  }

  public void StoreMinInlineValue()
  {
    StyleValuePool styleValuePool = new();
    StyleValueHandle styleValueHandle = new();

    // Min inline value is -2047
    styleValuePool.Store(ref styleValueHandle, StyleLength.Points(-2047));

    styleValuePool.GetLength(styleValueHandle).ShouldBe(StyleLength.Points(-2047));
  }

  public void StoreJustOverMaxInline()
  {
    StyleValuePool styleValuePool = new();
    StyleValueHandle styleValueHandle = new();

    // 2048 is just over max inline (2047), so it goes to buffer
    styleValuePool.Store(ref styleValueHandle, StyleLength.Points(2048));

    styleValuePool.GetLength(styleValueHandle).ShouldBe(StyleLength.Points(2048));
  }

  public void StoreFloatWithDecimal()
  {
    StyleValuePool styleValuePool = new();
    StyleValueHandle styleValueHandle = new();

    // Float with decimal - cannot be packed inline
    styleValuePool.Store(ref styleValueHandle, StyleLength.Points(10.5f));

    styleValuePool.GetLength(styleValueHandle).ShouldBe(StyleLength.Points(10.5f));
  }

  public void StoreUndefinedNumber()
  {
    StyleValuePool styleValuePool = new();
    StyleValueHandle styleValueHandle = new();

    styleValuePool.Store(ref styleValueHandle, FloatOptional.Undefined);

    styleValueHandle.IsUndefined.ShouldBeTrue();
    styleValuePool.GetNumber(styleValueHandle).ShouldBe(FloatOptional.Undefined);
  }

  public void StoreMultipleValuesIndependent()
  {
    StyleValuePool styleValuePool = new();
    StyleValueHandle firstStyleValueHandle = new();
    StyleValueHandle secondStyleValueHandle = new();
    StyleValueHandle thirdStyleValueHandle = new();

    styleValuePool.Store(ref firstStyleValueHandle, StyleLength.Points(10));
    styleValuePool.Store(ref secondStyleValueHandle, StyleLength.Percent(50));
    styleValuePool.Store(ref thirdStyleValueHandle, new FloatOptional(1.5f));

    styleValuePool.GetLength(firstStyleValueHandle).ShouldBe(StyleLength.Points(10));
    styleValuePool.GetLength(secondStyleValueHandle).ShouldBe(StyleLength.Percent(50));
    styleValuePool.GetNumber(thirdStyleValueHandle).ShouldBe(new FloatOptional(1.5f));
  }
}
