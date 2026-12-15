using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace MacacaGames.EffectSystem
{
    public class TextTemplateCreater : EditorWindow
    {
        [MenuItem("Window/Text Template Creater Window")]
        private static void OpenWindow()
        {
            GetWindow<TextTemplateCreater>("Text Template Creater");
        }

        [SerializeField]
        TextAsset template;

        [SerializeField]
        string exportKeyName;

        [SerializeField, TextArea(10, 25)]
        string dataStr;

        Vector2 scroll;

        private void OnGUI()
        {
            using (var view = new EditorGUILayout.ScrollViewScope(scroll))
            using (var settings = new SerializedObject(this))
            {
                scroll = view.scrollPosition;
                EditorGUILayout.LabelField("設定", EditorStyles.boldLabel);
                EditorGUILayout.PropertyField(settings.FindProperty(nameof(template)), new GUIContent("模板"));
                EditorGUILayout.PropertyField(settings.FindProperty(nameof(exportKeyName)), new GUIContent("輸出指定Key"));
                EditorGUILayout.PropertyField(settings.FindProperty(nameof(dataStr)), new GUIContent("資料"));
                settings.ApplyModifiedProperties();
            }

            EditorGUILayout.HelpBox("第一列為欄位名稱，欄位間用 Tab 分隔。輸出會覆寫 Assets/EFFECT.txt。", MessageType.Info);
            using (new EditorGUI.DisabledScope(template == null || string.IsNullOrWhiteSpace(dataStr)))
            {
                if (GUILayout.Button("Create Text", GUILayout.Height(30)))
                    CreateText();
            }
        }

        public DataTable ConvertDataStr(string data)
        {
            DataTable dataTable = new DataTable();
            string[] lines = data.Split('\n');

            for (int i = 0; i < lines.Length; i++)
            {
                if (i == 0)
                {
                    List<DataColumn> cols = lines[i].Trim().Split('\t').Select(_ => new DataColumn(_, typeof(string))).ToList();
                    dataTable.Columns.AddRange(cols.ToArray());
                }
                else
                {
                    DataRow row = dataTable.NewRow();
                    string[] items = lines[i].Trim().Split('\t');

                    for (int j = 0; j < dataTable.Columns.Count; j++)
                    {
                        row[j] = (j >= items.Length) ? "" : items[j];
                    }

                    dataTable.Rows.Add(row);
                }
            }

            return dataTable;
        }

        public void CreateText()
        {
            DataTable dataTable = ConvertDataStr(dataStr);
            if (dataTable.Rows.Count == 0)
                return;

            var container = new StringBuilder();
            foreach (DataRow row in dataTable.Rows)
            {
                string temp = template.text;
                foreach (DataColumn column in dataTable.Columns)
                    temp = temp.Replace(column.ColumnName, (string)row[column]);

                container.Append(temp).Append('\n');
            }

            File.WriteAllText(Path.Combine(Application.dataPath, "EFFECT.txt"), container.ToString(), Encoding.UTF8);
            AssetDatabase.ImportAsset("Assets/EFFECT.txt");
        }
    }
}
