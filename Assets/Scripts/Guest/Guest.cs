using UnityEngine;

public class Guest
{
    [SerializeField] public GameObject guestObject;
    [SerializeField] public Vector2Int gridPos = new Vector2Int(0,0);
    [SerializeField] public int gridHeight = 1;
    [SerializeField] public Vector2Int direction = new Vector2Int(0, 1);

    //Tolerance (lower, the less rides they'll go on)
    [SerializeField] public float intensityTolerance = 0;
    [SerializeField] public float nauseaTolerance = 0;

    //Other Guest Attributes
    [SerializeField] public float guestSpeed = 1;

    //Where the guests wants to go
    [SerializeField] public Vector2Int destinationGridPos;
    [SerializeField] public int destinationGridHeight;

    
    //Guest State
}