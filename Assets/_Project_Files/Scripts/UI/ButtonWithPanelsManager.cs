using UnityEngine;
using UnityEngine.UI;

public class ButtonWithPanelsManager : MonoBehaviour
{
	#region ---------- Leaderboard Button Panels References ---------

	private GameObject overallPanel;
	private GameObject weeklyPanel;
	private GameObject dailyPanel;
	private GameObject monthlyPanel;
	private GameObject yearlyPanel;

	private Button overallButton;
	private Button weeklyButton;
	private Button dailyButton;
	private Button monthlyButton;
	private Button yearlyButton;
	#endregion ---------- Leaderboard Button Panels References ---------

	#region ---------- Friends Button Panels References ---------

	public GameObject AddFriendsScreen;
	public GameObject MyFriends_scrollView;
	public GameObject FriendRequests_scrollView;
	public GameObject InviteFriends_screen;

	private Button AddFriends_button;
	private Button MyFriends_button;
	private Button FriendRequest_button;
	private Button InviteFriends_FriendModule_button;
	#endregion ---------- Friends Button Panels References ---------

	public Sprite selectedSprite;
	public Sprite unselectedSprite;

	private Button previousSelectedButton;
	private Button previousFriendsSelectedButton;

	public static ButtonWithPanelsManager instance;
	//Custom variables declared for managing smooth Friend Panel switching
	public bool isOnAddFriendsPanel, isOnMyFriendsPanel, isOnFriendRequestsPanel;
	
	private void Awake()
	{
		if (instance == null)
		{
			instance = this;
		}
	}

	private void Start()
	{
		Debug.Log("ButtonWithPanelsManager Script Called :::");
		#region ------ Unknown Panels References Of Leaderboard --------

		overallPanel = UIManager.Instance.GetAllUICategories().Find(UIReference => UIReference.name == "Unknown").references.Find((uireference) => uireference.name == "Overall").uiElement;
		weeklyPanel = UIManager.Instance.GetAllUICategories().Find(UIReference => UIReference.name == "Unknown").references.Find((uireference) => uireference.name == "Weekly").uiElement;
		dailyPanel = UIManager.Instance.GetAllUICategories().Find(UIReference => UIReference.name == "Unknown").references.Find((uireference) => uireference.name == "Daily").uiElement;
		monthlyPanel = UIManager.Instance.GetAllUICategories().Find(UIReference => UIReference.name == "Unknown").references.Find((uireference) => uireference.name == "Monthly").uiElement;
		yearlyPanel = UIManager.Instance.GetAllUICategories().Find(UIReference => UIReference.name == "Unknown").references.Find((uireference) => uireference.name == "Yearly").uiElement;
		Debug.Log(overallPanel.gameObject.name);
		Debug.Log(weeklyPanel.gameObject.name);
		Debug.Log(dailyPanel.gameObject.name);
		Debug.Log(monthlyPanel.gameObject.name);
		Debug.Log(yearlyPanel.gameObject.name);
		#endregion ------ Unknown Panels References Of Leaderboard --------

		#region ------ Buttons References Of Leaderboard --------

		overallButton = UIManager.Instance.GetButton(UI_Library.Button, UI_Library.Overall_button_Path);
		weeklyButton = UIManager.Instance.GetButton(UI_Library.Button, UI_Library.Weekly_button_Path);
		dailyButton = UIManager.Instance.GetButton(UI_Library.Button, UI_Library.Daily_button_Path);
		monthlyButton = UIManager.Instance.GetButton(UI_Library.Button, UI_Library.Monthly_button_Path);
		yearlyButton = UIManager.Instance.GetButton(UI_Library.Button, UI_Library.Yearly_button_Path);

		#endregion ------ Buttons References Of Leaderboard --------

		#region ------ Unknown Panels References Of Friends Screen --------

		AddFriendsScreen = UIManager.Instance.GetImage(UI_Library.Image, UI_Library.AddFriendsScreen_Path).gameObject;
		Debug.Log("BT1:::");
		MyFriends_scrollView = UIManager.Instance.GetScrollView(UI_Library.ScrollView, UI_Library.MyFriends_scrollView_Path).gameObject;
		FriendRequests_scrollView = UIManager.Instance.GetScrollView(UI_Library.ScrollView, UI_Library.FriendRequests_scrollView_Path).gameObject;
		InviteFriends_screen = UIManager.Instance.GetImage(UI_Library.Image, UI_Library.InviteFriends_screen_Path).gameObject;


		#endregion ------ Unknown Panels References Of Friends Screen --------

		#region ------ Buttons References Of Friends Screen --------

		AddFriends_button = UIManager.Instance.GetButton(UI_Library.Button, UI_Library.AddFriends_button_Path);
		MyFriends_button = UIManager.Instance.GetButton(UI_Library.Button, UI_Library.MyFriends_button_Path);
		FriendRequest_button = UIManager.Instance.GetButton(UI_Library.Button, UI_Library.FriendRequest_button_Path);
		InviteFriends_FriendModule_button = UIManager.Instance.GetButton(UI_Library.Button, UI_Library.InviteFriends_FriendModule_button_Path);

		AddFriends_button.image.sprite = unselectedSprite;
		MyFriends_button.image.sprite = unselectedSprite;
		FriendRequest_button.image.sprite = unselectedSprite;

		#endregion ------ Buttons References Of Friends Screen --------
	}

	// Refreshes bools
	public void FriendPanelBoolRefresher()
	{
		isOnAddFriendsPanel = false;
		isOnMyFriendsPanel = false;
		isOnFriendRequestsPanel = false;
	}

	public void SwitchCategory(string category)
	{
		Debug.Log("SwitchCategory To ::: " + category);
		// Deactivate all Leaderboard panels

		/*if (UIManager.Instance.IsLeaderBoard)
		{*/
		overallPanel.SetActive(false);
		weeklyPanel.SetActive(false);
		dailyPanel.SetActive(false);
		monthlyPanel.SetActive(false);
		yearlyPanel.SetActive(false);
		/*}*/

		// Deactivate all Friends panels
		if (UIManager.Instance.IsFriendPanel)
		{
			//Debug.Log("poopoo this means that switch category worked out for Friends panel activities");
			AddFriendsScreen.SetActive(false);
			MyFriends_scrollView.SetActive(false);
			FriendRequests_scrollView.SetActive(false);
			InviteFriends_screen.SetActive(false);
            Debug.Log("poopoo this means that switch category worked out for Friends panel activities");
        }
		// Track the selected button
		Button currentSelectedButton = null;

		// Activate the selected panel
		switch (category)
		{
			//For Leaderboard Screen
			case "Overall":
				overallPanel.SetActive(true);
				currentSelectedButton = overallButton;
				break;
			case "Weekly":
				weeklyPanel.SetActive(true);
				currentSelectedButton = weeklyButton;
				break;
			case "Daily":
				dailyPanel.SetActive(true);
				currentSelectedButton = dailyButton;
				break;
			case "Monthly":
				monthlyPanel.SetActive(true);
				currentSelectedButton = monthlyButton;
				break;
			case "Yearly":
				yearlyPanel.SetActive(true);
				currentSelectedButton = yearlyButton;
				break;
			// For Friends Screen
			case "AddFriendsScreen":
				AddFriendsScreen.SetActive(true);
				currentSelectedButton = AddFriends_button;
				FriendPanelBoolRefresher();
				isOnAddFriendsPanel = true;				
				break;
			case "MyFriends_scrollView":
				MyFriends_scrollView.SetActive(true);
				currentSelectedButton = MyFriends_button;
				FriendPanelBoolRefresher();
				isOnMyFriendsPanel = true;
				break;
			case "FriendRequests_scrollView":
				FriendRequests_scrollView.SetActive(true);
				currentSelectedButton = FriendRequest_button;
				FriendPanelBoolRefresher();
				isOnFriendRequestsPanel = true;
				break;
			case "InviteFriends_screen":
				InviteFriends_screen.SetActive(true);
				currentSelectedButton = InviteFriends_FriendModule_button;
				break;
			default:
				Debug.LogWarning("Invalid category name: " + category);
				return;
		}
		//if (UIManager.Instance.IsLeaderBoard)
		//{
		//	overallButton.image.sprite = unselectedSprite;
		//	weeklyButton.image.sprite = unselectedSprite;
		//	dailyButton.image.sprite = unselectedSprite;
		//	monthlyButton.image.sprite = unselectedSprite;
		//	yearlyButton.image.sprite = unselectedSprite;
		//	currentSelectedButton.image.sprite = selectedSprite;
		//}
		//if (UIManager.Instance.IsFriendPanel)
		//{
		//	AddFriends_button.image.sprite = unselectedSprite;
		//	MyFriends_button.image.sprite = unselectedSprite;
		//	FriendRequest_button.image.sprite = unselectedSprite;
		//	InviteFriends_FriendModule_button.image.sprite = unselectedSprite;
		//	currentSelectedButton.image.sprite = selectedSprite;
		//}

	}

}
