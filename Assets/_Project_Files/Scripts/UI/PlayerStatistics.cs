using apiResponses;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerStatistics : MonoBehaviour
{
	[SerializeField] private Text totalGameCount;
	[SerializeField] private Text kingPercentage;
	[SerializeField] private Text kingCount;
	[SerializeField] private Text subKingCount;
	[SerializeField] private Text subKouzCount;
	[SerializeField] private Text kouzCount;

	[SerializeField] private Button statsButton;

	private void Start()
	{
		statsButton.onClick.AddListener(OnClickStatsButton);
	}
	public void OnClickStatsButton()
	{
		SessionManager.Instance.GetPlayerStatistics((response, responseCode) =>
		{
			PlayerStatisticsResponse playerStatsResponse = JsonUtility.FromJson<PlayerStatisticsResponse>(response);

			totalGameCount.text = playerStatsResponse.data.totalMatches.ToString();
			kingCount.text = playerStatsResponse.data.totalKing.ToString();
			subKingCount.text = playerStatsResponse.data.totalSubKing.ToString();
			subKouzCount.text = playerStatsResponse.data.totalSubKing.ToString();
			kouzCount.text = playerStatsResponse.data.totalKoz.ToString();

			if (playerStatsResponse.data.totalMatches > 0)
			{
				int kingPercentageValue = (playerStatsResponse.data.totalKing / playerStatsResponse.data.totalMatches) * 100;
				kingPercentage.text = kingPercentageValue+"%";
			}
			else
			{
				kingPercentage.text = "0%";
			}


			Debug.Log("playerStats" + response);

		}, (error, errorResponse) =>
		{
			Debug.Log("Failed to download the data"+ errorResponse);
		});
	}
}
