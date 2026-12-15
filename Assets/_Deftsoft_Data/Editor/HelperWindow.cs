using UnityEditor;
using UnityEngine;
using System.Collections;
using System;
using UnityEngine.Networking;
using UnityEditor.SceneManagement;
using Deftsoft;
using Unity.EditorCoroutines.Editor;
using System.IO;

namespace Deftsoft
{
    public class HelperWindow : EditorWindow
    {
        #region HELPER_WINDOW_REGION

        [MenuItem("Window/Helper window")]
        public static void CreateHelperWindow()
        {
            EditorWindow.GetWindow<HelperWindow>("Helper window");
        }

        private GameLibrary GetGameLibrary => Resources.Load("GameLibrary") as GameLibrary;

        public string TournamentID
        {
            private set;
            get;
        }
        public string TournamentStartTime_OffsetMinutes
        {
            private set;
            get;
        }

        private void OnGUI()
        {
            
        }
        #endregion

        #region SCENE_LOADER

        [MenuItem("[DEFTSOFT]/Load Scene/Init Scene")]
        public static void LoadGameInit()
        {
            string scenePath = Application.dataPath + "/_Project_Files/Scenes/GameInit.unity";
            EditorSceneManager.OpenScene(scenePath);
        }

        [MenuItem("[DEFTSOFT]/Load Scene/UI Scene")]
        public static void LoadGameUI()
        {
            string scenePath = Application.dataPath + "/_Project_Files/Scenes/UI_Scene.unity";
            EditorSceneManager.OpenScene(scenePath);
        }

        [MenuItem("[DEFTSOFT]/Load Scene/Game Scene")]
        public static void LoadGame()
        {
            string scenePath = Application.dataPath + "/_Project_Files/Scenes/Game.unity";
            EditorSceneManager.OpenScene(scenePath);
        }

        #endregion

        #region OTHER_UTILITIES

        [MenuItem("[DEFTSOFT]/Clear PlayerPref")]
        public static void DeleteAllPlayerPrefs()
        {
            PlayerPrefs.DeleteAll();
        }

        [MenuItem("[DEFTSOFT]/Game Library")]
        public static void HighlightGameLibrary()
        {
            GameLibrary gameLibrary = (GameLibrary)Resources.Load("GameLibrary", typeof(GameLibrary));
            Selection.objects = new UnityEngine.Object[] { gameLibrary };
            EditorGUIUtility.PingObject(gameLibrary);
        }

        [MenuItem("[DEFTSOFT]/Generate Debugger UI")]
        public static void LoadDebuggerUI()
        {
            GameObject newObj = Instantiate(Resources.Load("DeveloperHelperUI")) as GameObject;
            newObj.name = "DeveloperHelperUI";
            newObj.transform.SetAsLastSibling();
            Undo.RegisterCreatedObjectUndo(newObj, "Create Deftsoft Developer UI");
        }

        #endregion

        public static class Deftsoft_Editor_Utility
        {
            public static void WriteIntoFile(string path, string fileNameWithFormat, string data)
            {
                string filePath = Path.Combine(path, fileNameWithFormat);
                if (File.Exists(filePath)) File.Delete(filePath);

                StreamWriter writer = new StreamWriter(filePath, true);
                writer.Write(data);
                writer.Close();

                //Loading the explorer.
                path = path.Replace(@"/", @"\");
                System.Diagnostics.Process.Start("explorer.exe", "/select," + path);
            }
        }
    }
}
