using UnityEditor;

public class FirebaseDocumentation : EditorWindow
{
	private string message = "Don't Put FirebaseNotificationManager gameobject into another parent,if you want to use it on don't destroy on load";

	private void OnGUI()
	{
		//add instructions here
		EditorGUILayout.LabelField("Don't Put FirebaseNotificationManager gameobject into another parent,if you want to use it on don't destroy on load.");
	}
}
