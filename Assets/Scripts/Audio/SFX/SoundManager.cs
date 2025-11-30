using UnityEngine;

public class SoundManager : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;

    [Header("Sound Effects")]
    [SerializeField] private AudioClip[] soundEffects;

     public void PlaySound(int soundID)
    {
        AudioClip audioClip = soundEffects[soundID];
        Debug.Log("Playing Sound: " +  soundID);
        audioSource.clip = audioClip;
        audioSource.Play();
    }

}
