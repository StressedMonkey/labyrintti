using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void PlayGame()
    {
        SceneManager.LoadSceneAsync("MainScene");
    }
    public void QuitGame()
    {
        Debug.Log("Quit button pressed");
        Application.Quit();
    }
}