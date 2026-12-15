using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BadgesManager : MonoBehaviour
{
	public static BadgesManager instance;

	public List<BadgesInfo> badgesManagerAtMainuMenu = new List<BadgesInfo>();
	public List<BadgesInfo> badgesManagerAtProfile = new List<BadgesInfo>();

	private void Awake()
	{
		if(instance == null)
		{
			instance = this;
		}
	}

	public void MangerBadgesAtMainuMenu(int BadgeCount)
	{
		int index = 0;
		for (int i = 0; i < badgesManagerAtMainuMenu.Count; i++)
		{
			if(index > BadgeCount)
			{
				badgesManagerAtMainuMenu[i].badgeImage.sprite = badgesManagerAtMainuMenu[i].unSelected;
			}
			else
			{
				badgesManagerAtMainuMenu[i].badgeImage.sprite = badgesManagerAtMainuMenu[i].selected;
			}
			index++;
		}
	}

	public void MangerBadgesAtProfile(int BadgeCount)
	{
		int index = 0;
		for (int i = 0; i < badgesManagerAtProfile.Count; i++)
		{
			if (index > BadgeCount)
			{
				badgesManagerAtProfile[i].badgeImage.sprite = badgesManagerAtProfile[i].unSelected;
			}
			else
			{
				badgesManagerAtProfile[i].badgeImage.sprite = badgesManagerAtProfile[i].selected;
			}
			index++;
		}
	}
}

[Serializable]
public class BadgesInfo
{
	public Image badgeImage;
	public Sprite unSelected;
	public Sprite selected;
}
