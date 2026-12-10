using System;
using UnityEngine;

[Serializable]
public class Cell
{
    [SerializeField] public CellType cellType;
    [SerializeField] public Vector2Int gridPosition;
    [SerializeField] public int gridHeight;

    [SerializeReference] public Cell aboveCell; //closest cell above this cell
    [SerializeReference] public Cell belowCell; //closest cell below this cell

    [SerializeField] public bool destroyable;
    [SerializeField] public bool isFoundation;

    [SerializeField] public GameObject cellObject; //Will take up a lot of memory, but it's the quickest solution...
    
    public Cell(CellType cellType, Vector2Int gridPosition, int gridHeight, bool destroyable, bool isFoundation)
    {
        this.cellType = cellType;
        this.gridPosition = gridPosition;
        this.gridHeight = gridHeight;
        this.aboveCell = null;
        this.belowCell = null;
        this.destroyable = destroyable;
        this.isFoundation = isFoundation;
    }
}