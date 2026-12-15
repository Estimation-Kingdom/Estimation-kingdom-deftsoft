using UnityEngine;

public class CardArrangement : MonoBehaviour
{
	// Public boolean for setting ascending order
	private bool isAscendingOrder;

	// Static instance for the singleton pattern
	public static CardArrangement instance;

	private void Awake()
	{
		// Ensure only one instance of CardArrangement exists
		if (instance == null)
		{
			instance = this;
			DontDestroyOnLoad(gameObject); // Persist this object across scenes

			// Load saved boolean value
			LoadIsAscendingOrder();
		}
		else
		{
			Destroy(gameObject); // Destroy duplicates
		}
	}

	// Method to set the boolean value and save it in PlayerPrefs
	public void SetIsAscendingOrder(bool value)
	{
		isAscendingOrder = value;
		PlayerPrefs.SetInt("IsAscendingOrder", isAscendingOrder ? 1 : 0); // Save to PlayerPrefs as int (1 for true, 0 for false)
		PlayerPrefs.Save(); // Save PlayerPrefs to persist the data
		Debug.Log("currentValue" + value);
	}

	// Method to get the boolean value
	public bool GetIsAscendingOrder()
	{
		return isAscendingOrder;
	}

	// Method to load the boolean value from PlayerPrefs
	public void LoadIsAscendingOrder()
	{
		// Load from PlayerPrefs, default to false if no value is found
		isAscendingOrder = PlayerPrefs.GetInt("IsAscendingOrder", 1) == 1;
	}
}
