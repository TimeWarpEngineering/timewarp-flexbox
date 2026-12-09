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
// - Version increments on every layout-affecting change so moving a node to another config can dirty its cached layout.
// - CloneNode returns the callback result or null; the default YGNodeClone behavior is not implemented here.
#endregion

namespace TimeWarp.Flexbox;

public delegate object? CloneNodeFunc(object oldNode, object? owner, int childIndex);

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
  private CloneNodeFunc? CallbackCloneNodeFunc;
  private YogaLogHandler? YogaLogHandler;

  [TypeStemIdentifier("Public Yoga API name; renaming it would break consumers")]
  public static Config Default { get; } = new();

  public Config()
  {
    YogaLogHandler = null;
  }

  public Config(YogaLogHandler? yogaLogHandler)
  {
    YogaLogHandler = yogaLogHandler;
  }

  #region UseWebDefaults

  public bool UseWebDefaults { get; set; }

  #endregion

  #region Experimental Features

  public void SetExperimentalFeatureEnabled(ExperimentalFeature experimentalFeature, bool enabled)
  {
    if (IsExperimentalFeatureEnabled(experimentalFeature) != enabled)
    {
      EnabledExperiments = EnabledExperiments.Set(experimentalFeature, enabled);
      Version++;
    }
  }

  public bool IsExperimentalFeatureEnabled(ExperimentalFeature experimentalFeature)
  {
    return EnabledExperiments.Test(experimentalFeature);
  }

  [TypeStemIdentifier("Public Yoga API name; renaming it would break consumers")]
  public ExperimentalFeatureSet EnabledExperiments { get; private set; }

  #endregion

  #region Errata

  public void SetErrata(Errata errata)
  {
    if (Errata != errata)
    {
      Errata = errata;
      Version++;
    }
  }

  public void AddErrata(Errata errata)
  {
    if (!HasErrata(errata))
    {
      Errata |= errata;
      Version++;
    }
  }

  public void RemoveErrata(Errata errata)
  {
    if (HasErrata(errata))
    {
      Errata &= ~errata;
      Version++;
    }
  }

  public Errata Errata { get; private set; } = Errata.None;

  public bool HasErrata(Errata errata)
  {
    return (Errata & errata) != Errata.None;
  }

  #endregion

  #region Point Scale Factor

  public float PointScaleFactor
  {
    get;
    set
    {
      YogaAssert.Assert(this, value >= 0.0f, "Scale factor should not be less than zero");

      if (!field.Equals(value))
      {
        field = value;
        Version++;
      }
    }
  } = 1.0f;

  #endregion

  #region Context

  public object? Context { get; set; }

  #endregion

  #region Version

  public uint Version { get; private set; }

  #endregion

  #region Logger

  public void SetLogger(YogaLogHandler? yogaLogHandler)
  {
    YogaLogHandler = yogaLogHandler;
  }

  public void Log(object? node, LogLevel logLevel, string message)
  {
    if (YogaLogHandler is not null)
    {
      YogaLogHandler(node ?? this, logLevel, message);
    }
    else
    {
      YogaLog.DefaultLog(node ?? this, logLevel, message);
    }
  }

  #endregion

  #region Clone Node Callback

  public void SetCloneNodeCallback(CloneNodeFunc? cloneNodeFunc)
  {
    CallbackCloneNodeFunc = cloneNodeFunc;
  }

  public object? CloneNode(object node, object? owner, int childIndex)
  {
    object? clone = null;
    if (CallbackCloneNodeFunc is not null)
    {
      clone = CallbackCloneNodeFunc(node, owner, childIndex);
    }

    return clone;
  }

  #endregion

  #region Static Methods

  public static bool ConfigUpdateInvalidatesLayout(Config oldConfig, Config newConfig)
  {
    ArgumentNullException.ThrowIfNull(oldConfig);
    ArgumentNullException.ThrowIfNull(newConfig);

    return oldConfig.Errata != newConfig.Errata ||
           oldConfig.EnabledExperiments != newConfig.EnabledExperiments ||
           !oldConfig.PointScaleFactor.Equals(newConfig.PointScaleFactor) ||
           oldConfig.UseWebDefaults != newConfig.UseWebDefaults;
  }

  #endregion
}
