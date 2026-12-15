using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MakeButtonInteractable : MonoBehaviour
{
	[SerializeField] private Button loginButton;
	[SerializeField] private InputField email;
	[SerializeField] private InputField password;

	private void OnEnable()
	{
		loginButton.interactable = true;
		email.text = string.Empty;
		password.text = string.Empty;
	}
}
