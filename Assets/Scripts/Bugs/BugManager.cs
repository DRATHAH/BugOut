using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BugManager : NetworkBehaviour
{
    #region Singleton
    public static BugManager instance;

    private void Awake()
    {
        if (instance != null)
        {
            Debug.LogWarning("More than one instance of Bug Manager found!");
            return;
        }
        instance = this;
    }

    #endregion

    [Tooltip("Index of the scene the bug manager will be on")]
    public int sceneSpawnIndex = 2;
    [Tooltip("Shortest time until a new bug can spawn")]
    public float minSpawnTimer = 60f;
    [Tooltip("Longest time until a new bug can spawn")]
    public float maxSpawnTimer = 120f;
    [Tooltip("Chance that a bug doesn't spawn at a location")]
    public float noSpawnChance = 15f;
    [Tooltip("List of all bug spawn locations in this area")]
    public List<BugSpawner> bugSpawners = new List<BugSpawner>();
    public GameObject bugPrefab;

    public BugSpawnPosition dataLibrary;

    bool canSpawn = true;
    float timeSinceSpawned = 0;
    float bugTimer = 60;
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
        bugTimer = Random.Range(minSpawnTimer, maxSpawnTimer);
        timeSinceSpawned = bugTimer - 5;
    }

    public override void OnNetworkSpawn()
    {
        if (dataLibrary != null)
        {
            foreach (BugSpawner spawnPoint in dataLibrary.spawners)
            {
                bugSpawners.Add(spawnPoint);
            }
            sceneSpawnIndex = gameObject.scene.buildIndex;
        }
        if (!NetworkManager.Singleton.IsServer && PlayerStateManager.instance.localPlayer)
        {
            GetCurrentBugState(gameObject.scene, gameObject.scene);
            SceneManager.activeSceneChanged += GetCurrentBugState;
        }
        base.OnNetworkSpawn();
    }

    // Update is called once per frame
    void Update()
    {
        if (canSpawn && IsServer)
        {
            timeSinceSpawned += Time.deltaTime;

            if (timeSinceSpawned > bugTimer)
            {
                SpawnBugServerRpc();

                // Randomize spawn refresh and reset the timer
                bugTimer = Random.Range(minSpawnTimer, maxSpawnTimer);
                timeSinceSpawned = 0;
            }
        }
    }

    [ServerRpc]
    void SpawnBugServerRpc()
    {
        canSpawn = false; // Makes sure the timer doesn't continue while spawning bugs
        for (int i = 0; i < bugSpawners.Count; i++)
        {
            float noSpawn = Random.Range(1f, 100f);
            // Check to see if a bug will spawn and that the spawner doesn't already have a bug
            if (noSpawn > noSpawnChance && !bugSpawners[i].hasBug)
            {
                BugSpawner chosenSpawn = bugSpawners[i];
                Bug chosenBug = chosenSpawn.spawnableBugs[0];
                float sum = 0;
                float randChance = Random.Range(1f, 100f);
                foreach (Bug bug in chosenSpawn.bugSpawnMatch.Keys)
                {
                    sum += chosenSpawn.bugSpawnMatch[bug];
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
                    if (rarityChance / 100 <= Mathf.Pow(rarity, -rarity / 2))
                    {
                        bugToSpawn.rarity = rarity;
                    }
                }

                // Get all the players in the forest scene
                List<ulong> clientList = new List<ulong>();
                foreach (PlayerController player in PlayerStateManager.instance.players)
                {
                    if (player.CurrentScene.Value == sceneSpawnIndex)
                    {
                        clientList.Add(player.OwnerClientId);
                    }
                }
                // This specifies the targets for the RPC. Since only forest players should get bug data, it will only send bug data to forest players
                ClientRpcParams forestPlayers = new ClientRpcParams
                {
                    Send = new ClientRpcSendParams
                    {
                        TargetClientIds = clientList.ToArray()
                    }
                };
                // Get the list of players not on the Forest scene
                List<ulong> clientListExclude = new List<ulong>();
                foreach (PlayerController player in PlayerStateManager.instance.players)
                {
                    if (player.CurrentScene.Value != sceneSpawnIndex)
                    {
                        clientListExclude.Add(player.OwnerClientId);
                    }
                }
                // Specify the targets for the RPC to hide the bugs on their machine. They don't need the bug data
                ClientRpcParams nonForestPlayers = new ClientRpcParams
                {
                    Send = new ClientRpcSendParams
                    {
                        TargetClientIds = clientListExclude.ToArray()
                    }
                };

                chosenSpawn.hasBug = true;
                GameObject obj = Instantiate(bugPrefab, chosenSpawn.transform);
                chosenSpawn.currentBug = obj;
                NetworkObject bugNetwork = obj.GetComponent<NetworkObject>();
                bugNetwork.Spawn(false);
                obj.GetComponent<Catchable>().Initialize(chosenBug, bugToSpawn.rarity, chosenBug.minFleeTime, chosenBug.maxFleeTime, chosenSpawn);
                foreach (ulong id in clientListExclude)
                {
                    Debug.Log("Excluding id: " + id);
                    bugNetwork.NetworkHide(id);
                }
                SceneManager.MoveGameObjectToScene(obj, SceneManager.GetSceneByBuildIndex(sceneSpawnIndex));
                SetBugStatsClientRpc(i, bugToSpawn.rarity, chosenSpawn.spawnableBugs.IndexOf(chosenBug), bugNetwork.NetworkObjectId, forestPlayers);

                foreach (ulong id in clientList)
                {
                    obj.GetComponent<Catchable>().SendDataToClientServerRpc(id);
                }

                SpriteRenderer sprite = obj.GetComponent<SpriteRenderer>();

                // For players not on the forest scene, simply hide the bug in the scene and don't do anything with it
                HideBugClientRpc(bugNetwork.NetworkObjectId, nonForestPlayers);
            }
        }

        canSpawn = true;
    }

    [ClientRpc]
    void SetBugStatsClientRpc(int spawnIndex, int rarity, int bugIndex, ulong objectId, ClientRpcParams sendParams = default)
    {
        foreach (BugSpawner spawn in BugSpawnPosition.instance.spawners)
        {
            if (!bugSpawners.Contains(spawn))
            {
                bugSpawners.Add(spawn);
            }
        }

        if (!NetworkManager.Singleton.SpawnManager.SpawnedObjects.TryGetValue(objectId, out NetworkObject spawnedBug))
        {
            Debug.LogWarning("Spawned bug not found on forest client!");
            return;
        }

        if (bugSpawners[spawnIndex])
        {
            GameObject obj = spawnedBug.gameObject;
            BugSpawner chosenSpawn = bugSpawners[spawnIndex];
            Bug chosenBug = chosenSpawn.spawnableBugs[bugIndex];


            chosenSpawn.hasBug = true;

            SpriteRenderer sprite = obj.GetComponent<SpriteRenderer>();
            obj.GetComponent<Catchable>().Initialize(chosenBug, rarity, chosenBug.minFleeTime, chosenBug.maxFleeTime, chosenSpawn);
        }
    }

    [ClientRpc]
    void HideBugClientRpc(ulong objectId, ClientRpcParams sendParams = default)
    {
        if (!NetworkManager.Singleton.SpawnManager.SpawnedObjects.TryGetValue(objectId, out NetworkObject spawnedBug))
        {
            Debug.LogWarning("Spawned bug not found on non-forest client!");
            return;
        }

        GameObject obj = spawnedBug.gameObject;
        obj.SetActive(false);
    }

    // Tells every existing bug to sync its data to the server
    public void GetCurrentBugState(Scene oldScene, Scene newScene)
    {
        Debug.Log("Bug state");
        ulong clientId = PlayerStateManager.instance.localPlayer.OwnerClientId;
        foreach (BugSpawner spawner in bugSpawners)
        {
            if (spawner.currentBug != null)
            {
                spawner.currentBug.GetComponent<Catchable>().SendDataToClientServerRpc(clientId);
            }
        }
    }
}
