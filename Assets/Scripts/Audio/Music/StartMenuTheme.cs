using System.Collections;
using UnityEngine;

public class StartMenuTheme : MonoBehaviour
{
    [SerializeField] private int songID;
    IEnumerator Start()
    {
        yield return new WaitForSeconds(1.5f);
        MusicManager.Instance.ChangeSong(songID);
    }

}
