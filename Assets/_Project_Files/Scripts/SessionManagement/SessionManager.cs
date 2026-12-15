using apiResponses;
using CustomWebSocketSharp;

//using fbg;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngineInternal.XR.WSA;

public class SessionManager : MonoBehaviour
{
    public static SessionManager Instance { get; private set; }

    public ApiConfig apiConfig;

    /// <summary>
    /// Backend security key to be added in prefix of the access token(example: bearer)
    /// </summary>
    public string backendSecurityKey;

    /// <summary>
    /// Backend header key to send access token
    /// </summary>
    public string headerKey;
    public string languageKey;

    //Social login
    public bool isGoogleLoggedIn = false;
    public bool isFBLoggedIn = false;
    public bool isAppleLoggedIn = false;

    // Shop Item Count Value TMP_Texts
    public int FlowersICV;
    public int JuiceICV;
    public int CofeeICV;
    public int SodaICV;
    public int WaterICV;
    public int Throw_EggsICV;
    public int Throw_TomatoesICV;
    public int Water_SplashICV;
    public int Gun_ShotICV;
    public int Bomb_ExplosionICV;
    public int Audio_1ICV;
    public int Audio_2ICV;
    public int Audio_3ICV;
    public int Audio_4ICV;
    public int Audio_5ICV;
    public int Audio_6ICV;
    public int Audio_7ICV;
    public int Audio_8ICV;
    public int Audio_9ICV;
    public int Audio_10ICV;
    public int Audio_11ICV;
    public int Audio_12ICV;
    public int Audio_13ICV;
    public int Audio_14ICV;
    public int Audio_15ICV;
    public int NotificationCount;



    // Custom varibales used for displaying item count in send Gift PopUp
    public bool isMyProfilePanelActive;
    public bool isNoValidDataSetForLoading;


    #region

    public static string Root_URL_LogInWithEmail = "/user/login-with-email";
    private const string Root_URL_SocialSignIn = "/user/social-sign-in";
    private const string Root_URL_Signup = "/user/sign-up";
    private const string Root_URL_Profile = "profile";
    private const string Root_URL_Logout = "/user/logout";
    private const string Root_URL_ForgotPassword = "/user/forgot-password";
    private const string Root_URL_VerifyForgotPasswordOtp = "/user/verify-forgot-password-otp";
    private const string Root_URL_ResetPassword = "/user/reset-password";
    private const string Root_URL_ChangePassword = "/user/change-password";
    private const string Root_URL_DeleteAccount = "/user/delete-account";
    private const string Root_URL_CreateProfile = "/user/create-profile";
    private const string Root_URL_UpdateProfile = "/user/update-profile";
    private const string Root_URL_VerifyPhone = "/user/verify-phone";
    private const string Root_URL_GetProfile = "/user/profile";
    private const string Root_URL_LeaderboardPost = "/user/leaderboard";
    private const string Root_URL_Verification = "user/sendEmailVerification";
    private const string Root_URL_Phone = "user/verify-phone";
    private const string Root_URL_SendFriendRequest = "/friend/send-request"; // "Root_URL_SendFriendRequest"  + /664dda24486f8890f9b148e3
    private const string Root_URL_CancelFriendRequest = "/friend/cancel-request"; // "Root_URL_CancelFriendRequest"  + /664dda24486f8890f9b148e3
    private const string Root_URL_UnFriendRequest = "/friend/unfriend"; // "Root_URL_UnFriendRequest"  + /664dda24486f8890f9b148e3
    private const string Root_URL_AcceptFriendRequest = "/friend/accept-request"; // "Root_URL_AcceptFriendRequest"  + /664dda24486f8890f9b148e3
    private const string Root_URL_RejectFriendRequest = "/friend/reject-request"; // "Root_URL_RejectFriendRequest"  + /664dda24486f8890f9b148e3
    private const string Root_URL_SearchUsers = "/friend/search-user"; // "Root_URL_RejectFriendRequest"  + /664dda24486f8890f9b148e3
    private const string Root_URL_FriendList = "/friend/list"; // "Root_URL_RejectFriendRequest"  + /664dda24486f8890f9b148e3
    private const string Root_URL_NotificationList = "/user/notificationList";

    #endregion


    public static string SessionKey
    {
        get
        {
#if UNITY_STANDALONE_WIN
			return PlayerPrefs.GetString(HelperUtil.GetApplicationRootFolderName() + "_token", string.Empty);
#endif
            return PlayerPrefs.GetString("token", string.Empty);
        }
    }

    public static string languageCode => PlayerPrefs.GetString("language", string.Empty);

    private void Awake()
    {
        // Check if instance already exists and if so, whether it's this one
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Makes the object not be destroyed automatically when loading a new scene
        }
        else
        {
            Destroy(gameObject); // Ensures there are no duplicate instances
        }

    }
    //Custom start method made for testing purposes
    private void Start()
    {
        //GetShopInfo();
    }

    private void SendRequest(string endpoint, Dictionary<string, object> parameters, Action<string, int> onSuccess, Action<string, int> onError)
    {
        string url = apiConfig.GetFullUrl(endpoint);

        //post api
        if (parameters != null)
        {
            WWWForm form = new WWWForm();
            foreach (var param in parameters)
            {
                if (string.IsNullOrEmpty(param.Key) || param.Value is null)
                {
                    UnityEngine.Debug.Log("In valid data not set in form:: " + param.Key);
                    continue;
                }
                if (param.Value is string)
                {
                    form.AddField(param.Key, (string)param.Value);
                }
                else if (param.Value is int)
                {
                    form.AddField(param.Key, (int)param.Value);
                }
                else if (param.Value is byte[])
                {
                    form.AddBinaryData(param.Key, (byte[])param.Value);
                }
                //else
                //{
                //    Debug.LogError("Error: You are trying to send invalid data into the API request.");
                //    return;
                //}
            }

            UnityWebRequest request = UnityWebRequest.Post(url, form);

            if (!string.IsNullOrEmpty(SessionKey)) request.SetRequestHeader(headerKey, SessionKey);
            // Set the language header
            if (!string.IsNullOrEmpty(languageCode)) request.SetRequestHeader(languageKey, languageCode);

            AsyncOperation asyncOp = request.SendWebRequest();

            asyncOp.completed += operation =>
            {
                if (request.result == UnityWebRequest.Result.Success)
                {
                    onSuccess?.Invoke(request.downloadHandler.text, (int)request.responseCode);
                }
                else
                {
                    onError?.Invoke(request.downloadHandler.text, (int)request.responseCode);
                }
            };
        }
        else  //get api
        {
            UnityWebRequest request = UnityWebRequest.Get(url);

            if (!string.IsNullOrEmpty(SessionKey)) request.SetRequestHeader(headerKey, SessionKey);
            if (!string.IsNullOrEmpty(languageCode)) request.SetRequestHeader(languageKey, languageCode);

            AsyncOperation asyncOp = request.SendWebRequest();

            asyncOp.completed += operation =>
            {
                if (request.result == UnityWebRequest.Result.Success)
                {
                    if (request.responseCode.ToString() == "200") onSuccess?.Invoke(request.downloadHandler.text, (int)request.responseCode);
                    else onError?.Invoke(request.downloadHandler.text, (int)request.responseCode);
                }
                else
                {
                    BaseResponse baseResponse = JsonUtility.FromJson<BaseResponse>(request.downloadHandler.text);
                    if ((int)request.responseCode == 401)
                    {
                        PlayerPrefs.SetString("token", string.Empty);
                    }
                    /*else if ((int)request.responseCode == 400)
                    {
                        HelperUtil.ShowMessage(baseResponse.message, SpriteName.Error, new MessageActionData(), false, true);
                    }*/
                    else onError?.Invoke(request.downloadHandler.text, (int)request.responseCode);
                    //onError?.Invoke(request.downloadHandler.text, (int)request.responseCode);
                }
            };
        }
    }

    private void SendJsonData(string endpoint, string jsonData, Action<string, int> onSuccess, Action<string, int> onError)
    {
        string url = apiConfig.GetFullUrl(endpoint);

        if (!string.IsNullOrEmpty(jsonData))
        {
            var byteData = Encoding.UTF8.GetBytes(jsonData);
            UnityWebRequest request = UnityWebRequest.PostWwwForm(url, jsonData);

            if (!string.IsNullOrEmpty(SessionKey)) request.SetRequestHeader(headerKey, SessionKey);
            if (!string.IsNullOrEmpty(languageCode)) request.SetRequestHeader(languageKey, languageCode);

            request.uploadHandler = new UploadHandlerRaw(byteData);
            request.SetRequestHeader("accept", "application/json");
            request.SetRequestHeader("Content-Type", "application/json");

            AsyncOperation asyncOp = request.SendWebRequest();

            asyncOp.completed += operation =>
            {
                if (request.result == UnityWebRequest.Result.Success)
                {
                    onSuccess?.Invoke(request.downloadHandler.text, (int)request.responseCode);
                }
                else
                {
                    onError?.Invoke(request.downloadHandler.text, (int)request.responseCode);
                }
            };
        }
    }

    #region Session Functions

    public void Login(Dictionary<string, object> parameters, Action<string, int> onSuccess, Action<string, int> onError)
    {
        SendRequest("user/login-with-email", parameters, onSuccess, onError);
    }

    public static string GetSessionToken() => PlayerPrefs.GetString("token");

    public static void SaveSession(string token)
    {
        PlayerPrefs.SetString("token", token);
#if UNITY_STANDALONE_WIN
		PlayerPrefs.SetString(HelperUtil.GetApplicationRootFolderName() + "_token", token);
#endif
    }

    public static void DeleteSession()
    {
        PlayerPrefs.SetString("token", string.Empty);
#if UNITY_STANDALONE_WIN
		PlayerPrefs.SetString(HelperUtil.GetApplicationRootFolderName() + "_token", string.Empty);
#endif
    }

    public void SocialLogin(Dictionary<string, object> parameters, Action<string, int> onSuccess, Action<string, int> onError)
    {
        SendRequest("user/social-sign-in", parameters, onSuccess, onError);
    }

    public void SignUp(Dictionary<string, object> parameters, Action<string, int> onSuccess, Action<string, int> onError)
    {
        SendRequest("user/sign-up", parameters, onSuccess, onError);
    }

    public void CreateNewProfile(Dictionary<string, object> parameters, Action<string, int> onSuccess, Action<string, int> onError)
    {
        SendRequest("user/create-profile", parameters, onSuccess, onError);
    }

    public void GetProfile(Action<string, int> onSuccess, Action<string, int> onError)
    {
        SendRequest("user/profile", null, onSuccess, onError);
    }

    public void LogOut(Action<string, int> onSuccess, Action<string, int> onError)
    {
        SendRequest("user/logout", null, onSuccess, onError);
    }

    public void ForgotPassword(Dictionary<string, object> parameters, Action<string, int> onSuccess, Action<string, int> onError)
    {
        SendRequest("user/forgot-password", parameters, onSuccess, onError);
    }

    public void VerifyForgotPassword(Dictionary<string, object> parameters, Action<string, int> onSuccess, Action<string, int> onError)
    {
        SendRequest("user/verify-forgot-password-otp", parameters, onSuccess, onError);
    }

    public void RestorePassword(Dictionary<string, object> parameters, Action<string, int> onSuccess, Action<string, int> onError)
    {
        SendRequest("user/reset-password", parameters, onSuccess, onError);
    }

    public void UpdateProfile(Dictionary<string, object> parameters, Action<string, int> onSuccess, Action<string, int> onError)
    {
        SendRequest("user/update-profile", parameters, onSuccess, onError);
    }

    public void UpdateRewards(Dictionary<string, object> parameters, Action<string, int> onSuccess, Action<string, int> onError)
    {
        SendRequest("user/update-rewards", parameters, onSuccess, onError);
    }

    public void CreateRoom(Dictionary<string, object> parameters, Action<string, int> onSuccess, Action<string, int> onError)
    {
        SendRequest("user/createRoom", parameters, onSuccess, onError);
    }

    public void SendInvitation(string json, Action<string, int> onSuccess, Action<string, int> onError)
    {
        SendJsonData("user/sendInvitation", json, onSuccess, onError);
    }

    public void ScoreSheetData(Dictionary<string, object> parameters, Action<string, int> onSuccess, Action<string, int> onError)
    {
        SendRequest("user/scoreSheet", parameters, onSuccess, onError);
    }

    public void SendChat(Dictionary<string, object> parameters, Action<string, int> onSuccess, Action<string, int> onError)
    {
        SendRequest("user/sendMessageForPlayer", parameters, onSuccess, onError);
    }

    public void SendAction(Dictionary<string, object> parameters, Action<string, int> onSuccess, Action<string, int> onError)
    {
        SendRequest("user/sendActionForMatchPlayer", parameters, onSuccess, onError);
    }

    public void BuyItemsFromShop(Dictionary<string, object> parameters, Action<string, int> onSuccess, Action<string, int> onError)
    {
        SendRequest("user/purchaseShopItem", parameters, onSuccess, onError);
    }

    public void GetShopData(Action<string, int> onSuccess, Action<string, int> onError)
    {
        SendRequest("user/shopItemList", null, onSuccess, onError);
    }

    public void BuyCoinsFromShop(Dictionary<string, object> parameters, Action<string, int> onSuccess, Action<string, int> onError)
    {
        SendRequest("user/purchaseCoins", parameters, onSuccess, onError);
    }

    public void ActivateSubscription(Dictionary<string, object> parameters, Action<string, int> onSuccess, Action<string, int> onError)
    {
        SendRequest("user/purchaseSubscription", parameters, onSuccess, onError);
    }

    public void GetPlayerStatistics(Action<string, int> onSuccess, Action<string, int> onError)
    {
        SendRequest("user/player-stats", null, onSuccess, onError);
    }

    public void DeleteAccount(Dictionary<string, object> parameters, Action<string, int> onSuccess, Action<string, int> onError)
    {
        UnityEngine.Debug.Log(Root_URL_DeleteAccount);
        SendRequest(Root_URL_DeleteAccount, parameters, onSuccess, onError);
    }

    public void ChangePassword(Dictionary<string, object> parameters, Action<string, int> onSuccess, Action<string, int> onError)
    {
        UnityEngine.Debug.Log(Root_URL_ChangePassword);
        SendRequest(Root_URL_ChangePassword, parameters, onSuccess, onError);
    }

    public void LeaderboardPost(Dictionary<string, object> parameters, Action<string, int> onSuccess, Action<string, int> onError)
    {
        UnityEngine.Debug.Log(Root_URL_LeaderboardPost);
        SendRequest(Root_URL_LeaderboardPost, parameters, onSuccess, onError);
    }

    public void GetUsersPost(Dictionary<string, object> parameters, Action<string, int> onSuccess, Action<string, int> onError)
    {
        UnityEngine.Debug.Log(Root_URL_SearchUsers);
        SendRequest(Root_URL_SearchUsers, parameters, onSuccess, onError);

    }

    public void AddFriend(string userid, Action<string, int> onSuccess, Action<string, int> onError)
    {
        UnityEngine.Debug.Log(Root_URL_SendFriendRequest + "/" + userid);
        SendRequest(Root_URL_SendFriendRequest + "/" + userid, null, onSuccess, onError);
    }

    public void UnSendFriendRequest(string userid, Action<string, int> onSuccess, Action<string, int> onError)
    {
        UnityEngine.Debug.Log(Root_URL_CancelFriendRequest + "/" + userid);
        SendRequest(Root_URL_CancelFriendRequest + "/" + userid, null, onSuccess, onError);
    }

    public void MyFriendsRequest(Dictionary<string, object> parameters, Action<string, int> onSuccess, Action<string, int> onError)
    {
        UnityEngine.Debug.Log(Root_URL_FriendList);
        SendRequest(Root_URL_FriendList, parameters, onSuccess, onError);
    }

    public void FriendsRequest(Dictionary<string, object> parameters, Action<string, int> onSuccess, Action<string, int> onError)
    {
        UnityEngine.Debug.Log(Root_URL_FriendList);
        SendRequest(Root_URL_FriendList, parameters, onSuccess, onError);
    }

    public void UnFriend(string userid, Action<string, int> onSuccess, Action<string, int> onError)
    {
        UnityEngine.Debug.Log(Root_URL_UnFriendRequest + "/" + userid);
        SendRequest(Root_URL_UnFriendRequest + "/" + userid, null, onSuccess, onError);
    }

    public void AcceptFriend(string userid, Action<string, int> onSuccess, Action<string, int> onError)
    {
        UnityEngine.Debug.Log(Root_URL_AcceptFriendRequest + "/" + userid);
        SendRequest(Root_URL_AcceptFriendRequest + "/" + userid, null, onSuccess, onError);
    }

    public void RejectFriend(string userid, Action<string, int> onSuccess, Action<string, int> onError)
    {
        UnityEngine.Debug.Log(Root_URL_RejectFriendRequest + "/" + userid);
        SendRequest(Root_URL_RejectFriendRequest + "/" + userid, null, onSuccess, onError);
    }

    public void VerificationOfMobileAndEmail(Dictionary<string, object> parameters, Action<string, int> onSuccess, Action<string, int> onError)
    {
        UnityEngine.Debug.Log(Root_URL_Verification);
        SendRequest(Root_URL_Verification, parameters, onSuccess, onError);
    }

    public void VerifiyPhone(Dictionary<string, object> parameters, Action<string, int> onSuccess, Action<string, int> onError)
    {
        UnityEngine.Debug.Log(Root_URL_Phone);
        SendRequest(Root_URL_Phone, parameters, onSuccess, onError);
    }
    public void GetNotificationList(Dictionary<string, object> parameters, Action<string, int> onSuccess, Action<string, int> onError)
    {
        UnityEngine.Debug.Log(Root_URL_NotificationList);
        SendRequest(Root_URL_NotificationList, parameters, onSuccess, onError);
    }
    #endregion

    #region GETUSERDATA



    /// <summary>
    /// Gets the user's profile and saves it to playerstate class
    /// </summary>
    /// <param name="onComplete"></param>
    public void GetUserProfile(Action onComplete)
    {
        GetProfile(onSuccess: (response, responseCode) =>
        {
            GetProfile profileResponse = JsonUtility.FromJson<GetProfile>(response);
            PlayerState.userName = profileResponse.data.userName;
            PlayerState.coins = profileResponse.data.coins;
            PlayerState.diamonds = profileResponse.data.diamonds;
            PlayerState.blueDiamonds = profileResponse.data.blueDiamond;
            PlayerState.redDiamonds = profileResponse.data.redDiamond;
            PlayerState.yellowDiamonds = profileResponse.data.yellowDiamond;
            PlayerState.xp = profileResponse.data.xp;
            PlayerState.country = profileResponse.data.country;
            PlayerState.countryCode = profileResponse.data.countryCode;
            PlayerState.Id = profileResponse.data._id;
            PlayerState.avatarId = profileResponse.data.avatarId;
            PlayerState.image = profileResponse.data.image;
            PlayerState.phone = profileResponse.data.phone;
            PlayerState.phoneVerified = profileResponse.data.phoneVerified;

            Debug.Log("<color=yellow>Phone Verified after GetProfile ::: </color>" + profileResponse.data.phoneVerified);

            PlayerState.email = profileResponse.data.email;
            PlayerState.emailVerified = profileResponse.data.emailVerified;
            PlayerState.dob = profileResponse.data.dob;
            PlayerState.name = profileResponse.data.name;
            PlayerState.imageType = profileResponse.data.imageType;
            PlayerState.badge = profileResponse.data.badge;
            PlayerState.isSubscribed = profileResponse.data.isSubscribed;
            PlayerState.notificationCount = profileResponse.data.notificationCount;
            NotificationCount = profileResponse.data.notificationCount;

            //This is my custom code
            if (isMyProfilePanelActive)
            {
                if(PlayerState.phone!=string.Empty)
                {
                    if (PlayerState.phoneVerified == false)
                    {
                        PlayerState.phoneVerified = false;
                        UIManager.Instance.GetImage(UI_Library.Image, UI_Library.PNumberVerified_image_Path).sprite = FindObjectOfType<MyProfileUI>().notVerifiedIcon;
                        UIManager.Instance.GetButton(UI_Library.Image, UI_Library.PNumberVerified_image_Path).interactable = true;
                        if (OTPHolder.instance != null)
                        {
                            OTPHolder.instance.FalsingIsPhoneActuallyVerifiedBool();
                        }
                    }
                    else
                    {
                        PlayerState.phoneVerified = true;
                        UIManager.Instance.GetImage(UI_Library.Image, UI_Library.PNumberVerified_image_Path).sprite = FindObjectOfType<MyProfileUI>().verifiedIcon;
                        UIManager.Instance.GetButton(UI_Library.Image, UI_Library.PNumberVerified_image_Path).interactable = false;
                    }
                }
                else if(PlayerState.phone==string.Empty)
                {
                    PlayerState.phoneVerified=false;
                    UIManager.Instance.GetImage(UI_Library.Image, UI_Library.PNumberVerified_image_Path).sprite = FindObjectOfType<MyProfileUI>().notVerifiedIcon;
                    UIManager.Instance.GetButton(UI_Library.Image, UI_Library.PNumberVerified_image_Path).interactable = false;
                    if(OTPHolder.instance!=null)
                    {
                        OTPHolder.instance.FalsingIsPhoneActuallyVerifiedBool();
                    }
                    
                    Debug.Log("Phone number was empty");

                }
                
            }
            if(NotificationCount>0)
            {
                Debug.Log("<Color=green>New NOTIFICATION RECIEVED</color>");
                UI_Handler.Instance.ShowingRedNotificationBadge();
            }
            else if(NotificationCount==0)
            {
                Debug.Log("<Color=cyan>No New NOTIFICATIONS RECIEVED</color>");
                UI_Handler.Instance.DisablingRedNotificationBadge();
            }

            if(!PlayerState.userName.IsNullOrEmpty())
            {
                SaveUserInfoInFile();
                Debug.Log("Load file has saved data as data was valid");
                isNoValidDataSetForLoading = false;
            }
            else
            {
                Debug.Log("Load file has NOT saved data as data was Invalid");
                isNoValidDataSetForLoading = true;
            }
            

            UnityEngine.Debug.Log("email " + PlayerState.email);

            GetShopInfo();

            HelperUtil.CallAfterDelay(() =>
            {
                if (UIManager.Instance != null)
                {
                    UIManager.Instance.GetText(UI_Library.Text, UI_Library.HomeProfile_XPScore_Text_Path).text = string.Empty;
                    UIManager.Instance.SetTextContent(UI_Library.Text, UI_Library.HomeProfile_Coins_text_Path, PlayerState.coins.ToString());
                    //UIManager.Instance.SetTextContent(UI_Library.Text, UI_Library.HomeProfile_Diamonds_text_Path, PlayerState.diamonds.ToString());
                    UIManager.Instance.SetTextContent(UI_Library.Text, UI_Library.HomeProfile_BlueDiamonds_text_Path, PlayerState.blueDiamonds.ToString());
                    UIManager.Instance.SetTextContent(UI_Library.Text, UI_Library.HomeProfile_RedDiamonds_text_Path, PlayerState.redDiamonds.ToString());
                    UIManager.Instance.SetTextContent(UI_Library.Text, UI_Library.HomeProfile_YellowDiamonds_text_Path, PlayerState.yellowDiamonds.ToString());
                    UIManager.Instance.GetText(UI_Library.Text, UI_Library.HomeProfile_XPScore_Text_Path).text = profileResponse.data.xp.ToString();

                    UIManager.Instance.GetButton(UI_Library.Button, UI_Library.VIP_button_Path).interactable = !PlayerState.isSubscribed;

                    UIManager.Instance.SetCountryImage(HelperUtil.GameLibrary.GetFlagSprite(PlayerState.country));
                }

                if (GameInfo.gameScene == GameScene.UI_Scene)
                {
                    BadgesManager.instance.MangerBadgesAtMainuMenu(PlayerState.badge);
                    BadgesManager.instance.MangerBadgesAtProfile(PlayerState.badge);
                }


                UnityEngine.Debug.Log("GetProfile" + response);
                //onComplete?.Invoke();
                if (onComplete != null)
                {
                    onComplete.Invoke();
                }

            }, 1f);

        }
        , onError: (errorResponse, errorCode) =>
        {
            ErrorResponse error = JsonUtility.FromJson<ErrorResponse>(errorResponse);
            UnityEngine.Debug.Log("Session Key:::::" + SessionKey);

            if (InternetManager.Instance.IsInternetAvailable())
            {
                //user has logged in, it's just the internet has gone off
                UIManager.Instance.DeactivatePanel(UI_Library.Panel, UI_Library.Loading_Panel_Path);
                UIManager.Instance.DeactivatePanel(UI_Library.Panel, UI_Library.MainMenu_Panel_Path);
                UIManager.Instance.DeactivateAllPanels();
                UIManager.Instance.ActivatePanel(UI_Library.Panel, UI_Library.Login_Panel_Path);
            }
            else
            {
                LoadUserInfoFromFile();
                Debug.Log("baka this is proof that user info was loaded from the file itself");
                UIManager.Instance.DeactivateAllPanels();
                UIManager.Instance.DeactivatePanel(UI_Library.Panel, UI_Library.Login_Panel_Path);
                UIManager.Instance.DeactivatePanel(UI_Library.Panel, UI_Library.Loading_Panel_Path);
                UIManager.Instance.ActivatePanel(UI_Library.Panel, UI_Library.MainMenu_Panel_Path);
            }

            if (InternetManager.Instance.IsInternetAvailable())
            {
                if (error != null)
                {
                    UnityEngine.Debug.Log(error?.message);
                }
            }
        });
    }


    // Below functions access modifier has been changed to public from private
    public void GetShopInfo()
    {
        /*//////////////////////////////////////////////////////////////
        Debug.Log("PQRST" + PlayerState.countryCode.ToString());*/
        GetShopData(onSuccess: (response, responseCode) =>
        {
            ShopResponse shopResponse = JsonUtility.FromJson<ShopResponse>(response);

            UnityEngine.Debug.Log("ShopData" + response);
            PlayerState.shopData = new();

            PlayerState.shopData.Clear();

            for (int i = 0; i < shopResponse.data.Count; i++)
            {
                ShopInfo shopInfo = new();
                shopInfo._id = shopResponse.data[i]._id;
                shopInfo.name = shopResponse.data[i].name;
                shopInfo.isPurchase = shopResponse.data[i].isPurchase;
                shopInfo.itemType = shopResponse.data[i].itemType;
                shopInfo.count = shopResponse.data[i].count;

                PlayerState.shopData.Add(shopInfo);
                if (shopInfo.count <= 0)
                {
                    shopInfo.isPurchase = false;
                }
                if (shopInfo.name == "Flowers")
                {
                    FlowersICV = shopInfo.count;
                    PlayerPrefs.SetInt("FlowersICV", shopInfo.count);
                    //FlowerCountValue.text = shopInfo.count.ToString();
                }
                else if (shopInfo.name == "Juice")
                {
                    JuiceICV = shopInfo.count;
                    PlayerPrefs.SetInt("JuiceICV", shopInfo.count);
                    //JuiceCountValue.text = shopInfo.count.ToString();
                }
                else if (shopInfo.name == "Coffee")
                {
                    CofeeICV = shopInfo.count;
                    PlayerPrefs.SetInt("CoffeeICV", shopInfo.count);
                    //CofeeCountValue.text = shopInfo.count.ToString();
                }
                else if (shopInfo.name == "Soda")
                {
                    SodaICV = shopInfo.count;
                    PlayerPrefs.SetInt("SodaICV", shopInfo.count);
                    //SodaCountValue.text = shopInfo.count.ToString();
                }
                else if (shopInfo.name == "Water")
                {
                    WaterICV = shopInfo.count;
                    PlayerPrefs.SetInt("WaterICV", shopInfo.count);
                    //WaterCountValue.text = shopInfo.count.ToString();
                }
                else if (shopInfo.name == "Throw Eggs")
                {
                    Throw_EggsICV = shopInfo.count;
                    PlayerPrefs.SetInt("ThrowEggsICV", shopInfo.count);
                }
                else if (shopInfo.name == "Throw Tomatoes")
                {
                    Throw_TomatoesICV = shopInfo.count;
                    PlayerPrefs.SetInt("ThrowTomatoesICV", shopInfo.count);
                }
                else if (shopInfo.name == "Water Splash")
                {
                    Water_SplashICV = shopInfo.count;
                    PlayerPrefs.SetInt("WaterSplashICV", shopInfo.count);
                }
                else if (shopInfo.name == "Gun Shot")
                {
                    Gun_ShotICV = shopInfo.count;
                    PlayerPrefs.SetInt("GunShotICV", shopInfo.count);
                }
                else if (shopInfo.name == "Bomb Explosion")
                {
                    Bomb_ExplosionICV = shopInfo.count;
                    PlayerPrefs.SetInt("BombExplosionICV", shopInfo.count);
                }
                else if (shopInfo.name == "Audio 1")
                {
                    Audio_1ICV = shopInfo.count;
                    PlayerPrefs.SetInt("Audio_1ICV", shopInfo.count);
                }
                else if (shopInfo.name == "Audio 2")
                {
                    Audio_2ICV = shopInfo.count;
                    PlayerPrefs.SetInt("Audio_2ICV", shopInfo.count);
                }
                else if (shopInfo.name == "Audio 3")
                {
                    Audio_3ICV = shopInfo.count;
                    PlayerPrefs.SetInt("Audio_3ICV", shopInfo.count);
                }
                else if (shopInfo.name == "Audio 4")
                {
                    Audio_4ICV = shopInfo.count;
                    PlayerPrefs.SetInt("Audio_4ICV", shopInfo.count);
                }
                else if (shopInfo.name == "Audio 5")
                {
                    Audio_5ICV = shopInfo.count;
                    PlayerPrefs.SetInt("Audio_5ICV", shopInfo.count);
                }
                else if (shopInfo.name == "Audio 6")
                {
                    Audio_6ICV = shopInfo.count;
                    PlayerPrefs.SetInt("Audio_6ICV", shopInfo.count);
                }
                else if (shopInfo.name == "Audio 7")
                {
                    Audio_7ICV = shopInfo.count;
                    PlayerPrefs.SetInt("Audio_7ICV", shopInfo.count);
                }
                else if (shopInfo.name == "Audio 8")
                {
                    Audio_8ICV = shopInfo.count;
                    PlayerPrefs.SetInt("Audio_8ICV", shopInfo.count);
                }
                else if (shopInfo.name == "Audio 9")
                {
                    Audio_9ICV = shopInfo.count;
                    PlayerPrefs.SetInt("Audio_9ICV", shopInfo.count);
                }
                else if (shopInfo.name == "Audio 10")
                {
                    Audio_10ICV = shopInfo.count;
                    PlayerPrefs.SetInt("Audio_10ICV", shopInfo.count);
                }
                else if (shopInfo.name == "Audio 11")
                {
                    Audio_11ICV = shopInfo.count;
                    PlayerPrefs.SetInt("Audio_11ICV", shopInfo.count);
                }
                else if (shopInfo.name == "Audio 12")
                {
                    Audio_12ICV = shopInfo.count;
                    PlayerPrefs.SetInt("Audio_12ICV", shopInfo.count);
                }
                else if (shopInfo.name == "Audio 13")
                {
                    Audio_13ICV = shopInfo.count;
                    PlayerPrefs.SetInt("Audio_13ICV", shopInfo.count);
                }
                else if (shopInfo.name == "Audio 14")
                {
                    Audio_14ICV = shopInfo.count;
                    PlayerPrefs.SetInt("Audio_14ICV", shopInfo.count);
                }
                else if (shopInfo.name == "Audio 15")
                {
                    Audio_15ICV = shopInfo.count;
                    PlayerPrefs.SetInt("Audio_15ICV", shopInfo.count);
                }
                else if (shopInfo.name == "Card Skin 1")
                {
                    if (shopInfo.isPurchase)
                    {
                        UI_Handler.Instance.DisablingAlreadyBoughtCardSkinButtons(0);
                    }
                    
                }
                else if (shopInfo.name == "Card Skin 2")
                {
                    if (shopInfo.isPurchase)
                    {
                        UI_Handler.Instance.DisablingAlreadyBoughtCardSkinButtons(1);
                    }
                }
                else if (shopInfo.name == "Card Skin 3")
                {
                    if (shopInfo.isPurchase)
                    {
                        UI_Handler.Instance.DisablingAlreadyBoughtCardSkinButtons(2);
                    }
                }
                else if (shopInfo.name == "Card Skin 4")
                {
                    if (shopInfo.isPurchase)
                    {
                        UI_Handler.Instance.DisablingAlreadyBoughtCardSkinButtons(3);
                    }
                }
                else if (shopInfo.name == "Card Skin 5")
                {
                    if (shopInfo.isPurchase)
                    {
                        UI_Handler.Instance.DisablingAlreadyBoughtCardSkinButtons(4);
                    }
                }
                else if (shopInfo.name == "Card Skin 6")
                {
                    if (shopInfo.isPurchase)
                    {
                        UI_Handler.Instance.DisablingAlreadyBoughtCardSkinButtons(5);
                    }
                }

            }
        }, onError: (error, errorCode) =>
        {
            if(InternetManager.Instance.IsInternetAvailable())
            {
                HelperUtil.ShowSecondaryMessage(error);
            }
            
        });


        if (UI_Handler.Instance != null)
        {
            Debug.Log("The UI handler was not null");
            UI_Handler.Instance.GettingAccurateGiftCount();
            UI_Handler.Instance.GettingAccurateAudioCount();
            UI_Handler.Instance.GettingAccurateActionCount();
        }

        //Debug.Log("ABCD this means the getShopInfo was atleast executed");
    }

    /// <summary>
    /// when internet goes down, this will supply all the info, we wouldn't be able to play online games though
    /// </summary>
    private void SaveUserInfoInFile()
    {
        try
        {
            UserInformation userInformation = new UserInformation
            {
                userName = PlayerState.userName,
                coins = PlayerState.coins,
                diamonds = PlayerState.diamonds,
                yellowDiamonds = PlayerState.yellowDiamonds,
                redDiamonds = PlayerState.redDiamonds,
                blueDiamonds = PlayerState.blueDiamonds,
                xp = PlayerState.xp,
                country = PlayerState.country,
                countryCode = PlayerState.countryCode,
                _id = PlayerState.Id,
                avatarId = PlayerState.avatarId,
                image = PlayerState.image,
                phone = PlayerState.phone,
                phoneVerified = PlayerState.phoneVerified,
                email = PlayerState.email,
                emailVerified = PlayerState.emailVerified,
                dob = PlayerState.dob,
                name = PlayerState.name,
                imageType = PlayerState.imageType,
            };

            string json = JsonUtility.ToJson(userInformation);
            string encryptedJson = EncryptionUtility.Encrypt(json);
            
           
            File.WriteAllText(GetSettingsFilePath(), encryptedJson);
        }
        catch (Exception e)
        {
            UnityEngine.Debug.LogError($"Error saving settings: {e.Message}");
        }
    }

    private string GetSettingsFilePath()
    {
        return Path.Combine(Application.persistentDataPath, "InternetManagerSettings.json");
    }

    /// <summary>
    /// It transfers the saved value (from file) to the playerState class
    /// just modified the access specifier from private to public for the below func
    /// </summary>
    public void LoadUserInfoFromFile()
    {
        /*if (PlayerState.email.IsNullOrEmpty())
        {
            Debug.Log("Invalid data set in load from users file");
        }*/
        try
        {
            if (File.Exists(GetSettingsFilePath()))
            {
                Debug.Log("baka this is proff that the flow went inside the loadfromuserfile");
                string encryptedJson = File.ReadAllText(GetSettingsFilePath());
                string json = EncryptionUtility.Decrypt(encryptedJson);
                UserInformation userInformation = JsonUtility.FromJson<UserInformation>(json);

                //loading the values
                PlayerState.userName = userInformation.userName;
                PlayerState.coins = userInformation.coins;
                PlayerState.diamonds = userInformation.diamonds;
                PlayerState.yellowDiamonds = userInformation.yellowDiamonds;
                PlayerState.redDiamonds = userInformation.redDiamonds;
                PlayerState.blueDiamonds = userInformation.blueDiamonds;
                PlayerState.xp = userInformation.xp;
                PlayerState.country = userInformation.country;
                PlayerState.countryCode = userInformation.countryCode;
                PlayerState.Id = userInformation._id;
                PlayerState.avatarId = userInformation.avatarId;
                PlayerState.image = userInformation.image;
                PlayerState.phone = userInformation.phone;
                PlayerState.phoneVerified = userInformation.phoneVerified;
                PlayerState.email = userInformation.email;
                PlayerState.emailVerified = userInformation.emailVerified;
                PlayerState.dob = userInformation.dob;
                PlayerState.name = userInformation.name;
                PlayerState.imageType = userInformation.imageType;
                

            }
            else
            {
                Debug.Log("baka this is proff that the flow went inside the else part of the code");
                UnityEngine.Debug.LogWarning("Settings file not found. Using default settings.");
            }
        }
        catch (Exception e)
        {

            throw;
        }
    }

    #endregion
}


[Serializable]
public class UserInformation
{
    public string _id;
    public string countryCode;
    public string phone;
    public bool phoneVerified;
    public string email;
    public bool emailVerified;
    public string userName;
    public string name;
    public DateTime dob;
    public string image;
    public string avatarId;
    public string country;
    public int coins;
    public int diamonds;
    public int redDiamonds;
    public int yellowDiamonds;
    public int blueDiamonds;
    public int xp;
    public string imageType;
}