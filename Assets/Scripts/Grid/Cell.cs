using System;
using UnityEngine;

[Serializable]
public class Cell
{
    public CellType cellType;
    public Vector2Int gridPosition;
    public int gridHeight;
    public Cell aboveCell; //closest cell above this cell

    public GameObject cellObject; //Will take up a lot of memory, but it's the quickest solution...
    
    public Cell(CellType cellType, Vector2Int gridPosition, int gridHeight)
    {
        this.cellType = cellType;
        this.gridPosition = gridPosition;
        this.gridHeight = gridHeight;
        this.aboveCell = null;
    }
}