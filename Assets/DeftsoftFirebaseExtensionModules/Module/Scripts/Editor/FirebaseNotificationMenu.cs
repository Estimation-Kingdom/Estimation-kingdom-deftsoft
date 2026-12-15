using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
//using Deftsoft.Extensions.FirebaseNotificationModule;

public class FirebaseNotificationMenu : Editor
{
	[MenuItem("[DEFTSOFT]/Extensions/Firebase/FirebaseNotification Settings")]
	public static void HighlightFirebaseNotificationModule()
	{
		//FirebaseNotificationConfig notificationConfig = (FirebaseNotificationConfig)Resources.Load("FirebaseNotification", typeof(FirebaseNotificationConfig));
		//Selection.objects = new Object[] { notificationConfig };
		//EditorGUIUtility.PingObject(notificationConfig);
	}

	[MenuItem("[DEFTSOFT]/Extensions/Firebase/FirebaseNotification Documentation")]
	public static void ShowDocumentationWindow()
	{
		EditorWindow.GetWindow(typeof(FirebaseDocumentation));
	}
}
