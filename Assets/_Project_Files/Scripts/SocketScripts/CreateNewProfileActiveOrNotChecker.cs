using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CreateNewProfileActiveOrNotChecker : MonoBehaviour
{
    
    private void OnEnable()
    {
        if(SocketController.instance!=null)
        {
            SocketController.instance.isCreateProfilePanelActive = true;
            Debug.Log("CreatePanel was Activated");
        }
    }
    private void OnDisable()
    {
        if (SocketController.instance != null)
        {
            SocketController.instance.isCreateProfilePanelActive = false;
            Debug.Log("CreatePanel was Inactivated");
        }
    }
}
