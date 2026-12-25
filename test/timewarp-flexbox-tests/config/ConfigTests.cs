#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Tests for Config class
// Original C++ source: tests/YGConfigTest.cpp
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
#endregion

namespace TimeWarp.Flexbox.Tests.Config;

using FlexNode = TimeWarp.Flexbox.Node;

public class ConfigTests
{
  #region Default Values Tests

  public void NewConfigShouldHaveDefaultErrataNone()
  {
    TimeWarp.Flexbox.Config config = new();
    config.Errata.ShouldBe(Errata.None);
  }

  public void NewConfigShouldHaveDefaultPointScaleFactorOne()
  {
    TimeWarp.Flexbox.Config config = new();
    config.PointScaleFactor.ShouldBe(1.0f);
  }

  public void NewConfigShouldHaveDefaultUseWebDefaultsFalse()
  {
    TimeWarp.Flexbox.Config config = new();
    config.UseWebDefaults.ShouldBeFalse();
  }

  public void NewConfigShouldHaveNullContext()
  {
    TimeWarp.Flexbox.Config config = new();
    config.Context.ShouldBeNull();
  }

  #endregion

  #region UseWebDefaults Tests

  public void SetUseWebDefaultsShouldUpdateValue()
  {
    TimeWarp.Flexbox.Config config = new() { UseWebDefaults = true };
    config.UseWebDefaults.ShouldBeTrue();
  }

  #endregion

  #region Errata Tests

  public void SetErrataShouldUpdateValue()
  {
    TimeWarp.Flexbox.Config config = new() { Errata = Errata.StretchFlexBasis };
    config.Errata.ShouldBe(Errata.StretchFlexBasis);
  }

  public void HasErrataShouldReturnTrueWhenFlagIsSet()
  {
    TimeWarp.Flexbox.Config config = new() { Errata = Errata.StretchFlexBasis };
    config.HasErrata(Errata.StretchFlexBasis).ShouldBeTrue();
  }

  public void HasErrataShouldReturnFalseWhenFlagIsNotSet()
  {
    TimeWarp.Flexbox.Config config = new() { Errata = Errata.StretchFlexBasis };
    config.HasErrata(Errata.AbsolutePercentAgainstInnerSize).ShouldBeFalse();
  }

  public void HasErrataShouldWorkWithMultipleFlags()
  {
    TimeWarp.Flexbox.Config config = new() { Errata = Errata.StretchFlexBasis | Errata.AbsolutePercentAgainstInnerSize };
    config.HasErrata(Errata.StretchFlexBasis | Errata.AbsolutePercentAgainstInnerSize).ShouldBeTrue();
  }

  #endregion

  #region PointScaleFactor Tests

  public void SetPointScaleFactorShouldUpdateValue()
  {
    TimeWarp.Flexbox.Config config = new() { PointScaleFactor = 2.0f };
    config.PointScaleFactor.ShouldBe(2.0f);
  }

  public void SetPointScaleFactorZeroShouldBeAllowed()
  {
    TimeWarp.Flexbox.Config config = new() { PointScaleFactor = 0.0f };
    config.PointScaleFactor.ShouldBe(0.0f);
  }

  public void SetPointScaleFactorNegativeShouldThrow()
  {
    Should.Throw<YogaAssertException>(() => new TimeWarp.Flexbox.Config { PointScaleFactor = -1.0f });
  }

  #endregion

  #region Experimental Features Tests

  public void ExperimentalFeaturesShouldBeDisabledByDefault()
  {
    TimeWarp.Flexbox.Config config = new();
    config.IsExperimentalFeatureEnabled(ExperimentalFeature.WebFlexBasis).ShouldBeFalse();
  }

  public void SetExperimentalFeatureEnabledShouldEnableFeature()
  {
    TimeWarp.Flexbox.Config config = new() { EnabledExperiments = new ExperimentalFeatureSet().Set(ExperimentalFeature.WebFlexBasis, true) };
    config.IsExperimentalFeatureEnabled(ExperimentalFeature.WebFlexBasis).ShouldBeTrue();
  }

  public void EnabledExperimentsShouldReturnCorrectSet()
  {
    TimeWarp.Flexbox.Config config = new() { EnabledExperiments = new ExperimentalFeatureSet().Set(ExperimentalFeature.WebFlexBasis, true) };
    ExperimentalFeatureSet experimentalFeatureSet = config.EnabledExperiments;
    experimentalFeatureSet.Test(ExperimentalFeature.WebFlexBasis).ShouldBeTrue();
  }

  #endregion

  #region Context Tests

  public void SetContextShouldStoreValue()
  {
    object context = new();
    TimeWarp.Flexbox.Config config = new() { Context = context };
    config.Context.ShouldBeSameAs(context);
  }

  #endregion

  #region Clone Node Callback Tests

  public void CloneNodeShouldPassCorrectParameters()
  {
    FlexNode originalNode = new();
    FlexNode ownerNode = new();
    FlexNode clonedNode = new();
    TimeWarp.Flexbox.Config config = new()
    {
      CloneNodeFunc = (node, parentNode, index) =>
      {
        node.ShouldBeSameAs(originalNode);
        parentNode.ShouldBeSameAs(ownerNode);
        index.ShouldBe(5);
        return clonedNode;
      }
    };

    config.CloneNode(originalNode, ownerNode, 5).ShouldBeSameAs(clonedNode);
  }

  public void CloneNodeShouldReturnNullWhenCallbackReturnsNull()
  {
    TimeWarp.Flexbox.Config config = new() { CloneNodeFunc = (_, _, _) => null };
    config.CloneNode(new FlexNode(), null, 0).ShouldBeNull();
  }

  public void CloneNodeWithoutCallbackShouldReturnNull()
  {
    TimeWarp.Flexbox.Config config = new();
    config.CloneNode(new FlexNode(), null, 0).ShouldBeNull();
  }

  #endregion

  #region ConfigUpdateInvalidatesLayout Tests

  public void ConfigUpdateInvalidatesLayoutShouldReturnFalseForIdenticalConfigs()
  {
    TimeWarp.Flexbox.Config firstConfig = new();
    TimeWarp.Flexbox.Config secondConfig = new();

    TimeWarp.Flexbox.Config.ConfigUpdateInvalidatesLayout(firstConfig, secondConfig).ShouldBeFalse();
  }

  public void ConfigUpdateInvalidatesLayoutShouldReturnTrueWhenErrataChanges()
  {
    TimeWarp.Flexbox.Config firstConfig = new();
    TimeWarp.Flexbox.Config secondConfig = new() { Errata = Errata.StretchFlexBasis };

    TimeWarp.Flexbox.Config.ConfigUpdateInvalidatesLayout(firstConfig, secondConfig).ShouldBeTrue();
  }

  public void ConfigUpdateInvalidatesLayoutShouldReturnTrueWhenExperimentalFeaturesChange()
  {
    TimeWarp.Flexbox.Config firstConfig = new();
    TimeWarp.Flexbox.Config secondConfig = new() { EnabledExperiments = new ExperimentalFeatureSet().Set(ExperimentalFeature.WebFlexBasis, true) };

    TimeWarp.Flexbox.Config.ConfigUpdateInvalidatesLayout(firstConfig, secondConfig).ShouldBeTrue();
  }

  public void ConfigUpdateInvalidatesLayoutShouldReturnTrueWhenPointScaleFactorChanges()
  {
    TimeWarp.Flexbox.Config firstConfig = new();
    TimeWarp.Flexbox.Config secondConfig = new() { PointScaleFactor = 2.0f };

    TimeWarp.Flexbox.Config.ConfigUpdateInvalidatesLayout(firstConfig, secondConfig).ShouldBeTrue();
  }

  public void ConfigUpdateInvalidatesLayoutShouldReturnTrueWhenUseWebDefaultsChanges()
  {
    TimeWarp.Flexbox.Config firstConfig = new();
    TimeWarp.Flexbox.Config secondConfig = new() { UseWebDefaults = true };

    TimeWarp.Flexbox.Config.ConfigUpdateInvalidatesLayout(firstConfig, secondConfig).ShouldBeTrue();
  }

  public void ConfigUpdateInvalidatesLayoutShouldIgnoreContextChanges()
  {
    TimeWarp.Flexbox.Config firstConfig = new();
    TimeWarp.Flexbox.Config secondConfig = new() { Context = new object() };

    TimeWarp.Flexbox.Config.ConfigUpdateInvalidatesLayout(firstConfig, secondConfig).ShouldBeFalse();
  }

  #endregion

  #region Default Config Tests

  public void DefaultConfigShouldExist()
  {
    TimeWarp.Flexbox.Config.Default.ShouldNotBeNull();
  }

  public void DefaultConfigShouldBeSingleton()
  {
    TimeWarp.Flexbox.Config firstConfig = TimeWarp.Flexbox.Config.Default;
    TimeWarp.Flexbox.Config secondConfig = TimeWarp.Flexbox.Config.Default;
    firstConfig.ShouldBeSameAs(secondConfig);
  }

  #endregion

  #region Logger Tests

  public void ReplacingConfigShouldRouteLogsToNewLogger()
  {
    FlexNode node = new();
    TimeWarp.Flexbox.Config? receivedConfig = null;
    FlexNode? receivedNode = null;
    TimeWarp.Flexbox.Config config = new()
    {
      YogaLogHandler = (sourceConfig, sourceNode, logLevel, message) =>
      {
        receivedConfig = sourceConfig;
        receivedNode = sourceNode;
        logLevel.ShouldBe(LogLevel.Info);
        message.ShouldBe("test");
      }
    };

    node.SetConfig(config);
    node.Config.Log(node, LogLevel.Info, "test");
    receivedConfig.ShouldBeSameAs(config);
    receivedNode.ShouldBeSameAs(node);

    receivedConfig = null;
    config.Log(null, LogLevel.Info, "test");
    receivedConfig.ShouldBeSameAs(config);
    receivedNode.ShouldBeNull();
  }

  #endregion

  #region ExperimentalFeatureSet Tests

  public void ExperimentalFeatureSetShouldBeEmptyByDefault()
  {
    ExperimentalFeatureSet experimentalFeatureSet = new();
    experimentalFeatureSet.Test(ExperimentalFeature.WebFlexBasis).ShouldBeFalse();
  }

  public void ExperimentalFeatureSetSetShouldEnableFeature()
  {
    ExperimentalFeatureSet experimentalFeatureSet = new();
    ExperimentalFeatureSet newExperimentalFeatureSet = experimentalFeatureSet.Set(ExperimentalFeature.WebFlexBasis, true);
    newExperimentalFeatureSet.Test(ExperimentalFeature.WebFlexBasis).ShouldBeTrue();
  }

  public void ExperimentalFeatureSetSetShouldDisableFeature()
  {
    ExperimentalFeatureSet experimentalFeatureSet = new();
    ExperimentalFeatureSet enabledExperimentalFeatureSet = experimentalFeatureSet.Set(ExperimentalFeature.WebFlexBasis, true);
    ExperimentalFeatureSet disabledExperimentalFeatureSet = enabledExperimentalFeatureSet.Set(ExperimentalFeature.WebFlexBasis, false);
    disabledExperimentalFeatureSet.Test(ExperimentalFeature.WebFlexBasis).ShouldBeFalse();
  }

  public void ExperimentalFeatureSetShouldBeImmutable()
  {
    ExperimentalFeatureSet experimentalFeatureSet = new();
    ExperimentalFeatureSet newExperimentalFeatureSet = experimentalFeatureSet.Set(ExperimentalFeature.WebFlexBasis, true);

    experimentalFeatureSet.Test(ExperimentalFeature.WebFlexBasis).ShouldBeFalse();
    newExperimentalFeatureSet.Test(ExperimentalFeature.WebFlexBasis).ShouldBeTrue();
  }

  public void ExperimentalFeatureSetEqualityShouldWorkCorrectly()
  {
    ExperimentalFeatureSet firstExperimentalFeatureSet = new();
    ExperimentalFeatureSet secondExperimentalFeatureSet = new();

    (firstExperimentalFeatureSet == secondExperimentalFeatureSet).ShouldBeTrue();
    (firstExperimentalFeatureSet != secondExperimentalFeatureSet).ShouldBeFalse();

    ExperimentalFeatureSet thirdExperimentalFeatureSet = firstExperimentalFeatureSet.Set(ExperimentalFeature.WebFlexBasis, true);
    (firstExperimentalFeatureSet == thirdExperimentalFeatureSet).ShouldBeFalse();
    (firstExperimentalFeatureSet != thirdExperimentalFeatureSet).ShouldBeTrue();
  }

  public void ExperimentalFeatureSetGetHashCodeShouldBeConsistent()
  {
    ExperimentalFeatureSet firstExperimentalFeatureSet = new();
    ExperimentalFeatureSet secondExperimentalFeatureSet = new();

    firstExperimentalFeatureSet.GetHashCode().ShouldBe(secondExperimentalFeatureSet.GetHashCode());

    ExperimentalFeatureSet thirdExperimentalFeatureSet = firstExperimentalFeatureSet.Set(ExperimentalFeature.WebFlexBasis, true);
    ExperimentalFeatureSet fourthExperimentalFeatureSet = secondExperimentalFeatureSet.Set(ExperimentalFeature.WebFlexBasis, true);
    thirdExperimentalFeatureSet.GetHashCode().ShouldBe(fourthExperimentalFeatureSet.GetHashCode());
  }

  #endregion
}
