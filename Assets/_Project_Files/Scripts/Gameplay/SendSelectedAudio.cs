using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SendSelectedAudio : MonoBehaviour
{
	public List<AudioClips> audioClips; // Reference to the audio clip

	public string audioId;

	private string playerId;

	public Button sendButton;

	public Sprite selected;
	public Sprite unSelected;

	public GameObject validationText;

	private void OnEnable()
	{
		bool firstProduct = true;
		bool anyButtonActive = false;
		GameManager.Instance.GettingCorrectAudioAmount();
		UnSelectAllButtons();
		for (int i = 0; i < audioClips.Count; i++)
		{
			var giftItem = PlayerState.shopData.Find((item) => item.name == audioClips[i].audioId);
			audioClips[i].selectAudioButton.gameObject.SetActive(giftItem.isPurchase);

			if (giftItem.isPurchase)
			{
				if (firstProduct)
				{
					audioId = audioClips[i].audioId;
					audioClips[i].selectAudioButton.GetComponent<Image>().sprite = selected;
					firstProduct = false;
				}
				anyButtonActive = true;
			}
		}

		validationText.gameObject.SetActive(!anyButtonActive);
		sendButton.gameObject.SetActive(anyButtonActive);


		AddIdToButtons();
		if (sendButton != null)
		{
			sendButton.onClick.AddListener(NotifyAudioManager);
		}
		else
		{
			Debug.LogError("Button component is missing on this GameObject.");
		}
	}

	public void PlayerId(Player player)
	{
		playerId = player.id;
	}
	public void RemoveAllListeners()
	{
        sendButton.onClick.RemoveListener(NotifyAudioManager);
    }

	private void NotifyAudioManager()
	{
		Debug.Log("Audio Id" + audioId);

		Dictionary<string, object> chatParams = new Dictionary<string, object>
			{
				{"matchId",GameInfo.matchID },
				{"message",audioId },
				{"type", "audio" },
				{"userId", playerId }
			};

		SessionManager.Instance.SendAction(chatParams, (response, responseCode) =>
		{
			Debug.Log("Send Action response::::" + response);

		}, (errorResponse, errorCode) =>
		{
			Debug.Log("error response::::" + errorResponse);
		});
		SessionManager.Instance.GetShopInfo();
	}

	private void AddIdToButtons()
	{
		foreach (AudioClips cl in audioClips)
		{
			cl.selectAudioButton.onClick.AddListener(() =>
			{
				audioId = cl.audioId;
				UnSelectAllButtons();
				cl.selectAudioButton.GetComponent<Image>().sprite = selected;
			});
		}
	}

	void UnSelectAllButtons()
	{
		foreach (AudioClips cl in audioClips)
		{
			cl.selectAudioButton.GetComponent<Image>().sprite = unSelected;
		}
	}
    private void OnDisable()
    {
        RemoveAllListeners();
    }
}

[Serializable]
public class AudioClips
{
	public string audioId;
	public AudioClips audioClip;
	public Button selectAudioButton;
}

