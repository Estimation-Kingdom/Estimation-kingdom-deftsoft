using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Friend_Sharing_RoomID_prefab : MonoBehaviour, IFriend
{
	#region -------- Variables ----------
	[Header("CustomVariables")]
    public string RoomID;

	[Header("Texts")]
	[SerializeField] private Text username_Text; // userName
	[SerializeField] private Text numberofwins_Text; // numberofwins
	[Header("Images")]
	[SerializeField] private Image userProfileImage;
	[Header("Buttons")]
	[SerializeField] private Button ShareRoom_ID_Button;

	public string userID;

	#endregion -------- Variables ----------

	#region -------- FriendTypePrefab ------------

	private enum FriendTypePrefab
	{
		addFriend,
		unFriend,
		acceptRejectFriend,
		shareRoomIDFriend
	}
	#endregion -------- FriendTypePrefab ------------	

	#region -------- FriendType ------------

	private enum FriendType
	{
		sent,
		received,
		friend,
	}
	#endregion -------- FriendType ------------

	// Start is called before the first frame update
	void Start()
    {
        SetButtonListeners();
    }

	public void SetUserData(string _username, string _name, string _userid, string _image, string avatar, string _numberofwins)
	{
		//userid
		this.userID = _userid;
		//userdata
		username_Text.text = _username;
		numberofwins_Text.text = _numberofwins;
		//userimage
		//userProfileImage = null;

	}

	public void SetUserData(string _username, string _name, string _userid, string _xp, string _image,string avatar, string _numberofwins, string _coins, string redDiamond, string yellowDiamond, string blueDiamond)
	{
		Debug.Log("Unfriend_prefab SetUserData Method Called ::: ");

	}

	public void SetFriendData(string _username, string _name, string _userid, string _xp, string _image,string avatar, string _numberofwins, string _coins, string redDiamond, string yellowDiamond, string blueDiamond, bool _isFriend, bool _isRequestSent, bool _isRequestReceived, int badgeCount)
	{
		Debug.Log("FriendRequest_prefab SetFriendData Method Called ::: ");
	}

	public void Destroy()
	{
		Destroy(this.gameObject);
	}

	private void SetButtonListeners()
	{
		ShareRoom_ID_Button.onClick.AddListener(() =>
		{
			AudioManager.instance.InspectorBasedSetEffectsAudioSource();
			UI_Handler.Instance.InspectorNativeClickShare(RoomID);
		});
	}

	#region ------ UpdateShareRoomIDFriendScreen ----------

	public static void UpdateShareRoomIDFriendScreen(string _friendType, string _searchPlayerText)
	{
		UI_Handler.Instance.UpdateShareRoomIDFriendScreen(_friendType, _searchPlayerText);
	}
	#endregion ------ UpdateShareRoomIDFriendScreen ----------


}