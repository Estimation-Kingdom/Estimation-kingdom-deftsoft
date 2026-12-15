using apiResponses;
using UnityEngine;
using UnityEngine.UI;

public class FriendsUiController : MonoBehaviour
{
    [SerializeField] private GameObject[] FriendTypePrefabs;

    [SerializeField] private Button ShareButton;
    public static FriendsUiController Instance;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }
    private void Start()
    {
        ShareButton.onClick.AddListener(OnInviteFriend);
    }

    private void OnEnable()
    {
        UIManager.Instance.IsFriendPanel = true;
    }

    private void OnDisable()
    {
        UIManager.Instance.IsFriendPanel = false;
    }

    #region ------------ AddFriends -------------

    public void ShowUsersData(GetUsersDataResponse _GetUsersDataResponse, int _friendTypePrefab, Transform _contentTransform, string toActivatePanel)
    {
        Debug.Log("ShowUsersData Method Called :::");
        Debug.Log("GetUsersResponse Response.." + _GetUsersDataResponse.data);
        //UI_Handler.Instance.ClearingAddFriendInputFieldTextBeforeLeavingOrEntering();
        EmptyUsersListContent(_contentTransform);

        // Now Showing The Leaderboard Users's Data
        if (_GetUsersDataResponse.data.Count <= 0)
        {
            // Enable / Disable _contentTransform To View
            /*			_contentTransform.gameObject.SetActive(false);
            */
            UIManager.Instance.GetImage(UI_Library.Image, UI_Library.NoUsersFound_screen_Path).gameObject.SetActive(true);
            ButtonWithPanelsManager.instance.SwitchCategory(toActivatePanel);
            Debug.Log("<color=red>aakhridin This means that the add friends panel is currently having data count as 0</color>");

            return;
        }
        else
        {
            UIManager.Instance.GetImage(UI_Library.Image, UI_Library.NoUsersFound_screen_Path).gameObject.SetActive(false);

            // Displaying Leaderboard TopThreePlayer || Displaying Leaderboard Players
            DisplayPlayers(_GetUsersDataResponse, _friendTypePrefab, _contentTransform, toActivatePanel);
            ButtonWithPanelsManager.instance.SwitchCategory(toActivatePanel);
            Debug.Log("<color=red>aakhridin This means that the add friends panel is currently having data and is being displayed now</color>");

        }
    }

    public void EmptyUsersListContent(Transform _contentTransform)
    {
        // First Empty The Leaderboard ScrollView Content Field
        foreach (var item in _contentTransform.GetComponentsInChildren<IFriend>())
        {
            item.Destroy();
        }
    }

    void DisplayPlayers(GetUsersDataResponse _GetUsersDataResponse, int _friendTypePrefab, Transform _contentTransform, string toActivatePanel)
    {
        for (int i = 0; i < _GetUsersDataResponse.data.Count; i++)
        {
            IFriend Friend_Prefab_item = Instantiate(FriendTypePrefabs[_friendTypePrefab], _contentTransform).GetComponent<IFriend>();

            // Managing _GetUsersDataResponse Content	
            string _id = _GetUsersDataResponse.data[i]._id; //userid
            string _position = (i + 1).ToString(); //position
            string _username = _GetUsersDataResponse.data[i].userName; //username
            string _name = _GetUsersDataResponse.data[i].name; //name
            string _xp = _GetUsersDataResponse.data[i].score.ToString(); //level
            string _numberofwins = _GetUsersDataResponse.data[i].wins.ToString(); //numberofwins
            string _coins = _GetUsersDataResponse.data[i].coins.ToString(); //coins
            string redDiamonds = _GetUsersDataResponse.data[i].redDiamond.ToString(); //diamonds
            string yellowDiamonds = _GetUsersDataResponse.data[i].yellowDiamond.ToString(); //diamonds
            string blueDiamonds = _GetUsersDataResponse.data[i].blueDiamond.ToString(); //diamonds

            bool _isFriend = _GetUsersDataResponse.data[i].isFriend; //_isFriend
            bool _isRequestSent = _GetUsersDataResponse.data[i].requestSent; //_isRequestSent
            bool _isRequestReceived = _GetUsersDataResponse.data[i].requestReceived; //_isRequestReceived


            string _image = _GetUsersDataResponse.data[i].image.ToString(); //userprofileimage
            string avatar = _GetUsersDataResponse.data[i].avatarId.ToString();

            int BadgeCount = _GetUsersDataResponse.data[i].badgeCount;
            string imageType = _GetUsersDataResponse.data[i].imageType.ToString();

            if (imageType == "itemImage")
            {
                avatar = string.Empty;
            }
            else if (imageType == "avatar")
            {
                _image = null;
            }

            // Setting All UserDataFields Data
            Friend_Prefab_item.SetFriendData(_username, _name, _id, _xp, _image, avatar, _numberofwins, _coins, redDiamonds, yellowDiamonds, blueDiamonds, _isFriend, _isRequestSent, _isRequestReceived, BadgeCount);
            Debug.Log("imageType was " + imageType + "in Add friends panel");
        }
        Debug.Log("<color=red>aakhridin This means that the ADD FRIENDS (All users list) data loop was called for running</color>");
        ButtonWithPanelsManager.instance.SwitchCategory(toActivatePanel);

    }
    #endregion ------------ AddFriends -------------

    #region ------------ MyFriends -------------

    public void ShowMyFriendsData(GetMyFriendsDataResponse _GetMyFriendsDataResponse, int _friendTypePrefab, Transform _contentTransform, string toActivatePanel)
    {
        Debug.Log("ShowMyFriendsData Method Called :::");
        Debug.Log("GetMyFriendsDataResponse Response.." + _GetMyFriendsDataResponse.data);
        UI_Handler.Instance.ClearingAddFriendInputFieldTextBeforeLeavingOrEntering();
        EmptyMyFriendsListContent(_contentTransform);

        // Now Showing The Leaderboard Users's Data
        if (_GetMyFriendsDataResponse.data.Count <= 0)
        {
            /*// Enable / Disable _contentTransform To View
			_contentTransform.gameObject.SetActive(false);*/

            UIManager.Instance.GetImage(UI_Library.Image, UI_Library.NoFriendsYet_screen_Path).gameObject.SetActive(true);
            ButtonWithPanelsManager.instance.SwitchCategory("MyFriends_scrollView");
            Debug.Log("<color=red>aakhridin This means that the My friends panel is currently having data count as 0</color>");
            return;
        }
        else
        {
            /*// Enable / Disable _contentTransform To View
			_contentTransform.gameObject.SetActive(true);*/

            /*			UIManager.Instance.GetImage(UI_Library.Image, UI_Library.NoUsersFound_screen_Path).gameObject.SetActive(false);
            */
            // Displaying Leaderboard TopThreePlayer || Displaying Leaderboard Players
            ButtonWithPanelsManager.instance.SwitchCategory("MyFriends_scrollView");
            ButtonWithPanelsManager.instance.AddFriendsScreen.SetActive(false);
            EmptyMyFriendsListContent(_contentTransform);
            EmptyUsersListContent(_contentTransform);
            DisplayMyFriends(_GetMyFriendsDataResponse, _friendTypePrefab, _contentTransform, toActivatePanel);
            Debug.Log("<color=red>aakhridin This means that the add friends panel is currently having data and being displayed now</color>");

        }
    }

    void EmptyMyFriendsListContent(Transform _contentTransform)
    {
        // First Empty The Leaderboard ScrollView Content Field
        foreach (var item in _contentTransform.GetComponentsInChildren<IFriend>())
        {
            item.Destroy();
        }
    }

    void DisplayMyFriends(GetMyFriendsDataResponse _GetMyFriendsDataResponse, int _friendTypePrefab, Transform _contentTransform, string toActivatePanel)
    {
        for (int i = 0; i < _GetMyFriendsDataResponse.data.Count; i++)
        {
            var Friend_Prefab_item = Instantiate(FriendTypePrefabs[_friendTypePrefab], _contentTransform).GetComponent<IFriend>();

            // Managing _GetUsersDataResponse Content	
            string _id = _GetMyFriendsDataResponse.data[i]._id; //userid
            string _position = (i + 1).ToString(); //position
            string _username = _GetMyFriendsDataResponse.data[i].userName; //username
            string _name = _GetMyFriendsDataResponse.data[i].name; //name
            string _numberofwins = _GetMyFriendsDataResponse.data[i].wins.ToString(); //numberofwins

            string _image = _GetMyFriendsDataResponse.data[i].image.ToString(); //userprofileimage
            string avatar = _GetMyFriendsDataResponse.data[i].avatarId.ToString(); //userprofileimage
            string imageType = _GetMyFriendsDataResponse.data[i].imageType.ToString();

            if (imageType == "itemImage")
            {
                avatar = string.Empty;
            }
            else if (imageType == "avatar")
            {
                _image = null;
            }

            // Setting All UserDataFields Data
            Friend_Prefab_item.SetUserData(_username, _name, _id, _image, avatar, _numberofwins);
            Debug.Log("imageType was " + imageType + "in My friends panel");
        }
        Debug.Log("<color=red>aakhridin This means that the My Friends data loop was called for running</color>");
        ButtonWithPanelsManager.instance.SwitchCategory(toActivatePanel);

    }
    #endregion ------------ MyFriends -------------

    #region ------------ FriendRequests -------------

    public void ShowFriendRequestsData(GetFriendRequestsDataResponse _GetFriendRequestsDataResponse, int _friendTypePrefab, Transform _contentTransform, string toActivatePanel)
    {
        UI_Handler.Instance.ClearingAddFriendInputFieldTextBeforeLeavingOrEntering();

        Debug.Log("ShowFriendRequestsData Method Called :::");
        Debug.Log("GetUsersResponse Response.." + _GetFriendRequestsDataResponse.data);

        EmptyFriendRequestsListContent(_contentTransform);

        // Now Showing The Leaderboard Users's Data
        if (_GetFriendRequestsDataResponse.data.Count <= 0)
        {
            /*// Enable / Disable _contentTransform To View
			_contentTransform.gameObject.SetActive(false);*/

            UIManager.Instance.GetImage(UI_Library.Image, UI_Library.NoFriendRequests_screen_Path).gameObject.SetActive(true);
            ButtonWithPanelsManager.instance.SwitchCategory("FriendRequests_scrollView");
            Debug.Log("<color=red>aakhridin This means that the Friend Request panel is currently having data count as 0</color>");

            return;
        }
        else
        {
            /*// Enable / Disable _contentTransform To View
			_contentTransform.gameObject.SetActive(true);*/

            /*			UIManager.Instance.GetImage(UI_Library.Image, UI_Library.NoUsersFound_screen_Path).gameObject.SetActive(false);
            */
            // Displaying Leaderboard TopThreePlayer || Displaying Leaderboard Players
            ButtonWithPanelsManager.instance.SwitchCategory("FriendRequests_scrollView");
            ButtonWithPanelsManager.instance.AddFriendsScreen.SetActive(false);
            EmptyFriendRequestsListContent(_contentTransform);
            EmptyUsersListContent(_contentTransform);
            DisplayPlayersFriendRequests(_GetFriendRequestsDataResponse, _friendTypePrefab, _contentTransform, toActivatePanel);
            Debug.Log("<color=red>aakhridin This means that the Friend Request panel is currently having data and is being displayed now</color>");


        }
    }

    void EmptyFriendRequestsListContent(Transform _contentTransform)
    {
        // First Empty The Leaderboard ScrollView Content Field
        foreach (var item in _contentTransform.GetComponentsInChildren<IFriend>())
        {
            item.Destroy();
        }
    }

    void DisplayPlayersFriendRequests(GetFriendRequestsDataResponse _GetFriendRequestsDataResponse, int _friendTypePrefab, Transform _contentTransform, string toActivatePanel)
    {
        EmptyUsersListContent(_contentTransform);
        for (int i = 0; i < _GetFriendRequestsDataResponse.data.Count; i++)
        {
            var FriendRequest_prefab = Instantiate(FriendTypePrefabs[_friendTypePrefab], _contentTransform);

            // Managing _GetUsersDataResponse Content	
            string _id = _GetFriendRequestsDataResponse.data[i]._id; //userid
            string _position = (i + 1).ToString(); //position
            string _username = _GetFriendRequestsDataResponse.data[i].userName; //username
            string _name = _GetFriendRequestsDataResponse.data[i].name; //username
            string _xp = _GetFriendRequestsDataResponse.data[i].score.ToString(); //level
            string _numberofwins = _GetFriendRequestsDataResponse.data[i].wins.ToString(); //numberofwins
            string _coins = _GetFriendRequestsDataResponse.data[i].coins.ToString(); //coins
            string redDiamonds = _GetFriendRequestsDataResponse.data[i].redDiamond.ToString(); //diamonds
            string yellowDiamonds = _GetFriendRequestsDataResponse.data[i].redDiamond.ToString(); //diamonds
            string blueDiamonds = _GetFriendRequestsDataResponse.data[i].redDiamond.ToString(); //diamonds

            string _image = _GetFriendRequestsDataResponse.data[i].image.ToString(); //userprofileimage
            string avatar = _GetFriendRequestsDataResponse.data[i].avatarId.ToString(); //userprofileimage
            string imageType = _GetFriendRequestsDataResponse.data[i].imageType.ToString();

            /*Image itemImage = Friend_Prefab_item.GetComponent<FriendRequest_prefab>().GetImage();

            if (imageType == "image")
            {
                itemImage.SetSprite(SessionManager.Instance.apiConfig.protocol + SessionManager.Instance.apiConfig.baseURL + "/" + GlobalVariables.playerList[i].image);
            }
            else if (imageType == "avatar")
            {
                itemImage.sprite = HelperUtil.GameLibrary.GetSprite(_GetFriendRequestsDataResponse.data[i].avatarId);
            }*/
            if (imageType == "itemImage")
            {
                avatar = string.Empty;
            }
            else if (imageType == "avatar")
            {
                _image = null;
            }


            // Setting All UserDataFields Data
            FriendRequest_prefab.GetComponent<IFriend>().SetUserData(_username, _name, _id, _xp, _image, avatar, _numberofwins, _coins, redDiamonds, yellowDiamonds, blueDiamonds);
            
            Debug.Log("imageType was " + imageType + "in friend request panel");
        }
        Debug.Log("<color=red>aakhridin This means that the friend request data loop was called for running</color>");
        ButtonWithPanelsManager.instance.SwitchCategory(toActivatePanel);

    }
    #endregion ------------ FriendRequests -------------

    #region---------Invite Friend-----------

    public void OnInviteFriend()
    {
        UI_Handler.Instance.ClearingAddFriendInputFieldTextBeforeLeavingOrEntering();
        AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick);
        string message = "I found this amazing game, you should try it out! \n Estimation Kingdom!\n  https://example.com/yourgame";
        // Use NativeShare plugin to share the string
        new NativeShare().SetText(message).Share();
    }

    #endregion

}
