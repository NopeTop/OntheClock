using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Disabler : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject[] obj;
    public void Disable()
    {
        for (int x = 0; x < obj.Length; x++)
        {
            obj[x].SetActive(false);
        }
        this.gameObject.SetActive(false);
    }
    public void Enable()
    {
        for (int x = 0; x < obj.Length; x++)
        {
            obj[x].SetActive(true);
        }
    }
}
