#region Purpose
// TimeWarp.Flexbox - C# port of Facebook Yoga
//
// Tests for LayoutableChildren iterator
#endregion

namespace TimeWarp.Flexbox.Tests.Node;

using FlexNode = TimeWarp.Flexbox.Node;

public class LayoutableChildrenTests
{
  #region Empty and Null Cases

  public void EmptyParentShouldReturnNoChildren()
  {
    FlexNode parentNode = new();
    LayoutableChildren layoutableChildren = new(parentNode);

    List<FlexNode> children = [.. layoutableChildren];

    children.ShouldBeEmpty();
  }

  public void NullParentShouldReturnNoChildren()
  {
    LayoutableChildren layoutableChildren = new(null);

    List<FlexNode> children = [.. layoutableChildren];

    children.ShouldBeEmpty();
  }

  #endregion

  #region Basic Iteration

  public void SingleChildShouldReturnChild()
  {
    FlexNode childNode = new();
    FlexNode parentNode = new();
    parentNode.InsertChild(childNode, 0);
    LayoutableChildren layoutableChildren = new(parentNode);

    List<FlexNode> children = [.. layoutableChildren];

    children.Count.ShouldBe(1);
    children[0].ShouldBeSameAs(childNode);
  }

  public void MultipleChildrenShouldReturnAllInOrder()
  {
    FlexNode child1Node = new();
    FlexNode child2Node = new();
    FlexNode child3Node = new();
    FlexNode parentNode = new();
    parentNode.InsertChild(child1Node, 0);
    parentNode.InsertChild(child2Node, 1);
    parentNode.InsertChild(child3Node, 2);
    LayoutableChildren layoutableChildren = new(parentNode);

    List<FlexNode> children = [.. layoutableChildren];

    children.Count.ShouldBe(3);
    children[0].ShouldBeSameAs(child1Node);
    children[1].ShouldBeSameAs(child2Node);
    children[2].ShouldBeSameAs(child3Node);
  }

  #endregion

  #region Display:Contents Handling

  public void DisplayContentsChildrenShouldBeFlattened()
  {
    FlexNode grandChild1Node = new();
    FlexNode grandChild2Node = new();
    FlexNode contentsNode = new();
    contentsNode.Style.Display = Display.Contents;
    contentsNode.InsertChild(grandChild1Node, 0);
    contentsNode.InsertChild(grandChild2Node, 1);
    FlexNode parentNode = new();
    parentNode.InsertChild(contentsNode, 0);
    LayoutableChildren layoutableChildren = new(parentNode);

    List<FlexNode> children = [.. layoutableChildren];

    children.Count.ShouldBe(2);
    children[0].ShouldBeSameAs(grandChild1Node);
    children[1].ShouldBeSameAs(grandChild2Node);
  }

  public void DisplayContentsWithSiblingsShouldFlattenCorrectly()
  {
    FlexNode child1Node = new();
    FlexNode grandChildNode = new();
    FlexNode contentsNode = new();
    contentsNode.Style.Display = Display.Contents;
    contentsNode.InsertChild(grandChildNode, 0);
    FlexNode child3Node = new();
    FlexNode parentNode = new();
    parentNode.InsertChild(child1Node, 0);
    parentNode.InsertChild(contentsNode, 1);
    parentNode.InsertChild(child3Node, 2);
    LayoutableChildren layoutableChildren = new(parentNode);

    List<FlexNode> children = [.. layoutableChildren];

    children.Count.ShouldBe(3);
    children[0].ShouldBeSameAs(child1Node);
    children[1].ShouldBeSameAs(grandChildNode);
    children[2].ShouldBeSameAs(child3Node);
  }

  public void NestedDisplayContentsShouldFlattenDeeply()
  {
    FlexNode deepChildNode = new();
    FlexNode innerContentsNode = new();
    innerContentsNode.Style.Display = Display.Contents;
    innerContentsNode.InsertChild(deepChildNode, 0);
    FlexNode outerContentsNode = new();
    outerContentsNode.Style.Display = Display.Contents;
    outerContentsNode.InsertChild(innerContentsNode, 0);
    FlexNode parentNode = new();
    parentNode.InsertChild(outerContentsNode, 0);
    LayoutableChildren layoutableChildren = new(parentNode);

    List<FlexNode> children = [.. layoutableChildren];

    children.Count.ShouldBe(1);
    children[0].ShouldBeSameAs(deepChildNode);
  }

  public void DisplayContentsEmptyContentsNodeShouldBeSkipped()
  {
    FlexNode child1Node = new();
    FlexNode emptyContentsNode = new();
    emptyContentsNode.Style.Display = Display.Contents;
    FlexNode child2Node = new();
    FlexNode parentNode = new();
    parentNode.InsertChild(child1Node, 0);
    parentNode.InsertChild(emptyContentsNode, 1);
    parentNode.InsertChild(child2Node, 2);
    LayoutableChildren layoutableChildren = new(parentNode);

    List<FlexNode> children = [.. layoutableChildren];

    children.Count.ShouldBe(2);
    children[0].ShouldBeSameAs(child1Node);
    children[1].ShouldBeSameAs(child2Node);
  }

  public void DisplayContentsFirstChildIsContentsShouldFlatten()
  {
    FlexNode grandChildNode = new();
    FlexNode contentsNode = new();
    contentsNode.Style.Display = Display.Contents;
    contentsNode.InsertChild(grandChildNode, 0);
    FlexNode child2Node = new();
    FlexNode parentNode = new();
    parentNode.InsertChild(contentsNode, 0);
    parentNode.InsertChild(child2Node, 1);
    LayoutableChildren layoutableChildren = new(parentNode);

    List<FlexNode> children = [.. layoutableChildren];

    children.Count.ShouldBe(2);
    children[0].ShouldBeSameAs(grandChildNode);
    children[1].ShouldBeSameAs(child2Node);
  }

  #endregion

  #region Display:None is NOT filtered

  public void DisplayNoneShouldNotBeFilteredByIterator()
  {
    FlexNode visibleChildNode = new();
    FlexNode hiddenChildNode = new();
    hiddenChildNode.Style.Display = Display.None;
    FlexNode parentNode = new();
    parentNode.InsertChild(visibleChildNode, 0);
    parentNode.InsertChild(hiddenChildNode, 1);
    LayoutableChildren layoutableChildren = new(parentNode);

    List<FlexNode> children = [.. layoutableChildren];

    children.Count.ShouldBe(2);
    children[0].ShouldBeSameAs(visibleChildNode);
    children[1].ShouldBeSameAs(hiddenChildNode);
  }

  #endregion

  #region Foreach Support

  public void ForeachShouldWorkCorrectly()
  {
    FlexNode child1Node = new();
    FlexNode child2Node = new();
    FlexNode parentNode = new();
    parentNode.InsertChild(child1Node, 0);
    parentNode.InsertChild(child2Node, 1);
    LayoutableChildren layoutableChildren = new(parentNode);

    int count = 0;
    FlexNode? firstChildNode = null;
    FlexNode? secondChildNode = null;
    foreach (FlexNode childNode in layoutableChildren)
    {
      if (count == 0)
      {
        firstChildNode = childNode;
      }
      else if (count == 1)
      {
        secondChildNode = childNode;
      }

      count++;
    }

    count.ShouldBe(2);
    firstChildNode.ShouldBeSameAs(child1Node);
    secondChildNode.ShouldBeSameAs(child2Node);
  }

  #endregion

  #region Enumerator Reset

  public void ResetShouldThrowNotSupportedException()
  {
    FlexNode parentNode = new();
    LayoutableChildren layoutableChildren = new(parentNode);
    using LayoutableChildren.Enumerator enumerator = layoutableChildren.GetEnumerator();

    Should.Throw<NotSupportedException>(() => enumerator.Reset());
  }

  #endregion

  #region Complex Scenarios

  public void ComplexTreeMultipleContentsWithBacktracking()
  {
    FlexNode greatGrandChild1Node = new();
    FlexNode contents11Node = new();
    contents11Node.Style.Display = Display.Contents;
    contents11Node.InsertChild(greatGrandChild1Node, 0);
    FlexNode grandChild1Node = new();
    FlexNode contents1Node = new();
    contents1Node.Style.Display = Display.Contents;
    contents1Node.InsertChild(grandChild1Node, 0);
    contents1Node.InsertChild(contents11Node, 1);
    FlexNode child2Node = new();
    FlexNode grandChild2Node = new();
    FlexNode contents2Node = new();
    contents2Node.Style.Display = Display.Contents;
    contents2Node.InsertChild(grandChild2Node, 0);
    FlexNode parentNode = new();
    parentNode.InsertChild(contents1Node, 0);
    parentNode.InsertChild(child2Node, 1);
    parentNode.InsertChild(contents2Node, 2);
    LayoutableChildren layoutableChildren = new(parentNode);

    List<FlexNode> children = [.. layoutableChildren];

    children.Count.ShouldBe(4);
    children[0].ShouldBeSameAs(grandChild1Node);
    children[1].ShouldBeSameAs(greatGrandChild1Node);
    children[2].ShouldBeSameAs(child2Node);
    children[3].ShouldBeSameAs(grandChild2Node);
  }

  #endregion
}
