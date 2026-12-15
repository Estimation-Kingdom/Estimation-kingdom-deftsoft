using System.Threading;
using UnityEngine;
using UnityEngine.UI;

public class AudioManager : MonoBehaviour
{
	#region VARIABLES

	public static AudioManager instance { get; private set; }

	public AudioSource backGroundAudioSource;
	public AudioSource effectsAudioSource;
	public AudioSource gameSoundAudioSource;
	public AudioClip brokenGlassSource;
	public AudioClip newTimerSoundSource;
	


	[SerializeField] private Button Audio_On_LeftToggle;
	[SerializeField] private Button Audio_Off_RightToggle;
	[SerializeField] private Button Menu_Audio_On_LeftToggle;
	[SerializeField] private Button Menu_Audio_Off_RightToggle;

	private bool isSoundPaused = false;

	#endregion

	#region ----- Initializaion -----

	private void Awake()
	{
		if (instance == null)
		{
			instance = this;
			DontDestroyOnLoad(this.gameObject);
		}
		else Destroy(this.gameObject);
	}

	private void Start()
	{
		backGroundAudioSource.volume = Settings.BackgroundVolume;
		effectsAudioSource.volume = Settings.EffectsVolume;
		SetBackGroundAudioSource(AudioClipName.Background, true);
		gameSoundAudioSource.Stop();
		
	}
	#endregion ----- Initializaion -----

	#region SET_METHODS

	//handling background sounds
	public void InspectorBasedSetEffectsAudioSource() => SetEffectsAudioSource(AudioClipName.ButtonClick, false);

	public void SetBackGroundAudioSource(string audioName, bool setLoop = false) => PlayAudioBySource(backGroundAudioSource, audioName, setLoop);

	//handling effects like button click, game won,lose or draw sounds
	public void SetEffectsAudioSource(string audioName, bool setLoop = false) => PlayAudioBySource(effectsAudioSource, audioName, setLoop);

	public void GameSoundAudioSource(string audioName, bool setLoop = false) => PlayAudioBySource(gameSoundAudioSource, audioName, setLoop);
	public void SetButtonSound()
	{
		SetEffectsAudioSource(AudioClipName.ButtonClick, false);
	}

	//handling card distribution sounds

	private void PlayAudioBySource(AudioSource source, string audioName, bool setLoop = false)
	{
		AudioClip audioClip = HelperUtil.GameLibrary.GetAudioClip(audioName);
		source.loop = setLoop;
		source.clip = audioClip;
		if (Settings.IsSoundActive) source.Play();
	}

    public void PlayEndTimer(bool setLoop = false)
    {
		AudioClip audioClip = brokenGlassSource;
        gameSoundAudioSource.loop = setLoop;
        gameSoundAudioSource.clip = audioClip;
        if (Settings.IsSoundActive) gameSoundAudioSource.Play();
    }

    #endregion

    #region -------- OnToggleAudioSource ----------

    public void OnToggleAudioSource()
	{
		bool isSoundEnabled = Settings.IsSoundActive ? true : false;
		Settings.IsSoundActive = isSoundEnabled;
		if(isSoundEnabled)
		{
			Debug.Log("Disabling Sound ::: " + isSoundEnabled);
			Settings.IsSoundActive = false;
			backGroundAudioSource.Stop();
			gameSoundAudioSource.Stop();
		}
		else
		{
			Debug.Log("Enabling Sound ::: " + isSoundEnabled);
			Settings.IsSoundActive = true;
			backGroundAudioSource.Play();	
			if(GameInfo.gameScene == GameScene.UI_Scene)
			{
				gameSoundAudioSource.Play();
			}
			InspectorBasedSetEffectsAudioSource();
		}
	}
	#endregion -------- OnToggleAudioSource ----------

	#region STOP_METHODS

	public void StopBackgroundAudioSource(bool emptyClip = false)
	{
		backGroundAudioSource.Stop();

		if (emptyClip) backGroundAudioSource.clip = null;
	}

	public void StopEffectsAudioSource() => effectsAudioSource.Stop();

	#endregion

	#region SOUND_TOGGLE_METHODS

	public void OnSoundToggleChange(bool value)
	{
		if (value)
		{
			backGroundAudioSource.UnPause();
			effectsAudioSource.Play();
		}
		else
		{
			//backGroundAudioSource.Stop();
			backGroundAudioSource.Pause();
			effectsAudioSource.Stop();
		}
	}

	public void Reset()
	{
		Settings.IsSoundActive = true;
		Settings.BackgroundVolume = 1f;
		Settings.EffectsVolume = 1f;
		Settings.MovementVolume = 1f;

		backGroundAudioSource.volume = 1f;
		effectsAudioSource.volume = 1f;

		backGroundAudioSource.UnPause();
		OnSoundToggleChange(true);
	}

	#endregion
	
	#region VOLUME_METHODS

	public void OnBackgroundVolumeChange(float volume)
	{
		backGroundAudioSource.volume = volume;
		Settings.BackgroundVolume = volume;

		UIManager.Instance.GetSlider(UI_Library.Slider, UI_Library.Bg_Slider_Path).value = Settings.BackgroundVolume;
		//UIManager.Instance.GetSlider(UI_Library.Slider, UI_Library.Menu_BGSound_Slider_Path).value = Settings.BackgroundVolume;
	}


	public void OnEffectsVolumeChange(float volume)
	{
		effectsAudioSource.volume = volume;
		gameSoundAudioSource.volume = volume;
		Settings.EffectsVolume = volume;

		UIManager.Instance.GetSlider(UI_Library.Slider, UI_Library.Slider_Path).value = Settings.EffectsVolume;
		//UIManager.Instance.GetSlider(UI_Library.Slider, UI_Library.Menu_SoundEffects_Slider_Path).value = Settings.EffectsVolume;
	}

	#endregion

}