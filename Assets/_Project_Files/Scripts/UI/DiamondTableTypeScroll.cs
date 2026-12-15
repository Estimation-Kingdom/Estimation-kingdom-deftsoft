using UnityEngine;
using UnityEngine.UI;

public class DiamondTableTypeScroll : MonoBehaviour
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
		CurrentTableType(currentIndex);
		DisableAllTableTypeExceptSelected(currentIndex);

		DisableAndEnableButtons();
	}

	void ScrollLeft()
	{
		if (currentIndex > 0)
		{
			currentIndex--;
			CurrentTableType(currentIndex);
			DisableAllTableTypeExceptSelected(currentIndex);
			DisableAndEnableButtons();
			Debug.Log("Table Type" + GameInfo.tableType);
		}
	}

	void ScrollRight()
	{
		if (currentIndex < contentPanel.childCount - 1)
		{
			currentIndex++;
			CurrentTableType(currentIndex);
			DisableAllTableTypeExceptSelected(currentIndex);
			DisableAndEnableButtons();
			Debug.Log("Table Type" + GameInfo.tableType);
		}
	}

	void DisableAllTableTypeExceptSelected(int currentIndex)
	{
		for (int i = 0; i < contentPanel.childCount; i++)
		{
			contentPanel.GetChild(i).gameObject.SetActive(false);
		}

		if (currentIndex == 2)
		{
			if (PlayerState.redDiamonds >= GameInfo.redDiamond)
			{
				contentPanel.GetChild(currentIndex).GetChild(1).gameObject.SetActive(false);
			}
			else
			{
				contentPanel.GetChild(currentIndex).GetChild(1).gameObject.SetActive(true);
			}
		}
		else if(currentIndex == 0)
		{
			if (PlayerState.yellowDiamonds >= GameInfo.yellowDiamond)
			{
				contentPanel.GetChild(currentIndex).GetChild(1).gameObject.SetActive(false);
			}
			else
			{
				contentPanel.GetChild(currentIndex).GetChild(1).gameObject.SetActive(true);
			}
		}
		else if(currentIndex == 1)
		{
			if (PlayerState.blueDiamonds >= GameInfo.blueDiamond)
			{
				contentPanel.GetChild(currentIndex).GetChild(1).gameObject.SetActive(false);
			}
			else
			{
				contentPanel.GetChild(currentIndex).GetChild(1).gameObject.SetActive(true);
			}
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
			/*case 0:
				GameInfo.tableType = TableType.RedDiamond;
				GameInfo.redDiamond = 1;
				break;

			case 1:
				GameInfo.tableType = TableType.YellowDiamond;
				GameInfo.yellowDiamond = 1;
				break;

			case 2:
				GameInfo.tableType = TableType.BlueDiamond;
				GameInfo.blueDiamond = 1;
				break;

			default:
				GameInfo.tableType = TableType.None;
				break;*/

	void CurrentTableType(int currentIndex)
	{
		switch (currentIndex)
		{
			case 0:
                GameInfo.tableType = TableType.YellowDiamond;
                GameInfo.yellowDiamond = 1;
                break;

            case 1:
                GameInfo.tableType = TableType.BlueDiamond;
                GameInfo.blueDiamond = 1;
                break;

            case 2:
                GameInfo.tableType = TableType.RedDiamond;
                GameInfo.redDiamond = 1;
                break;

            default:
				GameInfo.tableType = TableType.None;
				break;
		}

	}
}
