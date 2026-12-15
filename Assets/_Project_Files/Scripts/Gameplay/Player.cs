using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public struct PlayerBidData
{
    public int trickCount;
    public CardSuit bidCardSuit;
    public int GetBidValue() => trickCount + (int)bidCardSuit;
};

public class Player : MonoBehaviour
{
    [Header("Player Variables")]
    public string playerName;
    public Sprite playerDP;
    public long coinsAmount;
    public string bid;
    private Card[] _cards;
    public bool isBot = false;
    public PlayerTags playerTag;
    public int currentRoundScore = 0;
    public int totalGameScore = 0;
    public int Xp = 10;
    public WinnerTags winnerTags;
    public int specialCardsCount = 0;
    public ResultTags resultTags;
    public string id;

    [Header("Player UI Elements")]
    public Image playerDpImage;
    public Text playerNameText;
    public Text totalGameScoreText;
    public Image border;
    public Text bidText;
    public Image tagImage;
    public GameObject tagHolder;
    public Image bidSuitImage;
    public GameObject bidSuitHolder;
    public GameObject avoidTagHolder;
    public GameObject riskTagHolder;
    public Image avoidImage;
    public Image riskImage;
    public Text point;
    public GameObject chat;
    public GameObject sound;
    public Image Gift;
    public Image playerBg;

    [Header("Trick Related")]
    public int currentTrickCount;
    public int estimatedTrickCount;
    public PlayerBidData bidData;

    [Header("Tags")]
    public bool isWith = false;
    public bool hasPassed = false;
    public bool isDashCall = false;
    public bool isCallBidder = false;
    public bool isAvoid = false;
    public bool isRisk = false;
    public bool isDoubleRisk = false;
    public bool hasEstimated = false;
    public bool isDash = false;

    public void SetPlayerName(string playerName)
    {
        this.playerName = playerName;

        //setting the UI
        playerNameText.text = playerName;
    }

    public void SetPlayerScoreText() => totalGameScoreText.text = totalGameScore.ToString();

    /// <summary>
    /// For updation of player's DP, we will have to fetch the image component of player, then we'll use the Image's Setsprite method to set the DP
    /// </summary>
    /// <returns></returns>
    public Image GetPlayerImage() => playerDpImage;

    /// <summary>
    /// To Get the player's cards
    /// </summary>
    /// <returns></returns>
    public Card[] GetPlayerCards() => _cards;

    public void SetTag(PlayerTags tag)
    {
        if (tag == PlayerTags.PASS)
        {
            bidSuitHolder.SetActive(false);
            bidData.trickCount = 0;
            bidData.bidCardSuit = CardSuit.None;
            bidText.text = currentTrickCount.ToString() + "/" + bidData.trickCount.ToString();
        }

        tagHolder.SetActive(true);
        playerTag = tag;
        tagImage.sprite = GameManager.Instance.GetTagImage(tag);
    }

    public string GetTrumpSuitID(CardSuit cardSuit)
    {
        if (cardSuit == CardSuit.Sans) return "sans";
        else if (cardSuit == CardSuit.Diamond) return "diamond";
        else if (cardSuit == CardSuit.Hearts) return "hearts";
        else if (cardSuit == CardSuit.Clubs) return "clubs";
        else if (cardSuit == CardSuit.Spades) return "spades";
        else return null;
    }

    public void ResetSpecialCardsCount() => specialCardsCount = 0;

    public void SetRiskTag()
    {
        if (isRisk)
        {
            riskTagHolder.SetActive(true);
            riskImage.sprite = GameManager.Instance.GetRiskSprite(true, false);
        }
        else if (isDoubleRisk)
        {
            riskTagHolder.SetActive(true);
            riskImage.sprite = GameManager.Instance.GetRiskSprite(false, true);
        }
    }

    public void SetAvoidTag()
    {
        if (isAvoid)
        {
            avoidTagHolder.SetActive(true);
        }
    }

    public void CloseTagUI() => tagHolder.SetActive(false);

    public void CloseAvoidOrRiskOrEstimatedTag()
    {
        isAvoid = false;
        isRisk = false;
        isDoubleRisk = false;
        hasEstimated = false;

        avoidTagHolder.SetActive(false);
        riskTagHolder.SetActive(false);
    }

    public void SetTrickUI()
    {
        bidText.text = currentTrickCount.ToString() + "/" + bidData.trickCount.ToString();
        bidSuitHolder.SetActive(true);
        bidSuitImage.sprite = GameManager.Instance.GetSpriteForSuit(bidData.bidCardSuit);
    }

    /// <summary>
    /// this is used for gameplay
    /// </summary>
    public void SetScoreUI() => bidText.text = currentTrickCount.ToString() + "/" + estimatedTrickCount.ToString();

    public void SetBidUI() => bidText.text = "0/" + bidData.trickCount.ToString();

    public void RemoveAllTags()
    {
        hasPassed = false;
        playerTag = PlayerTags.NONE;
        isDashCall = false;
        isWith = false;
        isCallBidder = false;
        isDash = false;
        CloseTagUI();
    }

    public void CloseTrickUI()
    {
        bidText.text = "";
        bidSuitHolder.SetActive(false);
        bidSuitImage.sprite = GameManager.Instance.GetSpriteForSuit(bidData.bidCardSuit);
    }

    public void CloseSuitHolderImage() => bidSuitImage.transform.parent.gameObject.SetActive(false);
}

[System.Serializable]
public enum PlayerTags
{
    NONE,
    WITH,
    DASH,
    PASS,
    CALL,
    DASH_CALL,
}

[System.Serializable]
public enum WinnerTags
{
    King,
    SubKing,
    SubKouz,
    Kouz
}

public enum ResultTags
{
    Winner,
    Loser
}


