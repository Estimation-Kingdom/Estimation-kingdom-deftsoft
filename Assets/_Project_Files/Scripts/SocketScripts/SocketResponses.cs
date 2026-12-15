using System;
using System.Collections.Generic;

namespace deftsoft.socket.responses
{
    #region Error

    [Serializable]
    public class ErrorResponse
    {
        public string message;
        public int status;
    }

    #endregion

    #region Join_Room

    [Serializable]
    public class Player
    {
        public string _id;
        public string userName;
        public string image;
        public string socketId;
        public string avatarId;
        public string imageType;
    }

    [Serializable]
    public class JoinRoomResponse
    {
        public List<Player> players;
        public bool start;
        public string _id;
        public int leftTime;
    }

    #endregion

    #region Game_Start

    [Serializable]
    public class Card
    {
        public string cardId;
        public int cardValue;
    }

    [Serializable]
    public class MatchStartResponse
    {
        public string matchId;
        public List<Card> cards;
        public int round;
        public string distributer;
        public string numberOfRounds;
        public string timeForEveryMove;
        public string trumpSuit;
        public string tableType;
        public bool colorRound;
        public bool isQuadScore;
        public bool isDoubleScore;
    }
    [Serializable]
    public class AvoidTagResponse
    {
		public List<string> avoidPlayers;
	}
	#endregion

	#region Play_Card

	[Serializable]
    public class PlayCardResponse
    {
        public string card;
        public string playerId;
    }


    #endregion

    #region Dash_Call

    public class DashCallResponse
    {
        public bool dashCall;
        public string player;
    }


    #endregion

    #region Turn_Switch

    [Serializable]
    public class TurnSwitchResponse
    {
        public string turn;
        public bool dashCall;
        public bool bidRound;
        public bool estimationRound;
        public bool gamePlay; 
        public bool colorRound;
        public bool nextPlayer;

        /// <summary>
        /// picchle bande ne yhi kiya estimate
        /// </summary>
        public int number;
        public string trumpSuit;

        /// <summary>
        /// used for estimation's restrictions
        /// </summary>
        public int callBiderNumber;
        public List<string> withPlayer;
    }


    #endregion

    #region BidCall

    public class BidCallResponse
    {
        public string player;
        public bool isPass;
        public int number;
        public string trumpSuit;
    }


    #endregion

    #region EstimationRound

    [Serializable]
    public class EstimationResponse
    {
        public int number;
        public string player;
        public bool lastPlayer;
        public int callBider;
        public int thirteenAddBy;
        public string trumpSuit;
        public string callBiderPlayer;
        public string with;
        public List<string> withPlayer;
        public List<string> dash;
        public bool doubleRisk;
        public bool risk;
    }


	#endregion

	#region ColorRound

	[Serializable]
	public class ColorRoundResponse
	{
		public int number;
		public string player;
		public bool lastPlayer;
		public int callBider;
		public int thirteenAddBy;
		public string trumpSuit;
		public string callBiderPlayer;
		public string with;
		public List<string> withPlayer;
		public List<string> dash;
		public bool doubleRisk;
		public bool risk;
	}


	#endregion

	#region TrickResponse

	/// <summary>
	/// win/estimationNumber for all the players and for callBidder it is, win/callBiderValue
	/// </summary>
	[Serializable]
    public class TrickResponse
    {
        public string trickPlayer;
        public int estimationNumber;
        public string callBider;
        public string callBiderValue;
        public int win;
    }


    #endregion

    #region InvitedResponse

    public class InviationResponse
    {
        public string roomId;
        public string message;
        public string tableType;
    }

    #endregion

    #region Round Result

    [Serializable]
    public class RoundResultResponse
    {
        public List<Score> scores;
        public bool isSayyada;
        public bool scoreDifference;

	}

    [Serializable]
    public class Score
    {
        public string player;
        public int score;
    }


    #endregion

    #region GameResult

    [Serializable]
    public class GameResultResponse
    {
        public List<ScoreData> scores;
        public int winCoins;
    }

    [Serializable]
    public class ScoreData
    {
        public string player;
        public int score;
        public int xp;
    }



	#endregion

	#region Chat

	[Serializable]
	public class ChatResponse
	{
		public string message;
		public string userId;
	}

	#endregion

	#region AudioClips

	[Serializable]
	public class AudioClipResponse
	{
		public string message;
		public string receiverId;
		public string type;
        public string senderId;
	}

	#endregion

	#region Gift

	[Serializable]
	public class GiftResponse
	{
		public string message;
		public string receiverId;
        public string type;
        public string senderId;
	}

    #endregion

    #region ScoreDifference
    [Serializable]
    public class ScoreDifference
    {
        public bool scoreDifference;
    }
    #endregion

    #region Notifications

    [Serializable]
    public class NotificationsCount
    {
        public int notificationCount;
    }

    #endregion
}