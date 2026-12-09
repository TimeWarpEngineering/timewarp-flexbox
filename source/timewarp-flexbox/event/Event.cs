#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Original C++ source: yoga/event/event.h, yoga/event/event.cpp
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
#endregion

namespace TimeWarp.Flexbox;

#region Enums

[OrdinalCount(4)]
internal enum LayoutType
{
  Layout = 0,

  Measure = 1,

  CachedLayout = 2,

  CachedMeasure = 3
}

[OrdinalCount(8)]
internal enum LayoutPassReason
{
  Initial = 0,

  AbsLayout = 1,

  Stretch = 2,

  MultilineStretch = 3,

  FlexLayout = 4,

  MeasureChild = 5,

  AbsMeasureChild = 6,

  FlexMeasure = 7
}

#endregion

#region LayoutPassReason Extensions

internal static class LayoutPassReasonExtensions
{
  public static string ToReasonString(this LayoutPassReason layoutPassReason) => layoutPassReason switch
  {
    LayoutPassReason.Initial => "initial",
    LayoutPassReason.AbsLayout => "abs_layout",
    LayoutPassReason.Stretch => "stretch",
    LayoutPassReason.MultilineStretch => "multiline_stretch",
    LayoutPassReason.FlexLayout => "flex_layout",
    LayoutPassReason.MeasureChild => "measure",
    LayoutPassReason.AbsMeasureChild => "abs_measure",
    LayoutPassReason.FlexMeasure => "flex_measure",
    _ => "unknown"
  };
}

#endregion

#region LayoutData

internal sealed class LayoutData
{
  public int Layouts { get; set; }

  public int Measures { get; set; }

  public uint MaxMeasureCache { get; set; }

  public int CachedLayouts { get; set; }

  public int CachedMeasures { get; set; }

  public int MeasureCallbacks { get; set; }

  private readonly int[] MeasureCallbackReasonsCount = new int[YogaEnums.OrdinalCount<LayoutPassReason>()];

  public int GetMeasureCallbackReasonCount(LayoutPassReason layoutPassReason) => MeasureCallbackReasonsCount[(int)layoutPassReason];

  public void IncrementMeasureCallbackReasonCount(LayoutPassReason layoutPassReason) => MeasureCallbackReasonsCount[(int)layoutPassReason]++;

  public LayoutData Copy()
  {
    LayoutData copyLayoutData = new()
    {
      Layouts = Layouts,
      Measures = Measures,
      MaxMeasureCache = MaxMeasureCache,
      CachedLayouts = CachedLayouts,
      CachedMeasures = CachedMeasures,
      MeasureCallbacks = MeasureCallbacks
    };
    Array.Copy(MeasureCallbackReasonsCount, copyLayoutData.MeasureCallbackReasonsCount, MeasureCallbackReasonsCount.Length);
    return copyLayoutData;
  }
}

#endregion

#region Event Types

internal enum EventType
{
  NodeAllocation,

  NodeDeallocation,

  NodeLayout,

  LayoutPassStart,

  LayoutPassEnd,

  MeasureCallbackStart,

  MeasureCallbackEnd,

  NodeBaselineStart,

  NodeBaselineEnd
}

#endregion

#region Event Data

internal interface IEventData
{
  EventType EventType { get; }
}

internal readonly record struct NodeAllocationEventData(Config? Config) : IEventData
{
  public EventType EventType => EventType.NodeAllocation;
}

internal readonly record struct NodeDeallocationEventData(Config? Config) : IEventData
{
  public EventType EventType => EventType.NodeDeallocation;
}

internal readonly record struct NodeLayoutEventData(LayoutType LayoutType) : IEventData
{
  public EventType EventType => EventType.NodeLayout;
}

internal readonly record struct LayoutPassStartEventData() : IEventData
{
  public EventType EventType => EventType.LayoutPassStart;
}

internal readonly record struct LayoutPassEndEventData(LayoutData? LayoutData) : IEventData
{
  public EventType EventType => EventType.LayoutPassEnd;
}

internal readonly record struct MeasureCallbackStartEventData() : IEventData
{
  public EventType EventType => EventType.MeasureCallbackStart;
}

internal readonly record struct MeasureCallbackEndEventData(
    float Width,
    MeasureMode WidthMeasureMode,
    float Height,
    MeasureMode HeightMeasureMode,
    float MeasuredWidth,
    float MeasuredHeight,
    LayoutPassReason LayoutPassReason) : IEventData
{
  public EventType EventType => EventType.MeasureCallbackEnd;
}

internal readonly record struct NodeBaselineStartEventData() : IEventData
{
  public EventType EventType => EventType.NodeBaselineStart;
}

internal readonly record struct NodeBaselineEndEventData() : IEventData
{
  public EventType EventType => EventType.NodeBaselineEnd;
}

#endregion

#region Event Publisher

internal delegate void EventSubscriber(object? node, EventType eventType, IEventData eventData);

internal static class YogaEvent
{
  private sealed class SubscriberNode
  {
    public EventSubscriber EventSubscriber { get; }
    public SubscriberNode? NextSubscriberNode { get; set; }

    public SubscriberNode(EventSubscriber eventSubscriber)
    {
      EventSubscriber = eventSubscriber;
    }
  }

  private static SubscriberNode? SubscribersSubscriberNode;
  private static readonly Lock SubscribersLock = new();

  public static void Subscribe(EventSubscriber eventSubscriber)
  {
    ArgumentNullException.ThrowIfNull(eventSubscriber);
    Push(new SubscriberNode(eventSubscriber));
  }

  public static void Reset()
  {
    lock (SubscribersLock)
    {
      SubscribersSubscriberNode = null;
    }
  }

  public static void PublishNodeAllocation(object node, Config? config)
  {
    Publish(node, EventType.NodeAllocation, new NodeAllocationEventData(config));
  }

  public static void PublishNodeDeallocation(object node, Config? config)
  {
    Publish(node, EventType.NodeDeallocation, new NodeDeallocationEventData(config));
  }

  public static void PublishNodeLayout(object node, LayoutType layoutType)
  {
    Publish(node, EventType.NodeLayout, new NodeLayoutEventData(layoutType));
  }

  public static void PublishLayoutPassStart(object node)
  {
    Publish(node, EventType.LayoutPassStart, new LayoutPassStartEventData());
  }

  public static void PublishLayoutPassEnd(object node, LayoutData? layoutData)
  {
    Publish(node, EventType.LayoutPassEnd, new LayoutPassEndEventData(layoutData));
  }

  public static void PublishMeasureCallbackStart(object node)
  {
    Publish(node, EventType.MeasureCallbackStart, new MeasureCallbackStartEventData());
  }

  public static void PublishMeasureCallbackEnd(
      object node,
      float width,
      MeasureMode widthMeasureMode,
      float height,
      MeasureMode heightMeasureMode,
      float measuredWidth,
      float measuredHeight,
      LayoutPassReason layoutPassReason)
  {
    Publish(node, EventType.MeasureCallbackEnd, new MeasureCallbackEndEventData(
        width, widthMeasureMode, height, heightMeasureMode,
        measuredWidth, measuredHeight, layoutPassReason));
  }

  public static void PublishNodeBaselineStart(object node)
  {
    Publish(node, EventType.NodeBaselineStart, new NodeBaselineStartEventData());
  }

  public static void PublishNodeBaselineEnd(object node)
  {
    Publish(node, EventType.NodeBaselineEnd, new NodeBaselineEndEventData());
  }

  public static void Publish(object? node, EventType eventType, IEventData eventData)
  {
    SubscriberNode? currentSubscriberNode;
    lock (SubscribersLock)
    {
      currentSubscriberNode = SubscribersSubscriberNode;
    }

    while (currentSubscriberNode is not null)
    {
      currentSubscriberNode.EventSubscriber(node, eventType, eventData);
      currentSubscriberNode = currentSubscriberNode.NextSubscriberNode;
    }
  }

  private static void Push(SubscriberNode newSubscriberNode)
  {
    lock (SubscribersLock)
    {
      newSubscriberNode.NextSubscriberNode = SubscribersSubscriberNode;
      SubscribersSubscriberNode = newSubscriberNode;
    }
  }

  internal static int SubscriberCount
  {
    get
    {
      int count = 0;
      lock (SubscribersLock)
      {
        SubscriberNode? currentSubscriberNode = SubscribersSubscriberNode;
        while (currentSubscriberNode is not null)
        {
          count++;
          currentSubscriberNode = currentSubscriberNode.NextSubscriberNode;
        }
      }

      return count;
    }
  }
}

#endregion
