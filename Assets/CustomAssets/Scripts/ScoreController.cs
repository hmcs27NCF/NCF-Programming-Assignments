using UnityEngine;
using UnityEngine.Events;
using TMPro;
using System.Collections.Generic;
using System.Collections;

public class ScoreController : MonoBehaviour
{
    private int score = 0;
    private bool scoreRocks;
    private bool scoreLanterns;
    private SceneChange sc;

    public TMP_Text ScoreText;
    public TMP_Text TriggerText;

    IEnumerator TimeToReset()
    {
        yield return new WaitForSeconds(5f);
        sc.ChangeScene("EndingScene");
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sc = GetComponent<SceneChange>();

        TriggerText.text = "";
        scoreRocks = true;
        scoreLanterns = true;
    }

    // Update is called once per frame
    void Update()
    {
        ScoreText.text = $"Zen Level: {score}/4";
        if(score >= 4)
        {
            TriggerText.text = "Zen Achieved";
            StartCoroutine(TimeToReset());
        }
    }

    public void addScore()
    {
        score = score + 1;
        Debug.Log("Added 1 to score\nCurrent Score:" + score);
    }

    public void addScoreRocks()
    {
        if(scoreRocks == true)
        {
            score = score + 1;
            Debug.Log("Added 1 to score\nCurrent Score:" + score);
            scoreRocks = false;
        }
    }

    public void addScoreLanterns()
    {
        if(scoreLanterns == true)
        {
            score = score + 1;
            Debug.Log("Added 1 to score\nCurrent Score:" + score);
            scoreLanterns = false;
        }
    }
}
