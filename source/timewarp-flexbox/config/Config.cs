#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Original C++ source: yoga/config/Config.h, yoga/config/Config.cpp
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
#endregion

#region Design
// - Ports yoga/config/Config.h. One config may be shared by many nodes or set per node.
// - C++ Config derives from the empty YGConfig tag struct for the C API; one C# type serves both so no base type exists.
// - UseWebDefaults makes new nodes use web flexbox style defaults instead of Yoga's (Column direction, Relative position).
// - Errata is a bitmask trading W3C conformance for compatibility with layouts built against earlier Yoga; the default is full conformance.
// - PointScaleFactor is the density of the rounding grid for final layout values (for example the display pixel); 0 disables rounding and negative values are fatal.
// - Settings are fixed at construction. Node.SetConfig compares layout settings before reusing cached results.
// - CloneNode returns the callback result or null; the default YGNodeClone behavior is not implemented here.
#endregion

namespace TimeWarp.Flexbox;

public delegate Node? CloneNodeFunc(Node oldNode, Node? ownerNode, int childIndex);

public readonly struct ExperimentalFeatureSet : IEquatable<ExperimentalFeatureSet>
{
  private readonly int Bits;

  public ExperimentalFeatureSet()
  {
    Bits = 0;
  }

  private ExperimentalFeatureSet(int bits)
  {
    Bits = bits;
  }

  public bool Test(ExperimentalFeature experimentalFeature)
  {
    return (Bits & (1 << (int)experimentalFeature)) != 0;
  }

  public ExperimentalFeatureSet Set(ExperimentalFeature experimentalFeature, bool value)
  {
    if (value)
    {
      return new ExperimentalFeatureSet(Bits | (1 << (int)experimentalFeature));
    }
    else
    {
      return new ExperimentalFeatureSet(Bits & ~(1 << (int)experimentalFeature));
    }
  }

  public bool Equals(ExperimentalFeatureSet other) => Bits == other.Bits;

  public override bool Equals(object? obj) => obj is ExperimentalFeatureSet otherExperimentalFeatureSet && Equals(otherExperimentalFeatureSet);

  public override int GetHashCode() => Bits.GetHashCode();

  public static bool operator ==(ExperimentalFeatureSet leftExperimentalFeatureSet, ExperimentalFeatureSet rightExperimentalFeatureSet) => leftExperimentalFeatureSet.Equals(rightExperimentalFeatureSet);

  public static bool operator !=(ExperimentalFeatureSet leftExperimentalFeatureSet, ExperimentalFeatureSet rightExperimentalFeatureSet) => !leftExperimentalFeatureSet.Equals(rightExperimentalFeatureSet);
}

public sealed class Config
{
  [TypeStemIdentifier("Public Yoga API name; renaming it would break consumers")]
  public static Config Default { get; } = new();

  public Config() { }

  public Config(YogaLogHandler? yogaLogHandler)
  {
    YogaLogHandler = yogaLogHandler;
  }

  public bool UseWebDefaults { get; init; }

  [TypeStemIdentifier("Public Yoga API name; renaming it would break consumers")]
  public ExperimentalFeatureSet EnabledExperiments { get; init; }

  public bool IsExperimentalFeatureEnabled(ExperimentalFeature experimentalFeature) =>
    EnabledExperiments.Test(experimentalFeature);

  public Errata Errata { get; init; } = Errata.None;

  public bool HasErrata(Errata errata) => (Errata & errata) != Errata.None;

  public float PointScaleFactor
  {
    get;
    init
    {
      YogaAssert.Assert(this, value >= 0.0f, "Scale factor should not be less than zero");
      field = value;
    }
  } = 1.0f;

  public object? Context { get; init; }

  public YogaLogHandler? YogaLogHandler { get; init; }

  public void Log(Node? node, LogLevel logLevel, string message)
  {
    if (YogaLogHandler is null)
    {
      YogaLog.DefaultLog(logLevel, message);
    }
    else
    {
      YogaLogHandler(this, node, logLevel, message);
    }
  }

  public CloneNodeFunc? CloneNodeFunc { get; init; }

  public Node? CloneNode(Node node, Node? ownerNode, int childIndex) =>
    CloneNodeFunc?.Invoke(node, ownerNode, childIndex);

  public static bool ConfigUpdateInvalidatesLayout(Config oldConfig, Config newConfig)
  {
    ArgumentNullException.ThrowIfNull(oldConfig);
    ArgumentNullException.ThrowIfNull(newConfig);

    return oldConfig.Errata != newConfig.Errata ||
           oldConfig.EnabledExperiments != newConfig.EnabledExperiments ||
           !oldConfig.PointScaleFactor.Equals(newConfig.PointScaleFactor) ||
           oldConfig.UseWebDefaults != newConfig.UseWebDefaults;
  }
}
