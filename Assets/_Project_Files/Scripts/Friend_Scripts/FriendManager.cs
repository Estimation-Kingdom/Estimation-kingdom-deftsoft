using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using apiResponses;

public class FriendManager : MonoBehaviour
{
	#region -------- Variables ------------

	public static FriendManager instance { get; private set; }

	private bool isInvited = false;

	public string userID;

	private void Awake()
	{
		if (instance == null)
		{
			instance = this;
			DontDestroyOnLoad(this.gameObject);
		}
		else
		{
			Destroy(gameObject);
		}
	}
	#endregion -------- Variables ------------

}
