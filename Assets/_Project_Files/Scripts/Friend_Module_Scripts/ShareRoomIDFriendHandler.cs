using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using apiResponses;
using System.Runtime.CompilerServices;

public class ShareRoomIDFriendHandler : MonoBehaviour
{
	#region -------- Variables ----------

	[SerializeField] private GameObject Friend_Sharing_RoomID_prefab;

	#region -------- FriendType ------------

	private enum FriendType
	{
		sent,
		received,
		friend,
	}
	#endregion -------- FriendType ------------

	#endregion -------- Variables ----------

	private void Start()
	{
		//FriendType Selected : friend
		int _friendTypeInt = (int)FriendType.friend; // Example value, you can set it to 0, 1, or 2
		string _friendType = _friendTypeInt == 0 ? "sent" : (_friendTypeInt == 1 ? "received" : "friend");

		UI_Handler.Instance.UpdateShareRoomIDFriendScreen(_friendType, "");

		
	}

	#region ------------ ShowShareRoomIDFriends -------------

	public void ShowShareRoomIDFriendsData(ShareRoomIDFriendsDataResponse _GetShareRoomIDFriendsDataResponse, Transform _contentTransform)
	{
		Debug.Log("ShowShareRoomIDFriendsData Method Called :::");
		Debug.Log("GetShareRoomIDFriendsDataResponse Response.." + _GetShareRoomIDFriendsDataResponse.data);

		EmptyShareRoomIDFriendsListContent(_contentTransform);

		// Now Showing The Leaderboard Users's Data
		if (_GetShareRoomIDFriendsDataResponse.data.Count < 0)
		{
			// Enable / Disable _contentTransform To View
			_contentTransform.gameObject.SetActive(false);

			return;
		}
		else
		{
			// Enable / Disable _contentTransform To View
			_contentTransform.gameObject.SetActive(true);

			// Displaying Leaderboard TopThreePlayer || Displaying Leaderboard Players
			DisplayShareRoomIDFriends(_GetShareRoomIDFriendsDataResponse, _contentTransform);
		}
	}

	void EmptyShareRoomIDFriendsListContent(Transform _contentTransform)
	{
		// First Empty The Leaderboard ScrollView Content Field
		foreach (var item in _contentTransform.GetComponentsInChildren<IFriend>())
		{
			item.Destroy();
		}
	}

	void DisplayShareRoomIDFriends(ShareRoomIDFriendsDataResponse _GetShareRoomIDFriendsDataResponse, Transform _contentTransform)
	{
		for (int i = 0; i < _GetShareRoomIDFriendsDataResponse.data.Count; i++)
		{
			var Friend_Prefab_item = Instantiate(Friend_Sharing_RoomID_prefab, _contentTransform).GetComponent<IFriend>();

			// Managing _GetUsersDataResponse Content	
			string _id = _GetShareRoomIDFriendsDataResponse.data[i]._id; //userid
			string _position = (i + 1).ToString(); //position
			string _username = _GetShareRoomIDFriendsDataResponse.data[i].userName; //username
			string _name = _GetShareRoomIDFriendsDataResponse.data[i].name; //name
			string _numberofwins = _GetShareRoomIDFriendsDataResponse.data[i].wins.ToString(); //numberofwins

			string _image = _GetShareRoomIDFriendsDataResponse.data[i].image.ToString(); //userprofileimage
			string avatar = _GetShareRoomIDFriendsDataResponse.data[i].avatarId.ToString(); //userprofileimage

			// Setting All UserDataFields Data
			Friend_Prefab_item.SetUserData(_username, _name, _id, _image,avatar, _numberofwins);
		}

	}
	#endregion ------------ ShowShareRoomIDFriends -------------

}
