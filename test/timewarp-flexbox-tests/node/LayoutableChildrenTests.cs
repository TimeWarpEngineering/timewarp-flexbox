#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Tests for LayoutableChildren iterator
#endregion

namespace TimeWarp.Flexbox.Tests.Node;

internal sealed class MockNode : ILayoutableNode
{
  private readonly List<MockNode> _children = [];
  private Display _display = Display.Flex;

  public string Name { get; init; } = string.Empty;

  public ILayoutableNode GetChild(int index) => _children[index];

  public int GetChildCount() => _children.Count;

  public Display GetDisplay() => _display;

  public MockNode WithDisplay(Display display)
  {
    _display = display;
    return this;
  }

  public MockNode AddChild(MockNode childMockNode)
  {
    _children.Add(childMockNode);
    return this;
  }
}

public class LayoutableChildrenTests
{
  #region Empty and Null Cases

  public void EmptyParentShouldReturnNoChildren()
  {
    MockNode parentMockNode = new() { Name = "Parent" };
    LayoutableChildren<MockNode> layoutableChildren = new(parentMockNode);

    List<MockNode> children = [.. layoutableChildren];

    children.ShouldBeEmpty();
  }

  public void NullParentShouldReturnNoChildren()
  {
    LayoutableChildren<MockNode> layoutableChildren = new(null);

    List<MockNode> children = [.. layoutableChildren];

    children.ShouldBeEmpty();
  }

  #endregion

  #region Basic Iteration

  public void SingleChildShouldReturnChild()
  {
    MockNode childMockNode = new() { Name = "Child" };
    MockNode parentMockNode = new() { Name = "Parent" };
    parentMockNode.AddChild(childMockNode);
    LayoutableChildren<MockNode> layoutableChildren = new(parentMockNode);

    List<MockNode> children = [.. layoutableChildren];

    children.Count.ShouldBe(1);
    children[0].ShouldBeSameAs(childMockNode);
  }

  public void MultipleChildrenShouldReturnAllInOrder()
  {
    MockNode child1MockNode = new() { Name = "Child1" };
    MockNode child2MockNode = new() { Name = "Child2" };
    MockNode child3MockNode = new() { Name = "Child3" };
    MockNode parentMockNode = new() { Name = "Parent" };
    parentMockNode.AddChild(child1MockNode).AddChild(child2MockNode).AddChild(child3MockNode);
    LayoutableChildren<MockNode> layoutableChildren = new(parentMockNode);

    List<MockNode> children = [.. layoutableChildren];

    children.Count.ShouldBe(3);
    children[0].ShouldBeSameAs(child1MockNode);
    children[1].ShouldBeSameAs(child2MockNode);
    children[2].ShouldBeSameAs(child3MockNode);
  }

  #endregion

  #region Display:Contents Handling

  public void DisplayContentsChildrenShouldBeFlattened()
  {
    MockNode grandChild1MockNode = new() { Name = "GrandChild1" };
    MockNode grandChild2MockNode = new() { Name = "GrandChild2" };
    MockNode contentsMockNode = new MockNode { Name = "ContentsNode" }
        .WithDisplay(Display.Contents)
        .AddChild(grandChild1MockNode)
        .AddChild(grandChild2MockNode);
    MockNode parentMockNode = new() { Name = "Parent" };
    parentMockNode.AddChild(contentsMockNode);
    LayoutableChildren<MockNode> layoutableChildren = new(parentMockNode);

    List<MockNode> children = [.. layoutableChildren];

    children.Count.ShouldBe(2);
    children[0].ShouldBeSameAs(grandChild1MockNode);
    children[1].ShouldBeSameAs(grandChild2MockNode);
  }

  public void DisplayContentsWithSiblingsShouldFlattenCorrectly()
  {
    MockNode child1MockNode = new() { Name = "Child1" };
    MockNode grandChildMockNode = new() { Name = "GrandChild" };
    MockNode contentsMockNode = new MockNode { Name = "ContentsNode" }
        .WithDisplay(Display.Contents)
        .AddChild(grandChildMockNode);
    MockNode child3MockNode = new() { Name = "Child3" };
    MockNode parentMockNode = new() { Name = "Parent" };
    parentMockNode.AddChild(child1MockNode).AddChild(contentsMockNode).AddChild(child3MockNode);
    LayoutableChildren<MockNode> layoutableChildren = new(parentMockNode);

    List<MockNode> children = [.. layoutableChildren];

    children.Count.ShouldBe(3);
    children[0].ShouldBeSameAs(child1MockNode);
    children[1].ShouldBeSameAs(grandChildMockNode);
    children[2].ShouldBeSameAs(child3MockNode);
  }

  public void NestedDisplayContentsShouldFlattenDeeply()
  {
    MockNode deepChildMockNode = new() { Name = "DeepChild" };
    MockNode contentsNode2MockNode = new MockNode { Name = "ContentsNode2" }
        .WithDisplay(Display.Contents)
        .AddChild(deepChildMockNode);
    MockNode contentsNode1MockNode = new MockNode { Name = "ContentsNode1" }
        .WithDisplay(Display.Contents)
        .AddChild(contentsNode2MockNode);
    MockNode parentMockNode = new() { Name = "Parent" };
    parentMockNode.AddChild(contentsNode1MockNode);
    LayoutableChildren<MockNode> layoutableChildren = new(parentMockNode);

    List<MockNode> children = [.. layoutableChildren];

    children.Count.ShouldBe(1);
    children[0].ShouldBeSameAs(deepChildMockNode);
  }

  public void DisplayContentsEmptyContentsNodeShouldBeSkipped()
  {
    MockNode child1MockNode = new() { Name = "Child1" };
    MockNode emptyContentsMockNode = new MockNode { Name = "EmptyContentsNode" }
        .WithDisplay(Display.Contents);
    MockNode child2MockNode = new() { Name = "Child2" };
    MockNode parentMockNode = new() { Name = "Parent" };
    parentMockNode.AddChild(child1MockNode).AddChild(emptyContentsMockNode).AddChild(child2MockNode);
    LayoutableChildren<MockNode> layoutableChildren = new(parentMockNode);

    List<MockNode> children = [.. layoutableChildren];

    children.Count.ShouldBe(2);
    children[0].ShouldBeSameAs(child1MockNode);
    children[1].ShouldBeSameAs(child2MockNode);
  }

  public void DisplayContentsFirstChildIsContentsShouldFlatten()
  {
    MockNode grandChildMockNode = new() { Name = "GrandChild" };
    MockNode contentsMockNode = new MockNode { Name = "ContentsNode" }
        .WithDisplay(Display.Contents)
        .AddChild(grandChildMockNode);
    MockNode child2MockNode = new() { Name = "Child2" };
    MockNode parentMockNode = new() { Name = "Parent" };
    parentMockNode.AddChild(contentsMockNode).AddChild(child2MockNode);
    LayoutableChildren<MockNode> layoutableChildren = new(parentMockNode);

    List<MockNode> children = [.. layoutableChildren];

    children.Count.ShouldBe(2);
    children[0].ShouldBeSameAs(grandChildMockNode);
    children[1].ShouldBeSameAs(child2MockNode);
  }

  #endregion

  #region Display:None is NOT filtered

  public void DisplayNoneShouldNotBeFilteredByIterator()
  {
    MockNode visibleChildMockNode = new() { Name = "VisibleChild" };
    MockNode hiddenChildMockNode = new MockNode { Name = "HiddenChild" }
        .WithDisplay(Display.None);
    MockNode parentMockNode = new() { Name = "Parent" };
    parentMockNode.AddChild(visibleChildMockNode).AddChild(hiddenChildMockNode);
    LayoutableChildren<MockNode> layoutableChildren = new(parentMockNode);

    List<MockNode> children = [.. layoutableChildren];

    children.Count.ShouldBe(2);
    children[0].ShouldBeSameAs(visibleChildMockNode);
    children[1].ShouldBeSameAs(hiddenChildMockNode);
  }

  #endregion

  #region Equality

  public void EqualitySameParentShouldBeEqual()
  {
    MockNode parentMockNode = new() { Name = "Parent" };
    LayoutableChildren<MockNode> firstLayoutableChildren = new(parentMockNode);
    LayoutableChildren<MockNode> secondLayoutableChildren = new(parentMockNode);

    firstLayoutableChildren.ShouldBe(secondLayoutableChildren);
    (firstLayoutableChildren == secondLayoutableChildren).ShouldBeTrue();
    (firstLayoutableChildren != secondLayoutableChildren).ShouldBeFalse();
    firstLayoutableChildren.GetHashCode().ShouldBe(secondLayoutableChildren.GetHashCode());
  }

  public void EqualityDifferentParentShouldNotBeEqual()
  {
    MockNode parent1MockNode = new() { Name = "Parent1" };
    MockNode parent2MockNode = new() { Name = "Parent2" };
    LayoutableChildren<MockNode> firstLayoutableChildren = new(parent1MockNode);
    LayoutableChildren<MockNode> secondLayoutableChildren = new(parent2MockNode);

    firstLayoutableChildren.Equals(secondLayoutableChildren).ShouldBeFalse();
    (firstLayoutableChildren == secondLayoutableChildren).ShouldBeFalse();
    (firstLayoutableChildren != secondLayoutableChildren).ShouldBeTrue();
  }

  public void EqualityNullParentsShouldBeEqual()
  {
    LayoutableChildren<MockNode> firstLayoutableChildren = new(null);
    LayoutableChildren<MockNode> secondLayoutableChildren = new(null);

    firstLayoutableChildren.ShouldBe(secondLayoutableChildren);
  }

  #endregion

  #region Foreach Support

  public void ForeachShouldWorkCorrectly()
  {
    MockNode child1MockNode = new() { Name = "Child1" };
    MockNode child2MockNode = new() { Name = "Child2" };
    MockNode parentMockNode = new() { Name = "Parent" };
    parentMockNode.AddChild(child1MockNode).AddChild(child2MockNode);
    LayoutableChildren<MockNode> layoutableChildren = new(parentMockNode);

    int count = 0;
    MockNode? firstChildMockNode = null;
    MockNode? secondChildMockNode = null;
    foreach (MockNode childMockNode in layoutableChildren)
    {
      if (count == 0)
      {
        firstChildMockNode = childMockNode;
      }
      else if (count == 1)
      {
        secondChildMockNode = childMockNode;
      }

      count++;
    }

    count.ShouldBe(2);
    firstChildMockNode.ShouldBeSameAs(child1MockNode);
    secondChildMockNode.ShouldBeSameAs(child2MockNode);
  }

  #endregion

  #region Enumerator Reset

  public void ResetShouldThrowNotSupportedException()
  {
    MockNode parentMockNode = new() { Name = "Parent" };
    LayoutableChildren<MockNode> layoutableChildren = new(parentMockNode);
    using LayoutableChildren<MockNode>.Enumerator enumerator = layoutableChildren.GetEnumerator();

    Should.Throw<NotSupportedException>(() => enumerator.Reset());
  }

  #endregion

  #region Complex Scenarios

  public void ComplexTreeMultipleContentsWithBacktracking()
  {
    MockNode greatGrandChild1MockNode = new() { Name = "GreatGrandChild1" };
    MockNode contents11MockNode = new MockNode { Name = "Contents1_1" }
        .WithDisplay(Display.Contents)
        .AddChild(greatGrandChild1MockNode);
    MockNode grandChild1MockNode = new() { Name = "GrandChild1" };
    MockNode contents1MockNode = new MockNode { Name = "Contents1" }
        .WithDisplay(Display.Contents)
        .AddChild(grandChild1MockNode)
        .AddChild(contents11MockNode);
    MockNode child2MockNode = new() { Name = "Child2" };
    MockNode grandChild2MockNode = new() { Name = "GrandChild2" };
    MockNode contents2MockNode = new MockNode { Name = "Contents2" }
        .WithDisplay(Display.Contents)
        .AddChild(grandChild2MockNode);
    MockNode parentMockNode = new() { Name = "Parent" };
    parentMockNode.AddChild(contents1MockNode).AddChild(child2MockNode).AddChild(contents2MockNode);
    LayoutableChildren<MockNode> layoutableChildren = new(parentMockNode);

    List<MockNode> children = [.. layoutableChildren];

    children.Count.ShouldBe(4);
    children[0].ShouldBeSameAs(grandChild1MockNode);
    children[1].ShouldBeSameAs(greatGrandChild1MockNode);
    children[2].ShouldBeSameAs(child2MockNode);
    children[3].ShouldBeSameAs(grandChild2MockNode);
  }

  #endregion
}
