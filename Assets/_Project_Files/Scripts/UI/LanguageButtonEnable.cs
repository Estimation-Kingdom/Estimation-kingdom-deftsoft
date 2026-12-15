using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LanguageButtonEnable : MonoBehaviour
{
	[SerializeField] private GameObject englishButton;
	[SerializeField] private GameObject arabicButton;

	private void OnEnable()
	{
		int LocaleID = PlayerPrefs.GetInt("LocaleID");
		if(LocaleID == 1)
		{
			englishButton.SetActive(false);
			arabicButton.SetActive(true);
		}
		else
		{
			englishButton.SetActive(true);
			arabicButton.SetActive(false);
		}
	}
}
