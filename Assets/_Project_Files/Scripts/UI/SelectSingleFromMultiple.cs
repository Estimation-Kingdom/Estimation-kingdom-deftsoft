using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SelectSingleFromMultiple : MonoBehaviour
{
	[Header("Offline Game Setup Buttons Array")]
	[SerializeField] private List<ButtonInfo> gameTypeButtons = new List<ButtonInfo>();
	[SerializeField] private List<ButtonInfo> gameTimeButtons = new List<ButtonInfo>();
	[SerializeField] private Sprite unselected;
	[SerializeField] private Sprite selected;

	[Header("Bid")]
	[SerializeField] private List<ButtonInfo> numberButtons = new List<ButtonInfo>();
	[SerializeField] private List<SuitButtonInfo> suitButtons = new List<SuitButtonInfo>();
	[SerializeField] private Sprite unselectedBidButton;
	[SerializeField] private Sprite selectedBidButton;

	[Header("Online Game Setup Panel")]
	[SerializeField] private List<ButtonInfo> onlineGameTypeButtons = new List<ButtonInfo>();
	[SerializeField] private List<ButtonInfo> onlineGameTimeButtons = new List<ButtonInfo>();

	[Header("Create Room Game Setup Panel")]
	[SerializeField] private List<ButtonInfo> createRoomGameTypeButtons = new List<ButtonInfo>();
	[SerializeField] private List<ButtonInfo> createRoomGameTimeButtons = new List<ButtonInfo>();

	[Header("Diamond Table Game Setup Buttons Array")]
	[SerializeField] private List<ButtonInfo> gameTypeButtonsForDiamondTable = new List<ButtonInfo>();
	[SerializeField] private List<ButtonInfo> gameTimeButtonsForDiamondTable = new List<ButtonInfo>();


	private void Start()
	{
		SetGameTypeButtonListeners();
		SetGameTimeButtonListeners();

		SetNumberButtonListener();
		SetSuitButtonListener();
	}

	private void OnEnable()
	{
		//SessionManager.Instance.GetUserProfile(null);
		foreach (var button in gameTypeButtons) button.button.GetComponent<Image>().sprite = unselected;
		foreach (var button in onlineGameTypeButtons) button.button.GetComponent<Image>().sprite = unselected;
		foreach (var button in createRoomGameTypeButtons) button.button.GetComponent<Image>().sprite = unselected;
		foreach (var button in gameTypeButtonsForDiamondTable) button.button.GetComponent<Image>().sprite = unselected;

		if (gameTypeButtons.Count > 0)
		{
			gameTypeButtons[0].button.GetComponent<Image>().sprite = selected;
			GlobalVariables.numberOfRounds = 18;
		}
		else if(onlineGameTypeButtons.Count > 0)
		{
			onlineGameTypeButtons[0].button.GetComponent<Image>().sprite = selected;
			GlobalVariables.numberOfRounds = 18;
		}
		else if (createRoomGameTypeButtons.Count > 0)
		{
			createRoomGameTypeButtons[0].button.GetComponent<Image>().sprite = selected;
			GlobalVariables.numberOfRounds = 18;
		}
		else if (gameTypeButtonsForDiamondTable.Count > 0)
		{
			gameTypeButtonsForDiamondTable[0].button.GetComponent<Image>().sprite = selected;
			GlobalVariables.numberOfRounds = 18;
		}

		foreach (var button in gameTimeButtons) button.button.GetComponent<Image>().sprite = unselected;
		foreach (var button in onlineGameTimeButtons) button.button.GetComponent<Image>().sprite = unselected;
		foreach (var button in createRoomGameTimeButtons) button.button.GetComponent<Image>().sprite = unselected;
		foreach (var button in gameTimeButtonsForDiamondTable) button.button.GetComponent<Image>().sprite = unselected;

		if (gameTimeButtons.Count > 0)
		{
			gameTimeButtons[1].button.GetComponent<Image>().sprite = selected;
			GlobalVariables.timeForEveryMove = 15;
		}
		else if (onlineGameTimeButtons.Count > 0)
		{
			onlineGameTimeButtons[1].button.GetComponent<Image>().sprite = selected;
			GlobalVariables.timeForEveryMove = 15;
		}
		else if (createRoomGameTimeButtons.Count > 0)
		{
			createRoomGameTimeButtons[1].button.GetComponent<Image>().sprite = selected;
			GlobalVariables.timeForEveryMove = 15;
		}
		else if (gameTimeButtonsForDiamondTable.Count > 0)
		{
			gameTimeButtonsForDiamondTable[1].button.GetComponent<Image>().sprite = selected;
			GlobalVariables.timeForEveryMove = 15;
		}
	}

	#region Game Setup
	private void SetGameTypeButtonListeners()
	{
		foreach (var button in gameTypeButtons)
		{
			button.button.onClick.RemoveAllListeners();
			button.button.onClick.AddListener(() => OnClickGameTypeButton(button));
		}

		foreach (var btn in onlineGameTypeButtons)
		{
			btn.button.onClick.RemoveAllListeners();
			btn.button.onClick.AddListener(() => OnClickGameTypeButton(btn));
		}

		foreach (var bt in createRoomGameTypeButtons)
		{
			bt.button.onClick.RemoveAllListeners();
			bt.button.onClick.AddListener(() => OnClickGameTypeButton(bt));
		}

		foreach (var buttonD in gameTypeButtonsForDiamondTable)
		{
			buttonD.button.onClick.RemoveAllListeners();
			buttonD.button.onClick.AddListener(() => OnClickGameTypeButton(buttonD));
		}
	}

	private void SetGameTimeButtonListeners()
	{
		foreach (var button in gameTimeButtons)
		{
			button.button.onClick.RemoveAllListeners();
			button.button.onClick.AddListener(() => OnClickGameTimeButton(button));
		}

		foreach (var btn in onlineGameTimeButtons)
		{
			btn.button.onClick.RemoveAllListeners();
			btn.button.onClick.AddListener(() => OnClickGameTimeButton(btn));
		}

		foreach (var bt in createRoomGameTimeButtons)
		{
			bt.button.onClick.RemoveAllListeners();
			bt.button.onClick.AddListener(() => OnClickGameTimeButton(bt));
		}

		foreach (var btnD in gameTimeButtonsForDiamondTable)
		{
			btnD.button.onClick.RemoveAllListeners();
			btnD.button.onClick.AddListener(() => OnClickGameTimeButton(btnD));
		}
	}

	private void OnClickGameTypeButton(ButtonInfo buttonInfo)
	{
		foreach (var button in gameTypeButtons) button.button.GetComponent<Image>().sprite = unselected;
		foreach (var button in onlineGameTypeButtons) button.button.GetComponent<Image>().sprite = unselected;
		foreach (var button in createRoomGameTypeButtons) button.button.GetComponent<Image>().sprite = unselected;
		foreach (var button in gameTypeButtonsForDiamondTable) button.button.GetComponent<Image>().sprite = unselected;


		buttonInfo.button.GetComponent<Image>().sprite = selected;
		GlobalVariables.numberOfRounds = buttonInfo.buttonValue;
	}

	private void OnClickGameTimeButton(ButtonInfo buttonInfo)
	{
		foreach (var button in gameTimeButtons) button.button.GetComponent<Image>().sprite = unselected;
		foreach (var button in onlineGameTimeButtons) button.button.GetComponent<Image>().sprite = unselected;
		foreach (var button in createRoomGameTimeButtons) button.button.GetComponent<Image>().sprite = unselected;
		foreach (var button in gameTimeButtonsForDiamondTable) button.button.GetComponent<Image>().sprite = unselected;

		buttonInfo.button.GetComponent<Image>().sprite = selected;
		GlobalVariables.timeForEveryMove = buttonInfo.buttonValue;
	}
	#endregion

	#region Bid

	private void SetNumberButtonListener()
	{
		foreach (var button in numberButtons)
		{
			button.button.onClick.RemoveAllListeners();
			button.button.onClick.AddListener(() => OnClickNumberButton(button));
		}
	}

	private void SetSuitButtonListener()
	{
		foreach (var button in suitButtons)
		{
			button.button.onClick.RemoveAllListeners();
			button.button.onClick.AddListener(() => OnClickSuitButton(button));
		}
	}

	private void OnClickNumberButton(ButtonInfo buttonInfo)
	{
		foreach (var button in numberButtons) button.button.GetComponent<Image>().sprite = unselectedBidButton;
		buttonInfo.button.GetComponent<Image>().sprite = selectedBidButton;
		GameManager.Instance.GetPlayerList()[0].bidData.trickCount = buttonInfo.buttonValue;
	}

	private void OnClickSuitButton(SuitButtonInfo buttonInfo)
	{
		foreach (var button in suitButtons) button.button.GetComponent<Image>().sprite = unselectedBidButton;
		buttonInfo.button.GetComponent<Image>().sprite = selectedBidButton;
		GameManager.Instance.GetPlayerList()[0].bidData.bidCardSuit = buttonInfo.suit;
	}
	#endregion
}

[System.Serializable]
public class ButtonInfo
{
	public Button button;
	public int buttonValue;
}

[System.Serializable]
public class SuitButtonInfo
{
	public Button button;
	public CardSuit suit;
}

