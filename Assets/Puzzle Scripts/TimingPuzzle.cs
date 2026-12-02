using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TimingPuzzle : MonoBehaviour
{
    public float[] Times;
    public float[] TimeSpeed;
    public float time;
    private int CurrentSwitch;
    private bool Back;
    public Slider[] skillTimers;
    public Slider[] skillBars;
    [SerializeField] public Timer Fix;
    private bool isActive;
    public GameObject isBroke;
    public ColorBlock FirstColor;

    private float lowEnd = 1.5f;
    private float highEnd = 2.5f;

    public void Start()
    {
        foreach(string x in CardList.cards)
        { 
            if(x == "shortFuse")
            {
                lowEnd *= 1.5f;
                highEnd *= 1.5f;
            }
            FirstColor = skillBars[0].colors;
        }
    }
    public void StartPuzzle()
    {
        CurrentSwitch = 0;
        Times = new float[4];
        TimeSpeed = new float[4];
        isActive = true;
        for(int i = 0; i < Times.Length; i++)
        {
            Times[i] = Random.Range(0f,4f);
            TimeSpeed[i] = Random.Range(lowEnd,highEnd);
            skillBars[i].value = Times[i];
        }
        for(int x = 0; x < Times.Length;x++)
        {
            ColorBlock cb = skillBars[x].colors;
            cb.normalColor = Color.red;
            skillBars[x].colors = cb;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(Back && isActive)
        {
            time -= Time.deltaTime * TimeSpeed[CurrentSwitch];
        }
        else if(isActive)
        {
            time += Time.deltaTime * TimeSpeed[CurrentSwitch];
        }
        skillTimers[CurrentSwitch].value = time;
        if(time <= 0)
        {
            Back = false;
        }
        else if (time >= 4)
        {
            Back = true;
        }
        if(Input.GetKeyDown("space"))
        {
            if(time < Times[CurrentSwitch]+.2 && time > Times[CurrentSwitch]-.2)
            {
                if (CurrentSwitch == 3)
                {
                    ColorBlock cb = skillBars[CurrentSwitch].colors;
                    cb.normalColor = Color.green;
                    skillBars[CurrentSwitch].colors = cb;
                    isBroke.GetComponent<BrokenCheck>().isBorked = false;
                    Fix.fixMachine(isBroke);
                    isActive = false;
                }
                else
                {
                    ColorBlock cb = skillBars[CurrentSwitch].colors;
                    cb.normalColor = Color.green;
                    skillBars[CurrentSwitch].colors = cb;
                    CurrentSwitch++;
                }
                skillBars[CurrentSwitch].value = Times[CurrentSwitch];
                Debug.Log("works "+ CurrentSwitch);
                
            }
            else
            {
                if(CurrentSwitch > 0)
                    CurrentSwitch--;
                skillBars[CurrentSwitch].value = Times[CurrentSwitch];
            }
        }
    }
}
