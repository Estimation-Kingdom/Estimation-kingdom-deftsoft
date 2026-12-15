using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIBehaviors : MonoBehaviour
{
    #region Instance
    public static UIBehaviors Instance;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        //PhoneNumberFieldEmptyOrNotChecker();
    }
    #endregion

    [Header("For Editing the profile")]
    [SerializeField] Dropdown[] dropDowns;
    [SerializeField] InputField[] inputFields;
    [SerializeField] GameObject pencilButton;
    [SerializeField] Button editUpdateButton;
    [SerializeField] GameObject arrow;

    [Header("For Redirection to Shop for Buying Card Skins")]
    [SerializeField] GameObject cardSkinButton;
    [SerializeField] GameObject cardSkinPanel;
    [SerializeField] GameObject[] shopPanels;   //for disabling any open panels

    [Header("For setting the DP in Create Profile")]
    [SerializeField] Image createNewProfileDP;
    //Below declared string was maade public by me
    public string OldPhoneNum;
    public string OldAvatarId;

    //to set image from 8 images in create new profile
    public void SetImageFrom8Images(Button button)
    {
        Image image = UIManager.Instance.GetImage(UI_Library.Image, UI_Library.CNPProfileDp_Image_Path);
        image.sprite = button.GetComponent<Image>().sprite;
        image.GetComponent<AspectRatioFitter>().aspectRatio = 1;
    }
    private void Start()
    {
        //PhoneNumberFieldEmptyOrNotChecker();
    }
    

    public void PhoneNumberFieldEmptyOrNotChecker()
    {
        /*//string.IsNullOrEmpty(inputFields[1].text)
        if (string.IsNullOrEmpty(PlayerState.phone))
        {
            Debug.Log("HIJ Input field for phone is empty or null");
            UIManager.Instance.GetButton(UI_Library.Image, UI_Library.PNumberVerified_image_Path).interactable = false;
            Debug.Log("uga buga 1");
        }
        else if (string.IsNullOrEmpty(PlayerState.phone) == false && PlayerState.phoneVerified)
        {
            UIManager.Instance.GetButton(UI_Library.Image, UI_Library.PNumberVerified_image_Path).interactable = false;
            Debug.Log("uga buga 2");
        }
        else *//*if(!PlayerState.phoneVerified)*//*
        {
            UIManager.Instance.GetButton(UI_Library.Image, UI_Library.PNumberVerified_image_Path).interactable = true;
            Debug.Log("uga buga 3");
        }*/
    }

    //button function
    public void EditProfile()
    {
        if (InternetManager.Instance != null)
        {
            if (InternetManager.Instance.IsInternetAvailable())
            {
                if(UI_Handler.Instance!=null)
                {
                    UI_Handler.Instance.RefrainingUserFromEnteringSpaceAsFirstCharacterForUsernameInEditProfile();
                }
                pencilButton.SetActive(true);
                arrow.SetActive(true);
                UI_Handler.Instance.CountryCodeInputField.interactable = true;
                Debug.Log("1234 Country code inputfield was made interactable via the ui behaviours edit profile button click");
                OldPhoneNum = inputFields[1].text;
                Debug.Log("finish it old phone number :- "+ OldPhoneNum);
                OldAvatarId = PlayerState.avatarId;


                foreach (Dropdown dropdown in dropDowns)
                {
                    dropdown.interactable = true;
                }

                foreach (InputField ifield in inputFields)
                {
                    ifield.interactable = true;
                }

                inputFields[2].interactable = false;
                /*if (inputFields[1].text == null)
                {
                    Debug.Log("Input field for phone is empty");
                    UIManager.Instance.GetButton(UI_Library.Button, UI_Library.PNumberVerified_image_Path).interactable = false;
                }*/
                UIManager.Instance.GetButton(UI_Library.Button, UI_Library.UpdateProfile_button_Path).gameObject.SetActive(true);
                UIManager.Instance.GetButton(UI_Library.Button, UI_Library.EditProfile_button_Path).gameObject.SetActive(false);
                UIManager.Instance.GetButton(UI_Library.Image, UI_Library.PNumberVerified_image_Path).interactable = false;
                UIManager.Instance.GetButton(UI_Library.Image, UI_Library.EmailVerified_image_Path).interactable = false;
                UI_Handler.Instance.isInsideUpdateProfilePanel = true;
                Debug.Log("222 Edit profile func in uibehav worked and the designated isonupdtprofpanel oob is " + UI_Handler.Instance.isInsideUpdateProfilePanel);

                /*				UIManager.Instance.GetButton(UI_Library.Button, UI_Library.PNumberVerified_image_Path).interactable = false;
                                UIManager.Instance.GetButton(UI_Library.Button, UI_Library.EmailVerified_image_Path).interactable = false;
                */
            }
            else
            {
                HelperUtil.ShowMessage("Please check your internet connection.", "يرجى التحقق من اتصالك بالإنترنت.");
            }
        }


    }

    public void UpdateProfile()
    {
        string userName = UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.MyProfile_Username_if_Path).text;
        /*string countryCode = UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.MyProfile_CountryCode_if_Path).text;
        Debug.Log("PQRST"+countryCode);*/
        Debug.Log("finish it this is new phone num :-"+PlayerState.phone);
        if (userName.Length < 6)
        {
            HelperUtil.ShowMessage("Full Name should be atleast 6 characters long.", "يجب أن يتكون اسم المستخدم من 6 أحرف على الأقل.");
            return;
        }
        /*if(countryCode.Length==0 || countryCode.Length>3)
        {
            HelperUtil.ShowMessage("Invalid country code.", "يجب أن يتكون اسم المستخدم من 6 أحرف على الأقل.");
            return;

        }*/

        /*if(PlayerState.avatarId==OldAvatarId)
        {
            UI_Handler.Instance.OnSelectAvatar(OldAvatarId);
        }*/

        if(PlayerState.phone != OldPhoneNum)
        {
            PlayerState.phoneVerified = false;
            UIManager.Instance.GetImage(UI_Library.Image, UI_Library.PNumberVerified_image_Path).sprite = FindObjectOfType<MyProfileUI>().notVerifiedIcon;
            UIManager.Instance.GetButton(UI_Library.Image, UI_Library.PNumberVerified_image_Path).interactable = true;
            OTPHolder.instance.FalsingIsPhoneActuallyVerifiedBool();
            Debug.Log("poopoo the length of the new phone num is " + PlayerState.phone.Length);
            Debug.Log("poopoo this means that the new phone number is not as same as the old one");
        }
        else if(PlayerState.phone == OldPhoneNum)
        {
            PlayerState.phoneVerified = true;
            UIManager.Instance.GetImage(UI_Library.Image, UI_Library.PNumberVerified_image_Path).sprite = FindObjectOfType<MyProfileUI>().verifiedIcon;
            UIManager.Instance.GetButton(UI_Library.Image, UI_Library.PNumberVerified_image_Path).interactable = false;

        }

        pencilButton.SetActive(false);
        arrow.SetActive(false);
        foreach (Dropdown dropdown in dropDowns)
        {
            dropdown.interactable = false;
        }

        foreach (InputField ifield in inputFields)
        {
            ifield.interactable = false;
        }
        UIManager.Instance.GetButton(UI_Library.Button, UI_Library.UpdateProfile_button_Path).gameObject.SetActive(false);
        UIManager.Instance.GetButton(UI_Library.Button, UI_Library.EditProfile_button_Path).gameObject.SetActive(true);
        if(PlayerState.phoneVerified)
        {
            UIManager.Instance.GetButton(UI_Library.Image, UI_Library.PNumberVerified_image_Path).interactable = false;
        }
        else if (string.IsNullOrEmpty(PlayerState.phone))
        {
            Debug.Log("Input field for phone is empty");
            UIManager.Instance.GetButton(UI_Library.Image, UI_Library.PNumberVerified_image_Path).interactable = false;
        }
        /*else
        {
            if (OldPhoneNum != inputFields[1].text)
            {
                PlayerState.phoneVerified = false;
                UIManager.Instance.GetImage(UI_Library.Image, UI_Library.PNumberVerified_image_Path).sprite = FindObjectOfType<MyProfileUI>().notVerifiedIcon;
                UIManager.Instance.GetButton(UI_Library.Image, UI_Library.PNumberVerified_image_Path).interactable = true;
                Debug.Log("poopoo the length of the new phone num is " + PlayerState.phone.Length);
                Debug.Log("poopoo this means that the new phone number is not as same as the old one");
            }

            

        }*/




        if (PlayerState.emailVerified)
        {
            UIManager.Instance.GetButton(UI_Library.Image, UI_Library.EmailVerified_image_Path).interactable = false;
        }
        else
        {
			UIManager.Instance.GetButton(UI_Library.Image, UI_Library.EmailVerified_image_Path).interactable = true;
		}

        PhoneNumberFieldEmptyOrNotChecker();
        
    }

    public void QuitGame() => Application.Quit();

    public void BuyCard()
    {
        foreach (GameObject panel in shopPanels)
        {
            panel.SetActive(false);
        }

        cardSkinPanel.SetActive(true);
        EventSystem.current.SetSelectedGameObject(cardSkinButton);
    }
    public void CustomBackButtonFunction()
    {
        if(UI_Handler.Instance.isInsideUpdateProfilePanel)
        {
            if (PlayerState.emailVerified)
            {
                UIManager.Instance.GetButton(UI_Library.Image, UI_Library.EmailVerified_image_Path).interactable = false;
            }
            else
            {
                UIManager.Instance.GetButton(UI_Library.Image, UI_Library.EmailVerified_image_Path).interactable = true;
            }
            UI_Handler.Instance.isInsideUpdateProfilePanel = false;
            UI_Handler.Instance.CountryCodeInputField.interactable = false;
            Debug.Log("222 custom back button function worked and the designated isonupdtprofpanel oob is "+ UI_Handler.Instance.isInsideUpdateProfilePanel);
        }
        
    }


    //Social Handle
    public void OpenFB() => Application.OpenURL("https://www.facebook.com/estimation.kingdom.54/");
    public void OpenX() => Application.OpenURL("https://x.com/ESTIMATIONKING1");
    public void OpenIG() => Application.OpenURL("https://www.instagram.com/estimation.kingdom.1/");
    public void OpenYouTube() => Application.OpenURL("https://www.youtube.com/@estimationkingdom6745");
    public void OpenSnapchat() => Application.OpenURL("https://www.snapchat.com");
}