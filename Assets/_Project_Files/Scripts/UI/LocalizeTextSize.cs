using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;

public class LocalizeTextSize : MonoBehaviour
{
	[SerializeField] private Text _textComponent;
	[SerializeField] private int _englishTextSize;
	[SerializeField] private int _arabicTextSize;

	public void ChangeTextSize()
	{
		// Get the current selected locale
		Locale currentLocale = LocalizationSettings.SelectedLocale;

		if (currentLocale.Identifier.CultureInfo.DisplayName == "English")
		{
			_textComponent.fontSize = _englishTextSize;
			_textComponent.resizeTextMinSize = _englishTextSize;
			_textComponent.resizeTextMaxSize = _englishTextSize;
		}
		else
		{
			_textComponent.fontSize = _arabicTextSize;
			_textComponent.resizeTextMinSize = _arabicTextSize;
			_textComponent.resizeTextMaxSize = _arabicTextSize;
		}
	}
}
