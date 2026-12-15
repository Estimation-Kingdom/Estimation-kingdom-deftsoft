using UnityEngine;
using UnityEngine.Events;
using Firebase.Messaging;
using Firebase;

namespace Deftsoft_Notification_Module
{
    public class NotificationManager : MonoBehaviour
    {
        [SerializeField]
        [Space]
        private bool dontDestroyOnLoad; // A flag to determine whether the GameObject should persist between scene loads.

        [Space]
        [SerializeField]
        private string datakey; // A string variable, possibly used for storing data associated with notifications.

        [System.Serializable]
        public class NotificationCallbacks : UnityEvent<string>
        {
            // A serializable class defining UnityEvents that can pass a string parameter.
            // This is used for defining callbacks when notifications are received.
        }

        [System.Serializable]
        public class TokenCallbacks : UnityEvent<string>
        {
            // A serializable class defining UnityEvents that can pass a string parameter.
            // This is used for defining callbacks when the Firebase Cloud Messaging (FCM) token is received.
        }

        public static NotificationCallbacks onNotificationReceivedCallback = new NotificationCallbacks();
        // A static instance of the NotificationCallbacks class, used for registering callback functions when notifications are received.

        public static TokenCallbacks onTokenReceivedCallback = new TokenCallbacks();
        // A static instance of the TokenCallbacks class, used for registering callback functions when the FCM token is received.

        public static string FCM_Token
        {
            get
            {
                return PlayerPrefs.GetString("FirebaseToken"); // Getter for retrieving the Firebase Cloud Messaging (FCM) token from PlayerPrefs.
            }
            set
            {
                PlayerPrefs.SetString("FirebaseToken", value); // Setter for storing the FCM token in PlayerPrefs.
            }
        }

        private void Awake()
        {
            if (dontDestroyOnLoad) DontDestroyOnLoad(this.gameObject);
            // In the Awake method, the script checks if the 'dontDestroyOnLoad' flag is set and prevents the GameObject from being destroyed when a new scene is loaded.
        }

        private void Start()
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
            // In the Start method, it checks and resolves Firebase dependencies asynchronously. If successful, it initializes Firebase notifications and sets up event handlers for token and message received events.
        }

        private void OnTokenReceived(object sender, TokenReceivedEventArgs token)
        {
            Debug.Log("Received FCM Token:" + token.Token);
            onTokenReceivedCallback?.Invoke(token.Token);
            // Callback method called when the FCM token is received. It logs the token, stores it, and invokes any registered callback functions.
        }

        private void OnMessageReceived(object sender, MessageReceivedEventArgs e)
        {
            Debug.Log("Notification received:::");
            // Callback method called when a notification message is received. It logs a message.
        }
    }
}
