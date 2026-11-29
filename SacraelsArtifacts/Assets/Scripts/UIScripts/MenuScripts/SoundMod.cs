using UnityEngine;

public class SoundMod : MonoBehaviour
{
    public void ChangeVolume(float volume)
    {
        AudioListener.volume = volume;
    }
}
