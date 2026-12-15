using apiResponses;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Unfriend_prefab : MonoBehaviour, IFriend
{
	#region -------- Variables ----------

	[Header("Texts")]
	[SerializeField] private Text username; // userName
	[SerializeField] private Text numberofwins; // numberofwins
	[Header("Images")]
	[SerializeField] private Image userProfileImage;
	[Header("Buttons")]
	[SerializeField] private Button UnFriend_button;

	public string userID;
	#endregion -------- Variables ----------

	private void Start()
	{
		SetButtonListeners();
	}

	public void SetUserData(string _username, string _name, string _userid, string _image, string avatar, string _numberofwins)
	{
		//userid
		this.userID = _userid;
		//userdata
		username.text = _username;
		numberofwins.text = _numberofwins;
		//userimage
		if(_image == null)
		{
			userProfileImage.sprite = HelperUtil.GameLibrary.GetSprite(avatar);
		}
		else
		{
			userProfileImage.SetSprite(SessionManager.Instance.apiConfig.protocol + SessionManager.Instance.apiConfig.baseURL + "/" + _image);
		}

	}

	public void SetUserData(string _username, string _name, string _userid, string _xp, string _image,string avatar, string _numberofwins, string _coins, string redDiamond, string yellowDiamond, string blueDiamond)
	{
		Debug.Log("Unfriend_prefab SetUserData Method Called ::: ");

	}

	public void SetFriendData(string _username, string _name, string _userid, string _xp, string _image, string avatar, string _numberofwins, string _coins, string redDiamond, string yellowDiamond, string blueDiamond, bool _isFriend, bool _isRequestSent, bool _isRequestReceived, int badgeCount)
	{
		Debug.Log("FriendRequest_prefab SetFriendData Method Called ::: ");
	}

	public void Destroy()
	{
		Destroy(this.gameObject);
	}

	#region ----------- UnFriend_SetupButtonListeners ----------

	private void SetButtonListeners()
	{
		// OnAddFriendFriendButtonClick :::
		UnFriend_button.onClick.AddListener(() =>
		{
			Debug.Log("UnFriend_Button_Listener Method Added:::");

			AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick);

			SessionManager.Instance.UnFriend(userID, onSuccess: (response, responseCode) =>
			{
				UnityEngine.Debug.Log("UnFriend Request Process is successfull !" + response);
				UnFriend getUsersDataResponse = JsonUtility.FromJson<UnFriend>(response);
				HelperUtil.ShowMessage(getUsersDataResponse.message, primaryButtonOnClickListener: () =>
				{
					UpdateMyFriendScreen();

				}, hideSecondaryButton: true);
			},
			onError: (errorResponse, errorCode) =>
			{
				UnFriend getUsersDataResponse = JsonUtility.FromJson<UnFriend>(errorResponse);
				HelperUtil.ShowMessage(getUsersDataResponse.message, primaryButtonOnClickListener: () =>
				{
					UnityEngine.Debug.Log("Error: " + errorResponse);

					UpdateMyFriendScreen();

				}, hideSecondaryButton: true);
			});

		});
		
	}
	#endregion --------- AddFriend_SetupButtonListeners ---------

	#region ------ UpdateMyFriendScreen ----------

	public void UpdateMyFriendScreen()
	{
		UI_Handler.Instance.UpdateMyFriendScreen();
	}
	#endregion ------ UpdateMyFriendScreen ----------

}
