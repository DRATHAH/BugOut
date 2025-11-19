using System.Collections.Generic;
using UnityEngine;

public class BugManager : MonoBehaviour
{
    [Tooltip("Shortest time until a new bug can spawn")]
    public float minSpawnTimer = 60f;
    [Tooltip("Longest time until a new bug can spawn")]
    public float maxSpawnTimer = 120f;
    [Tooltip("Chance that a bug doesn't spawn at a location")]
    public float noSpawnChance = 15f;
    [Tooltip("List of all bug spawn locations in this area")]
    public List<BugSpawner> bugSpawners = new List<BugSpawner>();
    public GameObject bugPrefab;

    bool canSpawn = true;
    float timeSinceSpawned = 0;
    float bugTimer = 60;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        bugTimer = Random.Range(minSpawnTimer, maxSpawnTimer);
        timeSinceSpawned = bugTimer - 5;
    }

    // Update is called once per frame
    void Update()
    {
        if (canSpawn)
        {
            timeSinceSpawned += Time.deltaTime;

            if (timeSinceSpawned > bugTimer)
            {
                canSpawn = false; // Makes sure the timer doesn't continue while spawning bugs
                foreach (BugSpawner spawner in bugSpawners)
                {
                    float noSpawn = Random.Range(1f, 100f);
                    // Check to see if a bug will spawn and that the spawner doesn't already have a bug
                    if (noSpawn > noSpawnChance && !spawner.hasBug)
                    {
                        spawner.SpawnBug(bugPrefab);
                    }
                }

                // Randomize spawn refresh and reset the timer
                bugTimer = Random.Range(minSpawnTimer, maxSpawnTimer);
                timeSinceSpawned = 0;
                canSpawn = true;
            }
        }
    }
}
