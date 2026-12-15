using deftsoft.socket.responses;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ChatManager1 : MonoBehaviour
{
    public InputField message;

	private void OnEnable()
	{
		message.text = string.Empty;
	}

	public void SendChat()
    {
		if(message.text.Length>0)
		{
			Dictionary<string, object> chatParams = new Dictionary<string, object>
			{
				{"matchId",GameInfo.matchID },
				{"message",message.text }
			};
			SessionManager.Instance.SendChat(chatParams, (response, responseCode) =>
			{
				Debug.Log("chat response::::" + response);
			}, (errorResponse, errorCode) =>
			{
				Debug.Log("chat response::::" + errorResponse);
			});
		}
		else
		{
			HelperUtil.ShowMessage("Please enter message in messgae box.", "الرجاء إدخال الرسالة في مربع الرسائل", hidePrimaryButton: false);
		}
    }
}
