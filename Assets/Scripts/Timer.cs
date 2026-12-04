using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Timer : MonoBehaviour
{
    public float score = 100;

    public Slider ClockTime;
    public float maxTime = 30f;
    public float TowerStability = 30f;
    public float TimeDialation;
    public float RecoveryRate;

    private int amountBroken;
    public float machineWeight;

    public string Lose;
    public string Win;

    [SerializeField] public GearBoxGame GearBox;
    public bool wincondition;

    public float timer;
    public float difficulty;
    public int[] durability;
    public GameObject[] Machines;
    public bool[] is_broken;

    public int numberOfMachines;
    public GameObject[] unaddedMachines;

    public scoreCounter scoreCounter;

    public GameObject CardSelection;
    private void Start()
    {
        StartGame();
        StatUpdate();
    }
    public void StatUpdate()
    {
        foreach(string x in CardList.cards)
        {
            if (x.Equals("Rush Hour"))
            {
                TimeDialation *= 1.4f;
            }
            else if (x.Equals("Budget Cuts"))
            {
                difficulty *= .7f;
            }
            else if (x.Equals("Decaf"))
            {
                RecoveryRate *= .7f;
            }
            else if (x.Equals("FuseBox"))
            {
                Machines[0] = unaddedMachines[0];
            }
            else if (x.Equals("Tiles"))
            {
                Machines[1] = unaddedMachines[1];
            }
        }

    }
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            TowerStability = 10000000000000;
        }
        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            LoadWin();
        }if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            SceneManager.LoadScene("ClockTowerRoom");
        }
        if (wincondition == false)
        {

            timer += Time.deltaTime  * TimeDialation;
            if(timer >= difficulty)
            {
                timer = 0;
                for (int i = 0; i < Machines.Length; i++)
                {
                    if (Machines[i] != null)
                    {
                        if (is_broken[i] == false)
                        {
                            int chanceToBreak = Random.Range(1, durability[i]);
                            if (chanceToBreak == 1)
                            {
                                durability[i] = Random.Range(9,13);
                                is_broken[i] = true;
                                amountBroken++;
                                Machines[i].GetComponent<BrokenCheck>().isBorked = true;


                            }
                            else
                            {
                                durability[i]--;
                            }
                        }
                    }
                }
            }
        }
        if(amountBroken == 0 && TowerStability < maxTime)
        {
            TowerStability += Time.deltaTime*RecoveryRate*TimeDialation;
        }
        TowerStability -= Time.deltaTime * (TimeDialation * (amountBroken/machineWeight));
        ClockTime.value = TowerStability;
        score -= Time.deltaTime * .5f;
        if(TowerStability <= 0 )
        {
            CardList.cards.Clear();
            SceneManager.LoadScene("lose");
        }
        if(GearBox.score == 6)
        {
            TimeDialation = 0;
            LoadWin();
        }
    }
    public void StartGame()
    {
        TowerStability = maxTime;
        durability = new int[Machines.Length];
        is_broken = new bool[Machines.Length];
        for (int i = 0; i < durability.Length; i++)
        {
            durability[i] = 12;
            is_broken[i] = false;
        }
    }
    public void fixMachine(GameObject x)
    {
        for(int i = 0;  i < Machines.Length; i++)
        {
            if(Machines[i] == x)
            {
                is_broken[i] = false;
                amountBroken--;

                x.GetComponent<BrokenCheck>().isBorked = false;
                break;
            }
            else
            {
                durability[i] += 2;
            }
        }
    }

    public void LoadWin()
    {
        wincondition = true;
        CardSelection.SetActive(true);
        scoreCounter.Score = (int)score;
        CardSelection.GetComponent<cardCollection>().disableMachines();

    }
}
