using TMPro;
using UnityEngine;

public class ConfirmationPanelController : PanelController
{
    [SerializeField] private TMP_Text message_text;

    public void Show(string message)
    {
        message_text.text = message;
        base.Show();
    }

    public void OnClickConfirmButton()
    {


        // close window
        Hide();
    }

    public void OnClickCloseButton()
    {
        

        // close window
        Hide();    
    }
}
