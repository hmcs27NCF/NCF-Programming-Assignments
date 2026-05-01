using UnityEngine;

public class CatScript : MonoBehaviour
{
    private bool canScore = true;
    [SerializeField] private ScoreController scoreController;
    [SerializeField] private SoundController soundController;

    void OnTriggerEnter(Collider other)
    {
        if(other.transform.root.CompareTag("MainCamera"))
        {
            soundController.playMeowSound();
        }

        else if (other.CompareTag("Treat"))
        {
            if(canScore == true)
            {
                canScore = false;
                scoreController.addScore();
            }
            soundController.playMeowSound();
            Debug.Log("Cat got a treat!");
            Destroy(other.gameObject);
        }
    }
}
