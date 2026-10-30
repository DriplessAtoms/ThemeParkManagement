using UnityEngine;

public class GridSystem
{
    private int xSize;
    private int ySize;

    private uint[,] gridData;

    //We need something that defines these unsigned integers

    public GridSystem(int xSize, int ySize)
    {
        gridData = new uint[xSize, ySize];
        this.xSize = xSize;
        this.ySize = ySize;
    }
    public uint GetData(Vector2Int gridPos)
    {
        if(gridPos.x > xSize || gridPos.y > ySize)
        {
            return 0; //0 is NULL data
        }

        return gridData[gridPos.x, gridPos.y];
    }
    public Vector2Int GetSize()
    {
        return new Vector2Int(xSize, ySize);
    }
}