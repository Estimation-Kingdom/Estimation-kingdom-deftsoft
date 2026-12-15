using UnityEngine;
using UnityEngine.SceneManagement;

public class OnInternetUnavailable : MonoBehaviour
{
    public static OnInternetUnavailable instance;
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

    }
    bool isGameMode;
    private void OnEnable()
    {
        InternetManager.Instance.OnInternetConnected += OnInternetBack;
        InternetManager.Instance.OnInternetDisconnected += OnInternetGone;
    }

    private void OnDisable()
    {
        InternetManager.Instance.OnInternetConnected -= OnInternetBack;
        InternetManager.Instance.OnInternetDisconnected -= OnInternetGone;
    }

    private void OnInternetGone()
    {
        if (GameInfo.gameMode != GameMode.offline)
        {
            Debug.Log("Internet is gone.");
            if (GameInfo.gameMode == GameMode.online)
            {
                isGameMode = true;
            }
            if (GameInfo.gameMode != GameMode.offline)
            {
                HelperUtil.ShowMessage("Please check your internet connection.", "يرجى التحقق من اتصالك بالإنترنت.", actionData: new MessageActionData(primaryAction: () =>
                {
                    SceneManager.LoadScene("UI_Scene");
                    UIManager.Instance.DeactivatePanel(UI_Library.Panel, UI_Library.Login_Panel_Path);
                    UIManager.Instance.ActivatePanel(UI_Library.Panel, UI_Library.Loading_Panel_Path);
                    //HelperUtil.LoadScene("UI_Scene");
                    //Below written line was commented by me
                    //LoadSceneAndDoAction("UI_Scene", null);

                }), hidePrimaryButton: false);
            }
        }


    }

    private void OnInternetBack()
    {
        Debug.Log("Internet is back.");

        SessionManager.Instance.GetUserProfile(null);
        

        if (GameInfo.gameMode != GameMode.offline)
        {
            if (isGameMode)
            {
                if (SocketController.instance != null)
                {
                    //SocketController.instance.Connect();
                    SocketController.instance.Emit(SocketSystem.SelfExit_SE);
                    isGameMode = false;
                }

                if (GameState.CurrentScene == GameScene.GamePlay)
                {
                    LoadSceneAndDoAction("UI_Scene", null);
                }
            }
        }
        HelperUtil.HideSecondaryMessage();
    }

    private void LoadSceneAndDoAction(string sceneName, System.Action onComplete)
    {
        // Load the scene synchronously
        SceneManager.LoadScene(sceneName);

        // Invoke the onComplete action after the scene has loaded
        onComplete?.Invoke();
    }
}
