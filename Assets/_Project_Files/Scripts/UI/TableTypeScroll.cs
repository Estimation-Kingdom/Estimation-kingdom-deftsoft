using UnityEngine;
using UnityEngine.UI;

public class TableTypeScroll : MonoBehaviour
{
	public ScrollRect scrollRect;    // Reference to the Scroll View's ScrollRect
	public RectTransform contentPanel;  // Reference to the content panel inside the Scroll View
	public Button leftButton;        // Button to scroll left
	public Button rightButton;       // Button to scroll right



	private int currentIndex = 0;    // The index of the current table type

	void Start()
	{
		// Assign button click events
		leftButton.onClick.AddListener(ScrollLeft);
		rightButton.onClick.AddListener(ScrollRight);
	}

	private void OnEnable()
	{
		currentIndex = 0;
		leftButton.interactable = false;
		rightButton.interactable = true;
		DisableAllTableTypeExceptSelected(currentIndex);
		CurrentTableType(currentIndex);
		DisableAndEnableButtons();
	}

	void ScrollLeft()
	{
		if (currentIndex > 0)
		{
			currentIndex--;
			//UpdateScrollView();
			DisableAllTableTypeExceptSelected(currentIndex);
			CurrentTableType(currentIndex);
			DisableAndEnableButtons();
			Debug.Log("Table Type" + GameInfo.tableType);
		}
	}

	void ScrollRight()
	{
		if (currentIndex < contentPanel.childCount - 1)
		{
			currentIndex++;
			//UpdateScrollView();
			DisableAllTableTypeExceptSelected(currentIndex);
			CurrentTableType(currentIndex);
			DisableAndEnableButtons();
			Debug.Log("Table Type" + GameInfo.tableType + "Entry Fees" + GameInfo.coins);
		}
	}

	void DisableAllTableTypeExceptSelected(int currentIndex)
	{
		for (int i = 0; i < contentPanel.childCount; i++)
		{
			contentPanel.GetChild(i).gameObject.SetActive(false);
		}

		if (PlayerState.badge >= currentIndex && PlayerState.coins >= GameInfo.coins)
		{
			contentPanel.GetChild(currentIndex).GetChild(1).gameObject.SetActive(false);
		}
		else
		{
			contentPanel.GetChild(currentIndex).GetChild(1).gameObject.SetActive(true);
		}
		contentPanel.GetChild(currentIndex).gameObject.SetActive(true);
	}

	private void DisableAndEnableButtons()
	{
		if (currentIndex <= 0)
		{
			leftButton.interactable = false;
			rightButton.interactable = true;
		}
		else if (currentIndex >= contentPanel.childCount - 1)
		{
			leftButton.interactable = true; 
			rightButton.interactable = false;
		}
		else
		{
			leftButton.interactable = true;
			rightButton.interactable = true;
		}
	}

	void CurrentTableType(int currentIndex)
	{
		switch (currentIndex)
		{
			case 0:
				GameInfo.tableType = TableType.BurjKhalifa;
				GameInfo.coins = 200;
				break;

			case 1:
				GameInfo.tableType = TableType.StatueOfLiberty;
				GameInfo.coins = 500;
				break;

			case 2:
				GameInfo.tableType = TableType.BigBen;
				GameInfo.coins = 1000;
				break;

			case 3:
				GameInfo.tableType = TableType.EiffelTower;
				GameInfo.coins = 2000;
				break;

			case 5:
				GameInfo.tableType = TableType.TajMahal;
				GameInfo.coins = 4000;
                break;

			case 4:
				GameInfo.tableType = TableType.Colosseum;
                GameInfo.coins = 3000;
                break;

            case 6:
				GameInfo.tableType = TableType.Pyramid;
				GameInfo.coins = 5000;
				break;

			default: 
				GameInfo.tableType = TableType.None;
				break;
		}

	}


}
