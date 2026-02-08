using System;
using TMPro;
#if UNITY_EDITOR
using UnityEditor.SceneManagement;
#endif
using UnityEngine;

public class CollectionSlot : PlayerInteractionObject
{
    public TextMeshPro balanceText;
    [TextArea(1, 10)]
    public string balanceTextFormat = "<color=#0f0>${0}";
    public Transform slot;
    public CollectibleEntityItem slotReference;
    public ParticleSystem incomeVFX;
    public GameObject triger;

    public float balanse;
    public static event Action<CollectionSlot> OnHasItemChanged;
    public event Action<CollectionSlot> OnChanged;

    private bool playerColision;
#if UNITY_EDITOR
    private Collider trigerCol;
#endif
    // АБ тесты
    private bool playerColisionActive = true;

    private void OnTriggerEnter(Collider other)
    {
        if (slotReference)
        {
            CashOut();
            UpdateBalanseText();
            incomeVFX.Play();
        }
        playerColision = true;
    }    
    private void OnTriggerExit(Collider other)
    {
        playerColision = false;
    }
    public void TryRefillSlotFromPlayerHand()
    {
        // Приводим ссылку к нужному типу и сохраняем в переменную для безопасности
        var collectible = PlayerInteraction.ItemInHand as CollectibleEntityItem;

        if (collectible != null)
        {
            LoadItem(collectible);
            OnChanged?.Invoke(this);

            // Обнуляем ссылку после взаимодействия
            PlayerInteraction.ItemInHand = null;
        }
    }
    public void OnTick()
    {
        if (playerColision)
        {
            SaveManager.Data.AddBalanse(slotReference.data.profitability);
            SaveManager.Save();
            incomeVFX.Play();
        }
        else
        {
            balanse += slotReference.data.profitability;
            if (distanceIsVisible) UpdateBalanseText();
        }
    }
    public override void OnActive()
    {
        if (PlayerInteraction.ItemInHand != null && !slotReference)
        {
            TryRefillSlotFromPlayerHand();
        }
    }
    public override void OnVisibleText()
    {
        if (slotReference)
        {
            transformForTextView.gameObject.SetActive(true);
            UpdateBalanseText();
        }
    }
    public override void OnDevisibleText()
    {
        if (slotReference)
        {
            transformForTextView.gameObject.SetActive(false);
        }
    }
    public void LoadItem(CollectibleEntityItem item)
    {
        bool oldNotHasRef = slotReference == null;
        item.SetSlot(slot, () => OnDestroyItemOrSwitch());
        slotReference = item;
        triger.SetActive(true);
        if (distanceIsVisible) transformForTextView.gameObject.SetActive(true);
        if (oldNotHasRef)
        {
            UpdateBalanseText();
            OnHasItemChanged?.Invoke(this);
        }
    }
    public void OnDestroyItemOrSwitch()
    {
        if (PlayerInteraction.ItemInHand != null && distanseIsActive)
        {
            TryRefillSlotFromPlayerHand();
        }
        else
        {
            slotReference = null;
            triger.SetActive(false);
            transformForTextView.gameObject.SetActive(false);
            CashOut();
            OnChanged?.Invoke(this);
            OnHasItemChanged?.Invoke(this);
        }
    }
    public void UpdateBalanseText()
    {
        string balanse = CollectionEntityFull.FormatWithSuffix(this.balanse);
        string format = string.Format(balanceTextFormat, balanse);
        balanceText.text = format;
    }
    public void CashOut()
    {
        SaveManager.Data.AddBalanse(balanse);
        SaveManager.Save();
        balanse = 0;
    }
    /***
}
    /***/
#if UNITY_EDITOR
    private void OnValidate()
    {
        // 1. Не работаем в режиме игры
        if (Application.isPlaying) return;

        // 2. Проверяем, открыт ли этот конкретный объект в режиме редактирования префаба
        var stage = PrefabStageUtility.GetCurrentPrefabStage();
        try
        {
            if (!stage || stage?.prefabContentsRoot != gameObject)
                // Мы находимся внутри "чужого" префаба как вложенный объект. Игнорим.
                return;
        }
        catch { return; }
        // Проверка наличия объекта triger
        if (triger == null)
        {
            Debug.LogWarning($"[CollectionSlot] Поле 'triger' не назначено на объекте {gameObject.name}");
            return;
        }

        // Попытка получить MeshRenderer для расчета размеров
        MeshRenderer meshRenderer = triger.GetComponent<MeshRenderer>();
        if (meshRenderer == null)
        {
            Debug.LogError($"[CollectionSlot] На объекте '{triger.name}' отсутствует MeshRenderer. Не удается рассчитать размер коллайдера.");
            return;
        }

        // Работа с коллайдером
        if (trigerCol == null)
        {
            // Пытаемся найти существующий коллайдер на текущем объекте или создать новый
            trigerCol = GetComponent<BoxCollider>();
            if (trigerCol == null)
            {
                trigerCol = gameObject.AddComponent<BoxCollider>();
                Debug.Log($"[CollectionSlot] Создан новый BoxCollider на {gameObject.name}");
            }
        }

        // Если это BoxCollider, настраиваем его размер и позицию
        if (trigerCol is BoxCollider box)
        {
            // Получаем локальные данные меша относительно объекта со скриптом
            // Bounds меша в локальном пространстве triger
            Bounds bounds = meshRenderer.localBounds;

            // Пересчитываем позицию и размер с учетом масштаба triger
            // Используем InverseTransformPoint для точного позиционирования в локальном пространстве этого скрипта
            box.center = transform.InverseTransformPoint(triger.transform.TransformPoint(bounds.center));

            // Масштабируем размер коллайдера согласно масштабу дочернего объекта
            Vector3 worldSize = Vector3.Scale(bounds.size, triger.transform.lossyScale);
            box.size = new Vector3(
                worldSize.x / transform.lossyScale.x,
                worldSize.y / transform.lossyScale.y,
                worldSize.z / transform.lossyScale.z
            );
            box.isTrigger = true;
        }
    }
#endif
}
    /***/