using apiResponses;
using GoogleMobileAds.Api;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CardSkinSelectionManager : MonoBehaviour
{
	public List<CardInfo> cardInfos = new List<CardInfo>();

	public Image defaultCard;

	// Start is called before the first frame update
	

	public void SelectCardSkin(CardInfo info)
	{
		var shopInfo = PlayerState.shopData.Find((shop) => shop.name == info.CardSkinName);

		if (shopInfo != null && shopInfo.isPurchase)
		{
			ResetCardSkin();
			
			//Selecting a card here
			//info.CardThumbBtn.interactable = false; 
			PlayerPrefs.SetString("ActiveCardSkin", info.CardSkinName);
			PlayerState.cardSkinId = info.CardSkinName;
			GlobalVariables.cardSkin = info.CardSkinName;
			info.CardHolderBG.GetComponent<Image>().sprite = HelperUtil.GameLibrary.GetSprite("CardSelectedBG");		
		}
	}

	private void ResetCardSkin()
	{
		PlayerPrefs.DeleteKey("ActiveCardSkin");
		foreach (var item in cardInfos)
		{

			item.CardHolderBG.GetComponent<Image>().sprite = HelperUtil.GameLibrary.GetSprite("CardUnSelectedBG");
			item.CardThumbBtn.interactable = true;
		}

		defaultCard.GetComponent<Image>().sprite = HelperUtil.GameLibrary.GetSprite("CardUnSelectedBG");
	}

	void OnEnable()
	{
		foreach (var item in cardInfos)
		{
			//item.CardBtn.onClick.AddListener(() => OnBuyButtonCLickListner(item));
			item.CardThumbBtn.onClick.AddListener(() => SelectCardSkin(item));

			if (PlayerPrefs.HasKey("ActiveCardSkin"))
			{
				if (PlayerPrefs.GetString("ActiveCardSkin") == item.CardSkinName)
				{
					SelectCardSkin(item);
				}
			}

		}

		if (PlayerPrefs.GetString("ActiveCardSkin") == string.Empty)
		{
			defaultCard.GetComponent<Image>().sprite = HelperUtil.GameLibrary.GetSprite("CardSelectedBG");
			PlayerPrefs.SetString("ActiveCardSkin", string.Empty);
			GlobalVariables.cardSkin = string.Empty;
		}

		int Index = 0;
		for (int i = 0; i < PlayerState.shopData.Count; i++)
		{
			if (PlayerState.shopData[i].itemType == "cardSkins")
			{
				if (PlayerState.shopData[i].isPurchase)
				{
					cardInfos[Index].CardHolderBG.gameObject.SetActive(true);
					cardInfos[Index].CardBtn.gameObject.SetActive(false);
				}
				else
				{
					cardInfos[Index].CardHolderBG.gameObject.SetActive(false);
				}

				Index++;
			}
		}

	}

	public void SetDefaultCardSkin()
	{
		ResetCardSkin();
		GlobalVariables.cardSkin = string.Empty;
		PlayerPrefs.SetString("ActiveCardSkin", string.Empty);
		defaultCard.GetComponent<Image>().sprite = HelperUtil.GameLibrary.GetSprite("CardSelectedBG");
	}
}

[Serializable]
	public class CardInfo
	{
		public string CardSkinName;
		public Button CardBtn;
		public int cost;
		public Button CardThumbBtn;
		public GameObject CardHolderBG;
	}