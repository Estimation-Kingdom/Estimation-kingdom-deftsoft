using System;
using UnityEngine;
using UnityEngine.UI;
//using DG.Tweening;

public class ToastManager : MonoBehaviour
{
	public static ToastManager instance;

	//private Toast toast;

	private void Awake()
	{
		if (instance == null)
		{
			instance = this;
			DontDestroyOnLoad(instance.gameObject);
		}
		else Destroy(instance.gameObject);
	}

	public void ShowToast(string message, float timeToHide = 3f)
	{
		//if (toast == null)
		//{
		////	toast = HelperUtil.Instantiate<Toast>(ResourcesPath.UI.UniversalToast, overrideScale: true);
		//	toast.gameObject.SetActive(true);
		//	DontDestroyOnLoad(toast.gameObject);
		//}

		//toast.messageText.text = message;

		//toast.gameObject.SetActive(true);

		//if (ResolutionChecker.ScreenResolution() > 0.5f) toast.contentHolder.DOLocalMoveY(771.74f, 0.3f, false);
		//else toast.contentHolder.DOLocalMoveY(925f, 0.3f, false);

		//HelperUtil.CallAfterDelay(() => toast.contentHolder.DOLocalMoveY(1390f, 0.3f, false).onComplete += () => toast.gameObject.SetActive(false), timeToHide);
	}
}