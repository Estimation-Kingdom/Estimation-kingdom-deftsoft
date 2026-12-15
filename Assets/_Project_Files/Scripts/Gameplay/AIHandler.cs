using System.Collections.Generic;
using UnityEngine;

public class AIHandler : MonoBehaviour
{
    public static AIHandler Instance;

    public List<Card> player1Cards = new List<Card>();
    public List<Card> player2Cards = new List<Card>();
    public List<Card> player3Cards = new List<Card>();

    private Card card;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }

    public void onPlayAICard(CurrentTurn currentTurn)
    {
        List<Card> sortedListPlayer1 = new List<Card>(player1Cards);
        List<Card> sortedListPlayer2 = new List<Card>(player2Cards);
        List<Card> sortedListPlayer3 = new List<Card>(player3Cards);
        List<Card> cardOnTable = new List<Card>(GameManager.Instance.tableCards);

        //cards soretd by card value
        sortedListPlayer1.Sort((card1, card2) =>
        {
            return card2.GetCardPower().CompareTo(card1.GetCardPower());
        });

        sortedListPlayer2.Sort((card1, card2) =>
        {
            return card2.GetCardPower().CompareTo(card1.GetCardPower());
        });

        sortedListPlayer3.Sort((card1, card2) =>
        {
            return card2.GetCardPower().CompareTo(card1.GetCardPower());
        });

        cardOnTable.Sort((card1, card2) =>
        {
            return card2.GetCardPower().CompareTo(card1.GetCardPower());
        });


        if (currentTurn == CurrentTurn.AI2)
        {
            if (cardOnTable.Count > 0)
            {
                var firstCard = GameManager.Instance.tableCards[0];
                var cardToPlay = player1Cards.FindAll((card) => card.suit == firstCard.suit);
                if (cardToPlay.Count > 0)
                {
                    cardToPlay.Sort((card1, card2) =>
                    {
                        return card2.GetCardPower().CompareTo(card1.GetCardPower());
                    });

                    if (cardToPlay[0].GetCardPower() > cardOnTable[0].GetCardPower()) GameManager.Instance.PlayCard(cardToPlay[0], currentTurn);
                    else GameManager.Instance.PlayCard(cardToPlay[cardToPlay.Count - 1], currentTurn);
                }
                else
                {
                    var player1TrumpCards = sortedListPlayer1.FindAll((card) => card.suit == GameManager.Instance.GetTrumpSuit());
                    if (player1TrumpCards.Count > 0)
                    {
                        if (player1TrumpCards[0].GetCardPower() > cardOnTable[0].GetCardPower()) GameManager.Instance.PlayCard(player1TrumpCards[0], currentTurn);
                        else GameManager.Instance.PlayCard(player1TrumpCards[player1TrumpCards.Count - 1], currentTurn);
                    }
                    else
                    {
                        GameManager.Instance.PlayCard(sortedListPlayer1[sortedListPlayer1.Count - 1], currentTurn);
                    }
                }
            }
            else
            {
                var player1TrumpCards = sortedListPlayer1.FindAll((card) => card.suit == GameManager.Instance.GetTrumpSuit());
                if (player1TrumpCards.Count > 0)
                {
                    player1TrumpCards.Sort((card1, card2) =>
                    {
                        return card2.GetCardPower().CompareTo(card1.GetCardPower());
                    });

                    GameManager.Instance.PlayCard(player1TrumpCards[0], currentTurn);
                }
                else
                {
                    GameManager.Instance.PlayCard(sortedListPlayer1[sortedListPlayer1.Count - 1], currentTurn);
                }
            }

        }
        else if (currentTurn == CurrentTurn.AI3)
        {
            if (cardOnTable.Count > 0)
            {
                var firstCard = GameManager.Instance.tableCards[0];
                var cardToPlay = player2Cards.FindAll((card) => card.suit == firstCard.suit);
                if (cardToPlay.Count > 0)
                {
                    cardToPlay.Sort((card1, card2) =>
                    {
                        return card2.GetCardPower().CompareTo(card1.GetCardPower());
                    });

                    if (cardToPlay[0].GetCardPower() > cardOnTable[0].GetCardPower()) GameManager.Instance.PlayCard(cardToPlay[0], currentTurn);
                    else GameManager.Instance.PlayCard(cardToPlay[cardToPlay.Count - 1], currentTurn);
                }
                else
                {
                    var player2TrumpCards = sortedListPlayer2.FindAll((card) => card.suit == GameManager.Instance.GetTrumpSuit());
                    if (player2TrumpCards.Count > 0)
                    {
                        if (player2TrumpCards[0].GetCardPower() > cardOnTable[0].GetCardPower()) GameManager.Instance.PlayCard(player2TrumpCards[0], currentTurn);
                        else GameManager.Instance.PlayCard(player2TrumpCards[player2TrumpCards.Count - 1], currentTurn);
                    }
                    else
                    {
                        GameManager.Instance.PlayCard(sortedListPlayer2[sortedListPlayer2.Count - 1], currentTurn);
                    }
                }

            }
            else
            {
                var player2TrumpCards = sortedListPlayer2.FindAll((card) => card.suit == GameManager.Instance.GetTrumpSuit());
                if (player2TrumpCards.Count > 0)
                {
                    player2TrumpCards.Sort((card1, card2) =>
                    {
                        return card2.GetCardPower().CompareTo(card1.GetCardPower());
                    });

                    GameManager.Instance.PlayCard(player2TrumpCards[0], currentTurn);
                }
                else
                {
                    GameManager.Instance.PlayCard(sortedListPlayer2[sortedListPlayer2.Count - 1], currentTurn);
                }
            }
        }
        else if (currentTurn == CurrentTurn.AI4)
        {
            if (cardOnTable.Count > 0)
            {
                var firstCard = GameManager.Instance.tableCards[0];
                var cardToPlay = player3Cards.FindAll((card) => card.suit == firstCard.suit);
                if (cardToPlay.Count > 0)
                {
                    cardToPlay.Sort((card1, card2) =>
                    {
                        return card2.GetCardPower().CompareTo(card1.GetCardPower());
                    });

                    if (cardToPlay[0].GetCardPower() > cardOnTable[0].GetCardPower()) GameManager.Instance.PlayCard(cardToPlay[0], currentTurn);
                    else GameManager.Instance.PlayCard(cardToPlay[cardToPlay.Count - 1], currentTurn);
                }
                else
                {
                    var player3TrumpCards = sortedListPlayer3.FindAll((card) => card.suit == GameManager.Instance.GetTrumpSuit());
                    if (player3TrumpCards.Count > 0)
                    {
                        if (player3TrumpCards[0].GetCardPower() > cardOnTable[0].GetCardPower()) GameManager.Instance.PlayCard(player3TrumpCards[0], currentTurn);
                        else GameManager.Instance.PlayCard(player3TrumpCards[player3TrumpCards.Count - 1], currentTurn);
                    }
                    else
                    {
                        GameManager.Instance.PlayCard(sortedListPlayer3[sortedListPlayer3.Count - 1], currentTurn);
                    }
                }
            }
            else
            {
                var player3TrumpCards = sortedListPlayer3.FindAll((card) => card.suit == GameManager.Instance.GetTrumpSuit());
                if (player3TrumpCards.Count > 0)
                {
                    player3TrumpCards.Sort((card1, card2) =>
                    {
                        return card2.GetCardPower().CompareTo(card1.GetCardPower());
                    });

                    GameManager.Instance.PlayCard(player3TrumpCards[0], currentTurn);
                }
                else
                {
                    GameManager.Instance.PlayCard(sortedListPlayer3[sortedListPlayer3.Count - 1], currentTurn);
                }
            }
        }
    }

    public void CheckAIForAvoidOrRiskTag()
    {
        List<Player> players = GameManager.Instance.GetPlayerList();

        int spadeCountAI1 = 0;
        int clubCountAI1 = 0;
        int heartCountAI1 = 0;
        int diamondsCountAI1 = 0;

        for (int i = 0; i < player1Cards.Count; i++)
        {
            if (player1Cards[i].suit == CardSuit.Spades) spadeCountAI1++;
            else if (player1Cards[i].suit == CardSuit.Clubs) clubCountAI1++;
            else if (player1Cards[i].suit == CardSuit.Hearts) heartCountAI1++;
            else if (player1Cards[i].suit == CardSuit.Diamond) diamondsCountAI1++;
        }

        if (spadeCountAI1 <= 0 || clubCountAI1 <= 0 || heartCountAI1 <= 0 || diamondsCountAI1 <= 0)
        {
            //this means the player is avoid tagged
            players[1].isAvoid = true;
            players[1].SetAvoidTag();
        }

        int spadeCountAI2 = 0;
        int clubCountAI2 = 0;
        int heartCountAI2 = 0;
        int diamondsCountAI2 = 0;

        for (int i = 0; i < player2Cards.Count; i++)
        {
            if (player2Cards[i].suit == CardSuit.Spades) spadeCountAI2++;
            else if (player2Cards[i].suit == CardSuit.Clubs) clubCountAI2++;
            else if (player2Cards[i].suit == CardSuit.Hearts) heartCountAI2++;
            else if (player2Cards[i].suit == CardSuit.Diamond) diamondsCountAI2++;
        }

        if (spadeCountAI2 <= 0 || clubCountAI2 <= 0 || heartCountAI2 <= 0 || diamondsCountAI2 <= 0)
        {
            //this means the player is avoid tagged
            players[2].isAvoid = true;
            players[2].SetAvoidTag();
        }

        int spadeCountAI3 = 0;
        int clubCountAI3 = 0;
        int heartCountAI3 = 0;
        int diamondsCountAI3 = 0;

        for (int i = 0; i < player3Cards.Count; i++)
        {
            if (player3Cards[i].suit == CardSuit.Spades) spadeCountAI3++;
            else if (player3Cards[i].suit == CardSuit.Clubs) clubCountAI3++;
            else if (player3Cards[i].suit == CardSuit.Hearts) heartCountAI3++;
            else if (player3Cards[i].suit == CardSuit.Diamond) diamondsCountAI3++;
        }

        if (spadeCountAI3 <= 0 || clubCountAI3 <= 0 || heartCountAI3 <= 0 || diamondsCountAI3 <= 0)
        {
            //this means the player is avoid tagged
            players[3].isAvoid = true;
            players[3].SetRiskTag();
        }
    }

    public void onTimeFinish(CurrentTurn currentTurn)
    {
        List<Card> myCards = new List<Card>(GameManager.Instance.myCardsForOffline);
        List<Card> cardOnTable = new List<Card>(GameManager.Instance.tableCards);
        {
            if (cardOnTable.Count > 0)
            {
                var firstCard = GameManager.Instance.tableCards[0];
                var cardToPlay = myCards.FindAll((card) => card.suit == firstCard.suit);
                if (cardToPlay.Count > 0)
                {
                    cardToPlay.Sort((card1, card2) =>
                    {
                        return card2.GetCardPower().CompareTo(card1.GetCardPower());
                    });

                    if (cardToPlay[0].GetCardPower() > cardOnTable[0].GetCardPower()) GameManager.Instance.PlayCard(cardToPlay[0], currentTurn);
                    else GameManager.Instance.PlayCard(cardToPlay[cardToPlay.Count - 1], currentTurn);
                }
                else
                {
                    var myTrumpCards = myCards.FindAll((card) => card.suit == GameManager.Instance.GetTrumpSuit());
                    if (myTrumpCards.Count > 0)
                    {
                        myTrumpCards.Sort((card1, card2) =>
                        {
                            return card2.GetCardPower().CompareTo(card1.GetCardPower());
                        });
                        if (myTrumpCards[0].GetCardPower() > cardOnTable[0].GetCardPower()) GameManager.Instance.PlayCard(myTrumpCards[0], currentTurn);
                        else GameManager.Instance.PlayCard(myTrumpCards[myTrumpCards.Count - 1], currentTurn);
                    }
                    else
                    {
                        GameManager.Instance.PlayCard(myCards[Random.Range(0, myCards.Count)], currentTurn);
                    }
                }
            }
            else
            {
                GameManager.Instance.PlayCard(myCards[Random.Range(0, myCards.Count)], currentTurn);
            }
        }
    }

    #region POWER CARD COUNTER

    public void PowerCardCount()
    {
        var players = GameManager.Instance.GetPlayerList();

        foreach (Card card in player1Cards)
        {
            if (card.cardNumber == CardNumber.King || card.cardNumber == CardNumber.Queen || card.cardNumber == CardNumber.Ace)
            {
                players[1].specialCardsCount++;
            }
        }


        foreach (Card card in player2Cards)
        {
            if (card.cardNumber == CardNumber.King || card.cardNumber == CardNumber.Queen || card.cardNumber == CardNumber.Ace)
            {
                players[2].specialCardsCount++;
            }
        }

        foreach (Card card in player3Cards)
        {
            if (card.cardNumber == CardNumber.King || card.cardNumber == CardNumber.Queen || card.cardNumber == CardNumber.Ace)
            {
                players[3].specialCardsCount++;
            }
        }

        if(players[1].specialCardsCount <4 && players[3].specialCardsCount < 4 && players[2].specialCardsCount < 4)
        {
            int number = Random.Range(1, 4);
            players[number].specialCardsCount = 4;
        }

    }
    #endregion
}
