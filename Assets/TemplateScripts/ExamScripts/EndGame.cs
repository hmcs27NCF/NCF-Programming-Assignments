using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class EndGame : MonoBehaviour
{
    private float cooldown = 30f;
    private bool canEnd = false;

    public void Update()
    {
        if (cooldown > 0f)
        {
            cooldown -= Time.deltaTime;
        }
        else
        {
            if (!canEnd)
            {
                Debug.Log("Cooldown over. Exit ready.");
            }
            canEnd = true;
        }
    }

    public void gameEnd()
    {
        if (canEnd)
        {
            Debug.Log("Exiting...");
            Application.Quit();
        }
        else
        {
            Debug.Log("Cannot exit yet.");
        }
    }
}
    
