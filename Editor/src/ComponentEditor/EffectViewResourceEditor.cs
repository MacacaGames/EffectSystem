using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using UnityEditor;
using UnityEngine;

namespace MacacaGames.EffectSystem.Editor
{
    [CustomEditor(typeof(EffectViewResource))]
    internal class EffectViewResourceEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            if (GUILayout.Button("Get All View Prefab"))
                GetAllViewPrefab();
        }

        private void GetAllViewPrefab()
        {
            var folders = ((EffectViewResource)target).prefabPath?.Select(path => path?.TrimEnd('/')).ToArray();
            if (folders == null || folders.Length == 0 ||
                folders.Any(path => string.IsNullOrWhiteSpace(path) || !AssetDatabase.IsValidFolder(path)))
            {
                Debug.LogWarning("Check the prefab folders. The current list was kept.", target);
                return;
            }

            List<EffectViewInfo> infos;
            try
            {
                infos = JsonConvert.DeserializeObject<List<EffectViewInfo>>(((EffectViewResource)target).EffectViewJson ?? "");
            }
            catch (JsonException ex)
            {
                Debug.LogError($"Invalid EffectViewJson. Lists unchanged. {ex.Message}", target);
                return;
            }
            if (infos == null || infos.Any(info => info == null))
            {
                Debug.LogWarning("Expected an array of effect views. Lists unchanged.", target);
                return;
            }

            var guids = AssetDatabase.FindAssets("t:GameObject", folders);
            serializedObject.Update();
            var views = serializedObject.FindProperty("effectViewInfos");
            views.arraySize = infos.Count;
            for (int i = 0; i < infos.Count; i++)
            {
                var item = views.GetArrayElementAtIndex(i);
                item.FindPropertyRelative(nameof(EffectViewInfo.id)).stringValue = infos[i].id;
                item.FindPropertyRelative(nameof(EffectViewInfo.viewRootType)).stringValue = infos[i].viewRootType;
                item.FindPropertyRelative(nameof(EffectViewInfo.prefabName)).stringValue = infos[i].prefabName;
            }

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
