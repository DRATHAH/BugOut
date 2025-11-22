using Unity.Netcode;
using UnityEngine;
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
            NetworkManager.Singleton.StartHost();
            gameObject.SetActive(false);
        });

        clientButton.onClick.AddListener(() => {
            Debug.Log("Client started");
            NetworkManager.Singleton.StartClient();
            gameObject.SetActive(false);
        });
    }

    private void Start()
    {
        canvas.SetActive(true);
    }
}
