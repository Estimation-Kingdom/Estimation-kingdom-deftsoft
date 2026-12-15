using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Localization;
using System.Collections.Generic;
using UnityEngine.Localization.Settings;

public class LocaleDropdownSelector : MonoBehaviour
{
	public Dropdown dropdown;
	public LocalizedString[] dropdownOptions;
	[SerializeField] private bool enableLanguageSwitch = false;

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
		if(enableLanguageSwitch)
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

	void PopulateDropdown()
	{
		// Clear existing options
		dropdown.ClearOptions();

		// Create a list to hold the localized options
		var options = new List<Dropdown.OptionData>();

		// Add localized options to the list
		foreach (var option in dropdownOptions)
		{
			options.Add(new Dropdown.OptionData(option.GetLocalizedString()));
		}

		// Add the localized options to the dropdown
		dropdown.AddOptions(options);
	}
}
