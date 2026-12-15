using UnityEngine;

[CreateAssetMenu(fileName = "ApiConfig", menuName = "Custom/Api Configuration")]
public class ApiConfig : ScriptableObject
{
	public string protocol = "http://";
	public string baseURL = "192.168.3.226:9073";
	public string rootURL = "/api/v1/user/";

	public string GetFullUrl(string endpoint)
	{
		return protocol + baseURL + rootURL + endpoint;
	}
}
