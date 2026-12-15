using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class HelperUtil : MonoBehaviour
{
    public static HelperUtil instance { get; private set; }

    [SerializeField] private Deftsoft.GameLibrary _gameLibrary;
    public static Deftsoft.GameLibrary GameLibrary => instance._gameLibrary;

    private GameObject messagePopup;
    private GameObject secondaryMessagePopup;
    private GameObject invitationPopup;
    private MessagePopUP invitationPopUP;
    private MessagePopUP messagePopUP;
    private MessagePopUP secondaryMessagePopUP;

    private GameObject loadingScreen;
    private GameObject secondaryLoadingScreen;
    //private Loading loading;
    //private Loading secondaryLoading;

    public static ScreenToOpen screenToOpen = ScreenToOpen.home;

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

    private void Start()
    {
        Application.targetFrameRate = 60;
        Application.runInBackground = true;
        Input.multiTouchEnabled = false;

        InternetConnection.Init(this);

        InternetConnection.OnConnected += () =>
        {
            GameState.isInternetConnected = true;
        };

        InternetConnection.OnDisconneted += () =>
        {
            GameState.isInternetConnected = false;
        };



#if UNITY_EDITOR
		UnityEditor.EditorApplication.playModeStateChanged += (theStatus) =>
		{
			GameLibrary.ResetMembers();
		};
#endif
    }

    private void OnApplicationPause(bool pause)
    {

    }

    public static void RepeativeCall(Action action, float initalCallDelay, float repeatDelay, Func<bool> cancelCondition)
    {
        action();
        instance.StartCoroutine(enumerator());
        IEnumerator enumerator()
        {
            yield return new WaitForSeconds(initalCallDelay);
            action();

            while (cancelCondition() == false)
            {
                yield return new WaitForSeconds(repeatDelay);
                action();
            }
        }
    }

    /// <summary>
    /// Helper method to start an async call.(action will be called after delay).
    /// </summary>
    public static void CallAfterDelay(Action action, float delay, Func<bool> cancelCondition = null)
    {
        float initialTime = Time.time;

        instance.StartCoroutine(enumerator());
        IEnumerator enumerator()
        {
            while (true)
            {
                //If cancel condition gets true, return control from this line.s
                if (cancelCondition != null && cancelCondition()) yield break;
                //If delay is reached, break this loop.
                else if (Time.time > initialTime + delay) break;


                //Hold control for set amount of time to decrease CPU pressure.
                yield return new WaitForSeconds(0.02f);
            }

            //Execute the action if delay reached and cancel condition is still false.
            action();
        }

    }

    /// <summary>
    /// Helper method to start an async call.(action will be called after the condition gets true).
    /// </summary>
    public static void CallAfterCondition(Action action, Func<bool> condition, Func<bool> cancelCondition = null)
    {
        instance.StartCoroutine(enumerator());
        IEnumerator enumerator()
        {
            while (!condition())
            {
                //If cancel condition gets true, return control from this line.
                if (cancelCondition != null && cancelCondition()) yield break;

                yield return new WaitForSeconds(0.5f);
            }
            action();
        }
    }

    /// <summary>
    /// Helper method to start an async call.(action will be called repeatedly with respect to the 'repeatTime' parameter util the cancel condition gets true.).
    /// </summary>
    public async static void InvokeRepeating(Action action, float repeatTime, Func<bool> cancelCondition = null)
    {
        while (true)
        {
            //Calling the action.
            action();

            //Break this condition if cancelCondition gets true.
            if (cancelCondition != null && cancelCondition() == true) break;


            //Code to wait for fixed period of time.
            int repeatTimeInMilliseconds = (int)((float)Math.Round((repeatTime * 1000) * 100f) / 100f);
            await Task.Delay(repeatTimeInMilliseconds);
        }
    }

    /// <summary>
    /// Helper method to show in game messages.
    /// </summary>
    public static void ShowMessage(string messageKey, string arabicMessage = null, Action primaryButtonOnClickListener = null, MessageActionData actionData = null, bool hideSecondaryButton = true, bool hidePrimaryButton = false, bool reverseButtonArrangment = false)
    {
        if (!instance.messagePopup)
        {
            instance.messagePopup = Instantiate(ResourcesPath.UI.UniversalPopup);
            instance.messagePopUP = instance.messagePopup.GetComponent<MessagePopUP>();
            DontDestroyOnLoad(instance.messagePopup);
        }

        instance.messagePopUP.horizontalLayoutGroup.reverseArrangement = reverseButtonArrangment;

        instance.messagePopUP.primaryButton.onClick.RemoveAllListeners();
        instance.messagePopUP.secondaryButton.onClick.RemoveAllListeners();

        instance.messagePopUP.primaryButton.onClick.AddListener(() =>
        {
            AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick);

            //instance.messagePopup.SetActive(false);
            Destroy(instance.messagePopup);
            if (primaryButtonOnClickListener != null)
            {
                primaryButtonOnClickListener();
            }

        });

        instance.messagePopUP.secondaryButton.onClick.AddListener(() =>
        {
            AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick);

            //instance.messagePopup.SetActive(false);
            Destroy(instance.messagePopup);
        });

        int LocaleID = PlayerPrefs.GetInt("LocaleID");
        if (actionData != null)
        {
            if (actionData.primaryAction != null) instance.messagePopUP.primaryButton.onClick.AddListener(actionData.primaryAction);
            if (actionData.secondaryAction != null) instance.messagePopUP.secondaryButton.onClick.AddListener(actionData.secondaryAction);

            if (!string.IsNullOrEmpty(actionData.primaryButtonName)) instance.messagePopUP.primaryButtonText.text = actionData.primaryButtonName;
            if (!string.IsNullOrEmpty(actionData.secondaryButtonName)) instance.messagePopUP.secondaryButtonText.text = actionData.secondaryButtonName;
        }
        else
        {
            if (LocaleID == 0)
            {
                instance.messagePopUP.primaryButtonText.text = "OK";
                instance.messagePopUP.secondaryButtonText.text = "CANCEL";
            }
            else
            {
                instance.messagePopUP.primaryButtonText.text = "نعم";
                instance.messagePopUP.secondaryButtonText.text = "يلغي";
            }
        }

        instance.messagePopUP.secondaryButton.gameObject.SetActive(!hideSecondaryButton);
        instance.messagePopUP.primaryButton.gameObject.SetActive(!hidePrimaryButton);

        //Setting the message.
        if (LocaleID == 0)
        {
            instance.messagePopUP.messageText.text = messageKey;
        }
        else
        {
            if (!string.IsNullOrEmpty(arabicMessage))
            {
                instance.messagePopUP.messageText.text = arabicMessage;
            }
            else
            {
                instance.messagePopUP.messageText.text = "يجب أن يتكون اسم المستخدم من أحرف على الأقل.";
            }
        }

        instance.messagePopup.SetActive(true);
    }

    public static void ShowInvitationMessage(string messageKey, Action primaryButtonOnClickListener = null, MessageActionData actionData = null, bool hideSecondaryButton = true, bool hidePrimaryButton = false, bool reverseButtonArrangment = false)
    {
        if (!instance.invitationPopup)
        {
            instance.invitationPopup = Instantiate(ResourcesPath.UI.InvitationPopup);
            instance.invitationPopUP = instance.invitationPopup.GetComponent<MessagePopUP>();
            DontDestroyOnLoad(instance.invitationPopup);
        }

        instance.invitationPopUP.horizontalLayoutGroup.reverseArrangement = reverseButtonArrangment;

        instance.invitationPopUP.primaryButton.onClick.RemoveAllListeners();
        instance.invitationPopUP.secondaryButton.onClick.RemoveAllListeners();

        instance.invitationPopUP.primaryButton.onClick.AddListener(() =>
        {
            AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick);

            if (primaryButtonOnClickListener != null)
            {
                primaryButtonOnClickListener();
            }

            //instance.invitationPopup.SetActive(false);
            Destroy(instance.invitationPopup);
        });

        instance.invitationPopUP.secondaryButton.onClick.AddListener(() =>
        {
            AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick);

            //instance.invitationPopup.SetActive(false);
            Destroy(instance.invitationPopup);

        });

        if (actionData != null)
        {
            if (actionData.primaryAction != null) instance.invitationPopUP.primaryButton.onClick.AddListener(actionData.primaryAction);
            if (actionData.secondaryAction != null) instance.invitationPopUP.secondaryButton.onClick.AddListener(actionData.secondaryAction);

            if (!string.IsNullOrEmpty(actionData.primaryButtonName)) instance.invitationPopUP.primaryButtonText.text = actionData.primaryButtonName;
            if (!string.IsNullOrEmpty(actionData.secondaryButtonName)) instance.invitationPopUP.secondaryButtonText.text = actionData.secondaryButtonName;
        }

        instance.invitationPopUP.secondaryButton.gameObject.SetActive(!hideSecondaryButton);
        instance.invitationPopUP.primaryButton.gameObject.SetActive(!hidePrimaryButton);


        instance.messagePopUP.messageText.text = messageKey;

        instance.invitationPopup.SetActive(true);
    }

    public static void ShowSecondaryMessage(string messageKey, string arabicMessage = null, MessageActionData actionData = null, bool hideSecondaryButton = true, bool hidePrimaryButton = false, bool reverseButtonArrangment = false, bool showBackendMessage = false)
    {
        if (!instance.secondaryMessagePopup)
        {
            instance.secondaryMessagePopup = Instantiate(ResourcesPath.UI.SecondaryUniversalPopup);
            instance.secondaryMessagePopUP = instance.secondaryMessagePopup.GetComponent<MessagePopUP>();
            DontDestroyOnLoad(instance.secondaryMessagePopup);
        }

        instance.secondaryMessagePopUP.horizontalLayoutGroup.reverseArrangement = reverseButtonArrangment;

        instance.secondaryMessagePopUP.primaryButton.onClick.RemoveAllListeners();
        instance.secondaryMessagePopUP.secondaryButton.onClick.RemoveAllListeners();

        instance.secondaryMessagePopUP.primaryButton.onClick.AddListener(() =>
        {
            AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick);

            //instance.secondaryMessagePopup.SetActive(false);
            Destroy(instance.secondaryMessagePopup);
        });

        instance.secondaryMessagePopUP.secondaryButton.onClick.AddListener(() =>
        {
            AudioManager.instance.SetEffectsAudioSource(AudioClipName.ButtonClick);

            //instance.secondaryMessagePopup.SetActive(false);
            Destroy(instance.secondaryMessagePopup);
        });

        int LocaleID = PlayerPrefs.GetInt("LocaleID");
        if (actionData != null)
        {
            if (actionData.primaryAction != null) instance.secondaryMessagePopUP.primaryButton.onClick.AddListener(actionData.primaryAction);
            if (actionData.secondaryAction != null) instance.secondaryMessagePopUP.secondaryButton.onClick.AddListener(actionData.secondaryAction);

            if (!string.IsNullOrEmpty(actionData.primaryButtonName)) instance.secondaryMessagePopUP.primaryButtonText.text = actionData.primaryButtonName;
            if (!string.IsNullOrEmpty(actionData.secondaryButtonName)) instance.secondaryMessagePopUP.secondaryButtonText.text = actionData.secondaryButtonName;

            if (LocaleID == 0)
            {
				//instance.messagePopUP.messageText.text = messageKey;
				instance.secondaryMessagePopUP.messageText.text = messageKey;
			}
            else
            {
                if (!string.IsNullOrEmpty(arabicMessage))
                {
					//instance.messagePopUP.messageText.text = arabicMessage;
					instance.secondaryMessagePopUP.messageText.text = arabicMessage;
				}
                else
                {
					//instance.messagePopUP.messageText.text = "يجب أن يتكون اسم المستخدم من أحرف على الأقل.";
					instance.secondaryMessagePopUP.messageText.text = "يجب أن يتكون اسم المستخدم من أحرف على الأقل.";
				}
            }
        }
        else
        {
            if (LocaleID == 0)
            {
				//instance.secondaryMessagePopUP.primaryButtonText.text = "OK";
				//instance.secondaryMessagePopUP.secondaryButtonText.text = "CANCEL";
				//instance.secondaryMessagePopUP.messageText.text = messageKey;
				instance.secondaryMessagePopUP.primaryButtonText.text = "OK";
				instance.secondaryMessagePopUP.secondaryButtonText.text = "CANCEL";
				instance.secondaryMessagePopUP.messageText.text = messageKey;
			}
            else
            {
				//instance.messagePopUP.primaryButtonText.text = "نعم";
				//instance.messagePopUP.secondaryButtonText.text = "يلغي";
				instance.secondaryMessagePopUP.primaryButtonText.text = "نعم";
				instance.secondaryMessagePopUP.secondaryButtonText.text = "يلغي";
				if (!string.IsNullOrEmpty(arabicMessage))
                {
					//instance.messagePopUP.messageText.text = arabicMessage;
					instance.secondaryMessagePopUP.messageText.text = arabicMessage;
				}
                else
                {
					//instance.messagePopUP.messageText.text = "يجب أن يتكون اسم المستخدم من أحرف على الأقل.";
					instance.secondaryMessagePopUP.messageText.text = "يجب أن يتكون اسم المستخدم من أحرف على الأقل.";
				}
            }
        }

        instance.secondaryMessagePopUP.secondaryButton.gameObject.SetActive(!hideSecondaryButton);
        instance.secondaryMessagePopUP.primaryButton.gameObject.SetActive(!hidePrimaryButton);

        instance.secondaryMessagePopup.SetActive(true);
    }

    public static void HideMessage()
    {
        if (instance.messagePopup != null && instance.messagePopup.activeInHierarchy)
        {
            //instance.messagePopup.SetActive(false);
            Destroy(instance.messagePopup);
        }
    }

    public static void HideSecondaryMessage()
    {
        if (instance.secondaryMessagePopup != null && instance.secondaryMessagePopup.activeInHierarchy)
        {
            //instance.secondaryMessagePopup.SetActive(false);
            Destroy(instance.secondaryMessagePopup);
        }
    }

    public static bool MessagePopUpActive()
    {
        if (instance.messagePopup != null)
        {
            return instance.messagePopup.activeInHierarchy;
        }
        return false;
    }

    public static bool SecondaryMessagePopUpActive()
    {
        if (instance.secondaryMessagePopup != null)
        {
            return instance.secondaryMessagePopup.activeInHierarchy;
        }
        return false;
    }

    /// <summary>
    /// Helper method to show in game loading.
    /// </summary>
    public static void ShowLoading(bool showBackground = true, string loadingTextKey = "loading", bool hideAfteDelay = false, float hideDelay = 3f)
    {
        //if (!instance.loadingScreen)
        //{
        //	instance.loadingScreen = Instantiate(ResourcesPath.UI.LoadingScreen);
        //	instance.loading = instance.loadingScreen.GetComponent<Loading>();
        //	DontDestroyOnLoad(instance.loadingScreen);
        //}

        //if (GameLibrary.setLocalization) instance.loading.loadingText.text = GameLibrary.GetLocalizedValue(PlayerState.gameLanguage, loadingTextKey);

        //instance.loading.backgroundImage.color = new Color(255f, 255f, 255f, showBackground ? 255f : 0f);
        //instance.loading.animationParent.SetActive(showBackground);

        //instance.loadingScreen.SetActive(true);

        //if (hideAfteDelay) CallAfterDelay(() => HideLoading(), hideDelay);
    }

    public static void ShowSecondaryLoading(string loadingTextKey = "loading")
    {
        //if (!instance.secondaryLoadingScreen)
        //{
        //	instance.secondaryLoadingScreen = Instantiate(ResourcesPath.UI.SecondaryLoadingScreen);
        //	instance.secondaryLoading = instance.secondaryLoadingScreen.GetComponent<Loading>();
        //	DontDestroyOnLoad(instance.secondaryLoadingScreen);
        //}

        //if (GameLibrary.setLocalization) instance.secondaryLoading.loadingText.text = GameLibrary.GetLocalizedValue(PlayerState.gameLanguage, loadingTextKey);

        //instance.secondaryLoadingScreen.SetActive(true);
    }

    public static void HideSecondaryLoading()
    {
        if (instance.secondaryLoadingScreen && instance.secondaryLoadingScreen.activeSelf) instance.secondaryLoadingScreen.SetActive(false);
    }

    public static void HideLoading()
    {
        if (instance.loadingScreen && instance.loadingScreen.activeSelf) instance.loadingScreen.SetActive(false);
    }

    public static bool IsLoadingActive()
    {
        if (instance.loadingScreen != null) return instance.loadingScreen.activeInHierarchy;

        return false;
    }

    public static bool IsSecondaryLoadingActive()
    {
        if (instance.secondaryLoadingScreen != null) return instance.secondaryLoadingScreen.activeInHierarchy;

        return false;
    }

    /// <summary>
    /// Method to convert seconds into "MM:SS" time format.
    /// </summary>
    public static string SecondsToTimer(int seconds)
    {
        int numberOfMinutes = seconds / 60;
        int numberOfSecods = seconds - (numberOfMinutes * 60);
        return ((numberOfMinutes < 10) ? "0" : "") + numberOfMinutes + ":" + ((numberOfSecods < 10) ? "0" : "") + numberOfSecods;
    }

    public static string MillisecondsToTimer(int milliSeconds)
    {
        var time = TimeSpan.FromMilliseconds(milliSeconds);

        return string.Format("{0:D2}:{1:D2}", time.Minutes, time.Seconds);
    }

    public static Dictionary<string, Texture> userProfilePicDictionary = new Dictionary<string, Texture>();
    public static void GetTextureFromURL(RawImage image, string url, Action onSuccess = null)
    {
        if (userProfilePicDictionary.ContainsKey(url))
        {
            image.texture = userProfilePicDictionary[url];
        }
        else
        {
            instance.StartCoroutine(enumerator());
            IEnumerator enumerator()
            {
                UnityWebRequest webRequest = UnityWebRequestTexture.GetTexture(url);
                yield return webRequest.SendWebRequest();

                if (webRequest.result == UnityWebRequest.Result.ProtocolError || webRequest.result == UnityWebRequest.Result.ConnectionError)
                {
                    //DebugMessage.Log("Network Error" + webRequest.error);
                }
                else
                {
                    Texture imageTexture = ((DownloadHandlerTexture)webRequest.downloadHandler).texture;
                    if (!userProfilePicDictionary.ContainsKey(url))
                    {
                        userProfilePicDictionary.Add(url, imageTexture);
                    }
                    if (image) image.texture = imageTexture;

                    //Call OnSuccess callback if any.
                    onSuccess?.Invoke();
                }
            }
        }
    }

    public static void SetTexture(string url, Action<Texture> textureSetCallback)
    {
        //If the texture already exist in the database.
        if (PlayerPrefs.HasKey(url))
        {
            try
            {
                byte[] textureData = File.ReadAllBytes(PlayerPrefs.GetString(url));
                Texture2D tex = new Texture2D(2, 2);
                tex.LoadImage(textureData);
                textureSetCallback?.Invoke(tex);
            }
            catch
            {
                DownloadTexture();
            }
        }
        else
        {
            DownloadTexture();
        }

        void DownloadTexture()
        {
            instance.StartCoroutine(enumerator());
            IEnumerator enumerator()
            {
                UnityWebRequest webRequest = UnityWebRequestTexture.GetTexture(url);

                if (url.Contains("https"))
                {
                    var cert = new BypassCertificate();
                    webRequest.certificateHandler = cert;
                }

                yield return webRequest.SendWebRequest();

                if (webRequest.result != UnityWebRequest.Result.ProtocolError && webRequest.result != UnityWebRequest.Result.ConnectionError)
                {
                    Texture2D downloadedTexture = ((DownloadHandlerTexture)webRequest.downloadHandler).texture;

                    if (downloadedTexture)
                    {
                        //Saving the file into the local storage.
                        string filePath = Path.Combine(Application.persistentDataPath, "Image_" + UnityEngine.Random.Range(0, 999999999) + ".png");
                        File.WriteAllBytes(filePath, downloadedTexture.EncodeToPNG());
                        PlayerPrefs.SetString(url, filePath);

                        textureSetCallback?.Invoke(downloadedTexture);
                    }
                    //else DownloadTexture(); //to download texture until we get a texture in downloadhandler
                }
            }
        }
    }

    public static void SetUserPicture(RawImage image, string url)
    {
        instance.StartCoroutine(enumerator());
        IEnumerator enumerator()
        {
            UnityWebRequest requestForImage = UnityWebRequestTexture.GetTexture(url);
            yield return requestForImage.SendWebRequest();

            if (requestForImage.result == UnityWebRequest.Result.ProtocolError || requestForImage.result == UnityWebRequest.Result.ConnectionError) ;
            /*{
		    DebugMessage.Log("Network Error" + requestForImage.error);
		}*/
            else
            {
                Texture imageTexture = ((DownloadHandlerTexture)requestForImage.downloadHandler).texture;

                image.texture = imageTexture;
            }
        }
    }

    public static T Instantiate<T>(string path, Transform theTransform = null, Vector3? thePosition = null, bool overrideScale = false) => Instantiate(path, theTransform, thePosition, overrideScale).GetComponent<T>();

    public static GameObject Instantiate(string path, Transform theTransform = null, Vector3? thePosition = null, bool overrideScale = false)
    {
        try
        {
            GameObject objectToReturn = GameObject.Instantiate(Resources.Load(path) as GameObject);
            if (thePosition != null)
            {
                Vector3 newPosition = (Vector3)thePosition;
                objectToReturn.transform.position = newPosition;

            }
            objectToReturn.transform.SetParent(theTransform);
            if (!overrideScale) objectToReturn.transform.localScale = Vector3.one;
            return objectToReturn;
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// Helper method to load any scene.
    /// </summary>
    public static void LoadScene(string sceneName, Action onLoad = null)
    {
        SceneManager.LoadScene(sceneName);

        void onChangeMethod(Scene currentScene, Scene nextScene)
        {
            onLoad?.Invoke();
            SceneManager.activeSceneChanged -= onChangeMethod;
        }

        SceneManager.activeSceneChanged += onChangeMethod;
    }

    public static Color HexToRGB(string hex)
    {
        hex = hex.Replace("0x", "");
        hex = hex.Replace("#", "");
        byte a = 255;
        byte r = byte.Parse(hex.Substring(0, 2), System.Globalization.NumberStyles.HexNumber);
        byte g = byte.Parse(hex.Substring(2, 2), System.Globalization.NumberStyles.HexNumber);
        byte b = byte.Parse(hex.Substring(4, 2), System.Globalization.NumberStyles.HexNumber);

        if (hex.Length == 8)
        {
            a = byte.Parse(hex.Substring(6, 2), System.Globalization.NumberStyles.HexNumber);
        }
        return new Color32(r, g, b, a);
    }

    Coroutine singleTextTimerHolder = null;
    public static void CreateTimerSingleTextFromSeconds(Text timerText, int TotalTimer, Action OnTimerEnd = null, int timeRemaining = 0, Action OnLessTimer = null)
    {
        instance.StopCoroutine(startTimersingleText());
        if (instance.singleTextTimerHolder != null) instance.StopCoroutine(instance.singleTextTimerHolder);

        instance.singleTextTimerHolder = instance.StartCoroutine(startTimersingleText());
        IEnumerator startTimersingleText()
        {
            do
            {
                var time = TimeSpan.FromSeconds(TotalTimer);
                string currentTime = string.Format("{0:00}{1:00}{2:00}", time.Hours, time.Minutes, time.Seconds);
                timerText.text = currentTime[0].ToString() + currentTime[1].ToString() + ":" + currentTime[2].ToString() + currentTime[3].ToString() + ":" + currentTime[4].ToString() + currentTime[5].ToString();
                TotalTimer--;
                yield return new WaitForSecondsRealtime(1f);
                if (TotalTimer == timeRemaining)
                {
                    if (OnLessTimer != null) OnLessTimer();
                }
                if (TotalTimer == 0)
                {
                    if (OnTimerEnd != null) OnTimerEnd();
                    instance.StopCoroutine(startTimersingleText());
                }
            } while (TotalTimer >= 0);

        }
    }

    Coroutine customTextTimerHolder = null;
    public static void CustomTextTimer(Text timerText, int totalTime, Action onTimerEnd = null, Func<bool> cancelCondition = null, Action onCancelCondition = null)
    {
        instance.StopCoroutine(startTimerCustomText());
        if (instance.customTextTimerHolder != null) instance.StopCoroutine(instance.customTextTimerHolder);

        instance.customTextTimerHolder = instance.StartCoroutine(startTimerCustomText());
        IEnumerator startTimerCustomText()
        {
            do
            {
                int seconds = totalTime % 60;
                if (cancelCondition != null && cancelCondition())
                {
                    if (onCancelCondition != null) onCancelCondition();
                    instance.StopCoroutine(startTimerCustomText());
                    yield break;
                }
                totalTime--;
                if (totalTime <= 1) timerText.text = "You’ve " + totalTime + " second to play your first move";
                else timerText.text = "You’ve " + totalTime + " seconds to play your first move";
                yield return new WaitForSecondsRealtime(1f);
                if (totalTime == 0)
                {
                    if (onTimerEnd != null) onTimerEnd();
                    instance.StopCoroutine(startTimerCustomText());
                }
            } while (totalTime >= 0);

        }
    }


    Coroutine singleTextTimerFromMillisecondsHolder = null;
    public static void CreateTimerSingleTextFromMilliseconds(Text timerText, int timeLeftInMilliseconds, Action OnTimerEnd = null, int warningTimerInMilliseconds = 0, Action OnLessTimer = null)
    {
        instance.StopCoroutine(startTimer());
        if (instance.singleTextTimerFromMillisecondsHolder != null) instance.StopCoroutine(instance.singleTextTimerFromMillisecondsHolder);

        instance.singleTextTimerFromMillisecondsHolder = instance.StartCoroutine(startTimer());
        IEnumerator startTimer()
        {
            double initialMilliseconds = instance.GetTotalMilliseconds();
            double timeLeft = 0f;
            do
            {
                yield return new WaitForSeconds(0.01f);

                timeLeft = timeLeftInMilliseconds - (instance.GetTotalMilliseconds() - initialMilliseconds);

                string outputTime = string.Empty;
                if (timeLeft <= 0)
                {
                    timeLeft = 0;
                    if (OnTimerEnd != null) OnTimerEnd();
                }
                if ((int)(timeLeft / 1000) == (int)(warningTimerInMilliseconds / 1000))
                {
                    //DebugMessage.Log("Play Sound");
                    if (OnLessTimer != null) OnLessTimer();
                }
                if (timeLeft <= warningTimerInMilliseconds)
                {
                    TimeSpan t = TimeSpan.FromMilliseconds(timeLeft);
                    outputTime = string.Format("{0:D2}:{1:D2}:{2:D2}", t.Minutes, t.Seconds, t.Milliseconds.ToString().Substring(0, 1));
                }
                else
                {

                    TimeSpan t = TimeSpan.FromMilliseconds(timeLeft);
                    outputTime = string.Format("{0:D2}:{1:D2}", t.Minutes, t.Seconds);
                }
                timerText.text = outputTime;
            }
            while (timeLeft > 0);
        }
    }

    public double GetTotalMilliseconds()
    {
        double millisecondsInHours = DateTime.Now.Hour * 60 * 60 * 1000;
        double millisecondsInMinutes = DateTime.Now.Minute * 60 * 1000;
        double millisecondsInSeconds = DateTime.Now.Second * 1000;
        return millisecondsInHours + millisecondsInMinutes + millisecondsInSeconds + DateTime.Now.Millisecond;
    }

    //time must be in date time(HH:MM) format there must be a space between date and time
    public static string ConvertTimeTo12HourFormat(string time)
    {
        string correctedTime;

        string[] splitTime = time.Split(" ");
        correctedTime = splitTime[1].Split(":")[0] + ":" + splitTime[1].Split(":")[1] + " " + splitTime[2];

        return correctedTime;
    }

    //date will be in dd-mm-yyyy format or dd/mm/yyyy format
    public static string CorrectedDateFormat(string date)
    {
        string correctedDate = string.Empty;

        if (date.Contains("-"))
        {
            string[] splitDate = date.Split("-");
            correctedDate = splitDate[0].ToString() + "/" + splitDate[1].ToString() + "/" + splitDate[2].ToString();

            return correctedDate;
        }
        else return date;

    }

	//To save the neccessary data whenever user logout from the app
	public static void ClearPlayerPrefs()
	{
		GameLibrary.keysToBeDeleted.ForEach((key) =>
		{
			if (PlayerPrefs.HasKey(key)) PlayerPrefs.DeleteKey(key);
		});
	}

	public static string GetApplicationRootFolderName()
    {
        string[] dataPathFolders = Application.dataPath.Split('/');
        return dataPathFolders[dataPathFolders.Length - 2];
    }

    public static event Action<GameLanguage> onLanguageUpdate;

    public static void ChangeLanguage()
    {
        onLanguageUpdate?.Invoke(PlayerState.gameLanguage);
    }
}

public class MessageActionData
{
    public string primaryButtonName;
    public string secondaryButtonName;

    public UnityEngine.Events.UnityAction primaryAction;
    public UnityEngine.Events.UnityAction secondaryAction;

    public bool InUse
    {
        get
        {
            return !string.IsNullOrEmpty(primaryButtonName) || primaryButtonName != null;
        }
    }

    public MessageActionData(string primaryButtonName = "continue", string secondaryButtonName = "cancel", UnityEngine.Events.UnityAction primaryAction = null, UnityEngine.Events.UnityAction secondaryAction = null)
    {
        this.primaryButtonName = primaryButtonName;
        this.secondaryButtonName = secondaryButtonName;

        if (primaryAction != null) this.primaryAction = primaryAction;
        if (secondaryAction != null) this.secondaryAction = secondaryAction;
    }
}

class BypassCertificate : CertificateHandler
{
    protected override bool ValidateCertificate(byte[] certificateData)
    {
        return true;
    }
}

public static class NetworkIssueManager
{
    public static void Resolve()
    {
        HelperUtil.ShowLoading();

        HelperUtil.instance.StartCoroutine(ResolvingCoroutine());
        IEnumerator ResolvingCoroutine()
        {
            yield break;
        }
    }
}

public static class InternetConnection
{
    //Settings
    public static float refreshRateInSeconds = 2f;

    public static event Action OnConnected;
    public static event Action OnDisconneted;

    //Other fields.
    private static bool isConnected;
    private static MonoBehaviour monoBehaviourInstance;

    public static void Init(MonoBehaviour theMonoBehaviour)
    {
        monoBehaviourInstance = theMonoBehaviour;
        InternetCheckIterativeBlock();
    }

    private static void InternetCheckIterativeBlock()
    {
        monoBehaviourInstance.StartCoroutine(CheckInternetConnection());
        IEnumerator CheckInternetConnection()
        {
            while (monoBehaviourInstance != null)
            {
                bool lastConnectionStatus = isConnected;
                //DebugMessage.Log("Connection Status::: " + lastConnectionStatus);
                const string echoServer = "https://www.google.com/";
                using (var request = UnityEngine.Networking.UnityWebRequest.Head(echoServer))
                {
                    request.timeout = 5;
                    yield return request.SendWebRequest();
                    isConnected = request.result != UnityWebRequest.Result.ConnectionError && request.result != UnityWebRequest.Result.ProtocolError && request.responseCode == 200;

                    if (isConnected != lastConnectionStatus)
                    {
                        if (isConnected)
                            OnConnected?.Invoke();
                        else
                            OnDisconneted?.Invoke();
                    }
                }
                //yield return new WaitForSeconds(refreshRateInSeconds);
                yield return new WaitForSecondsRealtime(refreshRateInSeconds);
            }
        }
    }
}

public static class HelperExtension
{
    public static void SetSprite(this Image playerProfileImage, string url)
    {
        HelperUtil.SetTexture(url, (texture) =>
        {
            var aspectRatioFitter = playerProfileImage.GetComponent<AspectRatioFitter>();

            Texture2D convertedTexture = (Texture2D)texture;

            if (aspectRatioFitter)
            {
                aspectRatioFitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
                if (convertedTexture.width == convertedTexture.height) aspectRatioFitter.aspectRatio = 0.1f;
                else aspectRatioFitter.aspectRatio = (float)convertedTexture.width / (float)convertedTexture.height;
            }

            //playerProfileImage.sprite = Sprite.Create(convertedTexture, new Rect(0.0f, 0.0f, convertedTexture.width, convertedTexture.height), new Vector2(0.5f, 0.5f)); //original
            playerProfileImage.sprite = Sprite.Create(convertedTexture, new Rect(0.0f, 0.0f, convertedTexture.width, convertedTexture.height), new Vector2(0.5f, 0.5f), 16f, 0, SpriteMeshType.FullRect); //updated
        });
    }

    public static long TotalSeconds(this DateTime theDateTime)
    {
        DateTime epoch = new DateTime(2000, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        TimeSpan span = theDateTime.ToUniversalTime() - epoch;
        return (long)span.TotalSeconds;
    }
}

public static class RegexUtil
{
    public const string EmailRegex = @"\A(?:[A-Za-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\.)+[a-z0-9](?:[a-z0-9-]*[a-z0-9])?)\Z";
    public const string CountryCodeRegex = @"/^(\+?\d{1,3}|\d{1,4})$/";
    public const string PasswordRegex = @"^(?=.*[A-Z])(?=.*[a-z])(?=.*\d)(?=.*[#?!@$%&*])[A-Za-z\d#?!@$%&*]+$";

    public static bool IsEmail(string email)
    {
        return System.Text.RegularExpressions.Regex.IsMatch(email, EmailRegex);
    }

    public static bool IsPassword(string password)
    {
        return System.Text.RegularExpressions.Regex.IsMatch(password, PasswordRegex);
    }

}

public static class ResolutionChecker
{
    public static float ScreenResolution()
    {
        return (float)Screen.width / (float)Screen.height;
    }
}