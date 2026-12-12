using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CellSelectionInput : MonoBehaviour
{
    [SerializeField] public Camera cam;
    [SerializeField] public GameObject selectionVisual;
    [SerializeField] public GridSystem currentGrid;

    [SerializeField] TMP_Dropdown cellDropdown;
    [SerializeField] Toggle deleteToggle;

    private void Update()
    {
        if(true) //Redundant, but I'm lazy
        {
            Vector3 mousePos = Input.mousePosition;

            Ray ray = cam.ScreenPointToRay(mousePos);
            RaycastHit hit;

            if(Physics.Raycast(ray, out hit, Mathf.Infinity))
            {
                //check if it's a tile
                //get position info
                //place selection box on top of selection
                selectionVisual.SetActive(true);
                selectionVisual.transform.position = hit.transform.position + new Vector3(0,0.001f, 0); //0.001f y value offset to avoid clipping

                if(Input.GetMouseButtonDown(0) && !deleteToggle.isOn)
                {
                    //Place Tile


                    CellType cellType = (CellType)cellDropdown.value;

                    //Convert world coordinates to grid coordinates
                    Vector3 worldToGrid = hit.transform.position / currentGrid.GetDistanceScale();
                    Vector2Int cellPos = new Vector2Int((int)worldToGrid.x, (int)worldToGrid.z);
                    int cellHeight = (int)worldToGrid.y;

                    currentGrid.PlaceCell(cellPos, cellHeight, cellType);
                }
                else if(Input.GetMouseButtonDown(0) && deleteToggle.isOn)
                {
                    CellType cellType = (CellType)cellDropdown.value;

                    //Convert world coordinates to grid coordinates
                    Vector3 worldToGrid = hit.transform.position / currentGrid.GetDistanceScale();
                    Vector2Int cellPos = new Vector2Int((int)worldToGrid.x, (int)worldToGrid.z);
                    int cellHeight = (int)worldToGrid.y;
                    Debug.Log(cellHeight);
                    Debug.Log(currentGrid.DeleteCell(cellPos, cellHeight));
                }
            }
            else
            {
                if (selectionVisual.activeSelf)
                    selectionVisual.SetActive(false);
            }
        }
    }
}
