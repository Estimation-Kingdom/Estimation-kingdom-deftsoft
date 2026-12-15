using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SendAcrionManager : MonoBehaviour
{
    public List<Actions> action; // Reference to the audio clip

    public string actionId;

    public string playerId;

    public Button sendButton;

    public GameObject validationText;
    

    private void OnEnable()
    {
        bool anyActiveButton = false;
        bool firstProduct = true;
        UnSelectAllButtons();
        GameManager.Instance.GettingCorrectActionCount();

		for (int i = 0; i < action.Count; i++)
        {
            var giftItem = PlayerState.shopData.Find((item) => item.name == action[i].actionId);
            action[i].selectGiftButton.gameObject.SetActive(giftItem.isPurchase);

            if (giftItem.isPurchase)
            {
                if (firstProduct)
                {
                    actionId = action[i].actionId;
					action[i].selectGiftButton.GetComponent<Image>().sprite = action[i].selectedSprite;
					firstProduct = false;
                }
                anyActiveButton = true;
            }
            
        }

        validationText.gameObject.SetActive(!anyActiveButton);
        sendButton.gameObject.SetActive(anyActiveButton);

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
    public void RemovingListeners()
    {
        sendButton.onClick.RemoveListener(NotifyAudioManager);
        if(SessionManager.Instance !=null)
        {
            SessionManager.Instance.GetShopInfo();
        }
        /*if(GameManager.Instance !=null)
        {
            GameManager.Instance.GettingGiftCountInString();
        }*/
        if(UI_Handler.Instance!=null)
        {
            UI_Handler.Instance.GettingAccurateGiftCount();
            UI_Handler.Instance.GettingAccurateActionCount();
            UI_Handler.Instance.GettingAccurateAudioCount();
            Debug.Log("zaa zaa accurate gift count was got");
        }
    }

    private void NotifyAudioManager()
    {
        Debug.Log("Gift Id" + actionId);

        Dictionary<string, object> chatParams = new Dictionary<string, object>
            {
                {"matchId",GameInfo.matchID },
                {"message",actionId },
                {"type", "gift" },
                {"userId", playerId}
            };

        SessionManager.Instance.SendAction(chatParams, (response, responseCode) =>
        {
            Debug.Log("zaazaa Send Action response::::" + response);
            if (SessionManager.Instance != null)
            {
                SessionManager.Instance.GetShopInfo();
            }
            /*if (GameManager.Instance != null)
            {
                GameManager.Instance.GettingGiftCountInString();
            }*/
            if (UI_Handler.Instance != null)
            {
                UI_Handler.Instance.GettingAccurateGiftCount();
                UI_Handler.Instance.GettingAccurateActionCount();
                UI_Handler.Instance.GettingAccurateAudioCount();

                Debug.Log("zaa zaa accurate gift count was got");
            }

        }, (errorResponse, errorCode) =>
        {
            Debug.Log("error response::::" + errorResponse);
        });

    }

    private void AddIdToButtons()
    {
        foreach (Actions cl in action)
        {
            cl.selectGiftButton.onClick.AddListener(() =>
            {
                actionId = cl.actionId;
                UnSelectAllButtons();

				cl.selectGiftButton.GetComponent<Image>().sprite = cl.selectedSprite;
            });
        }
    }

	void UnSelectAllButtons()
	{
		foreach (Actions cl in action)
		{
			cl.selectGiftButton.GetComponent<Image>().sprite = cl.unSelectedSprite;
		}
	}
    private void OnDisable()
    {
        RemovingListeners();
    }
}


[Serializable]
public class Actions
{
    public string actionId;
    public Button selectGiftButton;
    public Sprite selectedSprite;
    public Sprite unSelectedSprite;
}