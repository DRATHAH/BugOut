using System.Collections;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    private void Start()
    {
        StartCoroutine(WaitForPlayerManager());
    }

    IEnumerator WaitForPlayerManager()
    {
        while (PlayerStateManager.instance == null)
        {
            yield return null;
        }
        Debug.Log("waited on scene " + gameObject.scene.buildIndex);

        if (PlayerStateManager.instance.localPlayer != null)
        {
            PlayerStateManager.instance.localPlayer.CurrentScene.OnValueChanged += LoadScene;
        }
        else
        {
            PlayerStateManager.instance.localPlayerCallback += PlayerStateCallbacks;

            PlayerStateManager.instance.localPlayerCallback += OnFirstLoad;
        }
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
        Debug.Log("Assigned trigger on scene " + gameObject.scene.buildIndex);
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

        if (!scene.isLoaded && this != null)
        {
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

        Scene oldScene = SceneManager.GetSceneByBuildIndex(oldSceneIndex);
        if (oldScene.isLoaded)
        {
            SceneManager.UnloadSceneAsync(oldSceneIndex);
        }
    }
}
