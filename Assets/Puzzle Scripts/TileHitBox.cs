using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TileHitBox : MonoBehaviour
{
    public int x;
    public int y;
    [SerializeField] public tilesPuzzle tilesPuzzle;
    public GameObject correct;
    private void OnMouseDown()
    {
        Debug.Log(tilesPuzzle.MovePiece(y, x));
        tilesPuzzle.getPuzzleGrid();
        tilesPuzzle.isSolved();
    }
    public void Update()
    {
        if(tilesPuzzle.puzzleGrid[y,x] == 1)
        {
            this.GetComponent<SpriteRenderer>().color = Color.yellow;
        }
        else if (tilesPuzzle.puzzleGrid[y, x] == 3)
        {
            this.GetComponent<SpriteRenderer>().color = Color.red;
        }
        else if (tilesPuzzle.puzzleGrid[y, x] == 0)
        {
            this.GetComponent<SpriteRenderer>().color = Color.white;
        }

        if(x == tilesPuzzle.endCord[1] && y == tilesPuzzle.endCord[0])
        {
            correct.GetComponent<SpriteRenderer>().color = Color.red;
        }
    }
}
