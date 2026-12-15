using apiResponses;
using System.Threading;
using UnityEngine;

public class LeaderBoradUiController : MonoBehaviour
{
	[SerializeField] private GameObject listItem;
	[SerializeField] private GameObject[] Top3PlayerCards;
	[SerializeField] private GameObject noDataFoundPopup;

	private void OnEnable()
	{
		UIManager.Instance.IsLeaderBoard = true;
	}

	private void OnDisable()
	{
		UIManager.Instance.IsLeaderBoard = false;
	}

	public void ShowLeaderboard(LeaderBoardResponse _leaderBoardResponse, Transform _contentTransform, Transform _topThreePlayersTrasnform, string toActivatePanel)
	{
		noDataFoundPopup.gameObject.SetActive(false);

		Debug.Log("Leaderboard response.." + _leaderBoardResponse.data);

		EmptyLeaderboardContent(_contentTransform, _topThreePlayersTrasnform);

		// Now Showing The Leaderboard Users's Data
		if (_leaderBoardResponse.data.Count < 0)
		{
			// Enable / Disable _contentTransform To View
			_contentTransform.gameObject.SetActive(false);

			return;
		}
		else
		{
			// Enable / Disable _contentTransform To View
			_contentTransform.gameObject.SetActive(true);

			// Displaying Leaderboard TopThreePlayer || Displaying Leaderboard Players
			DisplayLeaderboardPlayers(_leaderBoardResponse, _contentTransform, _topThreePlayersTrasnform, toActivatePanel);
		}
	}

	void EmptyLeaderboardContent(Transform _contentTransform, Transform _topThreePlayersTrasnform)
	{
		// First Empty The Leaderboard TopPlayers Content Field
		foreach (var item in _topThreePlayersTrasnform.GetComponentsInChildren<TopThreePlayerBoardItem>())
		{
			Destroy(item.gameObject);
		}

		// First Empty The Leaderboard ScrollView Content Field
		foreach (var item in _contentTransform.GetComponentsInChildren<LeaderBoardItem>())
		{
			Destroy(item.gameObject);
		}
	}

	void DisplayLeaderboardPlayers(LeaderBoardResponse _leaderBoardResponse, Transform _contentTransform, Transform _topThreePlayersTrasnform, string toActivatePanel)
	{
		// Managing Player Display Order
		int[] topPlayerOrder = { 1, 0, 2 };

		#region ---- Commented Code --------
		/*for (int i = 0; i < 3; i++)
			{

				var topThreePlayerBoardItem = Instantiate(Top3PlayerCards[topPlayerOrder[i]], _topThreePlayersTrasnform).GetComponent<TopThreePlayerBoardItem>();

				//Managing _leaderBoardResponse Content	
				string top3PlayerCardsGameObjectName = Top3PlayerCards[topPlayerOrder[i]].gameObject.name;
				string _position = top3PlayerCardsGameObjectName.Substring(top3PlayerCardsGameObjectName.Length - 1);
				string _username = _leaderBoardResponse.data[topPlayerOrder[i]].userName;
				string _xp = "(XP Score : " + _leaderBoardResponse.data[topPlayerOrder[i]].wins.ToString() + " )";
				string _image = _leaderBoardResponse.data[topPlayerOrder[i]].image;
				string _score = _leaderBoardResponse.data[topPlayerOrder[i]].score.ToString();

				topThreePlayerBoardItem.SetUserData(_position, _username, _xp, _image, _score);
		}*/
		#endregion ---- Commented Code --------
		if (_leaderBoardResponse.data.Count > 2)
		{
			for (int i = 0; i < 3; i++)
			{
				Debug.Log("Showing Existing Three Players In Top Three Players :::");

				var topThreePlayerBoardItem = Instantiate(Top3PlayerCards[topPlayerOrder[i]], _topThreePlayersTrasnform).GetComponent<TopThreePlayerBoardItem>();

				//Managing _leaderBoardResponse Content	
				string top3PlayerCardsGameObjectName = Top3PlayerCards[topPlayerOrder[i]].gameObject.name;
				string _position = top3PlayerCardsGameObjectName.Substring(top3PlayerCardsGameObjectName.Length - 1);
				string _username = _leaderBoardResponse.data[topPlayerOrder[i]].userName;
				string _xp = "(XP Score : " + _leaderBoardResponse.data[topPlayerOrder[i]].score.ToString() + ")";
				string _image = _leaderBoardResponse.data[topPlayerOrder[i]].image;
				string _score = _leaderBoardResponse.data[topPlayerOrder[i]].wins.ToString();

				topThreePlayerBoardItem.SetUserData(_position, _username, _xp, _image, _score);
			}
		}
		else if (_leaderBoardResponse.data.Count > 1)
		{
			for (int i = 0; i < 2; i++)
			{
				Debug.Log("Showing Existing Two Players In Top Three Players :::");

				var topThreePlayerBoardItem = Instantiate(Top3PlayerCards[topPlayerOrder[i]], _topThreePlayersTrasnform).GetComponent<TopThreePlayerBoardItem>();

				//Managing _leaderBoardResponse Content	
				string top3PlayerCardsGameObjectName = Top3PlayerCards[topPlayerOrder[i]].gameObject.name;
				string _position = top3PlayerCardsGameObjectName.Substring(top3PlayerCardsGameObjectName.Length - 1);
				string _username = _leaderBoardResponse.data[topPlayerOrder[i]].userName;
				string _xp = "(XP Score : " + _leaderBoardResponse.data[topPlayerOrder[i]].score.ToString() + ")";
				string _image = _leaderBoardResponse.data[topPlayerOrder[i]].image;
				string _score = _leaderBoardResponse.data[topPlayerOrder[i]].wins.ToString();

				topThreePlayerBoardItem.SetUserData(_position, _username, _xp, _image, _score);
			}
		}
		else if (_leaderBoardResponse.data.Count > 0)
		{
			Debug.Log("Showing Existing One Player In Top Three Players :::");
			var topThreePlayerBoardItem = Instantiate(Top3PlayerCards[topPlayerOrder[1]], _topThreePlayersTrasnform).GetComponent<TopThreePlayerBoardItem>();

			//Managing _leaderBoardResponse Content	
			string top3PlayerCardsGameObjectName = Top3PlayerCards[topPlayerOrder[0]].gameObject.name;
			string _position = top3PlayerCardsGameObjectName.Substring(top3PlayerCardsGameObjectName.Length - 1);
			string _username = _leaderBoardResponse.data[topPlayerOrder[0]].userName;
			string _xp = "(XP Score : " + _leaderBoardResponse.data[topPlayerOrder[0]].score.ToString() + ")";
			string _image = _leaderBoardResponse.data[topPlayerOrder[0]].image;
			string _score = _leaderBoardResponse.data[topPlayerOrder[0]].wins.ToString();

			topThreePlayerBoardItem.SetUserData(_position, _username, _xp, _image, _score);
		}

		if(_leaderBoardResponse.data.Count > 3)
		{
			for (int i = 0; i < _leaderBoardResponse.data.Count; i++)
			{
				if (i > 2) // Showing left over players after top three players
				{
					var leaderBoardItem = Instantiate(listItem, _contentTransform).GetComponent<LeaderBoardItem>();

					//Managing _leaderBoardResponse Content	
					//string _position = _leaderBoardResponse.data[i]._id;
					string _position = (i + 1).ToString();
					string _username = _leaderBoardResponse.data[i].userName;
					string _xp = "(XP Score : " + _leaderBoardResponse.data[i].score.ToString() + ")";
					string _image = _leaderBoardResponse.data[i].image;
					string _score = _leaderBoardResponse.data[i].wins.ToString();

					leaderBoardItem.SetUserData(_position, _username, _xp, _image, _score);
				}
			}
		}
		else
		{
			noDataFoundPopup.gameObject.SetActive(true);
		}

		ButtonWithPanelsManager.instance.SwitchCategory(toActivatePanel);
	}

}