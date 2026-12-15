using apiResponses;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEngine;

public class DeveloperHelper : MonoBehaviour
{
    public static DeveloperHelper instance;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;

            if (HelperUtil.GameLibrary.isDebuggable) this.gameObject.SetActive(true);
            else this.gameObject.SetActive(false);

            DontDestroyOnLoad(this.gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void Test_2()
    {
        UIManager.Instance.DeactivateAllPanels();
        UIManager.Instance.ActivatePanel(UI_Library.Panel, UI_Library.Login_Panel_Path, deactivateOthers: true);
    }

    public void Test_3()
    {
        GameManager.Instance.changeTimeScale = !GameManager.Instance.changeTimeScale;
    }
}
