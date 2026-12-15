using deftsoft.socket.responses;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Card : MonoBehaviour, IPointerClickHandler
{
	public CardNumber cardNumber;

	public string cardName;

	public CardSuit suit;

	public Sprite cardSprite;

	public Sprite defaultCard;

	public int cardOrderValue;

	public void SetCardData(CardNumber cardNumber, string cardName, CardSuit suit, Sprite cardSprite, int cardOrderValue)
	{
		this.cardNumber = cardNumber;
		this.cardName = cardName;
		this.suit = suit;
		this.cardSprite = cardSprite;
		this.cardOrderValue = cardOrderValue;

		GetComponent<Image>().sprite = cardSprite;

	}

	public int GetCardPower() => (int)suit + (int)cardNumber;

	public void OnPointerClick(PointerEventData eventData)
	{
		if (GameManager.Instance.turnCompleted) return; // ⛔ Prevent card click if turn is over

		if (GameInfo.gameMode == GameMode.offline)
		{
			if (GameManager.Instance.isMyturn && GameManager.Instance.myCardsForOffline.Contains(this))
			{
				Debug.Log("It's my turn !");
				GameManager.Instance.PlayCard(this, CurrentTurn.myTurn);
			}
		}
		else if (GameInfo.gameMode == GameMode.online)
		{
			if (GameManager.Instance.isMyturn && GameManager.Instance.myCardsForOnline.Contains(this))
			{
				if (GameManager.Instance.tableCards.Count > 0)
				{
					var firstCardSuit = GameManager.Instance.myCardsForOnline.FindAll((card) => card.suit == GameManager.Instance.tableCards[0].suit);
					if (firstCardSuit.Count > 0)
					{
						if (this.suit == GameManager.Instance.tableCards[0].suit)
						{
							AudioManager.instance.GameSoundAudioSource("CardPlayed", false);
                            GameManager.Instance.isMyturn = false;
                            GameManager.Instance.PlayMyCard(this);
							
						}
						else
						{
							this.GetComponent<Image>().color = Color.red;
							HelperUtil.CallAfterDelay(() => this.GetComponent<Image>().color = Color.white, 0.1f);
						}
					}
					else
					{
						AudioManager.instance.GameSoundAudioSource("CardPlayed", false);
                        GameManager.Instance.isMyturn = false;
                        GameManager.Instance.PlayMyCard(this);
						
					}
				}
				else
				{
					AudioManager.instance.GameSoundAudioSource("CardPlayed", false);
                    GameManager.Instance.isMyturn = false;
                    GameManager.Instance.PlayMyCard(this);
					
				}

			}
		}
	}
}

public enum CardNumber
{
	Two,
	Three,
	Four,
	Five,
	Six,
	Seven,
	Eight,
	Nine,
	Ten,
	Jack,
	Queen,
	King,
	Ace,
}

public enum CardSuit
{
	None,
	Clubs,
	Diamond,
	Hearts,
	Spades,
	Sans,
}