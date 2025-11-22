using UnityEngine;
using Unity.Netcode;
using System.Collections.Generic;
using System.Collections;
using Unity.Cinemachine;

public class PlayerStateManager : NetworkBehaviour
{
    #region Singleton
    public static PlayerStateManager instance;

    private void Awake()
    {
        if (instance != null)
        {
            Debug.LogWarning("More than one instance of Player State Manager found!");
            return;
        }
        instance = this;

        NetworkManager.Singleton.OnServerStarted += HandleServerStarted;
    }

    #endregion

    public List<PlayerController> players = new List<PlayerController>();

    public PlayerController localPlayer;
    public CinemachineCamera cam;

    void HandleServerStarted()
    {
        Debug.Log("Start");
        if (IsServer)
        {
            Debug.Log("Server");
            NetworkManager.Singleton.OnClientConnectedCallback += SendAllStatesToClient;
        }
    }

    // If a player joins late, update the states of non-static objects
    void SendAllStatesToClient(ulong clientId)
    {
        if (IsServer)
        {
            // Sends a message to sync the state of previously spawned bugs with the server
            BugManager.instance.GetCurrentBugState(clientId);
            Debug.Log("Joined");

            // Syncs the direction players are facing and if they're sneaking upon a late join
            foreach (PlayerController player in players)
            {
                Debug.Log("Flip: " + player.IsFlipped.Value);
                Debug.Log("Sneak: " + player.IsSneaking.Value);
                player.UpdateVisual(player.IsFlipped.Value, player.IsFlipped.Value);
                player.UpdateSneaking(player.isSneaking, player.isSneaking);
            }
        }
    }

    [ClientRpc]
    void UpdatePlayerListClientRpc(bool newJoin)
    {
        if (newJoin)
        {
            players.Add(localPlayer);
        }
        else
        {
            players.Remove(localPlayer);
        }
    }

    [ServerRpc(RequireOwnership = false)]
    void AddNewLocalPlayerServerRpc(bool newJoin)
    {
        UpdatePlayerListClientRpc(newJoin);
    }

    public void PlayerJoin(PlayerController player)
    {
        localPlayer = player;
        AddNewLocalPlayerServerRpc(true);
    }

    public void PlayerLeave(PlayerController player)
    {
        UpdatePlayerListClientRpc(false);
    }
}
