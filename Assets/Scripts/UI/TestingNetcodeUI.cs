using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TestingNetcodeUI : MonoBehaviour
{
    public GameObject canvas;

    [SerializeField] Button hostButton;
    [SerializeField] Button clientButton;

    private void Awake()
    {
        hostButton.onClick.AddListener(()=> {
            Debug.Log("Host started");
            StartHost();
            canvas.SetActive(false);
        });

        clientButton.onClick.AddListener(() => {
            Debug.Log("Client started");
            StartClient(1);
            canvas.SetActive(false);
        });
    }

    public void StartClient(int scene)
    {
        SceneManager.LoadScene(scene);

        NetworkManager.Singleton.StartClient();
    }

    private void Start()
    {
        canvas.SetActive(true);
    }

    public void StartHost()
    {
        NetworkManager.Singleton.ConnectionApprovalCallback += ApprovalCallback;
        NetworkManager.Singleton.StartHost();
    }
    void ApprovalCallback(NetworkManager.ConnectionApprovalRequest connectionApprovalRequest, NetworkManager.ConnectionApprovalResponse connectionApprovalResponse)
    {
        ulong clientId = connectionApprovalRequest.ClientNetworkId;
        if (clientId != NetworkManager.Singleton.LocalClientId)
        {
            connectionApprovalResponse.Approved = true;
            connectionApprovalResponse.CreatePlayerObject = true;
        }
        else
        {
            connectionApprovalResponse.Approved = false;
            connectionApprovalResponse.CreatePlayerObject = false;
        }
    }
}
