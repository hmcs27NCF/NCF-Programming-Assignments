using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class SceneChange : MonoBehaviour
{
    // changes the scene to defaultRoom2.
    // Purpose: fulfill "Change from Scene 1 to Scene 2 on object clicked" requirement.
    public void sceneChange()
    {
        SceneManager.LoadScene("defaultRoom2");
        Debug.Log("scene changed");
    }
}
