using UnityEngine;
using System.Collections.Generic;

public class GuestSystem : MonoBehaviour
{
    [SerializeField] public List<Guest> guests = new List<Guest>();
    [SerializeField] public AttractionManager attractionManager;

    [SerializeField] public GridSystem gridSystem;

    [SerializeField] public float tickSpeed = 1;

    [SerializeField] private GameObject guestPrefab;

    private float timeCount = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        timeCount = 0;   
    }

    // Update is called once per frame
    void Update()
    {
        //Update guest state per second

        timeCount += Time.deltaTime * tickSpeed;

        if (timeCount >= 1)
        {
            for (int i = 0; i < guests.Count; i++)
            {
                //UpdateGuestDecision(guests[i]);
                UpdateGuestPosition(guests[i]);
            }

            timeCount = 0;
        }
    }

    private void UpdateGuestDecision(Guest guest)
    {
        
    }
    private void UpdateGuestPosition(Guest guest)
    {
        //Currently will go forward and then rotate right until it finds another path and change its current direction to that
        
        //Check each direction
        for (int i = 0; i < 360; i += 90)
        {
            float directionRad = Mathf.Atan2(guest.direction.x, guest.direction.y);
            float directionDeg = (directionRad * 180) / Mathf.PI;

            //convert degrees to radian
            float rad = (Mathf.PI * (i + directionDeg)) / 180;





            Vector2Int direction = new Vector2Int((int) Mathf.Sin(rad), (int) Mathf.Cos(rad));

            

            Cell nextCell = gridSystem.GetCell(guest.gridPos + direction, guest.gridHeight);

            if (nextCell != null)
            {
                //I want to abstract this to just a path, not a specific path type
                if (nextCell.cellType == CellType.GravelPath)
                {
                    guest.gridPos = nextCell.gridPosition;
                    guest.gridHeight = nextCell.gridHeight;

                    guest.guestObject.transform.position = gridSystem.GridPosToWorldPos(nextCell.gridPosition, nextCell.gridHeight - 1);

                    guest.direction = direction;
                    Debug.Log("New Forward Direction" + direction);
                    return;
                }
            }
        }
    }


    //Fine for now
    public void SpawnGuest()
    {
        Guest guest = new Guest();


        Vector3 worldPos = gridSystem.GridPosToWorldPos(guest.gridPos, guest.gridHeight - 1);

        guest.guestObject = Instantiate(guestPrefab, worldPos, guestPrefab.transform.rotation, this.transform);

        guests.Add(guest);
    }
}