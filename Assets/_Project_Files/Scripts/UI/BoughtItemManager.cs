using System;
using System.Collections.Generic;
using UnityEngine;

public class BoughtItemManager : MonoBehaviour
{
	[SerializeField] private List<BoughtItemHolder> boughtItemHolders = new List<BoughtItemHolder>();

	[SerializeField] private GameObject validationText;
	[SerializeField] private GameObject scrollView;

	private bool isEmptyPurchase;

	private void OnEnable()
	{
		isEmptyPurchase = false;
		for (int i = 0; i < PlayerState.shopData.Count; i++)
		{
			if (PlayerState.shopData[i].itemType == "gift" || PlayerState.shopData[i].itemType == "audio" || PlayerState.shopData[i].itemType == "actions")
			{
				if (PlayerState.shopData[i].isPurchase)
				{
					var item = boughtItemHolders.Find((itm) => itm.itemId == PlayerState.shopData[i].name);
					item.ImageHolder.gameObject.SetActive(true);
					isEmptyPurchase = true;
				}
				else
				{
					var item = boughtItemHolders.Find((itm) => itm.itemId == PlayerState.shopData[i].name);
					item.ImageHolder.gameObject.SetActive(false);
				}
			}

		}

		if(isEmptyPurchase)
		{
			validationText.SetActive(false);
			scrollView.SetActive(true);
		}
		else
		{
			validationText.SetActive(true);
			scrollView.SetActive(false);
		}
	}
}

[Serializable]

public class BoughtItemHolder
{
	public string itemId;
	public GameObject ImageHolder;
}
