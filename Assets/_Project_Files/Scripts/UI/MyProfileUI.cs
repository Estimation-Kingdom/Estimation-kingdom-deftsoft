using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MyProfileUI : MonoBehaviour
{
	[Header("For Editing the profile")]
	[SerializeField] Dropdown[] dropDowns;
	[SerializeField] InputField[] inputFields;
	[SerializeField] GameObject pencilButton;
	[SerializeField] GameObject updatePopup;
	[SerializeField] Button editButton;
	[SerializeField] Button updateButton;
	[SerializeField] GameObject arrow;

	[Header("Verified Icons")]
	[SerializeField] public Sprite verifiedIcon;
	[SerializeField] public Sprite notVerifiedIcon;
	//The abve sprites were made public my me
	[SerializeField] private Text coinsText;
	[SerializeField] private Text redDiamondText;
	[SerializeField] private Text yellowDiamondText;
	[SerializeField] private Text blueDiamondText;
	[SerializeField] private Sprite SubscribedImage;
	[SerializeField] private Sprite unScubscribedImage;



	//[Header("Bought Items")]
	//public List<ItemPurchased> itemPurchased = new List<ItemPurchased>();


	#region GET PROFILE WHEN WE OPEN THE MY PROFILE TAB
	private Image dp;
	private InputField username;
	private InputField phoneNumber;
	private InputField countryCode;
	private InputField email;
	public Dropdown country;

	private void Awake()
	{
		dp = UIManager.Instance.GetImage(UI_Library.Image, UI_Library.MyProfileDp_Image_Path);
		username = UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.MyProfile_Username_if_Path);
		phoneNumber = UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.MyProfile_PNumber_if_Path);
		countryCode = UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.MyProfile_CountryCode_if_Path);
		email = UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.MyProfile_Email_if_Path);
		country = UIManager.Instance.GetDropdown(UI_Library.Dropdown, UI_Library.MyProfile_Country_dropDown_Path);
	}

	private void OnEnable()
	{

		SessionManager.Instance.isMyProfilePanelActive = true;
		SessionManager.Instance.GetUserProfile(() =>
		{
			//if there is no avatar, then set the image
			if (PlayerState.imageType == "image")
			{
				dp.SetSprite(SessionManager.Instance.apiConfig.protocol + SessionManager.Instance.apiConfig.baseURL + "/" + PlayerState.image);
			}
			else
			{
				//set the avatar then
				dp.sprite = HelperUtil.GameLibrary.GetSprite(PlayerState.avatarId);
			}


			username.text = PlayerState.userName;
			phoneNumber.text = PlayerState.phone;
			countryCode.text = PlayerState.countryCode;
			email.text = PlayerState.email;
			coinsText.text = PlayerState.coins.ToString();
			redDiamondText.text = PlayerState.redDiamonds.ToString();
			yellowDiamondText.text = PlayerState.yellowDiamonds.ToString();
			blueDiamondText.text = PlayerState.blueDiamonds.ToString();

			//Verified icon image setting
			if (PlayerState.emailVerified)
			{
				UIManager.Instance.GetImage(UI_Library.Image, UI_Library.EmailVerified_image_Path).sprite = verifiedIcon;
			}
			else
			{
				UIManager.Instance.GetImage(UI_Library.Image, UI_Library.EmailVerified_image_Path).sprite = notVerifiedIcon;
			}

			if (PlayerState.phoneVerified)
			{
				UIManager.Instance.GetImage(UI_Library.Image, UI_Library.PNumberVerified_image_Path).sprite = verifiedIcon;
                UIManager.Instance.GetButton(UI_Library.Image, UI_Library.PNumberVerified_image_Path).interactable = false;
            }
			else
			{
				UIManager.Instance.GetImage(UI_Library.Image, UI_Library.PNumberVerified_image_Path).sprite = notVerifiedIcon;
			}

			int LocaleID = PlayerPrefs.GetInt("LocaleID");
			if (PlayerState.isSubscribed)
			{
				UIManager.Instance.GetImage(UI_Library.Image, UI_Library.VIPSubsStatus_image_Path).sprite = SubscribedImage;
				if (LocaleID == 0)
				{
					UIManager.Instance.SetTextContent(UI_Library.Text, UI_Library.SubscribedText_Path, "Subscribed");
				}
				else
				{
					UIManager.Instance.SetTextContent(UI_Library.Text, UI_Library.SubscribedText_Path, "مشترك");
				}

			}
			else
			{
				UIManager.Instance.GetImage(UI_Library.Image, UI_Library.VIPSubsStatus_image_Path).sprite = unScubscribedImage;
				if (LocaleID == 0)
				{
					UIManager.Instance.SetTextContent(UI_Library.Text, UI_Library.SubscribedText_Path, "Not Subscribed");
				}
				else
				{
					UIManager.Instance.SetTextContent(UI_Library.Text, UI_Library.SubscribedText_Path, "غير مشترك");
				}
			}

			if (PlayerState.country != null)
				country.value = country.options.FindIndex(option => option.text == PlayerState.country);
			else
				country.value = 0;
		});
	}
	#endregion

	private void OnDisable()
	{
        SessionManager.Instance.isMyProfilePanelActive = false;
        pencilButton.SetActive(false);
		arrow.SetActive(true);
		country.value = 0;
		foreach (Dropdown dropdown in dropDowns)
		{
			dropdown.interactable = false;
		}

		foreach (InputField ifield in inputFields)
		{
			ifield.interactable = false;
		}

		updateButton.gameObject.SetActive(false);
		editButton.gameObject.SetActive(true);

    }

	public void OnVerifiedPhoneNumber()
	{
		Dictionary<string, object> param = new Dictionary<string, object>
		{
			{"type", "phone"},
		};
		SessionManager.Instance.VerificationOfMobileAndEmail(param, onSuccess: (response, responseCode) =>
		{
			UnityEngine.Debug.Log("Response" + response);
			UIManager.Instance.GetImage(UI_Library.Image, UI_Library.OTP_Holder_Path).gameObject.SetActive(true);
		}, onError: (errorResponse, errorCode) =>
		{
			UnityEngine.Debug.Log("Error" + errorResponse);
		});
	}
}

//[Serializable]
//public class ItemPurchased
//{
//    public GameObject ImageHolder;
//    public string item;
//}
