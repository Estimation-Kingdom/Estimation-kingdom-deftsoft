using UnityEngine;
using UnityEngine.UI;

public class TopThreePlayerBoardItem : MonoBehaviour
{
	// according to UI Terms
	public Text position; // _id
	public Text username; // userName
	public Text xp; // name
	public Image flag; // image
	public Text numberofwins; // score

	public void SetUserData(string _postion, string _username, string _xp, string _image, string _score)
	{
		position.text = _postion;
		username.text = _username;
		xp.text = _xp;
		// Set the Image Also In Future instead of null value.
		// flag = null;
		numberofwins.text = _score;

	}
}