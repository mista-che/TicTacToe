using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : Singleton<GameManager>
{
    [SerializeField] private GameObject confirmation_panel_prefab;
    [SerializeField] private Canvas target_canvas;

    private Constants.GameType player_selection;

    public void ChangeToGameScene(Constants.GameType selection)  // Main -> Game
    {
        player_selection = selection;

        SceneManager.LoadScene("Game");
    }

    public void ChangeToMainScene() // Game -> Main
    {
        SceneManager.LoadScene("Main");
    }

    public void OpenConfirmationPanel(string message)
    {
        if (target_canvas != null)
        {
            var confirm_panel = Instantiate(confirmation_panel_prefab, target_canvas.transform);
            // we can pass a message here because the child class ConfirmationPanelController
            // has a override method that allows us to pass a message
            confirm_panel.GetComponent<ConfirmationPanelController>().Show(message);
        }
        else
        {
            Debug.LogError("OpenConfirmPanel(): no target canvas found!");
        }
    }

    protected override void OnSceneLoad(Scene scene, LoadSceneMode mode)
    {
        // TODO: Add methods to run when scene loads

        // target_canvas is used to add new popup windows to
        target_canvas = FindFirstObjectByType<Canvas>();
    }
}
