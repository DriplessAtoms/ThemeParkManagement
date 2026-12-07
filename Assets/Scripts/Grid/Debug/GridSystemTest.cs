using UnityEngine;

public class GridSystemTest : MonoBehaviour
{
    [SerializeField] public GameObject[] gridData;

    public void BuildGrid(GameObject foundation, Vector2Int size)
    {
        gridData = new GameObject[size.x*size.y];
        for(int row = 0; row < size.x; row++)
        {
            for(int column = 0; column < size.y; column++)
            {
                gridData[(row*size.x) + column] = Instantiate(foundation, this.gameObject.transform);
                //gridData[(row * size.x) + column].AddComponent<Cell>();
            }
        }
    }

}
