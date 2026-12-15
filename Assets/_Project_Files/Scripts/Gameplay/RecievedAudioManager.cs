using CustomWebSocketSharp.Net;
using UnityEngine;
using System;
using System.Collections.Generic;
using System.Collections;

public class RecievedAudioManager : MonoBehaviour
{
	public AudioSource audioSource; // Reference to the AudioSource

	public List<Audio> audios;

	void OnEnable()
	{
		GameManager.OnGetAudio += GetAudioClip;
	}

	void OnDisable()
	{
		GameManager.OnGetAudio -= GetAudioClip;
	}

	private void PlayClip(AudioClip clip)
	{
		if (audioSource != null && clip != null)
		{
			audioSource.clip = clip;
			audioSource.Play();
		}
		else
		{
			Debug.LogWarning("AudioSource or AudioClip is missing.");
		}
	}

	private void GetAudioClip(string audioClip)
	{
		Audio audio = audios.Find(x => x.audioId == audioClip);

		PlayClip(audio.audioClips);

		StartCoroutine(CheckAudioSouce());
	}

	private IEnumerator CheckAudioSouce()
	{
		while(audioSource.isPlaying)
		{
			yield return null;
		}

		onComplete();
	}

	void onComplete()
	{
		foreach (var item in GameManager.Instance.players)
		{
			item.sound.gameObject.SetActive(false);
		}
	}
}

[Serializable]
public class Audio
{
	public string audioId;
	public AudioClip audioClips;
}

