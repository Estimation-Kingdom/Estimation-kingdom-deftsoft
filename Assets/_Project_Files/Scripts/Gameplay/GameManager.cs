using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
	#region SINGLETON
	public static GameManager Instance;

	private void Awake()
	{
		if (Instance == null)
		{
			Instance = this;
		}
	}

	#endregion

	public static event Action OnGameStart;
	public static event Action OnGameFinished;
	public static event Action OnBidStart;
	public static event Action<string> OnGetAudio;

	[Header("UI Elements")]
	public Image trumpSuitImage;
	public GameObject winPopUp;
	public Sprite emptyImage;
	public Text RoundText;
	public Image colorRoundImage;
	public Text NotifyText;
	public Text scoreMultiplier;
	public Text DifferenceText;
	public Text distributorText;
	public GameObject DistributorHolder;
	public GameObject DistributorHolderImage;
	public GameObject StationaryTableCard;
	public GameObject MobileTableCard;
	public Sprite[] distributorSprites;
	[SerializeField] private GameObject tableInformation;
	[SerializeField] private Text roundCountText;
	[SerializeField] private Text timeText;
	[SerializeField] private Text tableType;
	[SerializeField] private GameObject scoreSheetPanel;
	[SerializeField] public Button ChatButton;
	public Image backGroundImage;
	public Image tableImage;
	public List<BgImage> bgImage = new List<BgImage>();

	[Header("Sprite by Suit")]
	public Sprite noneSprite;
	public Sprite clubsSprite;
	public Sprite diamondSprite;
	public Sprite heartsSprite;
	public Sprite spadesSprite;
	public Sprite sansSprite;

	[Header("Tags Images")]
	public Sprite noneTagSprite;
	public Sprite withSprite;
	public Sprite dashSprite;
	public Sprite passSprite;
	public Sprite callSprite;
	public Sprite riskSprite;
	public Sprite doubleRiskSprite;
	public Sprite avoidSprite;
	public Sprite dashCallSprite;

	[Header("Cards")]
	public List<Card> deck = new List<Card>();
	public List<Card> myCardsForOffline = new List<Card>();
	public List<Card> myCardsForOnline = new List<Card>();
	private CardSuit _trumpSuit;
	private CardSuit _currentSuit;
	public List<Card> tableCards = new();

	[Header("For User Options Panel")]
	[SerializeField] private GameObject[] userOptionImages;
	[SerializeField] private GameObject userOptionsBG;
	[SerializeField] private GameObject[] playerInfo;

	// Human player in "Play Offline mode" is player 1
	[Header("Players")]
	[SerializeField] public List<Player> players = new List<Player>();
	[SerializeField] private Transform player1;
	[SerializeField] private Transform player2;
	[SerializeField] private Transform player3;
	[SerializeField] private Transform humanPlayer;
	public Transform cardsHolder;
	public int currentPlayerIndex = 0;

	[Header("Timer & Turn")]
	private float currentTime;
	[SerializeField] private Color defaultBorderColor;
	[SerializeField] private Color timerColor;

	[Header("Misc")]
	public CurrentTurn nextTurn = CurrentTurn.none;
	public bool isMyturn = false;
	public bool isAllPlayerLoose = false;
	public bool changeTimeScale = false;
	public int RoundNumber;
	public bool isExtendedRound = false;
	public int extendedRound;
	public bool isBid = false;
	public bool isExtended = false;


	[SerializeField, Header("Put the CardsArea here")] public Transform myCardsHolder;

	[Header("Card on table")]
	[SerializeField] private Transform myCardPosition;
	[SerializeField] private Transform player1CardPosition;
	[SerializeField] private Transform player2CardPosition;
	[SerializeField] private Transform player3CardPosition;
	[SerializeField] private Transform table;

	[Header("Winning Pop-Up Element")]
	[SerializeField] private List<ElementOfWinningPopUp> winners = new List<ElementOfWinningPopUp>();
	public List<Player> ResultList = new List<Player>();
	public Text WinCount;

	[Header("CurrentScore History List")]
	public List<ScoreHistory> scoreHistory = new List<ScoreHistory>();

	public int NumberOfRounds;
	public int cardDistributorIndex;
	public CurrentTurn cardDistributor;

	[Header("Gifts, Actions and Audios Data")]
	[SerializeField] private List<GiftItems> giftItems = new List<GiftItems>();
	[SerializeField] private List<ActionItems> actionItems = new List<ActionItems>();
	[SerializeField] private List<Sprite> ReceiverAndSend = new List<Sprite>();
	//Custom transform used for delaying recieved gift dissapearence after 5 seconds have passed
	private Transform DelayedGiftTransform;
	public GameObject CustomCardReference;
	public bool isDefaultCardSkin;
	public bool isCardSkin1;
	public bool isCardSkin2;
	public bool isCardSkin3;
	public bool isCardSkin4;
	public bool isCardSkin5;
	public bool isCardSkin6;
	public TMP_Text FlowerCountValue;
	public TMP_Text JuiceCountValue;
	public TMP_Text SodaCountValue;
	public TMP_Text WaterCountValue;
	public TMP_Text CofeeCountValue;
	public TMP_Text ThrowEggsCountValue;
	public TMP_Text ThrowTomatoesCountValue;
	public TMP_Text WaterSplashCountValue;
	public TMP_Text GunShotCountValue;
	public TMP_Text BombExplosionCountValue;
	public TMP_Text Audio1CountValue;
	public TMP_Text Audio2CountValue;
	public TMP_Text Audio3CountValue;
	public TMP_Text Audio4CountValue;
	public TMP_Text Audio5CountValue;
	public TMP_Text Audio6CountValue;
	public TMP_Text Audio7CountValue;
	public TMP_Text Audio8CountValue;
	public TMP_Text Audio9CountValue;
	public TMP_Text Audio10CountValue;
	public TMP_Text Audio11CountValue;
	public TMP_Text Audio12CountValue;
	public TMP_Text Audio13CountValue;
	public TMP_Text Audio14CountValue;
	public TMP_Text Audio15CountValue;

	public GameObject DiamondTableInformationHeadingText;
	public int[] thisRoundScores;

	[Tooltip("TurnCompleted Bool: To prevent two cards from both AI and Player Side at same time after time limit reached to peak or exceeded")] 
	public bool turnCompleted = false;

	#region UNITY FUNCTIONS
	void Start()
	{
		GettingPreviouslySelectedCardSkin();
		GettingCorrectGiftCount();
		GettingCorrectActionCount();
		GettingCorrectAudioAmount();
		if (GlobalVariables.TableType == "Red Diamond Table" || GlobalVariables.TableType == "Yellow Diamond Table" || GlobalVariables.TableType == "Blue Diamond Table")
		{
			SettingAccurateDiamondTableInformationHeadingText();
			Debug.Log("Diamond table type was detected and appropriate heading was given");
		}
		if (GameInfo.gameMode == GameMode.offline)
		{
			Debug.Log("Game mode was set detected as offline");
			Text text = DiamondTableInformationHeadingText.GetComponent<Text>();

			text.text = "Burj Khalifa";
			Debug.Log("This was the offline table informatio that was set" + text.text);
		}

		//SettingAccurateDiamondTableInformationHeadingText();

		AudioManager.instance.gameSoundAudioSource.volume = Settings.EffectsVolume;
		if (GameInfo.gameMode == GameMode.offline)
		{
			foreach (Player player in players)
			{
				player.GetComponent<Button>().interactable = false;
			}

			isExtended = false;
			GameInfo.gameScene = GameScene.GamePlay;

			colorRoundImage.gameObject.SetActive(false);
			ChatButton.gameObject.SetActive(false);
			DifferenceText.text = string.Empty;
			scoreMultiplier.text = string.Empty;
			extendedRound = 0;
			NumberOfRounds = GlobalVariables.numberOfRounds;
			NotifyText.text = "";
			OnGameStart?.Invoke();
		}
		else if (GameInfo.gameMode == GameMode.online)
		{
			SetUsersData();
			GameInfo.gameScene = GameScene.GamePlay;
			colorRoundImage.gameObject.SetActive(false);
			ChatButton.gameObject.SetActive(true);
			scoreMultiplier.text = string.Empty;
			ResultList.Clear();

			foreach (Player player in players)
			{
				player.GetComponent<Button>().interactable = true;
			}
		}



	}

	void Update()
	{
		if (changeTimeScale) Time.timeScale = 30f;
		else Time.timeScale = 1f;

	}

	private void OnApplicationFocus(bool focus)
	{
		if (!focus)
		{
			DOTween.CompleteAll(true);
		}
	}

	private void OnApplicationPause(bool pause)
	{
		if (pause)
		{
			DOTween.CompleteAll(true);
		}
	}

	#endregion

	#region FUNCTIONS FOR OFFLINE

	public void GetCardDistributorInfo()
	{
		if ((RoundNumber + extendedRound) % 4 == 0)
		{
			cardDistributorIndex = 3;
			cardDistributor = CurrentTurn.AI4;
		}
		else if ((RoundNumber + extendedRound) % 4 == 1)
		{
			cardDistributorIndex = 0;
			cardDistributor = CurrentTurn.myTurn;
		}
		else if ((RoundNumber + extendedRound) % 4 == 2)
		{
			cardDistributorIndex = 1;
			cardDistributor = CurrentTurn.AI2;
		}
		else if ((RoundNumber + extendedRound) % 4 == 3)
		{
			cardDistributorIndex = 2;
			cardDistributor = CurrentTurn.AI3;
		}
	}

	public void SetGameInformation()
	{
		if (GameInfo.gameMode == GameMode.offline)
		{
			roundCountText.text = PlayerPrefs.GetString("numberOfRounds");
			timeText.text = PlayerPrefs.GetString("timeForEveryMove");
			//Debug.Log("popopo GameMode that was detected was OFFline and roundCount and perMoveTimer are :-"+roundCountText.text+" and "+timeText.text);
		}
		else
		{
			roundCountText.text = GlobalVariables.numberOfRounds.ToString();
			timeText.text = GlobalVariables.timeForEveryMove.ToString();
			//Debug.Log("popopo GameMode that was detected was ONline and roundCount and perMoveTimer are :-" + roundCountText.text + " and " + timeText.text);
		}

		//roundcounttext.text = rounds.tostring();
		//timetext.text = time.tostring();
		if (GlobalVariables.TableType == "red diamond table" || GlobalVariables.TableType == "yellow diamond table" || GlobalVariables.TableType == "blue diamond table")
		{
			SettingAccurateDiamondTableInformationHeadingText();
		}




		if (GameInfo.gameMode == GameMode.online)
		{
			int LocaleID = PlayerPrefs.GetInt("LocaleID");
			if (LocaleID == 0)
			{
				tableType.text = GlobalVariables.TableType.ToString();
			}
			else
			{
				tableType.text = ChangeTextAccordingToLanguage(GlobalVariables.TableType.ToString());
			}
		}
	}
	public void SettingAccurateDiamondTableInformationHeadingText()
	{
		Text text = DiamondTableInformationHeadingText.GetComponent<Text>();

		text.text = PlayerPrefs.GetString("DiamondTableTypeInfo", GlobalVariables.TableType);
		Debug.Log("Selected diamond table type information is " + text);
		/*if(i==1)
		{
			text.text = PlayerPrefs.GetString("DiamondTableTypeInfo","Yellow Diamond");
			Debug.Log("Diamondtable yellow was selected");
		}
		else if(i==2)
		{
            text.text = "Blue Diamond";
            Debug.Log("Diamondtable blue was selected");
        }
		else if(i==3)
		{
            text.text = "Red Diamond";
            Debug.Log("Diamondtable red was selected");
        }*/
	}

	private string ChangeTextAccordingToLanguage(string value)
	{
		switch (value)
		{
			case "BURJ KHALIFA":
				return "برج خليفة";
			case "STATUE OF LIBERTY":
				return "تمثال الحرية";
			case "BIG BEN":
				return "بيغ بن";
			case "EIFFEL TOWER":
				return "برج ايفل";
			case "TAJ MAHAL":
				return "تاج محل";
			case "COLOSSEUM":
				return "الكولوسيوم";
			case "PYRAMIDS":
				return "طاولة الماس الأحمرy";
			case "RED DIAMOND TABLE":
				return "بيغ بن";
			case "YELLOW DIAMOND TABLE":
				return "طاولة الماس الصفراء";
			case "BLUE DIAMAOND TABLE":
				return "طاولة الماس الأزرق";
			default:
				return "طاولة الماس الصفراء"; // Default case
		}
	}


	public void ToggleInformation()
	{
		CloseInfo();
		tableInformation.SetActive(!tableInformation.activeInHierarchy);
	}

	public void CheckPlayer1ForAvoidTag()
	{
		int spadeCount = 0;
		int clubCount = 0;
		int heartCount = 0;
		int diamondsCount = 0;

		for (int i = 0; i < myCardsForOffline.Count; i++)
		{
			if (myCardsForOffline[i].suit == CardSuit.Spades) spadeCount++;
			else if (myCardsForOffline[i].suit == CardSuit.Clubs) clubCount++;
			else if (myCardsForOffline[i].suit == CardSuit.Hearts) heartCount++;
			else if (myCardsForOffline[i].suit == CardSuit.Diamond) diamondsCount++;
		}

		if (spadeCount <= 0 || clubCount <= 0 || heartCount <= 0 || diamondsCount <= 0)
		{
			//this means the player is avoid tagged
			players[0].isAvoid = true;
			players[0].SetAvoidTag();
		}
	}

	public CardSuit GetColorRoundSuit()
	{
		switch (RoundNumber)
		{
			case 14:
				return CardSuit.Sans;
			case 15:
				return CardSuit.Spades;
			case 16:
				return CardSuit.Hearts;
			case 17:
				return CardSuit.Diamond;
			case 18:
				return CardSuit.Clubs;
			default:
				return CardSuit.None;
		}
	}

	public CardSuit GetColorRoundSuitAfterAllRoundCompletes() => BidManager.instance.cardSuitSelectedInColorRound[RoundNumber];

	public Sprite GetRiskSprite(bool isRisk, bool isDoubleRisk)
	{
		if (isRisk && !isDoubleRisk) return riskSprite;
		else if (!isRisk && isDoubleRisk) return doubleRiskSprite;
		else
		{
			return null;
		}
	}

	//This deletes all the children of the given transform
	public void DeleteAllChildren(Transform parent)
	{
		for (int i = parent.childCount - 1; i >= 0; i--)
		{
			GameObject.Destroy(parent.GetChild(i).gameObject);
		}
	}

	public CardSuit GetTrumpSuit() => _trumpSuit;

	public CardSuit GetCurrentSuit() => _currentSuit;

	public void SetTrumpSuit(CardSuit trumpSuit) => _trumpSuit = trumpSuit;

	public List<Player> GetPlayerList() => players;

	public void InitCards()
	{
		var cards = HelperUtil.GameLibrary.GetCards();
		for (int i = 0; i < cards.Count; i++)
		{
			var newCard = HelperUtil.Instantiate<Card>(ResourcesPath.Gameplay.Card, cardsHolder);
			if (isDefaultCardSkin)
			{
				Debug.Log("XYZ the card initiation wud have been done using the normal skin");
				newCard.SetCardData(cards[i].cardNumber, cards[i].cardName, cards[i].suit, cards[i].cardSprite, cards[i].cardOrderValue);
				newCard.transform.localScale = Vector3.one;
				deck.Add(newCard);
			}
			else if (isCardSkin1)
			{
				Debug.Log("XYZ the card initiation wud have been done using the second skin");
				newCard.SetCardData(cards[i].cardNumber, cards[i].cardName, cards[i].suit, cards[i].newCardSprite1, cards[i].cardOrderValue);
				newCard.transform.localScale = Vector3.one;
				deck.Add(newCard);
			}
			else if (isCardSkin2)
			{
				Debug.Log("XYZ the card initiation wud have been done using the third skin");
				newCard.SetCardData(cards[i].cardNumber, cards[i].cardName, cards[i].suit, cards[i].newCardSprite2, cards[i].cardOrderValue);
				newCard.transform.localScale = Vector3.one;
				deck.Add(newCard);
			}
			//!isDefaultCardSkin && !isCardSkin1 && isCardSkin2
			else if (isCardSkin3)
			{
				Debug.Log("XYZ the card initiation wud have been done using the third skin");
				newCard.SetCardData(cards[i].cardNumber, cards[i].cardName, cards[i].suit, cards[i].newCardSprite3, cards[i].cardOrderValue);
				newCard.transform.localScale = Vector3.one;
				deck.Add(newCard);
			}
			else if (isCardSkin4)
			{
				Debug.Log("XYZ the card initiation wud have been done using the fourth skin");
				newCard.SetCardData(cards[i].cardNumber, cards[i].cardName, cards[i].suit, cards[i].newCardSprite4, cards[i].cardOrderValue);
				newCard.transform.localScale = Vector3.one;
				deck.Add(newCard);
			}
			else if (isCardSkin5)
			{
				Debug.Log("XYZ the card initiation wud have been done using the fifth skin");
				newCard.SetCardData(cards[i].cardNumber, cards[i].cardName, cards[i].suit, cards[i].newCardSprite5, cards[i].cardOrderValue);
				newCard.transform.localScale = Vector3.one;
				deck.Add(newCard);
			}
			else if (isCardSkin6)
			{
				Debug.Log("XYZ the card initiation wud have been done using the six skin");
				newCard.SetCardData(cards[i].cardNumber, cards[i].cardName, cards[i].suit, cards[i].newCardSprite6, cards[i].cardOrderValue);
				newCard.transform.localScale = Vector3.one;
				deck.Add(newCard);
			}
			else if (!isDefaultCardSkin && !isCardSkin1 && !isCardSkin2 && !isCardSkin3 && !isCardSkin4 && !isCardSkin5 && !isCardSkin6)
			{
				Debug.Log("XYZ This is the situation where no card skin was selected specially in the settings first");
				Debug.Log("XYZ the card initiation wud have been done using the normal skin");
				newCard.SetCardData(cards[i].cardNumber, cards[i].cardName, cards[i].suit, cards[i].cardSprite, cards[i].cardOrderValue);
				newCard.transform.localScale = Vector3.one;
				deck.Add(newCard);
			}

		}
	}
	/// <Custom>
	/// These are coustom functions :-

	public void DefaultCardSkinSelection()
	{
		Debug.Log("XYZ Normal card skin was selected");
		//CustomCardReference.GetComponent<Image>().color = Color.white;
		CardSkinRefresher();
		isDefaultCardSkin = true;
		SettingCorrectDistributorImage(0);


	}
	public void SecondCardSkinSelection()
	{
		Debug.Log("XYZ Second card skin was selected");
		//CustomCardReference.GetComponent<Image>().color = Color.blue;
		CardSkinRefresher();
		isCardSkin1 = true;
		SettingCorrectDistributorImage(1);

	}
	public void ThirdCardSkinSelection()
	{
		Debug.Log("XYZ Third card skin was selected");
		//CustomCardReference.GetComponent<Image>().color = Color.green;
		CardSkinRefresher();
		isCardSkin2 = true;
		SettingCorrectDistributorImage(2);
	}
	public void FourthCardSkinSelection()
	{
		Debug.Log("Fourth card skin was selected");
		CardSkinRefresher();
		isCardSkin3 = true;
		SettingCorrectDistributorImage(3);
	}
	public void FifthCardSkinSelection()
	{
		Debug.Log("Fifth card skin was selected");
		CardSkinRefresher();
		isCardSkin4 = true;
		SettingCorrectDistributorImage(4);
	}
	public void SixthCardSkinSelection()
	{
		Debug.Log("Sixth card skin was selected");
		CardSkinRefresher();
		isCardSkin5 = true;
		SettingCorrectDistributorImage(5);
	}
	public void SeventhCardSkinSelection()
	{
		Debug.Log("Seventh card skin was selected");
		CardSkinRefresher();
		isCardSkin6 = true;
		SettingCorrectDistributorImage(6);
	}
	public void CardSkinRefresher()
	{
		isDefaultCardSkin = false;
		isCardSkin1 = false;
		isCardSkin2 = false;
		isCardSkin3 = false;
		isCardSkin4 = false;
		isCardSkin5 = false;
		isCardSkin6 = false;
	}

	public void ManuallySettingOnlineGameMode()
	{

	}
	public void GettingPreviouslySelectedCardSkin()
	{
		String CurrentlySelectedCardSkin = PlayerPrefs.GetString("selectedCardSkin", "defaultCardSkin");
		if (CurrentlySelectedCardSkin == "defaultCardSkin")
		{
			DefaultCardSkinSelection();
		}
		else if (CurrentlySelectedCardSkin == "cardSkin1")
		{
			SecondCardSkinSelection();
		}
		else if (CurrentlySelectedCardSkin == "cardSkin2")
		{
			ThirdCardSkinSelection();
		}
		else if (CurrentlySelectedCardSkin == "cardSkin3")
		{
			FourthCardSkinSelection();
		}
		else if (CurrentlySelectedCardSkin == "cardSkin4")
		{
			FifthCardSkinSelection();
		}

		else if (CurrentlySelectedCardSkin == "cardSkin5")
		{
			SixthCardSkinSelection();
		}

		else if (CurrentlySelectedCardSkin == "cardSkin6")
		{
			SeventhCardSkinSelection();
		}


	}
	public void SettingCorrectDistributorImage(int i)
	{
		DistributorHolderImage.GetComponentInChildren<Image>().sprite = distributorSprites[i];
		StationaryTableCard.GetComponentInChildren<Image>().sprite = distributorSprites[i];
		MobileTableCard.GetComponentInChildren<Image>().sprite = distributorSprites[i];
		/*Image j = DistributorHolderImage.GetComponent<Image>();
		j.sprite = distributorSprites[i];*/

		Debug.Log("Distributor image was changed to array sprite " + i);
	}
	public void GettingCorrectGiftCount()
	{
		if (SessionManager.Instance != null)
		{
			FlowerCountValue.text = SessionManager.Instance.FlowersICV.ToString();
			JuiceCountValue.text = SessionManager.Instance.JuiceICV.ToString();
			SodaCountValue.text = SessionManager.Instance.SodaICV.ToString();
			CofeeCountValue.text = SessionManager.Instance.CofeeICV.ToString();
			WaterCountValue.text = SessionManager.Instance.WaterICV.ToString();
		}
		else
		{
			FlowerCountValue.text = PlayerPrefs.GetInt("FlowersICV", 0).ToString();
			JuiceCountValue.text = PlayerPrefs.GetInt("JuiceICV", 0).ToString();
			SodaCountValue.text = PlayerPrefs.GetInt("SodaICV", 0).ToString();
			CofeeCountValue.text = PlayerPrefs.GetInt("CoffeeICV", 0).ToString();
			WaterCountValue.text = PlayerPrefs.GetInt("WaterICV", 0).ToString();
		}

	}
	public void GettingCorrectActionCount()
	{
		if (SessionManager.Instance != null)
		{
			ThrowEggsCountValue.text = SessionManager.Instance.Throw_EggsICV.ToString();
			ThrowTomatoesCountValue.text = SessionManager.Instance.Throw_TomatoesICV.ToString();
			WaterSplashCountValue.text = SessionManager.Instance.Water_SplashICV.ToString();
			GunShotCountValue.text = SessionManager.Instance.Gun_ShotICV.ToString();
			BombExplosionCountValue.text = SessionManager.Instance.Bomb_ExplosionICV.ToString();

		}
		else
		{
			ThrowEggsCountValue.text = PlayerPrefs.GetInt("ThrowEggsICV", 0).ToString();
			ThrowTomatoesCountValue.text = PlayerPrefs.GetInt("ThrowTomatoesICV", 0).ToString();
			WaterSplashCountValue.text = PlayerPrefs.GetInt("WaterSplashICV", 0).ToString();
			GunShotCountValue.text = PlayerPrefs.GetInt("GunShotICV", 0).ToString();
			BombExplosionCountValue.text = PlayerPrefs.GetInt("BombExplosionICV", 0).ToString();
		}
	}
	public void GettingCorrectAudioAmount()
	{
		if (SessionManager.Instance != null)
		{
			Audio1CountValue.text = SessionManager.Instance.Audio_1ICV.ToString();
			Audio2CountValue.text = SessionManager.Instance.Audio_2ICV.ToString();
			Audio3CountValue.text = SessionManager.Instance.Audio_3ICV.ToString();
			Audio4CountValue.text = SessionManager.Instance.Audio_4ICV.ToString();
			Audio5CountValue.text = SessionManager.Instance.Audio_5ICV.ToString();
			Audio6CountValue.text = SessionManager.Instance.Audio_6ICV.ToString();
			Audio7CountValue.text = SessionManager.Instance.Audio_7ICV.ToString();
			Audio8CountValue.text = SessionManager.Instance.Audio_8ICV.ToString();
			Audio9CountValue.text = SessionManager.Instance.Audio_9ICV.ToString();
			Audio10CountValue.text = SessionManager.Instance.Audio_10ICV.ToString();
			Audio11CountValue.text = SessionManager.Instance.Audio_11ICV.ToString();
			Audio12CountValue.text = SessionManager.Instance.Audio_12ICV.ToString();
			Audio13CountValue.text = SessionManager.Instance.Audio_13ICV.ToString();
			Audio14CountValue.text = SessionManager.Instance.Audio_14ICV.ToString();
			Audio15CountValue.text = SessionManager.Instance.Audio_15ICV.ToString();

		}
		else
		{
			Audio1CountValue.text = PlayerPrefs.GetInt("Audio_1ICV", 0).ToString();
			Audio2CountValue.text = PlayerPrefs.GetInt("Audio_2ICV", 0).ToString();
			Audio3CountValue.text = PlayerPrefs.GetInt("Audio_3ICV", 0).ToString();
			Audio4CountValue.text = PlayerPrefs.GetInt("Audio_4ICV", 0).ToString();
			Audio5CountValue.text = PlayerPrefs.GetInt("Audio_5ICV", 0).ToString();
			Audio6CountValue.text = PlayerPrefs.GetInt("Audio_6ICV", 0).ToString();
			Audio7CountValue.text = PlayerPrefs.GetInt("Audio_7ICV", 0).ToString();
			Audio8CountValue.text = PlayerPrefs.GetInt("Audio_8ICV", 0).ToString();
			Audio9CountValue.text = PlayerPrefs.GetInt("Audio_9ICV", 0).ToString();
			Audio10CountValue.text = PlayerPrefs.GetInt("Audio_10ICV", 0).ToString();
			Audio11CountValue.text = PlayerPrefs.GetInt("Audio_11ICV", 0).ToString();
			Audio12CountValue.text = PlayerPrefs.GetInt("Audio_12ICV", 0).ToString();
			Audio13CountValue.text = PlayerPrefs.GetInt("Audio_13ICV", 0).ToString();
			Audio14CountValue.text = PlayerPrefs.GetInt("Audio_14ICV", 0).ToString();
			Audio15CountValue.text = PlayerPrefs.GetInt("Audio_15ICV", 0).ToString();

		}

	}


	/// </Custom>


	public void DistributeCards()
	{
		RoundNumber = GlobalVariables.numberOfRounds - NumberOfRounds + 1;
		RoundText.text = (RoundNumber + extendedRound).ToString();
		if (BidManager.instance.IsColorRound)
		{
			colorRoundImage.gameObject.SetActive(true);
		}
		else
		{
			colorRoundImage.gameObject.SetActive(false);
		}
		SetScoreMultiplierText();
		foreach (Player player in players)
		{
			player.RemoveAllTags();
			player.bidData.trickCount = 0;
			player.bidData.bidCardSuit = CardSuit.None;
			_trumpSuit = CardSuit.None;
			trumpSuitImage.sprite = emptyImage;
			player.currentTrickCount = 0;
			player.estimatedTrickCount = 0;
			player.bidText.text = player.currentTrickCount + "/" + player.estimatedTrickCount;
		}

		for (int i = 0; i < 52; i++)
		{
			int cardIndex = UnityEngine.Random.Range(0, deck.Count);
			Card card = deck[cardIndex];
			card.transform.localScale = Vector3.one;
			card.gameObject.SetActive(true);
			deck.Remove(card);

			if (i % 4 == 0)
			{
				//my cards
				myCardsForOffline.Add(card);
				card.gameObject.SetActive(false);
			}
			else if (i % 4 == 1)
			{
				//player1 cards
				AIHandler.Instance.player1Cards.Add(card);
				card.transform.SetParent(player1);
				card.transform.localPosition = Vector3.zero;
				card.transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);
				card.gameObject.SetActive(false);
			}
			else if (i % 4 == 2)
			{
				//player2 cards
				AIHandler.Instance.player2Cards.Add(card);
				card.transform.SetParent(player2);
				card.transform.localPosition = Vector3.zero;
				card.transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);
				card.gameObject.SetActive(false);
			}
			else if (i % 4 == 3)
			{
				//player3 cards
				AIHandler.Instance.player3Cards.Add(card);
				card.transform.SetParent(player3);
				card.transform.localPosition = Vector3.zero;
				card.transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);
				card.gameObject.SetActive(false);
			}
		}

		SetMyCardsInSpecificOrder(CardArrangement.instance.GetIsAscendingOrder(), true);

		foreach (Card card in myCardsForOffline)
		{
			card.transform.SetParent(myCardsHolder);
			card.transform.localPosition = Vector3.zero;
			card.transform.localScale = Vector3.one;
			Debug.Log(card.GetCardPower() + " Card Name : " + card.cardNumber + " " + card.suit);
		}
		CardDistributionAnimation.instance.gameObject.SetActive(true);
		StartCoroutine(CardDistributionAnimation.instance.AnimateDistribution());
	}

	void SetScoreMultiplierText()
	{
		if (TrickManager.Instance.scoreMultiplier > 2)
		{
			scoreMultiplier.text = "x4";
		}
		else if (TrickManager.Instance.scoreMultiplier == 2)
		{
			scoreMultiplier.text = "x2";
		}
		else
		{
			scoreMultiplier.text = string.Empty;
		}
	}

	public void SetMyCardsInSpecificOrder(bool isAscending, bool isOffline)
	{
		if (isOffline)
		{
			if (isAscending)
			{
				myCardsForOffline.Sort((card1, card2) =>
				{
					return card1.cardOrderValue.CompareTo((card2.cardOrderValue));
				});

			}
			else
			{
				myCardsForOffline.Sort((card1, card2) =>
				{
					return card2.cardOrderValue.CompareTo((card1.cardOrderValue));
				});
			}
		}
		else
		{
			if (isAscending)
			{
				myCardsForOnline.Sort((card1, card2) =>
				{
					return card1.cardOrderValue.CompareTo((card2.cardOrderValue));
				});

			}
			else
			{
				myCardsForOnline.Sort((card1, card2) =>
				{
					return card2.cardOrderValue.CompareTo((card1.cardOrderValue));
				});
			}
		}

	}

	public void RestartRound()
	{
		if (isAllPlayerLoose)
		{
			Debug.Log("Round Restarted !");
			NumberOfRounds++;
			NotifyText.text = "Saayda";
			AudioManager.instance.GameSoundAudioSource("Saayda", false);
			BidManager.instance.EnableAllSuitButtons();
			HelperUtil.CallAfterDelay(() =>
			{
				NotifyText.text = "";

				foreach (Player player in players)
					player.CloseAvoidOrRiskOrEstimatedTag();

				DistributeCards();

				if (RoundNumber >= 14 && RoundNumber <= 18)
				{
					BidManager.instance.IsColorRound = true;
					BidManager.instance.SetMaxTrick(0);
					BidManager.instance.maxCardSuit = GetColorRoundSuit();
					BidManager.instance.ActivateBidPanel(true);
				}
				else if (RoundNumber >= 19)
				{
					BidManager.instance.IsColorRound = true;
					BidManager.instance.SetMaxTrick(0);
					BidManager.instance.maxCardSuit = GetColorRoundSuitAfterAllRoundCompletes();
					BidManager.instance.ActivateBidPanel(true);
				}
				else BidManager.instance.DashCallPopup();

			}, 4f);
		}

		//every player's bidData will become 0
		//trumpsuit will be club again
		//maxTrick will be 4 again
		//show the scores again

		foreach (Player player in players)
		{
			player.bidData.trickCount = 0;
		}

		_trumpSuit = CardSuit.Clubs;
		BidManager.instance.SetMaxTrick(4);

		BidManager.instance.EnableAllSuitButtons();
	}

	public void GoToMainMenu()
	{
		GameInfo.gameMode = GameMode.none;
		StopAllCoroutines();
		SceneManager.LoadScene("UI_Scene");
	}

	public void PlayCard(Card card, CurrentTurn cardPlayedBy)
	{
		AudioManager.instance.GameSoundAudioSource("CardPlayed", false);
		Debug.Log("CurrentTurn" + cardPlayedBy);
		int AIdelayBeforeThrowingCard = UnityEngine.Random.Range(3, 8);
		if (cardPlayedBy == CurrentTurn.AI2)
		{
			card.gameObject.SetActive(true);
			Tween myTween = card.transform.DOMove(player1CardPosition.position, 0.5f);
			myTween.onStepComplete += () =>
			{
				card.transform.SetParent(table);
				global::AIHandler.Instance.player1Cards.Remove(card);
				tableCards.Add(card);
				var dict = global::TrickManager.Instance.GetCardsPlayedByPlayers();
				dict.Add(card.cardName, players[1]);
				if (table.childCount >= 4)
				{
					global::TurnManager.instance.StopTurn();
					global::UnityEngine.Debug.Log("Card on the table" + table.childCount);
					global::TrickManager.Instance.CheckPlayArea();
				}
				else
				{
					global::TurnManager.instance.StopTurn();
					global::TurnManager.instance.StartTurn(global::CurrentTurn.AI3, global::GlobalVariables.timeForEveryMove, global::GlobalVariables.timeForEveryMove, PlayRandomCard);
					StartCoroutine(NextPlayerTurn(CurrentTurn.AI3, AIdelayBeforeThrowingCard));
					isMyturn = false;
				}
			};
			card.transform.DOScale(0.4f, 0.5f);
		}
		else if (cardPlayedBy == CurrentTurn.AI3)
		{
			card.gameObject.SetActive(true);
			Tween myTween = card.transform.DOMove(player2CardPosition.position, 0.5f);
			myTween.onStepComplete += () =>
			{
				card.transform.SetParent(table);
				AIHandler.Instance.player2Cards.Remove(card);
				var dict = TrickManager.Instance.GetCardsPlayedByPlayers();
				dict.Add(card.cardName, players[2]);
				tableCards.Add(card);
				if (table.childCount >= 4)
				{
					TurnManager.instance.StopTurn();
					Debug.Log("Card on the table" + table.childCount);
					TrickManager.Instance.CheckPlayArea();
				}
				else
				{
					TurnManager.instance.StopTurn();
					TurnManager.instance.StartTurn(CurrentTurn.AI4, GlobalVariables.timeForEveryMove, GlobalVariables.timeForEveryMove, PlayRandomCard);
					StartCoroutine(NextPlayerTurn(CurrentTurn.AI4, AIdelayBeforeThrowingCard));
					isMyturn = false;
				}
			};

			card.transform.DOScale(0.4f, 0.5f);

		}
		else if (cardPlayedBy == CurrentTurn.AI4)
		{
			card.gameObject.SetActive(true);
			Tween myTween = card.transform.DOMove(player3CardPosition.position, 0.5f);
			myTween.onStepComplete += () =>
			{
				card.transform.SetParent(table);
				tableCards.Add(card);
				AIHandler.Instance.player3Cards.Remove(card);
				var dict = TrickManager.Instance.GetCardsPlayedByPlayers();
				dict.Add(card.cardName, players[3]);
				if (table.childCount >= 4)
				{
					TurnManager.instance.StopTurn();
					Debug.Log("Card on the table" + table.childCount);
					TrickManager.Instance.CheckPlayArea();
				}
				else
				{
					TurnManager.instance.StopTurn();
					TurnManager.instance.StartTurn(CurrentTurn.myTurn, GlobalVariables.timeForEveryMove, GlobalVariables.timeForEveryMove, PlayRandomCard);
					StartCoroutine(NextPlayerTurn(CurrentTurn.myTurn, AIdelayBeforeThrowingCard));
					isMyturn = true;
				}
			};

			card.transform.DOScale(0.4f, 0.5f);
		}
		else if (cardPlayedBy == CurrentTurn.myTurn)
		{
			List<Card> cardOnTable = new List<Card>(tableCards);
			if (cardOnTable.Count > 0)
			{
				var mySameSuitCards = myCardsForOffline.FindAll((card) => card.suit == cardOnTable[0].suit);

				if (card.suit == cardOnTable[0].suit)
				{
					MyMove(card, AIdelayBeforeThrowingCard);
					isMyturn = false;
				}
				else
				{
					if (mySameSuitCards.Count == 0)
					{
						MyMove(card, AIdelayBeforeThrowingCard);
						isMyturn = false;
					}
					else
					{
						card.GetComponent<Image>().color = Color.red;
						HelperUtil.CallAfterDelay(() => card.GetComponent<Image>().color = Color.white, 0.1f);
					}
				}

			}
			else
			{
				MyMove(card, AIdelayBeforeThrowingCard);
				isMyturn = false;
			}

		}
	}

	public IEnumerator NextPlayerTurn(CurrentTurn currentTurn, int time)
	{
		yield return new WaitForSeconds(time);
		AIHandler.Instance.onPlayAICard(currentTurn);
	}

	private void MyMove(Card card, int AIdelayBeforeThrowingCard)
	{
		Tween myTween = card.transform.DOMove(myCardPosition.position, 0.5f);
		myTween.onStepComplete += () =>
		{
			card.transform.SetParent(table);
			myCardsForOffline.Remove(card);
			tableCards.Add(card);
			var dict = TrickManager.Instance.GetCardsPlayedByPlayers();
			dict.Add(card.cardName, players[0]);

			if (table.childCount >= 4)
			{
				TurnManager.instance.StopTurn();
				Debug.Log("Card on the table" + table.childCount);
				TrickManager.Instance.CheckPlayArea();
			}
			else
			{
				TurnManager.instance.StopTurn();
				TurnManager.instance.StartTurn(CurrentTurn.AI2, GlobalVariables.timeForEveryMove, GlobalVariables.timeForEveryMove, PlayRandomCard);
				StartCoroutine(NextPlayerTurn(CurrentTurn.AI2, AIdelayBeforeThrowingCard));
				isMyturn = false;
			}
		};

		card.transform.DOScale(0.4f, 0.5f);
	}

	public void PlayRandomCard()
	{
		AudioManager.instance.GameSoundAudioSource("CardPlayed", false);
		int AIdelayBeforeThrowingCard = UnityEngine.Random.Range(3, 8);
		TurnManager.instance.StopTurn();
		TurnManager.instance.StartTurn(CurrentTurn.AI2, GlobalVariables.timeForEveryMove, GlobalVariables.timeForEveryMove);
		if (isMyturn) AIHandler.Instance.onTimeFinish(CurrentTurn.myTurn);
		isMyturn = false;
	}

	public Sprite GetSpriteForSuit(CardSuit suit)
	{
		switch (suit)
		{
			case CardSuit.None:
				return noneSprite;
			case CardSuit.Clubs:
				return clubsSprite;
			case CardSuit.Diamond:
				return diamondSprite;
			case CardSuit.Hearts:
				return heartsSprite;
			case CardSuit.Spades:
				return spadesSprite;
			case CardSuit.Sans:
				return sansSprite;
			default:
				// You might want to handle this case differently depending on your requirements
				Debug.LogWarning("Unhandled card suit: " + suit);
				return null;
		}
	}

	public Sprite GetTagImage(PlayerTags tag)
	{
		switch (tag)
		{
			case PlayerTags.NONE:
				return noneTagSprite;
			case PlayerTags.WITH:
				return withSprite;
			case PlayerTags.DASH:
				return dashSprite;
			case PlayerTags.PASS:
				return passSprite;
			case PlayerTags.CALL:
				return callSprite;
			case PlayerTags.DASH_CALL:
				return dashCallSprite;
			default:
				// You might want to handle this case differently depending on your requirements
				Debug.LogWarning("Unhandled tag" + tag);
				return null;
		}
	}

	public CurrentTurn GetTurnByPlayerRef(Player player)
	{
		if (player == players[0])
			return CurrentTurn.myTurn;
		else if (player == players[1])
			return CurrentTurn.AI2;
		else if (player == players[2])
			return CurrentTurn.AI3;
		else
			return CurrentTurn.AI4;
	}

	public void OnTrickWon(Transform winner, Transform PlayArea)
	{
		for (int i = 0; i < PlayArea.childCount; i++)
		{
			Transform card = PlayArea.GetChild(i);

			Tween tween = card.DOMove(winner.transform.position, 1f);
			tween.onStepComplete += () =>
			{
				tableCards.Remove(card.GetComponent<Card>());
				deck.Add(card.GetComponent<Card>());
				card.SetParent(cardsHolder);
				card.gameObject.SetActive(false);
			};
		}
	}

	public CardSuit GetRandomGreaterEnumValue(CardSuit currentValue)
	{
		// Get all enum values
		CardSuit[] values = (CardSuit[])System.Enum.GetValues(typeof(CardSuit));

		// Find the index of the current value
		int currentIndex = System.Array.IndexOf(values, currentValue);

		// Check if the current value is the last in the array
		if (currentIndex == values.Length - 1)
		{
			return currentValue; // Return the same value if it's the highest
		}

		// Randomly decide to return the current value or a greater value
		bool returnCurrent = UnityEngine.Random.Range(0, 2) == 0;

		if (returnCurrent)
		{
			return currentValue; // Return the current value
		}
		else
		{
			// Return a random value greater than the current one
			int randomIndex = UnityEngine.Random.Range(currentIndex + 1, values.Length);
			return values[randomIndex];
		}
	}


	#endregion

	#region FUNCTION FOR ONLINE

	private void SetUsersData()
	{
		for (int i = 0; i < GlobalVariables.playerList.Count; i++)
		{
			players[i].id = GlobalVariables.playerList[i]._id;
			if (GlobalVariables.playerList[i].userName.Length > 10)
			{
				string newName = string.Empty;
				for (int j = 0; j < 4; j++)
				{
					newName += GlobalVariables.playerList[i].userName[j];
				}
				players[i].playerNameText.text = newName + "...";
				players[i].playerName = GlobalVariables.playerList[i].userName;
			}
			else
			{
				players[i].playerNameText.text = GlobalVariables.playerList[i].userName;
				players[i].playerName = GlobalVariables.playerList[i].userName;
			}
			if (GlobalVariables.playerList[i].imageType == "avatar")
			{
				players[i].playerDpImage.sprite = HelperUtil.GameLibrary.GetSprite(GlobalVariables.playerList[i].avatarId);
			}
			else
			{
				players[i].playerDpImage.SetSprite(SessionManager.Instance.apiConfig.protocol + SessionManager.Instance.apiConfig.baseURL + "/" + GlobalVariables.playerList[i].image);
			}
		}
	}

	public void PlayMyCard(Card card)
	{
		//myCardsHolder.GetComponent<HorizontalLayoutGroup>().enabled = false;
		int AIdelayBeforeThrowingCard = UnityEngine.Random.Range(3, 8);
		Tween myTween = card.transform.DOMove(myCardPosition.position, 0.5f);
		myTween.onStepComplete += () =>
		{
			card.transform.SetParent(table);
			myCardsForOnline.Remove(card);
			tableCards.Add(card);
			var dict = TrickManager.Instance.GetCardsPlayedByPlayers();
			dict.Add(card.cardName, players[0]);
			//myCardsHolder.GetComponent<HorizontalLayoutGroup>().enabled = true;
		};

		card.transform.DOScale(0.4f, 0.5f);

		JSONObject data = new JSONObject();
		data.AddField("card", card.cardName.ToString());
		data.AddField("matchId", GameInfo.matchID.ToString());

		TurnManager.instance.StopTurn();

		SocketController.instance.Emit(SocketSystem.cardPlayed_SE, data);
	}

	public void PlayMyCardAutomatically(Card card)
	{
		//myCardsHolder.GetComponent<HorizontalLayoutGroup>().enabled = false;
		AudioManager.instance.GameSoundAudioSource("CardPlayed", false);
		Tween myTween = card.transform.DOMove(myCardPosition.position, 0.5f);
		myTween.onStepComplete += () =>
		{
			card.transform.SetParent(table);
			myCardsForOnline.Remove(card);
			tableCards.Add(card);
			var dict = TrickManager.Instance.GetCardsPlayedByPlayers();
			dict.Add(card.cardName, players[0]);

			//myCardsHolder.GetComponent<HorizontalLayoutGroup>().enabled = true;
		};

		card.transform.DOScale(0.4f, 0.5f);

		JSONObject data = new JSONObject();
		data.AddField("card", card.cardName.ToString());
		data.AddField("matchId", GameInfo.matchID.ToString());

		TurnManager.instance.StopTurn();
	}

	public void PlayOthersCard(string turn, Card card)
	{
		AudioManager.instance.GameSoundAudioSource("CardPlayed", false);
		if (turn == "player1")
		{
			card.transform.SetParent(player1);
			card.transform.position = player1.transform.position;
			card.transform.localScale = new Vector3(0.4f, 0.4f, 0.4f);

			card.transform.DOMove(player1CardPosition.position, 1f);
			card.gameObject.SetActive(true);
			tableCards.Add(card);
		}
		else if (turn == "player2")
		{
			card.transform.SetParent(player2);
			card.transform.position = player2.transform.position;
			card.transform.localScale = new Vector3(0.4f, 0.4f, 0.4f);

			card.transform.DOMove(player2CardPosition.position, 1f);
			card.gameObject.SetActive(true);
			tableCards.Add(card);
		}
		else if (turn == "player3")
		{
			card.transform.SetParent(player3);
			card.transform.position = player3.transform.position;
			card.transform.localScale = new Vector3(0.4f, 0.4f, 0.4f);

			card.transform.DOMove(player3CardPosition.position, 1f);
			card.gameObject.SetActive(true);
			tableCards.Add(card);
		}
	}

	public void OnTrickWonOnline(Player player, int currentScore, int estimatedScore)
	{
		player.SetScoreUI();

		if (player == players[0])
		{
			for (int i = 0; i < tableCards.Count; i++)
			{
				Transform card = tableCards[i].transform;

				Tween tween = card.DOMove(humanPlayer.transform.position, 1f);
				tween.onStepComplete += () =>
				{
					tableCards.Remove(card.GetComponent<Card>());
					deck.Add(card.GetComponent<Card>());
					card.SetParent(cardsHolder);
					card.gameObject.SetActive(false);
				};
			}
		}
		else if (player == players[1])
		{
			for (int i = 0; i < tableCards.Count; i++)
			{
				Transform card = tableCards[i].transform;

				Tween tween = card.DOMove(player1.transform.position, 1f);
				tween.onStepComplete += () =>
				{
					tableCards.Remove(card.GetComponent<Card>());
					deck.Add(card.GetComponent<Card>());
					card.SetParent(cardsHolder);
					card.gameObject.SetActive(false);
				};
			}

		}
		else if (player == players[2])
		{
			for (int i = 0; i < tableCards.Count; i++)
			{
				Transform card = tableCards[i].transform;

				Tween tween = card.DOMove(player2.transform.position, 1f);
				tween.onStepComplete += () =>
				{
					tableCards.Remove(card.GetComponent<Card>());
					deck.Add(card.GetComponent<Card>());
					card.SetParent(cardsHolder);
					card.gameObject.SetActive(false);
				};
			}
		}
		else if (player == players[3])
		{
			for (int i = 0; i < tableCards.Count; i++)
			{
				Transform card = tableCards[i].transform;

				Tween tween = card.DOMove(player3.transform.position, 1f);
				tween.onStepComplete += () =>
				{
					tableCards.Remove(card.GetComponent<Card>());
					deck.Add(card.GetComponent<Card>());
					card.SetParent(cardsHolder);
					card.gameObject.SetActive(false);
				};
			}
		}

	}

	public void OnGameOver()
	{
		// Set the initial state for the popup (e.g., scale down or transparent)
		winPopUp.transform.localScale = Vector3.zero;
		winPopUp.GetComponent<CanvasGroup>().alpha = 0f;

		// Activate the popup and animate it
		winPopUp.SetActive(true);

		// Animate the popup's scale and fade-in effect
		winPopUp.transform.DOScale(Vector3.one, 0.5f).SetEase(Ease.OutBack);
		winPopUp.GetComponent<CanvasGroup>().DOFade(1f, 0.8f);

		if (ResultList[0].playerName == PlayerState.userName)
		{
			AudioManager.instance.GameSoundAudioSource("GameOver", false);
		}
		else
		{
			AudioManager.instance.GameSoundAudioSource("GameLoose", false);
		}

		for (int i = 0; i < ResultList.Count; i++)
		{
			winners[i].playerName.text = ResultList[i].playerName;
			winners[i].Xp.text = "(" + ResultList[i].Xp.ToString() + "XP)";
			int LocaleID = PlayerPrefs.GetInt("LocaleID");
			if (LocaleID == 0)
			{
				winners[i].points.text = "Score: " + ResultList[i].totalGameScore.ToString();
			}
			else
			{
				winners[i].points.text = "نتيجة: " + ResultList[i].totalGameScore.ToString();
			}
		}
	}

	public void ShowChat(string playerId, string message)
	{
		Debug.Log("playerId" + playerId + "message" + message);
		if (playerId == players[0].id)
		{
			players[0].chat.gameObject.SetActive(true);
			players[0].chat.GetComponentInChildren<Text>().text = message;

			// Animate the text appearance (you can customize this animation)
			players[0].chat.transform.DOScale(Vector3.one, 0.5f).SetEase(Ease.OutBounce); // Example scaling animation

			// Clear the text after 5 seconds
			DOVirtual.DelayedCall(5f, () =>
			{
				players[0].chat.GetComponentInChildren<Text>().text = string.Empty;
				players[0].chat.SetActive(false);
			});
		}
		else if (playerId == players[1].id)
		{
			players[1].chat.gameObject.SetActive(true);
			players[1].chat.GetComponentInChildren<Text>().text = message;

			// Animate the text appearance (you can customize this animation)
			players[1].chat.transform.DOScale(Vector3.one, 0.5f).SetEase(Ease.OutBounce); // Example scaling animation

			// Clear the text after 5 seconds
			DOVirtual.DelayedCall(5f, () =>
			{
				players[1].chat.GetComponentInChildren<Text>().text = string.Empty;
				players[1].chat.SetActive(false);
			});
		}
		else if (playerId == players[2].id)
		{
			players[2].chat.gameObject.SetActive(true);
			players[2].chat.GetComponentInChildren<Text>().text = message;

			// Animate the text appearance (you can customize this animation)
			players[2].chat.transform.DOScale(Vector3.one, 0.5f).SetEase(Ease.OutBounce); // Example scaling animation

			// Clear the text after 5 seconds
			DOVirtual.DelayedCall(5f, () =>
			{
				players[2].chat.GetComponentInChildren<Text>().text = string.Empty;
				players[2].chat.SetActive(false);
			});
		}
		else
		{
			players[3].chat.gameObject.SetActive(true);
			players[3].chat.GetComponentInChildren<Text>().text = message;

			// Animate the text appearance (you can customize this animation)
			players[3].chat.transform.DOScale(Vector3.one, 0.5f).SetEase(Ease.OutBounce); // Example scaling animation

			// Clear the text after 5 seconds
			DOVirtual.DelayedCall(5f, () =>
			{
				players[3].chat.GetComponentInChildren<Text>().text = string.Empty;
				players[3].chat.SetActive(false);
			});
		}
	}

	public void PlayAudio(string receiverId, string senderId, string audioClipPath)
	{
		// Find the receiver and sender players
		var receiver = players.Find((player) => player.id == receiverId);
		var sender = players.Find((player) => player.id == senderId);

		foreach (var item in players)
		{
			item.sound.gameObject.SetActive(false);
		}

		// Ensure both receiver and sender exist
		if (receiver != null && sender != null)
		{
			// Set up the receiver's sound UI and audio
			receiver.sound.gameObject.SetActive(true);
			receiver.sound.transform.GetChild(0).GetComponent<Image>().sprite = ReceiverAndSend[0];

			// Set up the sender's sound UI and audio
			sender.sound.gameObject.SetActive(true);
			sender.sound.transform.GetChild(0).GetComponent<Image>().sprite = ReceiverAndSend[1];
		}

		// Trigger the event with the audioClip information
		OnGetAudio?.Invoke(audioClipPath);
	}

	public void SendGift(string revieverId, string senderId, string giftId)
	{
		Debug.Log("B1:::::");

		var receiver = players.Find((player) => player.id == revieverId);
		Debug.Log("receiver:::::" + receiver.playerName);

		var sender = players.Find((player) => player.id == senderId);
		Debug.Log("sender:::::" + sender.playerName);

		var gift = giftItems.Find((gift) => gift.giftId == giftId);
		Debug.Log("gift:::::" + gift.giftId);

		SessionManager.Instance.GetUserProfile(null);
		sender.Gift.gameObject.SetActive(true);
		sender.Gift.sprite = gift.giftImage;


		Debug.Log("Gift:::::" + giftId);

		AnimateImage(sender.transform, receiver.transform, sender.Gift.transform);


		Debug.Log("B3:::::");


	}

	void AnimateImage(Transform sender, Transform receiver, Transform gift)
	{
		gift.gameObject.SetActive(true);
		// Reset the image to the sender's position
		gift.transform.position = sender.position;

		// Sequence for attractive animation
		Sequence animationSequence = DOTween.Sequence();

		// 1. Start with a bounce effect (pop effect)
		animationSequence.Append(gift.DOScale(Vector3.one * 1.5f, 0.3f).SetEase(Ease.OutBack)); // Scale up quickly

		// 2. Move the image to the receiver's position with an arc
		animationSequence.Append(gift.DOMove(receiver.position, 1f)
			.SetEase(Ease.InOutQuad) // Smooth ease in and out
			.SetRelative(false)); // Moves to receiver position directly

		// 3. Add a rotation for some extra flair
		animationSequence.Join(gift.DORotate(new Vector3(0, 0, 360), 1f, RotateMode.FastBeyond360).SetEase(Ease.OutCirc)); // Rotate during movement

		// 4. Scale down when reaching the receiver
		animationSequence.Append(gift.DOScale(Vector3.one * 0.8f, 0.2f).SetEase(Ease.InCirc)); // Scale down slightly for a "settling" effect

		// 5. Complete the animation by restoring the normal size
		animationSequence.Append(gift.DOScale(Vector3.one, 0.2f).SetEase(Ease.OutBounce));

		animationSequence.OnComplete(() =>
		{
			//gift.gameObject.SetActive(false);
			//DelayedGiftTransform = gift;
			//Invoke("CustomGiftLifeElongater", 3f);
			HelperUtil.CallAfterDelay(() => gift.gameObject.SetActive(false), 3f);
		});


	}
	// Below Given function is used for Delaying the gift dissapearence for after 5 seconds
	public void CustomGiftLifeElongater()
	{
		Debug.Log("ABC giving five seconds delay before the gift is gone");
		DelayedGiftTransform.gameObject.SetActive(false);
	}


	#endregion

	#region FUCTIONS FOR BOTH ONLINE AND OFFLINE
	public void QuitGame()
	{
		if (GameInfo.gameMode == GameMode.offline)
		{
			StopAllCoroutines();
			Debug.Log("jkl Step 1/6 completed");
			TimerUtility.StopTimer("DashCallPopUpTimer");
			Debug.Log("jkl Step 2/6 completed");
			TimerUtility.StopTimer("BidPopUp");
			Debug.Log("jkl Step 3/6 completed");
			TurnManager.instance.StopTurn();
			Debug.Log("jkl Step 4/6 completed");
			TurnManager.instance.StopAllCoroutines();
			Debug.Log("jkl Step 5/6 completed");

			DOTween.KillAll();
			Debug.Log("jkl Step 6/6 completed. Successfully quit the game");
		}
		else if (GameInfo.gameMode == GameMode.online)
		{


			TimerUtility.StopTimer("BidPopUp");
			SocketController.instance.Emit(SocketSystem.SelfExit_SE);
			Debug.Log("Exit from match");

		}

		SceneManager.LoadScene("UI_Scene");
	}

	/// <summary>
	/// This function is used to get the suit Enum, when the backend sends the suit in response (as a string)
	/// </summary>
	/// <param name="suitString"></param>
	public CardSuit GetSuitByString(string suitString)
	{
		switch (suitString)
		{
			case "sans":
				return CardSuit.Sans;
			case "spades":
				return CardSuit.Spades;
			case "hearts":
				return CardSuit.Hearts;
			case "diamond":
				return CardSuit.Diamond;
			case "clubs":
				return CardSuit.Clubs;
		}
		return CardSuit.None;
	}

	#endregion

	#region USER OPTION PANEL
	public void OpenUserOptionPanel(GameObject userMenu)
	{
		CloseInfo();

		userOptionsBG.SetActive(true);

		foreach (GameObject user in userOptionImages)
		{
			if (user == userMenu)
			{
				user.SetActive(true);
			}
			else
			{
				user.SetActive(false);
			}
		}
	}

	public void CloseUserOptionPanel()
	{
		userOptionsBG.SetActive(false);
		foreach (GameObject user in userOptionImages)
		{
			user.SetActive(false);
		}

		foreach (GameObject infos in playerInfo)
		{
			infos.SetActive(false);
		}
	}

	#endregion

	#region USER INFO

	public void CloseInfo()
	{
		foreach (GameObject info in playerInfo)
			info.SetActive(false);
	}

	public void OpenInfo(GameObject obj)
	{
		foreach (GameObject go in playerInfo)
		{
			if (obj.name == go.name)
			{
				go.SetActive(!go.activeInHierarchy);
			}
			else
			{
				go.SetActive(false);
			}
		}

		tableInformation.SetActive(false);

	}

	public void OnWinGame()
	{
		AudioManager.instance.GameSoundAudioSource("GameOver", false);
		// Set the initial state for the popup (e.g., scale down or transparent)
		winPopUp.transform.localScale = Vector3.zero;
		winPopUp.GetComponent<CanvasGroup>().alpha = 0f;

		// Activate the popup and animate it
		winPopUp.SetActive(true);
		int LocaleID = PlayerPrefs.GetInt("LocaleID");
		if (LocaleID == 0)
		{
			WinCount.text = "400 Coins";
		}
		else
		{
			WinCount.text = "400 عملات معدنية";
		}

		// Animate the popup's scale and fade-in effect
		winPopUp.transform.DOScale(Vector3.one, 0.5f).SetEase(Ease.OutBack);
		winPopUp.GetComponent<CanvasGroup>().DOFade(1f, 0.8f);

		List<Player> WiningPlayer = new List<Player>(players);
		WiningPlayer.Sort((player1, player2) =>
		{
			return player2.totalGameScore.CompareTo(player1.totalGameScore);
		});

		for (int i = 0; i < WiningPlayer.Count; i++)
		{
			winners[i].playerName.text = WiningPlayer[i].playerName;
			winners[i].Xp.text = "(" + WiningPlayer[i].Xp.ToString() + "XP)";
			if (LocaleID == 0)
			{
				winners[i].points.text = "Score: " + WiningPlayer[i].totalGameScore.ToString();
			}
			else
			{
				winners[i].points.text = "نتيجة: " + WiningPlayer[i].totalGameScore.ToString();
			}
		}
	}

	public void RoundResult(bool allPlayerLoose)
	{
		TrickManager.Instance.GetRoundWinner(allPlayerLoose);
	}

	public void ShowPlayersPoints(bool allPlayerLoose)
	{
		AudioManager.instance.GameSoundAudioSource("GameOver", false);
		if (!allPlayerLoose)
		{
			int king = -1000;
			int kouz = 1000;

			for (int i = 0; i < players.Count; i++)
			{
				if (king < players[i].currentRoundScore)
				{
					king = players[i].currentRoundScore;
				}

				if (kouz > players[i].currentRoundScore)
				{
					kouz = players[i].currentRoundScore;
				}
			}

			foreach (Player player in players)
			{
				if (player.currentRoundScore == king)
				{
					player.point.color = new Color(255, 215, 0, 255);
					player.playerBg.sprite = HelperUtil.GameLibrary.GetSprite("playerbgGolden");
					Debug.Log("<color=cyan>KING was found in offline game</color>");
				}
				else if (player.currentRoundScore == kouz)
				{
					player.point.color = Color.red;
					player.playerBg.sprite = HelperUtil.GameLibrary.GetSprite("playerbgRed");
					Debug.Log("<color=cyan>KOUZ was found in offline game</color>");
				}
				else
				{
					player.point.color = Color.white;
					player.playerBg.sprite = HelperUtil.GameLibrary.GetSprite("playerbgDefault");
					Debug.Log("<color=cyan>NORMIE was found in offline game</color>");

				}
				player.point.gameObject.SetActive(true);
				player.totalGameScore += player.currentRoundScore;
				player.point.text = player.currentRoundScore.ToString();
				player.SetPlayerScoreText();

				Transform defaultPos = player.point.transform;

				Tween tween = player.point.transform.DOMove(new Vector3(player.point.transform.position.x, player.point.transform.position.y + 30, player.point.transform.position.z), 1f);
				tween.onStepComplete += () =>
				{
					player.point.transform.DOMove(new Vector3(player.point.transform.position.x, player.point.transform.position.y - 30, player.point.transform.position.z), 1f).onComplete += () =>
					{
						Debug.Log(player.name + " = " + player.currentRoundScore);
						player.point.gameObject.SetActive(false);
					};
				};
			}
		}
		else
		{
			NotifyText.text = "Saayda";
			AudioManager.instance.GameSoundAudioSource("Saayda", false);
			/*for (int i = 0; i < players.Count; i++)
            {
				int j = i;
				thisRoundScores[j] = players[i].currentRoundScore;
            }
			int RelativeMaxScore = thisRoundScores.Max();
			int RelativeMinScore = thisRoundScores.Min();
			for(int i=0;i<players.Count;i++)
			{
				if (players[i].currentRoundScore==RelativeMaxScore)
				{
					players[i].point.color = new Color(255, 215, 0, 255);
                    players[i].playerBg.sprite = HelperUtil.GameLibrary.GetSprite("playerbgGolden");
                    Debug.Log("<color=cyan>KING was found in offline game in case of Sayyda</color>");
                }
				else if (players[i].currentRoundScore==RelativeMinScore)
				{
                    players[i].point.color = Color.red;
                    players[i].playerBg.sprite = HelperUtil.GameLibrary.GetSprite("playerbgRed");
                    Debug.Log("<color=cyan>KOUZ was found in offline game in case of Sayyda</color>");
                }
				else
				{
                    players[i].point.color = Color.white;
                    players[i].playerBg.sprite = HelperUtil.GameLibrary.GetSprite("playerbgDefault");
                    Debug.Log("<color=cyan>NORMIE was found in offline game in case of Sayyda</color>");
                }
			}*/
			HelperUtil.CallAfterDelay(() =>
			{
				NotifyText.text = "";
			}, 3f);
		}
	}


	/// <summary>
	/// This function shows the scores after every round in online game mode
	/// </summary>
	/// <param name="allPlayersLose"></param>
	public void ShowPlayersPointsOnline()
	{
		AudioManager.instance.GameSoundAudioSource("GameOver", false);
		Debug.Log("SHOWING POINTS ONLINE!!!");

		int king = -1000;
		int kouz = 1000;

		for (int i = 0; i < players.Count; i++)
		{
			if (king < players[i].currentRoundScore)
			{
				king = players[i].currentRoundScore;
			}

			if (kouz > players[i].currentRoundScore)
			{
				kouz = players[i].currentRoundScore;
			}
		}

		foreach (var scoreAndPlayer in players)
		{
			if (scoreAndPlayer.currentRoundScore == king)
			{
				scoreAndPlayer.point.color = new Color(255, 215, 0, 255);
				scoreAndPlayer.playerBg.sprite = HelperUtil.GameLibrary.GetSprite("playerbgGolden");
			}
			else if (scoreAndPlayer.currentRoundScore == kouz)
			{
				scoreAndPlayer.point.color = Color.red;
				scoreAndPlayer.playerBg.sprite = HelperUtil.GameLibrary.GetSprite("playerbgRed");
			}
			else
			{
				scoreAndPlayer.point.color = Color.white;
				scoreAndPlayer.playerBg.sprite = HelperUtil.GameLibrary.GetSprite("playerbgDefault");

			}
			scoreAndPlayer.point.gameObject.SetActive(true);
			scoreAndPlayer.totalGameScore += scoreAndPlayer.currentRoundScore;
			scoreAndPlayer.point.text = scoreAndPlayer.currentRoundScore.ToString();
			scoreAndPlayer.SetPlayerScoreText();

			Transform defaultPos = scoreAndPlayer.point.transform;

			Tween tween = scoreAndPlayer.point.transform.DOMove(new Vector3(scoreAndPlayer.point.transform.position.x, scoreAndPlayer.point.transform.position.y + 30, scoreAndPlayer.point.transform.position.z), 1f);
			tween.onStepComplete += () =>
			{
				scoreAndPlayer.point.transform.DOMove(new Vector3(scoreAndPlayer.point.transform.position.x, scoreAndPlayer.point.transform.position.y - 30, scoreAndPlayer.point.transform.position.z), 1f).onComplete += () =>
				{
					Debug.Log(scoreAndPlayer.name + " = " + scoreAndPlayer.currentRoundScore);
					scoreAndPlayer.point.gameObject.SetActive(false);
				};
			};
		}
	}
	#endregion

	#region GameSettings
	public void ButtonClickSound()
	{
		AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick);
	}

	#endregion
}


public enum CurrentTurn
{
	none,
	myTurn,
	AI2,
	AI3,
	AI4
}

[System.Serializable]
public class CardSuitImagesDictionary
{
	public Sprite cardSuitImage;
	public CardSuit suit;
}

[System.Serializable]
public class ElementOfWinningPopUp
{
	public Text playerName;
	public Text Xp;
	public Text points;
	public Text title;
}

[Serializable]
public class ScoreHistory
{
	public int RoundNumber;
	public CardSuit cardSuit;
	public int DifferenceOfTricks;
	public bool isDoubleScore;
	public bool isQuadScore;
	public bool isAllPlayerLose;
	public List<PlayerRoundData> playerData = new List<PlayerRoundData>();
}

[Serializable]
public class PlayerRoundData
{
	public int score;
	public int estimatedTrickCount;
	public CardSuit cardSuit;
	public bool isWith;
	public bool isRisk;
	public bool isDoubleRisk;
}

[Serializable]
public class GiftItems
{
	public string giftId;
	public Sprite giftImage;
}


[Serializable]
public class ActionItems
{
	public string actionId;
	public Sprite actionImage;
}

[Serializable]
public class BgImage
{
	public string tableType;
	public Sprite tableTypeImage;
	public Sprite tableImage;
}



