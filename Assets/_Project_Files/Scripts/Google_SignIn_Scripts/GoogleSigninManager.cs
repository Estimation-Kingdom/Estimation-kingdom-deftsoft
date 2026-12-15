using Firebase.Auth;
using Firebase.Extensions;
using Google;
using System;
using System.Collections;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

public class GoogleSigninManager : MonoBehaviour
{
    private static GoogleSigninManager _instance;
    public static GoogleSigninManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<GoogleSigninManager>();
                if (_instance == null)
                {
                    var gameObject = new GameObject("GoogleSignInManager");
                    gameObject.AddComponent<GoogleSigninManager>();
                    _instance = gameObject.GetComponent<GoogleSigninManager>();
                }
            }
            return _instance;
        }
    }

    public GoogleSigninConfig googleSigninConfig;

    private GoogleSignInConfiguration googleSignInConfiguration;
    private FirebaseAuth firebaseAuth;
    private FirebaseUser firebaseUser;

    private Sprite userProfile = null;

    public event Action<string, string> onSuccessfullSignIn;

    private void Awake()
    {
        googleSignInConfiguration = new GoogleSignInConfiguration
        {
            WebClientId = googleSigninConfig.GoogleWebAPI,
            RequestIdToken = true,
            RequestEmail = true,
        };
        /*if(googleSignInConfiguration==null)
        {
            
        }*/

        //The above code was commented by me for testing purposes
    }
    public void NulllingGoogleSignInConfigVariable()
    {
        googleSignInConfiguration = null;
    }

    private void Start()
    {
        InitializeFirebase();
    }

    private void InitializeFirebase()
    {
        firebaseAuth = FirebaseAuth.DefaultInstance;
    }

    private void ConfigureGoogleSignIn()
    {

        Debug.Log("::::::::::B2.5::::::::::::" + googleSignInConfiguration);

        Google.GoogleSignIn.Configuration = googleSignInConfiguration;
        Debug.Log("::::::::::B5::::::::::::");
        Google.GoogleSignIn.Configuration.UseGameSignIn = false;


        // This above line of code's UseGameSignIn bollean is changed from it initially being false to true, if incase it appears falsed then it must have been reverted.
    }

    private void GoogleSignIn()
    {
        Debug.Log("::::::::::B3.5::::::::::::");
        Google.GoogleSignIn.DefaultInstance.SignIn().ContinueWithOnMainThread(HandleGoogleSignInResult);
    }

    private void HandleGoogleSignInResult(Task<GoogleSignInUser> task)
    {
        Debug.Log("::::::::::B3.5.1::::::::::::");
        if (task.IsFaulted || task.IsCanceled)
        {
            Debug.LogError("Google Sign-In failed." + task.Exception.ToString());
            return;
        }

        GoogleSignInUser signInUser = task.Result;
        Credential credential = GoogleAuthProvider.GetCredential(signInUser.IdToken, null);

        firebaseAuth.SignInWithCredentialAsync(credential).ContinueWithOnMainThread(authTask =>
        {
            if (authTask.IsFaulted || authTask.IsCanceled)
            {
                Debug.LogError("Firebase Sign-In failed.");
                return;
            }

            Debug.Log("::::::::::B3.5.2::::::::::::");
            firebaseUser = firebaseAuth.CurrentUser;
            onSuccessfullSignIn?.Invoke(firebaseUser.DisplayName, signInUser.Email);
        });
    }

    private void ResetUserData()
    {
        userProfile = null;
        firebaseUser = null;
    }

    /// <summary>
    /// Get the user profile picture
    /// </summary>
    /// <param name="onSuccess"> callback for successfull image fectched </param>
    public void GetUserProfile(Action<Sprite> onSuccess = null)
    {
        if (firebaseUser == null)
        {
            Debug.LogError("Please sigin through google to get user profile.");
            return;
        }

        if (userProfile == null)
        {
            StartCoroutine(LoadUserProfileImage());
            IEnumerator LoadUserProfileImage()
            {
                using (UnityWebRequest request = UnityWebRequestTexture.GetTexture(firebaseUser.PhotoUrl.ToString()))
                {
                    yield return request.SendWebRequest();

                    if (request.result == UnityWebRequest.Result.Success)
                    {
                        Texture2D texture = DownloadHandlerTexture.GetContent(request);
                        userProfile = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0, 0));
                        onSuccess?.Invoke(userProfile);
                    }
                    else
                    {
                        Debug.LogError("Failed to download user profile image: " + request.error);
                    }
                }
            }
        }
        else onSuccess?.Invoke(userProfile);
    }

    /// <summary>
    /// Method to sign in the game using google
    /// </summary>
    public void SignIn()
    {
        Debug.Log("::::::::::B2::::::::::::");
        ConfigureGoogleSignIn();
        Debug.Log("::::::::::B3::::::::::::");
        GoogleSignIn();
        Debug.Log("::::::::::B4::::::::::::");
    }

    /// <summary>
    /// Method to sign out from the game if signed in using google
    /// </summary>
    public void SignOut()
    {
        if (firebaseAuth != null)
        {
            firebaseAuth.SignOut();
            ResetUserData();
        }
    }
}
