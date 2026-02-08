using TMPro;
using UnityEngine;
using Action = System.Action;

public class CollectibleEntityItem : PlayerInteractionObject
{
    public TextMeshPro textDescription;
    public float sellMultiplicator = 0.5f;
    [TextArea(4, 10)]
    public string formatTextDescription = "Название{0}\nЦена:{1}\nДоходВСекунду:{2}\nРедкость:1/{3}";
    private string sampleFormatTextDescription = 
@"<size=1.1em><color=#FFF>{0}
{3}
<size=1em><color=#FFFF00>${2}/с
<color=#00FF00>${1}";
    public string errorHandFull = "Руки заняты!";
    public string errorNoSlots = "Нет свободных мест!";
    public string errorNoMoney = "Недостаточно средств!";
    public CollectibleEntityData data;
    public Status status;
    public float sellAmout => sellMultiplicator * data.amount;
    private Action statusCharge;
    public enum Status
    {
        inConveyor,
        inPlayer,
        inSlot,
        noStatus,
    }
    public void SetConveyor(CollectibleEntityData data)
    {
        NewData(data);
        SetConveyor();
    }
    public void SetConveyor()
    {
        canUpdate = true;
        status = Status.inConveyor;
    }
    public void NewData(CollectibleEntityData data)
    {
        this.data = data;

        string amout = CollectionEntityFull.FormatWithSuffix(data.amount);
        string profitability = CollectionEntityFull.FormatWithSuffix(data.profitability);
        string rarity = SDKManager.instance.rootCollection.GetRarityAlias(data.rarity);
        textDescription.text = string.Format(
            formatTextDescription, 
            data.name, 
            amout,
            profitability,
            rarity
        );
    }
    public void SetSlot(Transform slot, Action destroy)
    {
        canUpdate = true;
        status = Status.inSlot;
        statusCharge = destroy;

        PlayerInteraction.ItemInHand = null;
        transform.SetParent(slot.transform, false);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
    }
    public void SetPlayer(PlayerInteraction player)
    {
        canUpdate = false;
        status = Status.inPlayer;

        PlayerInteraction.ItemInHand = this;
        transform.SetParent(player.slot.transform, false);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
    }
    public override void OnEnter(PlayerInteraction player)
    {
        switch (status)
        {
            case Status.inConveyor:
                if (!PlayerInteraction.ItemInHand &&
                     HomeOne.countSlotAll - ProfitSystem.countItem > 0 &&
                     SaveManager.Data.HasEnoughBalance(data.amount)
                    )
                {
                    SetPlayer(player);
                    SaveManager.Data.SafeRemoveBalance(data.amount, sellAmout);
                }
                else
                {
                    // Логика выбора правильной ошибки для отображения
                    string messageToShow = "";

                    if (PlayerInteraction.ItemInHand)
                        messageToShow = errorHandFull;
                    else if (HomeOne.countSlotAll - ProfitSystem.countItem <= 0)
                        messageToShow = errorNoSlots;
                    else
                        messageToShow = errorNoMoney;

                    NotificationRoot.Instance.ShowNotification(messageToShow);
                }
                break;

            case Status.inSlot:
                SaveManager.Data.AddBalanse(sellAmout, true);
                statusCharge?.Invoke();
                Destroy(this.gameObject);
                break;

        }
    }
    public override string GetEButtonName()
    {
        return data.name;
    }
    public override string GetEButtonDescription()
    {
        switch (status)
        {
            case Status.inConveyor: return $"Купить";
            case Status.inSlot: return $"Продать";
            default: return "";
        }
        switch (status)
        {
            case Status.inConveyor: return $"Купить за $" + CollectionEntityFull.FormatWithSuffix(data.amount);
            case Status.inSlot: return $"Продать за $" + CollectionEntityFull.FormatWithSuffix(sellAmout);
            default: return "";
        }
    }
}
