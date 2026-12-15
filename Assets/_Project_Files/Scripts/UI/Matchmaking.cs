using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Matchmaking : MonoBehaviour
{
    #region Instance

    public static Matchmaking instance;
    private void Awake()
    {
        if (instance == null)
            instance = this;
    }

    #endregion

    [Header("Player Refs")]
    public List<Image> matchmakingPlayersImages = new List<Image>();
    public List<Text> matchmakingPlayersNames = new List<Text>();
    public Sprite defaultSprite;

    public Text timerText;
    public GameObject informationPanel;
    public GameObject mainMenuPanel;
    public GameObject loginPanel;

    public bool isMatchMakingScreen;

    private void Start()
    {
        UIManager.Instance.SetButtonListener(UI_Library.Button, UI_Library.MMCancel_Yes_button_Path, () =>
        {
            //cancel the matchmaking
            SocketController.instance.Emit(SocketSystem.SelfExit_SE);
            Debug.Log("Cancelled the matchmaking");
        });

	}

	private void OnApplicationQuit()
	{
		SocketController.instance.Emit(SocketSystem.SelfExit_SE);
	}


	private void OnEnable()
    {
        isMatchMakingScreen = true;
        UIManager.Instance.IsRoomJoined = true;
	}

    private void OnDisable()
    {
        isMatchMakingScreen = false;
		UIManager.Instance.IsRoomJoined = false;
        timerText.text = "";
		TimerUtility.StopTimer("MatchMakingTimer");

        for (int i = 0; i < matchmakingPlayersImages.Count; i++)
        {
            matchmakingPlayersImages[i].sprite = defaultSprite;
        }

        for (int i = 0; i < matchmakingPlayersNames.Count; i++)
        {
            matchmakingPlayersNames[i].text = "...";
        }
    }
}
