# if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEditor;

namespace BehaviourTreeNS {
    // gestion du menu de depart où on selectionne l'arbre à editer
    public class OverlayView : VisualElement {
        [System.Obsolete]
        public new class UxmlFactory : UxmlFactory<OverlayView, UxmlTraits> { }

        public System.Action<BehaviourTree> OnTreeSelected;

        Button openButton;
        //Button createButton;
        DropdownField assetSelector;
        //TextField treeNameField;
        //TextField locationPathField;

        //c est la seule fenetre qui peut apparaitre et disparaitre prcqu on en a besoin que au debut
        public void Show() {
            // Hidden in UIBuilder while editing..
            style.visibility = Visibility.Visible;

            // Configure fields
            openButton = this.Q<Button>("OpenButton");
            assetSelector = this.Q<DropdownField>();
            //createButton = this.Q<Button>("CreateButton");
            //treeNameField = this.Q<TextField>("TreeName");
            //locationPathField = this.Q<TextField>("LocationPath");

            // Configure asset selection dropdown menu
            var behaviourTrees = EditorUtility.GetAssetPaths<BehaviourTree>();
            assetSelector.choices = new List<string>();
            behaviourTrees.ForEach(treePath => {
                assetSelector.choices.Add(ToMenuFormat(treePath));
            });

            // Configure open asset button
            openButton.clicked -= OnOpenAsset;
            openButton.clicked += OnOpenAsset;

            // Configure create asset button
            //createButton.clicked -= OnCreateAsset;
            //createButton.clicked += OnCreateAsset;
        }

        public void Hide() {
            style.visibility = Visibility.Hidden;
        }

        //pas trop compris l interet mais bon why not
        public string ToMenuFormat(string one) {
            // Using the slash creates submenus...
            return one.Replace("/", "|");
        }

        public string ToAssetFormat(string one) {
            // Using the slash creates submenus...
            return one.Replace("|", "/");
        }

        void OnOpenAsset() {
            string path = ToAssetFormat(assetSelector.text);
            BehaviourTree tree = AssetDatabase.LoadAssetAtPath<BehaviourTree>(path);
            if (tree) {
                TreeSelected(tree);
                style.visibility = Visibility.Hidden;
            }
        }

        void TreeSelected(BehaviourTree tree) {
            OnTreeSelected.Invoke(tree);
        }
    }
}
# endif