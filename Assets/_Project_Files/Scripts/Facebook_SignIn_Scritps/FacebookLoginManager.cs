using Facebook.Unity;
using System;
using System.Collections.Generic;
using UnityEngine;

public class FacebookLoginManager : MonoBehaviour
{
    public FacebookModuleConfig facebookConfig;

    private string Token;
    private string Error;

    public event Action OnLoginSuccess;
    public event Action OnLoginFailed;
    public event Action<string, string> OnUserDataFetched;

    private List<string> permissions = new List<string>();
    private bool isLoggingIn = false;

    public static FacebookLoginManager instance;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }

        if (!FB.IsInitialized)
        {
            FB.Init(InitCallback, OnHideUnity);
        }
        else
        {
            FB.ActivateApp();
        }

        if (facebookConfig != null && facebookConfig.permissions != null)
        {
            foreach (var item in facebookConfig.permissions)
            {
                if (item.isEnabled)
                {
                    permissions.Add(item.permissionName);
                }
            }

        }
        else
        {
            Debug.LogError("[FacebookLoginManager] FacebookConfig or permissions are not properly initialized.");
        }
    }

    void InitCallback()
    {
        if (FB.IsInitialized)
        {
            FB.ActivateApp();
        }
        else
        {
            Debug.LogError("[FacebookLoginManager] Failed to Initialize the Facebook SDK");
        }
    }

    void OnHideUnity(bool isGameShown)
    {
        Debug.Log($"[FacebookLoginManager] OnHideUnity called. Game shown: {isGameShown}");
        Time.timeScale = isGameShown ? 1 : 0;
    }

    public void Login()
    {
        if (isLoggingIn)
        {
            return;
        }

        isLoggingIn = true;
        FB.LogInWithReadPermissions(permissions, result =>
        {
            isLoggingIn = false;
            HandleLoginResult(result);
        });
    }

    private void HandleLoginResult(ILoginResult result)
    {
        if (result.Cancelled)
        {
            Error = "User cancelled login";
            Debug.Log("[FacebookLoginManager] User cancelled login");
            OnLoginFailed?.Invoke();
        }
        else if (!string.IsNullOrEmpty(result.Error))
        {
            Error = result.Error;
            Debug.LogError($"[FacebookLoginManager] Login Error: {Error}");
            OnLoginFailed?.Invoke();
        }
        else if (FB.IsLoggedIn)
        {
            Token = AccessToken.CurrentAccessToken.TokenString;
            Debug.Log($"[FacebookLoginManager] Facebook Login successful. Token: {Token}");
            OnLoginSuccess?.Invoke();
        }
        else
        {
            Error = "Login failed for unknown reasons";
            Debug.LogError("[FacebookLoginManager] Login failed for unknown reasons");
            OnLoginFailed?.Invoke();
        }
    }

    public void FetchUserData()
    {
        FB.API("/me?fields=id,name,picture", HttpMethod.GET, HandleUserDataResponse);
    }

    private void HandleUserDataResponse(IGraphResult result)
    {
        if (string.IsNullOrEmpty(result.Error) && !result.Cancelled)
        {
            Debug.Log("[FacebookLoginManager] User data fetched successfully.");
            var userData = (Dictionary<string, object>)Facebook.MiniJSON.Json.Deserialize(result.RawResult);
            string userName = userData["name"].ToString();
            string userProfilePicUrl = ((Dictionary<string, object>)((Dictionary<string, object>)userData["picture"])["data"])["url"].ToString();
            OnUserDataFetched?.Invoke(userName, userProfilePicUrl);
        }
        else
        {
            Debug.LogError("[FacebookLoginManager] Error fetching user data: " + result.Error);
        }
    }
}

