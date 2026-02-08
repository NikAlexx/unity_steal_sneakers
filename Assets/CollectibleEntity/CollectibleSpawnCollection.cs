using System.Collections.Generic;
using UnityEngine;
public class CollectibleSpawnCollection : ScriptableObject
{
    public CollectionEntityFull sourceCollection;

    public CollectibleEntityData[] items;
    public double[] cumulativeBorders;
    public List<int> selectedSystemIDs = new List<int>();

    public CollectibleEntityData GetItemNew(double rnd = -1)
    {
        if (rnd == -1) rnd = Conveyor.Rnd.NextDouble();

        if (cumulativeBorders == null || cumulativeBorders.Length == 0) return null;

        int index = GetIndexFromBorder(rnd);
        return items[index];
    }

    private int GetIndexFromBorder(double rnd)
    {
        int left = 0;
        int right = cumulativeBorders.Length - 1;

        while (left < right)
        {
            int mid = left + (right - left) / 2;

            if (cumulativeBorders[mid] < rnd)
            {
                left = mid + 1;
            }
            else
            {
                right = mid;
            }
        }

        return left;
    }
}