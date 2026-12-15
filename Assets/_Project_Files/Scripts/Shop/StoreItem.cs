using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class StoreItem
{
	public string itemId; // Unique identifier for the item
	public string itemType;
	public int itemCost;
	public int count; // Used for deisplaying the quatity of the item
	public Button buyButton;
	public bool isPurchased;
}
