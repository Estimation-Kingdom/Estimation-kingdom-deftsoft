using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ApplicationManager
{
	public static void Reset()
	{
		GameState.ResetMembers();
	}
}

public static class Shop
{
	
}

public static class Settings
{
	public static bool IsSoundActive
	{
		get => PlayerPrefs.GetInt(SavePointsKey.Sound, 1) == 1;
		set => PlayerPrefs.SetInt(SavePointsKey.Sound, value? 1 : 0);
	}

public static float BackgroundVolume
	{
		get => PlayerPrefs.GetFloat(SavePointsKey.BackgroundVolume, 1);
		set => PlayerPrefs.SetFloat(SavePointsKey.BackgroundVolume, value);
	}

	public static float EffectsVolume
	{
		get => PlayerPrefs.GetFloat(SavePointsKey.EffectsVolume, 1);
		set => PlayerPrefs.SetFloat(SavePointsKey.EffectsVolume, value);
	}

	public static float MovementVolume
	{
		get => PlayerPrefs.GetFloat(SavePointsKey.MovementVolume, 1);
		set => PlayerPrefs.SetFloat(SavePointsKey.MovementVolume, value);
	}
}