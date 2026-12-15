using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using UnityEditor;

public class ButtonSelector : MonoBehaviour
{
	[MenuItem("Tools/Select All Buttons")] // This will add a new menu item in Unity's toolbar
	public static void SelectAllButtonsInScene()
	{
		// Find all Button components in the scene, including inactive ones
		Button[] allButtons = Resources.FindObjectsOfTypeAll<Button>();

		// Filter out objects that are part of prefabs but not in the scene
		allButtons = System.Array.FindAll(allButtons, button => !EditorUtility.IsPersistent(button.transform.root.gameObject));

		// Clear the current selection
		Selection.objects = null;

		if (allButtons.Length > 0)
		{
			// Create an array of GameObjects to store the buttons' GameObjects
			GameObject[] buttonGameObjects = new GameObject[allButtons.Length];

			// Loop through all buttons and store their GameObjects
			for (int i = 0; i < allButtons.Length; i++)
			{
				buttonGameObjects[i] = allButtons[i].gameObject;
			}

			// Select all button GameObjects
			Selection.objects = buttonGameObjects;

			Debug.Log(allButtons.Length + " buttons selected, including inactive ones.");
		}
		else
		{
			Debug.Log("No buttons found in the scene.");
		}
	}
}
