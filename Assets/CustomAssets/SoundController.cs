using UnityEngine;

public class SoundController : MonoBehaviour
{
    public AudioSource popSound;

    public void playSound()
    {
        popSound.Play();
    }
}
