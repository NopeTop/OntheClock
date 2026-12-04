using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckTime : MonoBehaviour
{
    // Start is called before the first frame update
    public TimingPuzzle timing;
    public void OnMouseDown()
    {
        timing.CheckRight();
    }
}
