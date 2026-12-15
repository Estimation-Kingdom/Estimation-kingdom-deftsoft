using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.UI;

public class QuestUIItem : MonoBehaviour
{
	public Text questNameText;
	public Text progressText;
	public Image progressBar;
	public Button claimRewardButton;
	public LocalizeStringEvent localizedStringEvent;
	public Image questIcon;

	private string qName = string.Empty;


	public void ChangeLocalizationKey(string newKey)
	{
		// Create a new LocalizedString
		LocalizedString localizedString = new LocalizedString
		{
			TableReference = "Locales",   // Name of the String Table (replace with your actual table name)
			TableEntryReference = newKey        // Set the key dynamically
		};

		// Assign this to the LocalizeStringEvent component
		localizedStringEvent.StringReference = localizedString;

		// Optionally, force the UI to update immediately
		localizedStringEvent.RefreshString();
	}
}
