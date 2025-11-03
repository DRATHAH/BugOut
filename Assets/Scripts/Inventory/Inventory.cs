using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    // Allows Inventory to be referenced directly from other scripts
    #region Singleton
    public static Inventory instance;

    private void Awake()
    {
        if (instance != null)
        {
            Debug.LogWarning("More than one instance of Inventory found!");
            return;
        }
        instance = this;
    }

    #endregion

    public delegate void OnItemChanged(); // When called, calls every method subscribed
    public OnItemChanged onItemChangedCallback;

    public int space = 9;

    public List<Bug> bugList = new List<Bug>();

    public bool Add(Bug newBug)
    {
        if (bugList.Count >= space)
        {
            Debug.Log("Not enough room for that bug!");
            return false;
        }
        else
        {
            bugList.Add(newBug);
        }

        if (onItemChangedCallback != null)
        {
            onItemChangedCallback.Invoke();
        }

        return true;
    }

    public void Remove(Bug bug)
    {
        if (bugList.Contains(bug))
        {
            bugList.Remove(bug);
        }


        if (onItemChangedCallback != null)
        {
            onItemChangedCallback.Invoke();
        }
    }
}
