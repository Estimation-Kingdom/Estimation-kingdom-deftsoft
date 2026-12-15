using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using System.IO;
using System.Linq;
using System.Collections.Generic;

public class SceneQuickAccessWindow : EditorWindow
{
    private string sceneSearchFilter = "";
    private Vector2 scrollPosition;
    private int selectedTab = 0;
    private readonly string[] tabs = { "All Scenes", "Favorites" };
    private readonly string[] sortOptions = { "Name", "Path", "Date Modified" };
    private int selectedSortOption = 2; // Default to Date Modified
    private bool ascendingSort = false;

    private List<string> favoriteScenes = new List<string>();
    private IEnumerable<string> allScenesCache;

    private int currentPage = 0;
    private const int itemsPerPage = 10;

    private Dictionary<string, Texture2D> scenePreviewCache = new Dictionary<string, Texture2D>();

    [MenuItem("Tools/Scene Quick Access")]
    public static void ShowWindow()
    {
        GetWindow<SceneQuickAccessWindow>("Scene Quick Access");
    }

    private void OnEnable()
    {
        try
        {
            LoadFavorites();
            EditorApplication.projectChanged += OnProjectChanged;
            RefreshAllScenesCache();

            // Default to Favorites tab if it is not empty
            if (favoriteScenes.Count > 0)
            {
                selectedTab = 1;
            }
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"Error during OnEnable: {ex.Message}");
        }
    }

    private void OnDisable()
    {
        EditorApplication.projectChanged -= OnProjectChanged;
    }

    private void OnProjectChanged()
    {
        try
        {
            favoriteScenes = favoriteScenes.Where(scenePath => File.Exists(scenePath)).ToList();
            SaveFavorites();
            RefreshAllScenesCache();
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"Error during OnProjectChanged: {ex.Message}");
        }
    }

    private void LoadFavorites()
    {
        try
        {
            var favoriteScenesString = EditorPrefs.GetString("FavoriteScenes", "");
            favoriteScenes = favoriteScenesString.Split(';').Where(s => !string.IsNullOrEmpty(s)).ToList();
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"Error during LoadFavorites: {ex.Message}");
        }
    }

    private void SaveFavorites()
    {
        try
        {
            var favoriteScenesString = string.Join(";", favoriteScenes);
            EditorPrefs.SetString("FavoriteScenes", favoriteScenesString);
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"Error during SaveFavorites: {ex.Message}");
        }
    }

    private void RefreshAllScenesCache()
    {
        try
        {
            allScenesCache = AssetDatabase.FindAssets("t:Scene")
                .Select(AssetDatabase.GUIDToAssetPath)
                .ToList();
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"Error during RefreshAllScenesCache: {ex.Message}");
        }
    }

    private IEnumerable<string> GetFilteredScenes()
    {
        var scenes = allScenesCache;
        if (!string.IsNullOrEmpty(sceneSearchFilter))
        {
            scenes = scenes.Where(scenePath => Path.GetFileNameWithoutExtension(scenePath).ToLower().Contains(sceneSearchFilter.ToLower()));
        }

        switch (selectedSortOption)
        {
            case 1: // Sort by Path
                scenes = ascendingSort ? scenes.OrderBy(scenePath => scenePath) : scenes.OrderByDescending(scenePath => scenePath);
                break;
            case 2: // Sort by Date Modified
                scenes = ascendingSort ? scenes.OrderBy(scenePath => File.GetLastWriteTime(scenePath)) : scenes.OrderByDescending(scenePath => File.GetLastWriteTime(scenePath));
                break;
            default: // Sort by Name
                scenes = ascendingSort ? scenes.OrderBy(scenePath => Path.GetFileNameWithoutExtension(scenePath)) : scenes.OrderByDescending(scenePath => Path.GetFileNameWithoutExtension(scenePath));
                break;
        }

        return scenes;
    }

    private Texture2D GetScenePreview(string scenePath)
    {
        if (scenePreviewCache.TryGetValue(scenePath, out var preview))
        {
            return preview;
        }

        try
        {
            preview = AssetPreview.GetAssetPreview(AssetDatabase.LoadAssetAtPath<Object>(scenePath));
            if (preview == null)
            {
                preview = AssetPreview.GetMiniThumbnail(AssetDatabase.LoadAssetAtPath<Object>(scenePath));
            }
            scenePreviewCache[scenePath] = preview;
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"Error during GetScenePreview: {ex.Message}");
        }

        return preview;
    }

    private void OnGUI()
    {
        GUILayout.Space(10);
        GUILayout.Label("Scene Quick Access", new GUIStyle(EditorStyles.boldLabel) { fontSize = 16, alignment = TextAnchor.MiddleCenter });

        GUILayout.Space(10);
        selectedTab = GUILayout.Toolbar(selectedTab, tabs);

        if (selectedTab == 0) // Only show sorting and searching in the "All Scenes" tab
        {
            GUILayout.Space(10);
            EditorGUILayout.BeginHorizontal();
            sceneSearchFilter = EditorGUILayout.TextField("Search", sceneSearchFilter, GUILayout.Height(25));
            if (GUILayout.Button("Clear", GUILayout.Width(50)))
            {
                sceneSearchFilter = "";
            }
            EditorGUILayout.EndHorizontal();

            GUILayout.Space(10);
            EditorGUILayout.BeginHorizontal();
            selectedSortOption = EditorGUILayout.Popup("Sort By", selectedSortOption, sortOptions);
            ascendingSort = EditorGUILayout.Toggle("Ascending", ascendingSort);
            EditorGUILayout.EndHorizontal();
        }

        GUILayout.Space(10);
        scrollPosition = GUILayout.BeginScrollView(scrollPosition);

        try
        {
            switch (selectedTab)
            {
                case 0:
                    DisplaySceneList(GetPagedScenes(GetFilteredScenes()));
                    break;
                case 1:
                    DisplaySceneList(favoriteScenes);
                    break;
            }
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"Error during OnGUI switch case: {ex.Message}");
        }

        GUILayout.EndScrollView();

        if (selectedTab == 0)
        {
            GUILayout.Space(10);
            DrawPaginationControls(GetFilteredScenes().Count());
        }

        GUILayout.Space(10);
        Rect dropArea = GUILayoutUtility.GetRect(0.0f, 70.0f, GUILayout.ExpandWidth(true));
        GUI.Box(dropArea, "Drag and drop scenes here to add to Favorites", new GUIStyle(GUI.skin.box)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = 16,
            fontStyle = FontStyle.Italic,
            border = new RectOffset(2, 2, 2, 2),
            normal = { textColor = Color.white, background = MakeGradientTex(2, 2, new Color(0.1f, 0.1f, 0.1f), new Color(0.1f, 0.1f, 0.1f)) }
        });

        GUILayout.Space(10);
        HandleDragAndDrop(dropArea);
    }

    // Method to create a gradient texture
    private Texture2D MakeGradientTex(int width, int height, Color topColor, Color bottomColor)
    {
        try
        {
            Texture2D tex = new Texture2D(width, height);
            for (int y = 0; y < height; y++)
            {
                Color color = Color.Lerp(topColor, bottomColor, (float)y / height);
                for (int x = 0; x < width; x++)
                {
                    tex.SetPixel(x, y, color);
                }
            }
            tex.Apply();
            return tex;
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"Error during MakeGradientTex: {ex.Message}");
            return null;
        }
    }

    private IEnumerable<string> GetPagedScenes(IEnumerable<string> scenes)
    {
        return scenes.Skip(currentPage * itemsPerPage).Take(itemsPerPage);
    }

    private void DisplaySceneList(IEnumerable<string> scenes)
    {
        foreach (var scenePath in scenes)
        {
            string sceneName = Path.GetFileNameWithoutExtension(scenePath);

            EditorGUILayout.BeginHorizontal();

            // Create a button that spans the entire width except for the button areas
            Rect fullRect = EditorGUILayout.GetControlRect(GUILayout.ExpandWidth(true), GUILayout.Height(40));
            Rect buttonRect = new Rect(fullRect.x, fullRect.y, fullRect.width - 125, fullRect.height);

            GUIStyle buttonStyle = new GUIStyle(GUI.skin.button)
            {
                alignment = TextAnchor.MiddleLeft
            };

            if (GUI.Button(buttonRect, new GUIContent("", "Open Scene"), buttonStyle))
            {
                if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                {
                    EditorSceneManager.OpenScene(scenePath);
                }
            }

            // Draw the content inside the button
            GUI.Label(new Rect(buttonRect.x + 5, buttonRect.y + 5, 30, 30), GetScenePreview(scenePath));
            GUI.Label(new Rect(buttonRect.x + 40, buttonRect.y + 5, buttonRect.width - 45, 30), sceneName, new GUIStyle(EditorStyles.label)
            {
                fontSize = 14,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleLeft,
                wordWrap = true
            });

            if (selectedTab == 1) // Favorites tab
            {
                // Draw the right-side buttons
                if (GUI.Button(new Rect(fullRect.xMax - 120, fullRect.y + 5, 30, 30), new GUIContent(EditorGUIUtility.IconContent("d_Project").image, "Locate in Project")))
                {
                    EditorGUIUtility.PingObject(AssetDatabase.LoadAssetAtPath<Object>(scenePath));
                }

                if (GUI.Button(new Rect(fullRect.xMax - 85, fullRect.y + 5, 30, 30), new GUIContent(EditorGUIUtility.IconContent("d_editicon.sml").image, "Context Menu")))
                {
                    ShowContextMenu(scenePath);
                }

                if (GUI.Button(new Rect(fullRect.xMax - 50, fullRect.y + 5, 30, 30), new GUIContent(EditorGUIUtility.IconContent("Favorite On Icon").image, "Unfavorite")))
                {
                    favoriteScenes.Remove(scenePath);
                    SaveFavorites();
                }
            }
            else // All Scenes tab
            {
                // Draw the right-side buttons
                if (favoriteScenes.Contains(scenePath))
                {
                    if (GUI.Button(new Rect(fullRect.xMax - 120, fullRect.y + 5, 30, 30), new GUIContent(EditorGUIUtility.IconContent("Favorite On Icon").image, "Unfavorite")))
                    {
                        favoriteScenes.Remove(scenePath);
                        SaveFavorites();
                    }
                }
                else
                {
                    if (GUI.Button(new Rect(fullRect.xMax - 120, fullRect.y + 5, 30, 30), new GUIContent(EditorGUIUtility.IconContent("Favorite Icon").image, "Favorite")))
                    {
                        favoriteScenes.Add(scenePath);
                        SaveFavorites();
                    }
                }

                if (GUI.Button(new Rect(fullRect.xMax - 85, fullRect.y + 5, 30, 30), new GUIContent(EditorGUIUtility.IconContent("d_Project").image, "Locate in Project")))
                {
                    EditorGUIUtility.PingObject(AssetDatabase.LoadAssetAtPath<Object>(scenePath));
                }

                if (GUI.Button(new Rect(fullRect.xMax - 50, fullRect.y + 5, 30, 30), new GUIContent(EditorGUIUtility.IconContent("d_editicon.sml").image, "Context Menu")))
                {
                    ShowContextMenu(scenePath);
                }
            }

            EditorGUILayout.EndHorizontal();
            GUILayout.Space(5);
        }
    }

    private void ShowContextMenu(string scenePath)
    {
        GenericMenu menu = new GenericMenu();
        menu.AddItem(new GUIContent("Duplicate Scene"), false, () => DuplicateScene(scenePath));
        menu.AddItem(new GUIContent("Delete Scene"), false, () => DeleteScene(scenePath));
        menu.ShowAsContext();
    }

    private void DuplicateScene(string scenePath)
    {
        try
        {
            string newPath = AssetDatabase.GenerateUniqueAssetPath(scenePath);
            AssetDatabase.CopyAsset(scenePath, newPath);
            AssetDatabase.Refresh();
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"Error during DuplicateScene: {ex.Message}");
        }
    }

    private void DeleteScene(string scenePath)
    {
        try
        {
            if (EditorUtility.DisplayDialog("Delete Scene", "Are you sure you want to delete this scene?", "Yes", "No"))
            {
                AssetDatabase.DeleteAsset(scenePath);
                favoriteScenes.Remove(scenePath); // Ensure scene is removed from favorites if deleted
                SaveFavorites();
                AssetDatabase.Refresh();
            }
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"Error during DeleteScene: {ex.Message}");
        }
    }

    private void HandleDragAndDrop(Rect dropArea)
    {
        Event evt = Event.current;
        try
        {
            switch (evt.type)
            {
                case EventType.DragUpdated:
                case EventType.DragPerform:
                    if (!dropArea.Contains(evt.mousePosition))
                        return;

                    DragAndDrop.visualMode = DragAndDropVisualMode.Copy;

                    if (evt.type == EventType.DragPerform)
                    {
                        DragAndDrop.AcceptDrag();
                        foreach (var draggedObject in DragAndDrop.objectReferences)
                        {
                            if (draggedObject is SceneAsset)
                            {
                                string path = AssetDatabase.GetAssetPath(draggedObject);
                                if (!favoriteScenes.Contains(path))
                                {
                                    favoriteScenes.Add(path);
                                    SaveFavorites();
                                }
                            }
                        }
                    }
                    Event.current.Use();
                    break;
            }
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"Error during HandleDragAndDrop: {ex.Message}");
        }
    }

    private void DrawPaginationControls(int totalItems)
    {
        GUILayout.Space(10);
        EditorGUILayout.BeginHorizontal();
        GUILayout.FlexibleSpace();

        GUIStyle iconButtonStyle = new GUIStyle(GUI.skin.button)
        {
            fixedWidth = 30,
            fixedHeight = 30
        };

        GUIContent previousButtonContent = new GUIContent(EditorGUIUtility.IconContent("d_scrollleft").image, "Previous Page");
        GUIContent nextButtonContent = new GUIContent(EditorGUIUtility.IconContent("d_scrollright").image, "Next Page");

        EditorGUI.BeginDisabledGroup(currentPage <= 0);
        if (GUILayout.Button(previousButtonContent, iconButtonStyle))
        {
            currentPage--;
        }
        EditorGUI.EndDisabledGroup();

        GUILayout.FlexibleSpace();

        GUIStyle labelStyle = new GUIStyle(EditorStyles.label)
        {
            fontSize = 12,
            alignment = TextAnchor.MiddleCenter,
            fontStyle = FontStyle.Bold
        };
        Rect labelRect = GUILayoutUtility.GetRect(new GUIContent($"Page {currentPage + 1} of {Mathf.CeilToInt((float)totalItems / itemsPerPage)}"), labelStyle);
        labelRect.y += (iconButtonStyle.fixedHeight - labelStyle.CalcHeight(new GUIContent($"Page {currentPage + 1} of {Mathf.CeilToInt((float)totalItems / itemsPerPage)}"), labelRect.width)) / 2;
        GUI.Label(labelRect, $"Page {currentPage + 1} of {Mathf.CeilToInt((float)totalItems / itemsPerPage)}", labelStyle);

        GUILayout.FlexibleSpace();

        EditorGUI.BeginDisabledGroup((currentPage + 1) * itemsPerPage >= totalItems);
        if (GUILayout.Button(nextButtonContent, iconButtonStyle))
        {
            currentPage++;
        }
        EditorGUI.EndDisabledGroup();

        GUILayout.FlexibleSpace();
        EditorGUILayout.EndHorizontal();
        GUILayout.Space(10);
    }
}

