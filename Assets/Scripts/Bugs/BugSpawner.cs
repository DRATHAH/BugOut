using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Assertions.Must;

public class BugSpawner : MonoBehaviour
{
    [Tooltip("The types of bugs found in this area")]
    public List<Bug> spawnableBugs = new List<Bug>();
    [Tooltip("Match to the position of the bug in spawnableBugs. Make sure the percentages add up to 100. % chance a certain bug will spawn.")]
    public List<float> spawnRate = new List<float>();
    public bool hasBug = false;

    Dictionary<Bug, float> bugSpawnMatch = new Dictionary<Bug, float>();
    List<int> rarityList = new List<int>()
    {
        {1},
        {2},
        {3},
        {4},
        {5}
    };

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for (int i = 0; i < spawnableBugs.Count; i++)
        {
            bugSpawnMatch.Add(spawnableBugs[i], spawnRate[i]);
        }
    }

    public void SpawnBug(GameObject bugPrefab)
    {
        Bug chosenBug = spawnableBugs[0];
        float sum = 0;
        float randChance = Random.Range(1f, 100f);
        foreach (Bug bug in bugSpawnMatch.Keys)
        {
            sum += bugSpawnMatch[bug];
            if (sum >= randChance)
            {
                chosenBug = bug;
                break;
            }
        }
        // Set the bug being spawned to the stats of the bug chosen
        Bug bugToSpawn = (Bug)ScriptableObject.CreateInstance(typeof(Bug));
        bugToSpawn.name = chosenBug.name;
        bugToSpawn.icon = chosenBug.icon;
        bugToSpawn.desc = chosenBug.desc;
        bugToSpawn.minFleeTime = chosenBug.minFleeTime;
        bugToSpawn.maxFleeTime = chosenBug.maxFleeTime;
        bugToSpawn.bugId = chosenBug.bugId;
        bugToSpawn.rarity = 1;

        float rarityChance = Random.Range(1, 100);
        foreach (int rarity in rarityList)
        {
            /* Formula for determining bug rarity. Using this formula, the distribution is roughly as follows:
             * 1 star: 50%
             * 2 star: 31%
             * 3 star: 13%
             * 4 star: 4%
             * 5 star: 2%
             */
            if (rarityChance/100 <= Mathf.Pow(rarity, -rarity/2))
            {
                bugToSpawn.rarity = rarity;
            }
        }
        Debug.Log(bugToSpawn.rarity);

        GameObject obj = Instantiate(bugPrefab, transform);
        Catchable catchable = obj.GetComponent<Catchable>();
        SpriteRenderer sprite = obj.GetComponent<SpriteRenderer>();
        catchable.bug = bugToSpawn;
        catchable.timerMin = bugToSpawn.minFleeTime;
        catchable.timerMax = bugToSpawn.maxFleeTime;
        catchable.parentSpawner = this;
        sprite.sprite = bugToSpawn.icon;

        hasBug = true;
    }
}
