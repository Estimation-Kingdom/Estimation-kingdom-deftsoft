using GameLibrary_Exclusive;
using System.Collections.Generic;
using UnityEngine;

namespace Deftsoft
{
	[CreateAssetMenu(fileName = "GameLibrary", menuName = "Deftsoft/GameLibrary", order = 1)]
	public class GameLibrary : ScriptableObject
	{
		#region BACKEND_SETTINGS

		#region BUILD_SETTING

		public bool isDebuggable;

		#endregion

		[Header("Backend Settings")]
		[SerializeField] private ServerType serverType;
		public string RESTAPIProtocol = "http://";
		public string SocketProtocol = "ws://";
		private string SocketAdditionalURLData = "socket.io/?EIO=3&transport=websocket";
		[SerializeField] private string localURL;
		[SerializeField] private string staggingURL;
		[SerializeField] private string liveURL;

		[Header("Notifications")]
		public GameObject notificationPrefab;

		private string _fetchedRestAPIURL = string.Empty;
		public string GetRestAPIURL
		{
			get
			{
				if (string.IsNullOrEmpty(_fetchedRestAPIURL))
				{
					if (serverType == ServerType.Local) _fetchedRestAPIURL = RESTAPIProtocol + localURL;
					else if (serverType == ServerType.Staging) _fetchedRestAPIURL = RESTAPIProtocol + staggingURL;
					else if (serverType == ServerType.Live) _fetchedRestAPIURL = RESTAPIProtocol + liveURL;
				}
				return _fetchedRestAPIURL;
			}
		}

		private string _fetchedSocketURL = string.Empty;
		public string GetSocketURL
		{
			get
			{
				if (string.IsNullOrEmpty(_fetchedSocketURL))
				{
					if (serverType == ServerType.Local) _fetchedSocketURL = "ws://192.168.3.111:9073/socket.io/?EIO=3&transport=websocket";
					//if (serverType == ServerType.Staging) _fetchedSocketURL = "ws://1.6.98.141:9073/socket.io/?EIO=3&transport=websocket"/*SocketProtocol + staggingURL + SocketAdditionalURLData*/;
					else if (serverType == ServerType.Live) _fetchedSocketURL = SocketProtocol + liveURL + SocketAdditionalURLData;
				}
				return _fetchedSocketURL;
			}
		}

		#endregion

		#region PLAYERPREFS_SETTINGS

		/// <summary>
		/// Saves keys that can be deleted when player prefs cleared.
		/// </summary>
		[Header("PlayerPrefs Settings")][Tooltip("Player pref keys to be deleted")] public List<string> keysToBeDeleted;

		#endregion

		#region SPRITE_DICTIONARY

		[Header("Sprite References")]
		[SerializeField] private List<SpriteData> spriteLibrary;
		private Dictionary<string, Sprite> spriteDictionary = null;
		public Sprite GetSprite(string spriteID)
		{
			if (spriteDictionary == null)
			{
				spriteDictionary = new Dictionary<string, Sprite>();

				for (int i = 0; i < spriteLibrary.Count; i++)
				{
					if (!spriteDictionary.ContainsKey(spriteLibrary[i].uniqueID))
					{
						spriteDictionary.Add(spriteLibrary[i].uniqueID, spriteLibrary[i].sprite);
					}
					else
					{
						Debug.LogError("ERROR: Sprite ID : " + spriteLibrary[i].uniqueID + " already exists in the sprite dictionary.");
					}
				}
			}
			if (spriteDictionary.ContainsKey(spriteID))
			{
				return spriteDictionary[spriteID];
			}
			else
			{
				Debug.LogError("ERROR: Sprite ID : " + spriteID + " does not exists in the sprite dictionary.");
				return null;
			}
		}

		#endregion

		#region AUDIO_DICTIONARY

		[Header("Audio References")]
		[SerializeField] private List<AudioData> audioLibrary;
		private Dictionary<string, AudioClip> audioDictionary = null;
		public AudioClip GetAudioClip(string audioClipID)
		{
			if (audioDictionary == null)
			{
				audioDictionary = new Dictionary<string, AudioClip>();

				for (int i = 0; i < audioLibrary.Count; i++)
				{
					if (!audioDictionary.ContainsKey(audioLibrary[i].uniqueID))
					{
						audioDictionary.Add(audioLibrary[i].uniqueID, audioLibrary[i].audioClip);
					}
					else
					{
						Debug.LogError("ERROR: Audio ID : " + audioLibrary[i].uniqueID + " already exists in the audio dictionary.");
					}
				}
			}

			if (audioDictionary.ContainsKey(audioClipID))
			{
				return audioDictionary[audioClipID];
			}
			else
			{
				Debug.LogError("ERROR: Audio ID : " + audioClipID + " does not exists in the audio dictionary.");
				return null;
			}
		}

		#endregion

		#region CARDS_DICTIONARY

		[Header("Cards")]
		[SerializeField] private List<CardData> cards;
		private Dictionary<string, Sprite> cardsDictionary = null;

		public Sprite GetCard(string cardId)
		{
			if (cardsDictionary == null)
			{
				cardsDictionary = new Dictionary<string, Sprite>();

				for (int i = 0; i < cards.Count; i++)
				{
					if (!cardsDictionary.ContainsKey(cards[i].cardName))
					{
						cardsDictionary.Add(cards[i].cardName, cards[i].cardSprite);
					}
					else
					{
						Debug.LogError("ERROR: Card ID : " + cards[i].cardName + " already exists in the audio dictionary.");
					}
				}
			}

			if (cardsDictionary.ContainsKey(cardId))
			{
				return cardsDictionary[cardId];
			}
			else
			{
				Debug.LogError("ERROR: Audio ID : " + cardId + " does not exists in the audio dictionary.");
				return null;
			}
		}

		public List<CardData> GetCards() => cards;

        #endregion

        #region COUNTRIES
        

        [Header("Country References")]
        [SerializeField] private List<Country> countries;

		private Dictionary<string, string> countryCodeDictionary = null;
		private Dictionary<string, Sprite> countryFlags = new Dictionary<string, Sprite>();

		public string GetCountryCode(string countryName)
		{
			if (countryCodeDictionary == null)
			{
				countryCodeDictionary = new Dictionary<string, string>();

				for (int i = 0; i < countries.Count; i++)
				{
					if (!countryCodeDictionary.ContainsKey(countries[i].countryName))
					{
						countryCodeDictionary.Add(countries[i].countryName, countries[i].code);
					}
					else
					{
						Debug.LogError("ERROR: Country Name : " + countries[i].countryName + " already exists in the country code dictionary.");
					}
				}
			}
			if (countryCodeDictionary.ContainsKey(countryName))
			{
				return countryCodeDictionary[countryName];
			}
			else
			{
				Debug.LogError("ERROR: Country name : " + countryName + " does not exists in the country code dictionary.");
				return null;
			}
		}

		public Sprite GetCountryFlag(string country)
		{
			countryFlags.Clear();

			for (int i = 0; i < countries.Count; i++)
			{
				if (!countryFlags.ContainsKey(countries[i].countryName))
				{
					countryFlags.Add(countries[i].countryName, countries[i].flag);
				}
				else
				{
					Debug.LogError("ERROR: Country Name : " + countries[i].countryName + " already exists in the country flag dictionary.");
				}
			}

			if (countryFlags.ContainsKey(country))
			{
				return countryFlags[country];
			}
			else
			{
				Debug.LogError("ERROR: Country name : " + country + " does not exists in the country code dictionary.");
				return null;
			}
		}

		public Sprite GetFlagSprite(string spriteID)
		{
			//var country = countries.Find((countryName) => countryName.countryName == spriteID);
			//if(country.flag != null)
			//{
			//	return country.flag;
			//}
			//else
			//{
			//	Debug.Log(" Nhi mila");
			//	return null;
			//}

			for (int i = 0; i < countries.Count; i++)
			{
				if(countries[i].countryName == spriteID)
				{
					return countries[i].flag;
				}
			}
			Debug.Log(" Nhi mila");
			
			return countries[10].flag; ;
		}

		public List<string> FetchCountries()
		{
			List<string> countries = new List<string>();
			for (int i = 0; i < countries.Count; i++)
			{
				countries.Add(this.countries[i].countryName);
			}
			return countries;
		}

		#endregion

		#region GAMEPLAY_SETTINGS

		//[Header("Gameplay Settings")]

		#endregion

		public void ResetMembers()
		{
			_fetchedRestAPIURL = string.Empty;
			_fetchedSocketURL = string.Empty;
			countryCodeDictionary = null;
			//countryFlags = null;
			spriteDictionary = null;
			audioDictionary = null;
		}

	}
}

namespace GameLibrary_Exclusive
{
	[System.Serializable]
	public struct Country
	{
		public string countryName;
		public string code;
		public Sprite flag;
	}

	[System.Serializable]
	public struct SpriteData
	{
		public string uniqueID;
		public Sprite sprite;
	}

	[System.Serializable]
	public struct AudioData
	{
		public string uniqueID;
		public AudioClip audioClip;
	}

	public enum ServerType
	{
		None,
		Local,
		Staging,
		Live
	}

	[System.Serializable]
	public struct CountryStates
	{
		public string stateName;
	}

	[System.Serializable]
	public struct CardData
	{
		public CardNumber cardNumber;

		public string cardName;
		public CardSuit suit;

		public Sprite cardSprite;
		public Sprite newCardSprite1;
		public Sprite newCardSprite2;
		public Sprite newCardSprite3;
		public Sprite newCardSprite4;
		public Sprite newCardSprite5;
		public Sprite newCardSprite6;
		public int cardID;
		public int cardOrderValue;
	}

}

