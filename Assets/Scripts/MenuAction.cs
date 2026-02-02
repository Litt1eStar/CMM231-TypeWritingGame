using UnityEngine;

public class MenuActions : MonoBehaviour
{
    public void GoToMainMenu()
    {
        SceneLoader.Instance.LoadScene("MainMenuScene");
    }

    public void GoToDifficultySelect()
    {
        SceneLoader.Instance.LoadScene("DifficultySelectionScene");
    }

    public void StartGame()
    {
        Debug.Log("Start Game");
        SceneLoader.Instance.LoadScene("GameplayScene");
    }

    public void RestartGame()
    {
        SceneLoader.Instance.ReloadCurrentScene();
    }

    public void GoToWinScene()
    {
        SceneLoader.Instance.LoadScene("WinningScene");
    }

    public void GoToLoseScene()
    {
        SceneLoader.Instance.LoadScene("LosingScene");
    }

    public void Quit()
    {
        SceneLoader.Instance.QuitGame();
    }
}
