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

internal readonly struct LayoutableChildren<T> : IEnumerable<T>, IEquatable<LayoutableChildren<T>>
    where T : class, ILayoutableNode
{
  private readonly T? Parent;

  public LayoutableChildren(T? parent)
  {
    Parent = parent;
  }

  public Enumerator GetEnumerator() => new(Parent);

  IEnumerator<T> IEnumerable<T>.GetEnumerator() => GetEnumerator();

  System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();

  #region Equality
  public bool Equals(LayoutableChildren<T> other) => ReferenceEquals(Parent, other.Parent);

  public override bool Equals(object? obj) => obj is LayoutableChildren<T> otherLayoutableChildren && Equals(otherLayoutableChildren);

  public override int GetHashCode() => Parent?.GetHashCode() ?? 0;

  public static bool operator ==(LayoutableChildren<T> leftLayoutableChildren, LayoutableChildren<T> rightLayoutableChildren) => leftLayoutableChildren.Equals(rightLayoutableChildren);

  public static bool operator !=(LayoutableChildren<T> leftLayoutableChildren, LayoutableChildren<T> rightLayoutableChildren) => !leftLayoutableChildren.Equals(rightLayoutableChildren);
  #endregion

  public struct Enumerator : IEnumerator<T>
  {
    private T? Node;
    private int ChildIndex;
    private Stack<(T Node, int ChildIndex)>? Backtrack;
    private T? CurrentInternal;
    private bool Started;

    internal Enumerator(T? parent)
    {
      Node = parent;
      ChildIndex = 0;
      Backtrack = null;
      CurrentInternal = null;
      Started = false;
    }

    public readonly T Current => CurrentInternal!;

    readonly object System.Collections.IEnumerator.Current => Current;

    public bool MoveNext()
    {
      if (Node is null || Node.GetChildCount() == 0)
      {
        CurrentInternal = null;
        return false;
      }

      if (!Started)
      {
        Started = true;
        ChildIndex = 0;

        T firstChild = (T)Node.GetChild(0);
        if (firstChild.GetDisplay() == Display.Contents)
        {
          SkipContentsNodes();
        }

        if (Node is null)
        {
          CurrentInternal = null;
          return false;
        }

        CurrentInternal = (T)Node.GetChild(ChildIndex);
        return true;
      }

      Next();

      if (Node is null)
      {
        CurrentInternal = null;
        return false;
      }

      CurrentInternal = (T)Node.GetChild(ChildIndex);
      return true;
    }

    private void Next()
    {
      if (ChildIndex + 1 >= Node!.GetChildCount())
      {
        if (Backtrack is null || Backtrack.Count == 0)
        {
          Node = null;
          return;
        }

        (T backNode, int backIndex) = Backtrack.Pop();
        Node = backNode;
        ChildIndex = backIndex;

        Next();
      }
      else
      {
        ChildIndex++;

        T child = (T)Node.GetChild(ChildIndex);
        if (child.GetDisplay() == Display.Contents)
        {
          SkipContentsNodes();
        }
      }
    }

    private void SkipContentsNodes()
    {
      T currentNode = (T)Node!.GetChild(ChildIndex);

      while (currentNode.GetDisplay() == Display.Contents &&
             currentNode.GetChildCount() > 0)
      {
        Backtrack ??= new Stack<(T, int)>();
        Backtrack.Push((Node!, ChildIndex));

        Node = currentNode;
        ChildIndex = 0;

        currentNode = (T)currentNode.GetChild(0);
      }

      if (currentNode.GetDisplay() == Display.Contents)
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
