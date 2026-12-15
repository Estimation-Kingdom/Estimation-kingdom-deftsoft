using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Purchasing;
using UnityEngine.Purchasing.Extension;

public class IAPManager : MonoBehaviour
{
	public void OnPurchaseComplete(Product product)
	{
		Debug.Log("Coins" + (int)product.definition.payout.quantity);
		Dictionary<string, object> param = new Dictionary<string, object>
		{
				{"reciept",product.receipt },
				{"coins",(int)product.definition.payout.quantity},
				{"productId", product.definition.id }
		};

		SessionManager.Instance.BuyCoinsFromShop(param, (response, responbseCode) =>
		{
			Debug.Log("Product Id" + product.definition.id);
			Debug.Log("Product Receipt" + product.receipt);
			Debug.Log("Product Qunatity" + product.definition.payout.quantity);
			SessionManager.Instance.GetUserProfile(null);
			HelperUtil.ShowMessage("Purchase Successful.", "تم الشراء بنجاح.", hidePrimaryButton: false);
		}, (error, errorResponse) =>
		{
			Debug.Log("errorResponse" + errorResponse);
		});
	}

	public void OnSubscriptionActivate(Product product)
	{
		Debug.Log("Coins" + (int)product.definition.payout.quantity);
		Dictionary<string, object> param = new Dictionary<string, object>
		{
				{"reciept",product.receipt },
				{"coins",(int)product.definition.payout.quantity},
				{"productId", product.definition.id }
		};

		SessionManager.Instance.ActivateSubscription(param, (response, responbseCode) =>
		{
			Debug.Log("Product Id" + product.definition.id);
			Debug.Log("Product Receipt" + product.receipt);
			SessionManager.Instance.GetUserProfile(null);
			HelperUtil.ShowMessage("You got a subscription pack.", "لقد حصلت على حزمة الاشتراك.", primaryButtonOnClickListener: ()=>
			{
				HelperUtil.LoadScene("UI_Scene");
			},hidePrimaryButton: false);
		}, (error, errorResponse) =>
		{
			Debug.Log("errorResponse" + error);
		});
	}

	public void OnPurchaseFailed(Product product, PurchaseFailureDescription purchaseFailureDescription)
	{
		HelperUtil.ShowMessage("Purchase failed.", "فشل الشراء", hidePrimaryButton: false);
		Debug.Log("Purchase Failed");
	}

	public void OnProductFetched(Product product)
	{
		Debug.Log("Product Fetched");
	}

}
