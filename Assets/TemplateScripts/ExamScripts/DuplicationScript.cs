using UnityEngine;
using System.Collections;
using System.Collections.Generic;


public class DuplicationScript : MonoBehaviour
{
    // Uses "Instantiate" to make multiple coconuts at the coconut's starting position. If there are more than 3 coconuts, it does not duplicate them.
    // Purpose: Fulfill requirement 5(a).
    public GameObject myCoconut;
    public Camera cam;

    private int points = 0;
    private int n = 0;

    public int getPoints()
    {
        return points;
    }

    public void duplicateObject()
    {

        cam = Camera.main;

            if (n < 3) {
                Debug.Log("duplicating Coconut...");
                Instantiate(myCoconut);
                n = n + 1;
                points = n;
                Debug.Log(points);
        }
            else if (n >= 3){
                Debug.Log("Too many Coconuts. Cannot duplicate.");
            }
            else
            {
                Debug.Log("Cannot duplicate.");
            }
        }
    }
            
