using System.Collections.Generic;
using UnityEngine;

public class StoreManager : MonoBehaviour
{
	// Predefined list of store items
	[SerializeField] private StoreItem[] storeItems;

	private void OnEnable()
	{
		foreach (StoreItem item in storeItems)
		{
			ShopInfo shopItem = PlayerState.shopData.Find((itemData) => itemData.name == item.itemId);
            if (item.itemType == "cardSkins" && item.isPurchased)
            {
                item.buyButton.interactable = false;
            }
            /*if (shopItem.isPurchase && item.itemType == "cardSkins")
			{
				item.buyButton.interactable = false;
			}*/
            else
			{
				item.buyButton.onClick.AddListener(() =>
				{
					HelperUtil.ShowMessage("Are you sure, You want to buy " + item.itemId + " using " + item.itemCost + " coins.", "هل أنت متأكد، تريد الشراء" + item.itemId, primaryButtonOnClickListener: () =>
					{
						OnBuyButtonClicked(item);
					}, hideSecondaryButton: false);
				});
			}
		}
	}

	private void OnBuyButtonClicked(StoreItem item)
	{
		if (PlayerState.coins >= item.itemCost)
		{
			Dictionary<string, object> param = new Dictionary<string, object>
			{
				{"coins",item.itemCost },
				{"name",item.itemId },
				{"itemType", item.itemType },
				{"count",item.count }
			};
			SessionManager.Instance.BuyItemsFromShop(param, (response, responseCode) =>
			{
				UnityEngine.Debug.Log("Buy item!" + response);
				if (item.itemType == "cardSkins")
				{
					Debug.Log("ABC This debug means that we have registered a purchase from the card skin department");
					item.buyButton.interactable = false;
				}
				//The below line was commented by me for testing purposes
				//item.buyButton.interactable = false;
				SessionManager.Instance.GetUserProfile(null);
				//Debug.Log();

			}, (error, errorCode) =>
			{
				UnityEngine.Debug.Log("purchase failed!" + error);
                HelperUtil.ShowMessage("You are not having enough coins to buy " + item.itemId + ".", "ليس لديك ما يكفي من العملات المعدنية للشراء" + item.itemId, hidePrimaryButton: false);
            });
		}
		else
		{
			UnityEngine.Debug.Log("Not enough coins");
			HelperUtil.ShowMessage("You are not having enough coins to buy " + item.itemId + ".", "ليس لديك ما يكفي من العملات المعدنية للشراء" + item.itemId, hidePrimaryButton: false);
		}
	}
}
