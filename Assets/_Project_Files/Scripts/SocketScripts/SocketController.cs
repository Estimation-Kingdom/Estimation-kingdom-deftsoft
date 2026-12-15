using deftsoft.socket.responses;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SocketController : SocketSystem
{
    public static SocketController instance;
    public bool isCreateProfilePanelActive;
    public bool isDisconnectedFromSocket;
    private int requiredBadgeCount;
    string[] PossibleTableTypes = { "Burj Khalifa", "Statue of Liberty", "Big Ben", "Eiffel Tower", "Colosseum", "Taj Mahal", "Pyramids" };

    #region Variables

    [SerializeField] private bool isSocketLogIn = false;
    public bool SocketLogIn
    {
        get => isSocketLogIn;
        set
        {
            isSocketLogIn = value;
        }
    }

    public MatchStartResponse matchStartResponse;

    #endregion Variables

    #region Unity Callbacks

    public override void Start()
    {
        base.Start();
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnEnable()
    {
        onLogInToSocketServer += LogInToSocketServer;
        onError += OnError;
        onJoinRoomSuccess += OnRoomJoin;
        onRoomDiscard += OnRoomDiscard;
        onMatchStart += OnMatchStart;
		onAvoidTagApply += OnAvoidTagApply;
        onSelfExit += OnSelfExit;
        onCardPlayedSuccess += PlayOtherPlayerCard;
        onDashCallSuccess += OnDashCallSuccess;
        onTurnSwitch += OnTurnSwitch;
        bidCallSuccess += OnBidCallSuccess;
        estimationSuccess += OnEstimationSuccess;
        trickWonSuccess += OnTrickResponse;
        onInvited += OnInvited;
        onRoundEndResult += OnRoundEndResult;
        onGameEndResult += OnGameResult;
        onColorRoundSuccess += OnColorRoundResponse;
        onReceiveMessage += OnReceiveMessage;
        onGetAudio += OnGetAudioId;
        onGetGift += OnGetGiftId;
        onScoreDifference += OnScoreDifference;
        onNotificationCount += OnNotificationCountReceived;
    }

    private void OnDisable()
    {
        onLogInToSocketServer -= LogInToSocketServer;
        onError -= OnError;
        onJoinRoomSuccess -= OnRoomJoin;
        onRoomDiscard -= OnRoomDiscard;
        onMatchStart -= OnMatchStart;
		onAvoidTagApply -= OnAvoidTagApply;
        onSelfExit -= OnSelfExit;
        onCardPlayedSuccess -= PlayOtherPlayerCard;
        onDashCallSuccess -= OnDashCallSuccess;
        onTurnSwitch -= OnTurnSwitch;
        bidCallSuccess -= OnBidCallSuccess;
        estimationSuccess -= OnEstimationSuccess;
        trickWonSuccess -= OnTrickResponse;
        onInvited -= OnInvited;
        onRoundEndResult -= OnRoundEndResult;
        onGameEndResult -= OnGameResult;
        onReceiveMessage -= OnReceiveMessage;
        onGetAudio -= OnGetAudioId;
        onGetGift -= OnGetGiftId;
        onScoreDifference -= OnScoreDifference;
        onNotificationCount -= OnNotificationCountReceived;
    }

    #endregion Unity Callbacks

    #region Other Functions

    /// <summary>
    /// To send message to server on any event
    /// </summary>
    /// <param name="key">message that has to emit</param>
    /// <param name="value">value to emit data on server</param>
    public override void SendMessageToServer(string key, string value)
    {
        base.SendMessageToServer(key, value);
    }

    /// <summary>
    /// When socket get connected to internet and login on server side
    /// </summary>
    /// <param name="isLogIn">is login on server or not</param>
    public void LogInToSocketServer(bool isLogIn)
    {
        SocketLogIn = isLogIn;
    }

    #endregion Other Functions

    #region Event Methods
    private void OnSelfExit(string data)
    {
        Debug.Log(data);
        GlobalVariables.playerList.Clear();
        TimerUtility.StopTimer("MatchMakingTimer");
        AudioManager.instance.gameSoundAudioSource.Stop();
    }

    private void OnError(string data)
    {
        ErrorResponse response = JsonUtility.FromJson<ErrorResponse>(data);

        if (response.status == 401)
        {
            SessionManager.DeleteSession();
            PlayerState.Reset();
            Close();
            HelperUtil.ClearPlayerPrefs();
        }



        HelperUtil.ShowMessage(response.message, primaryButtonOnClickListener: () =>
         {
             var matchmaker = Matchmaking.instance;

             if (UIManager.Instance.IsRoomJoined)
             {
                 if (response.status == 401)
                 {
                     matchmaker.loginPanel.SetActive(true);
                 }
                 else
                 {
                     matchmaker.mainMenuPanel.SetActive(true);
                 }
                 matchmaker.gameObject.SetActive(false);
                 matchmaker.informationPanel.SetActive(false);
                 HelperUtil.ShowMessage("Room no longer exists.", "الغرفة لم تعد موجودة.");
                 //Debug.Log("This is what i was searching for");
             }
             else
             {
                 if (isCreateProfilePanelActive)
                 {
                     SceneManager.LoadScene("UI_Scene");
                     Debug.Log("CreatePanel was solved");
                     Debug.Log("kase 1 was executed");
                 }
                 else if (isDisconnectedFromSocket)
                 {
                     SceneManager.LoadScene("UI_Scene");
                     Debug.Log("kase 3 was executed");
                 }
                 else
                 {
                     matchmaker?.mainMenuPanel.SetActive(true);
                     matchmaker?.gameObject.SetActive(false);
                     matchmaker?.informationPanel.SetActive(false);
                     HelperUtil.ShowMessage("Room no longer exists.", "الغرفة لم تعد موجودة.");
                     Debug.Log("kase 2 was executed");
                 }
                 /*matchmaker?.mainMenuPanel.SetActive(true);
                 matchmaker?.gameObject.SetActive(false);
                 matchmaker?.informationPanel.SetActive(false);
                 HelperUtil.ShowMessage("Room no longer exists.", "الغرفة لم تعد موجودة.");
                 //Debug.Log("kase 2 was executed");

                 if (UIManager.Instance!=null)
				 {
                     matchmaker?.mainMenuPanel.SetActive(true);
                     matchmaker?.gameObject.SetActive(false);
                     matchmaker?.informationPanel.SetActive(false);
                     HelperUtil.ShowMessage("Room no longer exists.", "الغرفة لم تعد موجودة.");
                     Debug.Log("kase 2 was executed");
                 }
				 else
				 {
                     SceneManager.LoadScene("GameInit");
                     Debug.Log("kase 3 was executed");
                 }
				 
                 Debug.Log("This is what i was searching for");
                 //HelperUtil.LoadScene("UI_Scene");
                 //SceneManager.LoadScene("UI_Scene");*/

             }
         }, hidePrimaryButton: false);
    }


    private void OnRoomJoin(string data)
    {
        JoinRoomResponse response = JsonUtility.FromJson<JoinRoomResponse>(data);
        var players = response.players;

        Debug.Log("Players Count::" + players.Count);

        var matchmaker = Matchmaking.instance;

        if (matchmaker.isMatchMakingScreen)
        {
            TimerUtility.StartTimer("MatchMakingTimer", response.leftTime, () =>
            {
                Emit(SelfExit_SE);
                Debug.Log("Cancelled the matchmaking");

                matchmaker.mainMenuPanel.SetActive(true);
                matchmaker.gameObject.SetActive(false);
                matchmaker.informationPanel.SetActive(false);

            }, (time) =>
            {
                time = TimerUtility.GetRemainingTime("MatchMakingTimer");
                //Debug.Log("DashCall Timer: " + time);
                matchmaker.timerText.text = TimerUtility.FormatCompactTime(time);
            }, tickInterval: 0.5f, useCompactFormat: true);

            matchmaker.isMatchMakingScreen = false;
        }

        if (matchmaker != null)
        {
            for (int i = 0; i < 4; i++)
            {
                matchmaker.matchmakingPlayersNames[i].text = string.Empty;

                matchmaker.matchmakingPlayersImages[i].sprite = matchmaker.defaultSprite;
            }

            //find my index
            int myIndex = 0;
            for (int i = 0; i < players.Count; ++i)
            {
                if (players[i].userName == PlayerState.userName)
                {
                    myIndex = i;
                    break;
                }
            }

            var rotatedPlayers = GlobalVariables.RotateListByIndex<deftsoft.socket.responses.Player>(players, myIndex);

            GlobalVariables.playerList = rotatedPlayers;


            //Display Data - STEP 2
            for (int i = 0; i < GlobalVariables.playerList.Count; i++)
            {
                if (GlobalVariables.playerList[i].imageType == "avatar")
                {
                    matchmaker.matchmakingPlayersImages[i].sprite = HelperUtil.GameLibrary.GetSprite(GlobalVariables.playerList[i].avatarId);
                }
                else
                {
                    matchmaker.matchmakingPlayersImages[i].SetSprite(SessionManager.Instance.apiConfig.protocol + SessionManager.Instance.apiConfig.baseURL + "/" + GlobalVariables.playerList[i].image);
                }

                matchmaker.matchmakingPlayersNames[i].text = GlobalVariables.playerList[i].userName;
                Debug.Log("matchmaker found the player name as " + matchmaker.matchmakingPlayersNames[i].text);
                if (matchmaker.matchmakingPlayersNames[i].text.Length > 7)
                {
                    matchmaker.matchmakingPlayersNames[i].text = ModifyString(matchmaker.matchmakingPlayersNames[i].text);
                }
                GlobalVariables.playerList[i]._id = rotatedPlayers[i]._id;
            }
        }
    }
    public void RefreshingPostPlayerQuitMatchMakingScreenUI()
    {
/*        Matchmaking matchmaker = Matchmaking.instance;
        var rotatedPlayers = GlobalVariables.RotateListByIndex<deftsoft.socket.responses.Player>(players, myIndex);

        for (int i = 0; i < GlobalVariables.playerList.Count; i++)
        {
            if (GlobalVariables.playerList[i].imageType == "avatar")
            {
                matchmaker.matchmakingPlayersImages[i].sprite = HelperUtil.GameLibrary.GetSprite(GlobalVariables.playerList[i].avatarId);
            }
            else
            {
                matchmaker.matchmakingPlayersImages[i].SetSprite(SessionManager.Instance.apiConfig.protocol + SessionManager.Instance.apiConfig.baseURL + "/" + GlobalVariables.playerList[i].image);
            }

            matchmaker.matchmakingPlayersNames[i].text = GlobalVariables.playerList[i].userName;
            Debug.Log("matchmaker found the player name as " + matchmaker.matchmakingPlayersNames[i].text);
            if (matchmaker.matchmakingPlayersNames[i].text.Length > 7)
            {
                matchmaker.matchmakingPlayersNames[i].text = ModifyString(matchmaker.matchmakingPlayersNames[i].text);
            }
            GlobalVariables.playerList[i]._id = rotatedPlayers[i]._id;
        }*/
    }
    public string ModifyString(string input)
    {
        if (input.Length > 7)
        {
            return input.Substring(0, 5) + "..."; // Take the first 5 characters and add "..."
        }
        return input; // Return the original string if it's 7 characters or less
    }

    private void OnRoomDiscard(string data)
    {
        JoinRoomResponse response = JsonUtility.FromJson<JoinRoomResponse>(data);
        var players = response.players;

        Debug.Log("Players Count::" + players.Count);

        var matchmaker = Matchmaking.instance;

        if (matchmaker.isMatchMakingScreen)
        {
            TimerUtility.StartTimer("MatchMakingTimer", response.leftTime, () =>
            {
                Emit(SelfExit_SE);
                Debug.Log("Cancelled the matchmaking");

                matchmaker.mainMenuPanel.SetActive(true);
                matchmaker.gameObject.SetActive(false);
                matchmaker.informationPanel.SetActive(false);

            }, (time) =>
            {
                time = TimerUtility.GetRemainingTime("MatchMakingTimer");
                //Debug.Log("DashCall Timer: " + time);
                matchmaker.timerText.text = TimerUtility.FormatCompactTime(time);
            }, tickInterval: 0.5f, useCompactFormat: true);

            matchmaker.isMatchMakingScreen = false;
        }

        if (matchmaker != null)
        {
            for (int i = 0; i < 4; i++)
            {
                matchmaker.matchmakingPlayersNames[i].text = string.Empty;

                matchmaker.matchmakingPlayersImages[i].sprite = matchmaker.defaultSprite;
            }

            //find my index
            int myIndex = 0;
            for (int i = 0; i < players.Count; ++i)
            {
                if (players[i].userName == PlayerState.userName)
                {
                    myIndex = i;
                    break;
                }
            }

            var rotatedPlayers = GlobalVariables.RotateListByIndex<deftsoft.socket.responses.Player>(players, myIndex);

            GlobalVariables.playerList = rotatedPlayers;


            //Display Data - STEP 2
            for (int i = 0; i < GlobalVariables.playerList.Count; i++)
            {
                if (GlobalVariables.playerList[i].imageType == "avatar")
                {
                    matchmaker.matchmakingPlayersImages[i].sprite = HelperUtil.GameLibrary.GetSprite(GlobalVariables.playerList[i].avatarId);
                }
                else
                {
                    matchmaker.matchmakingPlayersImages[i].SetSprite(SessionManager.Instance.apiConfig.protocol + SessionManager.Instance.apiConfig.baseURL + "/" + GlobalVariables.playerList[i].image);
                }

                matchmaker.matchmakingPlayersNames[i].text = GlobalVariables.playerList[i].userName;
                Debug.Log("matchmaker found the player name as " + matchmaker.matchmakingPlayersNames[i].text);
                if (matchmaker.matchmakingPlayersNames[i].text.Length > 7)
                {
                    matchmaker.matchmakingPlayersNames[i].text = ModifyString(matchmaker.matchmakingPlayersNames[i].text);
                }
                GlobalVariables.playerList[i]._id = rotatedPlayers[i]._id;
            }
        }
    }

    private void OnMatchStart(string data)
    {
        MatchStartResponse response = JsonUtility.FromJson<MatchStartResponse>(data);
        Debug.Log("MATCH START::: " + response.cards.Count);

        TimerUtility.StopTimer("MatchMakingTimer");
        if (GameState.CurrentScene == GameScene.GamePlay)
        {
            GameInfo.gameMode = GameMode.online;

            foreach (Player player in GameManager.Instance.players)
            {
                player.RemoveAllTags();
                player.currentTrickCount = 0;
                player.estimatedTrickCount = 0;
                player.bidData.trickCount = 0;

				if (!player.isDashCall)
				{
					Debug.Log($"[DashCall] Player: {player.name} (ID: {player.id}) did NOT select Dash Call. Triggering Dash Call timeout handler.");
					BidManager.instance.OnDashCallPopUpTimerFinished();
				}
				else
				{
					Debug.Log($"[DashCall] Player: {player.name} (ID: {player.id}) HAS selected Dash Call. No action needed.");
				}

				player.CloseTrickUI();
                player.CloseSuitHolderImage();
                player.CloseAvoidOrRiskOrEstimatedTag();
                player.CloseTagUI();
            }
            //then remove the "Restart Round" text written
            GameManager.Instance.NotifyText.text = string.Empty;

            //Resetting the onlineEstimationRound Boolean
            BidManager.instance.IsOnlineEstimationRound = false;

            GameInfo.matchID = response.matchId;
            GameManager.Instance.GettingPreviouslySelectedCardSkin();

            foreach (Card card in GameManager.Instance.myCardsForOnline)
            {
                card.transform.SetParent(GameManager.Instance.cardsHolder);
                card.gameObject.SetActive(false);
            }

            GameManager.Instance.InitCards();
            if (response.colorRound)
            {
                GameManager.Instance.colorRoundImage.gameObject.SetActive(true);
                GameManager.Instance.RoundText.gameObject.SetActive(false);
                GameManager.Instance.colorRoundImage.sprite = GameManager.Instance.GetSpriteForSuit(GameManager.Instance.GetSuitByString(response.trumpSuit));
            }
            else
            {
                GameManager.Instance.colorRoundImage.gameObject.SetActive(false);
                GameManager.Instance.RoundText.gameObject.SetActive(true);
                GameManager.Instance.RoundNumber = response.round;
                GameManager.Instance.RoundText.text = GameManager.Instance.RoundNumber.ToString();
            }

            if (response.isDoubleScore)
            {
                GameManager.Instance.scoreMultiplier.text = "x2";
            }
            else if (response.isQuadScore)
            {
                GameManager.Instance.scoreMultiplier.text = "x4";
            }
            else
            {
                GameManager.Instance.scoreMultiplier.text = string.Empty;
            }

            TurnManager.instance.StopTurn();
            DistributionOfCards(response);

            
        }
        else
        {
            HelperUtil.LoadScene("Game", () =>
            {
                GameInfo.gameMode = GameMode.online;
                GameInfo.matchID = response.matchId;
                GameManager.Instance.GettingPreviouslySelectedCardSkin();
                GameManager.Instance.InitCards();
                if (response.colorRound)
                {
                    GameManager.Instance.colorRoundImage.gameObject.SetActive(true);
                    GameManager.Instance.RoundText.gameObject.SetActive(false);
                    GameManager.Instance.colorRoundImage.sprite = GameManager.Instance.GetSpriteForSuit(GameManager.Instance.GetSuitByString(response.trumpSuit));
                }
                else
                {
                    GameManager.Instance.colorRoundImage.gameObject.SetActive(false);
                    GameManager.Instance.RoundText.gameObject.SetActive(true);
                    GameManager.Instance.RoundNumber = response.round;
                    GameManager.Instance.RoundText.text = GameManager.Instance.RoundNumber.ToString();
                }

                if (response.isDoubleScore)
                {
                    GameManager.Instance.scoreMultiplier.text = "x2";
                }
                else if (response.isQuadScore)
                {
                    GameManager.Instance.scoreMultiplier.text = "x4";
                }
                else
                {
                    GameManager.Instance.scoreMultiplier.text = string.Empty;
                }

                var tableType = GameManager.Instance.bgImage.Find((background) => background.tableType == response.tableType);
                Debug.Log("Table type" + tableType.tableType);
                GameManager.Instance.backGroundImage.sprite = tableType.tableTypeImage;
                GameManager.Instance.tableImage.sprite = tableType.tableImage;

                TurnManager.instance.StopTurn();
                DistributionOfCards(response);

            });
        }

    }

    private void OnAvoidTagApply(string data)
	{
		// Receiver Emit: AvoidPlayr_RE
		AvoidTagResponse response = JsonUtility.FromJson<AvoidTagResponse>(data);
		Debug.Log("AVOID PLAYER SELECTION START::: " + response.avoidPlayers);
		if (response.avoidPlayers.Count > 0)
		{
			for (int i = 0; i < response.avoidPlayers.Count; i++)
			{
				var player = GameManager.Instance.players.Find((id) => id.id == response.avoidPlayers[i]);
				player.isAvoid = true;
				player.SetAvoidTag();
			}
		}
	}

	private void DistributionOfCards(MatchStartResponse response)
    {
        GameManager.Instance.myCardsForOnline.Clear();

        for (int i = 0; i < 13; i++)
        {
            var myCard = response.cards[i].cardId;
            var cardToAdd = GameManager.Instance.deck.Find((card) => card.cardName == myCard);

            GameManager.Instance.myCardsForOnline.Add(cardToAdd);
            GameManager.Instance.deck.Remove(cardToAdd);

            //cardToAdd.transform.SetParent(GameManager.Instance.myCardsHolder);


            //set the cards invisible so that we can set the cards visible while distributing them
            var cardList = GameManager.Instance.myCardsForOnline;
            foreach (var card in cardList)
            {
                card.gameObject.SetActive(false);
            }

            CardDistributionAnimation.instance.gameObject.SetActive(true);
            //set the card distributor text
            GameManager.Instance.DistributorHolder.GetComponent<HorizontalLayoutGroup>().enabled = false;
            GameManager.Instance.distributorText.text = response.distributer;
            HelperUtil.CallAfterDelay(() => GameManager.Instance.DistributorHolder.GetComponent<HorizontalLayoutGroup>().enabled = true, 0.1f);


            //Set the table Info
            GlobalVariables.timeForEveryMove = int.Parse(response.timeForEveryMove);
            GlobalVariables.numberOfRounds = int.Parse(response.numberOfRounds);
            GlobalVariables.TableType = response.tableType;
            GameManager.Instance.SetGameInformation();
        }
        Debug.Log("My card Count" + GameManager.Instance.myCardsForOnline.Count);
        StartCoroutine(CardDistributionAnimation.instance.AnimateDistribution());
        Debug.Log("Deck" + GameManager.Instance.deck.Count);
    }

    public static void ResetMembers()
    {

    }

    private static void PlayOtherPlayerCard(string data)
    {
        PlayCardResponse response = JsonUtility.FromJson<PlayCardResponse>(data);

        if (GlobalVariables.playerList[1]._id == response.playerId)
        {
            Card cardToPlay = GameManager.Instance.deck.Find((card) => card.cardName == response.card);
            GameManager.Instance.PlayOthersCard("player1", cardToPlay);
        }
        else if (GlobalVariables.playerList[2]._id == response.playerId)
        {
            Card cardToPlay = GameManager.Instance.deck.Find((card) => card.cardName == response.card);
            GameManager.Instance.PlayOthersCard("player2", cardToPlay);
        }
        else if (GlobalVariables.playerList[3]._id == response.playerId)
        {
            Card cardToPlay = GameManager.Instance.deck.Find((card) => card.cardName == response.card);
            GameManager.Instance.PlayOthersCard("player3", cardToPlay);
        }
        else
        {
            Card cardToPlay = GameManager.Instance.myCardsForOnline.Find((card) => card.cardName == response.card);

            if (GameManager.Instance.myCardsForOnline.Contains(cardToPlay))
            {
                GameManager.Instance.PlayMyCardAutomatically(cardToPlay);
                GameManager.Instance.isMyturn = false;
            }
        }

        TurnManager.instance.StopTurn();
    }

    private static void OnDashCallSuccess(string data)
    {
        DashCallResponse response = JsonUtility.FromJson<DashCallResponse>(data);

        UnityEngine.Debug.Log("Dash Call Response" + response);
        if (response.dashCall)
        {
            Player dashCallPlayer = GameManager.Instance.players.Find((player) => player.id == response.player);

            dashCallPlayer.isDashCall = response.dashCall;

            dashCallPlayer.SetTag(PlayerTags.DASH_CALL);

            //Setting the score UI to 0/0
            dashCallPlayer.estimatedTrickCount = 0;
            dashCallPlayer.currentTrickCount = 0;
            dashCallPlayer.SetScoreUI();
        }
    }

    private static void OnTurnSwitch(string data)
    {
        TurnSwitchResponse response = JsonUtility.FromJson<TurnSwitchResponse>(data);

        Debug.Log("TURN SWITCH RESPONSE :: " + data);
        CurrentTurn currentTurn = CurrentTurn.none;

        if (response.turn == GameManager.Instance.players[0].id) currentTurn = CurrentTurn.myTurn;
        else if (response.turn == GameManager.Instance.players[1].id) currentTurn = CurrentTurn.AI2;
        else if (response.turn == GameManager.Instance.players[2].id) currentTurn = CurrentTurn.AI3;
        else if (response.turn == GameManager.Instance.players[3].id) currentTurn = CurrentTurn.AI4;

        TurnManager.instance.StopTurn();

        Debug.Log("time" + GlobalVariables.timeForEveryMove);

        TurnManager.instance.StartTurn(currentTurn, GlobalVariables.timeForEveryMove, GlobalVariables.timeForEveryMove);
        BidManager.instance.CloseDashCallPanel();
        BidManager.instance.CloseBidPanel();
        if (currentTurn == CurrentTurn.myTurn)
        {
            if (response.dashCall)  //for dash call yes
            {
                Debug.Log("ENTER THE DASH CALL");
                BidManager.instance.DashCallPopup();
                BidManager.instance.CloseBidPanel();
            }
            else if (response.bidRound) //for bid round
            {
                BidManager.instance.IsColorRound = false;
                BidManager.instance.IsOnlineEstimationRound = false;
                Debug.Log("ENTER THE BID ROUND");
                BidManager.instance.SetMaxTrick(response.number);

                //Activate the lines and suit buttons
                BidManager.instance.line1.SetActive(true);
                BidManager.instance.line2.SetActive(true);
                BidManager.instance.EnableAllSuitButtons();

                //Also change the max trump suit
                BidManager.instance.maxCardSuit = GameManager.Instance.GetSuitByString(response.trumpSuit);

                BidManager.instance.ActivateBidPanel(response.nextPlayer);
            }
            else if (response.estimationRound)
            {
                Debug.Log("ENTER THE ESTIMATION ROUND");
                BidManager.instance.IsColorRound = false;
                BidManager.instance.IsOnlineEstimationRound = true;

                if (!response.nextPlayer)
                {
                    BidManager.instance.isLastPlayerForOnline = true;
                }

                //Deactivate the lines and suit buttons
                BidManager.instance.line1.SetActive(false);
                BidManager.instance.line2.SetActive(false);
                BidManager.instance.EnableAllSuitButtons();

                //set the maxTrick
                BidManager.instance.SetMaxTrick(response.callBiderNumber);

                BidManager.instance.ActivateBidPanel(true);
            }
            else if (response.colorRound)
            {
                BidManager.instance.IsColorRound = true;
                BidManager.instance.IsOnlineEstimationRound = false;
                BidManager.instance.isLastPlayerForOnline = false;
                if (!response.nextPlayer)
                {
                    BidManager.instance.isLastPlayerForOnline = true;
                }

                GameManager.Instance.SetTrumpSuit(GameManager.Instance.GetSuitByString(response.trumpSuit));

                BidManager.instance.ActivateBidPanel(true);
            }
            else if (response.gamePlay)
            {
                GameManager.Instance.isMyturn = true;
            }

        }
    }

    /// <summary>
    /// When someone bids
    /// </summary>
    /// <param name="data"></param>
    private static void OnBidCallSuccess(string data)
    {
        BidCallResponse response = JsonUtility.FromJson<BidCallResponse>(data);

        var player = GameManager.Instance.players.Find((player) => player.id == response.player);

        for (int i = 0; i < GameManager.Instance.players.Count; i++)
        {
            if (player == GameManager.Instance.players[i])
            {
                if (response.isPass)
                {
                    player.bidSuitHolder.SetActive(false);
                    player.bidData.trickCount = 0;
                    player.bidText.text = "0/0";
                    player.hasPassed = true;
                    player.SetTag(PlayerTags.PASS);
                }
                else
                {
                    player.bidData.trickCount = response.number;
                    if (response.trumpSuit == "sans") player.bidData.bidCardSuit = CardSuit.Sans;
                    else if (response.trumpSuit == "diamond") player.bidData.bidCardSuit = CardSuit.Diamond;
                    else if (response.trumpSuit == "hearts") player.bidData.bidCardSuit = CardSuit.Hearts;
                    else if (response.trumpSuit == "clubs") player.bidData.bidCardSuit = CardSuit.Clubs;
                    else if (response.trumpSuit == "spades") player.bidData.bidCardSuit = CardSuit.Spades;
                    else player.bidData.bidCardSuit = CardSuit.None;

                    player.bidText.text = "0/" + player.bidData.trickCount;
                    player.bidSuitHolder.SetActive(true);
                    player.bidSuitImage.sprite = GameManager.Instance.GetSpriteForSuit(player.bidData.bidCardSuit);
                }
            }
        }
    }

    private static void OnEstimationSuccess(string data)
    {
        EstimationResponse estimationResponse = JsonUtility.FromJson<EstimationResponse>(data);

        var Riskplayer = GameManager.Instance.players.Find((player) => player.id == estimationResponse.player);

        Debug.Log("ESTIMATION RESPONSE ::: " + data);

        BidManager.instance.SetMaxTrick(estimationResponse.callBider);

        //setting the trump suit
        GameManager.Instance.SetTrumpSuit(GameManager.Instance.GetSuitByString(estimationResponse.trumpSuit));
        GameManager.Instance.trumpSuitImage.sprite = GameManager.Instance.GetSpriteForSuit(GameManager.Instance.GetTrumpSuit());

        Riskplayer.bidData.trickCount = estimationResponse.number;
        Riskplayer.SetBidUI();
        if (Riskplayer.hasPassed)
        {
            Riskplayer.hasPassed = false;
            Riskplayer.CloseTagUI();
            Riskplayer.bidSuitHolder.SetActive(false);
        }

        if (estimationResponse.lastPlayer)
        {
            if (estimationResponse.risk)
            {
                Riskplayer.isRisk = true;
                Riskplayer.SetRiskTag();
            }
            else if (estimationResponse.doubleRisk)
            {
                Riskplayer.isDoubleRisk = true;
                Riskplayer.SetRiskTag();
            }

            //Applying the call bidder tag
            var caller = GameManager.Instance.players.Find((player) => player.id == estimationResponse.callBiderPlayer);
            if (caller)
            {
                caller.isCallBidder = true;
                caller.SetTag(PlayerTags.CALL);
                caller.CloseSuitHolderImage();
            }


            //Applying the with tags
            List<string> withList = estimationResponse.withPlayer;
            foreach (string item in withList)
            {
                var withPlayer = GameManager.Instance.players.Find((player) => player.id == item);
                withPlayer.isWith = true;
                withPlayer.SetTag(PlayerTags.WITH);
            }


            for (int i = 0; i < estimationResponse.dash.Count; i++)
            {
                var dashPlayer = GameManager.Instance.players.Find((player) => player.id == estimationResponse.dash[i]);
                Debug.Log("PlayerName" + dashPlayer.playerName);
                dashPlayer.isDash = true;
                dashPlayer.SetTag(PlayerTags.DASH);
            }
            if (estimationResponse.thirteenAddBy > 0)
            {
                GameManager.Instance.DifferenceText.text = "+" + estimationResponse.thirteenAddBy.ToString();
            }
            else
            {
                GameManager.Instance.DifferenceText.text = estimationResponse.thirteenAddBy.ToString();
            }

        }
    }

    private static void OnColorRoundResponse(string data)
    {
        ColorRoundResponse colorRoundResponse = JsonUtility.FromJson<ColorRoundResponse>(data);
        var Riskplayer = GameManager.Instance.players.Find((player) => player.id == colorRoundResponse.player);

        Debug.Log("COLOR ROUND ::: " + data);

        BidManager.instance.SetMaxTrick(colorRoundResponse.callBider);

        //setting the trump suit
        GameManager.Instance.SetTrumpSuit(GameManager.Instance.GetSuitByString(colorRoundResponse.trumpSuit));
        GameManager.Instance.trumpSuitImage.sprite = GameManager.Instance.GetSpriteForSuit(GameManager.Instance.GetTrumpSuit());

        Riskplayer.bidData.trickCount = colorRoundResponse.number;
        Riskplayer.SetBidUI();

        if (colorRoundResponse.lastPlayer)
        {
            if (colorRoundResponse.risk)
            {
                Riskplayer.isRisk = true;
                Riskplayer.SetRiskTag();
            }
            else if (colorRoundResponse.doubleRisk)
            {
                Riskplayer.isDoubleRisk = true;
                Riskplayer.SetRiskTag();
            }

            //Applying the call bidder tag
            var caller = GameManager.Instance.players.Find((player) => player.id == colorRoundResponse.callBiderPlayer);
            if (caller != null)
            {
                caller.isCallBidder = true;
                caller.SetTag(PlayerTags.CALL);
                caller.CloseSuitHolderImage();
            }


            //Applying the with tags
            List<string> withList = colorRoundResponse.withPlayer;
            foreach (string item in withList)
            {
                var withPlayer = GameManager.Instance.players.Find((player) => player.id == item);
                withPlayer.isWith = true;
                withPlayer.SetTag(PlayerTags.WITH);
            }


            for (int i = 0; i < colorRoundResponse.dash.Count; i++)
            {
                var dashPlayer = GameManager.Instance.players.Find((player) => player.id == colorRoundResponse.dash[i]);
                Debug.Log("PlayerName" + dashPlayer.playerName);
                dashPlayer.isDash = true;
                dashPlayer.SetTag(PlayerTags.DASH);
            }

            GameManager.Instance.DifferenceText.text = colorRoundResponse.thirteenAddBy.ToString();
        }
    }


    /// <summary>
    /// When a trick is won
    /// </summary>
    /// <param name="data"></param>
    private static void OnTrickResponse(string data)
    {
        TrickResponse trickResponse = JsonUtility.FromJson<TrickResponse>(data);

        var player = GameManager.Instance.players.Find((player) => player.id == trickResponse.trickPlayer);
        //player.currentTrickCount = trickResponse

        if (player.isCallBidder && !BidManager.instance.IsColorRound)
        {
            //setting the score of the callBidder
            var callBidder = GameManager.Instance.players.Find((player) => player.id == trickResponse.callBider);
            callBidder.estimatedTrickCount = int.Parse(trickResponse.callBiderValue);
            callBidder.currentTrickCount = trickResponse.win;
            callBidder.SetScoreUI();
        }
        else
        {
            //setting the score of the player
            player.currentTrickCount = trickResponse.win;
            player.estimatedTrickCount = trickResponse.estimationNumber;
            player.SetScoreUI();
        }

        GameManager.Instance.OnTrickWonOnline(player, trickResponse.win, trickResponse.estimationNumber);
    }





    public void TableTypeStringID(string str)
    {
        //int reqBadgeCount;
        for(int i = 0; i<7;i++)
        {
            if(str == PossibleTableTypes[i])
            {
                instance.requiredBadgeCount = i;
            }
            else
            {
                Debug.Log("Table Not found");
            }
        }
        
        
    }
    public void LoadingUI_Scene()
    {
        SceneManager.LoadScene("UI_Scene");
    }
    

    public static void OnInvited(string data)
    {
        InviationResponse res = JsonUtility.FromJson<InviationResponse>(data);
        string thisTableType = res.tableType;
        instance.TableTypeStringID(thisTableType);
        
        
        if(SceneManager.GetActiveScene().name != "Game")
        {


            
            HelperUtil.ShowInvitationMessage(res.message, primaryButtonOnClickListener: () =>
            {

                if (PlayerState.badge < instance.requiredBadgeCount)
                {
                    HelperUtil.ShowMessage("Insufficient badge count for joining required tabletype.", "");
                    return;
                    //instance.Invoke("LoadingUIScene", 0.75f);
                }
                else
                {
                    instance.Emit(SelfExit_SE);
                    JSONObject data = new JSONObject();

                    data.AddField("friendMatch", true);
                    data.AddField("roomId", res.roomId);
                    data.AddField("timeForEveryMove", GlobalVariables.timeForEveryMove);
                    data.AddField("numberOfRounds", GlobalVariables.numberOfRounds);
                    data.AddField("tableType", GlobalVariables.TableType);
                    instance.Emit(JoinRoom_SE, data);
                    Debug.Log("Table Type" + GlobalVariables.TableType);
                    Debug.Log("Emit Sent : joinRoom");

                    GameInfo.gameMode = GameMode.online;
                    //panels
                    UIManager.Instance.DeactivateAllPanels();
                    UIManager.Instance.ActivatePanel(UI_Library.Panel, UI_Library.MatchMaking_Panel_Path, true, false);
                    UIManager.Instance.DeactivatePanel(UI_Library.Panel, UI_Library.MainMenu_Panel_Path);
                    //UIManager.Instance.DeactivatePanel(UI_Library.Panel, UI_Library.ShareRoom_Panel_Path);

                    HelperUtil.HideMessage();
                    HelperUtil.HideSecondaryMessage();
                }
                //if (UIManager.Instance.IsRoomJoined)
                //{
                //}
                //make the player join the room

                //Check if the we meet the table requirements

                
                


            }, hideSecondaryButton: false);
        }
        else if (GameInfo.gameMode != GameMode.online && GameInfo.gameMode != GameMode.offline /*|| UIManager.Instance.IsRoomJoined*/)
        {
            HelperUtil.ShowInvitationMessage(res.message, primaryButtonOnClickListener: () =>
            {
                //if (UIManager.Instance.IsRoomJoined)
                //{
                //}
                //make the player join the room
                instance.Emit(SelfExit_SE);
                JSONObject data = new JSONObject();
                data.AddField("friendMatch", true);
                data.AddField("roomId", res.roomId);
                data.AddField("timeForEveryMove", GlobalVariables.timeForEveryMove);
                data.AddField("numberOfRounds", GlobalVariables.numberOfRounds);
                data.AddField("tableType", GlobalVariables.TableType);
                instance.Emit(JoinRoom_SE, data);
                Debug.Log("Table Type" + GlobalVariables.TableType);
                Debug.Log("Emit Sent : joinRoom");

                GameInfo.gameMode = GameMode.online;
                //panels
                UIManager.Instance.DeactivateAllPanels();
                UIManager.Instance.ActivatePanel(UI_Library.Panel, UI_Library.MatchMaking_Panel_Path, true, false);
                UIManager.Instance.DeactivatePanel(UI_Library.Panel, UI_Library.MainMenu_Panel_Path);
                //UIManager.Instance.DeactivatePanel(UI_Library.Panel, UI_Library.ShareRoom_Panel_Path);
            }, hideSecondaryButton: false);
        }
        else
        {
            if (UIManager.Instance.IsRoomJoined)
            {
                HelperUtil.ShowMessage("You have been invited to join a room.", "");
            }
        }
    }

    private static void OnRoundEndResult(string data)
    {
        //showing score animation
        RoundResultResponse res = JsonUtility.FromJson<RoundResultResponse>(data);

        Debug.Log(res + "response");
        if (!res.isSayyada)
        {
            for (int i = 0; i < res.scores.Count; i++)
            {
                var player = GameManager.Instance.players.Find((player) => player.id == res.scores[i].player);

                player.currentRoundScore = res.scores[i].score;
            }
            GameManager.Instance.ShowPlayersPointsOnline();
            if (res.scoreDifference)
            {
                GameManager.Instance.NotifyText.text = "The Score of King & Subking is 13 Points Or Less.";
                HelperUtil.CallAfterDelay(() =>
                {
                    GameManager.Instance.NotifyText.text = "";
                }, 3f);
            }

        }
        else
        {
            GameManager.Instance.NotifyText.text = "Saayda";
			AudioManager.instance.GameSoundAudioSource("Saayda", false);

			HelperUtil.CallAfterDelay(() =>
            {
                GameManager.Instance.NotifyText.text = "";
            }, 3f);
        }


        foreach (Player player in GameManager.Instance.players)
        {
            player.CloseTagUI();
            player.CloseAvoidOrRiskOrEstimatedTag();
            player.CloseTrickUI();
            player.RemoveAllTags();
        }
    }

    private static void OnGameResult(string data)
    {
        GameResultResponse res = JsonUtility.FromJson<GameResultResponse>(data);

        Debug.Log("Game Result Response" + res);

        // AudioManager.instance.PlayEndTimer(true);

        TimerUtility.StopTimer("DashCallPopUpTimer");
        TimerUtility.StopTimer("BidPopUp");
        int LocaleID = PlayerPrefs.GetInt("LocaleID");
        for (int i = 0; i < res.scores.Count; i++)
        {
            Player player = GameManager.Instance.players.Find((player) => player.id == res.scores[i].player);
            GameManager.Instance.ResultList.Add(player);
            player.totalGameScore = res.scores[i].score;
            player.Xp = res.scores[i].xp;
        }
        if (GameInfo.tableType == TableType.DiamondTable)
        {
            if (LocaleID == 0)
            {
                GameManager.Instance.WinCount.text = res.winCoins.ToString() + " Diamonds";
            }
            else
            {
                GameManager.Instance.WinCount.text = res.winCoins.ToString() + " ?????";
            }
        }
        else
        {
            if (LocaleID == 0)
            {
                GameManager.Instance.WinCount.text = res.winCoins.ToString() + " Coins";
            }
            else
            {
                GameManager.Instance.WinCount.text = res.winCoins.ToString() + " ????? ??????";
            }
        }

        GameManager.Instance.OnGameOver();
    }

    private static void OnReceiveMessage(string data)
    {
        ChatResponse res = JsonUtility.FromJson<ChatResponse>(data);

        Debug.Log(" ON RECEIVE MESSAGE :: UserId::::" + res.userId + "message:::::::" + res.message);
        GameManager.Instance.ShowChat(res.userId, res.message);
    }

    private static void OnGetAudioId(string data)
    {
        AudioClipResponse res = JsonUtility.FromJson<AudioClipResponse>(data);
        Debug.Log("Audio Response::::" + res);

        GameManager.Instance.PlayAudio(res.receiverId, res.senderId, res.message);
    }

    private static void OnGetGiftId(string data)
    {
        GiftResponse res = JsonUtility.FromJson<GiftResponse>(data);
        Debug.Log("receiverId::::" + res.receiverId + "senderId" + res.senderId + "message" + res.message);

        GameManager.Instance.SendGift(res.receiverId, res.senderId, res.message);
    }

    private static void OnScoreDifference(string data)
    {
        ScoreDifference res = JsonUtility.FromJson<ScoreDifference>(data);

        if (res.scoreDifference)
        {
            GameManager.Instance.NotifyText.text = "The Score of King & Subking is 13 Points Or Less.";
            HelperUtil.CallAfterDelay(() =>
            {
                GameManager.Instance.NotifyText.text = "";
            }, 3f);
        }
    }

    private static void OnNotificationCountReceived(string data)
    {
        NotificationsCount notificationsCount = JsonUtility.FromJson<NotificationsCount>(data);

        if (notificationsCount != null)
        {
            //UIManager.Instance.SetTextContent(UI_Library.Text, UI_Library.BellNotificationCount_text_Path, notificationsCount.notificationCount.ToString());
            Debug.Log("<Color=green>New NOTIFICATION RECIEVED VIA SOCKET</color>");
            if (UI_Handler.Instance != null)
            {
                UI_Handler.Instance.ShowingRedNotificationBadge();
            }
        }

    }

    #endregion
}