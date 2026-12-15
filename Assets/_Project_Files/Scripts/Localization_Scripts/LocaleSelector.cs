using System.Collections;
using UnityEngine;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;

public class LocaleSelector : MonoBehaviour
{
	public static LocaleSelector Instance;
	private bool active = false;
	[SerializeField] private Button English_AudioLeftToggle_Button;
	[SerializeField] private Button Arabic_AudioRightToggle_Button;
	public bool isEnglishSelected;

	private void Awake()
	{
		if (Instance == null)
		{
			Instance = this;
		}
		else
		{
			Destroy(gameObject);
		}
	}

	private void Start()
	{
		int LocaleID = PlayerPrefs.GetInt("LocaleID");
		ChangeLocale(LocaleID);
	}

	public void ChangeLocale(int LocaleID)
	{
		if (active == true)
			return;
		StartCoroutine(SetLocale(LocaleID));
	}

	IEnumerator SetLocale(int _localeID)
	{
		active = true;

		// Wait for the localization system to initialize
		yield return LocalizationSettings.InitializationOperation;

		LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.Locales[_localeID];
		PlayerPrefs.SetInt("LocaleID", _localeID);

		//SetLanguageLocale For UI_Representation
		bool _isleftToggleToBeEnable = _localeID == 1 ? true : false; // 1 on English : 0 on Arabic
		if (_isleftToggleToBeEnable)
		{
			//English_AudioLeftToggle_Button.onClick.Invoke();
			English_AudioLeftToggle_Button.gameObject.SetActive(false);
			Arabic_AudioRightToggle_Button.gameObject.SetActive(true);
			ChangeLocale(1);
			Debug.Log("lang Arabic was selected");
			isEnglishSelected = true;
		}
		else
		{
			//Arabic_AudioRightToggle_Button.onClick.Invoke();
            English_AudioLeftToggle_Button.gameObject.SetActive(true);
            Arabic_AudioRightToggle_Button.gameObject.SetActive(false);
            ChangeLocale(0);
            Debug.Log("lang English was selected");
			isEnglishSelected = false;
        }

		//SetLanguageLocale For Backend Header
		string _languageKey = _localeID == 1 ? "en" : "ar";
		SessionManager.Instance.languageKey = _languageKey;

		active = false;
	}
}
