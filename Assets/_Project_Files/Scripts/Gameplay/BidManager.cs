using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BidManager : MonoBehaviour
{
	#region Singleton

	public static BidManager instance;

	private void Awake()
	{
		if (instance == null)
			instance = this;
	}

	#endregion

	#region VARIABLES

	public static event Action OnBidStart;
	public static event Action OnBidEnd;

	[Header("Bidding Phase UI")]
	[SerializeField] private Button[] numberButtons;
	[SerializeField] private Button[] suitButtons;
	[SerializeField] private Sprite selectedButtonSprite;
	[SerializeField] private Sprite unselectedButtonSprite;
	[SerializeField] private GameObject bidPanel;
	[SerializeField] private GameObject dashCallPopup;
	[SerializeField] private int maxBidChances = 3;
	[SerializeField] private Text timer;
	[SerializeField] private Text bidTimerText;


	[Header("Bid Panel and Estimation Panel")]
	public GameObject line1;
	public GameObject line2;
	[SerializeField] private VerticalLayoutGroup vlp;


	[Header("Buttons for Bidding Phase")]
	[SerializeField] private Button callButton;
	[SerializeField] private Button passButton;
	[SerializeField] private Button confirmButton;

	[Header("Bidding")]
	private int remainingTricks = 12;
	private int maxTrick = 4;
	private int exemptedPlayers = 0;

	private Player callBidder;
	public Player lastPlayer;
	public bool isLastPlayerForOnline = false;
	private List<Player> playersList = new List<Player>();
	public CardSuit maxCardSuit = CardSuit.Clubs;
	public Dictionary<int, CardSuit> cardSuitSelectedInColorRound = new Dictionary<int, CardSuit>();

	//this bool is just to tackle a bug where call bidder was not selected
	bool humanPlayerPassed = false;
	private bool isColorRound = false;

	private bool isOnlineEstimationRound = false;
	public bool IsOnlineEstimationRound
	{
		get
		{
			return isOnlineEstimationRound;
		}
		set
		{
			isOnlineEstimationRound = value;
		}
	}

	public bool IsColorRound
	{
		get { return isColorRound; }
		set { isColorRound = value; }
	}

	public bool isEstimationRound = false;

	#endregion

	#region UNITY FUNCTIONS

	private void Start()
	{
		playersList = GameManager.Instance.GetPlayerList();
	}

	#endregion

	#region FUNCTIONS

	private void SetLastPlayer()
	{
		if (callBidder == playersList[0])
		{
			lastPlayer = playersList[3];
		}
		else if (callBidder == playersList[1])
		{
			if (playersList[0].isDashCall)
			{
				lastPlayer = playersList[3];
			}
			else
			{
				lastPlayer = playersList[0];
			}
		}
		else if (callBidder == playersList[2])
		{
			lastPlayer = playersList[1];
		}
		else if (callBidder == playersList[3])
		{
			lastPlayer = playersList[2];
		}
	}

	public void RandomAssign()
	{
		//if maxTrick is 0, that means the player didn't get the chance to even bid once
		// then make the player bid, then we will proceed ahead
		if (maxTrick <= 0)
		{
			callBidder.bidData.trickCount = callBidder.specialCardsCount;
			callBidder.bidData.bidCardSuit = GameManager.Instance.GetRandomGreaterEnumValue(CardSuit.Clubs);
			GameManager.Instance.SetTrumpSuit(callBidder.bidData.bidCardSuit);
			maxTrick = callBidder.bidData.trickCount;
			callBidder.SetTrickUI();
		}
	}

	public Player GetLastPlayer() => lastPlayer;

	public int GetPassedPlayersCount()
	{
		int count = 0;
		foreach (Player player in playersList)
		{
			if (player.hasPassed) count++;
		}

		return count;
	}

	public void SetMaxTrick(int trick) => maxTrick = trick;

	/// <summary>
	/// Sets the all suits buttons interactable to true
	/// </summary>
	public void EnableAllSuitButtons()
	{
		foreach (Button btn in suitButtons) btn.interactable = true;
	}

	public void StartBiddingPhase() => OnBidStart?.Invoke();

	public Player GetCallBidder() => callBidder;

	public int GetMaxTrick() => maxTrick;

	public void StartEstimatingPhase()
	{
		isEstimationRound = true;
		passButton.gameObject.SetActive(false);
		callButton.gameObject.SetActive(false);
		confirmButton.gameObject.SetActive(true);

		EnableNumberButtons(maxTrick, true);
		DisableSuitButtonsExcept(maxCardSuit);
	}

	public void ActivateBidPanel(bool isLastPlayer)
	{
		if (GameInfo.gameMode == GameMode.offline)
		{
			//AudioManager.instance.GameSoundAudioSource("Timer", true);
			// GameManager.Instance.DifferenceText.text = "0";
			if (IsColorRound)
			{
				bidTimerText.text = GlobalVariables.timeForEveryMove.ToString();
				TimerUtility.StartTimer("BidPopUp", GlobalVariables.timeForEveryMove, () =>
				{
					Confirm(false);
					bidPanel.SetActive(false);
				}, (time) =>
				{
					bidTimerText.text = ((int)time).ToString();
					if (time < 3f && time > 0f)
					{
                        AudioManager.instance.GameSoundAudioSource("Timer", true);
                    }
					else
					{
                        AudioManager.instance.gameSoundAudioSource.Stop();
                    }
					Debug.Log("BidTimer " + time);
				}, tickInterval: 0.5f, useCompactFormat: false);

				//Disable suit buttons and lines
				line1.SetActive(true);
				line2.SetActive(true);
				foreach (Button button in suitButtons) button.gameObject.SetActive(true);
				vlp.spacing = -60;

				//all buttons active and, only trumpsuit button will be activated
				EnableNumberButtons(13, true);

				//confirm button will be visible only
				confirmButton.gameObject.SetActive(true);
				callButton.gameObject.SetActive(false);
				passButton.gameObject.SetActive(false);

				SelectNumberButtonAmount(0);
				if (GameManager.Instance.RoundNumber >= 19)
				{
					DisableSuitButtonsExcept(GameManager.Instance.GetColorRoundSuitAfterAllRoundCompletes());
					HelperUtil.CallAfterDelay(() =>
					{
						RemoveListnerAfterColorRound();
					}, 1f);
					GameManager.Instance.SetTrumpSuit(GameManager.Instance.GetColorRoundSuitAfterAllRoundCompletes());
					maxCardSuit = GameManager.Instance.GetColorRoundSuitAfterAllRoundCompletes();
					SelectSuitButtonAmount(GameManager.Instance.GetColorRoundSuitAfterAllRoundCompletes());
				}
				else
				{
					DisableSuitButtonsExcept(GameManager.Instance.GetColorRoundSuit());
					HelperUtil.CallAfterDelay(() =>
					{
						AddListenersForColorRound();
					}, 1f);
					GameManager.Instance.SetTrumpSuit(GameManager.Instance.GetColorRoundSuit());
					maxCardSuit = GameManager.Instance.GetColorRoundSuit();
					SelectSuitButtonAmount(GameManager.Instance.GetColorRoundSuit());
				}

				bidPanel.SetActive(true);
			}
			else if (isEstimationRound)
			{
				//Disable suit buttons and lines
				line1.SetActive(false);
				line2.SetActive(false);
				foreach (Button button in suitButtons) button.gameObject.SetActive(false);
				vlp.spacing = -200;

				EnableNumberButtons(maxTrick, true);
				SelectButtonMaxBidAmount();
				bidPanel.SetActive(true);

				bidTimerText.text = GlobalVariables.timeForEveryMove.ToString();
				TimerUtility.StartTimer("BidPopUp", GlobalVariables.timeForEveryMove, () =>
				{
                    AudioManager.instance.gameSoundAudioSource.Stop();
                    Confirm(false);
					bidPanel.SetActive(false);
				}, (time) =>
				{
					bidTimerText.text = ((int)time).ToString();
                    if (time < 3f && time > 0f)
                    {
                        AudioManager.instance.GameSoundAudioSource("Timer", true);
                    }
                    else
                    {
                        AudioManager.instance.gameSoundAudioSource.Stop();
                    }
                    Debug.Log("BidTimer " + time);
				}, tickInterval: 0.5f, useCompactFormat: false);
			}
			else
			{
				//BIDDING PHASE

				//Disable suit buttons and lines
				bidTimerText.text = GlobalVariables.timeForEveryMove.ToString();
				line1.SetActive(true);
				line2.SetActive(true);
				foreach (Button button in suitButtons) button.gameObject.SetActive(true);
				vlp.spacing = -60;

				if (humanPlayerPassed)
				{
					bidPanel.SetActive(true);
				}

				EnableAllSuitButtons();
				CardSuitButtonsEnablerListeners();
				DisableSuitButtonsBelow(maxCardSuit);

				EnableNumberButtons(maxTrick, false);
				SelectButtonMaxBidAmount();

				bidPanel.SetActive(true);
				TimerUtility.StartTimer("BidPopUp", GlobalVariables.timeForEveryMove, () =>
				{
                    AudioManager.instance.gameSoundAudioSource.Stop();
                    bidPanel.SetActive(false);
					Pass(false);
				}, (time) =>
				{
					bidTimerText.text = ((int)time).ToString();
                    if (time < 3f && time > 0f)
                    {
                        AudioManager.instance.GameSoundAudioSource("Timer", true);
                    }
                    else
                    {
                        AudioManager.instance.gameSoundAudioSource.Stop();
                    }
                    Debug.Log("BidTimer " + time);
				}, tickInterval: 0.5f, useCompactFormat: false);
			}
		}
		else
		{
			if (IsOnlineEstimationRound && !IsColorRound)
			{
				//Disable suit buttons and lines
				line1.SetActive(false);
				line2.SetActive(false);
				TimerUtility.StopTimer("DashCallPopUpTimer");
				TimerUtility.StopTimer("BidPopUp");
				TimerUtility.StartTimer("BidPopUp", GlobalVariables.timeForEveryMove, () =>
				{
					bidPanel.SetActive(false);
				}, (time) =>
				{
					bidTimerText.text = ((int)time).ToString();
                    if (time < 3f && time > 0f)
                    {
                        AudioManager.instance.GameSoundAudioSource("Timer", true);
                    }
                    else
                    {
                        AudioManager.instance.gameSoundAudioSource.Stop();
                    }
                    Debug.Log("BidTimer " + time);
				}, tickInterval: 0.5f, useCompactFormat: false);
				foreach (Button button in suitButtons) button.gameObject.SetActive(false);
				vlp.spacing = -200;

				EnableNumberButtons(maxTrick, true);
				SelectButtonMaxBidAmount();
				passButton.gameObject.SetActive(false);
				callButton.gameObject.SetActive(false);
				confirmButton.gameObject.SetActive(true);
				bidPanel.SetActive(true);
				dashCallPopup.SetActive(false);
			}
			else if (IsColorRound)
			{
				bidTimerText.text = GlobalVariables.timeForEveryMove.ToString();
				TimerUtility.StartTimer("BidPopUp", GlobalVariables.timeForEveryMove, () =>
				{
					bidPanel.SetActive(false);
                }, (time) =>
				{
                    if (time < 3f && time > 0f)
                    {
                        AudioManager.instance.GameSoundAudioSource("Timer", true);
                    }
                    else
                    {
                        AudioManager.instance.gameSoundAudioSource.Stop();
                    }
					bidTimerText.text = ((int)time).ToString();
					Debug.Log("colorRoundTimer " + time);
				}, tickInterval: 0.5f, useCompactFormat: false);

				//Disable suit buttons and lines
				line1.SetActive(true);
				line2.SetActive(true);
				foreach (Button button in suitButtons) button.gameObject.SetActive(true);
				vlp.spacing = -60;

				//all buttons active and, only trumpsuit button will be activated
				EnableNumberButtons(13, true);

				//confirm button will be visible only
				confirmButton.gameObject.SetActive(true);
				callButton.gameObject.SetActive(false);
				passButton.gameObject.SetActive(false);

				SelectNumberButtonAmount(0);

				DisableSuitButtonsExcept(GameManager.Instance.GetTrumpSuit());

				HelperUtil.CallAfterDelay(() =>
				{
					AddListenersForColorRound();
				}, 1f);
				GameManager.Instance.SetTrumpSuit(GameManager.Instance.GetTrumpSuit());
				maxCardSuit = GameManager.Instance.GetTrumpSuit();
				SelectSuitButtonAmount(GameManager.Instance.GetTrumpSuit());

				bidPanel.SetActive(true);
				dashCallPopup.SetActive(false);
			}
			else
			{
				line1.SetActive(true);
				line2.SetActive(true);

				TimerUtility.StopTimer("DashCallPopUpTimer");
				TimerUtility.StopTimer("BidPopUp");
				TimerUtility.StartTimer("BidPopUp", GlobalVariables.timeForEveryMove, () =>
				{
					bidPanel.SetActive(false);

				}, (time) =>
				{
					bidTimerText.text = ((int)time).ToString();
					Debug.Log("BidTimer " + time);
                    if (time < 3f && time > 0f)
                    {
                        AudioManager.instance.GameSoundAudioSource("Timer", true);
                    }
                    else
                    {
                        AudioManager.instance.gameSoundAudioSource.Stop();
                    }
                }, tickInterval: 0.5f, useCompactFormat: false);

				foreach (Button button in suitButtons) button.gameObject.SetActive(true);

				vlp.spacing = -60;

				EnableAllSuitButtons();
				CardSuitButtonsEnablerListeners();
				DisableSuitButtonsBelow(maxCardSuit);

				EnableNumberButtons(maxTrick, false);
				SelectButtonMaxBidAmount();

				if(!isLastPlayer)
				{
					passButton.gameObject.SetActive(false);
					callButton.gameObject.SetActive(true);
					callButton.transform.GetChild(0).GetComponent<Text>().text = "Confirm";
				}
				else
				{
					passButton.gameObject.SetActive(true);
					callButton.gameObject.SetActive(true);
					callButton.transform.GetChild(0).GetComponent<Text>().text = "Call";
				}

				confirmButton.gameObject.SetActive(false);
				bidPanel.SetActive(true);
				dashCallPopup.SetActive(false);
			}

		}
	}

	public void CardSuitButtonsEnablerListeners()
	{
		for (int i = 0; i < 14; ++i)
		{
			if (i > maxTrick)
			{
				numberButtons[i].onClick.AddListener(EnableAllSuitButtons);
			}
			else if (i == maxTrick)
			{
				numberButtons[i].onClick.AddListener(() =>
				{
					int btnIndex = 5 - (int)maxCardSuit;

					foreach (Button btn in suitButtons)
					{
						btn.GetComponent<Image>().sprite = unselectedButtonSprite;
					}

					DisableSuitButtonsBelow(maxCardSuit);
					suitButtons[btnIndex].GetComponent<Image>().sprite = selectedButtonSprite;
					playersList[0].bidData.bidCardSuit = maxCardSuit;
				});

			}

		}
	}

	private void DisableSuitButtonsBelow(CardSuit suit)
	{
		//disabling the cuit buttons below the 'suit'
		int btnIndex = 5 - (int)suit;

		for (int i = 0; i <= btnIndex; ++i)
		{
			suitButtons[i].interactable = true;
		}
		for (int i = btnIndex + 1; i < suitButtons.Length; ++i)
		{
			suitButtons[i].interactable = false;
		}
	}

	public void DeactivateBidPanel() => bidPanel.SetActive(false);

	/// <summary>
	/// this will select buttons holding max bid value when the bidPopup appears
	/// </summary>
	public void SelectButtonMaxBidAmount()
	{
		foreach (Button btn in numberButtons)
		{
			btn.GetComponent<Image>().sprite = unselectedButtonSprite;
		}

		foreach (Button btn in suitButtons)
		{
			btn.GetComponent<Image>().sprite = unselectedButtonSprite;
		}

		numberButtons[maxTrick].Select();
		numberButtons[maxTrick].GetComponent<Image>().sprite = selectedButtonSprite;
		playersList[0].bidData.trickCount = maxTrick;

		suitButtons[(int)(5 - maxCardSuit)].Select();
		suitButtons[(int)(5 - maxCardSuit)].GetComponent<Image>().sprite = selectedButtonSprite;
		playersList[0].bidData.bidCardSuit = maxCardSuit;
	}

	public void SelectNumberButtonAmount(int amount)
	{
		foreach (Button btn in numberButtons)
		{
			btn.GetComponent<Image>().sprite = unselectedButtonSprite;
		}

		numberButtons[amount].Select();
		numberButtons[amount].GetComponent<Image>().sprite = selectedButtonSprite;
		playersList[0].estimatedTrickCount = 0;
	}

	public void SelectSuitButtonAmount(CardSuit suit)
	{
		foreach (Button btn in suitButtons)
		{
			btn.GetComponent<Image>().sprite = unselectedButtonSprite;
		}

		suitButtons[5 - (int)suit].GetComponent<Image>().sprite = selectedButtonSprite;
		playersList[0].bidData.bidCardSuit = suit;
	}

	private Player GetNotPassedPlayer()
	{
		Player playerResult = null;
		foreach (Player player in playersList)
		{
			if (!player.hasPassed && !player.isDashCall) return playerResult = player;
		}
		return playerResult;
	}

	private bool CheckIfThreePlayersPassed()
	{
		int count = 0;

		foreach (Player player in playersList)
		{
			if (player.hasPassed) count++;
		}

		if (count >= 3)
			return true;
		else
			return false;
	}

	public bool AllPlayersPassed()
	{
		int count = 0;

		//if all are exempted players, then we will restart the bidding
		for (int j = 0; j < playersList.Count; j++)
		{
			if (playersList[j].hasPassed || playersList[j].isDashCall)
			{
				count++;
			}
		}
		return count >= 4 ? true : false;
	}

	public void DisableNumberButtons(int maxTrick)
	{
		for (int i = 0; i < maxTrick; ++i)
		{
			numberButtons[i].GetComponent<Button>().interactable = false;
		}
	}

	public void AddListenersForColorRound()
	{
		if (GameInfo.gameMode == GameMode.online)
		{
			if (GameManager.Instance.RoundNumber >= 19)
			{
				for (int i = 0; i < 14; ++i)
				{
					numberButtons[i].onClick.AddListener(DisableSuitButtonsExceptTrumpSuit);
				}

				DisableSuitButtonsExceptTrumpSuit();
			}
			else
			{
				Debug.Log("Button Lisener");
				// we will add listeners to buttons 8-13, that it will enable all the suits button
				for (int i = 8; i < 14; ++i)
				{
					numberButtons[i].onClick.AddListener(ActivateAllSuitForColorRound);
				}

				//we will add the listener that from buttons 1-7, only trump suit will be activated and rest will be deactivated
				for (int i = 0; i < 8; ++i)
				{
					numberButtons[i].onClick.AddListener(DisableSuitButtonsExceptTrumpSuit);
				}

				//we will now add a listener to every suit button that, if clicked will set the trump suit for round
				foreach (Button btn in suitButtons)
				{
					btn.onClick.AddListener(() => { GameManager.Instance.SetTrumpSuit(playersList[0].bidData.bidCardSuit); });
				}
			}
		}
		else
		{
			Debug.Log("Button Lisener");
			// we will add listeners to buttons 8-13, that it will enable all the suits button
			for (int i = 8; i < 14; ++i)
			{
				numberButtons[i].onClick.AddListener(ActivateAllSuitForColorRound);
			}

			//we will add the listener that from buttons 1-7, only trump suit will be activated and rest will be deactivated
			for (int i = 0; i < 8; ++i)
			{
				numberButtons[i].onClick.AddListener(DisableSuitButtonsExceptColorRoundSuit);
			}

			//we will now add a listener to every suit button that, if clicked will set the trump suit for round
			foreach (Button btn in suitButtons)
			{
				btn.onClick.AddListener(() => { GameManager.Instance.SetTrumpSuit(playersList[0].bidData.bidCardSuit); });
			}
		}
	}

	private void ActivateAllSuitForColorRound()
	{
		foreach (Button btn in suitButtons)
		{
			btn.interactable = true;
		}
	}

	private void DisableSuitButtonsExceptColorRoundSuit() => DisableSuitButtonsExcept(GameManager.Instance.GetColorRoundSuit());

	private void DisableSuitButtonsExceptTrumpSuit() => DisableSuitButtonsExcept(GameManager.Instance.GetTrumpSuit());

	public void RemoveListnerAfterColorRound()
	{
		Debug.Log("LISTENERS REMOVED AFTER COLOR ROUND");
		for (int i = 8; i < 14; ++i)
		{
			numberButtons[i].onClick.RemoveListener(ActivateAllSuitForColorRound);
		}
	}

	public void EnableNumberButtons(int maxTrick, bool isEstimationRound)
	{
		if (!isEstimationRound)
		{
			Debug.Log("AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA");
			foreach (Button btn in numberButtons)
			{
				btn.interactable = false;
			}

			Debug.Log(maxTrick);

			for (int i = 0; i < numberButtons.Length; ++i)
			{
				if (i >= maxTrick)
				{
					numberButtons[i].GetComponent<Button>().interactable = true;
				}
				else
				{
					numberButtons[i].GetComponent<Button>().interactable = false;
				}
			}
		}
		else
		{
			//we will now disable the button which will make the sum 13

			Debug.Log("Estimation round button enable disable !!!!!!!!!!!!!!!!!");

			int sum = 0;

			foreach (Button btn in numberButtons)
			{
				btn.interactable = false;
			}

			for (int i = 0; i <= maxTrick; ++i)
			{
				numberButtons[i].interactable = true;
			}

			for (int i = 1; i < 4; ++i)
			{
				sum += playersList[i].bidData.trickCount;
			}

			if (isColorRound && GameInfo.gameMode == GameMode.offline)
			{
				if (GameManager.Instance.cardDistributor == CurrentTurn.myTurn)
				{
					lastPlayer = playersList[3];
				}
				else if (GameManager.Instance.cardDistributor == CurrentTurn.AI2)
				{
					lastPlayer = playersList[0];
				}
				else if (GameManager.Instance.cardDistributor == CurrentTurn.AI3)
				{
					lastPlayer = playersList[1];
				}
				else if (GameManager.Instance.cardDistributor == CurrentTurn.AI4)
				{
					lastPlayer = playersList[2];
				}
				Debug.Log("lastPlayer:::::: " + lastPlayer.playerName);
				if (lastPlayer == playersList[0])
				{
					Debug.Log("This is last Player");
					if (sum <= 13)
					{
						numberButtons[13 - sum].interactable = false;
					}
				}
			}
			else
			{
				if (isLastPlayerForOnline)
				{
					Debug.Log("This is last Player");
					if (sum <= 13)
					{
						numberButtons[13 - sum].interactable = false;
					}

					isLastPlayerForOnline = false;
				}
			}
		}
	}

	public void DisableSuitButtons()
	{
		foreach (Button btn in suitButtons)
		{
			btn.interactable = false;
		}
	}

	public void DisableSuitButtonsExcept(CardSuit exceptThisCard)
	{

		int index = 5 - (int)exceptThisCard;

		for (int i = 0; i < suitButtons.Length; ++i)
		{
			if (index != i) suitButtons[i].interactable = false;
		}
	}

	private void CheckMaximumBid(Player player)
	{
		if (player.bidData.trickCount == maxTrick)
		{
			if (player.bidData.bidCardSuit > maxCardSuit)
			{
				maxCardSuit = player.bidData.bidCardSuit;
				GameManager.Instance.SetTrumpSuit(player.bidData.bidCardSuit);
				callBidder = player;
				maxTrick = callBidder.bidData.trickCount;
			}
		}
		else if (player.bidData.trickCount > maxTrick)
		{
			maxTrick = player.bidData.trickCount;
			maxCardSuit = player.bidData.bidCardSuit;
			GameManager.Instance.SetTrumpSuit(player.bidData.bidCardSuit);
			callBidder = player;
		}
	}

	public void AddColorRoundTrumpSuitInList(CardSuit cardSuit)
	{
		int roundNumber = GameManager.Instance.RoundNumber;
		Debug.Log("RoundNumber" + roundNumber);
		Debug.Log("cardSuit" + cardSuit);
		if (roundNumber == 14 && cardSuit != CardSuit.Sans) cardSuitSelectedInColorRound.Add(19 + cardSuitSelectedInColorRound.Count, CardSuit.Sans);
		else if (roundNumber == 15 && cardSuit != CardSuit.Spades) cardSuitSelectedInColorRound.Add(19 + cardSuitSelectedInColorRound.Count, CardSuit.Spades);
		else if (roundNumber == 16 && cardSuit != CardSuit.Hearts) cardSuitSelectedInColorRound.Add(19 + cardSuitSelectedInColorRound.Count, CardSuit.Hearts);
		else if (roundNumber == 17 && cardSuit != CardSuit.Diamond) cardSuitSelectedInColorRound.Add(19 + cardSuitSelectedInColorRound.Count, CardSuit.Diamond);
		else if (roundNumber == 18 && cardSuit != CardSuit.Clubs) cardSuitSelectedInColorRound.Add(19 + cardSuitSelectedInColorRound.Count, CardSuit.Clubs);
		else Debug.Log("No Need To Add");
	}

	public CardSuit GetTrumpSuitafterAllRoundFinished()
	{
		return cardSuitSelectedInColorRound[GameManager.Instance.RoundNumber];
	}

	public void CloseBidPanel()
	{
		bidPanel.SetActive(false);
	}

	public void CloseDashCallPanel()
	{
		dashCallPopup.SetActive(false);
	}

	#endregion

	#region ESTIMATION OF TRICKS

	public IEnumerator EstimationOfTricks()
	{
		//TO SET THE TRUMP SUIT SPRITE
		GameManager.Instance.trumpSuitImage.sprite = GameManager.Instance.GetSpriteForSuit(GameManager.Instance.GetTrumpSuit());

		//then we will just estimate the tricks
		int sum = callBidder.bidData.trickCount;

		callBidder.hasEstimated = true;

		int startPlayer = 0;
		if (callBidder == playersList[0])
		{
			startPlayer = 1;
			lastPlayer = playersList[3];
		}
		else if (callBidder == playersList[1])
		{
			startPlayer = 2;
			if (playersList[0].isDashCall)
			{
				lastPlayer = playersList[3];
			}
			else
			{
				lastPlayer = playersList[0];
			}
		}
		else if (callBidder == playersList[2])
		{
			startPlayer = 3;
			lastPlayer = playersList[1];
		}
		else if (callBidder == playersList[3])
		{
			if (playersList[0].isDashCall)
			{
				startPlayer = 1;
			}
			else
			{
				startPlayer = 0;
			}
			lastPlayer = playersList[2];
		}

		for (int i = startPlayer; i < 4; i++)
		{
			Debug.Log("Estimating Tricks!" + playersList[i].name);

			if (i == 0)
			{
				if (playersList[0].isDashCall)
				{
				}
				else if (playersList[0].hasPassed)
				{
					break;
				}
				else
				{
					break;
				}
			}

			//removing pass tags
			if (playersList[i].hasPassed)
			{
				playersList[i].CloseTagUI();
				playersList[i].bidSuitHolder.SetActive(false);
			}

			if (playersList[i] != callBidder)
			{
				//if player has dash called, then last player mustn't estimate to make total 13
				if (playersList[0].isDashCall || playersList[0] == callBidder)
				{
					if (i == 3)
					{
						if (maxTrick > playersList[i].specialCardsCount)
						{
							playersList[i].bidData.trickCount = playersList[i].specialCardsCount;
						}
						else
						{
							playersList[i].bidData.trickCount = UnityEngine.Random.Range(0, maxTrick);
						}

						playersList[i].SetBidUI();
					}
					else if (playersList[3] == callBidder && i == 2)
					{
						//if AI4 is caller, and human has dash called, then AI3 musnt't estimate 13 tricks total and risk tag

						if (maxTrick > playersList[i].specialCardsCount)
						{
							playersList[i].bidData.trickCount = playersList[i].specialCardsCount;
						}
						else
						{
							playersList[i].bidData.trickCount = UnityEngine.Random.Range(0, maxTrick);
						}

						playersList[i].SetBidUI();
					}
				}
				//for bot players to estimate the tricks
				Debug.Log("MAXTRICK::" + maxTrick);

				if (maxTrick > playersList[i].specialCardsCount)
				{
					playersList[i].bidData.trickCount = playersList[i].specialCardsCount;
				}
				else
				{
					playersList[i].bidData.trickCount = UnityEngine.Random.Range(0, maxTrick);
				}
				sum += playersList[i].bidData.trickCount;

				if (sum == 13 && playersList[i] == lastPlayer)
				{
					Debug.Log("trickSum" + sum);
					playersList[i].bidData.trickCount += 1;
				}

				playersList[i].SetBidUI();
			}

			//check for with tag
			if (playersList[i] != callBidder)
			{
				if (playersList[i].bidData.trickCount == callBidder.bidData.trickCount)
				{
					playersList[i].SetTag(PlayerTags.WITH);
				}
			}

			playersList[i].hasEstimated = true;

			yield return new WaitForSeconds(1.5f);
		}

		if (!playersList[0].isDashCall || !playersList[0] == callBidder)
		{
			//for human player to estimate the trick
			if (playersList[0] != callBidder)
			{
				StartEstimatingPhase();
				ActivateBidPanel(true);
			}
			else
			{
				OnBidEnd?.Invoke();
			}
		}
		else
		{
			OnBidEnd?.Invoke();
		}
	}

	/// <summary>
	/// this will be the AI estimating tricks between 0-8(exclusive) in color rounds
	/// </summary>
	/// <returns></returns>
	public IEnumerator ColorRoundEstimationPhase()
	{
		Debug.Log("Color Esimation Phase !!!!!!!!!!!!!!!!!!!");

		for (int i = 1; i < 4; ++i)
		{
			if (!playersList[i].hasEstimated)
			{
				playersList[i].bidData.trickCount = playersList[i].specialCardsCount;
				int totalSum = 0;
				foreach (Player player in playersList)
				{
					totalSum += player.bidData.trickCount;
				}
				if (totalSum == 13)
				{
					playersList[i].bidData.trickCount = playersList[i].specialCardsCount + 1;
				}
				playersList[i].SetBidUI();
				playersList[i].hasEstimated = true;
				yield return new WaitForSeconds(1.5f);
			}
		}

		//transferring the bidamount to estimatedTrickCount
		foreach (Player player in playersList)
		{
			player.estimatedTrickCount = player.bidData.trickCount;
			player.bidData.trickCount = 0;
		}

		int max = -1;
		//check who is the call bidder and start their turn
		//also checking for WITH tags
		foreach (Player player in playersList)
		{
			if (player.estimatedTrickCount == max)
			{
				player.isWith = true;
				player.SetTag(PlayerTags.WITH);
			}
			else if (player.estimatedTrickCount > max)
			{
				max = player.estimatedTrickCount;
				callBidder = player;
			}
		}
		callBidder.SetTag(PlayerTags.CALL);
		TurnManager.instance.StopTurn();


		//we will check for Risk
		int sum = 0;
		foreach (Player player in playersList)
		{
			sum += player.estimatedTrickCount;
		}

		if (sum > 13)
		{
			GameManager.Instance.DifferenceText.text = "+" + (sum - 13).ToString();
		}
		else
		{
			GameManager.Instance.DifferenceText.text = (sum - 13).ToString();
		}

		SetLastPlayer();
		if (sum == 10 || sum == 11 || sum == 15 || sum == 16) lastPlayer.isRisk = true;
		else if (sum < 10 || sum > 16) lastPlayer.isDoubleRisk = true;
		GetLastPlayer().SetRiskTag();

		//check and apply for DASH tags
		foreach (Player pl in playersList)
		{
			if (pl.estimatedTrickCount == 0)
			{
				pl.isDash = true;
				pl.SetTag(PlayerTags.DASH);
			}
		}

		CurrentTurn turn = GameManager.Instance.GetTurnByPlayerRef(callBidder);
		if (turn != CurrentTurn.myTurn)
		{
			TurnManager.instance.StartTurn(turn, GlobalVariables.timeForEveryMove, GlobalVariables.timeForEveryMove, GameManager.Instance.PlayRandomCard);
			StartCoroutine(GameManager.Instance.NextPlayerTurn(turn, UnityEngine.Random.Range(3, 8)));
		}
		else if (turn == CurrentTurn.myTurn)
		{
			GameManager.Instance.isMyturn = true;
			TurnManager.instance.StartTurn(CurrentTurn.myTurn, GlobalVariables.timeForEveryMove, GlobalVariables.timeForEveryMove, GameManager.Instance.PlayRandomCard);
		}

		foreach (Player players in playersList)
		{
			players.SetScoreUI();
		}
	}

	public void ColorRoundTurn()
	{
		StopAllCoroutines();
		StartCoroutine(ColorRoundStartTurns());
	}

	private IEnumerator ColorRoundStartTurns()
	{
		for (int i = GameManager.Instance.cardDistributorIndex; i < playersList.Count; i++)
		{
			playersList[i].bidData.trickCount = playersList[i].specialCardsCount;
			playersList[i].SetBidUI();
			playersList[i].hasEstimated = true;
			yield return new WaitForSeconds(1.5f);
		}

		ActivateBidPanel(true);
	}

	private IEnumerator EstimationOfTricksAfterMe()
	{
		lastPlayer = playersList[0];
		for (int i = 1; i < 4; i++)
		{
			if (!playersList[i].hasEstimated)
			{
				if (playersList[i].hasPassed)
				{
					playersList[i].CloseTagUI();
					playersList[i].bidSuitHolder.SetActive(false);
				}

				int index = 0;
				if (maxTrick > playersList[i].specialCardsCount)
				{
					index = playersList[i].specialCardsCount;
				}
				else
				{
					index = UnityEngine.Random.Range(0, maxTrick);
				}
				int totalSum = 0;
				foreach (Player player in playersList)
				{
					totalSum += player.bidData.trickCount;
				}

				if (totalSum + index == 13)
				{
					index += 1;
				}

				playersList[i].bidData.trickCount = index;
				playersList[i].SetBidUI();

				lastPlayer = playersList[i];
				playersList[i].hasEstimated = true;
			}
			yield return new WaitForSeconds(1.5f);
		}

		int sum = 0;
		for (int i = 0; i < playersList.Count; i++)
		{
			sum += playersList[i].bidData.trickCount;
		}

		Debug.Log("Sum Kya Hai" + sum);
		if (sum == 10 || sum == 11 || sum == 15 || sum == 16)
		{
			lastPlayer.isRisk = true;
		}
		else if (sum < 10 || sum > 16)
		{
			lastPlayer.isDoubleRisk = true;
		}

		isEstimationRound = false;
		OnBidEnd?.Invoke();
	}

	#endregion

	#region DASH CALL
	public void DashCallPopup()
	{
		if (GameInfo.gameMode == GameMode.offline)
		{
			Debug.Log("DASH CALL!");

			TurnManager.instance.StopTurn();
			StopAllCoroutines();
			dashCallPopup.SetActive(true);
			// Custom Changes
			//TimerUtility.StopTimer("DashCallPopUpTimer");
			TimerUtility.StopTimer("BidPopUp");
			TimerUtility.EnableDebugLogging(true);

			StartDashCallPopUpTimer();
		}
		else
		{
			Debug.Log("DASH CALL!");
			bidPanel.SetActive(false);
			dashCallPopup.SetActive(true);
            // Custom Changes
            //TimerUtility.StopTimer("DashCallPopUpTimer");
            TimerUtility.StopTimer("BidPopUp");
			TimerUtility.EnableDebugLogging(true);
			StartDashCallTimer();
		}
	}

	private void StartDashCallTimer()
	{
		TimerUtility.StartTimer(timerId: "DashCallPopUpTimer", duration: GlobalVariables.timeForEveryMove, onTimerFinished: () =>
		{
			//then we set the dash call true
			dashCallPopup.SetActive(false);
			SetDashCallFalse(false);
		}, (time) =>
		{
			Debug.Log("DashCall Timer" + time);
			time = TimerUtility.GetRemainingTime("DashCallPopUpTimer");
			timer.text = TimerUtility.FormatCompactTime(time);
		}, useCompactFormat: true);
		timer.text = TimerUtility.FormatCompactTime(GlobalVariables.timeForEveryMove-1); ;
	}

	private void StartDashCallPopUpTimer()
	{
		TimerUtility.StartTimer(timerId: "DashCallPopUpTimer", duration: GlobalVariables.timeForEveryMove, onTimerFinished: OnDashCallPopUpTimerFinished, tickInterval: 0.5f, onTimerTick: OnDashCallPopUpTimerTick, useCompactFormat: true);
		timer.text = TimerUtility.FormatCompactTime(GlobalVariables.timeForEveryMove);
    }

	public void OnDashCallPopUpTimerFinished()
	{
		// Handle the timer finished logic
		dashCallPopup.SetActive(false);

		SetDashCallFalse(false);
		AudioManager.instance.gameSoundAudioSource.Stop();
	}

	private void OnDashCallPopUpTimerTick(float remainingTime)
	{
		// Update the UI with the remaining time
		remainingTime = TimerUtility.GetRemainingTime("DashCallPopUpTimer");
        if (remainingTime < 3f && remainingTime>0f)
        {
            AudioManager.instance.GameSoundAudioSource("Timer", true);
        }
        else
        {
            AudioManager.instance.gameSoundAudioSource.Stop();
        }
        Debug.Log("DashCall Timer: " + remainingTime);
		timer.text = TimerUtility.FormatCompactTime(remainingTime);
	}

	public void SetDashCallTrue()
	{
		Debug.Log("Dash Call True !!! Outside");
		if (GameInfo.gameMode == GameMode.offline)
		{
			playersList[0].isDashCall = true;
			playersList[0].SetTag(PlayerTags.DASH_CALL);
			playersList[0].bidData.trickCount = 0;
			playersList[0].bidData.bidCardSuit = CardSuit.None;
			TimerUtility.StopTimer("DashCallPopUpTimer");
			TimerUtility.StopTimer("BidPopUp");
			StopAllCoroutines();
			if (GameManager.Instance.cardDistributor == CurrentTurn.myTurn)
			{
				StartCoroutine(AIBiddingOnPlayerDashCall());
			}
			else
			{
				StartCoroutine(DistributionBidding());
			}
		}
		else
		{
			Debug.Log("Dash Call True !!! Inside Online");
			JSONObject data = new JSONObject();
			data.AddField("dashCall", true);
			data.AddField("matchId", GameInfo.matchID);
			SocketController.instance.Emit(SocketSystem.dashCall_SE, data);
			TimerUtility.StopTimer("DashCallPopUpTimer");
			TimerUtility.StopTimer("BidPopUp");
			TurnManager.instance.StopTurn();
		}
	}

	public void SetDashCallFalse(bool isTime = false)
	{
		Debug.Log("Dash Call False !!! Outside");
		if (GameInfo.gameMode == GameMode.offline)
		{
			playersList[0].isDashCall = false;
			playersList[0].CloseTagUI();
			TimerUtility.StopTimer("DashCallPopUpTimer");
			TimerUtility.StopTimer("BidPopUp");
			if (GameManager.Instance.cardDistributor == CurrentTurn.myTurn)
			{
				ActivateBidPanel(true);
			}
			else
			{
				StartCoroutine(DistributionBidding());
			}
		}
		else
		{
			Debug.Log("Dash Call False !!! Inside Online");
			if (isTime)
			{
				JSONObject data = new JSONObject();
				data.AddField("dashCall", false);
				data.AddField("matchId", GameInfo.matchID);
				SocketController.instance.Emit(SocketSystem.dashCall_SE, data);
			}
			TimerUtility.StopTimer("DashCallPopUpTimer");
			TimerUtility.StopTimer("BidPopUp");
			TurnManager.instance.StopTurn();
		}
	}

	#endregion

	#region AI BIDDING

	/// <summary>
	/// 3 times bidding of AI when the human player turns dash call ON
	/// </summary>
	private IEnumerator AIBiddingOnPlayerDashCall()
	{
		bool callerFound = false, bidDone = false;
		int i = 1, countOfPassedPlayers = 0;
		exemptedPlayers = 1;

		while (exemptedPlayers < 3)
		{
			//when we have traversed all the players, then we will check if two players has passed
			//that means the one not passed is the call bidder
			if (i > 3)
			{
				i = 1;
				if (countOfPassedPlayers >= 2 && !callerFound)
				{
					Player notPassedPlayer = GetNotPassedPlayer();
					if (notPassedPlayer != null)
					{
						callBidder = notPassedPlayer;
						maxTrick = callBidder.bidData.trickCount;
						maxCardSuit = callBidder.bidData.bidCardSuit;

						yield return new WaitForSeconds(1);
						RandomAssign();
						

						callerFound = true;

						GameManager.Instance.SetTrumpSuit(callBidder.bidData.bidCardSuit);
						GameManager.Instance.trumpSuitImage.sprite = GameManager.Instance.GetSpriteForSuit(GameManager.Instance.GetTrumpSuit());

						SetLastPlayer();

						StopAllCoroutines();
						StartCoroutine(EstimationOfTricks());
						break;
					}
				}
			}

			Player player = playersList[i];

			if (!player.hasPassed)
			{
				//player.hasPassed = UnityEngine.Random.value > 0.5f;
				//if (player.hasPassed)
				//{
				//    if (countOfPassedPlayers >= 2 && !callerFound)
				//    {
				//        Player notPassedPlayer = GetNotPassedPlayer();
				//        if (notPassedPlayer != null && !bidDone)
				//        {
				//            callBidder = notPassedPlayer;
				//            maxTrick = callBidder.bidData.trickCount;
				//            maxCardSuit = callBidder.bidData.bidCardSuit;
				//            GameManager.Instance.SetTrumpSuit(callBidder.bidData.bidCardSuit);
				//            GameManager.Instance.trumpSuitImage.sprite = GameManager.Instance.GetSpriteForSuit(GameManager.Instance.GetTrumpSuit());

				//            SetLastPlayer();

				//            StopAllCoroutines();
				//            StartCoroutine(EstimationOfTricks());
				//            bidDone = true;
				//            break;
				//        }
				//    }
				//    player.SetTag(PlayerTags.PASS);
				//    player.CloseTrickUI();
				//    countOfPassedPlayers++;
				//    exemptedPlayers++;
				//}
				//else
				//{
				//player.bidData.trickCount = UnityEngine.Random.Range(maxTrick, 13);

				if (player.specialCardsCount > maxTrick)
				{
					player.bidData.trickCount = player.specialCardsCount;
					player.bidData.bidCardSuit = GameManager.Instance.GetRandomGreaterEnumValue(maxCardSuit);
				}
				else
				{
					player.hasPassed = true;
					player.SetTag(PlayerTags.PASS);

					if (countOfPassedPlayers >= 2 && !callerFound)
					{
						Player notPassedPlayer = GetNotPassedPlayer();
						if (notPassedPlayer != null && !bidDone)
						{
							callBidder = notPassedPlayer;
							maxTrick = callBidder.bidData.trickCount;
							maxCardSuit = callBidder.bidData.bidCardSuit;
							GameManager.Instance.SetTrumpSuit(callBidder.bidData.bidCardSuit);
							GameManager.Instance.trumpSuitImage.sprite = GameManager.Instance.GetSpriteForSuit(GameManager.Instance.GetTrumpSuit());

							SetLastPlayer();

							StopAllCoroutines();
							StartCoroutine(EstimationOfTricks());
							bidDone = true;
							break;
						}
					}

					player.CloseTrickUI();
					countOfPassedPlayers++;
					exemptedPlayers++;
				}

				//do not let trickCount exceed 13
				if (player.bidData.trickCount > 13) player.bidData.trickCount = 13;

				player.SetTrickUI();

				//}
			}
			if (CheckIfThreePlayersPassed())
			{
				//that means everyone is exempted
				//we will restart the bidding phase
				GameManager.Instance.RestartRound();
				break;
			}
			CheckMaximumBid(player);
			i++;

			if (AllPlayersPassed())
			{
				Debug.Log("Bid Done!");
				GameManager.Instance.RestartRound();
				StopAllCoroutines();
				bidDone = true;
				break;
			}

			yield return new WaitForSeconds(1.5f);
		}
		if (countOfPassedPlayers >= 2 && !callerFound)
		{
			Player notPassedPlayer = GetNotPassedPlayer();
			if (notPassedPlayer != null && !bidDone)
			{
				callBidder = notPassedPlayer;
				maxTrick = callBidder.bidData.trickCount;
				maxCardSuit = callBidder.bidData.bidCardSuit;

				yield return new WaitForSeconds(1);
				RandomAssign();
				GameManager.Instance.SetTrumpSuit(callBidder.bidData.bidCardSuit);
				GameManager.Instance.trumpSuitImage.sprite = GameManager.Instance.GetSpriteForSuit(GameManager.Instance.GetTrumpSuit());

				SetLastPlayer();

				StopAllCoroutines();
				StartCoroutine(EstimationOfTricks());
				bidDone = true;
			}
		}
	}

	/// <summary>
	/// AI will bid once and this will go on for 3 times
	/// </summary>
	private IEnumerator AIBidOnce()
	{
		Player humanPlayer = playersList[0];
		if (humanPlayer != null)
		{
			if (humanPlayer.hasPassed)
			{
				StopAllCoroutines();
				StartCoroutine(PlayerPassedBetweenBidding());
			}
			else
			{
				bool dontActivateBidPanel = false;
				for (int i = 1; i < 4; ++i)
				{
					Player player = playersList[i];

					if (!player.hasPassed)
					{
						//player.hasPassed = UnityEngine.Random.value > 0.5f;
						//if (player.hasPassed)
						//{
						//    player.SetTag(PlayerTags.PASS);
						//    player.CloseTrickUI();
						//}

						//player.bidData.trickCount = UnityEngine.Random.Range(maxTrick, 13);

						if (player.specialCardsCount> maxTrick)
						{
							player.bidData.trickCount = player.specialCardsCount;
							player.bidData.bidCardSuit = GameManager.Instance.GetRandomGreaterEnumValue(maxCardSuit);
						}
						else
						{
							player.hasPassed = true;
							player.SetTag(PlayerTags.PASS);

							if (CheckIfThreePlayersPassed())
							{
								break;
							}

							//do not let trickCount exceed 13
							if (player.bidData.trickCount > 13) player.bidData.trickCount = 13;

						}
						CheckMaximumBid(player);
						player.SetTrickUI();
						yield return new WaitForSeconds(1.5f);
					}
				}
				if (CheckIfThreePlayersPassed())
				{
					Player notPassedplayer = GetNotPassedPlayer();
					if (notPassedplayer != null)
					{
						callBidder = notPassedplayer;
						maxTrick = callBidder.bidData.trickCount;

						yield return new WaitForSeconds(1);
						RandomAssign();

						maxCardSuit = callBidder.bidData.bidCardSuit;
						dontActivateBidPanel = true; GameManager.Instance.SetTrumpSuit(callBidder.bidData.bidCardSuit);
						GameManager.Instance.trumpSuitImage.sprite = GameManager.Instance.GetSpriteForSuit(GameManager.Instance.GetTrumpSuit());
						StopAllCoroutines();
						StartCoroutine(EstimationOfTricks());
					}
					else if (AllPlayersPassed())
					{
						GameManager.Instance.RestartRound();
						dontActivateBidPanel = true;
						StopAllCoroutines();
					}
				}
				if (!dontActivateBidPanel) ActivateBidPanel(true);
			}
		}
	}

	/// <summary>
	/// when player choses to pass between the bidding, this coroutine will fire up
	/// </summary>
	/// <returns></returns>
	private IEnumerator PlayerPassedBetweenBidding()
	{
		humanPlayerPassed = true;
		int i = 1, passedPlayers = GetPassedPlayersCount();

		while (passedPlayers <= 2)
		{
			if (i > 3)
			{
				i = 1;
				if (CheckIfThreePlayersPassed())
				{
					Player NotPassedPlayer = GetNotPassedPlayer();

					if (NotPassedPlayer != null)
					{
						callBidder = NotPassedPlayer;
						maxTrick = callBidder.bidData.trickCount;

						yield return new WaitForSeconds(1);
						RandomAssign();

						maxCardSuit = callBidder.bidData.bidCardSuit;
						break;
					}
				}
			}

			//either player will pass or just bid

			Player player = playersList[i];

			if (!player.hasPassed)
			{
				//player.hasPassed = UnityEngine.Random.value > 0.5f;
				//if (player.hasPassed)
				//{
				//    passedPlayers++;
				//    player.SetTag(PlayerTags.PASS);
				//    player.CloseTrickUI();

				//    if (CheckIfThreePlayersPassed())
				//    {
				//        Player NotPassedPlayer = GetNotPassedPlayer();

				//        if (NotPassedPlayer != null)
				//        {
				//            callBidder = NotPassedPlayer;
				//            maxTrick = callBidder.bidData.trickCount;

				//            yield return new WaitForSeconds(1);
				//            RandomAssign();

				//            maxCardSuit = callBidder.bidData.bidCardSuit;
				//            break;
				//        }
				//    }
				//}

				if (player.specialCardsCount> maxTrick)
				{
					player.bidData.trickCount = player.specialCardsCount;
					player.bidData.bidCardSuit = GameManager.Instance.GetRandomGreaterEnumValue(maxCardSuit);
				}
				else
				{
					player.hasPassed = true;
					player.SetTag(PlayerTags.PASS);

					passedPlayers++;
					player.SetTag(PlayerTags.PASS);
					player.CloseTrickUI();

					if (CheckIfThreePlayersPassed())
					{
						Player NotPassedPlayer = GetNotPassedPlayer();

						if (NotPassedPlayer != null)
						{
							callBidder = NotPassedPlayer;
							maxTrick = callBidder.bidData.trickCount;

							yield return new WaitForSeconds(1);
							RandomAssign();

							maxCardSuit = callBidder.bidData.bidCardSuit;
							break;
						}
					}
				}

				//do not let trickCount exceed 13
				if (player.bidData.trickCount > 13) player.bidData.trickCount = 13;

				CheckMaximumBid(player);
				player.SetTrickUI();
			}
			i++;
			yield return new WaitForSeconds(1.5f);
		}

		Player notPassedPlayer = GetNotPassedPlayer();
		if (notPassedPlayer != null)
		{
			callBidder = notPassedPlayer;
			maxCardSuit = callBidder.bidData.bidCardSuit;
			maxTrick = callBidder.bidData.trickCount; GameManager.Instance.SetTrumpSuit(callBidder.bidData.bidCardSuit);
			GameManager.Instance.trumpSuitImage.sprite = GameManager.Instance.GetSpriteForSuit(GameManager.Instance.GetTrumpSuit());
			StopAllCoroutines();
			StartCoroutine(EstimationOfTricks());
		}
	}

	private IEnumerator DistributionBidding()
	{
		for (int i = GameManager.Instance.cardDistributorIndex; i < playersList.Count; i++)
		{
			if (playersList[i].specialCardsCount > maxTrick)
			{
				playersList[i].bidData.trickCount = playersList[i].specialCardsCount;
				maxTrick = playersList[i].bidData.trickCount;
				playersList[i].bidData.bidCardSuit = GameManager.Instance.GetRandomGreaterEnumValue(maxCardSuit);
				maxCardSuit = playersList[i].bidData.bidCardSuit;
			}
			else
			{
				playersList[i].bidData.trickCount = maxTrick;
				playersList[i].bidData.bidCardSuit = maxCardSuit;
			}

			playersList[i].SetTrickUI();

			yield return new WaitForSeconds(1.5f);
		}

		if (playersList[0].isDashCall)
		{
			StartCoroutine(AIBiddingOnPlayerDashCall());
		}
		else
		{
			ActivateBidPanel(true);
		}
	}

	#endregion

	#region HUMAN PLAYER BIDDING - Call and Pass and Confirm
	public void Call()
	{
		if (GameInfo.gameMode == GameMode.offline)
		{
			TimerUtility.StopTimer("DashCallPopUpTimer");
			TimerUtility.StopTimer("BidPopUp");
			AudioManager.instance.gameSoundAudioSource.Stop();
			CheckMaximumBid(playersList[0]);
			//Player has called the bid amount
			playersList[0].SetTrickUI();
			StopAllCoroutines();
			StartCoroutine(AIBidOnce());
		}
		else
		{
			JSONObject data = new JSONObject();
			data.AddField("isPass", false);
			data.AddField("number", playersList[0].bidData.trickCount);
			data.AddField("trumpSuit", playersList[0].GetTrumpSuitID(playersList[0].bidData.bidCardSuit));
			data.AddField("matchId", GameInfo.matchID);
			SocketController.instance.Emit(SocketSystem.bidCall_SE, data);

			TimerUtility.StopTimer("DashCallPopUpTimer");
			TimerUtility.StopTimer("BidPopUp");
		}
	}

	public void Pass(bool isTime)
	{
		if (GameInfo.gameMode == GameMode.offline)
		{
			TimerUtility.StopTimer("DashCallPopUpTimer");
			TimerUtility.StopTimer("BidPopUp");
			AudioManager.instance.gameSoundAudioSource.Stop();
			Player player = playersList[0];
			player.CloseTrickUI();
			player.hasPassed = true;
			player.SetTag(PlayerTags.PASS);

			if (CheckIfThreePlayersPassed())
			{
				Debug.Log("Player has passed and we need to start estimating");
				Player notPassedPlayer = GetNotPassedPlayer();
				if (notPassedPlayer != null)
				{
					callBidder = notPassedPlayer;
					maxTrick = callBidder.bidData.trickCount;

					//if maxTrick is 0, that means the player didn't get the chance to even bid once
					// then make the player bid, then we will proceed ahead
					if (maxTrick <= 0)
					{
						callBidder.bidData.trickCount = UnityEngine.Random.Range(maxTrick, remainingTricks / 2);
						maxTrick = callBidder.bidData.trickCount;
					}

					maxCardSuit = callBidder.bidData.bidCardSuit; GameManager.Instance.SetTrumpSuit(callBidder.bidData.bidCardSuit);
					GameManager.Instance.trumpSuitImage.sprite = GameManager.Instance.GetSpriteForSuit(GameManager.Instance.GetTrumpSuit());
					StopAllCoroutines();
					StartCoroutine(EstimationOfTricks());
				}
			}
			else
			{
				StopAllCoroutines();
				StartCoroutine(AIBidOnce());
			}
		}
		else
		{
			//ONLINE MODE
			playersList[0].hasPassed = true;
			playersList[0].SetTag(PlayerTags.PASS);
			playersList[0].bidData.trickCount = 0;
			playersList[0].SetBidUI();
			if (isTime)
			{
				JSONObject data = new JSONObject();
				data.AddField("isPass", true);
				data.AddField("matchId", GameInfo.matchID);
				SocketController.instance.Emit(SocketSystem.bidCall_SE, data);
			}


			TimerUtility.StopTimer("DashCallPopUpTimer");
			TimerUtility.StopTimer("BidPopUp");
		}
	}

	public void Confirm(bool isTime = false)
	{
		if (GameInfo.gameMode == GameMode.offline)
		{
			if (playersList[0].hasPassed)
			{
				playersList[0].hasPassed = false;
				playersList[0].CloseTagUI();
			}

			TimerUtility.StopTimer("DashCallPopUpTimer");
			TimerUtility.StopTimer("BidPopUp");
			AudioManager.instance.gameSoundAudioSource.Stop();
			callButton.gameObject.SetActive(true);
			passButton.gameObject.SetActive(true);
			confirmButton.gameObject.SetActive(false);
			int sum = 0;
			if (IsColorRound)
			{
				playersList[0].SetBidUI();

				if (playersList[0].bidData.trickCount >= 8)
				{
					GameManager.Instance.SetTrumpSuit(playersList[0].bidData.bidCardSuit);
				}
				else
				{
					if (GameManager.Instance.RoundNumber >= 19)
					{
						GameManager.Instance.SetTrumpSuit(GameManager.Instance.GetColorRoundSuitAfterAllRoundCompletes());
					}
					else
					{
						GameManager.Instance.SetTrumpSuit(GameManager.Instance.GetColorRoundSuit());
					}
				}
				GameManager.Instance.trumpSuitImage.sprite = GameManager.Instance.GetSpriteForSuit(GameManager.Instance.GetTrumpSuit());

				foreach (Player player in playersList)
				{
					sum += player.estimatedTrickCount;
				}

				if (sum > 13)
				{
					GameManager.Instance.DifferenceText.text = "+" + (sum - 13).ToString();
				}
				else
				{
					GameManager.Instance.DifferenceText.text = (sum - 13).ToString();
				}

				Debug.Log("SUM DIKHA DE BHai !!!!::::" + sum);
				StopAllCoroutines();
				StartCoroutine(ColorRoundEstimationPhase());
			}
			else
			{
				callButton.gameObject.SetActive(true);
				passButton.gameObject.SetActive(true);
				confirmButton.gameObject.SetActive(false);
				foreach (Player player in playersList)
				{
					sum += player.bidData.trickCount;
				}

				if (sum > 13)
				{
					GameManager.Instance.DifferenceText.text = "+" + (sum - 13).ToString();
				}
				else
				{
					GameManager.Instance.DifferenceText.text = (sum - 13).ToString();
				}

				Debug.Log("SUM DIKHA DE BHai !!!!::::" + sum);
			}

			//difference of tricks


			//check for with tag
			if (!IsColorRound)
			{
				Player humanPlayer = playersList[0];
				if (humanPlayer != callBidder)
				{
					if (humanPlayer.bidData.trickCount == callBidder.bidData.trickCount)
					{
						humanPlayer.SetTag(PlayerTags.WITH);
					}
				}

				if (callBidder == playersList[1])
				{
					isEstimationRound = false;
					OnBidEnd?.Invoke();
				}
				else
				{
					playersList[0].SetBidUI();
					playersList[0].hasEstimated = true;
					StopAllCoroutines();
					StartCoroutine(EstimationOfTricksAfterMe());
				}
			}
		}
		else
		{
			//ONLINE GAME
			if (IsColorRound)
			{
				playersList[0].SetBidUI();
				if (isTime)
				{
					JSONObject data = new JSONObject();
					data.AddField("number", playersList[0].bidData.trickCount);
					data.AddField("trumpSuit", playersList[0].GetTrumpSuitID(playersList[0].bidData.bidCardSuit));
					data.AddField("matchId", GameInfo.matchID);
					SocketController.instance.Emit(SocketSystem.colorRound_SE, data);
				}

				TimerUtility.StopTimer("DashCallPopUpTimer");
				TimerUtility.StopTimer("BidPopUp");
			}
			else
			{
				if (playersList[0].hasPassed)
				{
					playersList[0].hasPassed = false;
					playersList[0].CloseTagUI();
					playersList[0].bidSuitHolder.SetActive(false);
				}

				playersList[0].SetBidUI();
				if (isTime)
				{
					JSONObject data = new JSONObject();
					data.AddField("number", playersList[0].bidData.trickCount);
					data.AddField("matchId", GameInfo.matchID);
					SocketController.instance.Emit(SocketSystem.estimation_SE, data);
				}

				TimerUtility.StopTimer("DashCallPopUpTimer");
				TimerUtility.StopTimer("BidPopUp");
			}
		}
	}


	#endregion
}

public class ColorRoundSelectedSuit
{
	public int RoundNumber;
	public CardSuit cardSuit;
}