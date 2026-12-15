using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SendSelectedGift : MonoBehaviour
{
	public List<Gift> gift; // Reference to the audio clip

	public string giftId;

	public string playerId;

	public Button sendButton;

	public GameObject validationText;

	private void OnEnable()
	{

		if(SessionManager.Instance!=null)
		{
            SessionManager.Instance.GetShopInfo();
        }
		GameManager.Instance.GettingCorrectGiftCount();
		
		bool firstProduct = true;
		bool anyButtonActive = false;
		UnSelectAllButtons();
		for (int i = 0; i < gift.Count; i++)
		{
			var giftItem = PlayerState.shopData.Find((item) => item.name == gift[i].giftId);
			var giftCount = PlayerState.shopData.Find((item) => item.count == gift[i].giftCount);
			gift[i].selectGiftButton.gameObject.SetActive(giftItem.isPurchase);
            Debug.Log("LMNO" + giftItem.name + " has Count "+giftCount);

            if (giftItem.isPurchase)
			{
				if (firstProduct)
				{
					giftId = gift[i].giftId;
					gift[i].selectGiftButton.GetComponent<Image>().sprite = gift[i].selectedSprite;
					firstProduct = false;
				}
				anyButtonActive = true;
			}
            else
            {
                Debug.Log("LMNO" + giftItem.name + " isn't purchased");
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
	public void RemovingAllListeners()
	{
		sendButton.onClick.RemoveListener(NotifyAudioManager);
	}

	private void NotifyAudioManager()
	{
		Debug.Log("Gift Id" + giftId);

		Dictionary<string, object> chatParams = new Dictionary<string, object>
			{
				{"matchId",GameInfo.matchID },
				{"message",giftId },
				{"type", "gift" },
				{"userId", playerId}
			};

		SessionManager.Instance.SendAction(chatParams, (response, responseCode) =>
		{
			Debug.Log("zoozoo Send Action response::::" + response);

		}, (errorResponse, errorCode) =>
		{
			Debug.Log("error response::::" + errorResponse);
		});
	}

	private void AddIdToButtons()
	{
		foreach (Gift cl in gift)
		{
			cl.selectGiftButton.onClick.AddListener(() =>
			{
				giftId = cl.giftId;
				UnSelectAllButtons();
				cl.selectGiftButton.GetComponent<Image>().sprite = cl.selectedSprite;
			});
		}
	}

	void UnSelectAllButtons()
	{
		foreach (Gift cl in gift)
		{
			cl.selectGiftButton.GetComponent<Image>().sprite = cl.unSelectedSprite;
		}
	}
    private void OnDisable()
    {
        RemovingAllListeners();
    }
}

[Serializable]
public class Gift
{
	public string giftId;
	public Button selectGiftButton;
	public Sprite selectedSprite;
	public Sprite unSelectedSprite;
	public int giftCount;
}
