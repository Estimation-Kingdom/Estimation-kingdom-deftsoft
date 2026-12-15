using deftsoft.socket.responses;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AddFriendDuringGameplay : MonoBehaviour
{
	public void AddFriend(Player player)
	{
		SessionManager.Instance.AddFriend(player.id, onSuccess: (response, errorResponse) =>
		{
			HelperUtil.ShowMessage("Friend request has been sent to " + player.playerName+".", "تم إرسال طلب الصداقة إلى" + player.playerName);
		}, onError: (response, errorResponse) =>
		{
			ErrorResponse errorResponse1 = JsonUtility.FromJson<ErrorResponse>(response);

			HelperUtil.ShowMessage(errorResponse1.message);
		});
	}
}
