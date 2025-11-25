using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    // Allows Inventory to be referenced directly from other scripts
    #region Singleton
    public static Inventory instance;

    private void Awake()
    {
        if (instance != null && !NetworkManager.Singleton.IsServer)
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
    public int numberOfDiscoverableBugs = 10;

    public List<Bug> bugList = new List<Bug>(); // For the inventory, keeps track of the bugs in the player's current inventory
    public List<Bug> discoveryList = new List<Bug>(); // For the journal, keeps track of all bugs discovered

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

            // Checks to see if the bug has been encountered before. If not, add it to the journal
            bool newDiscovery = true;
            foreach(Bug discovery in discoveryList)
            {
                if (discovery.bugId == newBug.bugId)
                {
                    newDiscovery = false;
                    if (newBug.rarity >  discovery.rarity)
                    {
                        discovery.rarity = newBug.rarity;
                    }
                }
            }

            // Add new bug to the journal, allowing it to be modified if a higher rarity bug of the same type is found
            if (newDiscovery)
            {
                Bug discoveryBug = (Bug)ScriptableObject.CreateInstance(typeof(Bug));
                discoveryBug.name = newBug.name;
                discoveryBug.icon = newBug.icon;
                discoveryBug.desc = newBug.desc;
                discoveryBug.rarity = newBug.rarity;
                discoveryBug.bugId = newBug.bugId;
                discoveryList.Add(discoveryBug);
            }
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
