using apiResponses;
using DG.Tweening.Core.Easing;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScoreSheetManager : MonoBehaviour
{
	[SerializeField] List<Text> playerNames = new List<Text>();
	[SerializeField] private Transform ContentHolder;
	[SerializeField] private CurrentScoreManager currentScoreManagerPrefab;
	[SerializeField] private GameObject noScoreText;
	[SerializeField] private GameObject scrollView;

	private CardSuit CurrentTrump;

	public void OnEnable()
	{
		ClearContentHolder();
		if (GameInfo.gameMode == GameMode.offline)
		{
			SetPlayerNames();
			SetScoreData();
		}
		else
		{
			Dictionary<string, object> scoreSheetParams = new Dictionary<string, object>
			{
				{"matchId",GameInfo.matchID },
			};
			SessionManager.Instance.ScoreSheetData(scoreSheetParams, (response, responseCode) =>
			{
				Debug.Log("scoreSheetResponse" + response);
				ScoreSheet resp = JsonUtility.FromJson<ScoreSheet>(response);

				// Set Names of all the players
				for (int i = 0; i < resp.roomDetails.Count; i++)
				{
					playerNames[i].text = resp.roomDetails[i].userName;
				}

				if (resp.matchDetails.Count > 0)
				{
					noScoreText.gameObject.SetActive(false);
					scrollView.gameObject.SetActive(true);
					for (int i = 0; i < resp.matchDetails.Count; i++)
					{
						// Instantiate prefabs
						CurrentScoreManager currentScore = Instantiate(currentScoreManagerPrefab, ContentHolder);

						// Set Round Number
						currentScore.CurrentRoundScoreText.text = resp.matchDetails[i].roundNumber.ToString();

						// Set Difference of tricks
						if (resp.matchDetails[i].differenceOfTricks > 0)
						{
							currentScore.DifferenceOfTricks.text = "+" + resp.matchDetails[i].differenceOfTricks.ToString();
						}
						else
						{
							currentScore.DifferenceOfTricks.text = resp.matchDetails[i].differenceOfTricks.ToString();
						}

						if (resp.matchDetails[i].isQuadScore)
						{
							currentScore.DoubleScoreText.gameObject.SetActive(true);
							currentScore.DoubleScoreText.text = "x4";
						}
						else if (resp.matchDetails[i].isDoubleScore)
						{
							currentScore.DoubleScoreText.gameObject.SetActive(true);
							currentScore.DoubleScoreText.text = "x2";
						}
						else
						{
							currentScore.DoubleScoreText.gameObject.SetActive(false);
						}

						// Set sayyada line
						if (resp.matchDetails[i].isSayyada)
						{
							currentScore.Line.SetActive(true);
						}
						else
						{
							currentScore.Line.SetActive(false);
						}

						int king = -1000;
						int kouz = 1000;
						for (int j = 0; j < resp.matchDetails[i].playersData.Count; j++)
						{
							if (king < resp.matchDetails[i].playersData[j].score)
							{
								king = resp.matchDetails[i].playersData[j].score;
							}

							if (kouz > resp.matchDetails[i].playersData[j].score)
							{
								kouz = resp.matchDetails[i].playersData[j].score;
							}

						}

						for (int j = 0; j < resp.matchDetails[i].playersData.Count; j++)
						{
							if(resp.matchDetails[i].playersData[j].score == king)
							{
								currentScore.playerScore[j].color = new Color(255, 215, 0, 255);
							}
							else if(resp.matchDetails[i].playersData[j].score == kouz)
							{
								currentScore.playerScore[j].color = Color.red;
							}
							else
							{
								currentScore.playerScore[j].color = Color.white;
							}
							// Set player scores and estimatin tricks
							if (!resp.matchDetails[i].playersData[j].isDashCall)
							{
								currentScore.playerScore[j].text = resp.matchDetails[i].playersData[j].score.ToString() + " (" + resp.matchDetails[i].playersData[j].estimatedTrickCount + ")";
							}
							else
							{
								currentScore.playerScore[j].text = resp.matchDetails[i].playersData[j].score.ToString() + " (DC)";
							}

							// Set risk and Doubles risk tag
							if (resp.matchDetails[i].playersData[j].isDoubleRisk)
							{
								currentScore.RiskOrDoubleRiskImage[j].gameObject.SetActive(true);
								currentScore.RiskOrDoubleRiskImage[j].sprite = currentScore.doubleRiskImage;
							}
							else if (resp.matchDetails[i].playersData[j].isRisk)
							{
								currentScore.RiskOrDoubleRiskImage[j].gameObject.SetActive(true);
								currentScore.RiskOrDoubleRiskImage[j].sprite = currentScore.riskImage;
							}
							else
							{
								currentScore.RiskOrDoubleRiskImage[j].gameObject.SetActive(false);
							}

							// Set With tag abd trump suit
							if (resp.matchDetails[i].playersData[j].isWith)
							{
								currentScore.trumpSuitImage[j].gameObject.SetActive(true);
								currentScore.trumpSuitImage[j].sprite = currentScore.withTag;
							}
							else if (resp.matchDetails[i].playersData[j].isCallBidder)
							{
								if (resp.matchDetails[i].playersData[j].score > 0)
								{
									currentScore.playerScore[j].color = Color.green;
								}
								else
								{
									currentScore.playerScore[j].color = Color.red;
								}
								currentScore.trumpSuitImage[j].gameObject.SetActive(true);
								CardSuit cardSuit = GameManager.Instance.GetSuitByString(resp.matchDetails[i].playersData[j].trumpSuit);
								Sprite cardSuitImage = GameManager.Instance.GetSpriteForSuit(cardSuit);
								currentScore.trumpSuitImage[j].sprite = cardSuitImage;
							}
							else
							{
								currentScore.trumpSuitImage[j].gameObject.SetActive(false);
							}
						}
					}
				}
				else
				{
					noScoreText.gameObject.SetActive(true);
					scrollView.gameObject.SetActive(false);
				}
			}, (error, errorCode) =>
			{
				ScoreSheet resp = JsonUtility.FromJson<ScoreSheet>(error);
				Debug.Log("errorResponse:::::" + resp);
			});
		}

	}

	private void SetPlayerNames()
	{
		foreach (var player in playerNames)
		{
			player.text = "";
		}

		for (int i = 0; i < GameManager.Instance.players.Count; i++)
		{
			playerNames[i].text = GameManager.Instance.players[i].playerName;
		}
	}

	private void ClearContentHolder()
	{
		for (int i = 0; i < ContentHolder.childCount; i++)
		{
			Destroy(ContentHolder.GetChild(i).gameObject);
		}
	}

	private void SetScoreData()
	{
		if (GameManager.Instance.scoreHistory.Count > 0)
		{
			noScoreText.gameObject.SetActive(false);
			scrollView.gameObject.SetActive(true);

			for (int i = 0; i < GameManager.Instance.scoreHistory.Count; i++)
			{
				CurrentScoreManager currentScore = Instantiate(currentScoreManagerPrefab, ContentHolder);

				//Setting Card suite sprite on 14 to 18 rounds
				if (GameManager.Instance.scoreHistory[i].RoundNumber >= 14 && GameManager.Instance.scoreHistory[i].RoundNumber <= 18)
				{
					currentScore.CurrentRoundScoreText.gameObject.SetActive(false);
					CurrentTrump = GameManager.Instance.GetTrumpSuit();
					Debug.Log("Setting Current round Sprite @:: " + i + " of Score history");
					currentScore.CurrentRoundScoreSprite.sprite = GameManager.Instance.GetSpriteForSuit(GameManager.Instance.scoreHistory[i].cardSuit);
					currentScore.CurrentRoundScoreSprite.gameObject.SetActive(true);
				}
				else
				{
					currentScore.CurrentRoundScoreSprite.gameObject.SetActive(false);
					currentScore.CurrentRoundScoreText.text = GameManager.Instance.scoreHistory[i].RoundNumber.ToString();
					currentScore.CurrentRoundScoreText.gameObject.SetActive(true);
				}

				if (GameManager.Instance.scoreHistory[i].isAllPlayerLose)
				{
					currentScore.Line.SetActive(true);
				}
				else
				{
					currentScore.Line.SetActive(false);
				}

				if (GameManager.Instance.scoreHistory[i].DifferenceOfTricks > 0)
				{
					currentScore.DifferenceOfTricks.text = "+" + GameManager.Instance.scoreHistory[i].DifferenceOfTricks.ToString();
				}
				else
				{
					currentScore.DifferenceOfTricks.text = GameManager.Instance.scoreHistory[i].DifferenceOfTricks.ToString();
				}

				if (GameManager.Instance.scoreHistory[i].isQuadScore)
				{
					currentScore.DoubleScoreText.gameObject.SetActive(true);
					currentScore.DoubleScoreText.text = "x4";
				}
				else if (GameManager.Instance.scoreHistory[i].isDoubleScore)
				{
					currentScore.DoubleScoreText.gameObject.SetActive(true);
					currentScore.DoubleScoreText.text = "x2";
				}
				else
				{
					currentScore.DoubleScoreText.gameObject.SetActive(false);
				}

				int king = -1000;
				int kouz = 1000;
				for (int j = 0; j < GameManager.Instance.scoreHistory[i].playerData.Count; j++)
				{
					if (king < GameManager.Instance.scoreHistory[i].playerData[j].score)
					{
						king = GameManager.Instance.scoreHistory[i].playerData[j].score;
					}

					if (kouz > GameManager.Instance.scoreHistory[i].playerData[j].score)
					{
						kouz = GameManager.Instance.scoreHistory[i].playerData[j].score;
					}

				}

				for (int j = 0; j < GameManager.Instance.scoreHistory[i].playerData.Count; j++)
				{
					if (GameManager.Instance.scoreHistory[i].playerData[j].score == king)
					{
						currentScore.playerScore[j].color = new Color(255, 215, 0, 255);
					}
					else if (GameManager.Instance.scoreHistory[i].playerData[j].score == kouz)
					{
						currentScore.playerScore[j].color = Color.red;
					}
					else
					{
						currentScore.playerScore[j].color = Color.white;
					}

					if (GameManager.Instance.scoreHistory[i].playerData[j].estimatedTrickCount == -1)
					{
						currentScore.playerScore[j].text = GameManager.Instance.scoreHistory[i].playerData[j].score.ToString() + " (DC)";
					}
					else
					{
						currentScore.playerScore[j].text = GameManager.Instance.scoreHistory[i].playerData[j].score.ToString() + " (" + GameManager.Instance.scoreHistory[i].playerData[j].estimatedTrickCount + ")";
					}

					if (GameManager.Instance.scoreHistory[i].playerData[j].cardSuit == CardSuit.None)
					{
						if (GameManager.Instance.scoreHistory[i].playerData[j].isWith)
						{
							currentScore.trumpSuitImage[j].gameObject.SetActive(true);
							currentScore.trumpSuitImage[j].sprite = currentScore.withTag;
						}
						else
						{
							currentScore.trumpSuitImage[j].gameObject.SetActive(false);
						}
					}
					else
					{
						if (GameManager.Instance.scoreHistory[i].playerData[j].score > 0)
						{
							currentScore.playerScore[j].color = Color.green;
						}
						else
						{
							currentScore.playerScore[j].color = Color.red;
						}
						currentScore.trumpSuitImage[j].gameObject.SetActive(true);
						Sprite cardSuit = GameManager.Instance.GetSpriteForSuit(GameManager.Instance.scoreHistory[i].playerData[j].cardSuit);
						currentScore.trumpSuitImage[j].sprite = cardSuit;
					}

					if (GameManager.Instance.scoreHistory[i].playerData[j].isDoubleRisk)
					{
						currentScore.RiskOrDoubleRiskImage[j].gameObject.SetActive(true);
						currentScore.RiskOrDoubleRiskImage[j].sprite = currentScore.doubleRiskImage;
					}
					else if (GameManager.Instance.scoreHistory[i].playerData[j].isRisk)
					{
						currentScore.RiskOrDoubleRiskImage[j].gameObject.SetActive(true);
						currentScore.RiskOrDoubleRiskImage[j].sprite = currentScore.riskImage;
					}
					else
					{
						currentScore.RiskOrDoubleRiskImage[j].gameObject.SetActive(false);
					}
				}

			}
		}
		else
		{
			noScoreText.gameObject.SetActive(true);
			scrollView.gameObject.SetActive(false);
		}

	}

}

