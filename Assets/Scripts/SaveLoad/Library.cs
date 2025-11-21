using System.Collections.Generic;
using UnityEngine;

public class Library : MonoBehaviour
{
    #region Singleton
    public static Library instance;

    private void Awake()
    {
        if (instance != null)
        {
            Debug.LogWarning("More than one instance of Library found!");
            return;
        }
        instance = this;
    }

    #endregion

    [Tooltip("Make sure this list is in order of Bug IDs. Referenced by data loaders.")]
    public List<Bug> bugs = new List<Bug>();
}
