#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEditor.Callbacks;
using BehaviourTreeNS;

//script general de la fenetre de l'editeur (qui fait le lien entre les differents compartiments de l interface)
public class BehaviourTreeEditorWindow : EditorWindow
{
    // [System.Serializable]
    // public class PendingScriptCreate {
    //     public bool pendingCreate = false;
    //     public string scriptName = "";
    //     public string sourceGuid = "";
    //     public bool isSourceParent = false;
    //     public Vector2 nodePosition;

    //     public void Reset() {
    //         pendingCreate = false;
    //         scriptName = "";
    //         sourceGuid = "";
    //         isSourceParent = false;
    //         nodePosition = Vector2.zero;
    //     }
    // }
    public static BehaviourTreeEditorWindow Instance;
    //l'abre sous forme d objet serialisé : plus facile à manipuler du coté de l'editeur (cf classe SerializedBehaviourTree)
    //le script qui s occupe d afficher l'abre
    public BehaviourTreeView treeView;
    //le script qui s occupe d afficher les infos sur les noeuds
    public InspectorView inspectorView;
    //le script qui s occupe d afficher les infos sur le blackboard (variables globales)
    //BlackboardView blackboardView;
    //le script qui s occupe d afficher le menu pr load un arbre
    public OverlayView overlayView;
    //la barre d outil qui permet de changer d abre une fois dans la fenetre
    public ToolbarMenu toolbarMenu;
    Label titleLabel;
    public ToolbarBreadcrumbs breadcrumbs;
    [HideInInspector]
    public BehaviourTree tree;
    // public SerializedBehaviourTree serializer;
    [HideInInspector] public SerializedBehaviourTree serializer;

    [MenuItem("Custom/BehaviourTree")]
    //ce qui est appelé quand on clique sur le menu Custom/BehaviourTree
    public static void OpenWindow()
    {
        BehaviourTreeEditorWindow wnd = GetWindow<BehaviourTreeEditorWindow>();
        wnd.minSize = new Vector2(800, 600);
        wnd.titleContent = new GUIContent("BehaviourTreeEditorWindow");
    }
    //ce qui est appelé quand on clique sur un gameObject : on load automatiquement l'arbre associé
    public static void OpenWindow(BehaviourTree tree)
    {
        BehaviourTreeEditorWindow wnd = GetWindow<BehaviourTreeEditorWindow>();
        wnd.titleContent = new GUIContent("BehaviourTreeEditor");
        wnd.minSize = new Vector2(800, 600);
        wnd.SelectNewTree(tree);
    }

    [OnOpenAsset]
    public static bool OnOpenAsset(int instanceId, int line)
    {
        if (Selection.activeObject is BehaviourTree)
        {
            OpenWindow(Selection.activeObject as BehaviourTree);
            return true;
        }
        return false;
    }
    //fonction communne à tous les éditeurs qui load les differentes fenetres
    public void CreateGUI()
    {
        Instance = this;
        // rien à voir avec la root du BT, la c est la root de la fenetre (qui fonctionne aussi comme un arbre)
        // les branches de cet arbre sont dans le fichier BehaviourTreeEditorWindow.uxml
        VisualElement root = rootVisualElement;

        // Import UXML
        var visualTree = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>("Assets/Editor/BehaviourTreeEditorWindow.uxml");
        visualTree.CloneTree(root);

        // A stylesheet can be added to a VisualElement.
        // The style will be applied to the VisualElement and all of its children.
        var styleSheet = AssetDatabase.LoadAssetAtPath<StyleSheet>("Assets/Editor/BehaviourTreeEditorWindow.uss");
        root.styleSheets.Add(styleSheet);

        // On link les different scripts à la fenetre
        treeView = root.Q<BehaviourTreeView>();
        inspectorView = root.Q<InspectorView>();
        //blackboardView = root.Q<BlackboardView>();
        toolbarMenu = root.Q<ToolbarMenu>();
        overlayView = root.Q<OverlayView>("OverlayView");
        titleLabel = root.Q<Label>("TitleLabel");
        breadcrumbs = root.Q<ToolbarBreadcrumbs>("breadcrumbs");


        toolbarMenu.RegisterCallback<MouseEnterEvent>((evt) =>
        {

            // Refresh the menu options just before it's opened (on mouse enter)
            toolbarMenu.menu.MenuItems().Clear();
            var behaviourTrees = BehaviourTreeNS.EditorUtility.GetAssetPaths<BehaviourTree>();
            behaviourTrees.ForEach(path =>
            {
                var fileName = System.IO.Path.GetFileName(path);
                toolbarMenu.menu.AppendAction($"{fileName}", (a) =>
                {
                    var tree = AssetDatabase.LoadAssetAtPath<BehaviourTree>(path);
                    SelectNewTree(tree);
                });
            });

            if (EditorApplication.isPlaying) {
                    
                toolbarMenu.menu.AppendSeparator();

                var behaviourTreeInstances = Resources.FindObjectsOfTypeAll(typeof(BehaviourTreeHandler));
                foreach(var instance in behaviourTreeInstances) {
                    BehaviourTreeHandler behaviourTreeInstance = instance as BehaviourTreeHandler;
                    GameObject gameObject = behaviourTreeInstance.gameObject;
                    if (behaviourTreeInstance != null && gameObject.scene != null && gameObject.scene.name != null && behaviourTreeInstance.tree != null) {
                        
                        toolbarMenu.menu.AppendAction($"{gameObject.name} [{behaviourTreeInstance.tree.name}]", (a) => {
                            SelectNewTree(behaviourTreeInstance.tree);
                            Selection.activeObject = gameObject;
                            
                        });
                    }
                }
                
            }
            // toolbarMenu.menu.AppendSeparator();
            // toolbarMenu.menu.AppendAction("New Tree...", (a) => OnToolbarNewAsset());
        });
        treeView.OnNodeSelected -= OnNodeSelectionChanged;
        treeView.OnNodeSelected += OnNodeSelectionChanged;

        overlayView.OnTreeSelected -= SelectTree;
        overlayView.OnTreeSelected += SelectTree;
        Undo.undoRedoPerformed += OnUndoRedo;

        if (serializer == null)
        {
            //Debug.Log("showing overlay");
            overlayView.Show();
        }
        else
        {
            SelectTree(serializer.tree);
        }
    }
    // quand on fait ctrlZ
    void OnUndoRedo()
    {
        if (serializer != null)
        {
            serializer.serializedObject.Update();
            treeView.PopulateView(serializer);
        }
    }
    private void OnEnable()
    {
        Undo.undoRedoPerformed -= OnUndoRedo;
        Undo.undoRedoPerformed += OnUndoRedo;
        EditorApplication.playModeStateChanged -= OnPlayModeStateChanged;
        EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
    }

    private void OnDisable()
    {
        EditorApplication.playModeStateChanged -= OnPlayModeStateChanged;
    }
    private void OnPlayModeStateChanged(PlayModeStateChange obj)
    {
        switch (obj)
        {
            case PlayModeStateChange.EnteredEditMode:
                EditorApplication.delayCall += OnSelectionChange;
                break;
            case PlayModeStateChange.ExitingEditMode:
                break;
            case PlayModeStateChange.EnteredPlayMode:
                EditorApplication.delayCall += OnSelectionChange;
                break;
            case PlayModeStateChange.ExitingPlayMode:
                break;
        }
    }
    //selection d un arbre depuis le gameObject
    private void OnSelectionChange()
    {
        if (Selection.activeGameObject)
        {
            BehaviourTreeHandler handler = Selection.activeGameObject.GetComponent<BehaviourTreeHandler>();
            if (handler)
            {
                Debug.Log("openning existing tree from gameObject");
                SelectNewTree(handler.tree);
            }
        }
    }
    //envoi de l abre trouvé pour le serialisé puis l afficher

    void SelectNewTree(BehaviourTree tree) 
    {
        ClearBreadcrumbs();
        SelectTree(tree);
    }
    void SelectTree(BehaviourTree newTree)
    {
        // if (treeView == null) {
        //         return;
        //     }
        if (!newTree)
        {
            ClearSelection();
            return;
        }
        if (newTree != tree) {
                ClearSelection();
            }
        tree = newTree;
        serializer = new SerializedBehaviourTree(newTree);

        if (titleLabel != null)
        {
            string path = AssetDatabase.GetAssetPath(serializer.tree);
            if (path == "")
            {
                path = serializer.tree.name;
            }
            titleLabel.text = $"TreeView ({path})";
        }
        //on a plus besoin du menu de chargement
        overlayView?.Hide();
        // on affiche l arbre
        treeView.PopulateView(serializer);
        //blackboardView.Bind(serializer);
    }
    // public void OnTreeValidate()
    // {
    //     if(serializer != null && treeView != null)
    //     {
    //         treeView.OnGraphViewChanged();
    //     }
    // }
    void ClearSelection()
    {
        // tree = null;
        serializer = null;
        overlayView.Show();
        inspectorView?.Clear();
        treeView?.ClearView();
        overlayView?.Show();
    }
    void ClearIfSelected(string path)
    {
        if (serializer == null) {
                return;
            }
        if (AssetDatabase.GetAssetPath(serializer.tree) == path)
        {
            // Need to delay because this is called from a will delete asset callback
            EditorApplication.delayCall += () =>
            {
                SelectTree(null);
            };
        }
    }
    //quand on selectionne un noeud dans l arbre
    void OnNodeSelectionChanged(NodeView node)
    {
        //Debug.Log("updating inspector");
        inspectorView.UpdateSelection(serializer, node);
    }

    private void OnInspectorUpdate()
    {
        treeView?.UpdateNodeStates();
        // if (Application.isPlaying) {
        //         editorUpdate.Begin();
        //         treeView?.UpdateNodeStates();
        //         editorUpdate.End();
        //     }
    }
    public void PushSubTreeView(SubTree subtreeNode) {
            if (subtreeNode.treeAsset != null) {
                if (Application.isPlaying) {
                    SelectTree(subtreeNode.treeInstance);
                } else {
                    SelectTree(subtreeNode.treeAsset);
                }
            } else {
                Debug.LogError("Invalid subtree assigned. Assign a a behaviour tree to the tree asset field");
            }
        }

        public void PopToSubtree(int depth, BehaviourTree tree) {
            while (breadcrumbs != null && breadcrumbs.childCount > depth) {
                breadcrumbs.PopItem();
            }

            if (tree) {
                SelectTree(tree);
            }
        }

        public void ClearBreadcrumbs() {
            PopToSubtree(0, null);
        }

    internal void OnTreeValidate(BehaviourTree behaviourTree)
    {
        
        if(behaviourTree == tree && treeView != null && inspectorView != null && serializer != null)
        {
            // Debug.Log("OnTreeValidate yes");
            treeView.UpdateGraphNodes();
            // inspectorView.UpdateSelection(serializer,null);
        }
        
    }
}

#endif