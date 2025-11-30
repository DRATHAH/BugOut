using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance;

    [SerializeField] private AudioSource musicSource;

    [Header("Music Clips")]
    [SerializeField] private AudioClip[] musicClip;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public void ChangeSong(int songName)
    {
        AudioClip audioClip = musicClip[songName];
        if (audioClip == musicSource.clip)
        {
            return;
        }
        Debug.Log("Changing song to " + songName);
        musicSource.clip = audioClip;
        musicSource.Play();
    }

}
