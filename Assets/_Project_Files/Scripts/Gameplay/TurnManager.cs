using System;
using System.Collections;
using System.Collections.Generic;
using TurnManagerExclusives;
using UnityEngine;
using UnityEngine.UI;

public class TurnManager : MonoBehaviour
{
    public static TurnManager instance;

    [SerializeField] private List<PlayerData> playerData = new List<PlayerData>();
    private Dictionary<CurrentTurn, PlayerData> playerDataDictionary = new Dictionary<CurrentTurn, PlayerData>();

    private CurrentTurn currentTurn = CurrentTurn.none;
    private CurrentTurn lastTurn = CurrentTurn.none;

    private float time;
    private float fillAmount;

    private DateTime timerStartTime;
    private DateTime pauseTime;
    private TimeSpan totalPauseTime;

    private Color defaultColor = Color.white;

    public float imageBorderFillamountStartLimit = 0.926f;
    public float imageBorderFillamountEndLimit = 0.075f;

    private Coroutine timerCoroutine = null;

    private bool stopTurn = false;
    private bool pauseTimer = false;

    private void Awake()
    {
        if (instance == null) instance = this;
    }

    private void Start()
    {
        InitPlayerDictioanry();
    }

    private void InitPlayerDictioanry()
    {
        for (int i = 0; i < playerData.Count; i++) playerDataDictionary.Add(playerData[i].playerTurn, playerData[i]);
    }

    public void StartTurn(CurrentTurn turn, float turnStartTime, float totalTime, Action onComplete = null)
    {
        currentTurn = turn;
        lastTurn = currentTurn;

        time = Mathf.FloorToInt(turnStartTime);
        fillAmount = turnStartTime;

        stopTurn = false;

		/*AudioManager.instance.GameSoundAudioSource("Timer", true);
		Debug.Log("ABC This is where the ticker started");*/
        IEnumerator Timer()
        {
            PlayerData playerData = playerDataDictionary[currentTurn];

            timerStartTime = DateTime.UtcNow;
            while (time >= 0)
            {
                if (stopTurn) yield break;

                yield return new WaitForSeconds(0.1f);

                var timeDifference = (DateTime.UtcNow - timerStartTime) - totalPauseTime;
                var millisecondsDifference = timeDifference.TotalMilliseconds;

                fillAmount = (float)(turnStartTime - millisecondsDifference / 1000);
                var timerValue = fillAmount / totalTime;

                playerData.timerImage.fillAmount = Mathf.Lerp(imageBorderFillamountStartLimit, imageBorderFillamountEndLimit, 1 - timerValue);

                // Determine the color based on completion percentage

                /*if (timerValue < 0.3f && timerValue > 0f)
                {
                    AudioManager.instance.GameSoundAudioSource("Timer", true);
                }*/

                if (timerValue>= 0.3f)
                {
                    playerData.timerImage.color = Color.green;
                    
                }
                //AudioManager.instance.GameSoundAudioSource("Timer", true);
                else if (timerValue < 0.35f && timerValue >= 0.15f)
                {
                    AudioManager.instance.GameSoundAudioSource("Timer", true);
                    playerData.timerImage.color = Color.yellow;                                      
                    //Debug.Log("ABC This is where the ticker started");
                }
                else if (timerValue < 0.15f)
                {
                    //AudioManager.instance.GameSoundAudioSource("Timer", true);
                    playerData.timerImage.color = Color.red;                   
                }

                time = Mathf.FloorToInt(fillAmount);

				#region ---- Old One ----
				/*if (time < 0)
                {
                    Invoke("AudioKillDelayer", 1f);
                    onComplete?.Invoke();
                    
                    //AudioManager.instance.gameSoundAudioSource.Stop();
                    
                }*/
				#endregion ---- Old One ----
				if (time < 0 && !GameManager.Instance.turnCompleted)
				{
					GameManager.Instance.turnCompleted = true; // Prevent any card play after this
					Invoke("AudioKillDelayer", 1f);
					onComplete?.Invoke();
				}
			}
		}

		GameManager.Instance.turnCompleted = false;
		timerCoroutine = StartCoroutine(Timer());

    }
    public void AudioKillDelayer()
    {
        AudioManager.instance.gameSoundAudioSource.Stop();
    }


    public void StopTurn()
    {
        stopTurn = true;

        if (lastTurn != CurrentTurn.none) playerDataDictionary[lastTurn].StopTurn();
        totalPauseTime = TimeSpan.Zero;
        if (timerCoroutine != null)
        {

            var players = GameManager.Instance.GetPlayerList();
            foreach (var player in players)
            {
                player.border.color = defaultColor;
            }
            AudioManager.instance.gameSoundAudioSource.Stop();
            //Debug.Log("ABC This is where the ticker stopped");
            StopCoroutine(timerCoroutine);
            timerCoroutine = null;
        }
    }

    public void PauseTimer()
    {
        if (!pauseTimer)
        {
            Time.timeScale = 0f;

            if (timerCoroutine != null) pauseTime = DateTime.UtcNow;
        }
        pauseTimer = !pauseTimer;
    }

    public void ResumeTimer()
    {
        if (pauseTimer)
        {
            Time.timeScale = 1f;

            if (timerCoroutine != null) totalPauseTime = (DateTime.UtcNow - pauseTime) + totalPauseTime;
        }
        pauseTimer = !pauseTimer;
    }
}

namespace TurnManagerExclusives
{
    [Serializable]
    public struct PlayerData
    {
        public CurrentTurn playerTurn;
        public Image timerImage;

        public void StopTurn()
        {
            timerImage.fillAmount = 1;
        }
    }
}
