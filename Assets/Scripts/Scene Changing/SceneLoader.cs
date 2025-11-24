using System.Collections;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    private void Start()
    {
        ServerInitializer.instance.onServerInitialize += PlayerStateCallbacks;

        StartCoroutine(WaitForPlayerManager());
    }

    IEnumerator WaitForPlayerManager()
    {
        while (PlayerStateManager.instance == null)
        {
            yield return null;
        }
        PlayerStateManager.instance.localPlayerCallback += PlayerStateCallbacks;

        PlayerStateManager.instance.localPlayerCallback += OnFirstLoad;
    }

    void PlayerStateCallbacks()
    {
        if (PlayerStateManager.instance.localPlayer)
        {
            SceneManager.sceneUnloaded += AssignSceneChangeTrigger;
        }
    }

    void AssignSceneChangeTrigger(Scene scene)
    {
        PlayerController player = PlayerStateManager.instance.localPlayer;
        player.CurrentScene.OnValueChanged += LoadScene;

        PlayerStateManager.instance.localPlayer.UpdateScene();
    }

    void OnFirstLoad()
    {
        if (PlayerStateManager.instance.localPlayer)
        {
            PlayerController player = PlayerStateManager.instance.localPlayer;
            player.CurrentScene.OnValueChanged += LoadScene;
        }
    }

    public void LoadScene(int oldSceneID, int newSceneID)
    {
        Scene scene = SceneManager.GetSceneByBuildIndex(newSceneID);

        Debug.Log((!scene.isLoaded).ToString() + " | " + (this != null).ToString());
        if (!scene.isLoaded && this != null)
        {
            Debug.Log("passed check");
            StartCoroutine(LoadAsync(oldSceneID, newSceneID));
        }
    }

    // Allows for things like loading progress bars if there is a lot of stuff to load
    IEnumerator LoadAsync(int oldSceneIndex, int newSceneIndex)
    {
        AsyncOperation operation = SceneManager.LoadSceneAsync(newSceneIndex, LoadSceneMode.Additive);
        while (!operation.isDone)
        {
            float progress = Mathf.Clamp01(operation.progress / .9f);
            // Progress text/slider value
            yield return null;
        }

        GameObject[] roots = SceneManager.GetActiveScene().GetRootGameObjects();
        Debug.Log(SceneManager.GetActiveScene().name);
        foreach (GameObject root in roots)
        {
            if (root.GetComponent<NetworkObject>())
            {
                Debug.Log(root.name);
                SceneManager.MoveGameObjectToScene(root, SceneManager.GetSceneByBuildIndex(newSceneIndex));
            }
        }

        Scene oldScene = SceneManager.GetSceneByBuildIndex(oldSceneIndex);
        if (oldScene.isLoaded)
        {
            SceneManager.UnloadSceneAsync(oldSceneIndex);
        }
        Debug.Log("Finished");
    }
}
