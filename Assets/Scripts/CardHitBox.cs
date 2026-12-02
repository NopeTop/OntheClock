using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CardHitBox : MonoBehaviour
{
    // Start is called before the first frame update
    public int number;
    [SerializeField] public cardCollection collecter;
    public Text text;
    public GameObject parent;
    public GameObject score;
    public void OnMouseEnter()
    {
        this.transform.localScale = this.transform.localScale * 1.1f;
    }
    public void OnMouseExit()
    {
        this.transform.localScale = this.transform.localScale / 1.1f;
    }
    private void OnMouseDown()
    {
        collecter.CardChoice(number, cardCollection.MachineCards);
        score.SetActive(true);
        parent.SetActive(false);
    }
    public void rename()
    {
        Debug.Log("collecter.CardChoice(number, cardCollection.MachineCards);");
        text.text = collecter.returnName(number);
    }
}
