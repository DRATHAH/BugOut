using System.Collections.Generic;
using UnityEngine;
using Unity.Netcode;

public class BugSpawner : NetworkBehaviour
{
    [Tooltip("The types of bugs found in this area")]
    public List<Bug> spawnableBugs = new List<Bug>();
    [Tooltip("Match to the position of the bug in spawnableBugs. Make sure the percentages add up to 100. % chance a certain bug will spawn.")]
    public List<float> spawnRate = new List<float>();
    public bool hasBug = false;
    public GameObject currentBug;

    public Dictionary<Bug, float> bugSpawnMatch = new Dictionary<Bug, float>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for (int i = 0; i < spawnableBugs.Count; i++)
        {
            bugSpawnMatch.Add(spawnableBugs[i], spawnRate[i]);
        }
    }
}
