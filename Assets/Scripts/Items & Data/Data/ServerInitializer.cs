using System.Collections.Generic;
using System.Collections;
using Unity.Netcode;
using UnityEngine;

public class ServerInitializer : MonoBehaviour
{
    #region Singleton
    public static ServerInitializer instance;

    private void Awake()
    {
        if (instance != null && !NetworkManager.Singleton.IsServer)
        {
            Debug.LogWarning("More than one instance of Server Initializer found!");
            return;
        }
        instance = this;
    }

    #endregion

    public List<GameObject> networkPrefabs = new List<GameObject>();

    public delegate void OnServerInitializeCallback();
    public OnServerInitializeCallback onServerInitialize;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (NetworkManager.Singleton.IsServer)
        {
            foreach (GameObject pref in networkPrefabs)
            {
                if (pref != null)
                {
                    GameObject instance = Instantiate(pref);
                    instance.GetComponent<NetworkObject>().Spawn(false);
                }
            }

            StartCoroutine(InitializeDelay());
        }
    }

    IEnumerator InitializeDelay()
    {
        while (PlayerStateManager.instance == null)
        {
            yield return null;
        }

        yield return new WaitForEndOfFrame();

        if (onServerInitialize != null)
        {
            Debug.Log("Server loaded");
            onServerInitialize.Invoke();
        }
    }
}
