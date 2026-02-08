using System;
using System.Collections.Generic;
using UnityEngine;

public class HomeOne : PlayerInteractionObject
{
    public CollectionSlot[] slots;
    public GameObject door;
    public Data data;
    public static int countSlotAll;
    public string errorNoMoney = "Недостаточно средств!";

    private Dictionary<CollectionSlot, int> slotToSave = new(8);
    public void Init(Data _data)
    {
        data = _data;
        door.SetActive(false);
        canActive = false;

        if(data.slots.Length == 0)
        {
            data.slots = new int[slots.Length];
            Array.Fill(data.slots, -1);
        }
        
        for (int i = 0; i < slots.Length; i++)
        {
            var slot = slots[i];
            var slotSave = data.slots[i];

            slot.canUpdate = true;
            slotToSave[slot] = i;
            slot.OnChanged += SaveItem;


            if (slotSave != -1)
            {
                var data = SDKManager.instance.rootCollection.GetDataBySystemID(slotSave);
                var collectibleEntityItem = Instantiate(data.model).GetComponent<CollectibleEntityItem>();
                collectibleEntityItem.NewData(data);
                
                slot.LoadItem(collectibleEntityItem);
            }
        }
        countSlotAll += slots.Length;
    }
    public override void OnEnter(PlayerInteraction player)
    {
        if (SaveManager.Data.HasEnoughBalance(SaveManager.Data.homePrise))
        {
            SaveManager.Data.SafeRemoveBalance(SaveManager.Data.homePrise);
            SaveManager.Data.homePrise *= 2;
            data.unlock = true;
            Init(data);
            SaveManager.Save();
        }
        else
        {
            // Логика выбора правильной ошибки для отображения
            string messageToShow = "";
            messageToShow = errorNoMoney;

            NotificationRoot.Instance.ShowNotification(messageToShow);
        }
    }
    private void OnDestroy()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            var slot = slots[i];
            slot.OnChanged -= SaveItem;
        }
    }
    public void SaveItem(CollectionSlot slot)
    {
        var idSave  = slotToSave[slot];
        var slotRef = slots[idSave].slotReference;

        if (slotRef)
        {
            data.slots[idSave] = slotRef.data.systemID;
        }
        else
        {
            data.slots[idSave] = -1;
        }
        SaveManager.Save();
    }
    public override string GetEButtonName()
    {
        return "Дом";
    }
    public override string GetEButtonDescription()
    {
        return $"Купить за $" + CollectionEntityFull.FormatWithSuffix(SaveManager.Data.homePrise);
    }
    /***
    public void Save()
    {
        if (!init) return;
        for (int i = 0; i < slots.Length; i++)
        {
            var slotRef = slots[i].slotReferanse;
            var slot = data.slots[i];

            if (slotRef != null)
            {
                slot = slotRef.data.systemID;
            }
            else
            {
                slot = -1;
            }
        }
    }
    /***/
    [Serializable]
    public class Data
    {
        public int[] slots = new int[0];
        public bool unlock;
    }
}