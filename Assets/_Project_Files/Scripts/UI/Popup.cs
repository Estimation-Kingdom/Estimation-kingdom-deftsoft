using UnityEngine;
using UnityEngine.UI;
using System;
using TMPro;

public class Popup : MonoBehaviour
{
    public TMP_Text headerText;
    public Text messageText;
    public Button primaryButton;
    public Text primaryButtonText;
    public Button secondaryButton;
    public Text secondaryButtonText;

    public static Popup current;

    public void Initialize(string header, string message, bool showPrimaryButton, string primaryButtonText, Action onPrimary, bool showSecondaryButton, string secondaryButtonText, Action onSecondary)
    {
        headerText.text = header;
        messageText.text = message;

        primaryButton.gameObject.SetActive(showPrimaryButton);
        if (showPrimaryButton)
        {
            this.primaryButtonText.text = primaryButtonText;
            primaryButton.onClick.AddListener(() => { onPrimary?.Invoke(); Close(); });
        }

        secondaryButton.gameObject.SetActive(showSecondaryButton);
        if (showSecondaryButton)
        {
            this.secondaryButtonText.text = secondaryButtonText;
            secondaryButton.onClick.AddListener(() => { onSecondary?.Invoke(); Close(); });
        }

        current = this;
    }

    public static void HidePopup()
    {
        if (current != null)
        {
            current.Close();
        }
    }

    private void Close()
    {
        current = null;
        Destroy(gameObject);
    }
}
