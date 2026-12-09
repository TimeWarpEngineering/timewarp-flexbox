#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Original C++ source: yoga/node/LayoutableChildren.h
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
#endregion

namespace TimeWarp.Flexbox;

internal interface ILayoutableNode
{
  ILayoutableNode GetChild(int index);

  int GetChildCount();

  Display GetDisplay();
}
