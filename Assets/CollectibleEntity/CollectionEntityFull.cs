using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

[CreateAssetMenu(fileName = "CollectionEntityFull", menuName = "Scriptable Objects/CollectionEntityFull")]
public class CollectionEntityFull : ScriptableObject
{
    [Serializable]
    public struct RarityAlias
    {
        public int threshold;
        public string alias;
    }
    public int sustemIDMax;
    public CollectibleEntityData[] collectibleEntityDatas;
    public List<RarityAlias> rarityAliases = new List<RarityAlias>();

    private Dictionary<int, int> collectibleEntities = new(100);
    private int scanCollectibleEntities;
    public CollectibleEntityData GetDataBySystemID(int id) // для десерилизации из сохранений
    {
        if (collectibleEntities.ContainsKey(id))
        {
            return collectibleEntityDatas[collectibleEntities[id]];
        }
        else if (collectibleEntityDatas.Length > scanCollectibleEntities)
        {
            for (int i = 0; i < collectibleEntityDatas.Length; i++)
            {
                var item = collectibleEntityDatas[i];
                collectibleEntities[item.systemID] = i;
                if (item.systemID == id) return item;
            }
        }
        return null;
    }
    public string GetRarityAlias(int rarity)
    {
        string result = "Common";
        int maxThreshold = 0;
        foreach (var ra in rarityAliases)
        {
            if (rarity >= ra.threshold && ra.threshold > maxThreshold)
            {
                maxThreshold = ra.threshold;
                result = ra.alias;
            }
        }
        return result;
    }
    private static readonly string[] suffixes =
    {
        "",    // единицы
        "K",   // тысячи
        "M",   // миллионы
        "B",   // миллиарды
        "T",   // триллионы
        "Qa",  // квадриллионы
        "Qi",  // квинтиллионы
        "Sx",  // секстиллионы
        "Sp",  // септиллионы
        "Oc",  // октиллионы
        "No",  // нониллионы
        "Dc",  // дециллионы
        "Ud",  // ундециллионы
        "Dd",  // дуодециллионы
        "Td",  // тредециллионы
        "Qad", // кваттуордециллионы
        "Qid", // квиндециллионы
        "Sxd", // сексдециллионы
        "Spd", // септендециллионы
        "Ocd", // октодециллионы
        "Nod", // новемдециллионы
        "Vg"   // вигинтиллионы
    };
    public static string FormatWithSuffix(double num, int decimalPlaces = 2)
    {
        if (decimalPlaces < 0) throw new ArgumentOutOfRangeException(nameof(decimalPlaces));
        if (double.IsNaN(num)) return "NaN";
        if (double.IsInfinity(num)) return num < 0 ? "-Infinity" : "Infinity";

        string sign = num < 0 ? "-" : "";
        double value = Math.Abs(num);

        if (value == 0) return "0";

        int suffixIndex = 0;
        while (value >= 1000 && suffixIndex < suffixes.Length - 1)
        {
            value *= 0.001;
            suffixIndex++;
        }

        // Округление всегда вниз
        double multiplier = Math.Pow(10, decimalPlaces);
        double scaled = Math.Floor(value * multiplier) / multiplier;

        // Формат: убирает лишние нули после запятой
        string format = decimalPlaces == 0 ? "0" : "0." + new string('#', decimalPlaces);
        string numberPart = scaled.ToString(format, System.Globalization.CultureInfo.InvariantCulture);

        return sign + numberPart + suffixes[suffixIndex];
    }
}
