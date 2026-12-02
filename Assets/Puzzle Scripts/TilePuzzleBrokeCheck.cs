using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TilePuzzleBrokeCheck : MonoBehaviour
{
    public SpriteRenderer Enabler;
    public bool isBorked = false;
    private bool OneWayGate = true;
    [SerializeField] public tilesPuzzle startGame;
    private void Update()
    {
        if (isBorked & OneWayGate)
        {
            Enabler.color = Color.red;
            OneWayGate = false;
            startGame.startGame();

        }
        else if (isBorked == false)
        {
            Enabler.color = Color.cyan;
            OneWayGate = true;
        }
    }

}