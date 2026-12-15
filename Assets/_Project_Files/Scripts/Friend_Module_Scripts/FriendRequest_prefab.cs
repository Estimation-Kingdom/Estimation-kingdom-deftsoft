using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using apiResponses;

public class FriendRequest_prefab : MonoBehaviour, IFriend
{
	#region -------- Variables ----------

	[Header("Texts")]
	[SerializeField] private Text username; // userName
	[SerializeField] private Text numberofwins; // numberofwins
	[Header("Images")]
	[SerializeField] private Image userProfileImage;
	[Header("Buttons")]
	[SerializeField] private Button Accept_Request_button;
	[SerializeField] private Button Reject_Request_button;

	public string userID;
	#endregion -------- Variables ----------

	private void Start()
	{
		SetButtonListeners();
	}

	public void SetUserData(string _username, string _name, string _userid, string _xp, string _image,string avatar, string _numberofwins, string _coins, string redDiamond, string yellowDiamond, string blueDiamond)
	{
		//userid
		this.userID = _userid;
		//userdata
		username.text = _username;
		numberofwins.text = _numberofwins;
		//userimage
		if (_image == null)
		{
			userProfileImage.sprite = HelperUtil.GameLibrary.GetSprite(avatar);
            Debug.Log("jingalala avatar was set");
        }
		else
		{
			userProfileImage.SetSprite(SessionManager.Instance.apiConfig.protocol + SessionManager.Instance.apiConfig.baseURL + "/" + _image);
            Debug.Log("jingalala image was set");
        }

	}

	public void SetUserData(string _username, string _name, string _userid, string _image,string avatar, string _numberofwins)
	{
		Debug.Log("FriendRequest_prefab SetUserData Method Called ::: ");
		//userid
		this.userID = _userid;
		//userdata
		username.text = _username;
		numberofwins.text = _numberofwins;
		//userimage
		if (_image == null)
		{
			userProfileImage.sprite = HelperUtil.GameLibrary.GetSprite(avatar);
			Debug.Log("jingalala avatar was set");
		}
		else
		{
			userProfileImage.SetSprite(SessionManager.Instance.apiConfig.protocol + SessionManager.Instance.apiConfig.baseURL + "/" + _image);
            Debug.Log("jingalala image was set");
        }
	}

	public Image GetImage() => userProfileImage;

	public void SetFriendData(string _username, string _name, string _userid, string _xp, string _image,string avatar, string _numberofwins, string _coins, string redDiamond, string yellowDiamond, string blueDiamond, bool _isFriend, bool _isRequestSent, bool _isRequestReceived, int badgeCount)
	{
		Debug.Log("FriendRequest_prefab SetFriendData Method Called ::: ");
	}

	public void Destroy()
	{
		Destroy(this.gameObject);
	}

	#region --------- Accept/Reject_Friend_SetupButtonListeners ---------

	private void SetButtonListeners()
	{
		// OnAcceptFriendFriendButtonClick :::
		Accept_Request_button.onClick.AddListener(() =>
		{
			Debug.Log("OnAcceptFriendFriend_Button_Listener Method Added:::");

			AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick);

			SessionManager.Instance.AcceptFriend(userID, onSuccess: (response, responseCode) =>
			{
				UnityEngine.Debug.Log("AcceptFriend Request Process is successfull !" + response);
				AcceptFriend getAcceptFriendResponse = JsonUtility.FromJson<AcceptFriend>(response);
				HelperUtil.ShowMessage(getAcceptFriendResponse.message, primaryButtonOnClickListener: () =>
				{
					UpdateFriendRequestsScreen();

				}, hideSecondaryButton: true);
			},
			onError: (errorResponse, errorCode) =>
			{
				AcceptFriend getAcceptFriendResponse = JsonUtility.FromJson<AcceptFriend>(errorResponse);
				HelperUtil.ShowMessage(getAcceptFriendResponse.message, primaryButtonOnClickListener: () =>
				{
					UpdateFriendRequestsScreen();
					UnityEngine.Debug.Log("Error: " + errorResponse);

				}, hideSecondaryButton: true);
			});

		});
		// OnRejectFriendRequestButtonClick :::
		Reject_Request_button.onClick.AddListener(() =>
		{
			Debug.Log("OnRejectFriendRequest_button_Listener Method Added:::");

			AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick);

			SessionManager.Instance.RejectFriend(userID, onSuccess: (response, responseCode) =>
			{
				UnityEngine.Debug.Log("RejectFriend Request Process is successfull !" + response);
				RejectFriend getRejectFriendResponse = JsonUtility.FromJson<RejectFriend>(response);
				HelperUtil.ShowMessage("Friend request rejected successfully.", "تم رفض طلب الصداقة بنجاح", primaryButtonOnClickListener: () =>
				{
					UpdateFriendRequestsScreen();

				}, hideSecondaryButton: true);

			},
			onError: (errorResponse, errorCode) =>
			{
				RejectFriend getRejectFriendResponse = JsonUtility.FromJson<RejectFriend>(errorResponse);
				//HelperUtil.ShowMessage(getRejectFriendResponse.message + ".");
				HelperUtil.ShowMessage(getRejectFriendResponse.message, primaryButtonOnClickListener: () =>
				{
					UpdateFriendRequestsScreen();
					UnityEngine.Debug.Log("Error: " + errorResponse);

				}, hideSecondaryButton: true);
			});

		});
	}
	#endregion --------- Accept/Reject_Friend_SetupButtonListeners ---------

	#region ------ UpdateFriendRequestsScreen ----------

	public void UpdateFriendRequestsScreen()
	{
		UI_Handler.Instance.UpdateFriendRequestScreen();
	}
	#endregion ------ UpdateFriendRequestsScreen ----------
}