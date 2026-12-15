using GoogleMobileAds.Api;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AdsManager : MonoBehaviour
{
	public static AdsManager instance;

	private void Awake()
	{
		if (instance == null)
		{
			instance = this;
			DontDestroyOnLoad(gameObject);
			Debug.Log("Instance = " + instance);
		}
		else
		{
			Debug.Log("YES INSTANCE");
			Destroy(gameObject);
		}

	}

	[SerializeField] float timeBetweenAds;

	private InterstitialAd _interstitialAd;
	private RewardedAd _rewardedAd;

	private void Start()
	{
		MobileAds.Initialize(initStatus =>
		{
			StartCoroutine(ShowTimelyAds());
		});
	}

	IEnumerator ShowTimelyAds()
	{
		yield return new WaitForSeconds(timeBetweenAds);
		//LoadInterstitialAd();
	}


	#region Interstitial Ad

#if UNITY_ANDROID
    private string _interstitialAdUnitId = "ca-app-pub-3940256099942544/1033173712";
#elif UNITY_IPHONE
  private string _interstitialAdUnitId = "ca-app-pub-3940256099942544/4411468910";
#else
	private string _interstitialAdUnitId = "unused";
#endif

	/// <summary>
	/// Loads the interstitial ad.
	/// </summary>
	public void LoadInterstitialAd()
	{
		// Clean up the old ad before loading a new one.
		if (_interstitialAd != null)
		{
			_interstitialAd.Destroy();
			_interstitialAd = null;
		}

		Debug.Log("Loading the interstitial ad.");

		// create our request used to load the ad.
		AdRequest adRequest = new AdRequest();

		// send the request to load the ad.
		InterstitialAd.Load(_interstitialAdUnitId, adRequest, (InterstitialAd ad, LoadAdError error) =>
		{
			// if error is not null, the load request failed.
			if (error != null || ad == null)
			{
				Debug.LogError("interstitial ad failed to load an ad with error : " + error);
				return;
			}

			Debug.Log("Interstitial ad loaded with response :" + ad.GetResponseInfo());

			_interstitialAd = ad;

			_interstitialAd.OnAdFullScreenContentClosed += () =>
				{
					StartCoroutine(ShowTimelyAds());
				};
			ShowInterstitialAd();
		});

	}

	/// <summary>
	/// Shows the interstitial ad.
	/// </summary>
	public void ShowInterstitialAd()
	{
		if (_interstitialAd != null && _interstitialAd.CanShowAd())
		{
			Debug.Log("Showing interstitial ad.");
			_interstitialAd.Show();
		}
		else
		{
			Debug.LogError("Interstitial ad is not ready yet.");
		}
	}
	#endregion

	#region Rewarded Ad
	// These ad units are configured to always serve test ads.
#if UNITY_ANDROID || UNITY_STANDALONE_WIN
	private string _rewardedAdunitId = "ca-app-pub-3940256099942544/5224354917";
#elif UNITY_IPHONE
  private string _rewardedAdUnitId = "ca-app-pub-3940256099942544/1712485313";
#else
  private string _adUnitId = "unused";
#endif


	//OnClick Listener
	public void LoadRewardedAd(Button button)
	{
		button.interactable = false;

		// Clean up the old ad before loading a new one.
		if (_rewardedAd != null)
		{
			_rewardedAd.Destroy();
			_rewardedAd = null;
		}

		Debug.Log("Loading the rewarded ad.");

		// create our request used to load the ad.
		var adRequest = new AdRequest();

		// send the request to load the ad.
		RewardedAd.Load(_rewardedAdunitId, adRequest, (RewardedAd ad, LoadAdError error) =>
		{
			// if error is not null, the load request failed.
			if (error != null || ad == null)
			{
				Debug.LogError("Rewarded ad failed to load an ad with error : " + error);
				return;
			}

			Debug.Log("Rewarded ad loaded with response : " + ad.GetResponseInfo());

			_rewardedAd = ad;
			_rewardedAd.OnAdFullScreenContentClosed += () =>
			{
				button.interactable = true;
				int coins = 1000;
				int diamonds = 0;
				int xp = 0;
				Dictionary<string, object> updateRewardsParams = new Dictionary<string, object>
					{
						{"coins",coins },
						{"diamonds",diamonds},
						{"xp",xp}
					};
				SessionManager.Instance.UpdateRewards(updateRewardsParams, onSuccess: (response, responseCode) =>
				{
					SessionManager.Instance.GetUserProfile(() =>
					{
						UIManager.Instance.SetTextContent(UI_Library.Text, UI_Library.HomeProfile_Coins_text_Path, PlayerState.coins.ToString());
						//UIManager.Instance.SetTextContent(UI_Library.Text, UI_Library.HomeProfile_Diamonds_text_Path, PlayerState.diamonds.ToString());
						UIManager.Instance.SetTextContent(UI_Library.Text, UI_Library.HomeProfile_BlueDiamonds_text_Path, PlayerState.blueDiamonds.ToString());
						UIManager.Instance.SetTextContent(UI_Library.Text, UI_Library.HomeProfile_RedDiamonds_text_Path, PlayerState.redDiamonds.ToString());
						UIManager.Instance.SetTextContent(UI_Library.Text, UI_Library.HomeProfile_YellowDiamonds_text_ID, PlayerState.yellowDiamonds.ToString());
						UIManager.Instance.SetTextContent(UI_Library.Text, UI_Library.HomeProfile_XPScore_Text_Path, PlayerState.xp.ToString());
					});

					Debug.Log("response::::" + response);
					HelperUtil.ShowMessage("Congratulations! You have earned 1000 coins as your reward.", "مبروك! لقد حصلت على 1000 عملة كمكافأة.", hidePrimaryButton: false);
				},
				onError: (errorResponse, errorCode) =>
				{
					Debug.Log(errorResponse);
				});
			};
			_rewardedAd.OnAdFullScreenContentFailed += (AdError adError) => { Debug.Log(adError); button.interactable = true; };

			ShowRewardedAd(button);
		});
	}

	public void ShowRewardedAd(Button button)
	{
		const string rewardMsg = "Rewarded ad rewarded the user. Type: {0}, amount: {1}.";

		if (_rewardedAd != null && _rewardedAd.CanShowAd() && GameInfo.gameMode == GameMode.none)
		{
			_rewardedAd.Show((Reward reward) =>
			{
				Debug.Log(System.String.Format(rewardMsg, reward.Type, reward.Amount));
			});
		}
	}
	#endregion
}
