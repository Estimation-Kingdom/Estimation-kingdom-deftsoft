using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Deftsoft_Notification_Module;

public class SampleTestNotification : MonoBehaviour
{
	public Text notificationText;

	private void OnEnable()
	{
		//FirebaseNotificationManager.onNotificationReceivedCallback.AddListener(OnNotificationRecieved);
	}

	private void OnDisable()
	{
		//FirebaseNotificationManager.onNotificationReceivedCallback.RemoveListener(OnNotificationRecieved);
	}

	private void OnNotificationRecieved(string _firebasenotificationcontent)
	{
		//UI_Handler.instance.OnFirebaseNotification(_firebasenotificationcontent);
		notificationText.text = _firebasenotificationcontent;

	}

	public void SetNotificationData(string _firebasenotificationcontent)
	{
		notificationText.text = _firebasenotificationcontent;
	}
}
