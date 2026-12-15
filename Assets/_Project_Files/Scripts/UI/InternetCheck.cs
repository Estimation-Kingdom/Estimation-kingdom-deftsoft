using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class InternetCheck : MonoBehaviour
{
	public void OnInternetCheck()
	{
		if (!InternetManager.Instance.IsInternetAvailable())
		{
			HelperUtil.ShowMessage("Please check your internet connection.", "يرجى التحقق من اتصالك بالإنترنت.", actionData: new MessageActionData(primaryAction: () =>
			{
				var matchmaker = Matchmaking.instance;
				if (UIManager.Instance.IsRoomJoined)
				{
					matchmaker.mainMenuPanel.SetActive(true);
					matchmaker.gameObject.SetActive(false);
					matchmaker.informationPanel.SetActive(false);
				}
				else
				{
					if(!SessionManager.Instance.isNoValidDataSetForLoading)
					{
                        SceneManager.LoadScene("UI_Scene");
                        UIManager.Instance.DeactivatePanel(UI_Library.Panel, UI_Library.Login_Panel_Path);
                        UIManager.Instance.ActivatePanel(UI_Library.Panel, UI_Library.Loading_Panel_Path);

                    }
					else
					{
						HelperUtil.ShowMessage("Please check your internet connection.", "يرجى التحقق من اتصالك بالإنترنت.");
					}
                    //Below line was commented by me
                    //HelperUtil.LoadScene("UI_Scene");
                }
			}), hidePrimaryButton: false);

		}
	}

	public void ReloadCurrentScene()
	{
		// Get the currently active scene
		Scene currentScene = SceneManager.GetActiveScene();

		// Reload the current scene
		SceneManager.LoadScene(currentScene.buildIndex);
	}
}
