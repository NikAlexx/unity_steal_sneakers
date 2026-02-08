using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProfitSystem : MonoBehaviour
{
    //public HashSet<CollectionSlot> collectionSlots = new HashSet<CollectionSlot>();
    public Action onTick;
    public static int countItem;
    private void Awake()
    {
        CollectionSlot.OnHasItemChanged += OnNewRefFromSlot;
        StartCoroutine(TimerFrom1Sec());
    }
    private void OnDestroy()
    {
        CollectionSlot.OnHasItemChanged -= OnNewRefFromSlot;
    }
    public void OnNewRefFromSlot(CollectionSlot slot)
    {
        if(slot.slotReference == null)
        {
            onTick -= slot.OnTick;
            countItem--;
        }
        else
        {
            onTick += slot.OnTick;
            countItem++;
        }
    }
    public IEnumerator TimerFrom1Sec()
    {
        while (true)
        {
            yield return new WaitForSeconds(1);


            onTick?.Invoke();
        }
    }
}