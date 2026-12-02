using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BrokenCheck : MonoBehaviour
{
    public SpriteRenderer Enabler;
    public bool isBorked = false;
    private bool OneWayGate = true;
    [SerializeField] public TimingPuzzle startGame;
    [SerializeField] public tilesPuzzle startGameTile;
    private void Update()
    {
        if (isBorked & OneWayGate & startGame != null)
        {
            Enabler.color = Color.red;
            OneWayGate = false;
            startGame.StartPuzzle();

        }
        if(startGameTile != null & isBorked & OneWayGate)
        {
            startGameTile.startGame();
            Enabler.color = Color.red;
            OneWayGate = false;
        }
        if(isBorked == false)
        {
            Enabler.color = Color.white;
            OneWayGate = true;
        }
    }
}
