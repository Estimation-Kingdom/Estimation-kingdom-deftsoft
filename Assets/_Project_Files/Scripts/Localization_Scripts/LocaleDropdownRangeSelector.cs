using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Localization;
using System.Collections.Generic;
using UnityEngine.Localization.Settings;
using System.Linq; 

public class LocaleDropdownRangeSelector : MonoBehaviour
{
	public Dropdown dropdown;
	public List<LocalizedString> dropdownOptions;
	[SerializeField] private bool enableLanguageSwitch = false;

	[SerializeField] private int _englishTextSize;
	[SerializeField] private int _arabicTextSize;

	private void OnEnable()
	{
		LocalizationSettings.SelectedLocaleChanged += OnLocaleChanged;
	}
	private void OnDisable()
	{
		LocalizationSettings.SelectedLocaleChanged -= OnLocaleChanged;
	}

	void Start()
	{
		if (enableLanguageSwitch)
		{
			// Populate dropdown options with localized strings
			PopulateDropdown();
		}
	}


	void OnLocaleChanged(Locale locale)
	{
		if (enableLanguageSwitch)
		{
			// Populate dropdown options with localized strings
			PopulateDropdown();
		}
	}

	public void PopulateDropdown()
	{
		// Create a list to hold the localized options
		var options = new List<Dropdown.OptionData>();

		// Get the current selected locale
		Locale currentLocale = LocalizationSettings.SelectedLocale;

		for (int i = 0; i < dropdownOptions.Count; i++)
        {
			if (i < dropdown.options.Count)
			{
				dropdown.options[i].text = dropdownOptions[i].GetLocalizedString(); // Replace existing option
				Text[] _dropdownItems = dropdown.GetComponentsInChildren<Text>();

				// Iterate through each Text component to update the font size
				foreach (Text optionTextComponent in _dropdownItems)
				{
					if (currentLocale.Identifier.CultureInfo.DisplayName == "English")
					{
						optionTextComponent.fontSize = _englishTextSize;
						optionTextComponent.resizeTextMinSize = _englishTextSize;
						optionTextComponent.resizeTextMaxSize = _englishTextSize;
					}
					else
					{
						optionTextComponent.fontSize = _arabicTextSize;
						optionTextComponent.resizeTextMinSize = _arabicTextSize;
						optionTextComponent.resizeTextMaxSize = _arabicTextSize;
					}
				}
			}
		}

		// Refresh the dropdown to display the updated options
		dropdown.RefreshShownValue();
	}
}
