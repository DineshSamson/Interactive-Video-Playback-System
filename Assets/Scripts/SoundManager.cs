using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public AudioSource buttonClick;
    public AudioSource warningMenuSound;
   
    public void ButtonClickSound()
    {
        buttonClick.Play();
    }

    public void WarningMenuSound()
    {
        warningMenuSound.Play();
    }
}
