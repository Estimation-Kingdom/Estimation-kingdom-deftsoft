using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MainMenuSettings : MonoBehaviour
{
	[SerializeField] private Slider backgroundSlider;
	[SerializeField] private Slider SoundEffectSlider;

	[SerializeField] private GameObject LeftToggle;
	[SerializeField] private GameObject RightToggle;

	[SerializeField] private GameObject CardLeftToggle;
	[SerializeField] private GameObject CardRightToggle;
	private void OnEnable()
	{
		backgroundSlider.value = Settings.BackgroundVolume;
		SoundEffectSlider.value = Settings.EffectsVolume;

		backgroundSlider.onValueChanged.AddListener(OnBackgroundVolumeChange);
		SoundEffectSlider.onValueChanged.AddListener(OnSoundVolumeChange);

		if (Settings.IsSoundActive)
		{
			LeftToggle.SetActive(true);
			RightToggle.SetActive(false);
		}
		else
		{
			LeftToggle.SetActive(false);
			RightToggle.SetActive(true);
		}

		if(CardArrangement.instance.GetIsAscendingOrder())
		{
			CardLeftToggle.SetActive(true);
			CardRightToggle.SetActive(false);
		}
		else
		{
			CardLeftToggle.SetActive(false);
			CardRightToggle.SetActive(true);
		}
	}

	private void OnBackgroundVolumeChange(float volume)
	{
		AudioManager.instance.backGroundAudioSource.volume = volume;
		Settings.BackgroundVolume = volume;

		backgroundSlider.value = Settings.BackgroundVolume;
	}

	private void OnSoundVolumeChange(float volume)
	{
		AudioManager.instance.effectsAudioSource.volume = volume;
		Settings.EffectsVolume = volume;

		SoundEffectSlider.value = Settings.EffectsVolume;
	}
}
