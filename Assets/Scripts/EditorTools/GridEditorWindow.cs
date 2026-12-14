using UnityEngine;
using System.Collections.Generic;
#if UNITY_EDITOR
using UnityEngine.UIElements;
using UnityEditor;
using UnityEditor.Search;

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

        Label label = new Label("Customize Grid");
        root.Add(label);

        /*Toggle toggle = new Toggle();
        toggle.name = "toggle";
         root.Add(toggle);*/


        ObjectField gridSystemField = new ObjectField();
        gridSystemField.name = "gridSystemField";
        gridSystemField.label = "Place grid you want to edit here:";
        gridSystemField.objectType = typeof(GridSystem);
        root.Add(gridSystemField);

        Vector2IntField gridSize = new Vector2IntField();
        gridSize.name = "gridSize";
        gridSize.label = "Grid Size";
        root.Add(gridSize);
        


        EnumField cellType = new EnumField("Cell Type", CellType.Grass);
        cellType.name = "cellType";
        cellType.label = "Default Cell";
        root.Add(cellType);

        Button buildGridButton = new Button();
        buildGridButton.name = "buildGrid";
        buildGridButton.text = "Build Grid";
        buildGridButton.clicked += () => BuildGrid(gridSystemField.value as GridSystem, gridSize.value, (CellType)cellType.value); //I don't understand lambdas much :(
        root.Add(buildGridButton);



        //Individual tile placement

        Label placeCellLabel = new Label("Place Individual Cell");
        root.Add(placeCellLabel);

        Vector2IntField cellPlacementPos = new Vector2IntField();
        cellPlacementPos.name = "cellPlacementPos";
        cellPlacementPos.label = "Cell Placement Position";
        root.Add(cellPlacementPos);

        EnumField cellPlacementType = new EnumField(CellType.Grass);
        cellPlacementType.name = "cellPlacementType";
        cellPlacementType.label = "Cell Type";
        root.Add(cellPlacementType);

        Button placeCellButton = new Button();
        placeCellButton.name = "placeCellButton";
        placeCellButton.text = "Place Individual Cell";
        placeCellButton.clicked += () => PlaceCell(gridSystemField.value as GridSystem, cellPlacementPos.value, (CellType)cellPlacementType.value);
        root.Add(placeCellButton);

    }
    void BuildGrid(GridSystem gridSystem, Vector2Int gridSize, CellType cellType)
    {
        gridSystem.DestroyGridInEditor();
        gridSystem.BuildGrid(gridSize, cellType);
    }
    void PlaceCell(GridSystem gridSystem, Vector2Int gridPos, CellType cellType)
    {
        gridSystem.PlaceCell(gridPos, cellType);
    }
}
#endif