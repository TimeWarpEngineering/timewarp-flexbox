#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Original C++ source: yoga/node/LayoutableChildren.h
// Copyright (c) Meta Platforms, Inc. and affiliates.
// Licensed under the MIT license.
#endregion

#region Design
// - Children of a display:contents child are yielded as if direct children of the parent; the contents node is skipped.
// - display:none nodes are not filtered here; the layout algorithm does that.
// - The enumerator keeps a backtrack stack for nested display:contents, like the C++ std::forward_list.
#endregion

namespace TimeWarp.Flexbox;

internal readonly struct LayoutableChildren : IEnumerable<Node>
{
  private readonly Node? ParentNode;

  public LayoutableChildren(Node? parentNode)
  {
    ParentNode = parentNode;
  }

  public Enumerator GetEnumerator() => new(ParentNode);

  IEnumerator<Node> IEnumerable<Node>.GetEnumerator() => GetEnumerator();

  System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();

  public struct Enumerator : IEnumerator<Node>
  {
    private Node? Node;
    private int ChildIndex;
    private Stack<(Node Node, int ChildIndex)>? Backtrack;
    private Node? CurrentNode;
    private bool Started;

    internal Enumerator(Node? parentNode)
    {
      Node = parentNode;
      ChildIndex = 0;
      Backtrack = null;
      CurrentNode = null;
      Started = false;
    }

    public readonly Node Current => CurrentNode!;

    readonly object System.Collections.IEnumerator.Current => Current;

    public bool MoveNext()
    {
      if (Node is null || Node.ChildCount == 0)
      {
        CurrentNode = null;
        return false;
      }

      if (!Started)
      {
        Started = true;
        ChildIndex = 0;

        Node firstChildNode = Node.GetChild(0);
        if (firstChildNode.Style.Display == Display.Contents)
        {
          SkipContentsNodes();
        }

        if (Node is null)
        {
          CurrentNode = null;
          return false;
        }

        CurrentNode = Node.GetChild(ChildIndex);
        return true;
      }

      Next();

      if (Node is null)
      {
        CurrentNode = null;
        return false;
      }

      CurrentNode = Node.GetChild(ChildIndex);
      return true;
    }

    private void Next()
    {
      if (ChildIndex + 1 >= Node!.ChildCount)
      {
        if (Backtrack is null || Backtrack.Count == 0)
        {
          Node = null;
          return;
        }

        (Node backNode, int backIndex) = Backtrack.Pop();
        Node = backNode;
        ChildIndex = backIndex;

        Next();
      }
      else
      {
        ChildIndex++;

        Node childNode = Node.GetChild(ChildIndex);
        if (childNode.Style.Display == Display.Contents)
        {
          SkipContentsNodes();
        }
      }
    }

    private void SkipContentsNodes()
    {
      Node currentNode = Node!.GetChild(ChildIndex);

      while (currentNode.Style.Display == Display.Contents &&
             currentNode.ChildCount > 0)
      {
        Backtrack ??= new Stack<(Node, int)>();
        Backtrack.Push((Node!, ChildIndex));

        Node = currentNode;
        ChildIndex = 0;

        currentNode = currentNode.GetChild(0);
      }

      if (currentNode.Style.Display == Display.Contents)
      {
        Next();
      }
    }

    public void Reset()
    {
      throw new NotSupportedException("Reset is not supported for LayoutableChildren enumerator.");
    }

    public readonly void Dispose()
    {
    }
  }
}
