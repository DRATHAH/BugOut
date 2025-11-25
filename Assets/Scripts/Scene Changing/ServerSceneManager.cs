using Unity.Cinemachine;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using UnityEngine.EventSystems;

public class ServerSceneManager : MonoBehaviour
{
    public int otherTitleScreenIndex = 1;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        NetworkManager.Singleton.OnServerStarted += BuildScene;
        SceneManager.sceneLoaded += RemoveCameras;
    }

    void BuildScene()
    {
        if (NetworkManager.Singleton.IsServer)
        {
            // Runs all the scenes on the server
            int sceneCount = SceneManager.sceneCountInBuildSettings;
            for (int i = 0; i < sceneCount; i++)
            {
                string scenePath = SceneUtility.GetScenePathByBuildIndex(i);
                string sceneName = System.IO.Path.GetFileNameWithoutExtension(scenePath);

                // Skips loading the main scene the server starts on
                if (i == 0)
                {
                    continue;
                }
                // Deletes the cameras on the server creation screen
                if (i == otherTitleScreenIndex)
                {
                    RemoveCameras(SceneManager.GetSceneAt(0), LoadSceneMode.Additive);
                    continue;
                }

                SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
                Debug.Log("[Server] Loaded scene additively: " + sceneName);
            }
        }
    }

    void RemoveCameras(Scene loadedScene, LoadSceneMode mode)
    {
        List<Camera> cameras = new List<Camera>();
        List<CinemachineCamera> cineCams = new List<CinemachineCamera>();
        List<EventSystem> eventSystems = new List<EventSystem>();

        GameObject[] roots = loadedScene.GetRootGameObjects();

        foreach (GameObject root in roots)
        {
            cameras.AddRange(root.GetComponentsInChildren<Camera>());
            cineCams.AddRange(root.GetComponentsInChildren<CinemachineCamera>());
            eventSystems.AddRange(root.GetComponentsInChildren<EventSystem>());
        }

        foreach (CinemachineCamera cam in cineCams)
        {
            Destroy(cam.gameObject);
        }
        foreach (Camera cam in cameras)
        {
            Destroy(cam.gameObject);
        }
        foreach (EventSystem sys in eventSystems)
        {
            Destroy(sys.gameObject);
        }

    }
}
