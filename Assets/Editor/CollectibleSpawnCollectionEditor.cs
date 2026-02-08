using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

[CustomEditor(typeof(CollectibleSpawnCollection))]
public class CollectibleSpawnCollectionEditor : Editor
{
    private Vector2 scrollPos;

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        var spawn = (CollectibleSpawnCollection)target;

        EditorGUILayout.ObjectField("Source Collection", spawn.sourceCollection, typeof(CollectionEntityFull), false);

        EditorGUILayout.Space(10);

        if (GUILayout.Button("Refresh from source (update items and recalculate chances)", GUILayout.Height(30)))
        {
            RefreshChances();
            EditorUtility.SetDirty(spawn);
            serializedObject.Update(); // чтобы таблица сразу обновилась
        }

        EditorGUILayout.Space(20);

        DrawTable(spawn);

        serializedObject.ApplyModifiedProperties();
    }

    private void DrawTable(CollectibleSpawnCollection spawn)
    {
        if (spawn.items == null || spawn.items.Length == 0)
        {
            EditorGUILayout.HelpBox("No items in collection", MessageType.Info);
            return;
        }

        // Scroll для длинных списков
        scrollPos = EditorGUILayout.BeginScrollView(scrollPos);

        // Header таблицы
        EditorGUILayout.BeginHorizontal("Box");
        GUILayout.Label("Sprite", EditorStyles.boldLabel, GUILayout.Width(60));
        GUILayout.Label("Name", EditorStyles.boldLabel, GUILayout.Width(200));
        GUILayout.Label("ID", EditorStyles.boldLabel, GUILayout.Width(60));
        GUILayout.Label("Rarity", EditorStyles.boldLabel, GUILayout.Width(80));
        GUILayout.Label("Chance %", EditorStyles.boldLabel, GUILayout.Width(100));
        GUILayout.Label("Cumulative", EditorStyles.boldLabel, GUILayout.Width(100));
        EditorGUILayout.EndHorizontal();

        // Строки таблицы
        for (int i = 0; i < spawn.items.Length; i++)
        {
            var data = spawn.items[i];

            double cum = i < spawn.cumulativeBorders.Length ? spawn.cumulativeBorders[i] : 0.0;
            double prev = i > 0 ? spawn.cumulativeBorders[i - 1] : 0.0;
            double percent = (cum - prev) * 100.0;

            EditorGUILayout.BeginHorizontal(i % 2 == 0 ? "CN Box" : "Box"); // чередование цвета для читаемости

            // Sprite
            if (data?.sprite != null)
            {
                GUILayout.Label(new GUIContent(data.sprite.texture), GUILayout.Width(60), GUILayout.Height(60));
            }
            else
            {
                GUILayout.Box("No Sprite", GUILayout.Width(60), GUILayout.Height(60));
            }

            // Name
            GUILayout.Label(data != null ? data.name : "<NULL>", GUILayout.Width(200));

            // ID
            GUILayout.Label(data != null ? data.systemID.ToString() : "-", GUILayout.Width(60));

            // Rarity
            GUILayout.Label(data != null ? data.rarity.ToString() : "-", GUILayout.Width(80));

            // Chance %
            GUILayout.Label($"{percent:F4}%", GUILayout.Width(100));

            // Cumulative
            GUILayout.Label($"{cum:F4}", GUILayout.Width(100));

            EditorGUILayout.EndHorizontal();
        }

        EditorGUILayout.EndScrollView();
    }

    private void RefreshChances()
    {
        var spawn = (CollectibleSpawnCollection)target;

        List<CollectibleEntityData> list = new List<CollectibleEntityData>();

        // Если есть source collection — берём все актуальные элементы оттуда (это и есть фикс проблемы со "слетающими" ссылками)
        if (spawn.sourceCollection != null && spawn.sourceCollection.collectibleEntityDatas != null)
        {
            list.AddRange(spawn.sourceCollection.collectibleEntityDatas);
            list.RemoveAll(item => item == null);
        }
        // Если source нет — работаем с текущими (на случай, если source временно отключён)
        else if (spawn.items != null)
        {
            list.AddRange(spawn.items);
        }

        if (list.Count == 0)
        {
            spawn.items = new CollectibleEntityData[0];
            spawn.cumulativeBorders = new double[0];
            return;
        }

        // Сортируем по rarity (как было)
        list.Sort((a, b) =>
        {
            if (a == null && b == null) return 0;
            if (a == null) return 1;
            if (b == null) return -1;
            return a.rarity.CompareTo(b.rarity);
        });

        // Убираем возможные null после сортировки (на всякий случай)
        list.RemoveAll(item => item == null);

        if (list.Count == 0)
        {
            spawn.items = new CollectibleEntityData[0];
            spawn.cumulativeBorders = new double[0];
            return;
        }

        // Вычисляем total
        double totalChance = 0.0;
        foreach (var item in list)
        {
            if (item != null && item.rarity > 0)
                totalChance += 1.0 / item.rarity;
        }

        // Пересчитываем cumulative
        double cumulative = 0.0;
        var newBorders = new double[list.Count];

        for (int i = 0; i < list.Count; i++)
        {
            var item = list[i];
            double norm = (item != null && item.rarity > 0 && totalChance > 0) 
                ? (1.0 / item.rarity) / totalChance 
                : 0.0;
            cumulative += norm;
            newBorders[i] = cumulative;
        }

        // Записываем обратно
        spawn.items = list.ToArray();
        spawn.cumulativeBorders = newBorders;
    }
}