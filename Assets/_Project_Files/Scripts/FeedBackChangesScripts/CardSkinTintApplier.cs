using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CardSkinTintApplier : MonoBehaviour
{
    public GameObject TestCardReference;


    public void DefaultCardSkinSelection()
    {
        //GameManager.Instance.DefaultCardSkinSelection();
        PlayerPrefs.SetString("selectedCardSkin","defaultCardSkin");
        Debug.Log("ABCDE Test");
        //TestCardReference.GetComponent<Image>().color = Color.white;
    }
    public void SecondSkinSelection()
    {
        //GameManager.Instance.SecondCardSkinSelection();
		PlayerPrefs.SetString("selectedCardSkin", "cardSkin1");
		//TestCardReference.GetComponent<Image>().color = Color.red;
		Debug.Log("ABCDE Test");
	}
    public void ThirdSkinSelection()
    {
        //GameManager.Instance.ThirdCardSkinSelection();
		PlayerPrefs.SetString("selectedCardSkin", "cardSkin2");
		//TestCardReference.GetComponent<Image>().color = Color.blue;
		Debug.Log("ABCDE Test");
	}
    public void FourthSkinSelection()
    {
        PlayerPrefs.SetString("selectedCardSkin","cardSkin3");
    }
    public void FifthSkinSelection()
    {
        PlayerPrefs.SetString("selectedCardSkin","cardSkin4");
        
    }
    public void SixthSkinSelection()
    {
        PlayerPrefs.SetString("selectedCardSkin","cardSkin5");
    }
    public void SeventhSkinSlection()
    {
        PlayerPrefs.SetString("selectedCardSkin","cardSkin6");
    }
}
