using UnityEngine;
using UnityEngine.Events;
using TMPro;
using System.Collections.Generic;
using System.Collections;

public class ScoreController : MonoBehaviour
{
    private int score = 0;

    public TMP_Text ScoreText;
    public TMP_Text TriggerText;

    IEnumerator TimeToReset()
    {
        yield return new WaitForSeconds(2f);
        TriggerText.text = "";
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        TriggerText.text = "";
    }

    // Update is called once per frame
    void Update()
    {
        ScoreText.text = $"Score: {score}";

        if(OVRInput.GetDown(OVRInput.Button.PrimaryIndexTrigger))
        {
            TriggerText.text = "!! TRIGGER PRESSED !!";

            StartCoroutine(TimeToReset());

        }
    }

    public void addScore()
    {
        score = score + 1;
        Debug.Log("Added 1 to score\nCurrent Score:" + score);
    }
}
