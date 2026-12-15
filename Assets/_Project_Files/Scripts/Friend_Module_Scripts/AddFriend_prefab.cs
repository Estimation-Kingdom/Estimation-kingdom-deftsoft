using apiResponses;
using Facebook.Unity;
using System.Collections.Generic;
/*using UnityEditor.PackageManager.Requests;
*/
using UnityEngine;
using UnityEngine.UI;

public class AddFriend_prefab : MonoBehaviour, IFriend
{
	#region -------- Variables ----------

	[Header("Texts")]
	[SerializeField] private Text username; // userName
	[SerializeField] private Text xp; // level
	[SerializeField] private Text numberofwins; // numberofwins
	[SerializeField] private Text coins; // coins
	[SerializeField] private Text redDiamond; // diamonds
	[SerializeField] private Text blueDiamond; // diamonds
	[SerializeField] private Text yellowDiamond; // diamonds
	[Header("Images")]
	[SerializeField] private Image userProfileImage;
	[Header("Buttons")]
	[SerializeField] private Button AddFriend_button;
	[SerializeField] private Button UnSend_button;
	[SerializeField] private Button UnFriend_button;
	[Header("Badges")]
	[SerializeField] private Transform badgeParentHolder;

	public string userID;

	public bool isFriend;
	public bool isRequestSent;
	public bool isRequestReceived;

	#region -------- FriendTypePrefab ------------

	public enum FriendTypePrefab
	{
		addFriend,
		unFriend,
		acceptRejectFriend,
		shareRoomIDFriend
	}
	#endregion -------- FriendTypePrefab ------------	
	#endregion -------- Variables ----------

	private void Start()
	{
		SetButtonListeners();
	}

	public void SetUserData(string _username, string _name, string _userid, string _xp, string _image, string avatar, string _numberofwins, string _coins, string redDiamonds, string yellowDiamonds, string blueDiamonds)
	{
		//userid
		this.userID = _userid;
		//userdata
		username.text = _username;
		xp.text = _xp;
		numberofwins.text = _numberofwins;
		coins.text = _coins;
		redDiamond.text = redDiamonds;
		blueDiamond.text = blueDiamonds;
		yellowDiamond.text = yellowDiamonds;
		//userimage
		if (_image == null)
		{
			userProfileImage.sprite = HelperUtil.GameLibrary.GetSprite(avatar);
		}
		else
		{
			userProfileImage.SetSprite(SessionManager.Instance.apiConfig.protocol + SessionManager.Instance.apiConfig.baseURL + "/" + _image);
		}

	}

	public void SetUserData(string _username, string _name, string _userid, string _image, string avatar, string _numberofwins)
	{
		Debug.Log("AddFriend_prefab SetUserData Method Called ::: ");
	}

	public void SetFriendData(string _username, string _name, string _userid, string _xp, string _image, string avatar, string _numberofwins, string _coins, string redDiamonds, string yellowDiamonds, string blueDiamonds, bool _isFriend, bool _isRequestSent, bool _isRequestReceived, int badgeCount)
	{
		Debug.Log("FriendRequest_prefab SetFriendData Method Called ::: ");

		//userid
		this.userID = _userid;
		//userdata
		username.text = _username;
		xp.text = "(XP Score: " + _xp + ")";
		numberofwins.text = _numberofwins;
		coins.text = _coins;
		redDiamond.text = redDiamonds;
		yellowDiamond.text = yellowDiamonds;
		blueDiamond.text = blueDiamonds;
		//userimage
		if (_image == null)
		{
			userProfileImage.sprite = HelperUtil.GameLibrary.GetSprite(avatar);
		}
		else
		{
			userProfileImage.SetSprite(SessionManager.Instance.apiConfig.protocol + SessionManager.Instance.apiConfig.baseURL + "/" + _image);
		}

		isFriend = _isFriend;
		isRequestSent = _isRequestSent;
		isRequestReceived = _isRequestReceived;

		for (int i = 0; i < badgeParentHolder.childCount; i++)
		{
			badgeParentHolder.GetChild(i).gameObject.SetActive(false);
		}

		for (int i = -1; i < badgeCount; i++)
		{
			badgeParentHolder.GetChild(i + 1).gameObject.SetActive(true);
		}

		if (isRequestSent)
		{
			AddFriend_button.gameObject.SetActive(false);
			UnSend_button.gameObject.SetActive(true);
			UnFriend_button.gameObject.SetActive(false);
		}
		else
		{
			AddFriend_button.gameObject.SetActive(true);
			UnSend_button.gameObject.SetActive(false);
			UnFriend_button.gameObject.SetActive(false);

		}
		if (isFriend)
		{
			AddFriend_button.gameObject.SetActive(false);
			UnSend_button.gameObject.SetActive(false);
			UnFriend_button.gameObject.SetActive(true);
		}

	}

	public void Destroy()
	{
		Destroy(this.gameObject);
	}

	#region --------- AddFriend_SetupButtonListeners ---------

	private void SetButtonListeners()
	{
		AddFriend_button.onClick.AddListener(() =>
		{
			Debug.Log("AddFriend_Button_Listener Method Added:::");

			AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick);

			SessionManager.Instance.AddFriend(userID, onSuccess: (response, responseCode) =>
			{
				UnityEngine.Debug.Log("AddFriend Request Process is successfull !" + response);
				AddFriend getUsersDataResponse = JsonUtility.FromJson<AddFriend>(response);
				UnSend_button.gameObject.SetActive(true);
				AddFriend_button.gameObject.SetActive(false);
				//HelperUtil.ShowMessage(getUsersDataResponse.message + ".");
				HelperUtil.ShowMessage(getUsersDataResponse.message, primaryButtonOnClickListener: () =>
					{
						UIManager.Instance.GetImage(UI_Library.Image, UI_Library.NoUsersFound_screen_Path).gameObject.SetActive(false);
						UIManager.Instance.GetImage(UI_Library.Image, UI_Library.NoFriendsYet_screen_Path).gameObject.SetActive(false);
						UIManager.Instance.GetImage(UI_Library.Image, UI_Library.NoFriendRequests_screen_Path).gameObject.SetActive(false);

						// AddFriends scrollView 
						var scrollView = UIManager.Instance.GetAllUICategories().Find(UIReference => UIReference.name == "ScrollView").references.Find((uireference) => uireference.name == "AddFriends_scrollView");

						var addfriendsscrollview = scrollView.uiElement.transform.parent;

						ContentSizeFitter contentSizeFitter = scrollView.uiElement.GetComponentInChildren<ContentSizeFitter>();

						string _searchPlayerText = UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.SearchUsers_InputField_Path).text;

						if(ButtonWithPanelsManager.instance.isOnAddFriendsPanel)
						{
                            UI_Handler.Instance.OnAddFriendsMenuButtonClick(_searchPlayerText, 150, (int)FriendTypePrefab.addFriend, contentSizeFitter.transform, "AddFriendsScreen");
                        }
						

					}, hideSecondaryButton: true);

			},
			onError: (errorResponse, errorCode) =>
			{
				UnityEngine.Debug.Log("Error: " + errorResponse);
				AddFriend getUsersDataResponse = JsonUtility.FromJson<AddFriend>(errorResponse);
				//HelperUtil.ShowMessage(getUsersDataResponse.message + ".");
				HelperUtil.ShowMessage(getUsersDataResponse.message, primaryButtonOnClickListener: () =>
				{
					UIManager.Instance.GetImage(UI_Library.Image, UI_Library.NoUsersFound_screen_Path).gameObject.SetActive(false);
					UIManager.Instance.GetImage(UI_Library.Image, UI_Library.NoFriendsYet_screen_Path).gameObject.SetActive(false);
					UIManager.Instance.GetImage(UI_Library.Image, UI_Library.NoFriendRequests_screen_Path).gameObject.SetActive(false);

					// AddFriends scrollView 
					var scrollView = UIManager.Instance.GetAllUICategories().Find(UIReference => UIReference.name == "ScrollView").references.Find((uireference) => uireference.name == "AddFriends_scrollView");

					var addfriendsscrollview = scrollView.uiElement.transform.parent;

					ContentSizeFitter contentSizeFitter = scrollView.uiElement.GetComponentInChildren<ContentSizeFitter>();

					string _searchPlayerText = UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.SearchUsers_InputField_Path).text;

                    if (ButtonWithPanelsManager.instance.isOnAddFriendsPanel)
                    {
                        UI_Handler.Instance.OnAddFriendsMenuButtonClick(_searchPlayerText, 150, (int)FriendTypePrefab.addFriend, contentSizeFitter.transform, "AddFriendsScreen");
                    }

                }, hideSecondaryButton: true);
			});

		});
		// OnUnSendFriendButtonClick :::
		UnSend_button.onClick.AddListener(() =>
		{
			Debug.Log("UnSend_button_Listener Method Added:::");

			AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick);

			SessionManager.Instance.UnSendFriendRequest(userID, onSuccess: (response, responseCode) =>
			{
				UnityEngine.Debug.Log("UnSendFriend Request Process is successfull !" + response);
				UnSendFriend getUnSendFriendResponse = JsonUtility.FromJson<UnSendFriend>(response);
				AddFriend_button.gameObject.SetActive(true);
				UnSend_button.gameObject.SetActive(false);
				HelperUtil.ShowMessage(getUnSendFriendResponse.message, primaryButtonOnClickListener: () =>
				{
					UIManager.Instance.GetImage(UI_Library.Image, UI_Library.NoUsersFound_screen_Path).gameObject.SetActive(false);
					UIManager.Instance.GetImage(UI_Library.Image, UI_Library.NoFriendsYet_screen_Path).gameObject.SetActive(false);
					UIManager.Instance.GetImage(UI_Library.Image, UI_Library.NoFriendRequests_screen_Path).gameObject.SetActive(false);

					// AddFriends scrollView 
					var scrollView = UIManager.Instance.GetAllUICategories().Find(UIReference => UIReference.name == "ScrollView").references.Find((uireference) => uireference.name == "AddFriends_scrollView");

					var addfriendsscrollview = scrollView.uiElement.transform.parent;

					ContentSizeFitter contentSizeFitter = scrollView.uiElement.GetComponentInChildren<ContentSizeFitter>();

					string _searchPlayerText = UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.SearchUsers_InputField_Path).text;

                    if (ButtonWithPanelsManager.instance.isOnAddFriendsPanel)
                    {
                        UI_Handler.Instance.OnAddFriendsMenuButtonClick(_searchPlayerText, 150, (int)FriendTypePrefab.addFriend, contentSizeFitter.transform, "AddFriendsScreen");
                    }

                }, hideSecondaryButton: true);

			},
			onError: (errorResponse, errorCode) =>
			{
				UnityEngine.Debug.Log("Error: " + errorResponse);
				UnSendFriend getUnSendFriendResponse = JsonUtility.FromJson<UnSendFriend>(errorResponse);
				//HelperUtil.ShowMessage(getUnSendFriendResponse.message + ".");
				HelperUtil.ShowMessage(getUnSendFriendResponse.message, primaryButtonOnClickListener: () =>
				{
					UIManager.Instance.GetImage(UI_Library.Image, UI_Library.NoUsersFound_screen_Path).gameObject.SetActive(false);
					UIManager.Instance.GetImage(UI_Library.Image, UI_Library.NoFriendsYet_screen_Path).gameObject.SetActive(false);
					UIManager.Instance.GetImage(UI_Library.Image, UI_Library.NoFriendRequests_screen_Path).gameObject.SetActive(false);

					// AddFriends scrollView 
					var scrollView = UIManager.Instance.GetAllUICategories().Find(UIReference => UIReference.name == "ScrollView").references.Find((uireference) => uireference.name == "AddFriends_scrollView");

					var addfriendsscrollview = scrollView.uiElement.transform.parent;

					ContentSizeFitter contentSizeFitter = scrollView.uiElement.GetComponentInChildren<ContentSizeFitter>();

					string _searchPlayerText = UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.SearchUsers_InputField_Path).text;

                    if (ButtonWithPanelsManager.instance.isOnAddFriendsPanel)
                    {
                        UI_Handler.Instance.OnAddFriendsMenuButtonClick(_searchPlayerText, 150, (int)FriendTypePrefab.addFriend, contentSizeFitter.transform, "AddFriendsScreen");
                    }

                }, hideSecondaryButton: true);
			});

		});
		// OnUnFriendFriendButtonClick :::
		UnFriend_button.onClick.AddListener(() =>
		{
			Debug.Log("UnFriend_button_Listener Method Added:::");

			AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick);

			SessionManager.Instance.UnFriend(userID, onSuccess: (response, responseCode) =>
			{
				UnityEngine.Debug.Log("UnFriend Request Process is successfull !" + response);
				UnFriend getUsersDataResponse = JsonUtility.FromJson<UnFriend>(response);
				HelperUtil.ShowMessage(getUsersDataResponse.message, primaryButtonOnClickListener: () =>
				{
					UIManager.Instance.GetImage(UI_Library.Image, UI_Library.NoUsersFound_screen_Path).gameObject.SetActive(false);
					UIManager.Instance.GetImage(UI_Library.Image, UI_Library.NoFriendsYet_screen_Path).gameObject.SetActive(false);
					UIManager.Instance.GetImage(UI_Library.Image, UI_Library.NoFriendRequests_screen_Path).gameObject.SetActive(false);

					// AddFriends scrollView 
					var scrollView = UIManager.Instance.GetAllUICategories().Find(UIReference => UIReference.name == "ScrollView").references.Find((uireference) => uireference.name == "AddFriends_scrollView");

					var addfriendsscrollview = scrollView.uiElement.transform.parent;

					ContentSizeFitter contentSizeFitter = scrollView.uiElement.GetComponentInChildren<ContentSizeFitter>();

					string _searchPlayerText = UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.SearchUsers_InputField_Path).text;


                    if (ButtonWithPanelsManager.instance.isOnAddFriendsPanel)
                    {
                        UI_Handler.Instance.OnAddFriendsMenuButtonClick(_searchPlayerText, 150, (int)FriendTypePrefab.addFriend, contentSizeFitter.transform, "AddFriendsScreen");
                    }

                }, hideSecondaryButton: true);
			},
			onError: (errorResponse, errorCode) =>
			{
				UnFriend getUsersDataResponse = JsonUtility.FromJson<UnFriend>(errorResponse);
				HelperUtil.ShowMessage(getUsersDataResponse.message, primaryButtonOnClickListener: () =>
				{
					UnityEngine.Debug.Log("Error: " + errorResponse);

					UIManager.Instance.GetImage(UI_Library.Image, UI_Library.NoUsersFound_screen_Path).gameObject.SetActive(false);
					UIManager.Instance.GetImage(UI_Library.Image, UI_Library.NoFriendsYet_screen_Path).gameObject.SetActive(false);
					UIManager.Instance.GetImage(UI_Library.Image, UI_Library.NoFriendRequests_screen_Path).gameObject.SetActive(false);

					// AddFriends scrollView 
					var scrollView = UIManager.Instance.GetAllUICategories().Find(UIReference => UIReference.name == "ScrollView").references.Find((uireference) => uireference.name == "AddFriends_scrollView");

					var addfriendsscrollview = scrollView.uiElement.transform.parent;

					ContentSizeFitter contentSizeFitter = scrollView.uiElement.GetComponentInChildren<ContentSizeFitter>();

					string _searchPlayerText = UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.SearchUsers_InputField_Path).text;

                    if (ButtonWithPanelsManager.instance.isOnAddFriendsPanel)
                    {
                        UI_Handler.Instance.OnAddFriendsMenuButtonClick(_searchPlayerText, 150, (int)FriendTypePrefab.addFriend, contentSizeFitter.transform, "AddFriendsScreen");
                    }

                }, hideSecondaryButton: true);
			});

		});
	}

	#region ------ UpdateMyFriendScreen ----------

	public void UpdateAddFriendsScreen()
	{
		UI_Handler.Instance.UpdateAddFriendScreen("", (int)FriendTypePrefab.addFriend);
	}
	#endregion ------ UpdateMyFriendScreen ----------

	#endregion --------- AddFriend_SetupButtonListeners ---------

}
