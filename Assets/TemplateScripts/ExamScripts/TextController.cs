using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class TextController : MonoBehaviour
{
    public TMP_Text Text;
    public TMP_Text Score;
    public DuplicationScript d;

    void Update()
    {
        Score.text = $"Points: {d.getPoints()}/3";
    }

    public void setText()
    {
        if(d.getPoints() < 3)
        {
            Text.text = "You are on top of the world.";
        }
        else if(d.getPoints() >= 3)
        {
            Text.text = "We are closed!";
        }
    }

    public void removeText()
    {
        Text.text = " ";
    }
}
