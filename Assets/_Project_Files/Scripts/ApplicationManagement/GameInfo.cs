using System;
using System.Collections.Generic;
using UnityEngine;

public static class PlayerState
{
    public static string Id;
    //public static string countryCode;
    public static string phone;
    public static string countryCode;
    public static bool phoneVerified;
    public static string email;
    public static bool emailVerified;
    public static string userName;
    public static string name;
    public static DateTime dob;
    public static string image;
    public static string avatarId;
    public static string country;
    public static int coins;
    public static int diamonds;
    public static int redDiamonds;
    public static int yellowDiamonds;
    public static int blueDiamonds;
    public static int xp;
    public static int notificationCount;
    public static string imageType;
    public static int badge;
    public static bool isSubscribed;
    public static string cardSkinId;

    public static List<ShopInfo> shopData = new List<ShopInfo>();

    public static GameLanguage gameLanguage
    {
        get
        {
            return (GameLanguage)PlayerPrefs.GetInt(SavePointsKey.GameLanguage, 0);
        }
        set
        {
            PlayerPrefs.SetInt(SavePointsKey.GameLanguage, (int)value);
        }
    }

    public static LoginType loginType
    {
        get
        {
            return (LoginType)PlayerPrefs.GetInt(SavePointsKey.LoginType, 0);
        }
        set
        {
            PlayerPrefs.SetInt(SavePointsKey.LoginType, (int)value);
        }
    }

    public static void Reset()
    {
        Id = string.Empty;
        countryCode = string.Empty;
        phone = string.Empty;
        phoneVerified = false;
        email = string.Empty;
        emailVerified = false;
        userName = string.Empty;
        name = string.Empty;
        dob = DateTime.MinValue;
        image = string.Empty;
        avatarId = string.Empty;
        country = string.Empty;
        coins = 0;
        diamonds = 0;
        yellowDiamonds = 0;
        redDiamonds = 0;
        blueDiamonds = 0;
        xp = 0;
        imageType = string.Empty;
    }
}

public static class GameInfo
{
    public static string matchID;
    public static GameMode gameMode = GameMode.offline;
    public static GameType gameType = GameType.none;
    public static GameScene gameScene = GameScene.None;
    public static TableType tableType = TableType.None;

    public static int coins = 0;
    public static int redDiamond = 0;
    public static int yellowDiamond = 0;
    public static int blueDiamond = 0;
}

public static class GameState
{
    public static bool isInternetConnected = false;

    public static GameScene CurrentScene
    {
        get
        {
            if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == SceneName.GameInit) return GameScene.Init;
            else if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == SceneName.UI) return GameScene.UI_Scene;
            else if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == SceneName.Game) return GameScene.GamePlay;
            else return GameScene.None;
        }
    }

    public static void ResetMembers()
    {

    }
}

public static class CardEssentials
{
    public static CardSuite GetCardSuite(string id)
    {
        return id[0].ToString().ToLower() switch
        {
            "d" => CardSuite.diamond,
            "c" => CardSuite.club,
            "s" => CardSuite.spades,
            "h" => CardSuite.hearts,
            _ => CardSuite.none,
        };
    }
}

public class ShopInfo
{
	public string _id;
	public string itemType;
	public string name;
	public int coins;
    public int count;
	public bool isPurchase;
}

public enum UserDetailsType
{
    none,
    friends,
    blockedUsers,
    gameRequests
}

public enum GameMode
{
    none,
    offline,
    online
}

public enum GameType
{
    none,
    random,
    playWithFriends,
}

public enum CardSuite
{
    none,
    diamond,
    club,
    spades,
    hearts
}

public enum GameScene
{
    None,
    Init,
    UI_Scene,
    GamePlay
}

public enum ApplicationStatus
{
    None,
    Minimized,
    Maximized
}

public enum LoginType
{
    None,
    email,
    guest
}

public enum GameLanguage
{
    English,
    Swahili
}

public enum ScreenToOpen
{
    home,
    tournamentFixture,
    tournamentMatchmaking,
    notification
}

public enum TableType
{
    None,
    BurjKhalifa,
    StatueOfLiberty,
    BigBen,
    EiffelTower,
    Colosseum,
    TajMahal,
    Pyramid,
    DiamondTable,
    RedDiamond,
    BlueDiamond,
    YellowDiamond
}