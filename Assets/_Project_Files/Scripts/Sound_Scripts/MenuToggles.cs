using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MenuToggles : MonoBehaviour
{
	[SerializeField] private Button Menu_Audio_On_LeftToggle;
	[SerializeField] private Button Menu_Audio_Off_RightToggle;

	[SerializeField] private Button isAscending;
	[SerializeField] private Button isdesceneding;

	void OnEnable()
	{
		//SetLanguageLocale For UI_Representation
		bool _isSoundEnabled = Settings.IsSoundActive;
		if (_isSoundEnabled)
		{
			Menu_Audio_On_LeftToggle.transform.gameObject.SetActive(false);
			Menu_Audio_Off_RightToggle.transform.gameObject.SetActive(true);
		}
		else
		{
			Menu_Audio_Off_RightToggle.transform.gameObject.SetActive(false);
			Menu_Audio_On_LeftToggle.transform.gameObject.SetActive(true);
		}

		if(CardArrangement.instance.GetIsAscendingOrder())
		{
			isAscending.gameObject.SetActive(true);
			isdesceneding.gameObject.SetActive(false);
		}
		else
		{
			isAscending.gameObject.SetActive(false);
			isdesceneding.gameObject.SetActive(true);
		}

	}
}
