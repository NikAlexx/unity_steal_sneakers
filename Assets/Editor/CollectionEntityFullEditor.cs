using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
using UnityEditorInternal;
#endif
using System.Collections.Generic;

#if UNITY_EDITOR
[CustomEditor(typeof(CollectionEntityFull))]
#endif
public class CollectionEntityFullEditor : Editor
{
    private ReorderableList _reorderableList;
    private List<bool> _selected = new List<bool>();

#if UNITY_EDITOR
    private void OnEnable()
    {
        var prop = serializedObject.FindProperty("collectibleEntityDatas");
        _reorderableList = new ReorderableList(serializedObject, prop, true, true, true, true);

        _reorderableList.drawHeaderCallback = (Rect rect) => EditorGUI.LabelField(rect, "Collectible Entities");

        _reorderableList.drawElementCallback = (Rect rect, int index, bool active, bool focused) =>
        {
            var element = _reorderableList.serializedProperty.GetArrayElementAtIndex(index);

            // Чекбокс слева
            Rect checkRect = new Rect(rect.x + 10, rect.y + 2, 20, EditorGUIUtility.singleLineHeight);
            if (index >= _selected.Count) _selected.Add(false);
            _selected[index] = EditorGUI.Toggle(checkRect, _selected[index]);

            // Основные поля элемента
            Rect propRect = new Rect(rect.x + 35, rect.y, rect.width - 35, EditorGUI.GetPropertyHeight(element));
            EditorGUI.PropertyField(propRect, element, true);
        };

        _reorderableList.elementHeightCallback = (int index) =>
        {
            var element = _reorderableList.serializedProperty.GetArrayElementAtIndex(index);
            return EditorGUI.GetPropertyHeight(element, true) + 6;
        };

        _reorderableList.onAddCallback = (ReorderableList list) =>
        {
            serializedObject.Update();

            int newIndex = list.serializedProperty.arraySize;
            list.serializedProperty.arraySize++;
            list.index = newIndex;

            var newElement = list.serializedProperty.GetArrayElementAtIndex(newIndex);
            var maxProp = serializedObject.FindProperty("sustemIDMax");

            // Инкрементим и сохраняем
            int newID = maxProp.intValue + 1;
            maxProp.intValue = newID;

            newElement.FindPropertyRelative("systemID").intValue = newID;
            newElement.FindPropertyRelative("name").stringValue = "New Item";
            newElement.FindPropertyRelative("rarity").intValue = 100;

            serializedObject.ApplyModifiedProperties();
        };
        // Автоматический пересчёт sustemIDMax при открытии инспектора
        RecalculateNextID();
    }
    private void RecalculateNextID()
    {
        var full = (CollectionEntityFull)target;
        int maxID = 0;

        if (full.collectibleEntityDatas != null)
        {
            foreach (var item in full.collectibleEntityDatas)
            {
                if (item.systemID > maxID)
                    maxID = item.systemID;
            }
        }

        serializedObject.FindProperty("sustemIDMax").intValue = maxID + 1;
    }
    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        // Синхронизируем список выбранных
        int count = _reorderableList.count;
        while (_selected.Count < count) _selected.Add(false);
        while (_selected.Count > count) _selected.RemoveAt(_selected.Count - 1);

        _reorderableList.DoLayoutList();

        EditorGUILayout.Space(10);

        // Поле sustemIDMax с кнопкой пересчёта
        EditorGUILayout.PropertyField(serializedObject.FindProperty("sustemIDMax"), new GUIContent("Next System ID (auto)"));


        EditorGUILayout.PropertyField(serializedObject.FindProperty("rarityAliases"));

        EditorGUILayout.Space(10);
        if (GUILayout.Button("Create Spawn Collection From Selected", GUILayout.Height(30)))
        {
            CreateSpawnCollection();
        }

        serializedObject.ApplyModifiedProperties();
    }

    private void CreateSpawnCollection()
    {
        var full = (CollectionEntityFull)target;
        var selected = new List<CollectibleEntityData>();

        for (int i = 0; i < full.collectibleEntityDatas.Length; i++)
        {
            if (i < _selected.Count && _selected[i])
                selected.Add(full.collectibleEntityDatas[i]);
        }

        if (selected.Count == 0)
        {
            EditorUtility.DisplayDialog("Нет выбора", "Выберите хотя бы один элемент чекбоксом слева от элемента", "OK");
            return;
        }

        // Сортируем по rarity (чем меньше rarity — тем чаще, как в оригинале)
        selected.Sort((a, b) => a.rarity.CompareTo(b.rarity));

        double totalChance = 0.0;
        foreach (var item in selected)
            totalChance += 1.0 / item.rarity;

        var borders = new double[selected.Count];
        double cumulative = 0.0;

        for (int i = 0; i < selected.Count; i++)
        {
            double norm = totalChance > 0 ? (1.0 / selected[i].rarity) / totalChance : 0.0;
            cumulative += norm;
            borders[i] = cumulative;
        }

        var spawn = ScriptableObject.CreateInstance<CollectibleSpawnCollection>();
        spawn.sourceCollection = full;
        spawn.items = selected.ToArray();           // прямые ссылки — быстро и без поиска
        spawn.cumulativeBorders = borders;

        string path = EditorUtility.SaveFilePanelInProject(
            "Save Spawn Collection",
            $"Spawn_{full.name}",
            "asset",
            "");

        if (!string.IsNullOrEmpty(path))
        {
            AssetDatabase.CreateAsset(spawn, path);
            AssetDatabase.SaveAssets();
            Selection.activeObject = spawn;
        }
    }
#endif
}