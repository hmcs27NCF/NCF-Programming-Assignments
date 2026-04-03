using UnityEngine;
using UnityEngine.Events;
using TMPro;
using System.Collections.Generic;
using System.Collections;

public class ScoreController : MonoBehaviour
{
    private int score = 0;

    public TMP_Text ScoreText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        ScoreText.text = $"Score: {score}";
    }

    public void addScore()
    {
        score = score + 1;
        Debug.Log("Added 1 to score\nCurrent Score:" + score);
    }
}
