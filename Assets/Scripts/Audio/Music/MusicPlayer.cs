using UnityEngine;
using static MusicManager;

public class MusicPlayer : MonoBehaviour
{
    public void ChangeSong(int songName)
    {
        MusicManager.Instance.ChangeSong(songName);
    }

}
