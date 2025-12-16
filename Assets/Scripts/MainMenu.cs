using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public string gameSceneName = "Level1";

public void PlayGame()
{
    SceneManager.LoadScene(gameSceneName);
}

public void QuitGame()
{
    Debug.Log("Quitting game...");
    Application.Quit();
}

}