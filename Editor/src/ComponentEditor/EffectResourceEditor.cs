using System.Linq;
using UnityEditor;
using UnityEngine;

namespace MacacaGames.EffectSystem.Editor
{
    [CustomEditor(typeof(EffectResource))]
    internal class EffectResourceEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            if (GUILayout.Button("Get All View Prefab"))
                GetAllViewPrefab();
        }

        private void GetAllViewPrefab()
        {
            var folders = ((EffectResource)target).prefabPath?.Select(path => path?.TrimEnd('/')).ToArray();
            if (folders == null || folders.Length == 0 ||
                folders.Any(path => string.IsNullOrWhiteSpace(path) || !AssetDatabase.IsValidFolder(path)))
            {
                Debug.LogWarning("Check the prefab folders. The current list was kept.", target);
                return;
            }

            var guids = AssetDatabase.FindAssets("t:GameObject", folders);
            serializedObject.Update();
            var prefabs = serializedObject.FindProperty("effectViewprefabs");
            prefabs.arraySize = guids.Length;
            int count = 0;
            foreach (var guid in guids)
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (prefab == null) continue;

                prefabs.GetArrayElementAtIndex(count++).objectReferenceValue = prefab;
                Debug.Log($"GameObject collected: {path}");
            }
            prefabs.arraySize = count;
            serializedObject.ApplyModifiedProperties();
        }
    }
}
