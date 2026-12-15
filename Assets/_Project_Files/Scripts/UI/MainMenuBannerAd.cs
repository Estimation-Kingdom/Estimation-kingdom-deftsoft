using GoogleMobileAds.Api;
using UnityEngine;

public class MainMenuBannerAd : MonoBehaviour
{
    BannerView _bannerView;

    private void OnEnable()
    {
        //SessionManager.Instance.GetUserProfile(null);
        GameInfo.gameMode = GameMode.none;
        MobileAds.Initialize(initStatus =>
        {
            Debug.Log("Mobile Ads Initialized");

            //when mainScreen is enabled, we will show a new banner Ad
            if (!PlayerState.isSubscribed)
            {
                if (InternetManager.Instance.IsInternetAvailable())
                {
                    CreateBannerView();
                    LoadBannerAd();
                }
            }
        });

        UIManager.Instance.DeactivatePanel(UI_Library.Panel, UI_Library.Login_Panel_Path);
        UIManager.Instance.DeactivatePanel(UI_Library.Panel, UI_Library.Loading_Panel_Path);
        UIManager.Instance.ActivatePanel(UI_Library.Panel, UI_Library.MainMenu_Panel_Path);

        UIManager.Instance.SetTextContent(UI_Library.Text, UI_Library.PlayerName_text_Path, PlayerState.name);
        UIManager.Instance.SetTextContent(UI_Library.Text, UI_Library.HomeProfile_Coins_text_Path, PlayerState.coins.ToString());
        //UIManager.Instance.SetTextContent(UI_Library.Text, UI_Library.HomeProfile_Diamonds_text_Path, PlayerState.diamonds.ToString());
        UIManager.Instance.SetTextContent(UI_Library.Text, UI_Library.HomeProfile_BlueDiamonds_text_Path, PlayerState.blueDiamonds.ToString());
        UIManager.Instance.SetTextContent(UI_Library.Text, UI_Library.HomeProfile_RedDiamonds_text_Path, PlayerState.redDiamonds.ToString());
        UIManager.Instance.SetTextContent(UI_Library.Text, UI_Library.HomeProfile_YellowDiamonds_text_Path, PlayerState.yellowDiamonds.ToString());
        UIManager.Instance.SetTextContent(UI_Library.Text, UI_Library.HomeProfile_XPScore_Text_Path, PlayerState.xp.ToString());

        if (UIManager.Instance.GetImage(UI_Library.Image, UI_Library.MainMenuProfileDP_Path))
        {
            if (PlayerState.imageType == "image")
            {
                UIManager.Instance.GetImage(UI_Library.Image, UI_Library.MainMenuProfileDP_Path).SetSprite(SessionManager.Instance.apiConfig.protocol + SessionManager.Instance.apiConfig.baseURL + "/" + PlayerState.image);
            }
            else
            {
                //set the avatar then
                UIManager.Instance.GetImage(UI_Library.Image, UI_Library.MainMenuProfileDP_Path).sprite = HelperUtil.GameLibrary.GetSprite(PlayerState.avatarId);
            }
        }
    }

    private void OnDisable()
    {
        if(_bannerView!=null)
        {
            if (!PlayerState.isSubscribed) _bannerView.Destroy();
        }
        
    }

    #region Banner Ads

    // These ad units are configured to always serve test ads.
#if UNITY_ANDROID || UNITY_STANDALONE_WIN
    private string _bannerAdUnitId = "ca-app-pub-3940256099942544/6300978111";
#elif UNITY_IPHONE
  private string _adUnitId = "ca-app-pub-3940256099942544/2934735716";
#else
  private string _adUnitId = "unused";
#endif


    /// <summary>
    /// Creates a 320x50 banner view at bottom of the screen.
    /// </summary>
    public void CreateBannerView()
    {
        Debug.Log("Creating banner view");

        // If we already have a banner, destroy the old one.
        if (_bannerView != null)
        {
            Debug.Log("Destroying banner view.");
            _bannerView.Destroy();
            _bannerView = null;
        }

        AdSize adSize = new AdSize(500, 100);

        // Create a 320x50 banner at bottom of the screen
        _bannerView = new BannerView(_bannerAdUnitId, AdSize.Banner, AdPosition.Bottom);
    }

    /// <summary>
    /// Creates the banner view and loads a banner ad.
    /// </summary>
    public void LoadBannerAd()
    {
        // create an instance of a banner view first.
        if (_bannerView == null)
        {
            CreateBannerView();
        }

        // create our request used to load the ad.
        AdRequest adRequest = new AdRequest();

        // send the request to load the ad.
        Debug.Log("Loading banner ad.");
        _bannerView.LoadAd(adRequest);
    }
    #endregion

}
