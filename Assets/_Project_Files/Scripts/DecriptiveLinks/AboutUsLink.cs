using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;

public class AboutUsLink : MonoBehaviour, IPointerClickHandler
{
    public string About_Us_Url = "https://drive.google.com/file/d/1ba26_9QjscfkW8JS8gdP42hKUlDRJVIT/view?usp=sharing";
    
    public void OnPointerClick(PointerEventData eventData)
    {
        Application.OpenURL(About_Us_Url);
        //throw new System.NotImplementedException();
    }
    public void DoingTheSameAsAbove()
    {
        Application.OpenURL(About_Us_Url);
    }
}
