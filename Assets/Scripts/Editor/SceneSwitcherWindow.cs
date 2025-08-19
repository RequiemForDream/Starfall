using UnityEditor;
using UnityEngine;
using UnityEditor.SceneManagement;
using System.Linq;

namespace Editor
{
    public class SceneSwitcherWindow : EditorWindow
    {
        private Vector2 scrollPos;

        [MenuItem("Window/Scene Switcher")]
        public static void ShowWindow()
        {
            GetWindow<SceneSwitcherWindow>("Scene Switcher");
        }

        private string[] scenePaths;

        private void OnEnable()
        {
            scenePaths = AssetDatabase.FindAssets("t:Scene", new[] { "Assets/Scenes" })
                .Select(guid => AssetDatabase.GUIDToAssetPath(guid))
                .ToArray();
        }

        private void OnGUI()
        {
            GUILayout.Label("All Progject Scenes", EditorStyles.boldLabel);

            scrollPos = GUILayout.BeginScrollView(scrollPos);

            foreach (string scenePath in scenePaths)
            {
                string sceneName = System.IO.Path.GetFileNameWithoutExtension(scenePath);

                if (GUILayout.Button(sceneName))
                {
                    if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                    {
                        EditorSceneManager.OpenScene(scenePath);
                    }
                }
            }

            GUILayout.EndScrollView();
        }
    }
}