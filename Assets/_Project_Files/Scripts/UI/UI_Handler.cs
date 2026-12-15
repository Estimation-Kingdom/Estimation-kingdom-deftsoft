using apiResponses;
using Deftsoft_Notification_Module;
using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static AddFriend_prefab;

public class UI_Handler : MonoBehaviour
{
    #region INSTANCE
    public static UI_Handler Instance;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
    }

    #endregion

    [SerializeField] private GameObject shareRoomListContent;
    [SerializeField] private InputField searchBarInputField;
    // Item count value refrences
    [SerializeField] public TMP_Text FlowersICV;
    [SerializeField] public TMP_Text JuiceICV;
    [SerializeField] public TMP_Text CofeeICV;
    [SerializeField] public TMP_Text SodaICV;
    [SerializeField] public TMP_Text WaterICV;
    [SerializeField] public TMP_Text Throw_EggsICV;
    [SerializeField] public TMP_Text Throw_TomatoesICV;
    [SerializeField] public TMP_Text Water_SplashICV;
    [SerializeField] public TMP_Text Gun_ShotICV;
    [SerializeField] public TMP_Text Bomb_ExplosionICV;
    [SerializeField] public TMP_Text Audio_1ICV;
    [SerializeField] public TMP_Text Audio_2ICV;
    [SerializeField] public TMP_Text Audio_3ICV;
    [SerializeField] public TMP_Text Audio_4ICV;
    [SerializeField] public TMP_Text Audio_5ICV;
    [SerializeField] public TMP_Text Audio_6ICV;
    [SerializeField] public TMP_Text Audio_7ICV;
    [SerializeField] public TMP_Text Audio_8ICV;
    [SerializeField] public TMP_Text Audio_9ICV;
    [SerializeField] public TMP_Text Audio_10ICV;
    [SerializeField] public TMP_Text Audio_11ICV;
    [SerializeField] public TMP_Text Audio_12ICV;
    [SerializeField] public TMP_Text Audio_13ICV;
    [SerializeField] public TMP_Text Audio_14ICV;
    [SerializeField] public TMP_Text Audio_15ICV;
    public TMP_Text NotificationCountText;
    public Button[] CardSkinBoughtButtons;
    public GameObject RedNotificationBadge;


    string deviceToken;
    public int textIndex;
    public string tempOtp = string.Empty;
    string _playerSearchText = string.Empty;
    InputField EditProfilePanelInputField;
    InputField CreateProfileInputField;
    public InputField CountryCodeInputField;
    private bool isCurrentlyOnEditProfNoSpaceForFirstInput;
    private bool isCurrentlyOnCreateProfNoSpaceForFirstInput;
    public bool isInsideUpdateProfilePanel;

    private string avatarId;
    //below declared myprofileavatarid was made public by me instead of previously being priv
    public string myProfileAvatarId;
    private byte[] userProfile;
    private byte[] myProfileDP;

    string tokenForPasswordReset = null;

    bool isGameMode = false;




    #region -------- FriendType ------------

    private enum FriendType
    {
        sent,
        received,
        friend,
    }
    #endregion -------- FriendType ------------

    #region Send Invite

    SendInvite sendInvite = new SendInvite();

    #endregion

    #region Create New Profile Variables
    string fullName;
    string DOB;
    string country;
    #endregion

    #region UNITY FUNCTIONS
    void Start()
    {
        
        GameInfo.gameScene = GameScene.UI_Scene;
        SetButtonListeners();
        EditProfilePanelInputField = UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.MyProfile_Username_if_Path);
        CreateProfileInputField = UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.CNP_Name_if_Path);
        CountryCodeInputField = UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.MyProfile_CountryCode_if_Path);

        CountryCodeInputField.interactable = false;
        Debug.Log("1234 Country code input field was made interactable false in the start method of ui handler");
        
        SetYearsToDropDown(UI_Library.Dropdown, UI_Library.Year_dropDown_Path);

        deviceToken = SystemInfo.deviceUniqueIdentifier;
        AutoLogin();
        SessionManager.Instance.GetShopInfo();
        SetInputFieldListner();
        GameInfo.gameMode = GameMode.none;

    }
    public void GettingAccurateAvatarId()
    {
        myProfileAvatarId = PlayerState.avatarId;
    }
    public void GettingAccurateNotificationCount()
    {
        if (SessionManager.Instance != null)
        {
            NotificationCountText.text = SessionManager.Instance.NotificationCount.ToString();
        }
    }
    public void ClearingAddFriendInputFieldTextBeforeLeavingOrEntering()
    {
        UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.SearchUsers_InputField_Path).text = string.Empty;
        Debug.Log("This means this happened");
    }
    public void DisablingAlreadyBoughtCardSkinButtons(int i)
    {
        CardSkinBoughtButtons[i].interactable = false;
    }
    public void GettingAccurateGiftCount()
    {
        if (SessionManager.Instance != null)
        {
            UnityEngine.Debug.Log("Session manager was not null");
            FlowersICV.text = SessionManager.Instance.FlowersICV.ToString();
            JuiceICV.text = SessionManager.Instance.JuiceICV.ToString();
            SodaICV.text = SessionManager.Instance.SodaICV.ToString();
            CofeeICV.text = SessionManager.Instance.CofeeICV.ToString();
            WaterICV.text = SessionManager.Instance.WaterICV.ToString();

        }
        else
        {
            UnityEngine.Debug.Log("Session manager was null");
            FlowersICV.text = PlayerPrefs.GetInt("FlowersICV", 0).ToString();
            JuiceICV.text = PlayerPrefs.GetInt("JuiceICV", 0).ToString();
            SodaICV.text = PlayerPrefs.GetInt("SodaICV", 0).ToString();
            CofeeICV.text = PlayerPrefs.GetInt("CoffeeICV", 0).ToString();
            WaterICV.text = PlayerPrefs.GetInt("WaterICV", 0).ToString();

        }

    }
    public void GettingAccurateActionCount()
    {
        if (SessionManager.Instance != null)
        {
            Throw_EggsICV.text = SessionManager.Instance.Throw_EggsICV.ToString();
            Throw_TomatoesICV.text = SessionManager.Instance.Throw_TomatoesICV.ToString();
            Water_SplashICV.text = SessionManager.Instance.Water_SplashICV.ToString();
            Gun_ShotICV.text = SessionManager.Instance.Gun_ShotICV.ToString();
            Bomb_ExplosionICV.text = SessionManager.Instance.Bomb_ExplosionICV.ToString();

        }
        else
        {
            Throw_EggsICV.text = PlayerPrefs.GetInt("ThrowEggsICV", 0).ToString();
            Throw_TomatoesICV.text = PlayerPrefs.GetInt("ThrowTomatoesICV", 0).ToString();
            Water_SplashICV.text = PlayerPrefs.GetInt("WaterSplashICV", 0).ToString();
            Gun_ShotICV.text = PlayerPrefs.GetInt("GunShotICV", 0).ToString();
            Bomb_ExplosionICV.text = PlayerPrefs.GetInt("BombExplosionICV", 0).ToString();
        }
    }
    public void GettingAccurateAudioCount()
    {
        if (SessionManager.Instance != null)
        {
            UnityEngine.Debug.Log("Session manager was not null");
            Audio_1ICV.text = SessionManager.Instance.Audio_1ICV.ToString();
            Audio_2ICV.text = SessionManager.Instance.Audio_2ICV.ToString();
            Audio_3ICV.text = SessionManager.Instance.Audio_3ICV.ToString();
            Audio_4ICV.text = SessionManager.Instance.Audio_4ICV.ToString();
            Audio_5ICV.text = SessionManager.Instance.Audio_5ICV.ToString();
            Audio_6ICV.text = SessionManager.Instance.Audio_6ICV.ToString();
            Audio_7ICV.text = SessionManager.Instance.Audio_7ICV.ToString();
            Audio_8ICV.text = SessionManager.Instance.Audio_8ICV.ToString();
            Audio_9ICV.text = SessionManager.Instance.Audio_9ICV.ToString();
            Audio_10ICV.text = SessionManager.Instance.Audio_10ICV.ToString();
            Audio_11ICV.text = SessionManager.Instance.Audio_11ICV.ToString();
            Audio_12ICV.text = SessionManager.Instance.Audio_12ICV.ToString();
            Audio_13ICV.text = SessionManager.Instance.Audio_13ICV.ToString();
            Audio_14ICV.text = SessionManager.Instance.Audio_14ICV.ToString();
            Audio_15ICV.text = SessionManager.Instance.Audio_15ICV.ToString();

        }
        else
        {
            UnityEngine.Debug.Log("Session manager was null");
            Audio_1ICV.text = PlayerPrefs.GetInt("Audio_1ICV", 0).ToString();
            Audio_2ICV.text = PlayerPrefs.GetInt("Audio_2ICV", 0).ToString();
            Audio_3ICV.text = PlayerPrefs.GetInt("Audio_3ICV", 0).ToString();
            Audio_4ICV.text = PlayerPrefs.GetInt("Audio_4ICV", 0).ToString();
            Audio_5ICV.text = PlayerPrefs.GetInt("Audio_5ICV", 0).ToString();
            Audio_6ICV.text = PlayerPrefs.GetInt("Audio_6ICV", 0).ToString();
            Audio_7ICV.text = PlayerPrefs.GetInt("Audio_7ICV", 0).ToString();
            Audio_8ICV.text = PlayerPrefs.GetInt("Audio_8ICV", 0).ToString();
            Audio_9ICV.text = PlayerPrefs.GetInt("Audio_9ICV", 0).ToString();
            Audio_10ICV.text = PlayerPrefs.GetInt("Audio_10ICV", 0).ToString();
            Audio_11ICV.text = PlayerPrefs.GetInt("Audio_11ICV", 0).ToString();
            Audio_12ICV.text = PlayerPrefs.GetInt("Audio_12ICV", 0).ToString();
            Audio_13ICV.text = PlayerPrefs.GetInt("Audio_13ICV", 0).ToString();
            Audio_14ICV.text = PlayerPrefs.GetInt("Audio_14ICV", 0).ToString();
            Audio_15ICV.text = PlayerPrefs.GetInt("Audio_15ICV", 0).ToString();

        }
    }
    public void ShowingRedNotificationBadge()
    {
        RedNotificationBadge.SetActive(true);
    }
    public void DisablingRedNotificationBadge()
    {
        RedNotificationBadge.SetActive(false);
    }
    public void SettingDiamondTableTypeInformation(int i)
    {
        if (i == 1)
        {
            PlayerPrefs.SetString("DiamondTableTypeInfo", "Yellow Diamond");
        }
        else if (i == 2)
        {
            PlayerPrefs.SetString("DiamondTableTypeInfo", "Blue Diamond");
        }
        else if (i == 3)
        {
            PlayerPrefs.SetString("DiamondTableTypeInfo", "Red Diamond");
        }
    }
    /// <summary>
    /// Custom functions here
    /// </summary>

    private void OnEnable()
    {
        GoogleSigninManager.Instance.onSuccessfullSignIn += OnGoogleSignIn;

        /*	FacebookLoginManager.instance.OnLoginSuccess += OnFacebookLoginSuccess;
            FacebookLoginManager.instance.OnLoginFailed += OnFacebookLoginFailed;
            FacebookLoginManager.instance.OnUserDataFetched += UpdateFacebookUserDataUI;
    */
    }
    public void ManuallyAddingTheGoogleSignInListener()
    {
        GoogleSigninManager.Instance.onSuccessfullSignIn += OnGoogleSignIn;
    }
    public void ManuallyRemovingTheGoogleSignInListener()
    {
        GoogleSigninManager.Instance.onSuccessfullSignIn -= OnGoogleSignIn;
    }

    private void OnDisable()
    {
        GoogleSigninManager.Instance.onSuccessfullSignIn -= OnGoogleSignIn;

        /*	FacebookLoginManager.instance.OnUserDataFetched -= UpdateFacebookUserDataUI;
            FacebookLoginManager.instance.OnLoginFailed -= OnFacebookLoginFailed;
            FacebookLoginManager.instance.OnLoginSuccess -= OnFacebookLoginSuccess;*/

    }
    #endregion

    #region OTHER FUNCTIONS

    private static void AutoLogin()
    {
        if (!string.IsNullOrEmpty(SessionManager.SessionKey))
        {
            SessionManager.Instance.GetUserProfile(() =>
            {
                HelperUtil.CallAfterDelay(() =>
                {
                    if (string.IsNullOrWhiteSpace(PlayerState.name))
                    {
                        UIManager.Instance.ActivatePanel(UI_Library.Panel, UI_Library.CreateNewProfile_Panel_Path);
                        UIManager.Instance.DeactivatePanel(UI_Library.Panel, UI_Library.Loading_Panel_Path);

                        UIManager.Instance.DeactivatePanel(UI_Library.Panel, UI_Library.Login_Panel_Path);
                        return;
                    }

                    UIManager.Instance.DeactivateAllPanels();
                    UIManager.Instance.ActivatePanel(UI_Library.Panel, UI_Library.MainMenu_Panel_Path);
                    UIManager.Instance.DeactivatePanel(UI_Library.Panel, UI_Library.Login_Panel_Path);
                    UIManager.Instance.DeactivatePanel(UI_Library.Panel, UI_Library.Loading_Panel_Path);

                    SetUserContent();

					if (UIManager.Instance.GetImage(UI_Library.Image, UI_Library.MainMenuProfileDP_Path) != null)
                    {
                        if (PlayerState.imageType == "image")
                        {
                            UIManager.Instance.GetImage(UI_Library.Image, UI_Library.MainMenuProfileDP_Path).SetSprite(SessionManager.Instance.apiConfig.protocol + SessionManager.Instance.apiConfig.baseURL + "/" + PlayerState.image);
                        }
                        else
                        {
                            //set the avatar then
                            UIManager.Instance.GetImage(UI_Library.Image, UI_Library.MainMenuProfileDP_Path).sprite = HelperUtil.GameLibrary.GetSprite(PlayerState.avatarId);


                        }
                    }

                }, 2f);
            });


        }
        else
        {
            //We simply open the Login Panel
            UIManager.Instance.ActivatePanel(UI_Library.Panel, UI_Library.Login_Panel_Path);
            UIManager.Instance.DeactivatePanel(UI_Library.Panel, UI_Library.Loading_Panel_Path);
        }
    }

    public static void SetUserContent()
    {
		UIManager.Instance.SetTextContent(UI_Library.Text, UI_Library.PlayerName_text_Path, PlayerState.name);
		UIManager.Instance.SetTextContent(UI_Library.Text, UI_Library.HomeProfile_Coins_text_Path, PlayerState.coins.ToString());
		//UIManager.Instance.SetTextContent(UI_Library.Text, UI_Library.HomeProfile_Diamonds_text_Path, PlayerState.diamonds.ToString());
		UIManager.Instance.SetTextContent(UI_Library.Text, UI_Library.HomeProfile_BlueDiamonds_text_Path, PlayerState.blueDiamonds.ToString());
		UIManager.Instance.SetTextContent(UI_Library.Text, UI_Library.HomeProfile_RedDiamonds_text_Path, PlayerState.redDiamonds.ToString());
		UIManager.Instance.SetTextContent(UI_Library.Text, UI_Library.HomeProfile_YellowDiamonds_text_ID, PlayerState.yellowDiamonds.ToString());
		UIManager.Instance.SetTextContent(UI_Library.Text, UI_Library.HomeProfile_XPScore_Text_Path, PlayerState.xp.ToString());
	}
    private void SetButtonListeners()
    {
        #region Notifications

        UIManager.Instance.SetButtonListener(UI_Library.Button, UI_Library.Notifications_button_Path, SpawnNotifications);

        #endregion

        #region Join Room

        UIManager.Instance.SetButtonListener(UI_Library.Button, UI_Library.JoinRoomReady_button_Path, () =>
        {
            if (!InternetManager.Instance.IsInternetAvailable())
            {
                HelperUtil.ShowMessage("Please check your internet connection.", "");
            }
            else
            {
                AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick);
                InputField joinRoom = UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.JoinRoomCode_if_Path);
                CheckTableType();
                if (GlobalVariables.TableTypeCost <= PlayerState.coins && GlobalVariables.BadgeCount <= PlayerState.badge && joinRoom.text.Length > 0)
                {
                    JSONObject data = new JSONObject();

                    string roomId = UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.JoinRoomCode_if_Path).text.ToString();

                    data.AddField("roomId", roomId);
                    data.AddField("friendMatch", true);
                    SocketController.instance.Emit(SocketSystem.JoinRoom_SE, data);
                    UnityEngine.Debug.Log("Emit Sent : joinRoom");
                    UIManager.Instance.DeactivateAllPanels();
                    UIManager.Instance.ActivatePanel(UI_Library.Panel, UI_Library.MatchMaking_Panel_Path, true, false);
                }
                else
                {
                    if (GlobalVariables.TableTypeCost > PlayerState.coins)
                    {
                        HelperUtil.ShowMessage("Insufficient coins for " + GlobalVariables.TableType + " table type.", "عملات غير كافية ل" + GlobalVariables.TableType, hidePrimaryButton: false);
                    }
                    else if (joinRoom.text.Length <= 0)
                    {
                        HelperUtil.ShowMessage("Please enter room id.", "الرجاء إدخال معرف الغرفة.", hidePrimaryButton: false);
                    }
                    else
                    {
                        HelperUtil.ShowMessage("Insufficient Badge count for " + GlobalVariables.TableType + " table type.", "عدد الشارات غير كافٍ لـ" + GlobalVariables.TableType, hidePrimaryButton: false);
                    }

                }
            }
            
        });

        #endregion

        #region Share Room Start Game

        UIManager.Instance.SetButtonListener(UI_Library.Button, UI_Library.ShareRoomStartGame_button_Path, () =>
        {
            AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick);
        });

        UIManager.Instance.SetButtonListener(UI_Library.Button, UI_Library.ShareRoom_button_Path, () =>
        {
            AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick);
            string message = "Please join Room using Room Code: " + UIManager.Instance.GetText(UI_Library.Text, UI_Library.SR_RoomId_text_Path).text;

            // Use NativeShare plugin to share the string
            new NativeShare().SetText(message).Share();
        });

        #endregion

        #region Create Room

        UIManager.Instance.SetButtonListener(UI_Library.Button, UI_Library.CreateRoom_button_Path, () =>
        {
            AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick);
            CheckTableType();
            Dictionary<string, object> createRoomParams = new Dictionary<string, object>
            {
                {"numberOfRounds",GlobalVariables.numberOfRounds },
                {"timeForEveryMove",GlobalVariables.timeForEveryMove },
                {"tableType",GlobalVariables.TableType }
            };


            if (GlobalVariables.TableTypeCost <= PlayerState.coins && GlobalVariables.BadgeCount <= PlayerState.badge)
            {
                SessionManager.Instance.CreateRoom(createRoomParams, (response, responseCode) =>
                {
                    CreateRoomResponse res = JsonUtility.FromJson<CreateRoomResponse>(response);
                    UnityEngine.Debug.Log("Create room response::::   " + response);
                    sendInvite.roomId = res.data.roomId.ToString();
                    UnityEngine.Debug.Log("roomId" + sendInvite.roomId);
                    GlobalVariables.TableType = res.data.TableType;
                    var userList = res.data.list;


                    UIManager.Instance.DeactivatePanel(UI_Library.Panel, UI_Library.CreateRoom_Panel_Path);
                    UIManager.Instance.ActivatePanel(UI_Library.Panel, UI_Library.ShareRoom_Panel_Path);
                    sendInvite.playerIds.Clear();
                    //display the room ID in the panel
                    UIManager.Instance.SetTextContent(UI_Library.Text, UI_Library.SR_RoomId_text_Path, res.data.roomId.ToString());

                    //showing the friends list in shareRoom Panel
                    var shareRoomContentHolder = UIManager.Instance.GetUIReference(UI_Library.Unknown, UI_Library.ShareRoomContent_Path).transform;

                    //destroying the children of holder
                    for (int i = 0; i < shareRoomContentHolder.childCount; i++)
                    {
                        Destroy(shareRoomContentHolder.GetChild(i).gameObject);
                    }

                    for (int i = 0; i < userList.Count; i++)
                    {
                        var userContent = Instantiate(shareRoomListContent, shareRoomContentHolder).GetComponent<ShareRoomContentItem>();
                        userContent.playerName.text = userList[i].userName;
                        userContent.winsCount.text = "Wins : 10";
                        userContent.playerID = userList[i]._id;

                        if (userList[i].imageType == "image")
                        {
                            userContent.dp.SetSprite(SessionManager.Instance.apiConfig.protocol + SessionManager.Instance.apiConfig.baseURL + "/" + userList[i].image);
                        }
                        else
                        {
                            //set the avatar then
                            userContent.dp.sprite = HelperUtil.GameLibrary.GetSprite(userList[i].avatarId);
                        }

                        userContent.shareBtn.onClick.AddListener(() =>
                        {
                            sendInvite.playerIds.Add(userContent.playerID);
                            userContent.shareBtn.gameObject.SetActive(false);
                            userContent.invitationText.gameObject.SetActive(true);
                        });

                    }
                }, (errorResponse, errorCode) =>
                {
                    UnityEngine.Debug.Log("Create Room Error : " + errorResponse);
                });
            }
            else
            {
                if (GlobalVariables.TableTypeCost > PlayerState.coins)
                {
                    HelperUtil.ShowMessage("Insufficient coins for " + GlobalVariables.TableType + " table type.", "عملات غير كافية ل " + GlobalVariables.TableType, hidePrimaryButton: false);
                }
                else
                {
                    HelperUtil.ShowMessage("Insufficient Badge count for " + GlobalVariables.TableType + " table type.", "عدد الشارات غير كافٍ لـ " + GlobalVariables.TableType, hidePrimaryButton: false);
                }
            }
        });

        #endregion

        #region Start Game Create Room

        UIManager.Instance.SetButtonListener(UI_Library.Button, UI_Library.ShareRoomStartGame_button_Path, () =>
        {
            AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick);
            var json = JsonUtility.ToJson(sendInvite);

            SessionManager.Instance.SendInvitation(json, (response, responseCode) =>
      {
          UnityEngine.Debug.Log("roomId" + sendInvite.roomId);

          sendInvite.playerIds.Clear();
          GameInfo.gameMode = GameMode.online;
          UIManager.Instance.ActivatePanel(UI_Library.Panel, UI_Library.MatchMaking_Panel_Path);
          UIManager.Instance.DeactivatePanel(UI_Library.Panel, UI_Library.ShareRoom_Panel_Path);
          UnityEngine.Debug.Log("Successfully sent the invitations :: " + json);

          //add the logic of setting my data into the matchmaking panel
          var matchmaker = Matchmaking.instance;
          if (PlayerState.imageType == "avatar")
          {
              matchmaker.matchmakingPlayersImages[0].sprite = HelperUtil.GameLibrary.GetSprite(PlayerState.avatarId);
          }
          else
          {
              matchmaker.matchmakingPlayersImages[0].SetSprite(SessionManager.Instance.apiConfig.protocol + SessionManager.Instance.apiConfig.baseURL + "/" + PlayerState.image);
          }

          matchmaker.matchmakingPlayersNames[0].text = PlayerState.userName;

      }, (errorResponse, errorCode) =>
      {
          SendInvitationResponse resp = JsonUtility.FromJson<SendInvitationResponse>(errorResponse);
          UnityEngine.Debug.Log("error" + errorResponse);
      });
        });

        #endregion

        #region Update Profile

        UIManager.Instance.SetButtonListener(UI_Library.Button, UI_Library.MyProfile_Gallery_button_Path, () =>
        {
            AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick);
            SetUserDPMyProfile();
        });
        UIManager.Instance.SetButtonListener(UI_Library.Button, UI_Library.UpdateProfile_button_Path, () =>
        {
            AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick);
            UpdateProfile();
        });

        #endregion

        #region PLAY ONLINE

        UIManager.Instance.SetButtonListener(UI_Library.Button, UI_Library.OnlineStartGame_button_Path, () =>
        {
            AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick);
            CheckTableType();
            if (GlobalVariables.TableTypeCost <= PlayerState.coins && GlobalVariables.BadgeCount <= PlayerState.badge)
            {
                JSONObject data = new JSONObject();
                data.AddField("numberOfRounds", GlobalVariables.numberOfRounds.ToString());
                data.AddField("timeForEveryMove", GlobalVariables.timeForEveryMove.ToString());
                data.AddField("tableType", GlobalVariables.TableType);
                SocketController.instance.Emit(SocketSystem.JoinRoom_SE, data);
                UnityEngine.Debug.Log("Emit Sent : joinRoom");
                UnityEngine.Debug.Log("Table Type" + GlobalVariables.TableType);
                UIManager.Instance.DeactivateAllPanels();
                UIManager.Instance.ActivatePanel(UI_Library.Panel, UI_Library.MatchMaking_Panel_Path, true, false);
            }
            else
            {
                if (GlobalVariables.TableTypeCost > PlayerState.coins)
                {
                    HelperUtil.ShowMessage("Insufficient coins for " + GlobalVariables.TableType + " table type.", "عملات غير كافية ل " + GlobalVariables.TableType, hidePrimaryButton: false);
                }
                else
                {
                    HelperUtil.ShowMessage("Insufficient Badge count for " + GlobalVariables.TableType + " table type.", "عدد الشارات غير كافٍ لـ " + GlobalVariables.TableType, hidePrimaryButton: false);
                }
            }
        });

        #endregion

        #region InputFields

        //LOGIN
        UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.Email_if_Path)?.onValueChanged.AddListener(delegate { RemoveSpaces(UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.Email_if_Path)); });
        UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.Password_if_Path)?.onValueChanged.AddListener(delegate { RemoveSpaces(UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.Password_if_Path)); });

        //REGISTER WITH EMAIL
        //UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.Register_Username_if_Path)?.onValueChanged.AddListener(delegate { RemoveSpaces(UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.Register_Username_if_Path)); });
        UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.Register_Email_if_Path)?.onValueChanged.AddListener(delegate { RemoveSpaces(UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.Register_Email_if_Path)); });
        UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.Register_Pass_if_Path)?.onValueChanged.AddListener(delegate { RemoveSpaces(UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.Register_Pass_if_Path)); });
        UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.Register_Confirm_if_Path)?.onValueChanged.AddListener(delegate { RemoveSpaces(UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.Register_Confirm_if_Path)); });

        //FORGOT PASSWORD
        UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.ForgotPass_Email_if_Path)?.onValueChanged.AddListener(delegate { RemoveSpaces(UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.ForgotPass_Email_if_Path)); });

        //RESTORE PASSWORD
        UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.RestorePass_newPass_if_Path)?.onValueChanged.AddListener(delegate { RemoveSpaces(UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.RestorePass_newPass_if_Path)); });
        UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.RestorePass_confirmNewPass_if_Path)?.onValueChanged.AddListener(delegate { RemoveSpaces(UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.RestorePass_confirmNewPass_if_Path)); });

        //CREATE NEW PROFILE
        UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.CNP_Name_if_Path)?.onValueChanged.AddListener(delegate { RemoveSpaces(UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.CNP_Name_if_Path), true); });

        // SEARCH USERS IN GAME
        UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.SearchUsers_InputField_Path)?.onSubmit.AddListener(value => UI_Handler.Instance.ChangeSearchInputField(value));

        UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.SearchUsers_InputField_Path)?
    .onValueChanged.AddListener(value => CheckIfInputIsEmpty(value));

        #endregion

        #region Social Sign in

        UIManager.Instance.SetButtonListener(UI_Library.Button, UI_Library.GoogleLogin_button_Path, () => { AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick); GoogleSignIn(); });
        UIManager.Instance.SetButtonListener(UI_Library.Button, UI_Library.GoogleRegister_button_Path, () => { AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick); GoogleSignIn(); });
        UIManager.Instance.SetButtonListener(UI_Library.Button, UI_Library.FBLogin_button_Path, () => { AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick); FacebookLogin(); });
        UIManager.Instance.SetButtonListener(UI_Library.Button, UI_Library.FBRegister_button_Path, () => { AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick); FacebookLogin(); });

        #endregion

        #region Ads
        UIManager.Instance.SetButtonListener(UI_Library.Button, UI_Library.CoinsAds_button_Path, () =>
        {
            AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick);
            if (InternetManager.Instance != null)
            {
                if (InternetManager.Instance.IsInternetAvailable())
                {
                    UnityEngine.Debug.Log("Internet wapas aa gaya hai !!!!!!!!!!!!!!");
                    AdsManager.instance.LoadRewardedAd(UIManager.Instance.GetButton(UI_Library.Button, UI_Library.CoinsAds_button_Path));
                }
                else
                {
                    HelperUtil.ShowMessage("Please check your internet connection.", "يرجى التحقق من اتصالك بالإنترنت.", hidePrimaryButton: false);
                }
            }

        });

        #endregion

        #region Settings
        UIManager.Instance.SetButtonListener(UI_Library.Button, UI_Library.Logout_button_Path, () =>
        {
            AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick);
            UIManager.Instance.GetImage(UI_Library.Image, UI_Library.LogOutPopup_Path).gameObject.SetActive(true);
        });

        UIManager.Instance.SetButtonListener(UI_Library.Button, UI_Library.LogOutYes_button_Path, () =>
        {
            AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick);
            LogOut();
            ClearLoginPanelInputFields();
        });

        UIManager.Instance.SetButtonListener(UI_Library.Button, UI_Library.QuitGame_button_Path, () =>
        {
            AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick);
            UIManager.Instance.GetImage(UI_Library.Image, UI_Library.Exit_Popup_Path).gameObject.SetActive(true);
        });

        UIManager.Instance.SetButtonListener(UI_Library.Button, UI_Library.Yes_Path, () =>
        {
            AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick);
            Application.Quit();
        });


        UIManager.Instance.SetButtonListener(UI_Library.Button, UI_Library.No_Path, () =>
        {
            AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick);
            UIManager.Instance.GetImage(UI_Library.Image, UI_Library.Exit_Popup_Path).gameObject.SetActive(false);
        });

        #endregion

        #region ----------- Login-With-Email -----------

        UIManager.Instance.SetButtonListener(UI_Library.Button, UI_Library.Login_button_Path, () =>
        {
            AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick);
            OnLoginButtonClick();
        });
        UIManager.Instance.SetButtonListener(UI_Library.Button, UI_Library.GoToRegister_button_Path, () =>
        {
            AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick);
            OnGoToRegisterButtonClick();
        });

        #endregion ----------- Login-With-Email -----------

        #region ----------- Register Panel ------------------
        UIManager.Instance.SetButtonListener(UI_Library.Button, UI_Library.RegisterwithEmail_button_Path, () => { EmailRegister(); AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick); });
        UIManager.Instance.SetButtonListener(UI_Library.Button, UI_Library.GoogleRegister_button_Path, () => { GoogleSignIn(); AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick); });
        UIManager.Instance.SetButtonListener(UI_Library.Button, UI_Library.FBRegister_button_Path, () => { AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick); FBSignIn(); });
        UIManager.Instance.SetButtonListener(UI_Library.Button, UI_Library.AppleRegister_button_Path, () => { AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick); AppleSignIn(); });
        UIManager.Instance.SetButtonListener(UI_Library.Button, UI_Library.GoToLoginButton_Path, () => { AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick); OnGoToLoginButtonClick(); });
        UIManager.Instance.SetButtonListener(UI_Library.Button, UI_Library.RegisterBack_button_Path, () => { AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick); ClearRegisterPanelInputFields(); });
        #endregion ------------- Register Panel ---------------

        #region ------------ Create New Profile ------------
        UIManager.Instance.SetButtonListener(UI_Library.Button, UI_Library.CreateProfile_btn_Path, () => { AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick); CreateNewProfile(); });
        UIManager.Instance.SetButtonListener(UI_Library.Button, UI_Library.CNP_Gallery_button_Path, () => { AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick); SetUserProfileImage(); });
        UIManager.Instance.SetButtonListener(UI_Library.Button, UI_Library.Agree_button_Path, () => { AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick); ClearCNPInputs(); });
        #endregion ------------ Create New Profile ------------

        #region Forgot Password

        UIManager.Instance.SetButtonListener(UI_Library.Button, UI_Library.ForgotPass_Send_button_Path, () => { AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick); ForgotPassword(); });
        UIManager.Instance.SetButtonListener(UI_Library.Button, UI_Library.ForgotPassBack_button_Path, () => { AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick); OnGoToLoginFromForgotPassClick(); });

        #endregion

        #region Verify Forgot Password

        UIManager.Instance.SetButtonListener(UI_Library.Button, UI_Library.Ok_button_Path, () =>
        {
            AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick);
            VerifyForgotPassword();
        });

        #endregion

        #region Restore Password

        UIManager.Instance.SetButtonListener(UI_Library.Button, UI_Library.RestorePass_button_Path, () => { AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick); RestorePassword(); });

        UIManager.Instance.SetButtonListener(UI_Library.Button, UI_Library.RestoreOkBtn_Path, () =>
        {
            AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick);
            UIManager.Instance.ActivatePanel(UI_Library.Panel, UI_Library.Login_Panel_Path);
            UIManager.Instance.DeactivatePanel(UI_Library.Panel, UI_Library.RestorePass_Panel_Path);
        });

        UIManager.Instance.SetButtonListener(UI_Library.Button, UI_Library.RestorePassBack_button_Path, () => { AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick); ClearRestorePanelInputFields(); });

        #endregion

        #region Profile

        UIManager.Instance.SetButtonListener(UI_Library.Image, UI_Library.ProfileButton_button_Path, () => { AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick); Start(); });

        #endregion

        #region Verify Password OTP

        UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.OTP_if_Path)?.onValueChanged.AddListener((value) =>
        {
            AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick);
            if (string.IsNullOrEmpty(value))
            {
                UIManager.Instance.TextToShow.ForEach((text) => text.text = string.Empty);
                tempOtp = string.Empty;
                textIndex = 0;
                return;
            }
            if (value.Length < tempOtp.Length)
            {
                UIManager.Instance.TextToShow[textIndex - 1].text = string.Empty;
                tempOtp = tempOtp.Substring(0, tempOtp.Length - 1);

                textIndex--;
            }
            else
            {
                tempOtp += value[value.Length - 1];
                EnterOtp(value, 0);
            }
        });

        UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.OTP_if_1_Path)?.onValueChanged.AddListener((value) =>
        {
            if (value.Length < tempOtp.Length)
            {
                UIManager.Instance.TextToShow[textIndex - 1].text = string.Empty;
                tempOtp = tempOtp.Substring(0, tempOtp.Length - 1);

                textIndex--;
            }
            else
            {
                tempOtp += value[value.Length - 1];
                EnterOtp(value, 1);
            }
        });

        UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.OTP_if_2_Path)?.onValueChanged.AddListener((value) =>
        {
            if (value.Length < tempOtp.Length)
            {
                UIManager.Instance.TextToShow[textIndex - 1].text = string.Empty;
                tempOtp = tempOtp.Substring(0, tempOtp.Length - 1);

                textIndex--;
            }
            else
            {
                tempOtp += value[value.Length - 1];
                EnterOtp(value, 2);
            }
        });

        UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.OTP_if_3_Path)?.onValueChanged.AddListener((value) =>
        {
            if (value.Length < tempOtp.Length)
            {
                UIManager.Instance.TextToShow[textIndex - 1].text = string.Empty;
                tempOtp = tempOtp.Substring(0, tempOtp.Length - 1);

                textIndex--;
            }
            else
            {
                tempOtp += value[value.Length - 1];
                EnterOtp(value, 3);
            }
        });

        UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.OTP_if_4_Path)?.onValueChanged.AddListener((value) =>
        {
            if (value.Length < tempOtp.Length)
            {
                UIManager.Instance.TextToShow[textIndex - 1].text = string.Empty;
                tempOtp = tempOtp.Substring(0, tempOtp.Length - 1);

                textIndex--;
            }
            else
            {
                tempOtp += value[value.Length - 1];
                EnterOtp(value, 4);
            }
        });

        UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.OTP_if_5_Path)?.onValueChanged.AddListener((value) =>
        {
            if (value.Length < tempOtp.Length)
            {
                UIManager.Instance.TextToShow[textIndex - 1].text = string.Empty;
                tempOtp = tempOtp.Substring(0, tempOtp.Length - 1);

                textIndex--;
            }
            else
            {
                tempOtp += value[value.Length - 1];
                EnterOtp(value, 5);
            }

        });

        #endregion

        #region PlayWithFriend

        UIManager.Instance.SetButtonListener(UI_Library.Button, UI_Library.PWF_JoinRoom_button_Path, () =>
        {
            AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick);
            UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.JoinRoomCode_if_Path).text = string.Empty;
        });

        #endregion

        #region Play Offline
        UIManager.Instance.SetButtonListener(UI_Library.Button, UI_Library.PlayOffline_button_Path, () =>
        {
            AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick);
            // GameInfo.gameMode = GameMode.offline;
            UIManager.Instance.GetPanel(UI_Library.Panel, UI_Library.OfflineGameSetup_Panel_Path).SetActive(true);
        });
        UIManager.Instance.SetButtonListener(UI_Library.Button, UI_Library.OfflineStartGame_button_Path, () =>
        {
            AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick);
            GameInfo.gameMode = GameMode.offline;
            UIManager.Instance.GetPanel(UI_Library.Panel, UI_Library.Loading_Panel_Path).SetActive(true);

            DOTween.KillAll();
            SceneManager.LoadScene("Game");
        });
        #endregion

        #region DiamondTable


        UIManager.Instance.SetButtonListener(UI_Library.Button, UI_Library.DiamondStartGame_button_Path, () =>
        {
            AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick);
            CheckTableType();
            if (GlobalVariables.TableType == "Red Diamond Table")
            {

                if (GlobalVariables.TableTypeCost <= PlayerState.redDiamonds)
                {
                    JSONObject data = new JSONObject();
                    data.AddField("numberOfRounds", GlobalVariables.numberOfRounds.ToString());
                    data.AddField("timeForEveryMove", GlobalVariables.timeForEveryMove.ToString());
                    data.AddField("tableType", GlobalVariables.TableType);
                    SocketController.instance.Emit(SocketSystem.JoinRoom_SE, data);
                    UnityEngine.Debug.Log("Emit Sent : joinRoom");
                    UnityEngine.Debug.Log("Table Type" + GlobalVariables.TableType);
                    SettingDiamondTableTypeInformation(3);
                    //GameManager.Instance.SettingAccurateDiamondTableInformationHeadingText(3);

                    UIManager.Instance.DeactivateAllPanels();
                    UIManager.Instance.ActivatePanel(UI_Library.Panel, UI_Library.MatchMaking_Panel_Path, true, false);

                }
                else
                {
                    HelperUtil.ShowMessage("Insufficient Diamonds for " + GlobalVariables.TableType + ".", "الماس غير كاف ل" + GlobalVariables.TableType, hidePrimaryButton: false);
                }
            }
            else if (GlobalVariables.TableType == "Yellow Diamond Table")
            {

                if (GlobalVariables.TableTypeCost <= PlayerState.yellowDiamonds)
                {
                    JSONObject data = new JSONObject();
                    data.AddField("numberOfRounds", GlobalVariables.numberOfRounds.ToString());
                    data.AddField("timeForEveryMove", GlobalVariables.timeForEveryMove.ToString());
                    data.AddField("tableType", GlobalVariables.TableType);
                    SocketController.instance.Emit(SocketSystem.JoinRoom_SE, data);
                    UnityEngine.Debug.Log("Emit Sent : joinRoom");
                    UnityEngine.Debug.Log("Table Type" + GlobalVariables.TableType);
                    SettingDiamondTableTypeInformation(1);
                    //GameManager.Instance.SettingAccurateDiamondTableInformationHeadingText(1);

                    UIManager.Instance.DeactivateAllPanels();
                    UIManager.Instance.ActivatePanel(UI_Library.Panel, UI_Library.MatchMaking_Panel_Path, true, false);

                }
                else
                {
                    HelperUtil.ShowMessage("Insufficient Diamonds for " + GlobalVariables.TableType + ".", "الماس غير كاف ل" + GlobalVariables.TableType, hidePrimaryButton: false);
                }
            }
            else if (GlobalVariables.TableType == "Blue Diamond Table")
            {

                if (GlobalVariables.TableTypeCost <= PlayerState.blueDiamonds)
                {
                    JSONObject data = new JSONObject();
                    data.AddField("numberOfRounds", GlobalVariables.numberOfRounds.ToString());
                    data.AddField("timeForEveryMove", GlobalVariables.timeForEveryMove.ToString());
                    data.AddField("tableType", GlobalVariables.TableType);
                    SocketController.instance.Emit(SocketSystem.JoinRoom_SE, data);
                    UnityEngine.Debug.Log("Emit Sent : joinRoom");
                    UnityEngine.Debug.Log("Table Type" + GlobalVariables.TableType);
                    SettingDiamondTableTypeInformation(2);
                    //GameManager.Instance.SettingAccurateDiamondTableInformationHeadingText(2);

                    UIManager.Instance.DeactivateAllPanels();
                    UIManager.Instance.ActivatePanel(UI_Library.Panel, UI_Library.MatchMaking_Panel_Path, true, false);

                }
                else
                {
                    HelperUtil.ShowMessage("Insufficient Diamonds for " + GlobalVariables.TableType + ".", "الماس غير كاف ل" + GlobalVariables.TableType, hidePrimaryButton: false);
                }
            }

        });

        #endregion

        #region --------- Friends Module -------------

        UIManager.Instance.SetButtonListener(UI_Library.Button, UI_Library.Friends_button_Path, () =>
        {
            AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick);
            //InitializingAndEmptyLeaderboardScreensData(); // Initializing And Empty LeaderboardScreensData

            UIManager.Instance.GetImage(UI_Library.Image, UI_Library.NoUsersFound_screen_Path).gameObject.SetActive(false);
            UIManager.Instance.GetImage(UI_Library.Image, UI_Library.NoFriendsYet_screen_Path).gameObject.SetActive(false);
            UIManager.Instance.GetImage(UI_Library.Image, UI_Library.NoFriendRequests_screen_Path).gameObject.SetActive(false);

            // AddFriends scrollView 
            var scrollView = UIManager.Instance.GetAllUICategories().Find(UIReference => UIReference.name == "ScrollView").references.Find((uireference) => uireference.name == "AddFriends_scrollView");

            var addfriendsscrollview = scrollView.uiElement.transform.parent;

            var addfriendsScrollRect = scrollView.uiElement;

            addfriendsScrollRect.GetComponent<ScrollRect>().verticalNormalizedPosition = 1;

            ContentSizeFitter contentSizeFitter = scrollView.uiElement.GetComponentInChildren<ContentSizeFitter>();

            OnAddFriendsMenuButtonClick(_playerSearchText, 150, (int)FriendTypePrefab.addFriend, contentSizeFitter.transform, "AddFriendsScreen");
        });
        UIManager.Instance.SetButtonListener(UI_Library.Button, UI_Library.AddFriends_button_Path, () =>
        {
            AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick);
            //InitializingAndEmptyLeaderboardScreensData(); // Initializing And Empty LeaderboardScreensData

            UIManager.Instance.GetImage(UI_Library.Image, UI_Library.NoUsersFound_screen_Path).gameObject.SetActive(false);
            UIManager.Instance.GetImage(UI_Library.Image, UI_Library.NoFriendsYet_screen_Path).gameObject.SetActive(false);
            UIManager.Instance.GetImage(UI_Library.Image, UI_Library.NoFriendRequests_screen_Path).gameObject.SetActive(false);

            // AddFriends scrollView 
            var scrollView = UIManager.Instance.GetAllUICategories().Find(UIReference => UIReference.name == "ScrollView").references.Find((uireference) => uireference.name == "AddFriends_scrollView");

            var addfriendsscrollview = scrollView.uiElement.transform.parent;

            var addfriendsScrollRect = scrollView.uiElement;

            addfriendsScrollRect.GetComponent<ScrollRect>().verticalNormalizedPosition = 1;

            ContentSizeFitter contentSizeFitter = scrollView.uiElement.GetComponentInChildren<ContentSizeFitter>();

            OnAddFriendsMenuButtonClick(_playerSearchText, 150, (int)FriendTypePrefab.addFriend, contentSizeFitter.transform, "AddFriendsScreen");
        });
        UIManager.Instance.SetButtonListener(UI_Library.Button, UI_Library.MyFriends_button_Path, () =>
        {
            AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick);
            //InitializingAndEmptyLeaderboardScreensData(); // Initializing And Empty LeaderboardScreensData

            UIManager.Instance.GetImage(UI_Library.Image, UI_Library.NoUsersFound_screen_Path).gameObject.SetActive(false);
            UIManager.Instance.GetImage(UI_Library.Image, UI_Library.NoFriendsYet_screen_Path).gameObject.SetActive(false);
            UIManager.Instance.GetImage(UI_Library.Image, UI_Library.NoFriendRequests_screen_Path).gameObject.SetActive(false);

            AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick);

            // MyFriends scrollView 
            var scrollView = UIManager.Instance.GetAllUICategories().Find(UIReference => UIReference.name == "ScrollView").references.Find((uireference) => uireference.name == "MyFriends_scrollView");

            var addfriendsscrollview = scrollView.uiElement.transform.parent;

            var addfriendsScrollRect = scrollView.uiElement;

            addfriendsScrollRect.GetComponent<ScrollRect>().verticalNormalizedPosition = 1;

            ContentSizeFitter contentSizeFitter = scrollView.uiElement.GetComponentInChildren<ContentSizeFitter>();

            //FriendType Selected : friend
            int _friendTypeInt = (int)FriendType.friend; // Example value, you can set it to 0, 1, or 2
            string _friendType = _friendTypeInt == 0 ? "sent" : (_friendTypeInt == 1 ? "received" : "friend");

            OnMyFriendMenuButtonClick(_friendType, 150, (int)FriendTypePrefab.unFriend, contentSizeFitter.transform, "MyFriends_scrollView");

            EmptySearchBarIF();
        });
        UIManager.Instance.SetButtonListener(UI_Library.Button, UI_Library.FriendRequest_button_Path, () =>
        {
            AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick);
            //InitializingAndEmptyLeaderboardScreensData(); // Initializing And Empty LeaderboardScreensData

            UIManager.Instance.GetImage(UI_Library.Image, UI_Library.NoUsersFound_screen_Path).gameObject.SetActive(false);
            UIManager.Instance.GetImage(UI_Library.Image, UI_Library.NoFriendsYet_screen_Path).gameObject.SetActive(false);
            UIManager.Instance.GetImage(UI_Library.Image, UI_Library.NoFriendRequests_screen_Path).gameObject.SetActive(false);

            AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick);

            // FriendRequests scrollView 
            var scrollView = UIManager.Instance.GetAllUICategories().Find(UIReference => UIReference.name == "ScrollView").references.Find((uireference) => uireference.name == "FriendRequests_scrollView");

            var addfriendsscrollview = scrollView.uiElement.transform.parent;

            var addfriendsScrollRect = scrollView.uiElement;

            addfriendsScrollRect.GetComponent<ScrollRect>().verticalNormalizedPosition = 1;

            ContentSizeFitter contentSizeFitter = scrollView.uiElement.GetComponentInChildren<ContentSizeFitter>();

            //FriendType Selected : received
            int _friendTypeInt = (int)FriendType.received; // Example value, you can set it to 0, 1, or 2
            string _friendType = _friendTypeInt == 0 ? "sent" : (_friendTypeInt == 1 ? "received" : "friend");

            OnFriendRequestMenuButtonClick(_friendType, 150, (int)FriendTypePrefab.acceptRejectFriend, contentSizeFitter.transform, "FriendRequests_scrollView");

            EmptySearchBarIF();

            UnityEngine.Debug.Log("BT3 ::: ");
            ButtonsWithPanels.instance.addFriendButton.transition = Selectable.Transition.SpriteSwap;
            ButtonsWithPanels.instance.myFriendButton.transition = Selectable.Transition.SpriteSwap;
            ButtonsWithPanels.instance.invitefriendButton.transition = Selectable.Transition.SpriteSwap;

            ButtonsWithPanels.instance.friendRequestButton.transition = Selectable.Transition.SpriteSwap;
        });
        UIManager.Instance.SetButtonListener(UI_Library.Button, UI_Library.InviteFriends_FriendModule_button_Path, () =>
        {
            AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick);
            //InitializingAndEmptyLeaderboardScreensData(); // Initializing And Empty LeaderboardScreensData

            UIManager.Instance.GetImage(UI_Library.Image, UI_Library.NoUsersFound_screen_Path).gameObject.SetActive(false);
            UIManager.Instance.GetImage(UI_Library.Image, UI_Library.NoFriendsYet_screen_Path).gameObject.SetActive(false);
            UIManager.Instance.GetImage(UI_Library.Image, UI_Library.NoFriendRequests_screen_Path).gameObject.SetActive(false);

            EmptySearchBarIF();

            ButtonWithPanelsManager.instance.SwitchCategory("InviteFriends_screen");
        });
        #endregion --------- Friends Module -------------

        #region ----------- LEADERBOARD POST -----------

        UIManager.Instance.SetButtonListener(UI_Library.Button, UI_Library.Leaderboard_button_Path, () =>
        {
            AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick);

            InitializingAndEmptyLeaderboardScreensData(); // Initializing And Empty LeaderboardScreensData

            // LeaderBoard Overall
            var scrollView = UIManager.Instance.GetAllUICategories().Find(UIReference => UIReference.name == "ScrollView").references.Find((uireference) => uireference.name == "Overall_scrollView");

            var leaderboardScrollRect = scrollView.uiElement;

            leaderboardScrollRect.GetComponent<ScrollRect>().verticalNormalizedPosition = 1;

            var overall = scrollView.uiElement.transform.parent;

            ContentSizeFitter contentSizeFitter = scrollView.uiElement.GetComponentInChildren<ContentSizeFitter>();

            GameObject topThreePlayers = overall.GetComponentInChildren<HorizontalLayoutGroup>().gameObject;

            UnityEngine.Debug.Log(topThreePlayers.gameObject.name);

            OnDefaultLeaderboardButtonClick(150, contentSizeFitter.transform, topThreePlayers.transform, "Overall");

            //Empty searchUsersIF InputField
            InputField searchUsersIF = UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.SearchUsers_InputField_Path);
            searchUsersIF.text = "";
        });
        UIManager.Instance.SetButtonListener(UI_Library.Button, UI_Library.Daily_button_Path, () =>
        {
            AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick);

            InitializingAndEmptyLeaderboardScreensData(); // Initializing And Empty LeaderboardScreensData

            // LeaderBoard Daily
            var scrollView = UIManager.Instance.GetAllUICategories().Find(UIReference => UIReference.name == "ScrollView").references.Find((uireference) => uireference.name == "Daily_scrollView");

            var leaderboardScrollRect = scrollView.uiElement;

            leaderboardScrollRect.GetComponent<ScrollRect>().verticalNormalizedPosition = 1;

            var overall = scrollView.uiElement.transform.parent;

            ContentSizeFitter contentSizeFitter = scrollView.uiElement.GetComponentInChildren<ContentSizeFitter>();

            GameObject topThreePlayers = overall.GetComponentInChildren<HorizontalLayoutGroup>().gameObject;

            UnityEngine.Debug.Log(topThreePlayers.gameObject.name);

            OnDailyButtonClick(5, contentSizeFitter.transform, topThreePlayers.transform, "Daily");

        });
        UIManager.Instance.SetButtonListener(UI_Library.Button, UI_Library.Weekly_button_Path, () =>
        {
            AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick);

            InitializingAndEmptyLeaderboardScreensData(); // Initializing And Empty LeaderboardScreensData

            // LeaderBoard Weekly
            var scrollView = UIManager.Instance.GetAllUICategories().Find(UIReference => UIReference.name == "ScrollView").references.Find((uireference) => uireference.name == "Weekly_scrollView");

            var leaderboardScrollRect = scrollView.uiElement;

            leaderboardScrollRect.GetComponent<ScrollRect>().verticalNormalizedPosition = 1;

            var overall = scrollView.uiElement.transform.parent;

            ContentSizeFitter contentSizeFitter = scrollView.uiElement.GetComponentInChildren<ContentSizeFitter>();

            GameObject topThreePlayers = overall.GetComponentInChildren<HorizontalLayoutGroup>().gameObject;

            UnityEngine.Debug.Log(topThreePlayers.gameObject.name);

            OnWeeklyButtonClick(7, contentSizeFitter.transform, topThreePlayers.transform, "Weekly");

        });
        UIManager.Instance.SetButtonListener(UI_Library.Button, UI_Library.Monthly_button_Path, () =>
        {
            AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick);

            InitializingAndEmptyLeaderboardScreensData(); // Initializing And Empty LeaderboardScreensData

            // LeaderBoard Monthly
            var scrollView = UIManager.Instance.GetAllUICategories().Find(UIReference => UIReference.name == "ScrollView").references.Find((uireference) => uireference.name == "Monthly_scrollView");

            var leaderboardScrollRect = scrollView.uiElement;

            leaderboardScrollRect.GetComponent<ScrollRect>().verticalNormalizedPosition = 1;

            var overall = scrollView.uiElement.transform.parent;

            ContentSizeFitter contentSizeFitter = scrollView.uiElement.GetComponentInChildren<ContentSizeFitter>();

            GameObject topThreePlayers = overall.GetComponentInChildren<HorizontalLayoutGroup>().gameObject;

            UnityEngine.Debug.Log(topThreePlayers.gameObject.name);

            OnMonthlyButtonClick(28, contentSizeFitter.transform, topThreePlayers.transform, "Monthly");
        });
        UIManager.Instance.SetButtonListener(UI_Library.Button, UI_Library.Yearly_button_Path, () =>
        {
            AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick);

            InitializingAndEmptyLeaderboardScreensData(); // Initializing And Empty LeaderboardScreensData

            // LeaderBoard Yearly
            var scrollView = UIManager.Instance.GetAllUICategories().Find(UIReference => UIReference.name == "ScrollView").references.Find((uireference) => uireference.name == "Yearly_scrollView");

            var leaderboardScrollRect = scrollView.uiElement;

            leaderboardScrollRect.GetComponent<ScrollRect>().verticalNormalizedPosition = 1;

            var overall = scrollView.uiElement.transform.parent;

            ContentSizeFitter contentSizeFitter = scrollView.uiElement.GetComponentInChildren<ContentSizeFitter>();

            GameObject topThreePlayers = overall.GetComponentInChildren<HorizontalLayoutGroup>().gameObject;

            UnityEngine.Debug.Log(topThreePlayers.gameObject.name);

            OnYearlyButtonClick(365, contentSizeFitter.transform, topThreePlayers.transform, "Yearly");
        });
        UIManager.Instance.SetButtonListener(UI_Library.Button, UI_Library.Overall_button_Path, () =>
        {
            AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick);

            InitializingAndEmptyLeaderboardScreensData(); // Initializing And Empty LeaderboardScreensData

            // LeaderBoard Yearly
            var scrollView = UIManager.Instance.GetAllUICategories().Find(UIReference => UIReference.name == "ScrollView").references.Find((uireference) => uireference.name == "Overall_scrollView");

            var leaderboardScrollRect = scrollView.uiElement;

            leaderboardScrollRect.GetComponent<ScrollRect>().verticalNormalizedPosition = 1;

            var overall = scrollView.uiElement.transform.parent;

            ContentSizeFitter contentSizeFitter = scrollView.uiElement.GetComponentInChildren<ContentSizeFitter>();

            GameObject topThreePlayers = overall.GetComponentInChildren<HorizontalLayoutGroup>().gameObject;

            UnityEngine.Debug.Log(topThreePlayers.gameObject.name);

            OnOverallButtonClick(150, contentSizeFitter.transform, topThreePlayers.transform, "Overall");
        });

        #endregion ----------- LEADERBOARD POST -----------

        #region -------------  Settings || InGameSettings -------------

        UIManager.Instance.SetButtonListener(UI_Library.Button, UI_Library.Logout_button_Path, () =>
        {
            AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick); UIManager.Instance.GetImage(UI_Library.Image, UI_Library.LogOutPopup_Path).gameObject.SetActive(true);
        });

        UIManager.Instance.SetButtonListener(UI_Library.Button, UI_Library.LogOutYes_button_Path, () =>
        {
            AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick); LogOut();
        });

        UIManager.Instance.SetButtonListener(UI_Library.Button, UI_Library.LeftToggle_Path, () =>
        {
            AudioManager.instance.OnToggleAudioSource();

        });
        UIManager.Instance.SetButtonListener(UI_Library.Button, UI_Library.RightToggle_Path, () =>
        {

            AudioManager.instance.OnToggleAudioSource();

        });

        UIManager.Instance?.SetButtonListener(UI_Library.Button, UI_Library.English_AudioLeftToggle_Button_Path, () => { LocaleSelector.Instance.ChangeLocale(1); AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick); });
        UIManager.Instance?.SetButtonListener(UI_Library.Button, UI_Library.Arabic_AudioRightToggle_Button_Path, () => { LocaleSelector.Instance.ChangeLocale(0); AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick); });


        /*UIManager.Instance?.SetButtonListener(UI_Library.Button, UI_Library.English_AudioLeftToggle_Button_ID, () => { LocaleSelector.Instance.ChangeLocale(1); AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick); });
        UIManager.Instance?.SetButtonListener(UI_Library.Button, UI_Library.Arabic_AudioRightToggle_Button_ID, () => { LocaleSelector.Instance.ChangeLocale(0); AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick); });*/


        #endregion -------------  Settings || InGameSettings -------------

        #region Verification

        UIManager.Instance.SetButtonListener(UI_Library.Image, UI_Library.EmailVerified_image_Path, () =>
        {
            Dictionary<string, object> param = new Dictionary<string, object>
        {
            {"type", "email"},
        };
            SessionManager.Instance.VerificationOfMobileAndEmail(param, onSuccess: (response, responseCode) =>
            {
                UnityEngine.Debug.Log("Response" + response);
                HelperUtil.ShowMessage("The verification mail has been sent to your Email ID.", "تم إرسال بريد التحقق إلى معرف البريد الإلكتروني الخاص بك.", hideSecondaryButton: true);
            }, onError: (errorResponse, errorCode) =>
            {
                UnityEngine.Debug.Log("Error" + errorResponse);
            });
        });

        UIManager.Instance.SetButtonListener(UI_Library.Button, UI_Library.PNumberVerified_image_Path, () =>
        {
            Dictionary<string, object> param = new Dictionary<string, object>
        {
            {"type", "phone"},
        };
            SessionManager.Instance.VerificationOfMobileAndEmail(param, onSuccess: (response, responseCode) =>
            {
                UnityEngine.Debug.Log("Response" + response);
                UIManager.Instance.GetImage(UI_Library.Image, UI_Library.OTP_Holder_Path).gameObject.SetActive(true);
            }, onError: (errorResponse, errorCode) =>
            {
                UnityEngine.Debug.Log("Error" + errorResponse);
            });
        });

        #endregion

        #region ChangePassword

        UIManager.Instance.SetButtonListener(UI_Library.Button, UI_Library.ChangePass_Update_button_Path, () =>
        {
            ChangePassword();
        });

        #endregion
    }

    private void SetInputFieldListner()
    {
        //searchBarInputField.onValueChanged.AddListener(ChangeSearchInputField);
    }

    #endregion

    #region Update Profile
    public void CallUpdateProfile()
    {
        //  UpdateProfile();
    }
    public void RefrainingUserFromEnteringSpaceAsFirstCharacterForUsernameInEditProfile()
    {
        isCurrentlyOnEditProfNoSpaceForFirstInput = true;
        EditProfilePanelInputField.onValueChanged.AddListener(OnNameChanged);
        //inputField.onValueChanged.AddListener(OnNameChanged);
    }
    public void RefrainingUserFromEnteringSpaceAsFirstCharacterForUsernameInCreateProfile()
    {
        isCurrentlyOnCreateProfNoSpaceForFirstInput= true;
        CreateProfileInputField.onValueChanged.AddListener(OnNameChanged);
        //inputField.onValueChanged.AddListener(OnNameChanged);
    }
    public void ManuallySettingOfflineGameMode()
    {
        GameInfo.gameMode = GameMode.offline;
        Debug.Log("Game mode was set to offline");
    }
    private void OnNameChanged(string input)
    {
        // If the input starts with a space, reset it
        if (input.Length > 0 && input[0] == ' ')
        {
            // Reset the text to the same string without the first space
            if(isCurrentlyOnEditProfNoSpaceForFirstInput)
            {
                EditProfilePanelInputField.text = input.Substring(1);
            }
            else if(isCurrentlyOnCreateProfNoSpaceForFirstInput)
            {
                CreateProfileInputField.text = input.Substring(1);
            }
            
        }
    }
    public void RemoveInputFieldListnerForEditProfile()
    {
        isCurrentlyOnEditProfNoSpaceForFirstInput = false;
        EditProfilePanelInputField.onValueChanged.RemoveListener(OnNameChanged);
    }
    public void RemoveInputFieldListnerForCreateProfile()
    {
        isCurrentlyOnCreateProfNoSpaceForFirstInput = false;
        CreateProfileInputField.onValueChanged.RemoveListener(OnNameChanged);
    }

    private void UpdateProfile()
    {
        GettingAccurateAvatarId();
        string username = UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.MyProfile_Username_if_Path).text;
        string email = UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.MyProfile_Email_if_Path).text;
        string phone = UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.MyProfile_PNumber_if_Path).text;
        string countryCode = UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.MyProfile_CountryCode_if_Path).text;
        string country = UIManager.Instance.GetDropdown(UI_Library.Dropdown, UI_Library.MyProfile_Country_dropDown_Path).captionText.text;
        string SecondaryAvatarIdProvider = UIBehaviors.Instance.OldAvatarId;
        string ActualUsernameWithoutSpaces = username.Replace(" ","");
        Debug.Log("PQRST" + countryCode);

        if(Input.GetKeyDown(KeyCode.Space))
        {
            Debug.Log("Space was entered");
        }
        if(ActualUsernameWithoutSpaces.Length==0)
        {
            HelperUtil.ShowMessage("Please enter full name.", "يرجى إدخال الاسم الكامل.");
            return;
        }
        if(ActualUsernameWithoutSpaces.Length < 5)
        {
            HelperUtil.ShowMessage("Full name should be atleast 5 characters long.", "الرجاء إدخال اسم المستخدم.");
            return;
        }
        if (ActualUsernameWithoutSpaces.Length > 20)
        {
            HelperUtil.ShowMessage("Full name must be of maximum 20 characters.", "الرجاء إدخال اسم المستخدم.");
            return;
        }
        if (myProfileAvatarId != UIBehaviors.Instance.OldAvatarId)
        {
            //myProfileAvatarId = UIBehaviors.Instance.OldAvatarId;
            //OnSelectAvatar(myProfileAvatarId);
            SecondaryAvatarIdProvider = myProfileAvatarId;
        }
        if (string.IsNullOrEmpty(username) || string.IsNullOrWhiteSpace(username))
        {
            HelperUtil.ShowMessage("Please enter full name. ", "الرجاء إدخال اسم المستخدم.");
            return;
        }

        if (username.Length < 5)
        {
            HelperUtil.ShowMessage("Full name must be atleast 5 characters long.", "يجب أن يتكون اسم المستخدم من 5 أحرف على الأقل.");
            return;
        }
        if (username.Length > 20)
        {
            HelperUtil.ShowMessage("Full name must be of maximum 20 characters.", "يجب أن يتكون اسم المستخدم من 20 حرفًا كحد أقصى.");
            return;
        }
        if (phone.Length < 10)
        {
            HelperUtil.ShowMessage("Please enter a valid phone number.", "الرجاء إدخال رقم هاتف صالح.");
            return;
            //phone = UIBehaviors.Instance.OldPhoneNum;
        }
        //else if (!RegexUtil.IsEmail(email))
        //{
        //    HelperUtil.ShowMessage("Please enter a valid email.", "الرجاء إدخال بريد إلكتروني صالح.");
        //    return;
        //}
        //else if(countryCode.Length==0)
        //{
        //    Debug.Log("panipuri The default country code is now set to 966");
        //    countryCode = "966";
        //}

        if (!RegexUtil.IsEmail(email))
        {
            HelperUtil.ShowMessage("Please enter a valid email.", "الرجاء إدخال بريد إلكتروني صالح.");
            return;
        }
        if(countryCode.Length > 3)
        {
            HelperUtil.ShowMessage("Please enter a valid country code.", "من فضلك أدخل رمز الدولة صحيحح.");
            return;
        }

        if (countryCode.Length == 0)
        {
            Debug.Log("panipuri The default country code is now set to 966");
            countryCode = "966";
        }
        
        string key = null;


        //checking if we will send avatar or image
        if (string.IsNullOrEmpty(myProfileAvatarId)) key = "image";
        else key = "avatar";
        RemoveInputFieldListnerForEditProfile();
        CountryCodeInputField.interactable = false;
        Debug.Log("1234 This means the country code inputfiled was deactivated in the ui handler updatebuttno click");




        //In the below written dictionary i have changed the avatarId supplying string from previously set "avatarId" to "SecondaryAvatarIdProvider"
        Dictionary<string, object> updateProfileParams = new Dictionary<string, object>
        {
            {"imageType",key },
            {"image",myProfileDP },
            {"avatarId",avatarId},
            {"userName",username },
            {"email",email},
            {"phone",phone},
            {"country",country},
            {"countryCode", "+" + countryCode }
        };

        SessionManager.Instance.UpdateProfile(updateProfileParams, onSuccess: (response, responseCode) =>
        {
            UIBehaviors.Instance.UpdateProfile();
            //show the successfull message
            HelperUtil.ShowMessage("Your profile has been updated successfully!", "تم تحديث ملفك الشخصي بنجاح!");

            SessionManager.Instance.GetUserProfile(null);

        },
        onError: (errorResponse, errorCode) =>
        {
            if(errorResponse== "success :false, message : Phone number already exist.")
            {
                Debug.Log("Phone number already exists in some other account");
            }
            HelperUtil.ShowMessage(errorResponse,errorResponse);
            UnityEngine.Debug.Log(errorResponse);
        });
    }

    private void SetUserDPMyProfile()
    {
        NativeGallery.GetImageFromGallery((path) =>
        {
            if (!string.IsNullOrEmpty(path))
            {
                var userProfileImage = UIManager.Instance.GetImage(UI_Library.Image, UI_Library.MyProfileDp_Image_Path);
                Texture2D image = NativeGallery.LoadImageAtPath(path, 2097152, markTextureNonReadable: false);
                userProfileImage.sprite = Sprite.Create(image, new Rect(0, 0, image.width, image.height), new Vector2(0.5f, 0.5f));
                myProfileDP = image.EncodeToPNG();
                myProfileAvatarId = string.Empty;
            }
        });
    }

    #endregion

    #region NOTIFICATION

    public void GetProfile()
    {
        deviceToken = SystemInfo.deviceUniqueIdentifier;
        if (!string.IsNullOrEmpty(SessionManager.SessionKey))
        {
            SessionManager.Instance.GetProfile(onSuccess: (response, responseCode) =>
            {
                UnityEngine.Debug.Log("Get Profile Hit" + response);
                GetProfile profileResponse = JsonUtility.FromJson<GetProfile>(response);

                if (FriendNotificationManager.instance._title != null && FriendNotificationManager.instance._title == "friend request")
                {
                    UIManager.Instance.ShowPopup("FRIEND REQUEST RECEIVED", "You have a friend request.", primaryButtonText: "OK", onPrimary: () =>
                    {

                        // Perform any action here if wants
                        if (ButtonsWithPanels.instance.addFriendButton != null && ButtonsWithPanels.instance.myFriendButton != null && ButtonsWithPanels.instance.friendRequestButton != null && ButtonsWithPanels.instance.customSelectedSprite != null && ButtonsWithPanels.instance.customUnSelectedSprite != null)
                        {
                            #region -------- Data Manipulation --------


                            UIManager.Instance.DeactivatePanel(UI_Library.Panel, UI_Library.Login_Panel_Path); //1
                            UIManager.Instance.ActivatePanel(UI_Library.Panel, UI_Library.MainMenu_Panel_Path, true, false); //2

                            // HomeScreen Deactivating
                            GameObject homeScreen = UIManager.Instance.GetAllUICategories().Find(UIReference => UIReference.name == "Unknown").references.Find((uireference) => uireference.name == "HomeScreen").uiElement;
                            homeScreen.SetActive(false);
                            // StoreScreen Deactivating
                            GameObject storeScreen = UIManager.Instance.GetAllUICategories().Find(UIReference => UIReference.name == "Unknown").references.Find((uireference) => uireference.name == "StoreScreen").uiElement;
                            storeScreen.SetActive(false);
                            // leaderboardScreen Deactivating
                            GameObject leaderboardScreen = UIManager.Instance.GetAllUICategories().Find(UIReference => UIReference.name == "Unknown").references.Find((uireference) => uireference.name == "LeaderboardScreen").uiElement;
                            leaderboardScreen.SetActive(false);
                            // settingsScreen Deactivating
                            GameObject settingsScreen = UIManager.Instance.GetAllUICategories().Find(UIReference => UIReference.name == "Unknown").references.Find((uireference) => uireference.name == "SettingScreen").uiElement;
                            settingsScreen.SetActive(false);
                            // settingsScreen Deactivating
                            GameObject socialMediaHandlesScreen = UIManager.Instance.GetAllUICategories().Find(UIReference => UIReference.name == "Unknown").references.Find((uireference) => uireference.name == "SocialMediaHandles").uiElement;
                            socialMediaHandlesScreen.SetActive(false);

                            // StoreScreen Activating
                            GameObject friendsScreen = UIManager.Instance.GetAllUICategories().Find(UIReference => UIReference.name == "Unknown").references.Find((uireference) => uireference.name == "FriendsScreen").uiElement;
                            friendsScreen.SetActive(true);

                            // addFriendsScreen Deactivating
                            Image addFriendsScreen = UIManager.Instance.GetImage(UI_Library.Image, UI_Library.AddFriendsScreen_Path);
                            addFriendsScreen.gameObject.SetActive(false);
                            // inviteFriendsScreen Deactivating
                            Image inviteFriendsScreen = UIManager.Instance.GetImage(UI_Library.Image, UI_Library.InviteFriends_screen_Path);
                            inviteFriendsScreen.gameObject.SetActive(false);

                            // MyFriends_scrollView_Screen Deactivating
                            UIManager.Instance.GetScrollView(UI_Library.ScrollView, UI_Library.MyFriends_scrollView_Path).gameObject.SetActive(false);
                            // FriendRequests_scrollView_Screen Activating
                            UIManager.Instance.GetScrollView(UI_Library.ScrollView, UI_Library.FriendRequests_scrollView_Path).gameObject.SetActive(true);

                            if (ButtonsWithPanels.instance.addFriendButton != null && ButtonsWithPanels.instance.myFriendButton != null && ButtonsWithPanels.instance.friendRequestButton != null && ButtonsWithPanels.instance.customSelectedSprite != null && ButtonsWithPanels.instance.customUnSelectedSprite != null)
                            {
                                ButtonsWithPanels.instance.addFriendButton.transition = Selectable.Transition.None;
                                ButtonsWithPanels.instance.myFriendButton.transition = Selectable.Transition.None;
                                ButtonsWithPanels.instance.invitefriendButton.transition = Selectable.Transition.None;

                                ButtonsWithPanels.instance.friendRequestButton.transition = Selectable.Transition.None;

                                ButtonsWithPanels.instance.addFriendButton.GetComponent<Image>().sprite = ButtonsWithPanels.instance.customUnSelectedSprite;
                                ButtonsWithPanels.instance.myFriendButton.GetComponent<Image>().sprite = ButtonsWithPanels.instance.customUnSelectedSprite;
                                ButtonsWithPanels.instance.invitefriendButton.GetComponent<Image>().sprite = ButtonsWithPanels.instance.customUnSelectedSprite;

                                ButtonsWithPanels.instance.friendRequestButton.GetComponent<Image>().sprite = ButtonsWithPanels.instance.customSelectedSprite;

                            }

                            OnFriendRequestNotification(); //OnFriendRequestNotification Actions
                            #endregion -------- Data Manipulation --------
                        }
                    }, showSecondaryButton: false);
                    ResettingNotificationData(); //ResettingNotificationData Action
                }
                else if (!UIManager.Instance.IsRoomJoined)
                {
                    UIManager.Instance.ActivatePanel(UI_Library.Panel, UI_Library.MainMenu_Panel_Path);
                    UIManager.Instance.DeactivatePanel(UI_Library.Panel, UI_Library.Loading_Panel_Path);
                    UIManager.Instance.DeactivatePanel(UI_Library.Panel, UI_Library.Login_Panel_Path);

                }

                // Activating AddFriendScreenContent
                UpdateAddFriendScreen(_playerSearchText, (int)FriendTypePrefab.addFriend);

                UIManager.Instance.SetTextContent(UI_Library.Text, UI_Library.PlayerName_text_Path, profileResponse.data.name);
                UIManager.Instance.SetTextContent(UI_Library.Text, UI_Library.MyProfile_Username_if_Path, profileResponse.data.userName);
                UIManager.Instance.SetTextContent(UI_Library.Text, UI_Library.MyProfile_PNumber_if_Path, profileResponse.data.phone);
                UIManager.Instance.SetTextContent(UI_Library.Text, UI_Library.MyProfile_Email_if_Path, profileResponse.data.email);

                UIManager.Instance.GetImage(UI_Library.Image, UI_Library.MainMenuProfileDP_Path).SetSprite(SessionManager.Instance.apiConfig.protocol + SessionManager.Instance.apiConfig.baseURL + "/" + profileResponse.data.image);
                UIManager.Instance.GetImage(UI_Library.Image, UI_Library.MainMenuProfileDP_Path).GetComponent<AspectRatioFitter>().aspectRatio = 1;

                if (!string.IsNullOrEmpty(profileResponse.data.image)) UIManager.Instance.GetImage(UI_Library.Image, UI_Library.ProfileImage_Path).SetSprite(SessionManager.Instance.apiConfig.baseURL + profileResponse.data.image);
            }, onError: (errorResponse, errorCode) =>
            {
                UnityEngine.Debug.LogWarning("Error : " + errorResponse);
            });
        }
        else
        {
            UIManager.Instance.DeactivatePanel(UI_Library.Panel, UI_Library.Loading_Panel_Path);
            UIManager.Instance.ActivatePanel(UI_Library.Panel, UI_Library.Login_Panel_Path);
        }
        //GettingAccurateNotificationCount();
    }

    private void ResettingNotificationData()
    {
        FriendNotificationManager.instance._title = null;
    }

    public void OnFirebaseNotification(string _firebasenotificationcontent)
    {
        // AddFriends scrollView 
        var scrollView = UIManager.Instance.GetAllUICategories().Find(UIReference => UIReference.name == "ScrollView").references.Find((uireference) => uireference.name == "Notifications Scroll View");

        var addfriendsscrollview = scrollView.uiElement.transform.parent;

        ContentSizeFitter contentSizeFitter = scrollView.uiElement.GetComponentInChildren<ContentSizeFitter>();

        FriendNotificationManager.instance.OnFriendNotifications(_firebasenotificationcontent, contentSizeFitter.transform);
    }

    public void OnFriendRequestNotification()
    {
        UIManager.Instance.GetImage(UI_Library.Image, UI_Library.NoUsersFound_screen_Path).gameObject.SetActive(false);
        UIManager.Instance.GetImage(UI_Library.Image, UI_Library.NoFriendsYet_screen_Path).gameObject.SetActive(false);
        UIManager.Instance.GetImage(UI_Library.Image, UI_Library.NoFriendRequests_screen_Path).gameObject.SetActive(false);

        AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick);

        // AddFriends scrollView 
        var scrollView = UIManager.Instance.GetAllUICategories().Find(UIReference => UIReference.name == "ScrollView").references.Find((uireference) => uireference.name == "FriendRequests_scrollView");

        var addfriendsscrollview = scrollView.uiElement.transform.parent;

        ContentSizeFitter contentSizeFitter = scrollView.uiElement.GetComponentInChildren<ContentSizeFitter>();

        //FriendType Selected : received
        int _friendTypeInt = (int)FriendType.received; // Example value, you can set it to 0, 1, or 2
        string _friendType = _friendTypeInt == 0 ? "sent" : (_friendTypeInt == 1 ? "received" : "friend");

        OnFriendRequestMenuButtonClick(_friendType, 150, (int)FriendTypePrefab.acceptRejectFriend, contentSizeFitter.transform, "FriendRequests_scrollView");

        EmptySearchBarIF();
    }

    /// <summary>
    /// Handles the count of notification (bell icon)
    /// </summary>
    public void OnRecievedNotification()
    {
        // Socket handling
    }

    public void SpawnNotifications()
    {

        Transform content = UIManager.Instance.GetUIReference(UI_Library.Unknown, UI_Library.NotificationsContent_Path).transform;

        DeleteChildren(content);
        Dictionary<string, object> param = new Dictionary<string, object>
        {
            {"limit", 30},
            {"offset", 0}
        };

        SessionManager.Instance.GetNotificationList(param, onSuccess: (response, responseCode) =>
        {
            UIManager.Instance.DeactivateAllPanels();
            UIManager.Instance.ActivatePanel(UI_Library.Panel, UI_Library.Loading_Panel_Path);

            HelperUtil.CallAfterDelay(() =>
            {
                UIManager.Instance.DeactivateAllPanels();
                UIManager.Instance.ActivatePanel(UI_Library.Panel, UI_Library.Notifications_Panel_Path);
                //notification List Handling
                GetNotificationList getNotificationList = JsonUtility.FromJson<GetNotificationList>(response);
                for (int i = 0; i < getNotificationList.data.Count; i++)
                {
                    GameObject go = Instantiate(HelperUtil.GameLibrary.notificationPrefab, content);

                    go.GetComponentInChildren<Text>().text = getNotificationList.data[i].description;
                }

                UnityEngine.Debug.Log("notifiaction Response::::" + response);
            }, 3f);

        }, onError: (errorResponse, errorCode) =>
        {
            GetNotificationList getNotificationList = JsonUtility.FromJson<GetNotificationList>(errorResponse);
            HelperUtil.ShowSecondaryMessage(getNotificationList.message, getNotificationList.message, actionData: new MessageActionData(primaryAction: () =>
            {
                UIManager.Instance.DeactivateAllPanels();
                UIManager.Instance.ActivatePanel(UI_Library.Panel, UI_Library.MainMenu_Panel_Path, deactivateOthers: true);
            }), hideSecondaryButton: true);
        });

    }

    #endregion

    #region Create New Profile

    void CreateNewProfile()
    {
        RefrainingUserFromEnteringSpaceAsFirstCharacterForUsernameInCreateProfile();
        fullName = UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.CNP_Name_if_Path).text;
        Dropdown day = UIManager.Instance.GetDropdown(UI_Library.Dropdown, UI_Library.Day_dropDown_Path);
        Dropdown month = UIManager.Instance.GetDropdown(UI_Library.Dropdown, UI_Library.Month_dropDown_Path);
        Dropdown year = UIManager.Instance.GetDropdown(UI_Library.Dropdown, UI_Library.Year_dropDown_Path);
        DOB = day.captionText.text + month.captionText.text + year.captionText.text;
        Dropdown country = UIManager.Instance.GetDropdown(UI_Library.Dropdown, UI_Library.SelectCountry_dropDown_Path);
        string ActualFullNameAtCreateProfilePanel = fullName.Replace(" ","");
        this.country = country.captionText.text;


        if (ActualFullNameAtCreateProfilePanel.Length == 0)
        {
            HelperUtil.ShowMessage("Please enter full name.", "يرجى إدخال الاسم الكامل.");
            return;
        }
        if (ActualFullNameAtCreateProfilePanel.Length < 5)
        {
            HelperUtil.ShowMessage("Full name should be atleast 5 characters long.", "الرجاء إدخال اسم المستخدم.");
            return;
        }
        if (ActualFullNameAtCreateProfilePanel.Length > 20)
        {
            HelperUtil.ShowMessage("Full name must be of maximum 20 characters.", "الرجاء إدخال اسم المستخدم.");
            return;
        }
        if (userProfile == null && UIManager.Instance.GetImage(UI_Library.Image, UI_Library.CNPProfileDp_Image_Path).sprite == HelperUtil.GameLibrary.GetSprite("emptyImage"))
        {
            //that means no image is selected from gallery and no avatar is selected
            HelperUtil.ShowMessage("Please select a profile picture.", "الرجاء تحديد صورة الملف الشخصي.");
            return;
        }

        if (string.IsNullOrWhiteSpace(fullName))
        {
            HelperUtil.ShowMessage("Please enter full name.", "الرجاء إدخال الاسم الكامل.");
            return;
        }
        if (fullName.Length < 5)
        {
            HelperUtil.ShowMessage("Full name should be atleast 5 characters long.", "يجب أن يتكون الاسم الكامل من 3 أحرف على الأقل.");
            return;
        }
        if(fullName.Length > 20)
        {
            HelperUtil.ShowMessage("Full name must be of maximum 20 characters.", "يجب أن يتكون الاسم الكامل من 3 أحرف على الأقل.");
            return;
        }
        if (day.value == 0)
        {
            HelperUtil.ShowMessage("Please select day.", "الرجاء تحديد اليوم.");
            return;
        }
        if (month.value == 0)
        {
            HelperUtil.ShowMessage("Please select month.", "الرجاء اختيار الشهر.");
            return;
        }
        if (year.value == 0)
        {
            HelperUtil.ShowMessage("Please select year.", "الرجاء تحديد السنة.");
            return;
        }

        //For Age Verification, must be altest 20 years
        if (!IsUserAtLeast20YearsOld(day.captionText.text, month.value, year.captionText.text))
        {
            HelperUtil.ShowMessage("You must be of atleast 5 years to play this game.", "يجب أن يكون عمرك 20 عامًا على الأقل لتلعب هذه اللعبة.");
            return;
        }
        if (country.value == 0)
        {
            HelperUtil.ShowMessage("Please select your country.", "الرجاء تحديد بلدك.");
            return;
        }

        string key = null;

        //checking if we have to send image or avatar
        if (string.IsNullOrEmpty(avatarId)) key = "image";
        else key = "avatar";
        RemoveInputFieldListnerForCreateProfile();

        Dictionary<string, object> newAccountParams = new Dictionary<string, object>
        {
            {"imageType",key },
            {"avatarId",avatarId},
            {"image",userProfile},
            {"name",fullName },
            {"dob",DOB },
            {"country",this.country }
        };

        SessionManager.Instance.CreateNewProfile(newAccountParams, onSuccess: (response, responseCode) =>
        {
            UnityEngine.Debug.Log("Created Profile !");
            UIManager.Instance.GetImage(UI_Library.Image, UI_Library.TancCPopup_image_Path).gameObject.SetActive(true);

            SessionManager.Instance.GetUserProfile(() =>
            {
                if (PlayerState.imageType == "image")
                {
                    UIManager.Instance.GetImage(UI_Library.Image, UI_Library.MainMenuProfileDP_Path).SetSprite(SessionManager.Instance.apiConfig.protocol + SessionManager.Instance.apiConfig.baseURL + "/" + PlayerState.image);
                }
                else
                {
                    //set the avatar then
                    UIManager.Instance.GetImage(UI_Library.Image, UI_Library.MainMenuProfileDP_Path).sprite = HelperUtil.GameLibrary.GetSprite(PlayerState.avatarId);
                }

                UIManager.Instance.GetText(UI_Library.Text, UI_Library.PlayerName_text_Path).text = PlayerState.name;
                UIManager.Instance.GetText(UI_Library.Text, UI_Library.HomeProfile_Coins_text_Path).text = PlayerState.coins.ToString();
                //UIManager.Instance.GetText(UI_Library.Text, UI_Library.HomeProfile_Diamonds_text_Path).text = PlayerState.diamonds.ToString();
                UIManager.Instance.GetText(UI_Library.Text, UI_Library.HomeProfile_BlueDiamonds_text_Path).text = PlayerState.blueDiamonds.ToString();
                UIManager.Instance.GetText(UI_Library.Text, UI_Library.HomeProfile_RedDiamonds_text_Path).text = PlayerState.redDiamonds.ToString();
                UIManager.Instance.GetText(UI_Library.Text, UI_Library.HomeProfile_YellowDiamonds_text_Path).text = PlayerState.yellowDiamonds.ToString();
                UIManager.Instance.GetText(UI_Library.Text, UI_Library.HomeProfile_XPScore_Text_Path).text = PlayerState.xp.ToString();
            });
        },
        onError: (errorResponse, errorCode) =>
        {
            if (!InternetManager.Instance.IsInternetAvailable())
            {
                HelperUtil.ShowMessage("Please check your internet connection.", "");
            }
            else
            {
                UnityEngine.Debug.Log("CANNOT CREATE NEW PROFILE");
                CreateNewProflileResponse createNewProflileResponse = JsonUtility.FromJson<CreateNewProflileResponse>(errorResponse);
                UnityEngine.Debug.Log("Error" + errorResponse);
            }
            
        });
    }

    public void ClearCNPInputs()
    {
        //Clearing CNP Inputs
        UIManager.Instance.GetImage(UI_Library.Image, UI_Library.CNPProfileDp_Image_Path).sprite = UIManager.Instance.defaultUserDP;
        UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.CNP_Name_if_Path).text = "";
        UIManager.Instance.GetDropdown(UI_Library.Dropdown, UI_Library.Day_dropDown_Path).value = 0;
        UIManager.Instance.GetDropdown(UI_Library.Dropdown, UI_Library.Month_dropDown_Path).value = 0;
        UIManager.Instance.GetDropdown(UI_Library.Dropdown, UI_Library.Year_dropDown_Path).value = 0;
    }

    private void SetUserProfileImage()
    {
        NativeGallery.GetImageFromGallery((path) =>
        {
            if (!string.IsNullOrEmpty(path))
            {
                var userProfileImage = UIManager.Instance.GetImage(UI_Library.Image, UI_Library.CNPProfileDp_Image_Path);
                Texture2D image = NativeGallery.LoadImageAtPath(path, 2097152, markTextureNonReadable: false);
                userProfileImage.sprite = Sprite.Create(image, new Rect(0, 0, image.width, image.height), new Vector2(0.5f, 0.5f));
                userProfile = image.EncodeToPNG();
                avatarId = string.Empty;
                // below written changes have been made by me
                //avatarId = myProfileAvatarId;
                PlayerState.imageType = "image";
                Debug.Log("image type is " + PlayerState.imageType);
            }
        });
    }

    public void OnSelectAvatar(string avatarId)
    {
        var userProfileImage = UIManager.Instance.GetImage(UI_Library.Image, UI_Library.MyProfileDp_Image_Path);
        var CNPProfileImage = UIManager.Instance.GetImage(UI_Library.Image, UI_Library.CNPProfileDp_Image_Path);
        userProfileImage.sprite = HelperUtil.GameLibrary.GetSprite(avatarId);
        CNPProfileImage.sprite = HelperUtil.GameLibrary.GetSprite(avatarId);
        this.avatarId = avatarId;
        myProfileAvatarId = avatarId;
        myProfileDP = null;
        userProfile = null;
        PlayerState.imageType = "avatar";
        Debug.Log("image type is " + PlayerState.imageType);
    }

    private bool IsUserAtLeast12YearsOld(string day, int month, string year)
    {
        // Parse the day, month, and year strings into integers
        int dayInt = Int32.Parse(day);
        int yearInt = Int32.Parse(year);

        // Construct a DateTime object from the parsed integers
        DateTime dateOfBirth = new DateTime(yearInt, month, dayInt);

        // Get the difference in years
        int age = DateTime.Now.Year - dateOfBirth.Year;

        // Subtract a year if we're before the birthdate in the current year
        if (DateTime.Now.Month < dateOfBirth.Month || (DateTime.Now.Month == dateOfBirth.Month && DateTime.Now.Day < dateOfBirth.Day))
        {
            age--;
        }

        return age >= 12;
    }

	private bool IsUserAtLeast20YearsOld(string day, int month, string year)
	{
		// Parse the day, month, and year strings into integers
		int dayInt = Int32.Parse(day);
		int yearInt = Int32.Parse(year);

		// Construct a DateTime object from the parsed integers
		DateTime dateOfBirth = new DateTime(yearInt, month, dayInt);

		// Get the difference in years
		int age = DateTime.Now.Year - dateOfBirth.Year;

		// Subtract a year if we're before the birthdate in the current year
		if (DateTime.Now.Month < dateOfBirth.Month || (DateTime.Now.Month == dateOfBirth.Month && DateTime.Now.Day < dateOfBirth.Day))
		{
			age--;
		}

		return age >= 4;
	}

	#endregion

	private void CheckIfInputIsEmpty(string value)
    {
        if (string.IsNullOrEmpty(value))
        {
            // Call the function when the input field is cleared (empty)
            ChangeSearchInputField(value);
        }
    }

    #region Register With Email

    void EmailRegister()
    {
        // Below given lines are commented as Username field was not required in the email registration page /-
        //InputField username = UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.Register_Username_if_Path);
        InputField email = UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.Register_Email_if_Path);
        InputField password = UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.Register_Pass_if_Path);
        InputField confirmPassword = UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.Register_Confirm_if_Path);

        /*if (string.IsNullOrWhiteSpace(username.text))
		{
			HelperUtil.ShowMessage("Please enter username.", "الرجاء إدخال اسم المستخدم.");
			return;
		}
		if (username.text.Length < 6)
		{
			HelperUtil.ShowMessage("Username should be atleast 6 characters long.", "يجب أن يتكون اسم المستخدم من 6 أحرف على الأقل.");
			return;
		}*/
        if (string.IsNullOrWhiteSpace(email.text))
        {
            HelperUtil.ShowMessage("Please enter email ID.", "الرجاء إدخال معرف البريد الإلكتروني.");
            return;
        }
        if (!RegexUtil.IsEmail(email.text))
        {
            HelperUtil.ShowMessage("Please enter valid email ID.", "الرجاء إدخال معرف بريد إلكتروني صالح.");
            return;
        }
        if (string.IsNullOrWhiteSpace(password.text))
        {
            HelperUtil.ShowMessage("Please enter password.", "الرجاء إدخال كلمة المرور.");
            return;
        }
        if (password.text.Length < 6)
        {
            HelperUtil.ShowMessage("Password should be atleast 6 characters long.", "يجب أن تتكون كلمة المرور من 6 أحرف على الأقل.");
            return;
        }
        /*        if (!RegexUtil.IsPassword(password.text))
                {
                    HelperUtil.ShowMessage("Password must contain at least one uppercase letter, one lowercase letter, one number and one special character(!, @, #, $, %, &, *, ?)");
                    return;
                }*/
        if (string.IsNullOrWhiteSpace(confirmPassword.text))
        {
            HelperUtil.ShowMessage("Please enter confirm password.", "الرجاء إدخال تأكيد كلمة المرور.");
            return;
        }
        if (password.text != confirmPassword.text)
        {
            HelperUtil.ShowMessage("Password and confirm password should be same.", "يجب أن تكون كلمة المرور وتأكيد كلمة المرور متماثلتين.");
            return;
        }

        Dictionary<string, object> signupParameters = new Dictionary<string, object>
        {
            {"email",email.text},
            {"password",confirmPassword.text},
			//{"userName",username.text},
		};

        SessionManager.Instance.SignUp(signupParameters,
        onSuccess: (response, responseCode) =>
        {
            UnityEngine.Debug.Log("Signed up Successfully!");

            HelperUtil.ShowMessage("Registration successful! Please login to continue.", "التسجيل ناجح! الرجاء تسجيل الدخول للمتابعة.", primaryButtonOnClickListener: () =>
            {
                UIManager.Instance.ActivatePanel(UI_Library.Panel, UI_Library.Login_Panel_Path);
                UIManager.Instance.DeactivatePanel(UI_Library.Panel, UI_Library.RegisterWithEmail_Panel_Path);
            });

            //username.text = "";
            email.text = "";
            password.text = "";
            confirmPassword.text = "";

        }, onError: (errorResponse, errorCode) =>
        {
            if (!InternetManager.Instance.IsInternetAvailable())
            {
                HelperUtil.ShowMessage("Please check your internet connection.", "");
            }
            else
            {
                RegisterWithEmailResponse registerWithEmailResponse = JsonUtility.FromJson<RegisterWithEmailResponse>(errorResponse);
                HelperUtil.ShowMessage(registerWithEmailResponse.message + ".");
                UnityEngine.Debug.Log("Error : " + errorResponse);
            }

            
        });
    }

    //this clears the data when we go back from register panel
    void ClearRegisterPanelInputFields()
    {
        UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.Register_Username_if_Path).text = "";
        UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.Register_Email_if_Path).text = "";
        UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.Register_Pass_if_Path).text = "";
        UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.Register_Confirm_if_Path).text = "";
    }

    #endregion

    #region Logout

    public void LogOut()
    {
        if (SessionManager.Instance.isGoogleLoggedIn)
        {
            GoogleSigninManager.Instance.SignOut();
            PlayerState.Reset();
            SessionManager.Instance.isGoogleLoggedIn = false;
        }
        if (SessionManager.Instance.isFBLoggedIn)
        {
            //Fb log out
        }

        SessionManager.Instance.LogOut(onSuccess: (response, responseCode) =>
        {
            SessionManager.DeleteSession();
            PlayerState.Reset();

            //clearing DP
            UIManager.Instance.GetImage(UI_Library.Image, UI_Library.MainMenuProfileDP_Path).sprite = UIManager.Instance.defaultUserDP;

            UIManager.Instance.GetImage(UI_Library.Image, UI_Library.LogOutPopup_Path).gameObject.SetActive(false);
            UIManager.Instance.DeactivatePanel(UI_Library.Panel, UI_Library.Settings_Panel_Path);
            UIManager.Instance.DeactivatePanel(UI_Library.Panel, UI_Library.MainMenu_Panel_Path);

            UIManager.Instance.GetUIReference(UI_Library.Unknown, UI_Library.HomeScreen_Path).SetActive(true);
            UIManager.Instance.ActivatePanel(UI_Library.Panel, UI_Library.Login_Panel_Path);
            UIManager.Instance.GetUIReference(UI_Library.Unknown, UI_Library.SettingScreen_Path).gameObject.SetActive(false);


            //set the main menu button active when user logs in again and main menu panel active
            UIManager.Instance.GetUIReference(UI_Library.Unknown, UI_Library.SettingScreen_Path).gameObject.SetActive(false);
            UIManager.Instance.GetUIReference(UI_Library.Unknown, UI_Library.HomeScreen_Path).gameObject.SetActive(true);
            UIManager.Instance.GetButton(UI_Library.Button, UI_Library.Home_button_Path).Select();
            UIManager.Instance.GetButton(UI_Library.Button, UI_Library.Settings_button_Path);

            SocketController.instance.Close();
			HelperUtil.ClearPlayerPrefs();

			UnityEngine.Debug.Log("Logged Out Successfully !");
        }, onError: (errorResponse, errorCode) =>
        {
            UnityEngine.Debug.LogWarning("Error : " + errorResponse);
        });
    }

    #endregion

    #region -----------Login With Email---------------
    private void OnLoginButtonClick()
    {
        InputField emailIf = UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.Email_if_Path);
        InputField passIf = UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.Password_if_Path);

        string email = emailIf.text;
        string pass = passIf.text;

        if (string.IsNullOrWhiteSpace(email))
        {
            HelperUtil.ShowMessage("Please enter email ID.", "الرجاء إدخال معرف البريد الإلكتروني.");
            return;
        }
        if (!RegexUtil.IsEmail(email))
        {
            HelperUtil.ShowMessage("Please enter valid email ID or password.", "الرجاء إدخال معرف البريد الإلكتروني أو كلمة المرور الصحيحة.");
            return;
        }
        if (string.IsNullOrWhiteSpace(pass))
        {
            HelperUtil.ShowMessage("Please enter password.", "الرجاء إدخال كلمة المرور.");
            return;
        }
        /*        if (!RegexUtil.IsPassword(pass))
                {
                    HelperUtil.ShowMessage("Please enter valid email ID or password.");
                    return;
                }*/

        Dictionary<string, object> loginParameters = new Dictionary<string, object>
        {
            {"email", email},
            {"password", pass},
            {"deviceType","android"},
            {"deviceToken", deviceToken},
            {"fcmToken",FirebaseNotificationInfo.FCM_Token},
        };
        UnityEngine.Debug.Log("email : " + emailIf.text + " pass : " + passIf.text);

        SessionManager.Instance.Login(loginParameters, onSuccess: (response, responseCode) =>
        {
            UIManager.Instance.GetButton(UI_Library.Button, UI_Library.Login_button_Path).interactable = false;
            UnityEngine.Debug.Log("Logged in successfully !" + response);
            LoginResponse loginResponse = JsonUtility.FromJson<LoginResponse>(response);

            //got the token and saved it to player prefs
            SessionManager.SaveSession(SessionManager.Instance.backendSecurityKey + loginResponse.data.token);

            //I try to fetch the profile, if there is a fullname, then profile has already been created and we will
            //redirect to main menu

            SocketController.instance.SetHeader("authorization", SessionManager.SessionKey);
            SocketController.instance.Connect();

            SessionManager.Instance.GetUserProfile(() =>
            {
                if (string.IsNullOrWhiteSpace(PlayerState.name))
                {
                    SetYearsToDropDown(UI_Library.Dropdown, UI_Library.Year_dropDown_Path);
                    UIManager.Instance.ActivatePanel(UI_Library.Panel, UI_Library.CreateNewProfile_Panel_Path);
                    UIManager.Instance.DeactivatePanel(UI_Library.Panel, UI_Library.Login_Panel_Path);
                }
                else
                {
                    //it means profile has already been created, so we will redirect to main menu
                    UIManager.Instance.ActivatePanel(UI_Library.Panel, UI_Library.MainMenu_Panel_Path);
                    UIManager.Instance.DeactivatePanel(UI_Library.Panel, UI_Library.Login_Panel_Path);

                    UnityEngine.Debug.Log(SessionManager.Instance.apiConfig.baseURL);

                    //if there is no avatar, then set the image
                    if (PlayerState.imageType == "image")
                    {
                        UIManager.Instance.GetImage(UI_Library.Image, UI_Library.MainMenuProfileDP_Path).SetSprite(SessionManager.Instance.apiConfig.protocol + SessionManager.Instance.apiConfig.baseURL + "/" + PlayerState.image);
                    }
                    else
                    {
                        //set the avatar then
                        UIManager.Instance.GetImage(UI_Library.Image, UI_Library.MainMenuProfileDP_Path).sprite = HelperUtil.GameLibrary.GetSprite(PlayerState.avatarId);
                    }

                    UIManager.Instance.GetText(UI_Library.Text, UI_Library.PlayerName_text_Path).text = PlayerState.name;
                    UIManager.Instance.GetText(UI_Library.Text, UI_Library.HomeProfile_Coins_text_Path).text = PlayerState.coins.ToString();
                    //UIManager.Instance.GetText(UI_Library.Text, UI_Library.HomeProfile_Diamonds_text_Path).text = PlayerState.diamonds.ToString();
                    UIManager.Instance.GetText(UI_Library.Text, UI_Library.HomeProfile_BlueDiamonds_text_Path).text = PlayerState.blueDiamonds.ToString();
                    UIManager.Instance.GetText(UI_Library.Text, UI_Library.HomeProfile_RedDiamonds_text_Path).text = PlayerState.redDiamonds.ToString();
                    UIManager.Instance.GetText(UI_Library.Text, UI_Library.HomeProfile_YellowDiamonds_text_Path).text = PlayerState.yellowDiamonds.ToString();
                    UIManager.Instance.GetText(UI_Library.Text, UI_Library.HomeProfile_XPScore_Text_Path).text = PlayerState.xp.ToString();
                }
            });
        },
        onError: (errorResponse, errorCode) =>
        {
            if(!InternetManager.Instance.IsInternetAvailable())
            {
                HelperUtil.ShowMessage("Please check your internet connection.","");
            }
            else
            {
                LoginResponse loginResponse = JsonUtility.FromJson<LoginResponse>(errorResponse);
                HelperUtil.ShowMessage(loginResponse.message + ".");
            }
            
        });
    }

    public void ClearLoginPanelInputFields()
    {
        UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.Email_if_Path).text = "";
        UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.Password_if_Path).text = "";
    }

    #endregion

    #region ----------- Social Signin In Login Panel ---------------

    //API calls for social login
    private void GSignIn()
    {
        Dictionary<string, object> socialParameters = new Dictionary<string, object>
        {
            {"socialType", "google"},
            {"socialId", "1gh25hy6r55yr2"},
            {"deviceType","android"},
            {"deviceToken", deviceToken},
            {"fcmToken","647546"},
        };
        SessionManager.Instance.SocialLogin(socialParameters, onSuccess: (response, responseCode) =>
        {
            LoginResponse loginResponse = JsonUtility.FromJson<LoginResponse>(response);
            SessionManager.SaveSession(SessionManager.Instance.backendSecurityKey + loginResponse.data.token);
            SessionManager.Instance.isGoogleLoggedIn = true;
            UnityEngine.Debug.Log("SOCIAL LOGGED IN !!");

            //I try to fetch the profile, if there is a fullname, then profile has already been created and we will
            //redirect to main menu

            //SocketController.instance.SetHeader("x-access-token", SessionManager.SessionKey);
            //SocketController.instance.Connect();

            SessionManager.Instance.GetUserProfile(() =>
            {
                if (string.IsNullOrWhiteSpace(PlayerState.name))
                {
                    SetYearsToDropDown(UI_Library.Dropdown, UI_Library.Year_dropDown_Path);
                    UIManager.Instance.ActivatePanel(UI_Library.Panel, UI_Library.CreateNewProfile_Panel_Path);
                    UIManager.Instance.DeactivatePanel(UI_Library.Panel, UI_Library.Login_Panel_Path);
                }
                else
                {
                    //it means profile has already been created, so we will redirect to main menu
                    UIManager.Instance.ActivatePanel(UI_Library.Panel, UI_Library.MainMenu_Panel_Path);
                    UIManager.Instance.DeactivatePanel(UI_Library.Panel, UI_Library.Login_Panel_Path);

                    if (PlayerState.imageType == "image")
                        UIManager.Instance.GetImage(UI_Library.Image, UI_Library.MainMenuProfileDP_Path).SetSprite(SessionManager.Instance.apiConfig.baseURL + PlayerState.image);
                    if (PlayerState.imageType == "image")
                        UIManager.Instance.GetImage(UI_Library.Image, UI_Library.ProfileImage_Path).SetSprite(SessionManager.Instance.apiConfig.baseURL + PlayerState.image);

                    UIManager.Instance.SetTextContent(UI_Library.Text, UI_Library.PlayerName_text_Path, PlayerState.userName);
                    UIManager.Instance.SetTextContent(UI_Library.Text, UI_Library.HomeProfile_Coins_text_Path, PlayerState.coins.ToString());
                    //UIManager.Instance.SetTextContent(UI_Library.Text, UI_Library.HomeProfile_Diamonds_text_Path, PlayerState.diamonds.ToString());
                    UIManager.Instance.SetTextContent(UI_Library.Text, UI_Library.HomeProfile_BlueDiamonds_text_Path, PlayerState.blueDiamonds.ToString());
                    UIManager.Instance.SetTextContent(UI_Library.Text, UI_Library.HomeProfile_RedDiamonds_text_Path, PlayerState.redDiamonds.ToString());
                    UIManager.Instance.SetTextContent(UI_Library.Text, UI_Library.HomeProfile_YellowDiamonds_text_ID, PlayerState.yellowDiamonds.ToString());
                    UIManager.Instance.SetTextContent(UI_Library.Text, UI_Library.HomeProfile_XPScore_Text_Path, PlayerState.xp.ToString());
                    UIManager.Instance.SetTextContent(UI_Library.Text, UI_Library.MyProfile_Username_if_Path, PlayerState.userName);
                    UIManager.Instance.SetTextContent(UI_Library.Text, UI_Library.MyProfile_PNumber_if_Path, PlayerState.phone);
                    UIManager.Instance.SetTextContent(UI_Library.Text, UI_Library.MyProfile_Email_if_Path, PlayerState.email);
                }
            });

        }, onError: (errorResponse, errorCode) =>
        {
            if (!InternetManager.Instance.IsInternetAvailable())
            {
                HelperUtil.ShowMessage("Please check your internet connection.", "");
            }
            else
            {
                UnityEngine.Debug.Log("Error : " + errorResponse);
            }
            
        });
    }

    private void FBSignIn()
    {
        Dictionary<string, object> socialParameters = new Dictionary<string, object>
        {
            {"socialType", "facebook"},
            {"socialId", "1gh25hy6r55yr2"},
            {"deviceType","android"},
            {"deviceToken", deviceToken},
            {"fcmToken","647546"},
        };

        SessionManager.Instance.SocialLogin(socialParameters,
        onSuccess: (response, responseCode) =>
        {
            LoginResponse loginResponse = JsonUtility.FromJson<LoginResponse>(response);
            SessionManager.SaveSession(SessionManager.Instance.backendSecurityKey + loginResponse.data.token);
            SessionManager.Instance.isFBLoggedIn = true;
            UnityEngine.Debug.Log("SOCIAL LOGGED IN !!");


            //I try to fetch the profile, if there is a fullname, then profile has already been created and we will
            //redirect to main menu

            SessionManager.Instance.GetUserProfile(() =>
            {
                if (string.IsNullOrWhiteSpace(PlayerState.name))
                {
                    UIManager.Instance.ActivatePanel(UI_Library.Panel, UI_Library.CreateNewProfile_Panel_Path);
                    UIManager.Instance.DeactivatePanel(UI_Library.Panel, UI_Library.Login_Panel_Path);
                }
                else
                {
                    //it means profile has already been created, so we will redirect to main menu
                    UIManager.Instance.ActivatePanel(UI_Library.Panel, UI_Library.MainMenu_Panel_Path);
                    UIManager.Instance.DeactivatePanel(UI_Library.Panel, UI_Library.Login_Panel_Path);

                    if (PlayerState.imageType == "image")
                        UIManager.Instance.GetImage(UI_Library.Image, UI_Library.MainMenuProfileDP_Path).SetSprite(SessionManager.Instance.apiConfig.baseURL + PlayerState.image);
                    if (PlayerState.imageType == "image")
                        UIManager.Instance.GetImage(UI_Library.Image, UI_Library.ProfileImage_Path).SetSprite(SessionManager.Instance.apiConfig.baseURL + PlayerState.image);

                    UIManager.Instance.SetTextContent(UI_Library.Text, UI_Library.PlayerName_text_Path, PlayerState.userName);
                    UIManager.Instance.SetTextContent(UI_Library.Text, UI_Library.HomeProfile_Coins_text_Path, PlayerState.coins.ToString());
                    //UIManager.Instance.SetTextContent(UI_Library.Text, UI_Library.HomeProfile_Diamonds_text_Path, PlayerState.diamonds.ToString());
                    UIManager.Instance.SetTextContent(UI_Library.Text, UI_Library.HomeProfile_BlueDiamonds_text_Path, PlayerState.blueDiamonds.ToString());
                    UIManager.Instance.SetTextContent(UI_Library.Text, UI_Library.HomeProfile_RedDiamonds_text_Path, PlayerState.redDiamonds.ToString());
                    UIManager.Instance.SetTextContent(UI_Library.Text, UI_Library.HomeProfile_YellowDiamonds_text_ID, PlayerState.yellowDiamonds.ToString());
                    UIManager.Instance.SetTextContent(UI_Library.Text, UI_Library.HomeProfile_XPScore_Text_Path, PlayerState.xp.ToString());
                    UIManager.Instance.SetTextContent(UI_Library.Text, UI_Library.MyProfile_Username_if_Path, PlayerState.userName);
                    UIManager.Instance.SetTextContent(UI_Library.Text, UI_Library.MyProfile_PNumber_if_Path, PlayerState.phone);
                    UIManager.Instance.SetTextContent(UI_Library.Text, UI_Library.MyProfile_Email_if_Path, PlayerState.email);
                }
            });

        }, onError: (errorResponse, errorCode) =>
        {
            if (!InternetManager.Instance.IsInternetAvailable())
            {
                HelperUtil.ShowMessage("Please check your internet connection.", "");
            }
            else
            {
                UnityEngine.Debug.Log("Error : " + errorResponse);
            }

            
        });
    }

    private void AppleSignIn()
    {
        Dictionary<string, object> socialParameters = new Dictionary<string, object>
        {
            {"socialType", "apple"},
            {"socialId", "1gh25hy6r55yr2"},
            {"deviceType","android"},
            {"deviceToken", deviceToken},
            {"fcmToken","647546"},
        };
        SessionManager.Instance.SocialLogin(socialParameters,
        onSuccess: (response, responseCode) =>
        {
            UnityEngine.Debug.Log("SOCIAL LOGGED IN !!");

            LoginResponse loginResponse = JsonUtility.FromJson<LoginResponse>(response);
            SessionManager.SaveSession(SessionManager.Instance.backendSecurityKey + loginResponse.data.token);

            UIManager.Instance.ActivatePanel(UI_Library.Panel, UI_Library.CreateNewProfile_Panel_ID, isInstanceID: true);
            UIManager.Instance.DeactivatePanel(UI_Library.Panel, UI_Library.Login_Panel_ID, isInstanceID: true);
            UIManager.Instance.DeactivatePanel(UI_Library.Panel, UI_Library.Register_Panel_Path);

        }, onError: (errorResponse, errorCode) =>
        {
            if (!InternetManager.Instance.IsInternetAvailable())
            {
                HelperUtil.ShowMessage("Please check your internet connection.", "");
            }
            else
            {
                UnityEngine.Debug.Log("Error : " + errorResponse);
            }
            
        });
    }

    #endregion

    #region ----------- OnGoToSwitching_Panels ------------
    private void OnGoToRegisterButtonClick()
    {
        UIManager.Instance.DeactivatePanel(UI_Library.Panel, UI_Library.Login_Panel_ID, isInstanceID: true);
        UIManager.Instance.ActivatePanel(UI_Library.Panel, UI_Library.Register_Panel_ID, isInstanceID: true);

        UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.Email_if_Path).text = "";
        UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.Password_if_Path).text = "";
    }

    private void OnGoToLoginButtonClick()
    {
        UIManager.Instance.ActivatePanel(UI_Library.Panel, UI_Library.Login_Panel_ID, isInstanceID: true);
        UIManager.Instance.DeactivatePanel(UI_Library.Panel, UI_Library.Register_Panel_ID, isInstanceID: true);

        UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.Register_Username_if_Path).text = "";
        UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.Register_Pass_if_Path).text = "";
        UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.Register_Confirm_if_Path).text = "";
        UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.Register_Email_if_Path).text = "";
    }

    void OnGoToLoginFromForgotPassClick()
    {
        UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.Email_if_Path).text = "";
        UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.Password_if_Path).text = "";
    }

    #endregion

    #region Forgot Password

    public void ForgotPassword()
    {
        InputField emailIf = UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.ForgotPass_Email_if_Path);
        string email = emailIf.text;

        if (string.IsNullOrWhiteSpace(email))
        {
            HelperUtil.ShowMessage("Please enter email ID.", "الرجاء إدخال معرف البريد الإلكتروني.");
            return;
        }
        if (!RegexUtil.IsEmail(email))
        {
            HelperUtil.ShowMessage("Please enter valid email ID.", "الرجاء إدخال معرف بريد إلكتروني صالح.");
            return;
        }

        Dictionary<string, object> Parameters = new Dictionary<string, object>
        {
            {"email", email}
        };

        SessionManager.Instance.ForgotPassword(Parameters, onSuccess: (response, responseCode) =>
        {
            UnityEngine.Debug.Log("Otp sent successfully! " + response);
            ForgotPassword forgotPasswordResponse = JsonUtility.FromJson<ForgotPassword>(response);
            UIManager.Instance.TextToShow.ForEach((text) => text.text = string.Empty);
            UIManager.Instance.GetImage(UI_Library.Image, UI_Library.OTP_image_Path).gameObject.SetActive(true);
        },
        onError: (errorResponse, errorCode) =>
        {
            if (!InternetManager.Instance.IsInternetAvailable())
            {
                HelperUtil.ShowMessage("Please check your internet connection.", "");
            }
            else
            {
                UnityEngine.Debug.Log("Error" + errorResponse);
                ForgotPassword forgotPasswordResponse = JsonUtility.FromJson<ForgotPassword>(errorResponse);
                HelperUtil.ShowMessage(forgotPasswordResponse.message);
            }

            
        });
    }

    private void ClearOTPInputs()
    {
        UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.OTP_if_Path).text = "";
        UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.OTP_if_1_Path).text = "";
        UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.OTP_if_2_Path).text = "";
        UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.OTP_if_3_Path).text = "";
        UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.OTP_if_4_Path).text = "";
        UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.OTP_if_5_Path).text = "";
    }

    #endregion

    #region Verify Forgot Password

    public void VerifyForgotPassword()
    {
        InputField otpIf = UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.OTP_if_Path);
        InputField otpIf1 = UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.OTP_if_1_Path);
        InputField otpIf2 = UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.OTP_if_2_Path);
        InputField otpIf3 = UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.OTP_if_3_Path);
        InputField otpIf4 = UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.OTP_if_4_Path);
        InputField otpIf5 = UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.OTP_if_5_Path);
        InputField emailIf = UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.ForgotPass_Email_if_Path);

        string otp = otpIf.text;
        string otp1 = otpIf1.text;
        string otp2 = otpIf2.text;
        string otp3 = otpIf3.text;
        string otp4 = otpIf4.text;
        string otp5 = otpIf5.text;
        string email = emailIf.text;

        string combinedOTP = otp + otp1 + otp2 + otp3 + otp4 + otp5;

        if (string.IsNullOrEmpty(combinedOTP))
        {
            HelperUtil.ShowMessage("Please enter otp.", "الرجاء إدخال كلمة المرور.");
            return;
        }

        Dictionary<string, object> Parameters = new Dictionary<string, object>
        {
            {"email", email},
            {"otp", combinedOTP}
        };

        SessionManager.Instance.VerifyForgotPassword(Parameters, onSuccess: (response, responseCode) =>
        {
            UnityEngine.Debug.Log("Verify Successfully! " + response);
            VerifyForgotPassword verifyForgotPasswordResponse = JsonUtility.FromJson<VerifyForgotPassword>(response);

            tokenForPasswordReset = verifyForgotPasswordResponse.data.token;

            UIManager.Instance.GetImage(UI_Library.Image, UI_Library.OTP_image_Path).gameObject.SetActive(false);
            UIManager.Instance.GetImage(UI_Library.Image, UI_Library.RestoreSuccessfullPopup_Path).gameObject.SetActive(false);
            UIManager.Instance.ActivatePanel(UI_Library.Panel, UI_Library.RestorePass_Panel_Path);
            UIManager.Instance.DeactivatePanel(UI_Library.Panel, UI_Library.ForgotPass_Panel_Path);
            ClearLoginPanelInputFields();
        },
        onError: (errorResponse, errorCode) =>
        {
            if (!InternetManager.Instance.IsInternetAvailable())
            {
                HelperUtil.ShowMessage("Please check your internet connection.", "");
            }
            else
            {
                UnityEngine.Debug.Log("Error" + errorResponse);
                VerifyForgotPassword verifyForgotPasswordResponse = JsonUtility.FromJson<VerifyForgotPassword>(errorResponse);
                HelperUtil.ShowMessage(verifyForgotPasswordResponse.message + ".");
            }
            
        });
    }

    #endregion

    #region Restore Password

    public void RestorePassword()
    {
        InputField PassIf = UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.RestorePass_newPass_if_Path);
        InputField confirmNewPassIf = UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.RestorePass_confirmNewPass_if_Path);

        if (string.IsNullOrWhiteSpace(PassIf.text))
        {
            HelperUtil.ShowMessage("Please enter new password.", "الرجاء إدخال كلمة المرور الجديدة.");
            return;
        }
        if (PassIf.text.Length < 6)
        {
            HelperUtil.ShowMessage("Password should be atleast 6 characters long.", "يجب أن تتكون كلمة المرور من 6 أحرف على الأقل.");
            return;
        }
        /*        if (!RegexUtil.IsPassword(PassIf.text))
                {
                    HelperUtil.ShowMessage("Password must contain at least one uppercase letter, one lowercase letter, one number and one special character(!, @, #, $, %, &, *, ?)");
                    return;
                }*/
        if (string.IsNullOrWhiteSpace(confirmNewPassIf.text))
        {
            HelperUtil.ShowMessage("Please enter confirm password.", "الرجاء إدخال تأكيد كلمة المرور.");
            return;
        }
        if (PassIf.text != confirmNewPassIf.text)
        {
            UnityEngine.Debug.LogWarning("Passwords Do Not Match !");
            HelperUtil.ShowMessage("Password and confirm password should be same.", "يجب أن تكون كلمة المرور وتأكيد كلمة المرور متماثلتين.");
            return;
        }

        Dictionary<string, object> Parameters = new Dictionary<string, object>
        {
            {"token", tokenForPasswordReset},
            {"password", confirmNewPassIf.text}
        };

        SessionManager.Instance.RestorePassword(Parameters, onSuccess: (response, responseCode) =>
        {
            UnityEngine.Debug.Log("Password Updated! " + response);
            RestorePassword restorePasswordResponse = JsonUtility.FromJson<RestorePassword>(response);
            UIManager.Instance.GetImage(UI_Library.Image, UI_Library.PopupBG_Path).gameObject.SetActive(true);
            ClearRestorePanelInputFields();
            ClearOTPInputs();
        },
        onError: (errorResponse, errorCode) =>
        {
            if (!InternetManager.Instance.IsInternetAvailable())
            {
                HelperUtil.ShowMessage("Please check your internet connection.", "");
            }
            else
            {
                UnityEngine.Debug.Log("Error" + errorResponse);
                RestorePassword restorePasswordResponse = JsonUtility.FromJson<RestorePassword>(errorResponse);
                HelperUtil.ShowMessage(restorePasswordResponse.message + ".");
            }
            
        });
    }

    //this clears the data when we go back from restore panel
    void ClearRestorePanelInputFields()
    {
        UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.RestorePass_newPass_if_Path).text = "";
        UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.RestorePass_confirmNewPass_if_Path).text = "";
    }

    #endregion


    #region Google

    private void GoogleSignIn()
    {
        Debug.Log("::::::::::B1::::::::::::");
        GoogleSigninManager.Instance.SignIn();
    }

    private void OnGoogleSignIn(string displayName, string email)
    {
        Debug.Log("Googlesigninbuttonwasclicked");
        UnityEngine.Debug.Log("Google Log In User Name : " + displayName);

        GoogleSigninManager.Instance.GetUserProfile((image) =>
        {
            byte[] arr = SpriteToByteArray(image);

            UIManager.Instance.SetTextContent(UI_Library.Text, UI_Library.PlayerName_text_Path, displayName);
            UIManager.Instance.SetImageSprite(UI_Library.Image, UI_Library.MainMenuProfileDP_ID, isInstanceID: true, image);
            //UIManager.Instance.GetImage(UI_Library.Image, UI_Library.MainMenuProfileDP_Path).GetComponent<AspectRatioFitter>().aspectRatio = 1;


            Dictionary<string, object> newAccountParams = new Dictionary<string, object>
            {
                {"image",arr},
                {"name",displayName},
                {"dob","01012000"},
                {"country","India"}
            };

            Dictionary<string, object> toSendEmail = new Dictionary<string, object>
            {
                {"email",email},
            };

            SessionManager.Instance.CreateNewProfile(newAccountParams, onSuccess: (response, responseCode) =>
            {
                UnityEngine.Debug.Log("Account created by google");
            }, onError: (errorMessage, errorCode) =>
            {
                if (!InternetManager.Instance.IsInternetAvailable())
                {
                    HelperUtil.ShowMessage("Please check your internet connection.", "");
                }
                else
                {
                    UnityEngine.Debug.Log("Google account creation error : " + errorMessage);
                }
                
            });

            SessionManager.Instance.UpdateProfile(toSendEmail, onSuccess: (response, responseCode) =>
            {
                UnityEngine.Debug.Log("Email Sent to backend !");
            }, onError: (errorMessage, errorCode) =>
            {
                if (!InternetManager.Instance.IsInternetAvailable())
                {
                    HelperUtil.ShowMessage("Please check your internet connection.", "");
                }
                else
                {
                    UnityEngine.Debug.Log(errorMessage);
                }
                
            });
        });


        //API call to send data to backend
        GSignIn();

        UnityEngine.Debug.Log("Sign In Successful");
    }

    #endregion

    #region Facebook
    private void FacebookLogin()
    {
        FacebookLoginManager.instance.Login();
    }

    // Whatever you have to do on Success of Facebook Login write in this method
    void OnFacebookLoginSuccess()
    {
        FacebookLoginManager.instance.FetchUserData();
        //API call to send data to backend
        FBSignIn();
    }

    // Whatever you have to do on Failure of Facebook Login write in this method
    void OnFacebookLoginFailed()
    {
        UnityEngine.Debug.Log("Facebook Login failed !!");
    }

    void UpdateFacebookUserDataUI(string userName, string pictureUrl)
    {
        UIManager.Instance.SetTextContent(UI_Library.Text, UI_Library.PlayerName_text_Path, userName);

        StartCoroutine(LoadProfilePicture(pictureUrl));
    }

    IEnumerator LoadProfilePicture(string url)
    {
        Image userProfilePic = UIManager.Instance.GetImage(UI_Library.Image, UI_Library.MainMenuProfileDP_ID, isInstanceID: true);
        UnityWebRequest www = UnityWebRequestTexture.GetTexture(url);
        yield return www.SendWebRequest();

        if (www.result == UnityWebRequest.Result.Success)
        {
            Texture2D texture = DownloadHandlerTexture.GetContent(www);
            userProfilePic.sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f));
        }
        else
        {
            UnityEngine.Debug.LogError("[FacebookLoginUIManager] Error loading profile picture: " + www.error);
        }
    }

    #endregion Facebook

    #region OTP
    public void AddOTPFieldListeners(InputField currentField, InputField nextField)
    {
        currentField.onValueChanged.AddListener(delegate
        {
            if (currentField.text.Length >= 1)
            {
                nextField.Select();
                nextField.ActivateInputField();
            }
        });
    }
    #endregion

    #region SpriteToByte[]

    byte[] SpriteToByteArray(Sprite sprite)
    {
        Texture2D tex = sprite.texture;
        return tex.EncodeToPNG();
    }

    #endregion

    #region Other Methods

    private void SetYearsToDropDown(string screenName, string dropDown)
    {
        int startYear = 1950;
        Dropdown yearDropDown = UIManager.Instance.GetDropdown(screenName, dropDown);

        string currentYear = DateTime.Now.ToString("Y").Split(' ')[1];
        int tempYear = int.Parse(currentYear)/*HelperUtil.GameLibrary.minimumAge*/;

        yearDropDown?.ClearOptions();
        List<string> years = new List<string>();
        years.Add("Year");

        if (startYear < int.Parse(currentYear))
        {
            for (int i = 0; i < int.Parse(currentYear) - startYear; i++)
            {
                if (tempYear >= startYear)
                {
                    years.Add(tempYear.ToString());
                    tempYear -= 1;
                }
                else break;
            }
        }
        yearDropDown?.AddOptions(years);
        if (yearDropDown != null)
        {
            yearDropDown.value = 0;
        }
    }

    private void EnterOtp(string value, int index)
    {
        if (value.Length == UIManager.Instance.TextToShow.Count)
        {
            for (int i = 0; i < UIManager.Instance.TextToShow.Count; i++)
            {
                UIManager.Instance.TextToShow[i].text = value[i].ToString();
            }

            textIndex = value.Length;
        }
        else
        {
            if (index == (UIManager.Instance.TextToShow.Count - 1))
            {
                return;
            }

            if (!string.IsNullOrEmpty(value))
            {
                int i = 0;
                textIndex = index;

                while (i < value.Length)
                {
                    UIManager.Instance.TextToShow[textIndex].text = value[i].ToString();

                    i++;
                    textIndex++;
                }
            }
        }
    }

    //this is for restricting the input field to take space as input
    private void RemoveSpaces(InputField inputField, bool removeLeadingSpaces = false)
    {
        if (removeLeadingSpaces) { inputField.text = inputField.text.TrimStart(' '); return; };
        inputField.text = inputField.text.Replace(" ", "");
    }

    void CheckTableType()
    {
        if (GameInfo.tableType == TableType.BurjKhalifa)
        {
            GlobalVariables.TableType = "Burj Khalifa";
            GlobalVariables.TableTypeCost = 200;
            GlobalVariables.BadgeCount = 0;
        }
        else if (GameInfo.tableType == TableType.BigBen)
        {
            GlobalVariables.TableType = "Big Ben";
            GlobalVariables.TableTypeCost = 1000;
            GlobalVariables.BadgeCount = 2;
        }
        else if (GameInfo.tableType == TableType.Colosseum)
        {
            GlobalVariables.TableType = "Colosseum";
            GlobalVariables.TableTypeCost = 3000;
            GlobalVariables.BadgeCount = 4;
        }
        else if (GameInfo.tableType == TableType.Pyramid)
        {
            GlobalVariables.TableType = "Pyramids";
            GlobalVariables.TableTypeCost = 5000;
            GlobalVariables.BadgeCount = 6;
        }
        else if (GameInfo.tableType == TableType.TajMahal)
        {
            GlobalVariables.TableType = "Taj Mahal";
            GlobalVariables.TableTypeCost = 4000;
            GlobalVariables.BadgeCount = 5;
        }
        else if (GameInfo.tableType == TableType.StatueOfLiberty)
        {
            GlobalVariables.TableType = "Statue of Liberty";
            GlobalVariables.TableTypeCost = 500;
            GlobalVariables.BadgeCount = 1;
        }
        else if (GameInfo.tableType == TableType.EiffelTower)
        {
            GlobalVariables.TableType = "Eiffel Tower";
            GlobalVariables.TableTypeCost = 2000;
            GlobalVariables.BadgeCount = 3;
        }
        else if (GameInfo.tableType == TableType.RedDiamond)
        {
            GlobalVariables.TableType = "Red Diamond Table";
            GlobalVariables.TableTypeCost = 1;
            GlobalVariables.BadgeCount = 0;

        }
        else if (GameInfo.tableType == TableType.YellowDiamond)
        {
            GlobalVariables.TableType = "Yellow Diamond Table";
            GlobalVariables.TableTypeCost = 1;
            GlobalVariables.BadgeCount = 0;

        }
        else if (GameInfo.tableType == TableType.BlueDiamond)
        {
            GlobalVariables.TableType = "Blue Diamond Table";
            GlobalVariables.TableTypeCost = 1;
            GlobalVariables.BadgeCount = 0;

        }
    }

    #endregion

    #region ------- FRIENDS MODULE ----------

    #region -------- AddFriendScreen -------------

    #region ----------- UPDATE_ADD_FRIEND_SCREEN_LIST -----------

    public void UpdateAddFriendScreen(string _searchPlayerText, int _friendTypePrefab)
    {
        // AddFriends scrollView 
        if (ButtonWithPanelsManager.instance.isOnAddFriendsPanel)
        {
            ClearingAddFriendInputFieldTextBeforeLeavingOrEntering();
            var scrollView = UIManager.Instance.GetAllUICategories().Find(UIReference => UIReference.name == "ScrollView").references.Find((uireference) => uireference.name == "AddFriends_scrollView");

            ContentSizeFitter contentSizeFitter = scrollView.uiElement.GetComponentInChildren<ContentSizeFitter>();

            OnAddFriendsMenuButtonClick(_searchPlayerText, 150, _friendTypePrefab, contentSizeFitter.transform, "AddFriendsScreen");
        }

    }
    #endregion ----------- UPDATE_ADD_FRIEND_SCREEN_LIST -----------

    #region ----------- SETUP_ADDFRIENDS_SCREEN_LIST ---------------

    public void OnAddFriendsMenuButtonClick(string _searchPlayerText, int _numberOfLeaderboardEntries, int _friendTypePrefab, Transform _overallContentScrollViewTransform, string toActivatePanel)
    {
        UnityEngine.Debug.Log("OnAddFriendsMenuButtonClick :::");
        SetupAddFriendScreen(_searchPlayerText, _numberOfLeaderboardEntries, _friendTypePrefab, _overallContentScrollViewTransform, toActivatePanel);
    }
    #endregion ----------- SETUP_ADDFRIENDS_SCREEN_LIST ---------------

    #region ----------- SET_ADDFRIENDS_SCREEN ---------------
    private void SetupAddFriendScreen(string _searchPlayerText, int numberOfUsersEntries, int _friendTypePrefab, Transform _contentTransform, string toActivatePanel)
    {
        Dictionary<string, object> getUsersParameters = new Dictionary<string, object>
        {
            {"offset", 0},
            {"limit", numberOfUsersEntries},
            {"search", _searchPlayerText}
        };
        UnityEngine.Debug.Log("numberOfUsersEntries ::: " + numberOfUsersEntries);
        SessionManager.Instance.GetUsersPost(getUsersParameters, onSuccess: (response, responseCode) =>
        {
            //UnityEngine.Debug.Log("GetUsersPost Process is successfull !" + response);
            UnityEngine.Debug.Log("BT1::: " + response);
            GetUsersDataResponse getUsersDataResponse = JsonUtility.FromJson<GetUsersDataResponse>(response);

            // Gettting LeaderBoardScreen Gameobject // Setting Up Leaderboard And Displaying It
            GameObject addFriendsScreen = UIManager.Instance.GetAllUICategories().Find(UIReference => UIReference.name == "Unknown").references.Find((uireference) => uireference.name == "FriendsScreen").uiElement;

            addFriendsScreen.GetComponent<FriendsUiController>().ShowUsersData(getUsersDataResponse, _friendTypePrefab, _contentTransform, toActivatePanel);
        },
        onError: (errorResponse, errorCode) =>
        {
            if (!InternetManager.Instance.IsInternetAvailable())
            {
                HelperUtil.ShowMessage("Please check your internet connection.", "");
            }
            else
            {
                UnityEngine.Debug.Log("Error" + errorResponse);
                GetUsersDataResponse getUsersDataResponse = JsonUtility.FromJson<GetUsersDataResponse>(errorResponse);
                if (getUsersDataResponse != null)
                {
                    HelperUtil.ShowMessage(getUsersDataResponse.message + ".");
                }

                
            }
            SceneManager.LoadScene("UI_Scene");
            UIManager.Instance.DeactivatePanel(UI_Library.Panel, UI_Library.Login_Panel_Path);
            UIManager.Instance.ActivatePanel(UI_Library.Panel, UI_Library.Loading_Panel_Path);


        });
    }
    #endregion ----------- SET_ADDFRIENDS_SCREEN ---------------

    #endregion -------- AddFriendScreen -------------

    #region ------------- MyFriendScreen --------------

    #region ----------- UPDATE_MY_FRIEND_SCREEN_LIST -----------

    public void UpdateMyFriendScreen()
    {
        //FriendType Selected : friend
        int _friendTypeInt = (int)FriendType.friend; // Example value, you can set it to 0, 1, or 2
        string _friendType = _friendTypeInt == 0 ? "sent" : (_friendTypeInt == 1 ? "received" : "friend");
        //FriendTypePrefab
        int _friendTypePrefab = (int)FriendTypePrefab.unFriend;

        // MyFriends scrollView 
        var scrollView = UIManager.Instance.GetAllUICategories().Find(UIReference => UIReference.name == "ScrollView").references.Find((uireference) => uireference.name == "MyFriends_scrollView");

        ContentSizeFitter contentSizeFitter = scrollView.uiElement.GetComponentInChildren<ContentSizeFitter>();

        OnMyFriendMenuButtonClick(_friendType, 150, _friendTypePrefab, contentSizeFitter.transform, "MyFriends_scrollView");
    }
    #endregion ----------- UPDATE_MY_FRIEND_SCREEN_LIST -----------

    #region ----------- SETUP_MYFRIEND_SCREEN_LIST ---------------

    private void OnMyFriendMenuButtonClick(string _friendType, int _numberOfMyFriendsEntries, int _friendTypePrefab, Transform _overallContentScrollViewTransform, string toActivatePanel)
    {
        UnityEngine.Debug.Log("OnAddFriendsMenuButtonClick :::");
        SetupMyFriendScreen(_friendType, _numberOfMyFriendsEntries, _friendTypePrefab, _overallContentScrollViewTransform, toActivatePanel);
    }
    #endregion ----------- SETUP_MYFRIEND_SCREEN_LIST ---------------

    #region ----------- SETUP_MYFRIENDS_SCREEN ---------------

    private void SetupMyFriendScreen(string _friendType, int _numberOfMyFriendsEntries, int _friendTypePrefab, Transform _contentTransform, string toActivatePanel)
    {
        string s = "MyFriends_scrollView";
        ButtonWithPanelsManager.instance.SwitchCategory(s);
        Dictionary<string, object> getMyFriendsParameters = new Dictionary<string, object>
        {
            {"type", _friendType},
            {"offset", 0},
            {"limit", _numberOfMyFriendsEntries},
            {"search", ""}
        };

        UnityEngine.Debug.Log("numberOfMyFriendEntries ::: " + _numberOfMyFriendsEntries);
        SessionManager.Instance.MyFriendsRequest(getMyFriendsParameters, onSuccess: (response, responseCode) =>
        {
            UnityEngine.Debug.Log("MyFriendsRequestPost Process is successfull !" + response);
            GetMyFriendsDataResponse getMyFriendsDataResponse = JsonUtility.FromJson<GetMyFriendsDataResponse>(response);

            // Gettting LeaderBoardScreen Gameobject // Setting Up Leaderboard And Displaying It
            GameObject myFriendsScreen = UIManager.Instance.GetAllUICategories().Find(UIReference => UIReference.name == "Unknown").references.Find((uireference) => uireference.name == "FriendsScreen").uiElement;

            myFriendsScreen.GetComponent<FriendsUiController>().ShowMyFriendsData(getMyFriendsDataResponse, _friendTypePrefab, _contentTransform, toActivatePanel);
        },
        onError: (errorResponse, errorCode) =>
        {
            UnityEngine.Debug.Log("Error" + errorResponse);
            GetUsersDataResponse getUsersDataResponse = JsonUtility.FromJson<GetUsersDataResponse>(errorResponse);
            if (getUsersDataResponse != null)
            {
                HelperUtil.ShowMessage(getUsersDataResponse.message + ".");
            }

            SceneManager.LoadScene("UI_Scene");
            UIManager.Instance.DeactivatePanel(UI_Library.Panel, UI_Library.Login_Panel_Path);
            UIManager.Instance.ActivatePanel(UI_Library.Panel, UI_Library.Loading_Panel_Path);

        });
    }
    #endregion ----------- SETUP_MYFRIENDS_SCREEN ---------------

    #endregion ------------- MyFriendScreen --------------

    #region -------------- FriendRequestsScreen -----------

    #region ----------- UPDATE_FRIEND_REQUEST_SCREEN_LIST -----------

    public void UpdateFriendRequestScreen()
    {
        //FriendType Selected : friend
        int _friendTypeInt = (int)FriendType.received; // Example value, you can set it to 0, 1, or 2
        string _friendType = _friendTypeInt == 0 ? "sent" : (_friendTypeInt == 1 ? "received" : "friend");

        //FriendTypePrefab
        int _friendTypePrefab = (int)FriendTypePrefab.acceptRejectFriend;

        // MyFriends scrollView 
        var scrollView = UIManager.Instance.GetAllUICategories().Find(UIReference => UIReference.name == "ScrollView").references.Find((uireference) => uireference.name == "FriendRequests_scrollView");

        ContentSizeFitter contentSizeFitter = scrollView.uiElement.GetComponentInChildren<ContentSizeFitter>();

        OnFriendRequestMenuButtonClick(_friendType, 150, _friendTypePrefab, contentSizeFitter.transform, "FriendRequests_scrollView");
    }
    #endregion ----------- UPDATE_FRIEND_REQUEST_SCREEN_LIST -----------

    #region ----------- SETUP_FRIEND_REQUEST_SCREEN_LIST ---------------

    private void OnFriendRequestMenuButtonClick(string _friendType, int _numberOfFriendRequestsEntries, int _friendTypePrefab, Transform _overallContentScrollViewTransform, string toActivatePanel)
    {
        UnityEngine.Debug.Log("OnAddFriendsMenuButtonClick :::");
        SetupFriendRequestScreen(_friendType, _numberOfFriendRequestsEntries, _friendTypePrefab, _overallContentScrollViewTransform, toActivatePanel);
    }
    #endregion ----------- SETUP_FRIEND_REQUEST_SCREEN_LIST ---------------

    #region ----------- SETUP_FRIEND_REQUESTS_SCREEN ---------------

    private void SetupFriendRequestScreen(string _friendType, int _numberOfFriendRequestsEntries, int _friendTypePrefab, Transform _contentTransform, string toActivatePanel)
    {
        string s = "FriendRequests_scrollView";
        ButtonWithPanelsManager.instance.SwitchCategory(s);
        Dictionary<string, object> getFriendRequestParameters = new Dictionary<string, object>
        {
            {"type", _friendType},
            {"offset", 0},
            {"limit", _numberOfFriendRequestsEntries},
            {"search", ""}
        };

        UnityEngine.Debug.Log("numberOfMyFriendEntries ::: " + _numberOfFriendRequestsEntries);
        SessionManager.Instance.FriendsRequest(getFriendRequestParameters, onSuccess: (response, responseCode) =>
        {
            UnityEngine.Debug.Log("GetUsersPost Process is successfull !" + response);
            GetFriendRequestsDataResponse getFriendRequestsDataResponse = JsonUtility.FromJson<GetFriendRequestsDataResponse>(response);

            // Gettting LeaderBoardScreen Gameobject // Setting Up Leaderboard And Displaying It
            GameObject myFriendsScreen = UIManager.Instance.GetAllUICategories().Find(UIReference => UIReference.name == "Unknown").references.Find((uireference) => uireference.name == "FriendsScreen").uiElement;

            myFriendsScreen.GetComponent<FriendsUiController>().ShowFriendRequestsData(getFriendRequestsDataResponse, _friendTypePrefab, _contentTransform, toActivatePanel);
        },
        onError: (errorResponse, errorCode) =>
        {
            UnityEngine.Debug.Log("Error" + errorResponse);
            GetFriendRequestsDataResponse getFriendRequestsDataResponse = JsonUtility.FromJson<GetFriendRequestsDataResponse>(errorResponse);
            if (getFriendRequestsDataResponse != null)
            {
                HelperUtil.ShowMessage(getFriendRequestsDataResponse.message + ".");
            }

            SceneManager.LoadScene("UI_Scene");
            UIManager.Instance.DeactivatePanel(UI_Library.Panel, UI_Library.Login_Panel_Path);
            UIManager.Instance.ActivatePanel(UI_Library.Panel, UI_Library.Loading_Panel_Path);

        });
    }
    #endregion ----------- SETUP_FRIEND_REQUESTS_SCREEN ---------------

    #endregion -------------- FriendRequestsScreen -----------

    #region --------- InspectorNativeShareLink ------------

    public void InspectorNativeClickShare(string _roomID)
    {
        //string roomID = UIManager.Instance.GetText(UI_Library.Text, UI_Library.Share_ROOMID_Text_Path).text;

        string nativeShareTextMessage = NativeShareLinks.instance.shareText;
        string nativeGameLink = NativeShareLinks.instance.gameLink;
        string nativeShareMessage = nativeShareTextMessage + "\n" + nativeGameLink + "\n";

        string shareMessage = nativeShareMessage + "\n" + "Join my game! Room ID: " + _roomID + "\n";

        NativeShareLinks.instance.ClickShare(shareMessage);
    }
    #endregion --------- InspectorNativeShareLink ------------

    #region -------- UpdateShareRoomIDFriendScreen -------------

    #region ----------- UPDATE_SHARE_ROOMID_FRIEND_SCREEN_LIST -----------

    public void UpdateShareRoomIDFriendScreen(string _friendType, string _searchPlayerText)
    {
        // AddFriends scrollView 
        var scrollView = UIManager.Instance.GetAllUICategories().Find(UIReference => UIReference.name == "ScrollView").references.Find((uireference) => uireference.name == "ShareRoom_scrollView");

        ContentSizeFitter contentSizeFitter = scrollView.uiElement.GetComponentInChildren<ContentSizeFitter>();

        OnUpdateShareRoomIDFriendButtonClick(_friendType, _searchPlayerText, 150, contentSizeFitter.transform);
    }
    #endregion ----------- UPDATE_SHARE_ROOMID_FRIEND_SCREEN_LIST -----------

    #region ----------- SETUP_UPDATE_SHARE_ROOMID_FRIEND_SCREEN_LIST ---------------

    private void OnUpdateShareRoomIDFriendButtonClick(string _friendType, string _searchPlayerText, int _numberOfFriendEntries, Transform _overallContentScrollViewTransform)
    {
        UnityEngine.Debug.Log("OnAddFriendsMenuButtonClick :::");
        SetupShareRoomIDFriendScreen(_friendType, _searchPlayerText, _numberOfFriendEntries, _overallContentScrollViewTransform);
    }
    #endregion ----------- SETUP_UPDATE_SHARE_ROOMID_FRIEND_SCREEN_LIST ---------------

    #region ----------- SET__UPDATE_SHARE_ROOMID_FRIEND_SCREEN ---------------
    private void SetupShareRoomIDFriendScreen(string _friendType, string _searchPlayerText, int _numberOfShareRoomIDFriendEntries, Transform _contentTransform)
    {
        Dictionary<string, object> getShareRoomIDFriendsDataParameters = new Dictionary<string, object>
        {
            {"type", _friendType},
            {"offset", 0},
            {"limit", _numberOfShareRoomIDFriendEntries},
            {"search", _searchPlayerText}
        };

        UnityEngine.Debug.Log("numberOfShareRoomIDFriendEntries ::: " + _numberOfShareRoomIDFriendEntries);
        SessionManager.Instance.MyFriendsRequest(getShareRoomIDFriendsDataParameters, onSuccess: (response, responseCode) =>
        {
            UnityEngine.Debug.Log("GetShareRoomIDFriendsPost Process is successfull !" + response);
            ShareRoomIDFriendsDataResponse getShareRoomIDFriendsDataResponse = JsonUtility.FromJson<ShareRoomIDFriendsDataResponse>(response);

            // Gettting LeaderBoardScreen Gameobject // Setting Up Leaderboard And Displaying It
            GameObject shareRoomFriendsScreen = UIManager.Instance.GetPanel(UI_Library.Panel, UI_Library.ShareRoom_Panel_Path);

            shareRoomFriendsScreen.GetComponent<ShareRoomIDFriendHandler>().ShowShareRoomIDFriendsData(getShareRoomIDFriendsDataResponse, _contentTransform);
        },
        onError: (errorResponse, errorCode) =>
        {
            UnityEngine.Debug.Log("Error" + errorResponse);
            ShareRoomIDFriendsDataResponse getShareRoomIDFriendsDataResponse = JsonUtility.FromJson<ShareRoomIDFriendsDataResponse>(errorResponse);
            if (getShareRoomIDFriendsDataResponse != null)
            {
                HelperUtil.ShowMessage(getShareRoomIDFriendsDataResponse.message + ".");
            }

            SceneManager.LoadScene("UI_Scene");
            UIManager.Instance.DeactivatePanel(UI_Library.Panel, UI_Library.Login_Panel_Path);
            UIManager.Instance.ActivatePanel(UI_Library.Panel, UI_Library.Loading_Panel_Path);

        });
    }
    #endregion ----------- SET__UPDATE_SHARE_ROOMID_FRIEND_SCREEN ---------------

    #endregion -------- UpdateShareRoomIDFriendScreen -------------

    #endregion ------- FRIENDS MODULE ----------

    #region ----------- SET_LEADERBOARD ---------------
    private void OnLeaderboardButtonsClick(string type, int numberOfLeaderboardEntries, Transform _contentTransform, Transform _topThreePlayersContentTrasnform, string toActivatePanel)
    {
        Dictionary<string, object> leaderboardParameters = new Dictionary<string, object>
        {
            {"offset", 0},
            {"limit", numberOfLeaderboardEntries},
            {"type", type}
        };
        UnityEngine.Debug.Log("numberOfLeaderboardEntries ::: " + numberOfLeaderboardEntries);
        SessionManager.Instance.LeaderboardPost(leaderboardParameters, onSuccess: (response, responseCode) =>
        {
            UnityEngine.Debug.Log("LeaderboardPost Process is successfull !" + response);
            LeaderBoardResponse leaderBoardResponse = JsonUtility.FromJson<LeaderBoardResponse>(response);

            // Gettting LeaderBoardScreen Gameobject // Setting Up Leaderboard And Displaying It
            GameObject leaderBaordScreen = UIManager.Instance.GetAllUICategories().Find(UIReference => UIReference.name == "Unknown").references.Find((uireference) => uireference.name == "LeaderboardScreen").uiElement;

            leaderBaordScreen.GetComponent<LeaderBoradUiController>().ShowLeaderboard(leaderBoardResponse, _contentTransform, _topThreePlayersContentTrasnform, toActivatePanel);
        },
        onError: (errorResponse, errorCode) =>
        {
            if (!InternetManager.Instance.IsInternetAvailable())
            {
                HelperUtil.ShowMessage("Please check your internet connection.", "");
            }
            else
            {
                UnityEngine.Debug.Log("Error" + errorResponse);
                LeaderBoardResponse leaderBoardResponse = JsonUtility.FromJson<LeaderBoardResponse>(errorResponse);
                if (leaderBoardResponse != null)
                {
                    HelperUtil.ShowMessage(leaderBoardResponse.message + ".");
                }

            }
            SceneManager.LoadScene("UI_Scene");
            UIManager.Instance.DeactivatePanel(UI_Library.Panel, UI_Library.Login_Panel_Path);
            UIManager.Instance.ActivatePanel(UI_Library.Panel, UI_Library.Loading_Panel_Path);


        });
    }

    #endregion ----------- SET_LEADERBOARD ---------------


    #region ------ OnLeaderBoardButtonsTypesClick -------

    private void OnDefaultLeaderboardButtonClick(int _numberOfLeaderboardEntries, Transform _overallContentScrollViewTransform, Transform _topThreePlayers_Content_HolderGameobjectTransform, string toActivatePanel)
    {
        UnityEngine.Debug.Log("OnDefaultLeaderboardButtonClick :::");
        OnLeaderboardButtonsClick("", _numberOfLeaderboardEntries, _overallContentScrollViewTransform, _topThreePlayers_Content_HolderGameobjectTransform, toActivatePanel);
    }
    private void OnDailyButtonClick(int _numberOfLeaderboardEntries, Transform _overallContentScrollViewTransform, Transform _topThreePlayers_Content_HolderGameobjectTransform, string toActivatePanel)
    {
        OnLeaderboardButtonsClick("daily", _numberOfLeaderboardEntries, _overallContentScrollViewTransform, _topThreePlayers_Content_HolderGameobjectTransform, toActivatePanel);
    }
    private void OnWeeklyButtonClick(int _numberOfLeaderboardEntries, Transform _overallContentScrollViewTransform, Transform _topThreePlayers_Content_HolderGameobjectTransform, string toActivatePanel)
    {
        OnLeaderboardButtonsClick("weekly", _numberOfLeaderboardEntries, _overallContentScrollViewTransform, _topThreePlayers_Content_HolderGameobjectTransform, toActivatePanel);
    }
    private void OnMonthlyButtonClick(int _numberOfLeaderboardEntries, Transform _overallContentScrollViewTransform, Transform _topThreePlayers_Content_HolderGameobjectTransform, string toActivatePanel)
    {
        OnLeaderboardButtonsClick("monthly", _numberOfLeaderboardEntries, _overallContentScrollViewTransform, _topThreePlayers_Content_HolderGameobjectTransform, toActivatePanel);
    }
    private void OnYearlyButtonClick(int _numberOfLeaderboardEntries, Transform _overallContentScrollViewTransform, Transform _topThreePlayers_Content_HolderGameobjectTransform, string toActivatePanel)
    {
        OnLeaderboardButtonsClick("yearly", _numberOfLeaderboardEntries, _overallContentScrollViewTransform, _topThreePlayers_Content_HolderGameobjectTransform, toActivatePanel);
    }
    private void OnOverallButtonClick(int _numberOfLeaderboardEntries, Transform _overallContentScrollViewTransform, Transform _topThreePlayers_Content_HolderGameobjectTransform, string toActivatePanel)
    {
        OnLeaderboardButtonsClick("", _numberOfLeaderboardEntries, _overallContentScrollViewTransform, _topThreePlayers_Content_HolderGameobjectTransform, toActivatePanel);
    }
    #endregion ------ OnOverallButtonClick -------

    private void InitializingAndEmptyLeaderboardScreensData()
    {

        #region ------ *** LeaderboardScreensScrollViewTransforms || TopThreePlayersContentTransforms *** -----------

        #endregion ------ LeaderboardScreensScrollViewTransforms || TopThreePlayersContentTransforms -----------

        #region ----- LeaderBoard Overall ------
        var leaderboardscrollView = UIManager.Instance.GetAllUICategories().Find(UIReference => UIReference.name == "ScrollView").references.Find((uireference) => uireference.name == "Overall_scrollView");

        var overall = leaderboardscrollView.uiElement.transform.parent;

        ContentSizeFitter contentSizeFitter = leaderboardscrollView.uiElement.GetComponentInChildren<ContentSizeFitter>();

        GameObject overalltopThreePlayers = overall.GetComponentInChildren<HorizontalLayoutGroup>().gameObject;

        LeaderboardScreensTransforms.Add(contentSizeFitter.transform);
        LeaderboardTopThreeScreensTransforms.Add(overalltopThreePlayers.transform);
        #endregion

        #region --------- LeaderBoard Daily ----------
        UIReference overallscrollView = UIManager.Instance.GetAllUICategories().Find(UIReference => UIReference.name == "ScrollView").references.Find((uireference) => uireference.name == "Daily_scrollView");

        var daily = overallscrollView.uiElement.transform.parent;

        ContentSizeFitter dailycontentSizeFitter = overallscrollView.uiElement.GetComponentInChildren<ContentSizeFitter>();

        GameObject dailytopThreePlayers = daily.GetComponentInChildren<HorizontalLayoutGroup>().gameObject;

        LeaderboardScreensTransforms.Add(dailycontentSizeFitter.transform);
        LeaderboardTopThreeScreensTransforms.Add(dailytopThreePlayers.transform);
        #endregion --------- LeaderBoard Daily ----------

        #region -------- LeaderBoard Weekly ---------
        var weeklyscrollView = UIManager.Instance.GetAllUICategories().Find(UIReference => UIReference.name == "ScrollView").references.Find((uireference) => uireference.name == "Weekly_scrollView");

        var weeklyoverall = weeklyscrollView.uiElement.transform.parent;

        ContentSizeFitter weeklycontentSizeFitter = weeklyscrollView.uiElement.GetComponentInChildren<ContentSizeFitter>();

        GameObject weeklytopThreePlayers = weeklyoverall.GetComponentInChildren<HorizontalLayoutGroup>().gameObject;

        LeaderboardScreensTransforms.Add(weeklycontentSizeFitter.transform);
        LeaderboardTopThreeScreensTransforms.Add(weeklytopThreePlayers.transform);
        #endregion -------- LeaderBoard Weekly ---------

        #region --------- LeaderBoard Monthly -----------
        var monthlyscrollView = UIManager.Instance.GetAllUICategories().Find(UIReference => UIReference.name == "ScrollView").references.Find((uireference) => uireference.name == "Monthly_scrollView");

        var monthlyoverall = monthlyscrollView.uiElement.transform.parent;

        ContentSizeFitter monthlycontentSizeFitter = monthlyscrollView.uiElement.GetComponentInChildren<ContentSizeFitter>();

        GameObject monthlytopThreePlayers = monthlyoverall.GetComponentInChildren<HorizontalLayoutGroup>().gameObject;

        LeaderboardScreensTransforms.Add(monthlycontentSizeFitter.transform);
        LeaderboardTopThreeScreensTransforms.Add(monthlytopThreePlayers.transform);
        #endregion --------- LeaderBoard Monthly -----------

        #region ------- LeaderBoard Yearly -------
        var yearlyscrollView = UIManager.Instance.GetAllUICategories().Find(UIReference => UIReference.name == "ScrollView").references.Find((uireference) => uireference.name == "Yearly_scrollView");

        var yearlyoverall = yearlyscrollView.uiElement.transform.parent;

        ContentSizeFitter yearlycontentSizeFitter = yearlyscrollView.uiElement.GetComponentInChildren<ContentSizeFitter>();

        GameObject yearlytopThreePlayers = yearlyoverall.GetComponentInChildren<HorizontalLayoutGroup>().gameObject;

        LeaderboardScreensTransforms.Add(yearlycontentSizeFitter.transform);
        LeaderboardTopThreeScreensTransforms.Add(yearlytopThreePlayers.transform);
        #endregion ------- LeaderBoard Yearly -------

        #region ------ *** FriendsScreensContentTransforms *** -----------

        #endregion ------ FriendsScreensContentTransforms -----------

        #region ---- AddFriends scrollView ----
        var addFriendsscrollView = UIManager.Instance.GetAllUICategories().Find(UIReference => UIReference.name == "ScrollView").references.Find((uireference) => uireference.name == "AddFriends_scrollView");

        var addfriendsscrollviewTransform = addFriendsscrollView.uiElement.transform.parent;

        ContentSizeFitter addfriendscontentSizeFitter = addFriendsscrollView.uiElement.GetComponentInChildren<ContentSizeFitter>();

        FriendScreensTransforms.Add(addfriendscontentSizeFitter.transform);
        #endregion ---- AddFriends scrollView ---- 

        #region ---- MyFriends scrollView -----
        var myFriendsscrollView = UIManager.Instance.GetAllUICategories().Find(UIReference => UIReference.name == "ScrollView").references.Find((uireference) => uireference.name == "MyFriends_scrollView");

        var myFriendsscrollviewTransform = myFriendsscrollView.uiElement.transform.parent;

        ContentSizeFitter myFriendscontentSizeFitter = myFriendsscrollView.uiElement.GetComponentInChildren<ContentSizeFitter>();

        FriendScreensTransforms.Add(myFriendscontentSizeFitter.transform);
        #endregion ---- MyFriends scrollView -----

        #region --------- FriendRequests scrollView ---------
        var friendRequestsscrollView = UIManager.Instance.GetAllUICategories().Find(UIReference => UIReference.name == "ScrollView").references.Find((uireference) => uireference.name == "FriendRequests_scrollView");

        var friendRequestsscrollview = friendRequestsscrollView.uiElement.transform.parent;

        ContentSizeFitter friendRequestscontentSizeFitter = friendRequestsscrollView.uiElement.GetComponentInChildren<ContentSizeFitter>();

        FriendScreensTransforms.Add(friendRequestscontentSizeFitter.transform);
        #endregion --------- FriendRequests scrollView ---------

        EmptyLeaderboardScreensContent(); //EmptyLeaderboardScreensContent
    }

    public List<Transform> LeaderboardScreensTransforms;
    public List<Transform> LeaderboardTopThreeScreensTransforms;
    public List<Transform> FriendScreensTransforms;
    private void EmptyLeaderboardScreensContent()
    {
        for (int i = 0; i < LeaderboardScreensTransforms.Count; i++)
        {
            Transform _currentLeaderboardScreenContentTranform = LeaderboardTopThreeScreensTransforms[i];
            Transform _currentLeaderboardTopThreeContentTranform = LeaderboardScreensTransforms[i];
            EmptyLeaderboardContent(_currentLeaderboardScreenContentTranform, _currentLeaderboardTopThreeContentTranform);
        }
        for (int i = 0; i < FriendScreensTransforms.Count; i++)
        {
            Transform _currentFriendContentTransfrom = FriendScreensTransforms[i];
            EmptyMyFriendsListContent(_currentFriendContentTransfrom);
        }
    }

    public void EmptyLeaderboardContent(Transform _contentTransform, Transform _topThreePlayersTrasnform)
    {
        // First Empty The Leaderboard TopPlayers Content Field
        foreach (var item in _topThreePlayersTrasnform.GetComponentsInChildren<TopThreePlayerBoardItem>())
        {
            Destroy(item.gameObject);
        }

        // First Empty The Leaderboard ScrollView Content Field
        foreach (var item in _contentTransform.GetComponentsInChildren<LeaderBoardItem>())
        {
            Destroy(item.gameObject);
        }
    }

    public void EmptyMyFriendsListContent(Transform _contentTransform)
    {
        // First Empty The Leaderboard ScrollView Content Field
        foreach (var item in _contentTransform.GetComponentsInChildren<IFriend>())
        {
            item.Destroy();
        }
    }

    void EmptySearchBarIF()
    {
        //Empty searchUsersIF InputField
        InputField searchUsersIF = UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.SearchUsers_InputField_Path);
        searchUsersIF.text = "";
    }

    public void SetBoolValue(bool value)
    {
        CardArrangement.instance.SetIsAscendingOrder(value);
    }

    public void ChangePassword()
    {
        InputField oldPassIf = UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.OldPassword_if_Path);
        InputField newPassIf = UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.NewPassword_if_Path);
        InputField confirmPassIf = UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.ConfirmNewPass_if_Path);

        string oldpass = oldPassIf.text;
        string newpass = newPassIf.text;
        string confirmpass = confirmPassIf.text;

        bool newpassContainsSpace = newpass.Contains(" ");

        if (string.IsNullOrWhiteSpace(oldpass))
        {
            HelperUtil.ShowMessage("Please enter old password", "الرجاء إدخال كلمة المرور القديمة", primaryButtonOnClickListener: () => AudioManager.instance.InspectorBasedSetEffectsAudioSource());
            return;
        }
        if (string.IsNullOrWhiteSpace(newpass))
        {
            HelperUtil.ShowMessage("Please enter new password.", "الرجاء إدخال كلمة المرور الجديدة.", primaryButtonOnClickListener: () => AudioManager.instance.InspectorBasedSetEffectsAudioSource());
            return;
        }
        if (newpassContainsSpace)
        {
            HelperUtil.ShowMessage("New password does not contain any space.", "كلمة المرور الجديدة لا تحتوي على أي مسافة", primaryButtonOnClickListener: () => AudioManager.instance.InspectorBasedSetEffectsAudioSource());
            return;
        }
        if (string.IsNullOrWhiteSpace(confirmpass))
        {
            HelperUtil.ShowMessage("Please enter confirm password.", "الرجاء إدخال تأكيد كلمة المرور.", primaryButtonOnClickListener: () => AudioManager.instance.InspectorBasedSetEffectsAudioSource());
            return;
        }
        if (newpass != confirmpass)
        {
            HelperUtil.ShowMessage("New Password and Confirm New password does not match.", "كلمة المرور الجديدة وتأكيد كلمة المرور الجديدة غير متطابقة.", primaryButtonOnClickListener: () => AudioManager.instance.InspectorBasedSetEffectsAudioSource());
            return;
        }

        Dictionary<string, object> ChangePasswordParameters = new Dictionary<string, object>
        {
            {"oldPassword", oldpass},
            {"newPassword", newpass}
        };

        UnityEngine.Debug.Log("oldPassword : " + oldpass + " newPassword : " + newpass);

        SessionManager.Instance.ChangePassword(ChangePasswordParameters, onSuccess: (response, responseCode) =>
        {
            ChangePassword changePasswordResponse = JsonUtility.FromJson<ChangePassword>(response);
            UnityEngine.Debug.Log("Password Changed Successfully! : " + changePasswordResponse.message);
            HelperUtil.ShowMessage(changePasswordResponse.message, primaryButtonOnClickListener: () =>
            {
                UIManager.Instance.DeactivatePanel(UI_Library.Panel, UI_Library.ChangePassword_Panel_Path);
                UIManager.Instance.ActivatePanel(UI_Library.Panel, UI_Library.Login_Panel_Path);
            }, hideSecondaryButton: true);

            oldPassIf.text = "";
            newPassIf.text = "";
            confirmPassIf.text = "";
        },
        onError: (errorResponse, errorCode) =>
        {
            if (!InternetManager.Instance.IsInternetAvailable())
            {
                HelperUtil.ShowMessage("Please check your internet connection.", "");
            }
            else
            {
                UnityEngine.Debug.Log("Error: " + errorResponse);
                ChangePassword changePasswordResponse = JsonUtility.FromJson<ChangePassword>(errorResponse);
                HelperUtil.ShowMessage(changePasswordResponse.message);
            }

            
        });
    }

    public void ButtonClickSound()
    {
        AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick);
    }

    public void DeleteAccount()
    {
        UnityEngine.Debug.Log("Deleting Account ::: ");
        SessionManager.Instance.DeleteAccount(null, onSuccess: (response, responseCode) =>
        {
            DeleteAccount deletePasswordResponse = JsonUtility.FromJson<DeleteAccount>(response);
            LogOut();
            UnityEngine.Debug.Log("Deleting Account : " + deletePasswordResponse.message);
        },
        onError: (errorResponse, errorCode) =>
        {
            if (!InternetManager.Instance.IsInternetAvailable())
            {
                HelperUtil.ShowMessage("Please check your internet connection.", "");
            }
            else
            {
                UnityEngine.Debug.Log("Error: " + errorResponse);
            }
            
        });
    }

    public void ChangeSearchInputField(string value)
    {
        var scrollView = UIManager.Instance.GetAllUICategories().Find(UIReference => UIReference.name == "ScrollView").references.Find((uireference) => uireference.name == "AddFriends_scrollView");

        var addfriendsscrollview = scrollView.uiElement.transform.parent;

        ContentSizeFitter contentSizeFitter = scrollView.uiElement.GetComponentInChildren<ContentSizeFitter>();

        string _searchPlayerText = UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.SearchUsers_InputField_Path).text;

        OnAddFriendsMenuButtonClick(_searchPlayerText, 150, (int)FriendTypePrefab.addFriend, contentSizeFitter.transform, "AddFriendsScreen");
    }

    public void ClearTheInputField()
    {
        InputField oldPassIf = UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.OldPassword_if_Path);
        InputField newPassIf = UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.NewPassword_if_Path);
        InputField confirmPassIf = UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.ConfirmNewPass_if_Path);

        oldPassIf.text = "";
        newPassIf.text = "";
        confirmPassIf.text = "";
    }

    public void DeleteChildren(Transform parentTransform)
    {
        // Loop through all the children of the parent Transform
        foreach (Transform child in parentTransform)
        {
            // Destroy each child game object
            Destroy(child.gameObject);
        }
    }

    public void OpenUrl(string englishUrl)
    {
        int LocaleID = PlayerPrefs.GetInt("LocaleID");
        if (LocaleID == 0)
        {
            Application.OpenURL(englishUrl);
        }
        else
        {
            Application.OpenURL(englishUrl);
        }
    }
}

