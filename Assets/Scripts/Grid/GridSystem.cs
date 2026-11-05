using UnityEngine;
using UnityEngine.Rendering;

public class GridSystem
{
    private int xSize;
    private int ySize;

    private Cell[,] gridData;//doesn't it makes more since for a 3D array? Shit...

    //We need something that defines these unsigned integers

    public GridSystem(int xSize, int ySize)
    {
        gridData = new Cell[xSize, ySize];
        this.xSize = xSize;
        this.ySize = ySize;
    }
    public Cell GetCell(Vector2Int gridPos)
    {
        if(gridPos.x > xSize || gridPos.y > ySize)
        {
            return null;
        }

        return gridData[gridPos.x, gridPos.y];
    }
    public Vector2Int GetSize()
    {
        return new Vector2Int(xSize, ySize);
    }
    //Returns true if cell is successfully inserted
    public bool InsertCell(Vector2Int gridPos, Cell cell)
    {
        if (gridPos.x > xSize || gridPos.y > ySize)
        {
            return false;
        }

        gridData[gridPos.x, gridPos.y] = cell;

        return true;
    }
    //Returns true if cell is successfully removed
    public bool RemoveCell(Vector2Int gridPos)
    {
        if (gridPos.x > xSize || gridPos.y > ySize)
        {
            return false;
        }

        gridData[gridPos.x, gridPos.y] = null;

        return true;
    }
}