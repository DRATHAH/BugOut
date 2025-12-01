using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TeleportBorder : MonoBehaviour
{
    public SceneLoader sceneLoader;
    public int sceneToLoadIndex = 0;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerController player = collision.GetComponent<PlayerController>();
        if (player != null && !NetworkManager.Singleton.IsServer)
        {
            Debug.Log("Loading scene " + sceneToLoadIndex);
            player.RequestSceneChangeServerRpc(sceneToLoadIndex);
        }
    }

    public void ChangeScene(int sceneIndex)
    {
        SceneManager.LoadScene(sceneIndex);
    }
}
