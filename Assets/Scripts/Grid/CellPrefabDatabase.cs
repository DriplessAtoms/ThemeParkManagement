using UnityEngine;

public enum CellType
{
    Grass = 0,
    GravelPath = 1,
    QueueEntry = 2,
}

[CreateAssetMenu(fileName = "CellPrefabDataBase", menuName = "Scriptable Objects/CellPrefabDatabase")]
public class CellPrefabDatabase : ScriptableObject
{
    public GameObject[] cellPrefabs;
}
