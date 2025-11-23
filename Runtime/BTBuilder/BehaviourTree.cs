using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Utilities;
// using UnityEditor.Rendering.LookDev;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace BehaviourTreeNS
{
    [CreateAssetMenu()]
    public class BehaviourTree : ScriptableObject
    {
        private Node currentRoot;
        [SerializeReference]
        public RootNode rootNode;
        [SerializeReference]
        // private Node defaultBehaviour;
        // private Node currentIteratedNode;
        private NodeState currentState;
        // private Node previousIteratedNode;
        [SerializeReference]
        public List<Node> nodes = new();

        #region  EditorProperties 
        public Vector3 viewPosition = new(600, 300);
        public Vector3 viewScale = Vector3.one;
        #if UNITY_EDITOR
        private float lastValidationTime = 0f;
        #endif
        #endregion

        public BehaviourTree()
        {
            rootNode = new RootNode();
            nodes.Add(rootNode);
        }

        public void SetCurrentRoot(Node _newRoot)
        {
            currentRoot = _newRoot;
        }

        #region Global functions
        public NodeState Iterate()
        {
            currentState = currentRoot.Visit();
            return currentState;
        }
        public void OnStart()
        {
            SetCurrentRoot(rootNode);
            foreach (Node node in nodes)
            {
                node.OnStart();
            }
        }
        public static List<Node> GetChildren(Node parent)
        {
            return parent.GetChildren();
        }
        public static void Traverse(Node node, System.Action<Node> visiter)
        {
            if (node != null)
            {
                visiter.Invoke(node);
                var children = node.GetChildren();
                children.ForEach((n) => Traverse(n, visiter));
            }
        }

        public List<T> GetNodesOfType<T>() where T : Node
        {
            List<T> nodesOfType = new List<T>();
            
            foreach (var node in nodes)
            {
                if (node is T nodeOfType)
                {
                    nodesOfType.Add(nodeOfType);
                }
                if(node is SubTree)
                {
                    SubTree subTree = node as SubTree;
                    if(subTree.treeInstance != null)
                    {
                        nodesOfType.AddRange(subTree.treeInstance.GetNodesOfType<T>());
                    }
                    else
                    {
                        Debug.LogError("SubTree has no tree instance, cannot get nodes of type : " + typeof(T).ToString());
                    }
                }
            }
            
            return nodesOfType;
        }   
        public BehaviourTree Clone()
        {
            BehaviourTree tree = Instantiate(this);
            return tree;
        }
        public void Bind(BehaviourTreeHandler _treeOwner)
        {
            Traverse(rootNode, node =>
            {
                node.SetTreeOwner(_treeOwner);
                node.OnInit();
            });
        }
        private void OnValidate() 
        {
            #if UNITY_EDITOR
            if(BehaviourTreeEditorWindow.Instance)
            {
                //Call the validation method of the editor window only if changes are made in the tree
                
                //Check if changes were made in the tree

                //call it only if last call was at least 1 second ago
                float timeSinceLastCall = Time.realtimeSinceStartup - lastValidationTime;
                if(timeSinceLastCall > 1)
                {
                    BehaviourTreeEditorWindow.Instance.OnTreeValidate(this);
                }
                lastValidationTime = Time.realtimeSinceStartup;
            }
            #endif
        }
        #endregion
    }
}