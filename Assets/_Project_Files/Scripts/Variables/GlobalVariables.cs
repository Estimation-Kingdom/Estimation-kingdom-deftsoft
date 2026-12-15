using System.Collections.Generic;
using UnityEngine;

public static class GlobalVariables
{
    [Header("OfflineGameModeFilters")]
    public static int timeForEveryMove = 15;
    public static int numberOfRounds = 18;
    public static string TableType = "Burj Khalifa";
    public static int TableTypeCost = 200;
    public static int BadgeCount = 0;
    public static string cardSkin = string.Empty;

    public static List<deftsoft.socket.responses.Player> playerList = new List<deftsoft.socket.responses.Player>();

    public static List<T> RotateListByIndex<T>(List<T> list, int index)
    {
        if (list == null || list.Count == 0)
        {
            return list; // Return the list as is if it's empty or null
        }

        int n = list.Count;
        index = index % n; // Normalize index in case it's larger than the list size

        // If index is negative, convert it to positive equivalent
        if (index < 0)
        {
            index += n;
        }

        // Rotate the list
        List<T> rotatedList = new List<T>();
        rotatedList.AddRange(list.GetRange(index, n - index));
        rotatedList.AddRange(list.GetRange(0, index));

        return rotatedList;
    }
}
