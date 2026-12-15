using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IFriend
{
	public void SetUserData(string _username, string _name, string _userid, string _xp, string _image, string avatar, string _numberofwins, string _coins, string redDiamond, string yellowDiamond, string blueDiamond);
	public void SetUserData(string _username, string _name, string _userid, string _image, string avatar, string _numberofwins);
	public void SetFriendData(string _username, string _name, string _userid, string _xp, string _image, string avatar, string _numberofwins, string _coins, string redDiamond, string yellowDiamond, string blueDiamond, bool _isFriend, bool _isRequestSent, bool _isRequestReceived, int badgeCount);

	public void Destroy();
}
