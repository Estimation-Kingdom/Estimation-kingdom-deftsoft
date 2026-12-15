using CustomSocketIO;
using System;
using UnityEngine;

public class SocketSystem : SocketIOComponent
{
    #region ________________Variables_______________

    //Reciever_Event_Codes_Below:-
    public const string InitSocket_RE = "open";
    public const string Disconnect_RE = "disconnect";
    public const string Rejoin = "rejoin";
    public const string Error_RE = "error";
    public const string JoinRoomSuccess_RE = "joinRoomSuccess";
    public const string SelfExitSuccess_RE = "selfExitSuccess";
    public const string RoomDiscard_RE = "roomDiscard";
    public const string MatchStart_RE = "matchStart";
    public const string AvoidPlayer_RE = "avoidPlayers";
    public const string dashCallSuccess_RE = "dashCallSuccess";
    public const string cardPlayedSuccess_RE = "cardPlayedSuccess";
    public const string turn_RE = "turn";
    public const string bidCallSuccess_RE = "bidCallSuccess";
    public const string estimationSuccess_RE = "estimationSuccess";
    public const string trickWonSuccess_RE = "trick";
    public const string invitation_RE = "invitation";
    public const string roundResult_RE = "roundResult";
    public const string gameResult_RE = "gameResult";
    public const string colorRound_RE = "";
    public const string receiveMessage_RE = "receivedMessage";
    public const string onGetAudio_RE = "receivedAudio";
    public const string onGetGift_RE = "receivedGift";
    public const string onScoreDifference_RE = "scoreDifference";
    public const string onNotificationCount_RE = "notificationCount";

    //Sender_Event_Codes_Below:-
    public const string JoinRoom_SE = "joinRoom";
    public const string SelfExit_SE = "selfExit";
    public const string cardPlayed_SE = "cardPlayed";
    public const string dashCall_SE = "dashCall";
    public const string bidCall_SE = "bidCall";
    public const string estimation_SE = "estimation";
    public const string colorRound_SE = "colorRoundEstimationBid";

    #endregion Variables

    #region ________________Events_________________

    public event Action<bool> onLogInToSocketServer;
    public event Action<string> onError;
    public event Action<string> onJoinRoomSuccess;
    public event Action<string> onRoomDiscard;
    public event Action<string> onMatchStart;
    public event Action<string> onAvoidTagApply;
    public event Action<string> onSelfExit;
    public event Action<string> onCardPlayedSuccess;
    public event Action<string> onDashCallSuccess;
    public event Action<string> onTurnSwitch;
    public event Action<string> bidCallSuccess;
    public event Action<string> estimationSuccess;
    public event Action<string> trickWonSuccess;
    public event Action<string> onInvited;
    public event Action<string> onRoundEndResult;
    public event Action<string> onGameEndResult;
    public event Action<string> onColorRoundSuccess;
    public event Action<string> onReceiveMessage;
    public event Action<string> onGetAudio;
    public event Action<string> onGetGift;
    public event Action<string> onScoreDifference;
    public event Action<string> onNotificationCount;

    #endregion Events

    #region __________________Unity CallBacks________________

    public override void Start()
    {
        base.Start();
        SetupEvents();
    }

    public override void Update()
    {
        base.Update();
    }

    #endregion

    #region _______________________Network Client Code____________________

    public virtual void SendMessageToServer(string key, string value)
    {
        Emit(key, value);
    }
    public void ExitThePreviousUser()
    {
        Debug.Log("<color=red>Disconnected from socket server</color>");
        onLogInToSocketServer(false);
    }

    private void SetupEvents()
    {
        ////When application get connected with Socket 
        On(InitSocket_RE, (E) =>
        {
            Debug.Log("<color=green>Connected to socket server</color>");
            SocketController.instance.isDisconnectedFromSocket = false;
            onLogInToSocketServer(true);
        });

        On(Disconnect_RE, (E) =>
        {
            Debug.Log("<color=red>Disconnected from socket server</color>");
            SocketController.instance.isDisconnectedFromSocket = true;
            onLogInToSocketServer(false);
        });

        On(Error_RE, (E) =>
        {
            Debug.Log("Error::: " + E.data.ToString());
            /*if (E.data.ToString() == "Host has left the room.")
            {
                Debug.Log("<Color==red>Host has left the room.</color>");
            }*/
            
            onError?.Invoke(E.data.ToString());
            
        });

        On(JoinRoomSuccess_RE, (E) =>
        {
            Debug.Log("Join room sucsess::: " + E.data.ToString());
            onJoinRoomSuccess?.Invoke(E.data.ToString());
        });

        On(RoomDiscard_RE, (E) =>
        {
            Debug.Log("Room discard::: " + E.data.ToString());
            onRoomDiscard?.Invoke(E.data.ToString());
        });

        On(MatchStart_RE, (E) =>
        {
            Debug.Log("Match start::: " + E.data.ToString());
            onMatchStart?.Invoke(E.data.ToString());
        });
        On(AvoidPlayer_RE, (E) =>
        {
            Debug.Log("AvoidPlayer selection start::: " + E.data.ToString());
            onAvoidTagApply?.Invoke(E.data.ToString());
        });

        On(SelfExitSuccess_RE, (E) =>
        {
            Debug.Log("Self Exit::: " + E.data.ToString());
            onSelfExit?.Invoke(E.data.ToString());
        });

        On(cardPlayedSuccess_RE, (E) =>
        {
            Debug.Log("Card Played::: " + E.data.ToString());
            onCardPlayedSuccess?.Invoke(E.data.ToString());
        });

        On(dashCallSuccess_RE, (E) =>
        {
            Debug.Log("DashCall::: " + E.data.ToString());
            onDashCallSuccess?.Invoke(E.data.ToString());
        });

        On(turn_RE, (E) =>
        {
            // Debug.Log("turnSwitch::: " + E.data.ToString());
            onTurnSwitch?.Invoke(E.data.ToString());
        });

        On(bidCallSuccess_RE, (E) =>
        {
            Debug.Log("bid call success::: " + E.data.ToString());
            bidCallSuccess?.Invoke(E.data.ToString());
        });

        On(estimationSuccess_RE, (E) =>
        {
            Debug.Log("estimation success::: " + E.data.ToString());
            estimationSuccess?.Invoke(E.data.ToString());
        });

        On(trickWonSuccess_RE, (E) =>
        {
            Debug.Log("trick won success::: " + E.data.ToString());
            trickWonSuccess?.Invoke(E.data.ToString());
        });

        On(invitation_RE, (E) =>
        {
            Debug.Log("Got Invited ::: " + E.data.ToString());
            onInvited?.Invoke(E.data.ToString());
        });

        On(roundResult_RE, (E) =>
        {
            Debug.Log("Round End Scores ::: " + E.data.ToString());
            onRoundEndResult?.Invoke(E.data.ToString());
        });

        On(gameResult_RE, (E) =>
        {
            Debug.Log("Game End Scores ::: " + E.data.ToString());
            onGameEndResult?.Invoke(E.data.ToString());
        });

        On(colorRound_RE, (E) =>
        {
            Debug.Log("Color Round Response ::: " + E.data.ToString());
            onColorRoundSuccess?.Invoke(E.data.ToString());
        });

        On(receiveMessage_RE, (E) =>
        {
            Debug.Log("Message Response ::: " + E.data.ToString());
            onReceiveMessage?.Invoke(E.data.ToString());
        });

        On(onGetAudio_RE, (E) =>
        {
            Debug.Log("Message Response ::: " + E.data.ToString());
            onGetAudio?.Invoke(E.data.ToString());
        });

        On(onGetGift_RE, (E) =>
        {
            Debug.Log("Message Response ::: " + E.data.ToString());
            onGetGift?.Invoke(E.data.ToString());
        });

        On(onScoreDifference_RE, (E) =>
        {
            Debug.Log("Message Response ::: " + E.data.ToString());
            onScoreDifference?.Invoke(E.data.ToString());
        });

        On(onNotificationCount_RE, (E) =>
        {
            Debug.Log("Notification Response ::: " + E.data.ToString());
            onNotificationCount?.Invoke(E.data.ToString());
        });
    }

    #endregion
}