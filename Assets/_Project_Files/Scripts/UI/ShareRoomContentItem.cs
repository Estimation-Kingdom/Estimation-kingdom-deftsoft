using UnityEngine;
using UnityEngine.UI;

public class ShareRoomContentItem : MonoBehaviour
{
    public Text playerName;
    public Text winsCount;
    [HideInInspector] public string playerID;
    public Text invitationText;
    public Image dp;
    public Button shareBtn;
}
