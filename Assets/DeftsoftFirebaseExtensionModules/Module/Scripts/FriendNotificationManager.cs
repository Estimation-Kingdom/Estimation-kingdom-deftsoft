using apiResponses;
using Firebase;
using Firebase.Messaging;
using System;
using UnityEngine;
using UnityEngine.Events;

//using Deftsoft.Extensions.FirebaseNotificationModule;

namespace Deftsoft_Notification_Module
{
	public class FriendNotificationManager : MonoBehaviour
	{
		//public FirebaseNotificationConfig firebaseConfig;
		public string _title;

		private enum NotificationType
		{
			userupgrade = 1, //gameplaypart
			friendupgrade, //gameplaypart
			friendrequest,
			playwithfriendinvitation, //gameplaypart
			announcementfromadmin //gameplaypart
		}

		[SerializeField] private GameObject[] NotificationPrefabs;

		public string fcmToken; //fcmToken

		[Serializable]
		public class NotificationCallbacks : UnityEvent<string>
		{

		}

		[Serializable]
		public class TokenCallbacks : UnityEvent<string>
		{

		}

		public static FriendNotificationManager instance;

		public static TokenCallbacks onTokenReceivedCallback = new TokenCallbacks();

		public static NotificationCallbacks onNotificationReceivedCallback = new NotificationCallbacks();

		#region -------- Initialization ----------

		public void Awake()
		{
			if (instance == null)
			{
				instance = this;
				DontDestroyOnLoad(gameObject);
			}
			else Destroy(gameObject);
			Debug.Log("BT2:::");
		}

		public void Start()
		{
			FirebaseApp.CheckAndFixDependenciesAsync().ContinueWith(task =>
			{
				var dependencyStatus = task.Result;
				if (dependencyStatus == DependencyStatus.Available)
				{
					Debug.Log("initializing firebase notification");
					FirebaseMessaging.TokenReceived += OnTokenReceived;
					FirebaseMessaging.MessageReceived += OnMessageReceived;
				}
				else
				{
					Debug.LogError("Could not resolve all Firebase dependencies:" + dependencyStatus);
				}
			});
		}
		#endregion

		private void OnTokenReceived(object sender, TokenReceivedEventArgs token)
		{
			FirebaseNotificationInfo.FCM_Token = token.Token; //Initializing Firebase Token :::
			Debug.Log("Received Firebase Token: " + token.Token);
			fcmToken = token.Token;
			onTokenReceivedCallback?.Invoke(token.Token);
		}

		private void OnMessageReceived(object sender, MessageReceivedEventArgs e)
		{
			if (e.Message.Data["data"] != null)
			{
				UnityEngine.Debug.Log("Firebase AddFriend Request Notification is received: " + e.Message.Data["data"]);
				FriendFirebaseNotification getFirebaseNotificationData = JsonUtility.FromJson<FriendFirebaseNotification>(e.Message.Data["data"]);
				if (getFirebaseNotificationData.title != null)
				{
					_title = getFirebaseNotificationData.title;
					Debug.Log("**** JUST RECEIEVED FIREBASE FRIEND NOTIFICATION TITLE: " + _title + " ****");
					UI_Handler.Instance.GetProfile(); //GetProfile Action
				}
				else
				{
					Debug.Log("Firebase Notification Title Content Empty :::");
				}
			}
			else
			{
				Debug.Log("Firebase Notification Content Empty :::");
			}

			onNotificationReceivedCallback?.Invoke(string.Empty);
			//UI_Handler.Instance.OnFirebaseNotification(fcmToken);
		}

		/*void onFriendRequests()
		{
			UIManager.Instance.GetImage(UI_Library.Image, UI_Library.NoUsersFound_screen_Path).gameObject.SetActive(false);
			UIManager.Instance.GetImage(UI_Library.Image, UI_Library.NoFriendsYet_screen_Path).gameObject.SetActive(false);
			UIManager.Instance.GetImage(UI_Library.Image, UI_Library.NoFriendRequests_screen_Path).gameObject.SetActive(false);

			AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick);

			// AddFriends scrollView 
			var scrollView = UIManager.Instance.GetAllUICategories().Find(UIReference => UIReference.name == "ScrollView").references.Find((uireference) => uireference.name == "FriendRequests_scrollView");

			var addfriendsscrollview = scrollView.uiElement.transform.parent;

			ContentSizeFitter contentSizeFitter = scrollView.uiElement.GetComponentInChildren<ContentSizeFitter>();

			//FriendType Selected : received
			int _friendTypeInt = (int)FriendType.received; // Example value, you can set it to 0, 1, or 2
			string _friendType = _friendTypeInt == 0 ? "sent" : (_friendTypeInt == 1 ? "received" : "friend");

			OnFriendRequestMenuButtonClick(_friendType, 150, (int)FriendTypePrefab.acceptRejectFriend, contentSizeFitter.transform);

			EmptySearchBarIF();
		}*/

		#region ---------- Firebase Notification Content Handling -------------

		void EmptyMyNotificationListContent(string _firebasenotificationcontent, Transform _contentTransform)
		{
			// First Empty The Leaderboard ScrollView Content Field
			foreach (var item in _contentTransform.GetComponentsInChildren<SampleTestNotification>())
			{
				Destroy(item.gameObject);
			}

			DisplayMyNotifications(_firebasenotificationcontent, _contentTransform);
		}

		void DisplayMyNotifications(string _firebasenotificationcontent, Transform _contentTransform)
		{
			var Notification_Prefab_item = Instantiate(NotificationPrefabs[0], _contentTransform).GetComponent<SampleTestNotification>();

			// Managing _GetUsersDataResponse Content	
			string firebasenotificationcontent = _firebasenotificationcontent; //firebasenotificationcontent

			// Setting All UserDataFields Data
			Notification_Prefab_item.SetNotificationData(firebasenotificationcontent);

		}

		public void OnFriendNotifications(string _firebasenotificationcontent, Transform _contentTransform)
		{
			EmptyMyNotificationListContent(_firebasenotificationcontent, _contentTransform);
		}
		#endregion ---------- Firebase Notification Content Handling -------------

	}

	public static class FirebaseNotificationInfo
	{
		public static string FCM_Token
		{
			get
			{
				return PlayerPrefs.GetString("FirebaseToken", "2852001");
			}
			set
			{
				PlayerPrefs.SetString("FirebaseToken", value);
				FriendNotificationManager.instance.fcmToken = PlayerPrefs.GetString("FirebaseToken", "2852001");
			}
		}
	}
}

