using System;
using System.Collections.Generic;
using UnityEngine;


public class TrickManager : MonoBehaviour
{
    #region INSTANCE
    private static TrickManager _instance;
    public static TrickManager Instance
    {
        get
        {
            if (_instance == null)
            {
                var obj = new GameObject(typeof(TrickManager).Name);
                _instance = obj.AddComponent<TrickManager>();
            }
            return _instance;
        }
    }

    void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        _instance = this;
    }
    #endregion

    #region Variables

    [Header("Play Area and Trick Calculation")]
    [SerializeField] private Transform _playArea;
    private Dictionary<string, Player> _cardsPlayedBy = new Dictionary<string, Player>();
    public PlayerTags playerTags;
    public int scoreMultiplier = 1;

    #endregion

    #region Events

    public static event Action OnPlayAreaFull;      //this event will be invoked when the playarea is filled (with 4 cards), i.e it's time to calculate the trick
    public static event Action OnGameFinished;
    public static event Action OnRoundOver;

    #endregion

    #region Functions

    public Dictionary<string, Player> GetCardsPlayedByPlayers() => _cardsPlayedBy;

    public Transform GetPlayArea() => _playArea;

    public void CheckPlayArea()
    {
        OnPlayAreaFull?.Invoke();
    }

    public void CalculateTrick()
    {
        UnityEngine.Debug.Log("Calculating Trick !");

        //first card (for current suit)
        Card firstCard = GameManager.Instance.tableCards[0];
        Transform playArea = GetPlayArea();
        Card[] children = playArea.GetComponentsInChildren<Card>();
        CardSuit trumpSuit = GameManager.Instance.GetTrumpSuit();

        //Find the highest value card
        int max = -1;
        Card maxCard;
        Player maxPlayer = null;
        foreach (Card card in children)
        {
            int cardPower = card.GetCardPower();

            if (card.suit == firstCard.suit)
            {
                cardPower *= 500;
            }
            if (card.suit == trumpSuit)
            {
                cardPower *= 10000;
            }
            if (max <= cardPower)
            {
                max = cardPower;
                maxCard = card;
                maxPlayer = _cardsPlayedBy[maxCard.cardName];
            }
        }

        //After this, we have the highest value card and the player who has thrown it, we can now increase the score or trickcount
        maxPlayer.currentTrickCount++;
        maxPlayer.SetScoreUI();

        //Dotweening the cards to the winner
        TrickWon(maxPlayer.transform, _playArea);

        GameManager.Instance.tableCards.Clear();

        _cardsPlayedBy.Clear();

        TurnManager.instance.StopTurn();

        if (AIHandler.Instance.player1Cards.Count == 0 && AIHandler.Instance.player2Cards.Count == 0 && AIHandler.Instance.player3Cards.Count == 0 && GameManager.Instance.myCardsForOffline.Count == 0)
        {
            GameManager.Instance.NumberOfRounds--;

            HelperUtil.CallAfterDelay(() =>
            {
                OnRoundOver?.Invoke();
            }, 3f);
        }
        else
        {
            TurnManager.instance.StartTurn(GameManager.Instance.GetTurnByPlayerRef(maxPlayer), GlobalVariables.timeForEveryMove, GlobalVariables.timeForEveryMove, GameManager.Instance.PlayRandomCard);
            if (maxPlayer != null && maxPlayer != GameManager.Instance.GetPlayerList()[0])
            {
                int AIdelayBeforeThrowingCard = UnityEngine.Random.Range(2, 5);
                HelperUtil.CallAfterDelay(() => AIHandler.Instance.onPlayAICard(GameManager.Instance.GetTurnByPlayerRef(maxPlayer)), AIdelayBeforeThrowingCard);
                StartCoroutine(GameManager.Instance.NextPlayerTurn(GameManager.Instance.GetTurnByPlayerRef(maxPlayer), AIdelayBeforeThrowingCard));

            }
            else
            {
                HelperUtil.CallAfterDelay(() => GameManager.Instance.isMyturn = true, 1f);
            }
        }


    }

    private void TrickWon(Transform winner, Transform playArea)
    {
        GameManager.Instance.OnTrickWon(winner, playArea);
    }

	public void GetRoundWinner(bool AllPlayerLose)
	{
		Debug.Log("AI_1" + GameManager.Instance.GetTrumpSuit());
		CountPointsOrTags(true);

		int winnerCount = 0;
		int loserCount = 0;
		for (int i = 0; i < GameManager.Instance.players.Count; i++)
		{
			if (GameManager.Instance.players[i].resultTags == ResultTags.Winner) winnerCount++;
			else loserCount++;

			GameManager.Instance.players[i].currentRoundScore = 0;
		}

		if (winnerCount == 0 && loserCount == 4)
		{
			Debug.Log("Saayda round");
			AllPlayerLose = true;
			scoreMultiplier++;

			GameManager.Instance.isAllPlayerLoose = true;
		}
		else if (winnerCount == 3)
		{
			GameManager.Instance.isAllPlayerLoose = false;
		}
		else if (winnerCount == 1)
		{
			GameManager.Instance.isAllPlayerLoose = false;
		}
		else
		{
			GameManager.Instance.isAllPlayerLoose = false;
		}

		foreach (Player player in GameManager.Instance.players)
		{
			if (winnerCount == 3 && player.resultTags == ResultTags.Loser)
			{
				player.currentRoundScore -= 10;
			}
			else if (winnerCount == 1 && player.resultTags == ResultTags.Winner)
			{
				player.currentRoundScore += 10;
			}
		}

		BidManager.instance.AddColorRoundTrumpSuitInList(GameManager.Instance.GetTrumpSuit());

		CountPointsOrTags(false);
		ScoreMultiplierForRestartRound();
		ScoreMultiplierForExtraRounds();

		if (winnerCount != 0 && loserCount != 4)
		{
			GameManager.Instance.isExtendedRound = false;
		}
		else
		{
			if (GameManager.Instance.RoundNumber == GlobalVariables.numberOfRounds + BidManager.instance.cardSuitSelectedInColorRound.Count)
			{
				if (GameManager.Instance.isExtended)
				{
					GameManager.Instance.extendedRound++;
				}
				else
				{
					GameManager.Instance.isExtended = true;
				}

				GameManager.Instance.isExtendedRound = true;
				BidManager.instance.IsColorRound = false;
			}
		}

		GameManager.Instance.ShowPlayersPoints(GameManager.Instance.isAllPlayerLoose);
		SaveWholeRoundData();
	}

	private void SaveWholeRoundData()
	{
		ScoreHistory scoreHistory = new ScoreHistory();
		scoreHistory.RoundNumber = GameManager.Instance.RoundNumber + GameManager.Instance.extendedRound;
        scoreHistory.cardSuit = GameManager.Instance.GetTrumpSuit();
		//scoreHistory.playerData = new List<int>();
		PlayerRoundData playerRoundData = new PlayerRoundData();
		if (!GameManager.Instance.isAllPlayerLoose)
		{
			for (int i = 0; i < GameManager.Instance.players.Count; i++)
			{
				playerRoundData = new();
				playerRoundData.score = GameManager.Instance.players[i].currentRoundScore;

				if (GameManager.Instance.players[i].isDashCall)
				{
					playerRoundData.estimatedTrickCount = -1;
				}
				else
				{
					playerRoundData.estimatedTrickCount = GameManager.Instance.players[i].estimatedTrickCount;
				}

				if (GameManager.Instance.players[i].playerTag == PlayerTags.CALL)
				{
					playerRoundData.cardSuit = GameManager.Instance.GetTrumpSuit();
					playerRoundData.isWith = false;
				}
				else if (GameManager.Instance.players[i].playerTag == PlayerTags.WITH)
				{
					playerRoundData.isWith = true;
				}
				else
				{
					playerRoundData.isWith = false;
				}



				if (GameManager.Instance.players[i].isRisk)
				{
					playerRoundData.isRisk = true;
					playerRoundData.isDoubleRisk = false;
				}
				else if (GameManager.Instance.players[i].isDoubleRisk)
				{
					playerRoundData.isRisk = false;
					playerRoundData.isDoubleRisk = true;
				}
				else
				{
					playerRoundData.isRisk = false;
					playerRoundData.isDoubleRisk = false; ;
				}

				scoreHistory.playerData.Add(playerRoundData);
			}
			scoreHistory.isAllPlayerLose = false;

			if (scoreMultiplier == 2)
			{
				scoreHistory.isDoubleScore = true;
			}
			else if (scoreMultiplier > 2)
			{
				scoreHistory.isQuadScore = true;
			}
			else
			{
				scoreHistory.isQuadScore = false;
				scoreHistory.isDoubleScore = false;
			}
			scoreMultiplier = 1;
		}
		else
		{
			for (int i = 0; i < GameManager.Instance.players.Count; i++)
			{
				playerRoundData = new();
				playerRoundData.score = GameManager.Instance.players[i].currentRoundScore;

				if (GameManager.Instance.players[i].isDashCall)
				{
					playerRoundData.estimatedTrickCount = -1;
				}
				else
				{
					playerRoundData.estimatedTrickCount = GameManager.Instance.players[i].estimatedTrickCount;
				}

				if (GameManager.Instance.players[i].playerTag == PlayerTags.CALL)
				{
					playerRoundData.cardSuit = GameManager.Instance.GetTrumpSuit();
					playerRoundData.isWith = false;
				}
				else if (GameManager.Instance.players[i].playerTag == PlayerTags.WITH)
				{
					playerRoundData.isWith = true;
				}
				else
				{
					playerRoundData.isWith = false;
				}



				if (GameManager.Instance.players[i].isRisk)
				{
					playerRoundData.isRisk = true;
					playerRoundData.isDoubleRisk = false;
				}
				else if (GameManager.Instance.players[i].isDoubleRisk)
				{
					playerRoundData.isRisk = false;
					playerRoundData.isDoubleRisk = true;
				}
				else
				{
					playerRoundData.isRisk = false;
					playerRoundData.isDoubleRisk = false; ;
				}

				scoreHistory.playerData.Add(playerRoundData);
			}

			scoreHistory.isAllPlayerLose = true;
			scoreHistory.isQuadScore = false;
			scoreHistory.isDoubleScore = false;
		}

		scoreHistory.DifferenceOfTricks = int.Parse(GameManager.Instance.DifferenceText.text);

		GameManager.Instance.scoreHistory.Add(scoreHistory);
	}

	private static void CountPointsOrTags(bool isTag)
    {
        foreach (Player player in GameManager.Instance.players)
        {
            if (player.playerTag == PlayerTags.DASH_CALL)
            {
                if (player.currentTrickCount != player.estimatedTrickCount)
                {
                    if (isTag)
                    {
                        player.resultTags = ResultTags.Loser;
                    }
                    else
                    {
                        int sum = Mathf.Abs(player.currentTrickCount - player.estimatedTrickCount) + 20;
                        player.currentRoundScore -= sum;
                        if (player.isRisk) player.currentRoundScore -= 10;
                        else if (player.isDoubleRisk) player.currentRoundScore -= 20;

                        player.currentRoundScore -= CheckForMegaCall(player, false);
                    }
                }
                else
                {
                    if (isTag)
                    {
                        player.resultTags = ResultTags.Winner;
                    }
                    else
                    {
                        player.currentRoundScore += 33;
                        if (player.isRisk) player.currentRoundScore += 10;
                        else if (player.isDoubleRisk) player.currentRoundScore += 20;

                        player.currentRoundScore += CheckForMegaCall(player, true);
                    }
                }
            }
            else if (player.playerTag == PlayerTags.DASH)
            {
                if (player.currentTrickCount != player.estimatedTrickCount)
                {
                    if (isTag)
                    {
                        player.resultTags = ResultTags.Loser;
                    }
                    else
                    {
                        int sum = Mathf.Abs(player.currentTrickCount - player.estimatedTrickCount) + 10;
                        player.currentRoundScore -= sum;
                        if (player.isRisk) player.currentRoundScore -= 10;
                        else if (player.isDoubleRisk) player.currentRoundScore -= 20;

                        player.currentRoundScore -= CheckForMegaCall(player, false);
                    }
                }
                else
                {
                    if (isTag)
                    {
                        player.resultTags = ResultTags.Winner;
                    }
                    else
                    {
                        player.currentRoundScore += 23;
                        if (player.isRisk) player.currentRoundScore += 10;
                        else if (player.isDoubleRisk) player.currentRoundScore += 20;

                        player.currentRoundScore += CheckForMegaCall(player, true);
                    }
                }
            }
            else if (player.playerTag == PlayerTags.WITH || player.playerTag == PlayerTags.CALL)
            {
                if (player.currentTrickCount != player.estimatedTrickCount)
                {
                    if (isTag)
                    {
                        player.resultTags = ResultTags.Loser;
                    }
                    else
                    {
                        int sum = Mathf.Abs(player.currentTrickCount - player.estimatedTrickCount) + 10;
                        player.currentRoundScore -= sum;
                        if (player.isRisk) player.currentRoundScore -= 10;
                        else if (player.isDoubleRisk) player.currentRoundScore -= 20;

                        player.currentRoundScore -= CheckForMegaCall(player, false);
                    }
                }
                else
                {
                    if (isTag) player.resultTags = ResultTags.Winner;
                    else
                    {
                        int sum = player.estimatedTrickCount + 20;
                        player.currentRoundScore += sum;
                        if (player.isRisk) player.currentRoundScore += 10;
                        else if (player.isDoubleRisk) player.currentRoundScore += 20;

                        player.currentRoundScore += CheckForMegaCall(player, true);
                    }
                }
            }
            else
            {
                if (player.estimatedTrickCount != player.currentTrickCount)
                {
                    if (isTag) player.resultTags = ResultTags.Loser;
                    else
                    {
                        int sum = Mathf.Abs(player.currentTrickCount - player.estimatedTrickCount);
                        player.currentRoundScore -= sum;
                        if (player.isRisk) player.currentRoundScore -= 10;
                        else if (player.isDoubleRisk) player.currentRoundScore -= 20;

                        player.currentRoundScore -= CheckForMegaCall(player, false);
                    }
                }
                else
                {
                    if (isTag) player.resultTags = ResultTags.Winner;
                    else
                    {
                        int sum = player.estimatedTrickCount + 10;
                        player.currentRoundScore += sum;
                        if (player.isRisk) player.currentRoundScore += 10;
                        else if (player.isDoubleRisk) player.currentRoundScore += 20;

                        player.currentRoundScore += CheckForMegaCall(player, true);
                    }
                }
            }
        }
    }

    private static int CheckForMegaCall(Player player, bool isWinner)
    {
        if (!isWinner)
        {
            switch (player.estimatedTrickCount)
            {
                case 8:
                    return 30;
                case 9:
                    return 40;
                case 10:
                    return 50;
                case 11:
                    return 60;
                case 12:
                    return 70;
                case 13:
                    return 80;
                default:
                    return 0;
            }
        }
        else
        {
            switch (player.estimatedTrickCount)
            {
                case 8:
                    return 64;
                case 9:
                    return 74;
                case 10:
                    return 84;
                case 11:
                    return 94;
                case 12:
                    return 104;
                case 13:
                    return 114;
                default:
                    return 0;
            }
        }

    }

    private void ScoreMultiplierForRestartRound()
    {
        foreach (Player player in GameManager.Instance.players)
        {
            if (scoreMultiplier == 2)
            {
                player.currentRoundScore *= 2;
            }
            else if ((scoreMultiplier > 2))
            {
                player.currentRoundScore *= 4;
            }
            else
            {
                player.currentRoundScore *= 1;
            }
        }
//        scoreMultiplier = 1;
    }

    private void ScoreMultiplierForExtraRounds()
    {
        if (GameManager.Instance.RoundNumber > 18 && BidManager.instance.IsColorRound)
        {
            foreach (Player player in GameManager.Instance.players)
            {
                player.currentRoundScore *= 2;
            }
        }
    }

    #endregion
}
