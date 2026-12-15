using System;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "Deftsoft Facebook Config", menuName = "[DEFTSOFT]/Facebook/Config")]
public class FacebookModuleConfig : ScriptableObject
{
	public string appId;
	public string clientToken;
	public List<FacebookPermissions> permissions = new List<FacebookPermissions>();
}

[Serializable]
public struct FacebookPermissions
{
	public string permissionName;
	[SerializeField] private string description;
	public bool isEnabled;
}
