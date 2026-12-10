using System.Collections.Generic;
using UnityEngine;

public class GridSystem : MonoBehaviour
{
    [SerializeField] private Vector2Int gridSize;

    [SerializeField] private float distanceScale;
    [SerializeField] private CellPrefabDatabase cellPrefabDatabase;

    [SerializeReference] private Cell[] gridData;//doesn't it makes more since for a 3D array? Shit... (ignore for now, not super important)

    public bool BuildGrid(Vector2Int size, CellType foundationType) //Should foundation cells be seperate?
    {
        //Case for if CellPrefabDatabase doesn't have an adjacent prefab for CellType
        if((int)foundationType > cellPrefabDatabase.cellPrefabs.Length)
        {
            return false;
        }

        //Setup for GridSystem script
        gridData = new Cell[size.x * size.y];

        gridSize = size;

        //Build Cells and set data in gridData
        for (int row = 0; row < size.x; row++)
        {
            for(int column = 0; column < size.y; column++)
            {
                //Create Cell data
                Cell foundationCell = new Cell(foundationType, new Vector2Int(row, column), 0, true, false);

                //Instantiate prefab
                GameObject cellPrefab = cellPrefabDatabase.cellPrefabs[(int)foundationType];
                Vector3 cellPosition = new Vector3(row * distanceScale, 0, column * distanceScale);
                foundationCell.cellObject = Instantiate(cellPrefab, cellPosition, cellPrefab.transform.rotation, this.transform);

                gridData[(row * gridSize.y) + column] = foundationCell;
            }
        }

        return true;
    }
    public void DestroyGridInEditor()
    {
        if(gridData == null)
        {
            return;
        }
        if(gridData.Length == 0)
        {
            gridSize = new Vector2Int(0,0);
            return;
        }

        for(int i = 0; i < gridData.Length; i++)
        {
            //Cell cell = gridData[i];
            Cell cell = gridData[i];

            //Destroy everything above cell
            for(Cell cur = gridData[i]; cur != null; cur = cur.aboveCell)
            {
                DestroyImmediate(cur.cellObject);
            }

            //Only in editor
            DestroyImmediate(cell.cellObject);

            gridData[i] = null;
        }

        gridData = null;
    }
    public void DestroyGrid()
    {
        if (gridData == null)
        {
            return;
        }
        if (gridData.Length == 0)
        {
            gridSize = new Vector2Int(0, 0);
            return;
        }

        for (int i = 0; i < gridData.Length; i++)
        {
            //Cell cell = gridData[i];
            Cell cell = gridData[i];

            //Destroy everything above cell
            for (Cell cur = gridData[i]; cur != null; cur = cur.aboveCell)
            {
                Destroy(cur.cellObject);
            }

            //Only in editor
            Destroy(cell.cellObject);

            gridData[i] = null;
        }

        gridData = null;
    }
    public Cell GetFoundationCell(Vector2Int gridPos)
    {
        if(gridPos.x > gridSize.x || gridPos.y > gridSize.y)
        {
            return null;
        }

        return gridData[CoordinateToIndex(gridPos)]; 
    }
    public Vector2Int GetSize()
    {
        return gridSize;
    }

    //Places cell ontop of the highest cell at the given position
    public bool PlaceCell(Vector2Int gridPos, CellType cellType)
    {
        //Get the highest cell
        Cell topCell = GetFoundationCell(gridPos);

        if(topCell == null)
        {
            Debug.Log(gridPos);
            return false;
        }

        while(topCell.aboveCell != null)
        {
            topCell = topCell.aboveCell;
        }



        //Build Cell
        Cell cell = new Cell(cellType, gridPos, topCell.gridHeight + 1, true, false);

        Vector3 cellPos = new Vector3(gridPos.x * distanceScale, cell.gridHeight * distanceScale, gridPos.y * distanceScale);
        GameObject cellPrefab = cellPrefabDatabase.cellPrefabs[(int)cellType];

        cell.cellObject = Instantiate(cellPrefab, cellPos, cellPrefab.transform.rotation, this.transform);

        //Set cell above the highest cell
        topCell.aboveCell = cell;
        //Set previous top cell to below new cell
        cell.belowCell = topCell;

        //Cell Linkage Visual:
        //topCell <- cell = cell.belowCell
        //topCell -> cell = topCell.aboveCell

        return true;
    }
    public bool DeleteCell(Vector2Int gridPos, int gridHeight)
    {
        Cell cell = GetFoundationCell(gridPos);

        

        if (cell.gridHeight < gridHeight) //cell is above foundation
        {
            while (cell.aboveCell != null)
            {
                cell = cell.aboveCell;

                Debug.Log(cell.gridHeight);
                if (cell.gridHeight == gridHeight)
                {
                    //Attempt to delete cell
                    bool cellDeleted = DeleteCell(cell);

                    return cellDeleted;
                }
            }
        }
        else if(cell.gridHeight > gridHeight) //cell is below foundation
        {
            while (cell.belowCell != null)
            {
                cell = cell.belowCell;

                if (cell.gridHeight == gridHeight)
                {
                    //Attempt to delete cell
                    bool cellDeleted = DeleteCell(cell);

                    return cellDeleted;
                }
            }
        }

        return false;
    }


    private bool DeleteCell(Cell cell)
    {
        //cannot delete foundation
        if(cell.isFoundation)
        {
            return false;
        }
        //cannot delete non-destroyable cells
        if(!cell.destroyable)
        {
            return false;
        }

        //Link aboveCell to previous cell
        //belowCell<->cell<->aboveCell
        //   belowCell<->aboveCell

        Cell belowCell = cell.belowCell;
        Cell aboveCell = cell.aboveCell;

        if(belowCell != null)
            belowCell.aboveCell = aboveCell;
        if (aboveCell != null)
            aboveCell.belowCell = belowCell;

        //Safe to delete Cell
        Destroy(cell.cellObject);

        return true;
    }

    public float GetDistanceScale()
    {
        return distanceScale;
    }

    //Probably not of use anymore...

    //Returns true if cell is successfully inserted
    public bool InsertCell(Vector2Int gridPos, Cell cell)
    {
        if (gridPos.x > gridSize.x || gridPos.y > gridSize.y)
        {
            return false;
        }

        gridData[CoordinateToIndex(gridPos)] = cell;

        return true;
    }
    //Returns true if cell is successfully removed
    public bool RemoveCell(Vector2Int gridPos)
    {
        if (gridPos.x > gridSize.x || gridPos.y > gridSize.y)
        {
            return false;
        }

        gridData[CoordinateToIndex(gridPos)] = null;

        return true;
    }

    private int CoordinateToIndex(Vector2Int gridPos)
    {
        //"(Row * Column Size) + Column"  <- formula for 2D index traveling on 1D array
        return (gridPos.x * gridSize.y) + gridPos.y;
    }
}