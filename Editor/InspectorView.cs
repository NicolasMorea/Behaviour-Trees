# if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UIElements;
using UnityEditor;
using UnityEditor.UIElements;

namespace BehaviourTreeNS {
    public class InspectorView : VisualElement {
        [Obsolete]
        public new class UxmlFactory : UxmlFactory<InspectorView, VisualElement.UxmlTraits> { }

        private NodeView lastNodeView;

        public InspectorView() 
        {

        }
        //update les infos sur la node selectionnée
        internal void UpdateSelection(SerializedBehaviourTree serializer, NodeView nodeView) 
        {
            Clear();
            NodeView newView = nodeView;
            if (nodeView == null) 
            {
                if(lastNodeView != null)
                {
                    newView = lastNodeView;
                }
                else
                {
                    return;
                }
            }
            lastNodeView = newView;

            var nodeProperty = serializer.FindNode(serializer.Nodes, newView.node);
            if (nodeProperty == null) 
            {
                return;
            }

            // Auto-expand the property
            nodeProperty.isExpanded = true;

            // Property field
            PropertyField field = new PropertyField();
            field.label = nodeProperty.managedReferenceValue.GetType().ToString();
            field.BindProperty(nodeProperty);
            Add(field);
        }
    }
}
# endif