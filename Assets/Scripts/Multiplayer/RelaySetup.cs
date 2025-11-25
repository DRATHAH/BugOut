using System.Threading.Tasks;
using TMPro;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.Networking.Transport.Relay;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RelaySetup : MonoBehaviour
{
    public bool isServerRelay = false;
    [Tooltip("Max players allowed to play on the server")]
    public int maxPlayers = 10;

    public string JoinCode = "My join code";
    public int sceneIndexAfterTitle = 1;
    public GameObject titleCanvasForServer;
    public TMP_InputField inputField;

    bool servicesReady = false;

    private async void Start()
    {
        await InitializeUnityServicesAsync();
        servicesReady = true;
    }

    public void BeginConnection()
    {

        if (isServerRelay && servicesReady)
        {
            titleCanvasForServer.SetActive(false);
            CreateServer();
        }
        else if (servicesReady)
        {
            QuickJoin();
        }
        else
        {
            Debug.LogWarning("Still initializing services!");
        }
    }

    public async Task InitializeUnityServicesAsync()
    {
        if (!UnityServices.State.Equals(ServicesInitializationState.Initialized))
        {
            await UnityServices.InitializeAsync();
            Debug.Log("Initialized services");
        }

        if (!AuthenticationService.Instance.IsSignedIn)
        {
            await AuthenticationService.Instance.SignInAnonymouslyAsync();
            Debug.Log("Signed in");
        }
    }

    public async void QuickJoin()
    {
        if (!inputField.text.Equals(""))
        {
            JoinCode = inputField.text;
        }
        JoinAllocation joinAllocation = await JoinRelay(JoinCode);
        if (joinAllocation == null)
        {
            Debug.LogWarning("JoinAllocation is null. Check join code and server status");
            return;
        }

        RelayServerData data = new RelayServerData(joinAllocation.RelayServer.IpV4, (ushort)joinAllocation.RelayServer.Port, joinAllocation.AllocationIdBytes, joinAllocation.ConnectionData, joinAllocation.HostConnectionData, joinAllocation.Key, true);
        NetworkManager.Singleton.GetComponent<UnityTransport>().SetRelayServerData(AllocationUtils.ToRelayServerData(joinAllocation, "dtls"));

        SceneManager.LoadScene(sceneIndexAfterTitle);

        NetworkManager.Singleton.StartClient();
    }

    public async void CreateServer()
    {
        Allocation allocation = await AllocateRelay();

        string relayJoinCode = await GetRelayJoinCode(allocation);
        RelayServerData data = new RelayServerData(allocation.RelayServer.IpV4, (ushort)allocation.RelayServer.Port, allocation.AllocationIdBytes, allocation.ConnectionData, allocation.ConnectionData, allocation.Key, true);
        NetworkManager.Singleton.GetComponent<UnityTransport>().SetRelayServerData(AllocationUtils.ToRelayServerData(allocation, "dtls"));

        if (isServerRelay)
        {
            JoinCode = relayJoinCode;
        }

        NetworkManager.Singleton.ConnectionApprovalCallback += ApprovalCallback;
        NetworkManager.Singleton.StartHost();

        Debug.Log("Relay join code: " + relayJoinCode);
    }

    private async Task<JoinAllocation> JoinRelay(string joinCode)
    {
        // Join the relay/server
        try
        {
            JoinAllocation joinAllocation = await RelayService.Instance.JoinAllocationAsync(joinCode);
            return joinAllocation;
        }
        catch (RelayServiceException e)
        {
            Debug.LogWarning(e.Message);
            return default;
        }
    }

    private async Task<string> GetRelayJoinCode(Allocation allocation)
    {
        // Get the join code for the relay. This allows players to connect to the server
        try
        {
            string relayJoinCode = await RelayService.Instance.GetJoinCodeAsync(allocation.AllocationId);
            return relayJoinCode;
        }
        catch (RelayServiceException e)
        {
            Debug.LogWarning(e.Message);
            return default;
        }
        
    }

    private async Task<Allocation> AllocateRelay()
    {
        // Create the relay. This is the server that players can connect to
        try
        {
            Allocation allocation = await RelayService.Instance.CreateAllocationAsync(maxPlayers);
            return allocation;
        }
        catch (RelayServiceException e)
        {
            Debug.LogWarning(e.Message);
            return default;
        }
    }

    // If the player is not the host, spawn a player prefab
    void ApprovalCallback(NetworkManager.ConnectionApprovalRequest connectionApprovalRequest, NetworkManager.ConnectionApprovalResponse connectionApprovalResponse)
    {
        ulong clientId = connectionApprovalRequest.ClientNetworkId;
        if (clientId != NetworkManager.Singleton.LocalClientId)
        {
            connectionApprovalResponse.CreatePlayerObject = true;
        }
        else
        {
            connectionApprovalResponse.CreatePlayerObject = false;
        }
        connectionApprovalResponse.Approved = true;
    }
}
