using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class scoreCounter : MonoBehaviour
{
    // Start is called before the first frame update
    public float CurrentScore;
    public int Score;
    public float time = 10;
    public Text text;
    public GameObject Button;
    private bool Gate = true;
    public void Update()
    {
        if (Score >= CurrentScore)
        {

            CurrentScore += Time.deltaTime * time;
            text.text = "" + (int)CurrentScore;
            time += Time.deltaTime * 1.8f;
        }
        else if(Gate == true)
        {
            text.text = "" + Score;
            CardList.score += Score;
            Button.SetActive(true);
            Gate = false;
        }
    }

}
