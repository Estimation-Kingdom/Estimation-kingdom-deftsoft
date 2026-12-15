using System;
using System.Collections.Generic;

namespace apiResponses
{
    [Serializable]
    public class BaseResponse
    {
        public bool success;
        public string message;
    }

    [Serializable]
    public class ErrorResponse : BaseResponse
    {

    }

    #region LOGIN RESPONSE

    [Serializable]
    public class LoginData
    {
        public string token;
    }

    [Serializable]
    public class LoginResponse : BaseResponse
    {
        public LoginData data;
    }
    #endregion

    #region REGISTER WITH EMAIL

    [Serializable]
    public class RegisterWithEmailResponse : BaseResponse { }

    #endregion

    #region CREATE NEW PROFILE

    [Serializable]
    public class CreateNewProflileResponse : BaseResponse { }
    #endregion

    #region LOGOUT

    [Serializable]
    public class LogoutResponse : BaseResponse { }

    #endregion

    #region Forgot Password

    [Serializable]
    public class ForgotPassword : BaseResponse { }

    #endregion

    #region Verify Forgot Password

    [Serializable]
    public class Data
    {
        public string token;
    }

    [Serializable]
    public class VerifyForgotPassword : BaseResponse
    {
        public Data data;
    }

    #endregion

    #region Restore Password

    public class RestorePassword : BaseResponse { }

    #endregion

    #region Get Profile

    [Serializable]
    public class ProfileData
    {
        public string _id;
        public string countryCode;
        public string phone;
        public bool phoneVerified;
        public string email;
        public bool emailVerified;
        public string userName;
        public string name;
        public DateTime dob;
        public string image;
        public string avatarId;
        public string country;
        public int coins;
        public int diamonds;
        public int yellowDiamond;
        public int redDiamond;
        public int blueDiamond;
        public int xp;
        public string imageType;
        public int badge;
        public bool isSubscribed;
        public int notificationCount;
    }

    [Serializable]
    public class GetProfile
    {
        public bool success;
        public string message;
        public ProfileData data;
    }

    #endregion

    #region Update Profile

    [Serializable]
    public class UpdateProifleResponse : BaseResponse { }
    #endregion

    #region Update Reward

    [Serializable]
    public class UpdateReward : BaseResponse { }

    #endregion

    #region Delete Account

    [Serializable]
    public class DeleteAccount : BaseResponse { }

    #endregion

    #region Change Password

    [Serializable]
    public class ChangePassword : BaseResponse { }

    #endregion

    #region Create Room Response

    [Serializable]
    public class CreateRoomData
    {
        public List<UserList> list;
        public string roomId;
        public string TableType;
    }

    [Serializable]
    public class UserList
    {
        public string _id;
        public string email;
        public string userName;
        public string image;
        public string imageType;
        public string avatarId;
    }


    [Serializable]
    public class CreateRoomResponse : BaseResponse
    {
        public CreateRoomData data;
    }

    #endregion

    #region Send Invitation Response

    [Serializable]
    public class SendInvitationResponse
    {
        public string message;
    }

    #endregion

    #region Send Invite
    [Serializable]
    public class SendInvite
    {
        public string roomId;
        public List<string> playerIds = new List<string>();
    }
    #endregion

    #region Score Sheet

    [Serializable]
    public class ScoreSheet
    {
        public List<PlayerName> roomDetails;
        public List<RoundData> matchDetails;
    }

    [Serializable]
    public class PlayerName
    {
        public string userName;
        public string _id;
    }

    [Serializable]
    public class RoundData
    {
        public int roundNumber;
        public int differenceOfTricks;
        public bool isSayyada;
        public bool isDoubleScore;
        public bool isQuadScore;
        public List<PlayerScores> playersData;
    }

    [Serializable]
    public class PlayerScores
    {
        public string player;
        public int estimatedTrickCount;
        public bool isDashCall;
        public int score;
        public bool isRisk;
        public bool isDoubleRisk;
        public bool isWith;
        public bool isCallBidder;
        public string trumpSuit;
    }


    #endregion

    #region ShopData

    [Serializable]
    public class ShopData
    {
        public string _id;
        public string itemType;
        public string name;
        public int count;
        public int coins;
        public bool isPurchase;
    }

    [Serializable]
    public class ShopResponse
    {
        public bool success;
        public string message;
        public List<ShopData> data;
    }

    #endregion

    #region PlayerStatistics

    [Serializable]
    public class StatsData
    {
        public string _id;

        public int totalMatches;

        public int totalKing;

        public int totalSubKing;

        public int totalSubKoz;

        public int totalKoz;
    }

    [Serializable]
    public class PlayerStatisticsResponse
    {
        public bool success;

        public StatsData data;
    }

    #endregion

    #region ------ AddFriend --------

    [Serializable]
    public class GetUsersData
    {
        public string _id; //userid
                           //position
        public string userName; //username
        public string name; //name
        public int score; // xp || level
        public int wins; // numberofwins
        public int coins; // coins
        public int redDiamond; // diamonds
        public int blueDiamond; // diamonds
        public int yellowDiamond; // diamonds
        public int badgeCount;

        public string image; //userprofileimage
        public string avatarId;
        public string imageType; //imageType?avatar/image

        public bool isFriend;
        public bool requestSent;
        public bool requestReceived;
    }

    [Serializable]
    public class GetUsersDataResponse : BaseResponse
    {
        public List<GetUsersData> data;
    }
    #endregion ------ AddFriend --------

    #region ------ MyFriends --------

    [Serializable]
    public class GetMyFriendsData
    {
        public string _id; //userid
                           //position
        public string userName; //username
        public string name; //name
        public string image; //userprofileimage
        public string imageType; //imageType?avatar/image
        public int score; //xp || level
        public int wins; // numberofwins
        public int coins; //coins
        public int redDiamond; //diamonds
        public int yellowDiamond; //diamonds
        public int blueDiamond; //diamonds
        public string avatarId;

    }

    [Serializable]
    public class GetMyFriendsDataResponse : BaseResponse
    {
        public List<GetMyFriendsData> data;
    }
    #endregion ------ MyFriends --------

    #region ------ FriendRequests --------

    [Serializable]
    public class GetFriendRequestsData
    {
        public string _id; //userid
                           //position
        public string userName; //username
        public string name; //name
        public string image; //userprofileimage
        public string imageType; //imageType?avatar/image
        public int score; //xp || level
        public int wins; // numberofwins
        public int coins; //coins
        public int redDiamond; //diamonds
        public int blueDiamond; //diamonds
        public int yellowDiamond; //diamonds
        public string avatarId;

    }

    [Serializable]
    public class GetFriendRequestsDataResponse : BaseResponse
    {
        public List<GetFriendRequestsData> data;
    }
    #endregion ------ FriendRequests --------

    #region ------ ShareRoomIDFriends --------

    [Serializable]
    public class ShareRoomIDFriendsData
    {
        public string _id; //userid
                           //position
        public string userName; //username
        public string name; //name
        public string image; //userprofileimage
        public string avatarId; //userprofileimage
        public string imageType; //imageType?avatar/image
        public int score; //xp || level
        public int wins; // numberofwins
        public int coins; //coins
        public int diamonds; //diamonds

    }

    [Serializable]
    public class ShareRoomIDFriendsDataResponse : BaseResponse
    {
        public List<ShareRoomIDFriendsData> data;
    }
    #endregion ------ MyFriends --------

    #region Add Friend

    [Serializable]
    public class AddFriend : BaseResponse { }

    #endregion

    #region UnSend Friend

    [Serializable]
    public class UnSendFriend : BaseResponse { }

    #endregion

    #region UnFriend

    [Serializable]
    public class UnFriend : BaseResponse { }

    #endregion

    #region Accept Friend Request

    [Serializable]
    public class AcceptFriend : BaseResponse { }

    #endregion

    #region Reject Friend Request

    [Serializable]
    public class RejectFriend : BaseResponse { }

    #endregion

    #region ------- Firebase Notification -----------
    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class FriendFirebaseNotification
    {
        public string from;
        public string to;
        public string title;
    }
    #endregion ------- Firebase Notification -----------

    #region LEADERBOARD_RESPONSES

    [Serializable]
    public class LeaderboardData
    {
        public string _id;
        public string userName;
        public string name;
        public string image;
        public string imageType; //imageType?avatar/image
        public int score;
        public int wins;
        public int coins;
        public int diamonds;
    }

    [Serializable]
    public class LeaderBoardResponse : BaseResponse
    {
        public List<LeaderboardData> data;
    }
    #endregion

    [Serializable]
    public class GetNotificationList : BaseResponse
    {
        public List<Notifications> data;
    }

    [Serializable]
    public class Notifications 
    {
        public string description;
    }
}