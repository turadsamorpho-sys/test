using MissionControl.Spatial;
using MissionControl.UI;
using Unity.XR.PXR;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MissionControl.EditorTools
{
    /// <summary>
    /// Builds Assets/Scenes/MissionControl.unity in code so the scene can be recreated the same way every time:
    /// XR Origin + PXR_Manager + PicoSpatialBootstrap, the mission board, the Command Deck and an XR UI EventSystem.
    /// </summary>
    public static class MissionControlSceneBuilder
    {
        private const string ScenePath = "Assets/Scenes/MissionControl.unity";

        // Menu items from the XR Interaction Toolkit 2.x package.
        private const string XrOriginMenu = "GameObject/XR/XR Origin (VR)";
        private const string XrEventSystemMenu = "GameObject/XR/UI EventSystem";

        [MenuItem("Mission Control/Build Scene")]
        public static void BuildScene()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                return;
            }

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var light = new GameObject("Directional Light").AddComponent<Light>();
            light.type = LightType.Directional;
            light.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

            if (!EditorApplication.ExecuteMenuItem(XrOriginMenu))
            {
                Debug.LogError($"[MissionControl] Could not find menu '{XrOriginMenu}'. Is the XR Interaction Toolkit installed?");
                return;
            }
            var origin = Selection.activeGameObject;
            origin.name = "XR Origin";

            EditorApplication.ExecuteMenuItem(XrEventSystemMenu);

            var xrCamera = origin.GetComponentInChildren<Camera>();
            if (xrCamera != null)
            {
                xrCamera.tag = "MainCamera";
            }

            origin.AddComponent<PXR_Manager>();

            var board = new GameObject("Mission Board").AddComponent<MissionBoardLayout>();
            var deck = new GameObject("Command Deck").AddComponent<MissionInputPanel>();

            var controller = new GameObject("Mission Control").AddComponent<MissionControlController>();
            Assign(controller, "board", board);
            Assign(controller, "commandDeck", deck);
            Assign(controller, "head", xrCamera != null ? xrCamera.transform : null);

            var bootstrap = origin.AddComponent<PicoSpatialBootstrap>();
            Assign(bootstrap, "xrCamera", xrCamera);
            Assign(bootstrap, "commandDeck", deck);

            System.IO.Directory.CreateDirectory("Assets/Scenes");
            EditorSceneManager.SaveScene(scene, ScenePath);
            AddToBuildSettings(ScenePath);
            Debug.Log($"[MissionControl] Scene saved to {ScenePath}");
        }

        private static void Assign(Object target, string field, Object value)
        {
            var serialized = new SerializedObject(target);
            serialized.FindProperty(field).objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void AddToBuildSettings(string path)
        {
            var scenes = EditorBuildSettings.scenes;
            foreach (var existing in scenes)
            {
                if (existing.path == path)
                {
                    return;
                }
            }

            var updated = new EditorBuildSettingsScene[scenes.Length + 1];
            updated[0] = new EditorBuildSettingsScene(path, true);
            scenes.CopyTo(updated, 1);
            EditorBuildSettings.scenes = updated;
        }
    }
}
