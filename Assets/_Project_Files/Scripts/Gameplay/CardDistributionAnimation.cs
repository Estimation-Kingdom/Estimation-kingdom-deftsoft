using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CardDistributionAnimation : MonoBehaviour
{
	#region Instance

	public static CardDistributionAnimation instance;

	private void Awake()
	{
		if (instance == null)
			instance = this;
	}

	#endregion

	[SerializeField] private Transform _defaultPos;
	[SerializeField] private GameObject _mobileCard;
	[SerializeField] private float _speed;
	[SerializeField] private float _punchScaleValue;
	[SerializeField] private List<CardSkins> cardSkins = new List<CardSkins>();
	[SerializeField] private Image cardDistributorImage;

	[Header("0. Player 1  1. Player 2 and so on")]
	[SerializeField] private List<Transform> _playerPositions;
	[SerializeField] private List<GameObject> _playerCards;

	[SerializeField] private Transform playerCardArea;

	public IEnumerator AnimateDistribution()
	{
		//Selecting Card Skin
		foreach (CardSkins card in cardSkins)
		{
			if (card.skinId == GlobalVariables.cardSkin)
			{
				//defaultPos.GetComponent<Image>().sprite = card.CardSkin;
				//_mobileCard.GetComponent<Image>().sprite = card.CardSkin;
				//cardDistributorImage.sprite = card.CardSkin;
			}
		}

		GameManager.Instance.DifferenceText.text = string.Empty;
		GameManager.Instance.NotifyText.text = string.Empty;
		int temp = 0, myCardsIndex = 0;

		var offlineCards = GameManager.Instance.myCardsForOffline;
		var onlineCards = GameManager.Instance.myCardsForOnline;

		// we will make the card move from its default position to each player's position and if it reaches
		// the player 1's position, we will make a card's setActive true

		#region Offline Card Distribution
		if (GameInfo.gameMode == GameMode.offline)
		{
			//getting the card distributor info
			GameManager.Instance.GetCardDistributorInfo();
			GameManager.Instance.distributorText.text = GameManager.Instance.players[GameManager.Instance.cardDistributorIndex].playerName;


			for (int i = 0; i < 52; ++i)
			{
				AudioManager.instance.GameSoundAudioSource("CardDistribution", false);
				switch (temp)
				{
					case 0: //player 1
						_mobileCard.transform.DOPunchScale(new Vector3(_punchScaleValue, _punchScaleValue, _punchScaleValue), _speed);
						_mobileCard.transform.DOLocalMoveY(_playerPositions[0].localPosition.y, _speed).onComplete += () =>
						{
							_mobileCard.SetActive(false);
							_mobileCard.transform.DOLocalMoveY(_defaultPos.transform.localPosition.y, 0);
							_mobileCard.SetActive(true);

							offlineCards[myCardsIndex].gameObject.SetActive(true);
							myCardsIndex++;
						};
						break;
					case 1:
						_mobileCard.transform.DOPunchScale(new Vector3(_punchScaleValue, _punchScaleValue, _punchScaleValue), _speed);
						_mobileCard.transform.DOLocalMoveX(_playerPositions[1].localPosition.x, _speed).onComplete += () =>
						{
							_mobileCard.SetActive(false);
							_mobileCard.transform.DOLocalMoveX(_defaultPos.transform.localPosition.x, 0);
							_mobileCard.SetActive(true);
						};
						break;
					case 2:
						_mobileCard.transform.DOPunchScale(new Vector3(_punchScaleValue, _punchScaleValue, _punchScaleValue), _speed);
						_mobileCard.transform.DOLocalMoveY(_playerPositions[2].localPosition.y, _speed).onComplete += () =>
						{
							_mobileCard.SetActive(false);
							_mobileCard.transform.DOLocalMoveY(_defaultPos.transform.localPosition.y, 0);
							_mobileCard.SetActive(true);
						};
						break;
					case 3:
						_mobileCard.transform.DOPunchScale(new Vector3(_punchScaleValue, _punchScaleValue, _punchScaleValue), _speed);
						_mobileCard.transform.DOLocalMoveX(_playerPositions[3].localPosition.x, _speed).onComplete += () =>
						{
							_mobileCard.SetActive(false);
							_mobileCard.transform.DOLocalMoveX(_defaultPos.transform.localPosition.x, 0);
							_mobileCard.SetActive(true);
						};
						break;
				}

				temp++;
				temp = temp >= 4 ? 0 : temp;

				yield return new WaitForSeconds(_speed);
			}

			GameManager.Instance.nextTurn = GameManager.Instance.cardDistributor;

			AIHandler.Instance.CheckAIForAvoidOrRiskTag();
			GameManager.Instance.CheckPlayer1ForAvoidTag();


			AIHandler.Instance.PowerCardCount();

			if (BidManager.instance.IsColorRound)
			{
				if (GameManager.Instance.nextTurn == CurrentTurn.myTurn)
				{
					BidManager.instance.ActivateBidPanel(true);
				}
				else
				{
					//StartCoroutine(BidManager.instance.ColorRoundTurn());
					BidManager.instance.ColorRoundTurn();
				}
			}
			else
			{
				BidManager.instance.DashCallPopup();
			}

		}
		#endregion

		#region Online Card Distribution
		if (GameInfo.gameMode == GameMode.online)
		{
			GameManager.Instance.SetMyCardsInSpecificOrder(CardArrangement.instance.GetIsAscendingOrder(), false);
			foreach (Card card in GameManager.Instance.myCardsForOnline)
			{
				card.transform.SetParent(GameManager.Instance.myCardsHolder);
				card.transform.localPosition = Vector3.zero;
				card.transform.localScale = Vector3.one;
				Debug.Log(card.GetCardPower() + " Card Name : " + card.cardNumber + " " + card.suit);
			}
			for (int i = 0; i < 52; ++i)
			{
				AudioManager.instance.GameSoundAudioSource("CardDistribution", false);
				switch (temp)
				{
					case 0: //player 1
						_mobileCard.transform.DOPunchScale(new Vector3(_punchScaleValue, _punchScaleValue, _punchScaleValue), _speed);
						_mobileCard.transform.DOLocalMoveY(_playerPositions[0].localPosition.y, _speed).onComplete += () =>
						{
							if (GameState.CurrentScene == GameScene.UI_Scene) return;
							_mobileCard.SetActive(false);
							_mobileCard.transform.DOLocalMoveY(_defaultPos.transform.localPosition.y, 0);
							_mobileCard.SetActive(true);

							playerCardArea.GetComponent<HorizontalLayoutGroup>().enabled = false;
							var myCard = onlineCards[myCardsIndex];
							myCard.transform.localScale = new Vector3(1, 1, 1);
							myCard.gameObject.SetActive(true);
							myCardsIndex++;
							playerCardArea.GetComponent<HorizontalLayoutGroup>().enabled = true;
						};
						break;
					case 1:
						_mobileCard.transform.DOPunchScale(new Vector3(_punchScaleValue, _punchScaleValue, _punchScaleValue), _speed);
						_mobileCard.transform.DOLocalMoveX(_playerPositions[1].localPosition.x, _speed).onComplete += () =>
						{
							if (GameState.CurrentScene == GameScene.UI_Scene) return;
							_mobileCard.SetActive(false);
							_mobileCard.transform.DOLocalMoveX(_defaultPos.transform.localPosition.x, 0);
							_mobileCard.SetActive(true);
						};
						break;
					case 2:
						_mobileCard.transform.DOPunchScale(new Vector3(_punchScaleValue, _punchScaleValue, _punchScaleValue), _speed);
						_mobileCard.transform.DOLocalMoveY(_playerPositions[2].localPosition.y, _speed).onComplete += () =>
						{
							if (GameState.CurrentScene == GameScene.UI_Scene) return;
							_mobileCard.SetActive(false);
							_mobileCard.transform.DOLocalMoveY(_defaultPos.transform.localPosition.y, 0);
							_mobileCard.SetActive(true);
						};
						break;
					case 3:
						_mobileCard.transform.DOPunchScale(new Vector3(_punchScaleValue, _punchScaleValue, _punchScaleValue), _speed);
						_mobileCard.transform.DOLocalMoveX(_playerPositions[3].localPosition.x, _speed).onComplete += () =>
						{
							if (GameState.CurrentScene == GameScene.UI_Scene) return;
							_mobileCard.SetActive(false);
							_mobileCard.transform.DOLocalMoveX(_defaultPos.transform.localPosition.x, 0);
							_mobileCard.SetActive(true);
						};
						break;
				}

				temp++;
				temp = temp >= 4 ? 0 : temp;

				yield return new WaitForSeconds(_speed * 1.5f);
			}
		}
		else
		{
			Debug.Log("Game Mode is not online");
		}
		#endregion

		//this will return the power card count to the player's scripts
		this.gameObject.SetActive(false);
	}
	[Serializable]
	public class CardSkins
	{
		public string skinId;
		public Sprite CardSkin;
	}

}

