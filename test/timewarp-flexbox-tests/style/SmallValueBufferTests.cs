#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Original C++ source: tests/SmallValueBufferTest.cpp
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
#endregion

#region Design
// Ports tests/SmallValueBufferTest.cpp; test names match the C++ test names.
#endregion

namespace TimeWarp.Flexbox.Tests.Style;

public class SmallValueBufferTests
{
  public void CopyAssignmentWithOverflow()
  {
    const int bufferSize = 4;
    ushort[] handles = new ushort[bufferSize + 1];

    SmallValueBuffer<BufferSize4> firstSmallValueBuffer = new();
    for (int i = 0; i < bufferSize + 1; i++)
    {
      handles[i] = firstSmallValueBuffer.Push((uint)i);
    }

    SmallValueBuffer<BufferSize4> secondSmallValueBuffer = new(firstSmallValueBuffer);
    for (int i = 0; i < bufferSize + 1; i++)
    {
      secondSmallValueBuffer.Get32(handles[i]).ShouldBe((uint)i);
    }

    ushort handle = firstSmallValueBuffer.Push(42u);
    firstSmallValueBuffer.Get32(handle).ShouldBe(42u);

    Should.Throw<ArgumentOutOfRangeException>(() => secondSmallValueBuffer.Get32(handle));
  }

  public void Push32()
  {
    uint magic = 88567114u;

    SmallValueBuffer<BufferSize4> smallValueBuffer = new();
    ushort handle = smallValueBuffer.Push(magic);
    smallValueBuffer.Get32(handle).ShouldBe(magic);
  }

  public void PushOverflow()
  {
    uint magic1 = 88567114u;
    uint magic2 = 351012214u;
    uint magic3 = 146122128u;
    uint magic4 = 2171092154u;
    uint magic5 = 2269016953u;

    SmallValueBuffer<BufferSize4> smallValueBuffer = new();
    smallValueBuffer.Get32(smallValueBuffer.Push(magic1)).ShouldBe(magic1);
    smallValueBuffer.Get32(smallValueBuffer.Push(magic2)).ShouldBe(magic2);
    smallValueBuffer.Get32(smallValueBuffer.Push(magic3)).ShouldBe(magic3);
    smallValueBuffer.Get32(smallValueBuffer.Push(magic4)).ShouldBe(magic4);
    smallValueBuffer.Get32(smallValueBuffer.Push(magic5)).ShouldBe(magic5);
  }

  public void Push64()
  {
    ulong magic = 118138934255546108uL;

    SmallValueBuffer<BufferSize4> smallValueBuffer = new();
    ushort handle = smallValueBuffer.Push(magic);
    smallValueBuffer.Get64(handle).ShouldBe(magic);
  }

  public void Push64Overflow()
  {
    ulong magic1 = 1401612388342512uL;
    ulong magic2 = 118712305386210uL;
    ulong magic3 = 752431801563359011uL;
    ulong magic4 = 118138934255546108uL;
    ulong magic5 = 237115443124116111uL;

    SmallValueBuffer<BufferSize4> smallValueBuffer = new();
    smallValueBuffer.Get64(smallValueBuffer.Push(magic1)).ShouldBe(magic1);
    smallValueBuffer.Get64(smallValueBuffer.Push(magic2)).ShouldBe(magic2);
    smallValueBuffer.Get64(smallValueBuffer.Push(magic3)).ShouldBe(magic3);
    smallValueBuffer.Get64(smallValueBuffer.Push(magic4)).ShouldBe(magic4);
    smallValueBuffer.Get64(smallValueBuffer.Push(magic5)).ShouldBe(magic5);
  }

  public void Push64After32()
  {
    uint magic32 = 88567114u;
    ulong magic64 = 118712305386210uL;

    SmallValueBuffer<BufferSize4> smallValueBuffer = new();
    ushort handle32 = smallValueBuffer.Push(magic32);
    smallValueBuffer.Get32(handle32).ShouldBe(magic32);

    ushort handle64 = smallValueBuffer.Push(magic64);
    smallValueBuffer.Get64(handle64).ShouldBe(magic64);
  }

  public void Push32After64()
  {
    uint magic32 = 88567114u;
    ulong magic64 = 118712305386210uL;

    SmallValueBuffer<BufferSize4> smallValueBuffer = new();
    ushort handle64 = smallValueBuffer.Push(magic64);
    smallValueBuffer.Get64(handle64).ShouldBe(magic64);

    ushort handle32 = smallValueBuffer.Push(magic32);
    smallValueBuffer.Get32(handle32).ShouldBe(magic32);
  }

  public void Replace32With32()
  {
    uint magic1 = 88567114u;
    uint magic2 = 351012214u;

    SmallValueBuffer<BufferSize4> smallValueBuffer = new();
    ushort handle = smallValueBuffer.Push(magic1);

    smallValueBuffer.Get32(smallValueBuffer.Replace(handle, magic2)).ShouldBe(magic2);
  }

  public void Replace32With64()
  {
    uint magic32 = 88567114u;
    ulong magic64 = 118712305386210uL;

    SmallValueBuffer<BufferSize4> smallValueBuffer = new();
    ushort handle = smallValueBuffer.Push(magic32);

    smallValueBuffer.Get64(smallValueBuffer.Replace(handle, magic64)).ShouldBe(magic64);
  }

  public void Replace32With64CausesOverflow()
  {
    uint magic1 = 88567114u;
    uint magic2 = 351012214u;
    uint magic3 = 146122128u;
    uint magic4 = 2171092154u;

    ulong magic64 = 118712305386210uL;

    SmallValueBuffer<BufferSize4> smallValueBuffer = new();
    ushort handle1 = smallValueBuffer.Push(magic1);
    smallValueBuffer.Push(magic2);
    smallValueBuffer.Push(magic3);
    smallValueBuffer.Push(magic4);

    smallValueBuffer.Get64(smallValueBuffer.Replace(handle1, magic64)).ShouldBe(magic64);
  }

  public void Replace64With32()
  {
    uint magic32 = 88567114u;
    ulong magic64 = 118712305386210uL;

    SmallValueBuffer<BufferSize4> smallValueBuffer = new();
    ushort handle = smallValueBuffer.Push(magic64);

    smallValueBuffer.Get32(smallValueBuffer.Replace(handle, magic32)).ShouldBe(magic32);
  }

  public void Replace64With64()
  {
    ulong magic1 = 1401612388342512uL;
    ulong magic2 = 118712305386210uL;

    SmallValueBuffer<BufferSize4> smallValueBuffer = new();
    ushort handle = smallValueBuffer.Push(magic1);

    smallValueBuffer.Get64(smallValueBuffer.Replace(handle, magic2)).ShouldBe(magic2);
  }
}
