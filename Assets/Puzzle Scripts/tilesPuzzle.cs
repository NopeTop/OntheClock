using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class tilesPuzzle : MonoBehaviour
{
    public int[,] puzzleGrid;
    public GameObject[] hitBoxes;

    public int[] startCord = new int[2];
    public int[] endCord = new int[2];

    [SerializeField] public Timer timer;
    public GameObject isBorked;
    
    public bool isCorrect;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void startGame()
    {
        puzzleGrid = new int[3, 4];

        randomizeCords();

        for(int y = 0; y < 3; y++)
        {
            for (int x = 0; x < 4; x++)
            {
                puzzleGrid[y, x] = 1;
            }
        }
        puzzleGrid[endCord[0], endCord[1]] = 0;
        puzzleGrid[startCord[0], startCord[1]] = 3;

        getPuzzleGrid();
        
    }
    private void randomizeCords()
    {
        
        startCord[0] = Random.Range(0, 3);
        endCord[0] = Random.Range(0, 3);

        startCord[1] = Random.Range(0, 4);
        endCord[1] = Random.Range(0, 4);
       
        if(startCord[0] == endCord[0] && startCord[1] == endCord[1])
        {
            randomizeCords();
        }
    }
    public bool MovePiece(int cord1, int cord2)
    {
        if(puzzleGrid[cord1,cord2] == 0)
        {
            return (false);
        }

        if(cord1+1 < 3 && puzzleGrid[cord1+1,cord2] == 0)
        {
            puzzleGrid[cord1 + 1, cord2] = puzzleGrid[cord1, cord2];
            puzzleGrid[cord1, cord2] = 0;
            return (true);
        }
        else if (cord1-1 >= 0 && puzzleGrid[cord1-1,cord2] == 0)
        {
            puzzleGrid[cord1 - 1, cord2] = puzzleGrid[cord1, cord2];
            puzzleGrid[cord1, cord2] = 0;
            return (true);
        }
        else if(cord2+1 < 4 && puzzleGrid[cord1,cord2+1] == 0)
        {
            puzzleGrid[cord1, cord2 + 1] = puzzleGrid[cord1, cord2];
            puzzleGrid[cord1, cord2] = 0;
            return (true);
        }
        else if(cord2-1 >= 0 && puzzleGrid[cord1,cord2-1] == 0)
        {
            puzzleGrid[cord1 , cord2 - 1] = puzzleGrid[cord1, cord2];
            puzzleGrid[cord1, cord2] = 0;
            return (true);
        }
        else
        
        return (false);
    }
    public void getPuzzleGrid()
    {
        string devlog = "";
        int dev = 0;
        foreach (int x in puzzleGrid)
        {
            dev++;
            devlog += x;
            if (dev % 4 == 0)
            {
                devlog += "\n";
            }


        }
        Debug.Log(devlog);
    }
    public bool isSolved()
    {
        if (puzzleGrid[endCord[0], endCord[1]] == 3)
        {
            Debug.Log("fucked");
            timer.fixMachine(isBorked);
            return (true);
        }
        return (false);
    }
}
