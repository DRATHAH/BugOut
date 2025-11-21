using UnityEngine;
using Unity.Netcode;
using System.Collections.Generic;
using System.Collections;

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
    }

    #endregion
    public List<PlayerController> players = new List<PlayerController>();


    public PlayerController localPlayer;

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
