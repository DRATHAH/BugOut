using UnityEngine;
using Unity.Netcode;
using System.Collections.Generic;
using System.Collections;
using Unity.Cinemachine;
using UnityEngine.SceneManagement;
using Unity.VisualScripting;

public class PlayerStateManager : NetworkBehaviour
{
    #region Singleton
    private static PlayerStateManager _singleton;
    public static PlayerStateManager instance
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
                Debug.Log($"{nameof(PlayerStateManager)} instance already exists, destoying duplicate");
                Destroy(value.gameObject);
            }
        }
    }

    private void Awake()
    {
        instance = this;
    }
    #endregion

    public List<PlayerController> players = new List<PlayerController>();

    public PlayerController localPlayer;
    public GameObject playerPrefab;
    public CinemachineCamera cam;

    public delegate void LocalPlayerCallback();
    public LocalPlayerCallback localPlayerCallback;

    [ClientRpc]
    void UpdatePlayerListClientRpc(bool newJoin, ulong id)
    {
        if (newJoin)
        {
            NetworkObject netObj = NetworkManager.Singleton.SpawnManager.SpawnedObjects[id];
            PlayerController pc = netObj.GetComponent<PlayerController>();
            if (!players.Contains(pc))
            {
                players.Add(pc);
            }

            StartCoroutine(DelayDelegate());
        }
        else
        {
            NetworkObject netObj = NetworkManager.Singleton.SpawnManager.SpawnedObjects[id];
            PlayerController pc = netObj.GetComponent<PlayerController>();
            if (players.Contains(pc))
            {
                players.Remove(pc);
            }
        }
    }

    [ServerRpc(RequireOwnership = false)]
    void AddNewLocalPlayerServerRpc(bool newJoin, ulong id)
    {
        NetworkObject netObj = NetworkManager.Singleton.SpawnManager.SpawnedObjects[id];
        PlayerController pc = netObj.GetComponent<PlayerController>();
        if (!players.Contains(pc))
        {
            players.Add(pc);
        }

        UpdatePlayerListClientRpc(newJoin, id);
    }

    [ServerRpc(RequireOwnership = false)]
    void RemoveLocalPlayerServerRpc(bool newJoin, ulong id)
    {
        NetworkObject netObj = NetworkManager.Singleton.SpawnManager.SpawnedObjects[id];
        PlayerController pc = netObj.GetComponent<PlayerController>();
        if (players.Contains(pc))
        {
            players.Remove(pc);
        }

        UpdatePlayerListClientRpc(newJoin, id);
    }

    public void PlayerJoin(PlayerController player, ulong id)
    {
        localPlayer = player;
        AddNewLocalPlayerServerRpc(true, id);
    }

    public void PlayerLeave(PlayerController player, ulong id)
    {
        RemoveLocalPlayerServerRpc(false, id);
    }

    IEnumerator DelayDelegate()
    {
        yield return new WaitForSeconds(.1f);

        if (localPlayerCallback != null)
        {
            localPlayerCallback.Invoke();
        }
    }
}
