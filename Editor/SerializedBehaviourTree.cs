# if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using System.Reflection;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using BehaviourTreeNS;
using System;

namespace BehaviourTreeNS
{

    // permet de faire le lien entre le sciptableObject et l'éditeur
    // les modifs de l'édtiteur sont appliquées au scriptableObject via des create/delete/applymodifs nodes
    // inversement on recupere les infos du scriptable Object via des serializedProperty pour les afficher dans l'éditeur
    public class SerializedBehaviourTree
    {

        // Wrapper serialized object for writing changes to the behaviour tree
        readonly public SerializedObject serializedObject;
        readonly public BehaviourTree tree;

        // Property names. These correspond to the variable names on the behaviour tree
        const string sPropRootNode = "rootNode";
        const string sPropNodes = "nodes";
        const string sPropBlackboard = "blackboard";
        const string sPropGuid = "guid";
        const string sPropChild = "child";
        const string sPropChildren = "children";
        const string sPropPosition = "position";
        const string sViewTransformPosition = "viewPosition";
        const string sViewTransformScale = "viewScale";
        bool batchMode = false;

        public SerializedProperty RootNode
        {
            get
            {
                return serializedObject.FindProperty(sPropRootNode);
            }
        }

        public SerializedProperty Nodes
        {
            get
            {
                return serializedObject.FindProperty(sPropNodes);
            }
        }

        public SerializedProperty Blackboard
        {
            get
            {
                return serializedObject.FindProperty(sPropBlackboard);
            }
        }

        // Start is called before the first frame update
        public SerializedBehaviourTree(BehaviourTree tree)
        {
            serializedObject = new SerializedObject(tree);

            this.tree = tree;
            //Debug.Log(tree);
        }

        public void Save()
        {
            serializedObject.ApplyModifiedProperties();
        }

        public SerializedProperty FindNode(SerializedProperty array, Node node)
        {
            for (int i = 0; i < array.arraySize; ++i)
            {
                var current = array.GetArrayElementAtIndex(i);
                if (current.FindPropertyRelative(sPropGuid).stringValue == node.guid)
                {
                    return current;
                }
            }
            return null;
        }

        public void SetViewTransform(Vector3 position, Vector3 scale)
        {
            serializedObject.FindProperty(sViewTransformPosition).vector3Value = position;
            serializedObject.FindProperty(sViewTransformScale).vector3Value = scale;
            serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }

        public void SetNodePosition(Node node, Vector2 position)
        {
            var nodeProp = FindNode(Nodes, node);
            nodeProp.FindPropertyRelative(sPropPosition).vector2Value = position;
            ApplyChanges();
            // serializedObject.ApplyModifiedProperties();
        }

        public void DeleteNode(SerializedProperty array, Node node)
        {
            for (int i = 0; i < array.arraySize; ++i)
            {
                var current = array.GetArrayElementAtIndex(i);
                if (current.FindPropertyRelative(sPropGuid).stringValue == node.guid)
                {
                    array.DeleteArrayElementAtIndex(i);
                    return;
                }
            }
        }

        public Node CreateNodeInstance(System.Type type)
        {
            Node node = System.Activator.CreateInstance(type) as Node;
            node.guid = GUID.Generate().ToString();
            return node;
        }

        SerializedProperty AppendArrayElement(SerializedProperty arrayProperty)
        {
            arrayProperty.InsertArrayElementAtIndex(arrayProperty.arraySize);
            return arrayProperty.GetArrayElementAtIndex(arrayProperty.arraySize - 1);
        }

        public Node CreateNode(System.Type type, Vector2 position)
        {

            Node node = CreateNodeInstance(type);
            node.position = position;

            SerializedProperty newNode = AppendArrayElement(Nodes);
            newNode.managedReferenceValue = node;

            ApplyChanges();
            // serializedObject.ApplyModifiedProperties();

            return node;
        }

        public Node CopyNode(Node node, Vector2 position)
        {
            Node newNode = CreateNodeInstance(node.GetType());
            newNode.position = position;

            foreach (FieldInfo field in node.GetType().GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance))
            {
                bool isSerializable = field.IsPublic || field.IsDefined(typeof(SerializeField), true);
                bool isHidden = field.IsDefined(typeof(HideInInspector), true);

                if (isSerializable && !isHidden)
                {
                    try
                    {
                        object fieldValue = field.GetValue(node);

                        if (fieldValue is ICloneable cloneable)
                        {
                            Debug.Log($"Cloning field {field.Name} with value {fieldValue}");
                            field.SetValue(newNode, cloneable.Clone());
                        }
                        else if (fieldValue != null && field.FieldType.IsClass)
                        {
                            Debug.Log($"Deep copying field {field.Name} with value {fieldValue}");
                            field.SetValue(newNode, DeepCopy(fieldValue));
                        }
                        else
                        {
                            Debug.Log($"Copying field {field.Name} with value {fieldValue}");
                            field.SetValue(newNode, fieldValue);
                        }
                    }
                    catch (Exception ex)
                    {
                        Debug.LogWarning($"Failed to copy field {field.Name}: {ex.Message}");
                    }
                }
            }

            SerializedProperty newNodeProperty = AppendArrayElement(Nodes);
            newNodeProperty.managedReferenceValue = newNode;


            ApplyChanges();
            return newNode;
        }
        public static T DeepCopy<T>(T obj)
        {
            if (obj == null)
                return default;

            using (var memoryStream = new MemoryStream())
            {
                IFormatter formatter = new BinaryFormatter();
                formatter.Serialize(memoryStream, obj);
                memoryStream.Seek(0, SeekOrigin.Begin);
                return (T)formatter.Deserialize(memoryStream);
            }
        }

        public void SetRootNode(RootNode node)
        {
            RootNode.managedReferenceValue = node;
            ApplyChanges();
            // serializedObject.ApplyModifiedProperties();
        }

        public void DeleteNode(Node node)
        {

            SerializedProperty nodesProperty = Nodes;

            for (int i = 0; i < nodesProperty.arraySize; ++i)
            {
                var prop = nodesProperty.GetArrayElementAtIndex(i);
                var guid = prop.FindPropertyRelative(sPropGuid).stringValue;
                DeleteNode(Nodes, node);

                // serializedObject.ApplyModifiedProperties();
            }
            ApplyChanges();
        }

        public void AddChild(Node parent, Node child)
        {

            var parentProperty = FindNode(Nodes, parent);

            // RootNode, Decorator node
            var childProperty = parentProperty.FindPropertyRelative(sPropChild);
            if (childProperty != null)
            {
                childProperty.managedReferenceValue = child;
                ApplyChanges();
                // serializedObject.ApplyModifiedProperties();
                return;
            }

            // Composite nodes
            var childrenProperty = parentProperty.FindPropertyRelative(sPropChildren);
            if (childrenProperty != null)
            {
                SerializedProperty newChild = AppendArrayElement(childrenProperty);
                newChild.managedReferenceValue = child;
                ApplyChanges();
                // serializedObject.ApplyModifiedProperties();
                return;
            }
        }

        public void RemoveChild(Node parent, Node child)
        {
            var parentProperty = FindNode(Nodes, parent);

            // RootNode, Decorator node
            var childProperty = parentProperty.FindPropertyRelative(sPropChild);
            if (childProperty != null)
            {
                childProperty.managedReferenceValue = null;
                ApplyChanges();
                // serializedObject.ApplyModifiedProperties();
                return;
            }

            // Composite nodes
            var childrenProperty = parentProperty.FindPropertyRelative(sPropChildren);
            if (childrenProperty != null)
            {
                DeleteNode(childrenProperty, child);
                ApplyChanges();
                // serializedObject.ApplyModifiedProperties();
                return;
            }
        }
        public void BeginBatch()
        {
            batchMode = true;
        }
        public void ApplyChanges()
        {
            if (!batchMode)
            {
                serializedObject.ApplyModifiedProperties();
            }
        }
        public void EndBatch()
        {
            batchMode = false;
            ApplyChanges();
        }
    }
}
# endif
