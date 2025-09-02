using UnityEngine;
using UnityEngine.UI;

public class GameUIController : MonoBehaviour
{
    public void OnClickBackButton()
    {
        GameManager.Instance.OpenConfirmationPanel("Return to the main menu?");
        

        // GameManager.Instance.ChangeToMainScene();
    }
}
