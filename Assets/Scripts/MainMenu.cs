using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void PlayGame()
    {
        SceneManager.LoadSceneAsync("MainScene");
    }

    public void ExitGame()
    {
        Application.Quit();
        Debug.Log("Exit requested (won't quit in editor)");
    }
}
