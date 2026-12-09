#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Tests for Event system
// Original C++ source: tests/EventsTest.cpp
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
#endregion

namespace TimeWarp.Flexbox.Tests.YogaEvents;

/// <summary>
/// Tests for the event system.
/// </summary>
/// <remarks>
/// These tests are ported from the C++ EventsTest.cpp.
/// Since we don't have a full Node implementation yet, some tests
/// are adapted to test the event infrastructure directly.
/// </remarks>
public sealed class EventTests : IDisposable
{
  private readonly List<RecordedEvent> _events = [];

  public EventTests()
  {
    YogaEvent.Subscribe(RecordEvent);
  }

  public void Dispose()
  {
    YogaEvent.Reset();
    _events.Clear();
  }

  private void RecordEvent(object? node, EventType eventType, IEventData eventData)
  {
    _events.Add(new RecordedEvent(node, eventType, eventData));
  }

  private RecordedEvent LastRecordedEvent => _events[^1];

  #region Helper Types

  private sealed record RecordedEvent(object? Node, EventType EventType, IEventData EventData);

  /// <summary>
  /// Mock node for testing events without full Node implementation.
  /// </summary>
  private sealed class MockNode
  {
    public TimeWarp.Flexbox.Config? Config { get; init; }
  }

  #endregion

  #region Subscribe and Reset Tests

  public void ResetShouldRemoveAllSubscribers()
  {
    YogaEvent.Reset();

    // Verify no events are received after reset
    MockNode mockNode = new();
    int countBefore = _events.Count;
    YogaEvent.PublishNodeAllocation(mockNode, null);
    _events.Count.ShouldBe(countBefore); // No new events since subscriber was removed

    // Re-subscribe for other tests
    YogaEvent.Subscribe(RecordEvent);
  }

  public void MultipleSubscribersShouldAllReceiveEvents()
  {
    int subscriber2Count = 0;
    int subscriber3Count = 0;

    YogaEvent.Subscribe((_, _, _) => subscriber2Count++);
    YogaEvent.Subscribe((_, _, _) => subscriber3Count++);

    MockNode mockNode = new();
    YogaEvent.PublishNodeAllocation(mockNode, null);

    // Original subscriber
    _events.Count.ShouldBe(1);
    // Additional subscribers
    subscriber2Count.ShouldBe(1);
    subscriber3Count.ShouldBe(1);
  }

  #endregion

  #region NodeAllocation Event Tests

  public void PublishNodeAllocationShouldPublishEvent()
  {
    MockNode mockNode = new();
    TimeWarp.Flexbox.Config config = new();

    YogaEvent.PublishNodeAllocation(mockNode, config);

    _events.Count.ShouldBeGreaterThan(0);
    LastRecordedEvent.Node.ShouldBeSameAs(mockNode);
    LastRecordedEvent.EventType.ShouldBe(EventType.NodeAllocation);
  }

  public void NodeAllocationEventShouldContainConfig()
  {
    TimeWarp.Flexbox.Config config = new();
    MockNode mockNode = new() { Config = config };

    YogaEvent.PublishNodeAllocation(mockNode, config);

    LastRecordedEvent.EventData.ShouldBeOfType<NodeAllocationEventData>();
    NodeAllocationEventData nodeAllocationEventData = (NodeAllocationEventData)LastRecordedEvent.EventData;
    nodeAllocationEventData.Config.ShouldBeSameAs(config);
  }

  public void NodeAllocationEventShouldAllowNullConfig()
  {
    MockNode mockNode = new();

    YogaEvent.PublishNodeAllocation(mockNode, null);

    NodeAllocationEventData nodeAllocationEventData = (NodeAllocationEventData)LastRecordedEvent.EventData;
    nodeAllocationEventData.Config.ShouldBeNull();
  }

  #endregion

  #region NodeDeallocation Event Tests

  public void PublishNodeDeallocationShouldPublishEvent()
  {
    MockNode mockNode = new();
    TimeWarp.Flexbox.Config config = new();

    YogaEvent.PublishNodeDeallocation(mockNode, config);

    LastRecordedEvent.Node.ShouldBeSameAs(mockNode);
    LastRecordedEvent.EventType.ShouldBe(EventType.NodeDeallocation);
  }

  public void NodeDeallocationEventShouldContainConfig()
  {
    TimeWarp.Flexbox.Config config = new();
    MockNode mockNode = new() { Config = config };

    YogaEvent.PublishNodeDeallocation(mockNode, config);

    NodeDeallocationEventData nodeDeallocationEventData = (NodeDeallocationEventData)LastRecordedEvent.EventData;
    nodeDeallocationEventData.Config.ShouldBeSameAs(config);
  }

  #endregion

  #region NodeLayout Event Tests

  public void PublishNodeLayoutShouldPublishEvent()
  {
    MockNode mockNode = new();

    YogaEvent.PublishNodeLayout(mockNode, LayoutType.Layout);

    LastRecordedEvent.Node.ShouldBeSameAs(mockNode);
    LastRecordedEvent.EventType.ShouldBe(EventType.NodeLayout);
  }

  public void NodeLayoutEventShouldContainLayoutType()
  {
    MockNode mockNode = new();

    YogaEvent.PublishNodeLayout(mockNode, LayoutType.Measure);

    NodeLayoutEventData nodeLayoutEventData = (NodeLayoutEventData)LastRecordedEvent.EventData;
    nodeLayoutEventData.LayoutType.ShouldBe(LayoutType.Measure);
  }

  public void NodeLayoutEventShouldDistinguishCachedOperations()
  {
    MockNode mockNode = new();

    YogaEvent.PublishNodeLayout(mockNode, LayoutType.CachedLayout);
    NodeLayoutEventData cachedLayoutNodeLayoutEventData = (NodeLayoutEventData)LastRecordedEvent.EventData;
    cachedLayoutNodeLayoutEventData.LayoutType.ShouldBe(LayoutType.CachedLayout);

    YogaEvent.PublishNodeLayout(mockNode, LayoutType.CachedMeasure);
    NodeLayoutEventData cachedMeasureNodeLayoutEventData = (NodeLayoutEventData)LastRecordedEvent.EventData;
    cachedMeasureNodeLayoutEventData.LayoutType.ShouldBe(LayoutType.CachedMeasure);
  }

  #endregion

  #region LayoutPassStart Event Tests

  public void PublishLayoutPassStartShouldPublishEvent()
  {
    MockNode mockNode = new();

    YogaEvent.PublishLayoutPassStart(mockNode);

    LastRecordedEvent.Node.ShouldBeSameAs(mockNode);
    LastRecordedEvent.EventType.ShouldBe(EventType.LayoutPassStart);
  }

  public void LayoutPassStartEventDataShouldHaveCorrectType()
  {
    MockNode mockNode = new();

    YogaEvent.PublishLayoutPassStart(mockNode);

    LastRecordedEvent.EventData.ShouldBeOfType<LayoutPassStartEventData>();
    LastRecordedEvent.EventData.EventType.ShouldBe(EventType.LayoutPassStart);
  }

  #endregion

  #region LayoutPassEnd Event Tests

  public void PublishLayoutPassEndShouldPublishEvent()
  {
    MockNode mockNode = new();
    LayoutData layoutData = new();

    YogaEvent.PublishLayoutPassEnd(mockNode, layoutData);

    LastRecordedEvent.Node.ShouldBeSameAs(mockNode);
    LastRecordedEvent.EventType.ShouldBe(EventType.LayoutPassEnd);
  }

  public void LayoutPassEndEventShouldContainLayoutData()
  {
    MockNode mockNode = new();
    LayoutData layoutData = new()
    {
      Layouts = 5,
      Measures = 10,
      CachedLayouts = 2,
      CachedMeasures = 3,
      MaxMeasureCache = 15
    };

    YogaEvent.PublishLayoutPassEnd(mockNode, layoutData);

    LayoutPassEndEventData layoutPassEndEventData = (LayoutPassEndEventData)LastRecordedEvent.EventData;
    layoutPassEndEventData.LayoutData.ShouldNotBeNull();
    layoutPassEndEventData.LayoutData!.Layouts.ShouldBe(5);
    layoutPassEndEventData.LayoutData.Measures.ShouldBe(10);
    layoutPassEndEventData.LayoutData.CachedLayouts.ShouldBe(2);
    layoutPassEndEventData.LayoutData.CachedMeasures.ShouldBe(3);
    layoutPassEndEventData.LayoutData.MaxMeasureCache.ShouldBe(15u);
  }

  public void LayoutPassEndEventShouldAllowNullLayoutData()
  {
    MockNode mockNode = new();

    YogaEvent.PublishLayoutPassEnd(mockNode, null);

    LayoutPassEndEventData layoutPassEndEventData = (LayoutPassEndEventData)LastRecordedEvent.EventData;
    layoutPassEndEventData.LayoutData.ShouldBeNull();
  }

  #endregion

  #region MeasureCallback Event Tests

  public void PublishMeasureCallbackStartShouldPublishEvent()
  {
    MockNode mockNode = new();

    YogaEvent.PublishMeasureCallbackStart(mockNode);

    LastRecordedEvent.Node.ShouldBeSameAs(mockNode);
    LastRecordedEvent.EventType.ShouldBe(EventType.MeasureCallbackStart);
  }

  public void PublishMeasureCallbackEndShouldPublishEvent()
  {
    MockNode mockNode = new();

    YogaEvent.PublishMeasureCallbackEnd(
        mockNode,
        width: 100.0f,
        widthMeasureMode: MeasureMode.Exactly,
        height: 200.0f,
        heightMeasureMode: MeasureMode.AtMost,
        measuredWidth: 100.0f,
        measuredHeight: 150.0f,
        layoutPassReason: LayoutPassReason.Initial);

    LastRecordedEvent.Node.ShouldBeSameAs(mockNode);
    LastRecordedEvent.EventType.ShouldBe(EventType.MeasureCallbackEnd);
  }

  public void MeasureCallbackEndEventShouldContainMeasurementData()
  {
    MockNode mockNode = new();

    YogaEvent.PublishMeasureCallbackEnd(
        mockNode,
        width: 100.0f,
        widthMeasureMode: MeasureMode.Exactly,
        height: 200.0f,
        heightMeasureMode: MeasureMode.AtMost,
        measuredWidth: 100.0f,
        measuredHeight: 150.0f,
        layoutPassReason: LayoutPassReason.FlexMeasure);

    MeasureCallbackEndEventData measureCallbackEndEventData = (MeasureCallbackEndEventData)LastRecordedEvent.EventData;
    measureCallbackEndEventData.Width.ShouldBe(100.0f);
    measureCallbackEndEventData.WidthMeasureMode.ShouldBe(MeasureMode.Exactly);
    measureCallbackEndEventData.Height.ShouldBe(200.0f);
    measureCallbackEndEventData.HeightMeasureMode.ShouldBe(MeasureMode.AtMost);
    measureCallbackEndEventData.MeasuredWidth.ShouldBe(100.0f);
    measureCallbackEndEventData.MeasuredHeight.ShouldBe(150.0f);
    measureCallbackEndEventData.LayoutPassReason.ShouldBe(LayoutPassReason.FlexMeasure);
  }

  #endregion

  #region NodeBaseline Event Tests

  public void PublishNodeBaselineStartShouldPublishEvent()
  {
    MockNode mockNode = new();

    YogaEvent.PublishNodeBaselineStart(mockNode);

    LastRecordedEvent.Node.ShouldBeSameAs(mockNode);
    LastRecordedEvent.EventType.ShouldBe(EventType.NodeBaselineStart);
  }

  public void PublishNodeBaselineEndShouldPublishEvent()
  {
    MockNode mockNode = new();

    YogaEvent.PublishNodeBaselineEnd(mockNode);

    LastRecordedEvent.Node.ShouldBeSameAs(mockNode);
    LastRecordedEvent.EventType.ShouldBe(EventType.NodeBaselineEnd);
  }

  #endregion

  #region LayoutData Tests

  public void LayoutDataCopyShouldCreateIndependentCopy()
  {
    LayoutData originalLayoutData = new()
    {
      Layouts = 5,
      Measures = 10,
      CachedLayouts = 2,
      CachedMeasures = 3,
      MaxMeasureCache = 15,
      MeasureCallbacks = 7
    };
    originalLayoutData.IncrementMeasureCallbackReasonCount(LayoutPassReason.Initial);
    originalLayoutData.IncrementMeasureCallbackReasonCount(LayoutPassReason.FlexLayout);

    LayoutData copyLayoutData = originalLayoutData.Copy();

    // Verify values are copied
    copyLayoutData.Layouts.ShouldBe(5);
    copyLayoutData.Measures.ShouldBe(10);
    copyLayoutData.CachedLayouts.ShouldBe(2);
    copyLayoutData.CachedMeasures.ShouldBe(3);
    copyLayoutData.MaxMeasureCache.ShouldBe(15u);
    copyLayoutData.MeasureCallbacks.ShouldBe(7);
    copyLayoutData.GetMeasureCallbackReasonCount(LayoutPassReason.Initial).ShouldBe(1);
    copyLayoutData.GetMeasureCallbackReasonCount(LayoutPassReason.FlexLayout).ShouldBe(1);

    // Verify independence
    originalLayoutData.Layouts = 100;
    copyLayoutData.Layouts.ShouldBe(5);

    originalLayoutData.IncrementMeasureCallbackReasonCount(LayoutPassReason.Initial);
    copyLayoutData.GetMeasureCallbackReasonCount(LayoutPassReason.Initial).ShouldBe(1);
  }

  public void LayoutDataMeasureCallbackReasonCountsShouldBeIndependent()
  {
    LayoutData layoutData = new();

    layoutData.IncrementMeasureCallbackReasonCount(LayoutPassReason.Initial);
    layoutData.IncrementMeasureCallbackReasonCount(LayoutPassReason.Initial);
    layoutData.IncrementMeasureCallbackReasonCount(LayoutPassReason.Stretch);

    layoutData.GetMeasureCallbackReasonCount(LayoutPassReason.Initial).ShouldBe(2);
    layoutData.GetMeasureCallbackReasonCount(LayoutPassReason.Stretch).ShouldBe(1);
    layoutData.GetMeasureCallbackReasonCount(LayoutPassReason.FlexLayout).ShouldBe(0);
  }

  #endregion

  #region LayoutPassReason Extension Tests

  public void LayoutPassReasonToReasonStringShouldReturnCorrectValues()
  {
    LayoutPassReason.Initial.ToReasonString().ShouldBe("initial");
    LayoutPassReason.AbsLayout.ToReasonString().ShouldBe("abs_layout");
    LayoutPassReason.Stretch.ToReasonString().ShouldBe("stretch");
    LayoutPassReason.MultilineStretch.ToReasonString().ShouldBe("multiline_stretch");
    LayoutPassReason.FlexLayout.ToReasonString().ShouldBe("flex_layout");
    LayoutPassReason.MeasureChild.ToReasonString().ShouldBe("measure");
    LayoutPassReason.AbsMeasureChild.ToReasonString().ShouldBe("abs_measure");
    LayoutPassReason.FlexMeasure.ToReasonString().ShouldBe("flex_measure");
  }

  public void LayoutPassReasonToReasonStringShouldReturnUnknownForInvalidValue()
  {
    LayoutPassReason invalidLayoutPassReason = (LayoutPassReason)999;
    invalidLayoutPassReason.ToReasonString().ShouldBe("unknown");
  }

  #endregion

  #region LayoutType Tests

  public void LayoutTypeShouldHaveCorrectValues()
  {
    ((int)LayoutType.Layout).ShouldBe(0);
    ((int)LayoutType.Measure).ShouldBe(1);
    ((int)LayoutType.CachedLayout).ShouldBe(2);
    ((int)LayoutType.CachedMeasure).ShouldBe(3);
  }

  #endregion

  #region EventType Tests

  public void AllEventDataTypesShouldReturnCorrectEventType()
  {
    new NodeAllocationEventData(null).EventType.ShouldBe(EventType.NodeAllocation);
    new NodeDeallocationEventData(null).EventType.ShouldBe(EventType.NodeDeallocation);
    new NodeLayoutEventData(LayoutType.Layout).EventType.ShouldBe(EventType.NodeLayout);
    new LayoutPassStartEventData().EventType.ShouldBe(EventType.LayoutPassStart);
    new LayoutPassEndEventData(null).EventType.ShouldBe(EventType.LayoutPassEnd);
    new MeasureCallbackStartEventData().EventType.ShouldBe(EventType.MeasureCallbackStart);
    new MeasureCallbackEndEventData(0, MeasureMode.Undefined, 0, MeasureMode.Undefined, 0, 0, LayoutPassReason.Initial).EventType.ShouldBe(EventType.MeasureCallbackEnd);
    new NodeBaselineStartEventData().EventType.ShouldBe(EventType.NodeBaselineStart);
    new NodeBaselineEndEventData().EventType.ShouldBe(EventType.NodeBaselineEnd);
  }

  #endregion

  #region Thread Safety Tests (Basic)

  public void ConcurrentPublishShouldNotThrow()
  {
    int eventCount = 0;
    object lockObj = new();

    YogaEvent.Subscribe((_, _, _) =>
    {
      lock (lockObj)
      {
        eventCount++;
      }
    });

    MockNode[] nodes = [.. Enumerable.Range(0, 10).Select(_ => new MockNode())];

    // Publish events concurrently from multiple threads
    Parallel.ForEach(nodes, node =>
    {
      YogaEvent.PublishNodeAllocation(node, null);
      YogaEvent.PublishNodeLayout(node, LayoutType.Layout);
      YogaEvent.PublishNodeDeallocation(node, null);
    });

    // Each node publishes 3 events, 10 nodes = 30 events per subscriber
    // We have 2 subscribers (original + this one)
    eventCount.ShouldBe(30);
  }

  #endregion
}
