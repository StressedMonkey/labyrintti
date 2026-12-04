using Unity.AppUI.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public void LostGame()
    {
        Debug.Log("Peli hävitty");
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        SceneManager.LoadScene("defeat_scene");
    }

    public void PlayGame()
    {
        SceneManager.LoadScene("MainScene", LoadSceneMode.Single);
    }

    public void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            Debug.Log("Peli voitettu");
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            SceneManager.LoadScene("VictoryScene");
        }
    }

    public void RestartGame()
    {
        Debug.Log("restart painettu");
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainScene");
    }

    public void MainMenu()
    {
        Debug.Log("mainmenu painettu");
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}