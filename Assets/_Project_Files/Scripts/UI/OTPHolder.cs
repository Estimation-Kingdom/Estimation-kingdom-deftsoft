using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class OTPHolder : MonoBehaviour
{
	public InputField[] otpInputFields;

	public Sprite verified;
	public Button okButton;
	private bool isPhoneActuallyVerified;
	public static OTPHolder instance;



    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    private void OnEnable()
	{
		// Clear all input fields and make only the first one interactable
		okButton.onClick.AddListener(OnClickOkButton);
		ClearAllFields();
		SetInteractableField(0);
	}

	private void ClearAllFields()
	{
		foreach (InputField inputField in otpInputFields)
		{
			inputField.text = ""; // Clear the field
			inputField.interactable = false; // Disable interaction
		}
	}

	private void SetInteractableField(int index)
	{
		if (index < otpInputFields.Length)
		{
			otpInputFields[index].interactable = true; // Make the current field interactable
			otpInputFields[index].Select(); // Focus on the current field
		}
	}

	public void OnInputChanged(int fieldIndex)
	{
		// Check if the current field has 1 character
		if (otpInputFields[fieldIndex].text.Length == 1)
		{
			SetInteractableField(fieldIndex + 1); // Enable the next field
		}
	}

	public void FalsingIsPhoneActuallyVerifiedBool()
	{
		isPhoneActuallyVerified = false;
        Debug.Log("<color=yellow>The isPhonwActuallyVerified was switched to FLASE </color>");
    }

	public void OnClickOkButton()
	{
		Debug.Log("OTP" + GetCombinedOTP());
		if (GetCombinedOTP().Length == 6)
		{
			Dictionary<string, object> param = new Dictionary<string, object>
		{
			{"otp",int.Parse(GetCombinedOTP())},
		};
			SessionManager.Instance.VerifiyPhone(param, onSuccess: (response, responseCode) =>
			{
				Debug.Log("Response" + response);
				SessionManager.Instance.GetUserProfile(null);
				this.gameObject.SetActive(false);
				UIManager.Instance.GetImage(UI_Library.Image, UI_Library.PNumberVerified_image_Path).sprite = verified;
				//Below written statement is a makeshift solution
                UIManager.Instance.GetButton(UI_Library.Image, UI_Library.PNumberVerified_image_Path).interactable = false;
				isPhoneActuallyVerified = true;
				Debug.Log("<color=yellow>The isPhonwActuallyVerified was switched to TRUE </color>");
            }, onError: (errorResponse, errorCode) =>
			{
				Debug.Log("Error" + errorResponse);
				if(!isPhoneActuallyVerified)
				{
                    HelperUtil.ShowMessage("Please enter correct OTP.", "الرجاء إدخال كلمة المرور الصحيحة");
                }
				
				this.gameObject.SetActive(false);
			});
		}
		else
		{
			HelperUtil.ShowMessage("Please Enter 6 digit OTP.", "الرجاء إدخال كلمة المرور لمرة واحدة (OTP) المكونة من 6 أرقام");
		}
	}

	private string GetCombinedOTP()
	{
		string combinedOTP = "";
		for (int i = 0; i < otpInputFields.Length; i++)
		{
			combinedOTP += otpInputFields[i].text;
		}
		return combinedOTP;
	}
}
