using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RemoveLoadingScreen : MonoBehaviour
{
    public GameObject MainMenuScreen;
    void OnEnable()
    {
        HelperUtil.CallAfterDelay(() =>
        {
            if(this.gameObject.activeInHierarchy)
            {
                MainMenuScreen.SetActive(true);
                //SessionManager.Instance.GetUserProfile(null);

                this.gameObject.SetActive(false);
            }
        }, 2f);
    }
}
