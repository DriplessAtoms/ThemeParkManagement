using UnityEngine;

[CreateAssetMenu(fileName = "CellAttributes", menuName = "Scriptable Objects/CellAttributes")]
public class CellAttributes : ScriptableObject
{
    [Header("Attributes")]
    public bool OwnedPlot; //player can modify cell
    int amountOfSpaces;

}
