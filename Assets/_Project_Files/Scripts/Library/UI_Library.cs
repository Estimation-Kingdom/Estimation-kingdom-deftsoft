public static class UI_Library
{ 
    #region UI_ELEMENTS
    public static string Panel = "Panel";
    public static string Button = "Button";
    public static string Text = "Text";
    public static string Toggle = "Toggle";
    public static string InputField = "InputField";
    public static string Slider = "Slider";
    public static string Dropdown = "Dropdown";
    public static string ScrollView = "ScrollView";
    public static string Image = "Image";
    public static string RawImage = "RawImage";
    public static string Mask = "Mask";
    public static string Canvas = "Canvas";
    public static string CanvasGroup = "CanvasGroup";
    public static string Unknown = "Unknown";
    #endregion UI_ELEMENTS      

    #region UI_REGEX

    #endregion UI_REGEX

    #region PANEL
    #region PANEL_PATHS
    // Automatically updated
    public const string Login_Panel_Path = "Main_Canvas/Login_Panel";
    public const string PlayWithFriends_Panel_Path = "Main_Canvas/PlayWithFriends_Panel";
    public const string JoinRoom_Panel_Path = "Main_Canvas/JoinRoom_Panel";
    public const string GameSetup_Panel_Path = "Main_Canvas/GameSetup_Panel";
    public const string DiamondGameSetup_Panel_Path = "Main_Canvas/DiamondGameSetup_Panel";
    public const string CreateRoom_Panel_Path = "Main_Canvas/CreateRoom_Panel";
    public const string MatchMaking_Panel_Path = "Main_Canvas/MatchMaking_Panel";
    public const string Game_Panel_Path = "Main_Canvas/Game_Panel";
    public const string Notifications_Panel_Path = "Main_Canvas/Notifications_Panel";
    public const string ShareRoom_Panel_Path = "Main_Canvas/ShareRoom_Panel";
    public const string SelectLanguage_Panel_Path = "Main_Canvas/SelectLanguage_Panel";
    public const string MainMenu_Panel_Path = "Main_Canvas/MainMenu_Panel";
    public const string RegisterWithEmail_Panel_Path = "Main_Canvas/RegisterWithEmail_Panel";
    public const string Settings_Panel_Path = "Main_Canvas/Settings_Panel";
    public const string Register_Panel_Path = "Main_Canvas/Register_Panel";
    public const string ChangePassword_Panel_Path = "Main_Canvas/ChangePassword_Panel";
    public const string MyProfile_Panel_Path = "Main_Canvas/MyProfile_Panel";
    public const string ForgotPass_Panel_Path = "Main_Canvas/ForgotPass_Panel";
    public const string RestorePass_Panel_Path = "Main_Canvas/RestorePass_Panel";
    public const string CreateNewProfile_Panel_Path = "Main_Canvas/CreateNewProfile_Panel";
    public const string Loading_Panel_Path = "Main_Canvas/Loading_Panel";
    public const string OfflineGameSetup_Panel_Path = "Main_Canvas/OfflineGameSetup_Panel";

    #endregion PANEL_PATHS
    #region PANEL_IDS
    // Automatically updated
    public const string Login_Panel_ID = "28034";
    public const string PlayWithFriends_Panel_ID = "29014";
    public const string JoinRoom_Panel_ID = "34522";
    public const string GameSetup_Panel_ID = "27844";
    public const string DiamondGameSetup_Panel_ID = "35340";
    public const string CreateRoom_Panel_ID = "27854";
    public const string MatchMaking_Panel_ID = "26152";
    public const string Game_Panel_ID = "29356";
    public const string Notifications_Panel_ID = "28802";
    public const string ShareRoom_Panel_ID = "27462";
    public const string SelectLanguage_Panel_ID = "30556";
    public const string MainMenu_Panel_ID = "36580";
    public const string RegisterWithEmail_Panel_ID = "34890";
    public const string Settings_Panel_ID = "26874";
    public const string Register_Panel_ID = "25156";
    public const string ChangePassword_Panel_ID = "25724";
    public const string MyProfile_Panel_ID = "31584";
    public const string ForgotPass_Panel_ID = "31840";
    public const string RestorePass_Panel_ID = "36570";
    public const string CreateNewProfile_Panel_ID = "24560";
    public const string Loading_Panel_ID = "354542";
    public const string OfflineGameSetup_Panel_ID = "434216";

    #endregion PANEL_IDS
    #endregion PANEL

    #region BUTTON
    #region BUTTON_PATHS
    // Automatically updated
    public const string Login_button_Path = "Main_Canvas/Login_Panel/Body/Middle/Login_button";
    public const string CreateProfile_btn_Path = "Main_Canvas/CreateNewProfile_Panel/Body/Middle/ProfileCard_image/CreateProfile_btn";
    public const string Pencil_button_Path = "Main_Canvas/CreateNewProfile_Panel/Body/Middle/ProfileCard_image/ProfileDP_image/Pencil_button";
    public const string GoogleLogin_button_Path = "Main_Canvas/Login_Panel/Body/Middle/SocialLoginButtonsArea/GoogleLogin_button";
    public const string FBLogin_button_Path = "Main_Canvas/Login_Panel/Body/Middle/SocialLoginButtonsArea/FBLogin_button";
    public const string AppleLogin_button_Path = "Main_Canvas/Login_Panel/Body/Middle/SocialLoginButtonsArea/AppleLogin_button";
    public const string GoToRegister_button_Path = "Main_Canvas/Login_Panel/Body/Middle/GoToRegister_button";
    public const string EmailRegister_button_Path = "Main_Canvas/Register_Panel/Body/Middle/EmailRegister_button";
    public const string GoogleRegister_button_Path = "Main_Canvas/Register_Panel/Body/Middle/SocialLoginButtonsArea/GoogleRegister_button";
    public const string FBRegister_button_Path = "Main_Canvas/Register_Panel/Body/Middle/SocialLoginButtonsArea/FBRegister_button";
    public const string AppleRegister_button_Path = "Main_Canvas/Register_Panel/Body/Middle/SocialLoginButtonsArea/AppleRegister_button";
    public const string GoToLoginButton_Path = "Main_Canvas/Register_Panel/Body/Middle/GoToLoginButton";
    public const string RegisterwithEmail_button_Path = "Main_Canvas/RegisterWithEmail_Panel/Body/Middle/RegisterwithEmail_button";
    public const string RegisterBack_button_Path = "Main_Canvas/RegisterWithEmail_Panel/Header/RegisterBack_button";
    public const string CNP_Gallery_button_Path = "Main_Canvas/CreateNewProfile_Panel/ImagesGallery_popup/Images_popup/CNP_Gallery_button";
    public const string CoinsAds_button_Path = "Main_Canvas/MainMenu_Panel/Body/Middle/HomeScreen/ButtonsAreaTopRight/CoinsAds_button";
    public const string ForgotPass_Send_button_Path = "Main_Canvas/ForgotPass_Panel/Body/Middle/ForgotPass_Send_button";
    public const string Ok_button_Path = "Main_Canvas/ForgotPass_Panel/OTP_image/OTP_popup/Ok_button";
    public const string Logout_button_Path = "Main_Canvas/MainMenu_Panel/Body/Middle/SettingScreen/Settings_image/BottomButtons/Logout_button";
    public const string LogOutYes_button_Path = "Main_Canvas/MainMenu_Panel/LogOutPopup/Info_popup/LogOutYes_button";
    public const string LogOutNo_button_Path = "Main_Canvas/MainMenu_Panel/LogOutPopup/Info_popup/LogOutNo_button";
    public const string Settings_button_Path = "Main_Canvas/MainMenu_Panel/Body/Right/Settings_button";
    public const string Home_button_Path = "Main_Canvas/MainMenu_Panel/Body/Right/Home_button";
    public const string QuitGame_button_Path = "Main_Canvas/MainMenu_Panel/Body/Middle/SettingScreen/Settings_image/QuitGame_button";
    public const string Yes_Path = "Main_Canvas/MainMenu_Panel/Exit_Popup/Info_popup/Yes";
    public const string No_Path = "Main_Canvas/MainMenu_Panel/Exit_Popup/Info_popup/No";
    public const string RestorePass_button_Path = "Main_Canvas/RestorePass_Panel/Body/Middle/RestorePass_button";
    public const string RestoreOkBtn_Path = "Main_Canvas/RestorePass_Panel/PopupBG/Info_popup/RestoreOkBtn";
    public const string RestorePassBack_button_Path = "Main_Canvas/RestorePass_Panel/Header/RestorePassBack_button";
    public const string Clock_image_Path = "Main_Canvas/MatchMaking_Panel/Body/Middle/MatchMaking_image/Clock_image";
    public const string ForgotPassBack_button_Path = "Main_Canvas/ForgotPass_Panel/Header/ForgotPassBack_button";
    public const string PlayOffline_button_Path = "Main_Canvas/MainMenu_Panel/Body/Middle/HomeScreen/MidButtons/PlayOffline_button";
    public const string EditProfile_button_Path = "Main_Canvas/MyProfile_Panel/Body/Middle/Profile_image/Category_screens/Personal_image/EditProfile_button";
    public const string UpdateProfile_button_Path = "Main_Canvas/MyProfile_Panel/Body/Middle/Profile_image/Category_screens/Personal_image/UpdateProfile_button";
    public const string OfflineStartGame_button_Path = "Main_Canvas/OfflineGameSetupPanel/Body/Middle/OfflineStartGame_button";
    public const string OnlineStartGame_button_Path = "Main_Canvas/GameSetup_Panel/Body/OnlineStartGame_button";
    public const string DiamondStartGame_button_Path = "Main_Canvas/DiamondGameSetup_Panel/Body/Middle/DiamondStartGame_button";
    public const string TimeOutYes_button_Path = "Main_Canvas/MatchMaking_Panel/TimeOut_popup/TimeOut/TimeOutYes_button";
    public const string Agree_button_Path = "Main_Canvas/CreateNewProfile_Panel/TancCPopup_image/TandC_popup/Agree_button";
    public const string User_image_Path = "Main_Canvas/MatchMaking_Panel/Body/Middle/MatchMaking_image/User_image";
    public const string User_image_1_Path = "Main_Canvas/MatchMaking_Panel/Body/Middle/MatchMaking_image/User_image_1";
    public const string User_image_2_Path = "Main_Canvas/MatchMaking_Panel/Body/Middle/MatchMaking_image/User_image_2";
    public const string User_image_3_Path = "Main_Canvas/MatchMaking_Panel/Body/Middle/MatchMaking_image/User_image_3";
    public const string MyProfile_Gallery_button_Path = "Main_Canvas/MyProfile_Panel/GalleryPopup_image/Images_popup/MyProfile_Gallery_button";
    public const string PlayOnline_button_Path = "Main_Canvas/MainMenu_Panel/Body/Middle/HomeScreen/MidButtons/PlayOnline_button";
    public const string PlayWithFriends_button_Path = "Main_Canvas/MainMenu_Panel/Body/Middle/HomeScreen/MidButtons/PlayWithFriends_button";
    public const string DiamondTable_button_Path = "Main_Canvas/MainMenu_Panel/Body/Middle/HomeScreen/MidButtons/DiamondTable_button";
    public const string MM_Back_button_Path = "Main_Canvas/MatchMaking_Panel/Header/MM_Back_button";
    public const string MMCancel_Yes_button_Path = "Main_Canvas/MatchMaking_Panel/Information_popup/Info/MMCancel_Yes_button";
    public const string AddFriends_button_Path = "Main_Canvas/MainMenu_Panel/Body/Middle/FriendsScreen/Friends_image/CategoryButtons_buttons/AddFriends_button";
    public const string MyFriends_button_Path = "Main_Canvas/MainMenu_Panel/Body/Middle/FriendsScreen/Friends_image/CategoryButtons_buttons/MyFriends_button";
    public const string FriendRequest_button_Path = "Main_Canvas/MainMenu_Panel/Body/Middle/FriendsScreen/Friends_image/CategoryButtons_buttons/FriendRequest_button";
    public const string InviteFriends_button_Path = "Main_Canvas/MainMenu_Panel/Body/Middle/FriendsScreen/Friends_image/CategoryButtons_buttons/InviteFriends_button";
    public const string InviteFriends_FriendModule_button_Path = "Main_Canvas/MainMenu_Panel/Body/Middle/FriendsScreen/Friends_image/CategoryButtons_buttons/InviteFriends_FriendModule_button";
    public const string CreateRoom_button_Path = "Main_Canvas/CreateRoom_Panel/Body/CreateRoom_button";
    public const string ShareRoom_button_Path = "Main_Canvas/ShareRoom_Panel/Body/RoomCodeInfo_image/ShareRoom_button";
    public const string ShareRoomStartGame_button_Path = "Main_Canvas/ShareRoom_Panel/Body/ShareRoomStartGame_button";
    public const string JoinRoomReady_button_Path = "Main_Canvas/JoinRoom_Panel/Body/Middle/Join_image/JoinRoomReady_button";
    public const string PWF_JoinRoom_button_Path = "Main_Canvas/PlayWithFriends_Panel/Body/Middle/Area/PWF_JoinRoom_button";
    public const string Friends_button_Path = "Main_Canvas/MainMenu_Panel/Body/Right/Friends_button";
    public const string Leaderboard_button_Path = "Main_Canvas/MainMenu_Panel/Body/Right/Leaderboard_button";
    public const string Overall_button_Path = "Main_Canvas/MainMenu_Panel/Body/Middle/LeaderboardScreen/LeaderBoard/CategoryButtons_buttons/Overall_button";
    public const string Daily_button_Path = "Main_Canvas/MainMenu_Panel/Body/Middle/LeaderboardScreen/LeaderBoard/CategoryButtons_buttons/Daily_button";
    public const string Weekly_button_Path = "Main_Canvas/MainMenu_Panel/Body/Middle/LeaderboardScreen/LeaderBoard/CategoryButtons_buttons/Weekly_button";
    public const string Monthly_button_Path = "Main_Canvas/MainMenu_Panel/Body/Middle/LeaderboardScreen/LeaderBoard/CategoryButtons_buttons/Monthly_button";
    public const string Yearly_button_Path = "Main_Canvas/MainMenu_Panel/Body/Middle/LeaderboardScreen/LeaderBoard/CategoryButtons_buttons/Yearly_button";
    public const string VIP_button_Path = "Main_Canvas/MainMenu_Panel/Body/Middle/HomeScreen/ButtonsAreaTopRight/VIP_button";
    public const string English_AudioLeftToggle_Button_Path = "Main_Canvas/MainMenu_Panel/Body/Middle/SettingScreen/Settings_image/RightButtons/Toggle/English_AudioLeftToggle_Button";
    public const string Arabic_AudioRightToggle_Button_Path = "Main_Canvas/MainMenu_Panel/Body/Middle/SettingScreen/Settings_image/RightButtons/Toggle/Arabic_AudioRightToggle_Button";
    public const string LeftToggle_Path = "Main_Canvas/MainMenu_Panel/Body/Middle/SettingScreen/Settings_image/RightButtons/AudioToggle/Toggle/LeftToggle";
    public const string RightToggle_Path = "Main_Canvas/MainMenu_Panel/Body/Middle/SettingScreen/Settings_image/RightButtons/AudioToggle/Toggle/RightToggle";
    public const string ChangePass_Update_button_Path = "Main_Canvas/ChangePassword_Panel/Footer/ChangePass_Update_button";
    public const string Notifications_button_Path = "Main_Canvas/MainMenu_Panel/Body/Middle/HomeScreen/ButtonsAreaTopRight/Notifications_button";
    public const string Seconds_button_Path = "Main_Canvas/OfflineGameSetup_Panel/Body/Middle/Timer_image/GameObject/Seconds_button";
    public const string Seconds_button1_Path = "Main_Canvas/OfflineGameSetup_Panel/Body/Middle/Timer_image/GameObject/Seconds_button1";
    public const string Seconds_button2_Path = "Main_Canvas/OfflineGameSetup_Panel/Body/Middle/Timer_image/GameObject/Seconds_button2";
    public const string GameType_button_Path = "Main_Canvas/OfflineGameSetup_Panel/Body/Middle/GameType/GameObject/GameType_button";
    public const string GameType_button1_Path = "Main_Canvas/OfflineGameSetup_Panel/Body/Middle/GameType/GameObject/GameType_button1";
    public const string GameType_button2_Path = "Main_Canvas/OfflineGameSetup_Panel/Body/Middle/GameType/GameObject/GameType_button2";

    #endregion BUTTON_PATHS
    #region BUTTON_IDS
    // Automatically updated
    public const string Login_button_ID = "38114";
    public const string CreateProfile_btn_ID = "28624";
    public const string Pencil_button_ID = "24802";
    public const string GoogleLogin_button_ID = "37606";
    public const string FBLogin_button_ID = "32604";
    public const string AppleLogin_button_ID = "32624";
    public const string GoToRegister_button_ID = "38716";
    public const string EmailRegister_button_ID = "38622";
    public const string GoogleRegister_button_ID = "27702";
    public const string FBRegister_button_ID = "32466";
    public const string AppleRegister_button_ID = "37334";
    public const string GoToLoginButton_ID = "37844";
    public const string RegisterwithEmail_button_ID = "32490";
    public const string RegisterBack_button_ID = "27864";
    public const string CNP_Gallery_button_ID = "25788";
    public const string CoinsAds_button_ID = "584728";
    public const string ForgotPass_Send_button_ID = "102834";
    public const string Ok_button_ID = "102660";
    public const string Logout_button_ID = "768530";
    public const string LogOutYes_button_ID = "767896";
    public const string LogOutNo_button_ID = "775672";
    public const string Settings_button_ID = "59576";
    public const string Home_button_ID = "63140";
    public const string QuitGame_button_ID = "132592";
    public const string Yes_ID = "-44862";
    public const string No_ID = "-44864";
    public const string RestorePass_button_ID = "3380934";
    public const string RestoreOkBtn_ID = "3464858";
    public const string RestorePassBack_button_ID = "68568";
    public const string Clock_image_ID = "532590";
    public const string ForgotPassBack_button_ID = "1206948";
    public const string PlayOffline_button_ID = "100546";
    public const string EditProfile_button_ID = "522162";
    public const string UpdateProfile_button_ID = "517322";
    public const string OfflineStartGame_button_ID = "233944";
    public const string OnlineStartGame_button_ID = "190982";
    public const string DiamondStartGame_button_ID = "196748";
    public const string TimeOutYes_button_ID = "600790";
    public const string Agree_button_ID = "555902";
    public const string User_image_ID = "65032";
    public const string User_image_1_ID = "63936";
    public const string User_image_2_ID = "66158";
    public const string User_image_3_ID = "70732";
    public const string MyProfile_Gallery_button_ID = "237570";
    public const string PlayOnline_button_ID = "508172";
    public const string PlayWithFriends_button_ID = "503056";
    public const string DiamondTable_button_ID = "502204";
    public const string MM_Back_button_ID = "250486";
    public const string MMCancel_Yes_button_ID = "250992";
    public const string AddFriends_button_ID = "39350";
    public const string MyFriends_button_ID = "40204";
    public const string FriendRequest_button_ID = "34106";
    public const string InviteFriends_button_ID = "34778";
    public const string InviteFriends_FriendModule_button_ID = "34778";
    public const string CreateRoom_button_ID = "41656";
    public const string ShareRoom_button_ID = "98756";
    public const string ShareRoomStartGame_button_ID = "100026";
    public const string JoinRoomReady_button_ID = "273998";
    public const string PWF_JoinRoom_button_ID = "186748";
    public const string Friends_button_ID = "207898";
    public const string Leaderboard_button_ID = "261028";
    public const string Overall_button_ID = "221082";
    public const string Daily_button_ID = "230948";
    public const string Weekly_button_ID = "223572";
    public const string Monthly_button_ID = "227426";
    public const string Yearly_button_ID = "225690";
    public const string VIP_button_ID = "1047046";
    public const string English_AudioLeftToggle_Button_ID = "1053676";
    public const string Arabic_AudioRightToggle_Button_ID = "1053756";
    public const string LeftToggle_ID = "1045458";
    public const string RightToggle_ID = "1054490";
    public const string ChangePass_Update_button_ID = "711324";
    public const string Notifications_button_ID = "61032";
    public const string Seconds_button_ID = "941642";
    public const string Seconds_button1_ID = "952094";
    public const string Seconds_button2_ID = "949818";
    public const string GameType_button_ID = "1031212";
    public const string GameType_button1_ID = "1030618";
    public const string GameType_button2_ID = "1033776";

    #endregion BUTTON_IDS
    #endregion BUTTON

    #region TEXT
    #region TEXT_PATHS
    // Automatically updated
    public const string DOB_text_Path = "Main_Canvas/CreateNewProfile_Panel/Body/Middle/ProfileCard_image/DOB_text";
    public const string Label_text_Path = "Main_Canvas/ForgotPass_Panel/OTP_image/OTP_popup/Label_text";
    public const string Information_text_Path = "Main_Canvas/ForgotPass_Panel/OTP_image/OTP_popup/Information_text";
    public const string PlayerName_text_Path = "Main_Canvas/MainMenu_Panel/Body/Middle/HomeScreen/Profile_image/XPScore_Text/UserInfo/NameandFlag/PlayerName_text";
    public const string HomeProfile_XPScore_Text_Path = "Main_Canvas/MainMenu_Panel/Body/Middle/HomeScreen/Profile_image/HomeProfile_XPScore_Text";
    public const string HomeProfile_Coins_text_Path = "Main_Canvas/MainMenu_Panel/Body/Middle/HomeScreen/Profile_image/HomeProfile_Coins_text";
    public const string HomeProfile_Diamonds_text_Path = "Main_Canvas/MainMenu_Panel/Body/Middle/HomeScreen/Profile_image/HomeProfile_Diamonds_text";
    public const string MM_UserName4_text_Path = "Main_Canvas/MatchMaking_Panel/Body/Middle/MatchMaking_image/MM_User4_image/MM_UserName4_text";
    public const string MM_UserName3_text_Path = "Main_Canvas/MatchMaking_Panel/Body/Middle/MatchMaking_image/MM_User3_image/MM_UserName3_text";
    public const string MM_UserName_text_Me_Path = "Main_Canvas/MatchMaking_Panel/Body/Middle/MatchMaking_image/MM_MyUser_Image/MM_UserName_text_Me";
    public const string MM_UserName_text_2_Path = "Main_Canvas/MatchMaking_Panel/Body/Middle/MatchMaking_image/MM_User2_image/MM_UserName_text_2";
    public const string MatchmakingMid_text_Path = "Main_Canvas/MatchMaking_Panel/Body/Middle/MatchMaking_image/MatchmakingMid_text";
    public const string SR_RoomId_text_Path = "Main_Canvas/ShareRoom_Panel/Body/RoomCodeInfo_image/Image/SR_RoomId_text";
    public const string Text_Path = "Main_Canvas/MyProfile_Panel/Body/Middle/Profile_image/Category_screens/MyItems_image/Items/VIPSubsStatus_image/Text";
    public const string HomeProfile_RedDiamonds_text_Path = "Main_Canvas/MainMenu_Panel/Body/Middle/HomeScreen/Profile_image/HomeProfile_RedDiamonds_text";
    public const string HomeProfile_YellowDiamonds_text_Path = "Main_Canvas/MainMenu_Panel/Body/Middle/HomeScreen/Profile_image/HomeProfile_YellowDiamonds_text";
    public const string HomeProfile_BlueDiamonds_text_Path = "Main_Canvas/MainMenu_Panel/Body/Middle/HomeScreen/Profile_image/HomeProfile_BlueDiamonds_text";
    public const string SubscribedText_Path = "Main_Canvas/MyProfile_Panel/Body/Middle/Profile_image/Category_screens/MyItems_image/Items/VIPSubsStatus_image/SubscribedText";
    public const string BellNotificationCount_text_Path = "Main_Canvas/MainMenu_Panel/Body/Middle/HomeScreen/ButtonsAreaTopRight/Notifications_button/CountBGImage/BellNotificationCount_text";

    #endregion TEXT_PATHS
    #region TEXT_IDS
    // Automatically updated
    public const string DOB_text_ID = "24248";
    public const string Label_text_ID = "103052";
    public const string Information_text_ID = "102550";
    public const string PlayerName_text_ID = "730360";
    public const string HomeProfile_XPScore_Text_ID = "299834";
    public const string HomeProfile_Coins_text_ID = "303290";
    public const string HomeProfile_Diamonds_text_ID = "303702";
    public const string MM_UserName4_text_ID = "651324";
    public const string MM_UserName3_text_ID = "653448";
    public const string MM_UserName_text_Me_ID = "653236";
    public const string MM_UserName_text_2_ID = "659860";
    public const string MatchmakingMid_text_ID = "657802";
    public const string SR_RoomId_text_ID = "95612";
    public const string Text_ID = "1045390";
    public const string HomeProfile_RedDiamonds_text_ID = "241438";
    public const string HomeProfile_YellowDiamonds_text_ID = "-18450";
    public const string HomeProfile_BlueDiamonds_text_ID = "-19668";
    public const string SubscribedText_ID = "49168";
    public const string BellNotificationCount_text_ID = "-355406";

    #endregion TEXT_IDS
    #endregion TEXT

    #region TOGGLE
    #region TOGGLE_PATHS
    #endregion TOGGLE_PATHS
    #region TOGGLE_IDS
    #endregion TOGGLE_IDS
    #endregion TOGGLE

    #region INPUTFIELD
    #region INPUTFIELD_PATHS
    // Automatically updated
    public const string Email_if_Path = "Main_Canvas/Login_Panel/Body/Middle/LoginArea/InputFields/Email_if";
    public const string Password_if_Path = "Main_Canvas/Login_Panel/Body/Middle/LoginArea/InputFields/Password_if";
    public const string CNP_Name_if_Path = "Main_Canvas/CreateNewProfile_Panel/Body/Middle/ProfileCard_image/CNP_Name_if";
    public const string Register_Username_if_Path = "Main_Canvas/RegisterWithEmail_Panel/Body/Middle/Register_Username_if";
    public const string Register_Email_if_Path = "Main_Canvas/RegisterWithEmail_Panel/Body/Middle/Register_Email_if";
    public const string Register_Pass_if_Path = "Main_Canvas/RegisterWithEmail_Panel/Body/Middle/Register_Pass_if";
    public const string Register_Confirm_if_Path = "Main_Canvas/RegisterWithEmail_Panel/Body/Middle/Register_Confirm_if";
    public const string ForgotPass_Email_if_Path = "Main_Canvas/ForgotPass_Panel/Body/Middle/ForgotPass_Email_if";
    public const string OTP_if_Path = "Main_Canvas/ForgotPass_Panel/OTP_image/OTP_popup/OTP_IFs/OTP_if";
    public const string OTP_if_1_Path = "Main_Canvas/ForgotPass_Panel/OTP_image/OTP_popup/OTP_IFs/OTP_if_1";
    public const string OTP_if_2_Path = "Main_Canvas/ForgotPass_Panel/OTP_image/OTP_popup/OTP_IFs/OTP_if_2";
    public const string OTP_if_3_Path = "Main_Canvas/ForgotPass_Panel/OTP_image/OTP_popup/OTP_IFs/OTP_if_3";
    public const string OTP_if_4_Path = "Main_Canvas/ForgotPass_Panel/OTP_image/OTP_popup/OTP_IFs/OTP_if_4";
    public const string OTP_if_5_Path = "Main_Canvas/ForgotPass_Panel/OTP_image/OTP_popup/OTP_IFs/OTP_if_5";
    public const string MyProfile_Username_if_Path = "Main_Canvas/MyProfile_Panel/Body/Middle/Profile_image/Category_screens/Personal_image/MyProfile_Username_if";
    public const string MyProfile_PNumber_if_Path = "Main_Canvas/MyProfile_Panel/Body/Middle/Profile_image/Category_screens/Personal_image/MyProfile_PNumber_if";
    public const string MyProfile_Email_if_Path = "Main_Canvas/MyProfile_Panel/Body/Middle/Profile_image/Category_screens/Personal_image/MyProfile_Email_if";
    public const string RestorePass_newPass_if_Path = "Main_Canvas/RestorePass_Panel/Body/Middle/RestorePass_newPass_if";
    public const string RestorePass_confirmNewPass_if_Path = "Main_Canvas/RestorePass_Panel/Body/Middle/RestorePass_confirmNewPass_if";
    public const string JoinRoomCode_if_Path = "Main_Canvas/JoinRoom_Panel/Body/Middle/Join_image/JoinRoomCode_if";
    public const string SearchUsers_InputField_Path = "Main_Canvas/MainMenu_Panel/Body/Middle/FriendsScreen/Friends_image/Category_screens/AddFriendsScreen/SearchUsers_InputField";
    public const string OldPassword_if_Path = "Main_Canvas/ChangePassword_Panel/Body/Middle/OldPassword_if";
    public const string NewPassword_if_Path = "Main_Canvas/ChangePassword_Panel/Body/Middle/NewPassword_if";
    public const string ConfirmNewPass_if_Path = "Main_Canvas/ChangePassword_Panel/Body/Middle/ConfirmNewPass_if";
    public const string MyProfile_CountryCode_if_Path = "Main_Canvas/MyProfile_Panel/Body/Middle/Profile_image/Category_screens/Personal_image/MyProfile_PCountryCode_if";

    #endregion INPUTFIELD_PATHS
    #region INPUTFIELD_IDS
    // Automatically updated
    public const string Email_if_ID = "38858";
    public const string Password_if_ID = "32692";
    public const string CNP_Name_if_ID = "38510";
    public const string Register_Username_if_ID = "38500";
    public const string Register_Email_if_ID = "31242";
    public const string Register_Pass_if_ID = "26892";
    public const string Register_Confirm_if_ID = "36910";
    public const string ForgotPass_Email_if_ID = "102722";
    public const string OTP_if_ID = "102814";
    public const string OTP_if_1_ID = "102168";
    public const string OTP_if_2_ID = "102328";
    public const string OTP_if_3_ID = "102500";
    public const string OTP_if_4_ID = "102902";
    public const string OTP_if_5_ID = "102786";
    public const string MyProfile_Username_if_ID = "414918";
    public const string MyProfile_PNumber_if_ID = "406660";
    public const string MyProfile_Email_if_ID = "406946";
    public const string RestorePass_newPass_if_ID = "3391808";
    public const string RestorePass_confirmNewPass_if_ID = "3390522";
    public const string JoinRoomCode_if_ID = "282366";
    public const string SearchUsers_InputField_ID = "42596";
    public const string OldPassword_if_ID = "1056906";
    public const string NewPassword_if_ID = "1057492";
    public const string ConfirmNewPass_if_ID = "1057042";
    public const string MyProfile_CountryCode_if_ID = "1057042";

    #endregion INPUTFIELD_IDS
    #endregion INPUTFIELD

    #region SLIDER
    #region SLIDER_PATHS
    // Automatically updated
    public const string Slider_Path = "Main_Canvas/MainMenu_Panel/Body/Middle/SettingScreen/Settings_image/RightButtons/SoundEffects_text/Slider";
    public const string Bg_Slider_Path = "Main_Canvas/MainMenu_Panel/Body/Middle/SettingScreen/Settings_image/RightButtons/BGSound_text/Bg_Slider";

    #endregion SLIDER_PATHS
    #region SLIDER_IDS
    // Automatically updated
    public const string Slider_ID = "1195762";
    public const string Bg_Slider_ID = "88828";

    #endregion SLIDER_IDS
    #endregion SLIDER

    #region DROPDOWN
    #region DROPDOWN_PATHS
    // Automatically updated
    public const string Day_dropDown_Path = "Main_Canvas/CreateNewProfile_Panel/Body/Middle/ProfileCard_image/DDMMYYYY/Day_dropDown";
    public const string Month_dropDown_Path = "Main_Canvas/CreateNewProfile_Panel/Body/Middle/ProfileCard_image/DDMMYYYY/Month_dropDown";
    public const string Year_dropDown_Path = "Main_Canvas/CreateNewProfile_Panel/Body/Middle/ProfileCard_image/DDMMYYYY/Year_dropDown";
    public const string SelectCountry_dropDown_Path = "Main_Canvas/CreateNewProfile_Panel/Body/Middle/ProfileCard_image/SelectCountry_dropDown";
    public const string MyProfile_Country_dropDown_Path = "Main_Canvas/MyProfile_Panel/Body/Middle/Profile_image/Category_screens/Personal_image/MyProfile_Country_dropDown";

    #endregion DROPDOWN_PATHS
    #region DROPDOWN_IDS
    // Automatically updated
    public const string Day_dropDown_ID = "2626680";
    public const string Month_dropDown_ID = "2623788";
    public const string Year_dropDown_ID = "2614302";
    public const string SelectCountry_dropDown_ID = "2617712";
    public const string MyProfile_Country_dropDown_ID = "398456";

    #endregion DROPDOWN_IDS
    #endregion DROPDOWN

    #region SCROLLVIEW
    #region SCROLLVIEW_PATHS
    // Automatically updated
    public const string MyFriends_scrollView_Path = "Main_Canvas/MainMenu_Panel/Body/Middle/FriendsScreen/Friends_image/Category_screens/MyFriends_scrollView";
    public const string FriendRequests_scrollView_Path = "Main_Canvas/MainMenu_Panel/Body/Middle/FriendsScreen/Friends_image/Category_screens/FriendRequests_scrollView";
    public const string Overall_scrollView_Path = "Main_Canvas/MainMenu_Panel/Body/Middle/LeaderboardScreen/LeaderBoard/Overall_button/Overall_scrollView";
    public const string AddFriends_scrollView_Path = "Main_Canvas/MainMenu_Panel/Body/Middle/FriendsScreen/Friends_image/Category_screens/AddFriendsScreen/AddFriends_scrollView";
    public const string Daily_scrollView_Path = "Main_Canvas/MainMenu_Panel/Body/Middle/LeaderboardScreen/LeaderBoard/Daily/Daily_scrollView";
    public const string Weekly_scrollView_Path = "Main_Canvas/MainMenu_Panel/Body/Middle/LeaderboardScreen/LeaderBoard/Weekly/Weekly_scrollView";
    public const string Monthly_scrollView_Path = "Main_Canvas/MainMenu_Panel/Body/Middle/LeaderboardScreen/LeaderBoard/Monthly/Monthly_scrollView";
    public const string Yearly_scrollView_Path = "Main_Canvas/MainMenu_Panel/Body/Middle/LeaderboardScreen/LeaderBoard/Yearly/Yearly_scrollView";

    #endregion SCROLLVIEW_PATHS
    #region SCROLLVIEW_IDS
    // Automatically updated
    public const string MyFriends_scrollView_ID = "34656";
    public const string FriendRequests_scrollView_ID = "40626";
    public const string Overall_scrollView_ID = "255240";
    public const string AddFriends_scrollView_ID = "379134";
    public const string Daily_scrollView_ID = "569460";
    public const string Weekly_scrollView_ID = "564634";
    public const string Monthly_scrollView_ID = "567238";
    public const string Yearly_scrollView_ID = "563706";

    #endregion SCROLLVIEW_IDS
    #endregion SCROLLVIEW

    #region IMAGE
    #region IMAGE_PATHS
    // Automatically updated
    public const string Panel_Path = "BackGround_Canvas/Panel";
    public const string ImagesGallery_popup_Path = "Main_Canvas/CreateNewProfile_Panel/ImagesGallery_popup";
    public const string ProfileDP_image_Path = "Main_Canvas/CreateNewProfile_Panel/Body/Middle/ProfileCard_image/ProfileDP_image";
    public const string TancCPopup_image_Path = "Main_Canvas/CreateNewProfile_Panel/TancCPopup_image";
    public const string Right_Path = "Main_Canvas/ForgotPass_Panel/Body/Right";
    public const string OTP_image_Path = "Main_Canvas/ForgotPass_Panel/OTP_image";
    public const string DP_image_Path = "Main_Canvas/MainMenu_Panel/Body/Middle/HomeScreen/Profile_image/DP_image";
    public const string ProfileButton_button_Path = "Main_Canvas/MainMenu_Panel/Body/Middle/HomeScreen/Profile_image/ProfileButton_button";
    public const string ProfileImage_Path = "Main_Canvas/MyProfile_Panel/Body/Middle/Profile_image/Category_screens/Personal_image/ProfileImage";
    public const string LogOutPopup_Path = "Main_Canvas/MainMenu_Panel/LogOutPopup";
    public const string MainMenuProfileDP_Path = "Main_Canvas/MainMenu_Panel/Body/Middle/HomeScreen/Profile_image/ProfileDP_image/Mask/MainMenuProfileDP";
    public const string Exit_Popup_Path = "Main_Canvas/MainMenu_Panel/Exit_Popup";
    public const string PopupBG_Path = "Main_Canvas/RestorePass_Panel/PopupBG";
    public const string CNPProfileDp_Image_Path = "Main_Canvas/CreateNewProfile_Panel/Body/Middle/ProfileDP_image/Mask/CNPProfileDp_Image";
    public const string TimeOut_popup_Path = "Main_Canvas/MatchMaking_Panel/TimeOut_popup";
    public const string UpdatedInfo_image_Path = "Main_Canvas/MyProfile_Panel/UpdatedInfo_image";
    public const string MyProfileDp_Image_Path = "Main_Canvas/MyProfile_Panel/Body/Middle/Profile_image/Category_screens/Personal_image/ProfileDP_image/Mask/MyProfileDp_Image";
    public const string RestoreSuccessfullPopup_Path = "Main_Canvas/RestorePass_Panel/RestoreSuccessfullPopup";
    public const string EmailVerified_image_Path = "Main_Canvas/MyProfile_Panel/Body/Middle/Profile_image/Category_screens/Personal_image/MyProfile_Email_if/EmailVerified_image";
    public const string PNumberVerified_image_Path = "Main_Canvas/MyProfile_Panel/Body/Middle/Profile_image/Category_screens/Personal_image/MyProfile_PNumber_if/PNumberVerified_image";
    public const string MM_Dp_image_4_Path = "Main_Canvas/MatchMaking_Panel/Body/Middle/MatchMaking_image/MM_User4_image/ProfileDP_image/Mask/MM_Dp_image_4";
    public const string MM_Dp_image_3_Path = "Main_Canvas/MatchMaking_Panel/Body/Middle/MatchMaking_image/MM_User3_image/ProfileDP_image/Mask/MM_Dp_image_3";
    public const string MM_Dp_image_me_Path = "Main_Canvas/MatchMaking_Panel/Body/Middle/MatchMaking_image/MM_MyUser_Image/ProfileDP_image/Mask/MM_Dp_image_me";
    public const string MM_Dp_image_2_Path = "Main_Canvas/MatchMaking_Panel/Body/Middle/MatchMaking_image/MM_User2_image/ProfileDP_image/Mask/MM_Dp_image_2";
    public const string AddFriendsScreen_Path = "Main_Canvas/MainMenu_Panel/Body/Middle/FriendsScreen/Friends_image/Category_screens/AddFriendsScreen";
    public const string InviteFriends_screen_Path = "Main_Canvas/MainMenu_Panel/Body/Middle/FriendsScreen/Friends_image/Category_screens/InviteFriends_screen";
    public const string NoFriendRequests_screen_Path = "Main_Canvas/MainMenu_Panel/Body/Middle/FriendsScreen/Friends_image/Category_screens/NoFriendRequests_screen";
    public const string NoUsersFound_screen_Path = "Main_Canvas/MainMenu_Panel/Body/Middle/FriendsScreen/Friends_image/Category_screens/NoUsersFound_screen";
    public const string NoFriendsYet_screen_Path = "Main_Canvas/MainMenu_Panel/Body/Middle/FriendsScreen/Friends_image/Category_screens/NoFriendsYet_screen";
    public const string VIPSubsStatus_image_Path = "Main_Canvas/MyProfile_Panel/Body/Middle/Profile_image/Category_screens/MyItems_image/Items/VIPSubsStatus_image";
    public const string OTP_Holder_Path = "Main_Canvas/MyProfile_Panel/OTP_Holder";

    #endregion IMAGE_PATHS
    #region IMAGE_IDS
    // Automatically updated
    public const string Panel_ID = "28502";
    public const string ImagesGallery_popup_ID = "24526";
    public const string ProfileDP_image_ID = "27398";
    public const string TancCPopup_image_ID = "639158";
    public const string Right_ID = "99496";
    public const string OTP_image_ID = "102592";
    public const string DP_image_ID = "66194";
    public const string ProfileButton_button_ID = "407820";
    public const string ProfileImage_ID = "399834";
    public const string LogOutPopup_ID = "904240";
    public const string MainMenuProfileDP_ID = "-16704";
    public const string Exit_Popup_ID = "-44870";
    public const string PopupBG_ID = "3461520";
    public const string CNPProfileDp_Image_ID = "390992";
    public const string TimeOut_popup_ID = "536566";
    public const string UpdatedInfo_image_ID = "459368";
    public const string MyProfileDp_Image_ID = "-51542";
    public const string RestoreSuccessfullPopup_ID = "729558";
    public const string EmailVerified_image_ID = "121198";
    public const string PNumberVerified_image_ID = "123912";
    public const string MM_Dp_image_4_ID = "649644";
    public const string MM_Dp_image_3_ID = "650646";
    public const string MM_Dp_image_me_ID = "650390";
    public const string MM_Dp_image_2_ID = "653900";
    public const string AddFriendsScreen_ID = "39066";
    public const string InviteFriends_screen_ID = "37726";
    public const string NoFriendRequests_screen_ID = "-9742";
    public const string NoUsersFound_screen_ID = "-9700";
    public const string NoFriendsYet_screen_ID = "-9658";
    public const string VIPSubsStatus_image_ID = "1054736";
    public const string OTP_Holder_ID = "-89062";

    #endregion IMAGE_IDS
    #endregion IMAGE

    #region RAWIMAGE
    #region RAWIMAGE_PATHS
    #endregion RAWIMAGE_PATHS
    #region RAWIMAGE_IDS
    #endregion RAWIMAGE_IDS
    #endregion RAWIMAGE

    #region MASK
    #region MASK_PATHS
    #endregion MASK_PATHS
    #region MASK_IDS
    #endregion MASK_IDS
    #endregion MASK

    #region CANVAS
    #region CANVAS_PATHS
    // Automatically updated
    public const string Main_Canvas_Path = "Main_Canvas";
    public const string BackGround_Canvas_Path = "BackGround_Canvas";

    #endregion CANVAS_PATHS
    #region CANVAS_IDS
    // Automatically updated
    public const string Main_Canvas_ID = "32274";
    public const string BackGround_Canvas_ID = "34174";

    #endregion CANVAS_IDS
    #endregion CANVAS

    #region CANVAS GROUP
    #region CANVAS GROUP_PATHS
    #endregion CANVAS GROUP_PATHS
    #region CANVAS GROUP_IDS
    #endregion CANVAS GROUP_IDS
    #endregion CANVAS GROUP

    #region UNKNOWN
    #region UNKNOWN_PATHS
    // Automatically updated
    public const string OTP_IFs_Path = "Main_Canvas/ForgotPass_Panel/OTP_image/OTP_popup/OTP_IFs";
    public const string SettingScreen_Path = "Main_Canvas/MainMenu_Panel/Body/Middle/SettingScreen";
    public const string HomeScreen_Path = "Main_Canvas/MainMenu_Panel/Body/Middle/HomeScreen";
    public const string Overall_Path = "Main_Canvas/MainMenu_Panel/Body/Middle/LeaderboardScreen/LeaderBoard/Overall";
    public const string Daily_Path = "Main_Canvas/MainMenu_Panel/Body/Middle/LeaderboardScreen/LeaderBoard/Daily";
    public const string Weekly_Path = "Main_Canvas/MainMenu_Panel/Body/Middle/LeaderboardScreen/LeaderBoard/Weekly";
    public const string Monthly_Path = "Main_Canvas/MainMenu_Panel/Body/Middle/LeaderboardScreen/LeaderBoard/Monthly";
    public const string Yearly_Path = "Main_Canvas/MainMenu_Panel/Body/Middle/LeaderboardScreen/LeaderBoard/Yearly";
    public const string ShareRoomContent_Path = "Main_Canvas/ShareRoom_Panel/Body/Middle/ShareRoom_image/ShareRoom_scrollView/Viewport/ShareRoomContent";
    public const string FriendsScreen_Path = "Main_Canvas/MainMenu_Panel/Body/Middle/FriendsScreen";
    public const string LeaderboardScreen_Path = "Main_Canvas/MainMenu_Panel/Body/Middle/LeaderboardScreen";
    public const string NotificationsContent_Path = "Main_Canvas/Notifications_Panel/Body/Middle/Scroll View/Viewport/NotificationsContent";

    #endregion UNKNOWN_PATHS
    #region UNKNOWN_IDS
    // Automatically updated
    public const string OTP_IFs_ID = "102478";
    public const string SettingScreen_ID = "344334";
    public const string HomeScreen_ID = "121946";
    public const string Overall_ID = "37468";
    public const string Daily_ID = "39542";
    public const string Weekly_ID = "32686";
    public const string Monthly_ID = "36682";
    public const string Yearly_ID = "42086";
    public const string ShareRoomContent_ID = "471980";
    public const string FriendsScreen_ID = "424220";
    public const string LeaderboardScreen_ID = "614040";
    public const string NotificationsContent_ID = "56768";

    #endregion UNKNOWN_IDS
    #endregion UNKNOWN

    #region UI_PATHS
    #endregion UI_PATHS

    #region UI_IDS
    #endregion UI_IDS
}
