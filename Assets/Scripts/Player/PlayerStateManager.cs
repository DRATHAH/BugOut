using UnityEngine;
using Unity.Netcode;
using System.Collections.Generic;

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


    public List<PlayerController> localPlayerList = new List<PlayerController>();

    [ClientRpc]
    public void UpdatePlayerStateClientRpc(int playerIndex, bool isFlipped, bool isSneaking)
    {
        if (!players[playerIndex].NetworkObject.IsOwner)
        {
            Debug.Log(isFlipped + " | " + isSneaking);
        }
        PlayerController player = players[playerIndex];
        player.UpdateVisual(isFlipped, isSneaking);
    }

    [ClientRpc]
    void UpdatePlayerListClientRpc(int playerIndex, bool newJoin)
    {
        if (newJoin)
        {
            players.Add(localPlayerList[playerIndex]);
        }
        else
        {
            players.Remove(localPlayerList[playerIndex]);
            localPlayerList.Remove(localPlayerList[playerIndex]);
        }
    }


    public void PlayerJoin(PlayerController player)
    {
        localPlayerList.Add(player);
        UpdatePlayerListClientRpc(localPlayerList.IndexOf(player), true);
    }

    public void PlayerLeave(PlayerController player)
    {
        UpdatePlayerListClientRpc(localPlayerList.IndexOf(player), false);
    }
}
