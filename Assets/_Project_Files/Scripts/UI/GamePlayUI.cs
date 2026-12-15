using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GamePlayUI : MonoBehaviour
{
    [SerializeField] GameObject dashCallImage;

    private void OnEnable()
    {
        dashCallImage.SetActive(true);
    }
}
