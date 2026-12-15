using System.Collections.Generic;
using System.Drawing;


//using fbg;
using UnityEngine;

public class GameplayCallbacks : MonoBehaviour
{
    List<Player> players = new List<Player>();

    #region Unity Functions

    private void OnEnable()
    {
        GameManager.OnGameStart += OnGameStart;
        TrickManager.OnPlayAreaFull += OnPlayAreaFull;
        TrickManager.OnRoundOver += OnRoundOver;

        BidManager.OnBidEnd += OnBidEnd;
        BidManager.OnBidStart += OnBidStart;
    }

    private void OnDisable()
    {
        TrickManager.OnPlayAreaFull -= OnPlayAreaFull;
        GameManager.OnGameStart -= OnGameStart;
        TrickManager.OnRoundOver -= OnRoundOver;

        BidManager.OnBidStart -= OnBidStart;
        BidManager.OnBidEnd -= OnBidEnd;
    }

    private void Start()
    {
        players = GameManager.Instance.GetPlayerList();
    }

    #endregion

    #region CALLBACKS

    private void OnGameStart()
    {
        GameManager.Instance.SetGameInformation();

        GameManager.Instance.isMyturn = false;
        UnityEngine.Debug.Log("GAME HAS STARTED !!");

        //Player's data is visible

        Player player = GameManager.Instance.GetPlayerList()[0];

        //Setting the profile
        if (PlayerState.name.Length > 10)
        {
            string newName = string.Empty;
            for (int i = 0; i < 4; i++)
            {
                newName += PlayerState.name[i];
            }
			player.SetPlayerName(newName + "...");
		}
        else
        {
            player.SetPlayerName(PlayerState.name);
        }

        foreach (Player tempPlayer in players)
        {
            tempPlayer.SetPlayerScoreText();
        }

        //if there is no avatar, then set the image
        if (PlayerState.imageType == "image")
        {
            player.GetPlayerImage().SetSprite(SessionManager.Instance.apiConfig.protocol + SessionManager.Instance.apiConfig.baseURL + "/" + PlayerState.image);
        }
        else
        {
            //set the avatar then
            player.GetPlayerImage().sprite = HelperUtil.GameLibrary.GetSprite(PlayerState.avatarId);
        }


        //We are instantiating and distributing cards
        GameManager.Instance.InitCards();
        GameManager.Instance.DistributeCards();
    }

    private void OnBidStart()
    {
        UnityEngine.Debug.Log("Bidding has Started !");

        //bidding will start, now
        GameManager.Instance.DifferenceText.text = "0";
        BidManager.instance.DashCallPopup();
        GameManager.Instance.isBid = true;
    }

    private void OnBidEnd()
    {
        UnityEngine.Debug.Log("Bidding has Ended !");

        //we will now transfer the bids to variables
        foreach (Player player in players)
        {
            player.estimatedTrickCount = player.bidData.trickCount;
        }

        //we will remove the pass tags
        foreach (Player player in players)
        {
            if (player.playerTag == PlayerTags.PASS)
            {
                player.CloseTagUI();
            }
        }

        int sum = 0;
        //we will then just set the player's UI to their estimated tricks and the trump suit for the round
        for (int i = 0; i < players.Count; i++)
        {
            players[i].SetTrickUI();
            players[i].CloseSuitHolderImage();
            //sum += players[i].estimatedTrickCount;
        }
        //if (sum > 13) GameManager.Instance.DifferenceText.text = "+" + (sum - 13).ToString();
        //else GameManager.Instance.DifferenceText.text = (sum - 13).ToString();


        //Handling the turn of call bidder
        TurnManager.instance.StopTurn();
        CurrentTurn turn = GameManager.Instance.GetTurnByPlayerRef(BidManager.instance.GetCallBidder());

        GameManager.Instance.nextTurn = turn;
        if (turn != CurrentTurn.myTurn)
        {
            int AIdelayBeforeThrowingCard = UnityEngine.Random.Range(3, 8);
            TurnManager.instance.StopTurn();
            TurnManager.instance.StartTurn(turn, GlobalVariables.timeForEveryMove, GlobalVariables.timeForEveryMove, GameManager.Instance.PlayRandomCard);
            StartCoroutine(GameManager.Instance.NextPlayerTurn(turn, AIdelayBeforeThrowingCard));
        }
        else
        {
            TurnManager.instance.StopTurn();
            GameManager.Instance.isMyturn = true;
            TurnManager.instance.StartTurn(CurrentTurn.myTurn, GlobalVariables.timeForEveryMove, GlobalVariables.timeForEveryMove, GameManager.Instance.PlayRandomCard);
        }

        //setting the call bidder's tag
        if (BidManager.instance.GetCallBidder() == players[0])
            players[0].SetTag(PlayerTags.CALL);
        else if (!BidManager.instance.AllPlayersPassed())
        {
            BidManager.instance.GetCallBidder().SetTag(PlayerTags.CALL);
        }

        //setting the avoid or risk tags
        if (!BidManager.instance.IsColorRound)
        {
            int plSum = 0;
            foreach (Player pl in players)
            {
                plSum += pl.estimatedTrickCount;
            }
            if (plSum == 10 || plSum == 11 || plSum == 15 || plSum == 16)
            {
                BidManager.instance.GetLastPlayer().isRisk = true;
            }
            else if (plSum < 10 || plSum > 16)
            {
                BidManager.instance.GetLastPlayer().isDoubleRisk = true;
            }

            if (plSum >= 13)
            {
                GameManager.Instance.DifferenceText.text = "+" + (plSum - 13).ToString();
            }
            else
            {
                GameManager.Instance.DifferenceText.text = (plSum - 13).ToString();
            }

            BidManager.instance.GetLastPlayer().SetRiskTag();
        }

        //Check for dash tags
        foreach (Player pl in players)
        {
            if (pl.estimatedTrickCount == 0 && !pl.isDashCall)
            {
                pl.isDash = true;
                pl.SetTag(PlayerTags.DASH);
            }
        }

        //disabling player's suit UI
        players[0].CloseSuitHolderImage();
        players[0].bidSuitHolder.SetActive(false);

        AIHandler.Instance.CheckAIForAvoidOrRiskTag();
        GameManager.Instance.CheckPlayer1ForAvoidTag();

        Player lastP = BidManager.instance.GetLastPlayer();

        if (lastP != null)
        {
            lastP.SetRiskTag();
        }
        else
        {
            Debug.Log("ONBidEnd Error lastplayer is null");
        }
        //Enabling all suit buttons
        BidManager.instance.EnableAllSuitButtons();
        GameManager.Instance.isBid = false;
    }

    private void OnPlayAreaFull()
    {
        TrickManager.Instance.CalculateTrick();
    }

    private void OnRoundOver()
    {
        foreach (var p in players)
        {
            p.ResetSpecialCardsCount();
        }

        Debug.Log("AI_2" + GameManager.Instance.GetTrumpSuit());
        GameManager.Instance.RoundResult(GameManager.Instance.isAllPlayerLoose);

        //Remove all avoid and risk tags
        foreach (Player player in players)
            player.CloseAvoidOrRiskOrEstimatedTag();

        BidManager.instance.SetMaxTrick(4);
        BidManager.instance.maxCardSuit = CardSuit.Clubs;

        HelperUtil.CallAfterDelay(() =>
        {
            //enable the suits buttons
            BidManager.instance.EnableAllSuitButtons();


            if (GlobalVariables.numberOfRounds == 18)
            {
                if (GameManager.Instance.RoundNumber >= 13 && GameManager.Instance.RoundNumber < 18)
                {
                    BidManager.instance.IsColorRound = true;
                    GameManager.Instance.DistributeCards();

                    BidManager.instance.SetMaxTrick(0);
                    BidManager.instance.maxCardSuit = GameManager.Instance.GetColorRoundSuit();


                    //we will now determine the suit of the color round
                    GameManager.Instance.SetTrumpSuit(GameManager.Instance.GetColorRoundSuit());
                    GameManager.Instance.trumpSuitImage.sprite = GameManager.Instance.GetSpriteForSuit(GameManager.Instance.GetTrumpSuit());
                    GameManager.Instance.colorRoundImage.gameObject.SetActive(true);

					GameManager.Instance.colorRoundImage.sprite = GameManager.Instance.GetSpriteForSuit(GameManager.Instance.GetTrumpSuit());
                    GameManager.Instance.RoundText.gameObject.SetActive(false);

					//we will activate the bid panel now and start the timer
					//BidManager.instance.ActivateBidPanel();
				}
                else if (GameManager.Instance.RoundNumber >= 18)
                {
                    if (18 + BidManager.instance.cardSuitSelectedInColorRound.Count != GameManager.Instance.RoundNumber && BidManager.instance.IsColorRound)
                    {
                        BidManager.instance.IsColorRound = true;
                        GameManager.Instance.DistributeCards();

                        BidManager.instance.SetMaxTrick(0);
                        BidManager.instance.maxCardSuit = BidManager.instance.GetTrumpSuitafterAllRoundFinished();

                        GameManager.Instance.SetTrumpSuit(BidManager.instance.GetTrumpSuitafterAllRoundFinished());
                        GameManager.Instance.trumpSuitImage.sprite = GameManager.Instance.GetSpriteForSuit(BidManager.instance.GetTrumpSuitafterAllRoundFinished());
						GameManager.Instance.colorRoundImage.gameObject.SetActive(true);
						GameManager.Instance.colorRoundImage.sprite = GameManager.Instance.GetSpriteForSuit(BidManager.instance.GetTrumpSuitafterAllRoundFinished());
						GameManager.Instance.RoundText.gameObject.SetActive(false);

						// BidManager.instance.ActivateBidPanel();
					}
                    else
                    {
                        if (GameManager.Instance.isExtendedRound)
                        {
                            GameManager.Instance.DistributeCards();
                           // BidManager.instance.DashCallPopup();
                        }
                        else
                        {
                            OnGameFinished();
                        }
                    }
                }
                else
                {
                    GameManager.Instance.DistributeCards();
                    //BidManager.instance.DashCallPopup();
                }
            }
            else
            {
                if (GameManager.Instance.NumberOfRounds > 0)
                {
                    GameManager.Instance.DistributeCards();
                   // BidManager.instance.DashCallPopup();
                }
                else
                {
                    if (GameManager.Instance.isExtendedRound)
                    {
                        GameManager.Instance.DistributeCards();
                        //BidManager.instance.DashCallPopup();
                    }
                    else
                    {
                        OnGameFinished();
                    }
                }
            }

        }, 4f);
    }

    private void OnGameFinished()
    {
        HelperUtil.CallAfterDelay(() =>
        {
            UnityEngine.Debug.Log("Game Ended !!");
            GameManager.Instance.OnWinGame();
        }, 4f);
    }

    #endregion
}
