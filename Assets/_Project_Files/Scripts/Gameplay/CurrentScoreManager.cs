using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CurrentScoreManager : MonoBehaviour
{
	public Text CurrentRoundScoreText;
	public Image CurrentRoundScoreSprite;

	public List<Text> playerScore;

	public List<Image> trumpSuitImage;

	public List<Image> RiskOrDoubleRiskImage;

	public Sprite riskImage;
	public Sprite doubleRiskImage;
	public Sprite withTag;

	public Text DifferenceOfTricks;

	public Text DoubleScoreText;

	public GameObject Line;

}
