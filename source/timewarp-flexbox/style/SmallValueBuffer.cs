#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Original C++ source: yoga/style/SmallValueBuffer.h
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
#endregion

#region Design
// - Stores values in a fixed-size uint array; wide (non-32-bit-fitting) elements are flagged in a bit array, and storage past the fixed size spills into an overflow.
#endregion

namespace TimeWarp.Flexbox;

internal class SmallValueBuffer<TBufferSize> where TBufferSize : IBufferSize
{
  private ushort Count;
  private readonly uint[] Buffer;
  private readonly BitArray WideElementsBitArray;
  private Overflow? StorageOverflow;

  public SmallValueBuffer()
  {
    int bufferSize = TBufferSize.Size;
    Buffer = new uint[bufferSize];
    WideElementsBitArray = new BitArray(bufferSize);
    Count = 0;
    StorageOverflow = null;
  }

  public SmallValueBuffer(SmallValueBuffer<TBufferSize> otherSmallValueBuffer)
  {
    ArgumentNullException.ThrowIfNull(otherSmallValueBuffer);

    int bufferSize = TBufferSize.Size;
    Count = otherSmallValueBuffer.Count;
    Buffer = new uint[bufferSize];
    Array.Copy(otherSmallValueBuffer.Buffer, Buffer, bufferSize);
    WideElementsBitArray = new BitArray(otherSmallValueBuffer.WideElementsBitArray);
    StorageOverflow = otherSmallValueBuffer.StorageOverflow is not null ? new Overflow(otherSmallValueBuffer.StorageOverflow) : null;
  }

  public ushort Push(uint value)
  {
    ushort index = Count++;

    if (index >= 4096)
    {
      throw new InvalidOperationException("SmallValueBuffer can only hold up to 4096 chunks");
    }

    if (index < Buffer.Length)
    {
      Buffer[index] = value;
      return index;
    }

    StorageOverflow ??= new Overflow();
    StorageOverflow.Buffer.Add(value);
    StorageOverflow.WideElements.Add(false);
    return index;
  }

  public ushort Push(ulong value)
  {
    uint lsb = (uint)(value & 0xFFFFFFFF);
    uint msb = (uint)(value >> 32);

    ushort lsbIndex = Push(lsb);
    ushort msbIndex = Push(msb);

    if (msbIndex >= 4096)
    {
      throw new InvalidOperationException("SmallValueBuffer can only hold up to 4096 chunks");
    }

    if (lsbIndex < Buffer.Length)
    {
      WideElementsBitArray[lsbIndex] = true;
    }
    else
    {
      StorageOverflow!.WideElements[lsbIndex - Buffer.Length] = true;
    }

    return lsbIndex;
  }

  public ushort Replace(ushort index, uint value)
  {
    if (index < Buffer.Length)
    {
      Buffer[index] = value;
    }
    else
    {
      int overflowIndex = index - Buffer.Length;
      if (StorageOverflow is null || overflowIndex >= StorageOverflow.Buffer.Count)
      {
        throw new ArgumentOutOfRangeException(nameof(index));
      }

      StorageOverflow.Buffer[overflowIndex] = value;
    }

    return index;
  }

  public ushort Replace(ushort index, ulong value)
  {
    bool isWide = index < WideElementsBitArray.Length
        ? WideElementsBitArray[index]
        : StorageOverflow!.WideElements[index - Buffer.Length];

    if (isWide)
    {
      uint lsb = (uint)(value & 0xFFFFFFFF);
      uint msb = (uint)(value >> 32);

      Replace(index, lsb);
      Replace((ushort)(index + 1), msb);
      return index;
    }
    else
    {
      return Push(value);
    }
  }

  public uint Get32(ushort index)
  {
    if (index < Buffer.Length)
    {
      return Buffer[index];
    }

    int overflowIndex = index - Buffer.Length;
    if (StorageOverflow is null || overflowIndex >= StorageOverflow.Buffer.Count)
    {
      throw new ArgumentOutOfRangeException(nameof(index));
    }

    return StorageOverflow.Buffer[overflowIndex];
  }

  public ulong Get64(ushort index)
  {
    uint lsb = Get32(index);
    uint msb = Get32((ushort)(index + 1));
    return ((ulong)msb << 32) | lsb;
  }

  private sealed class Overflow
  {
    public List<uint> Buffer { get; } = [];
    public List<bool> WideElements { get; } = [];

    public Overflow() { }

    public Overflow(Overflow otherOverflow)
    {
      Buffer = [.. otherOverflow.Buffer];
      WideElements = [.. otherOverflow.WideElements];
    }
  }
}

internal interface IBufferSize
{
  static abstract int Size { get; }
}

[System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1815:Override equals and operator equals on value types", Justification = "Marker type only used as generic argument")]
internal readonly struct BufferSize4 : IBufferSize
{
  public static int Size => 4;
}

[System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1815:Override equals and operator equals on value types", Justification = "Marker type only used as generic argument")]
internal readonly struct BufferSize8 : IBufferSize
{
  public static int Size => 8;
}

[System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1815:Override equals and operator equals on value types", Justification = "Marker type only used as generic argument")]
internal readonly struct BufferSize16 : IBufferSize
{
  public static int Size => 16;
}

internal class SmallValueBuffer : SmallValueBuffer<BufferSize4>
{
  public SmallValueBuffer() : base() { }

  public SmallValueBuffer(SmallValueBuffer otherSmallValueBuffer) : base(otherSmallValueBuffer) { }
}
