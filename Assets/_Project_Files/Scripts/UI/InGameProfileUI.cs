using UnityEngine;
using UnityEngine.UI;

public class InGameProfileUI : MonoBehaviour
{
    [SerializeField] private Image dp;
    [SerializeField] private Text username;
    [SerializeField] private Text country;
    [SerializeField] private Text email;
    [SerializeField] private Text xp;


    private void OnEnable()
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

        username.text = PlayerState.name;
        country.text = PlayerState.country;
        email.text = PlayerState.email;
        xp.text = PlayerState.xp.ToString();
    }
}
