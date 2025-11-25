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
        if (NetworkManager.Singleton.IsClient)
        {
            instance = this;
        }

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
        if (!BugManager.instance || BugManager.instance.NetworkObject == null)
        {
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
            PlayerController player = NetworkManager.Singleton.SpawnManager.SpawnedObjects[playerId].GetComponent<PlayerController>();
            if (currentSceneIndex != player.CurrentScene.Value)
            {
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
}
