using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UIElements;
using UnityEditor;

public class GridEditorWindow : EditorWindow
{
    [MenuItem("ThemeParkManagement Tools/Grid Editor Window")]
    public static void ShowExample()
    {
        GridEditorWindow window = GetWindow<GridEditorWindow>();
        window.titleContent = new GUIContent("GridEditorWindow");
    }
    public void CreateGUI()
    {
        VisualElement root = rootVisualElement;

        Label label = new Label("Fuck You Ryan");
        root.Add(label);

        Button button = new Button();
        button.name = "button";
        button.text = "Button to kill Ryan";
        button.clicked += Poop;
        root.Add(button);



        Toggle toggle = new Toggle();
        toggle.name = "toggle";
        toggle.label = "Torture Ryan Toggle:";
        root.Add(toggle);



        Button updateGridButton = new Button();
        updateGridButton.name = "updateGrid";
        updateGridButton.text = "Update Grid";
        root.Add(updateGridButton);

       
    }
    void Poop()
    {
        Debug.Log("Fuck you Ryan");
    }
}