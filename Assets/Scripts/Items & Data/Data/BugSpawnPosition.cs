using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BugSpawnPosition : MonoBehaviour
{
    #region Singleton
    public static BugSpawnPosition instance;

    private void Awake()
    {
        if (instance != null)
        {
            Debug.LogWarning("More than one instance of Bug Spawn Position found!");
            return;
        }
        instance = this;
    }

    #endregion

    public List<BugSpawner> spawners = new List<BugSpawner>();
    public GameObject bugManagerPrefab;

    public int currentSceneIndex = 0;

    private void Start()
    {
        //GetComponent<NetworkObject>().IsSceneObject = true;

        currentSceneIndex = gameObject.scene.buildIndex;
        if (spawners.Count == 0)
        {
            return;
        }
        else if (NetworkManager.Singleton.IsServer)
        {
            RequestBugManagerServerRpc(currentSceneIndex, 0);
        }
    }

    [ServerRpc(RequireOwnership = false)]
    public void RequestBugManagerServerRpc(int sceneIndex, ulong playerId)
    {
        Debug.Log("started");
        if (!BugManager.instance || BugManager.instance.NetworkObject == null)
        {
            Debug.Log("spawned");
            GameObject spawnedManager = Instantiate(bugManagerPrefab);
            spawnedManager.GetComponent<BugManager>().dataLibrary = this;
            SceneManager.MoveGameObjectToScene(spawnedManager, SceneManager.GetSceneByBuildIndex(sceneIndex));
            if (NetworkManager.Singleton.IsServer)
            {
                BugManager.instance.NetworkObject.Spawn();
            }
        }
        else 
        {
            Debug.Log("else");
            PlayerController player = NetworkManager.Singleton.SpawnManager.SpawnedObjects[playerId].GetComponent<PlayerController>();
            if (currentSceneIndex != player.CurrentScene.Value)
            {
                Debug.Log("Ran");
                if (HideNetworkObjects.instance != null)
                {
                    HideNetworkObjects.instance.HideObjectsServerRpc(sceneIndex, playerId);
                }
            }
            else
            {
                HideNetworkObjects.instance.ShowObjectsServerRpc(sceneIndex, playerId);
            }
        }
    }

    void HideObjectsForClient(ulong clientId)
    {
        Debug.Log(NetworkManager.Singleton.IsServer);
        if (NetworkManager.Singleton.IsServer)
        {
            PlayerController player = NetworkManager.Singleton.SpawnManager.SpawnedObjects[clientId].GetComponent<PlayerController>();
            List<BugManager> managers = new List<BugManager>();
            List<Catchable> bugs = new List<Catchable>();

            ulong id = player.NetworkBehaviourId;
            GameObject[] roots = gameObject.scene.GetRootGameObjects();

            foreach (GameObject root in roots)
            {
                managers.AddRange(root.GetComponentsInChildren<BugManager>());
                bugs.AddRange(root.GetComponentsInChildren<Catchable>());
            }

            foreach (BugManager manager in managers)
            {
                if (manager.GetComponent<NetworkObject>().IsSpawned)
                {
                    manager.GetComponent<NetworkObject>().NetworkHide(id);
                }
            }
            foreach (Catchable bug in bugs)
            {
                if (bug.GetComponent<NetworkObject>().IsSpawned)
                {
                    bug.GetComponent<NetworkObject>().NetworkHide(id);
                }
            }
        }
    }
}
