using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class HideNetworkObjects : NetworkBehaviour
{
    #region Singleton
    private static HideNetworkObjects _singleton;
    public static HideNetworkObjects instance
    {
        get => _singleton;
        private set
        {
            if (_singleton == null)
            {
                _singleton = value;
                DontDestroyOnLoad(value);
            }
            else if (_singleton != value)
            {
                Debug.Log($"{nameof(HideNetworkObjects)} instance already exists, destoying duplicate");
                Destroy(value.gameObject);
            }
        }
    }

    private void Awake()
    {
        instance = this;
    }

    #endregion

    [ServerRpc(RequireOwnership = false)]
    public void HideObjectsServerRpc(int index, ulong clientId)
    {
        Debug.Log(NetworkManager.Singleton.IsServer);
        if (NetworkManager.Singleton.IsServer)
        {
            Debug.Log("is server");
            PlayerController player = NetworkManager.Singleton.SpawnManager.SpawnedObjects[clientId].GetComponent<PlayerController>();
            List<BugManager> managers = new List<BugManager>();
            List<Catchable> bugs = new List<Catchable>();

            ulong id = player.NetworkBehaviourId;
            for (int i = 0; i < SceneManager.sceneCountInBuildSettings; i++)
            {
                if (i != index)
                {
                    GameObject[] roots = SceneManager.GetSceneAt(i).GetRootGameObjects();

                    foreach (GameObject root in roots)
                    {
                        managers.AddRange(root.GetComponentsInChildren<BugManager>());
                        bugs.AddRange(root.GetComponentsInChildren<Catchable>());
                    }

                    foreach (BugManager manager in managers)
                    {
                        if (manager.GetComponent<NetworkObject>().IsSpawned)
                        {
                            Debug.Log(manager.gameObject.name + " is now hidden");
                            manager.GetComponent<NetworkObject>().NetworkHide(id);
                        }
                    }
                    foreach (Catchable bug in bugs)
                    {
                        if (bug.GetComponent<NetworkObject>().IsSpawned)
                        {
                            Debug.Log(bug.gameObject.name + " is now hidden");
                            bug.GetComponent<NetworkObject>().NetworkHide(id);
                        }
                    }
                }
            }
        }
    }

    [ServerRpc(RequireOwnership = false)]
    public void ShowObjectsServerRpc(int index, ulong clientId)
    {
        Debug.Log(NetworkManager.Singleton.IsServer);
        if (NetworkManager.Singleton.IsServer)
        {
            PlayerController player = NetworkManager.Singleton.SpawnManager.SpawnedObjects[clientId].GetComponent<PlayerController>();
            List<BugManager> managers = new List<BugManager>();
            List<Catchable> bugs = new List<Catchable>();

            ulong id = player.NetworkBehaviourId;
            for (int i = 0; i < SceneManager.sceneCountInBuildSettings; i++)
            {
                if (i == index)
                {
                    GameObject[] roots = SceneManager.GetSceneAt(i).GetRootGameObjects();

                    foreach (GameObject root in roots)
                    {
                        managers.AddRange(root.GetComponentsInChildren<BugManager>());
                        bugs.AddRange(root.GetComponentsInChildren<Catchable>());
                    }

                    foreach (BugManager manager in managers)
                    {
                        if (manager.GetComponent<NetworkObject>().IsSpawned)
                        {
                            Debug.Log(manager.gameObject.name + " is now shown");
                            manager.GetComponent<NetworkObject>().NetworkShow(id);
                        }
                    }
                    foreach (Catchable bug in bugs)
                    {
                        if (bug.GetComponent<NetworkObject>().IsSpawned)
                        {
                            Debug.Log(bug.gameObject.name + " is now shown");
                            bug.GetComponent<NetworkObject>().NetworkShow(id);
                            bug.SendDataToClientServerRpc(player.OwnerClientId);
                        }
                    }
                }
            }
        }
    }
}
