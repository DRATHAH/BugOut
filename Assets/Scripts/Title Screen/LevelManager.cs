using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    [SerializeField] private string WebsiteURL;
    [SerializeField] private string sceneName;
    [SerializeField] private GameObject TitleScreen;
    [SerializeField] private GameObject CreditsScreen;
    [SerializeField] private AudioSource buttonClickSound;

    void Start()
    {
        
    }

    void Update()
    {
        
    }

    public void ChangeScene()
    {
        SceneManager.LoadScene(sceneName);
    }

    public void OpenCredits()
    {
        TitleScreen.SetActive(false);
        CreditsScreen.SetActive(true);
    }

    public void CloseCredits()
    {
        CreditsScreen.SetActive(false);
        TitleScreen.SetActive(true);
    }

    public void OpenWebsite()
    {
        Application.OpenURL(WebsiteURL);
    }

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Application is closing");
    }
}
