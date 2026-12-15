using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

public class HowToPlay : MonoBehaviour, IPointerClickHandler
{
    public string Required_GameRules_URL_English = "https://drive.google.com/file/d/1khRIwmhtxy8kuTBHL_aPHDccQR13wDZo/view?usp=sharing";
    public string Required_GameRules_URL_Arabic = "https://drive.google.com/file/d/1LnjHqPHrAKd1byih38H5EN7UJ9QukSd4/view?usp=sharing";
    public void OnPointerClick(PointerEventData eventData)
    {
        Application.OpenURL(Required_GameRules_URL_English);
        /*if (LocaleSelector.Instance.isEnglishSelected)
        {
            Application.OpenURL(Required_GameRules_URL_English);
        }
        else if(!LocaleSelector.Instance.isEnglishSelected)
        {
            Application.OpenURL(Required_GameRules_URL_Arabic);
        }
        //*/
    }

    
}
