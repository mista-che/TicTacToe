using UnityEngine;
using UnityEngine.UI;

public class MainPanelController : MonoBehaviour
{
    public Button[] buttons;

    private void Awake()
    {
        AssignButtons();
    }

    public void OnClickOnePlayerButton()
    {
        Debug.Log("one player clicked");
        GameManager.Instance.ChangeToGameScene(Constants.GameType.OnePlayer);
    }

    public void OnClickTwoPlayerButton()
    {
        Debug.Log("two players clicked");
        GameManager.Instance.ChangeToGameScene(Constants.GameType.TwoPlayers);
    }

    public void OnClickMultiPlayerButton()
    {
        Debug.Log("multiplayer clicked");
        GameManager.Instance.ChangeToGameScene(Constants.GameType.Multiplayer);
    }

    public void OnClickSettingsButton()
    {
        Debug.Log("settings clicked");
    }

    private void AssignButtons()
    {
        if (buttons.Length != 0)
        {
            buttons[0].onClick.AddListener(OnClickOnePlayerButton);
            buttons[1].onClick.AddListener(OnClickTwoPlayerButton);
            buttons[2].onClick.AddListener(OnClickMultiPlayerButton);
            buttons[3].onClick.AddListener(OnClickSettingsButton);
        }
        else
        {
            Debug.LogError("There aren't enough buttons in your array! Current buttons: " + buttons.Length);
        }
    }
}
