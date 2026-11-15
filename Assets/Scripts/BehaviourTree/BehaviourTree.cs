using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[CreateAssetMenu()]
public class BehaviourTree : ScriptableObject
{
    public Node rootNode;
    public Node.State treeState = Node.State.Running;
    public List<Node> nodes = new List<Node>();
    public BlackBoard blackBoard;

    public Node.State Update()
    {
        if(rootNode.state == Node.State.Running)
        {
            treeState = rootNode.Update();
        }
        return treeState;
    }

    public Node CreateNode(System.Type type)
    {
        Node node = CreateInstance(type) as Node;
        node.name = type.Name;
        node.guid = System.Guid.NewGuid().ToString();
        node.SetBlackBoard(blackBoard);
        nodes.Add(node);

        AssetDatabase.AddObjectToAsset(node, this);
        AssetDatabase.SaveAssets();
        return node;
    }

    public void DeleteNode(Node node)
    {
        nodes.Remove(node);
        AssetDatabase.RemoveObjectFromAsset(node);
        AssetDatabase.SaveAssets();
    }

    public void AddChild(Node parent, Node child)
    {
        DecoratorNode decoratorNode = parent as DecoratorNode;
        if(decoratorNode)
        {
            decoratorNode.child = child;
        }

        RootNode rootNode = parent as RootNode;
        if (rootNode)
        {
            rootNode.child = child;
        }

        CompositeNode compositeNode = parent as CompositeNode;
        if (compositeNode)
        {
            compositeNode.children.Add(child);
        }
    }

    public void RemoveChild(Node parent, Node child)
    {
        DecoratorNode decoratorNode = parent as DecoratorNode;
        if (decoratorNode)
        {
            decoratorNode.child = null;
        }

        RootNode rootNode = parent as RootNode;
        if (rootNode)
        {
            rootNode.child = null;
        }

        CompositeNode compositeNode = parent as CompositeNode;
        if (compositeNode)
        {
            compositeNode.children.Remove(child);
        }
    }

    public List<Node> GetChildren(Node parent)
    {
        List<Node> children = new List<Node>();

        DecoratorNode decoratorNode = parent as DecoratorNode;
        if (decoratorNode && decoratorNode.child is not null)
        {
            children.Add(decoratorNode.child);        
        }

        RootNode rootNode = parent as RootNode;
        if (rootNode && rootNode.child is not null)
        {
            children.Add(rootNode.child);
        }

        CompositeNode compositeNode = parent as CompositeNode;
        if (compositeNode)
        {
            return compositeNode.children;
        }

        return children;
    }

    public BehaviourTree Clone()
    {
        BehaviourTree treeClone = Instantiate(this);
        treeClone.rootNode = rootNode.Clone();
        treeClone.blackBoard = Instantiate(blackBoard);
        treeClone.nodes.Clear();
        treeClone.SetBlackBoard(treeClone.rootNode);
        return treeClone;
    }

    private void SetBlackBoard(Node node)
    {
        if(node is RootNode root)
        {
            this.nodes.Add(root);
            root.SetBlackBoard(blackBoard);
            if (root.child != null)
            {
                SetBlackBoard(root.child);
            }
        }
        else if (node is CompositeNode composite)
        {
            this.nodes.Add(composite);
            composite.SetBlackBoard(blackBoard);
            for(int i = 0; i < composite.children.Count; i++)
            {
                SetBlackBoard(composite.children[i]);
            }
        }
        else if(node is DecoratorNode decorator)
        {
            this.nodes.Add(decorator);
            decorator.SetBlackBoard(blackBoard);
            if (decorator.child != null)
            {
                SetBlackBoard(decorator.child);
            }
        }
        else if(node is ActionNode action)
        {
            this.nodes.Add(action);
            action.SetBlackBoard(blackBoard);
            return;
        }
    }

    public void Bind(GameObject gameObject)
    {
        rootNode.Bind(gameObject);
    }
}
