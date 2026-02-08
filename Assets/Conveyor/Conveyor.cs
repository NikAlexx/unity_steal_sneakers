using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = System.Random;

public class Conveyor : MonoBehaviour
{
    public static Conveyor Instance;
    public static Random Rnd = new();
    public Transform start, end, root;
    public float spawnRate, speed;
    public float rewardSpawnMinRare = 10000;
    public bool rewardSpawn;
    public CollectibleSpawnCollection collectionRoot;

    private CollectibleEntityItem[] remuvedSlotFromRate = new CollectibleEntityItem[10];
    private int remuvedSlotCount = 0;
    [SerializeField]
    private Dictionary<CollectibleEntityItem, ConveyorSlot> allObj = new(200);
    [SerializeField]
    private Cashed cashed;
    [Serializable]
    class Cashed
    {
        public Cashed(Conveyor conveyor)
        {

            rewardSpawnChanse = 1.0 / conveyor.rewardSpawnMinRare;
            lengthStartEndPos = Vector3.Distance(conveyor.start.position, conveyor.end.position);
        }

        public double rewardSpawnChanse;
        public float lengthStartEndPos;
    }

    class ConveyorSlot
    {
        public Transform transform;
        public float progress;
        public ConveyorSlot(Transform item)
        {
            transform = item;
            progress = 0;
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(Spawner());
        Instance = this;

        //if(collectionRoot.cashed) return;
        //UpdateAllCashes();
    }
    public IEnumerator Spawner()
    {
        yield return null;
        double rnd;
        CollectibleEntityData dataNow;
        GameObject gameObject;
        Transform transform;
        CollectibleEntityItem item;
        int nameId = 0;

        // Изменено: пул теперь Dictionary<Data, List<Item>> с max 8 на тип
        Dictionary<CollectibleEntityData, List<CollectibleEntityItem>> pool = new();

        while (true)
        {
            yield return new WaitForSeconds(spawnRate);

            // --- "Удаление"/возврат дошедших до конца
            while (remuvedSlotCount > 0)
            {
                remuvedSlotCount--;
                CollectibleEntityItem returnedItem = remuvedSlotFromRate[remuvedSlotCount];
                allObj.Remove(returnedItem);
                if(returnedItem.status != CollectibleEntityItem.Status.inConveyor) continue;

                returnedItem.gameObject.SetActive(false);
                // Добавляем в пул только если слот <8
                if (!pool.TryGetValue(returnedItem.data, out var list))
                {
                    list = new List<CollectibleEntityItem>(8);
                    pool[returnedItem.data] = list;
                }

                if (list.Count < 8)
                {
                    list.Add(returnedItem);
                }
                else Destroy(returnedItem.gameObject);

                remuvedSlotFromRate[remuvedSlotCount] = null;
            }

            try
            {
                if (rewardSpawn)
                {
                    rewardSpawn = false;
                    rnd = Math.Min(1 - cashed.rewardSpawnChanse + (UnityEngine.Random.value * cashed.rewardSpawnChanse), 1);
                }
                else rnd = UnityEngine.Random.value;
                dataNow = collectionRoot.GetItemNew(rnd);

                // Попытка взять из пула (с конца)
                if (pool.TryGetValue(dataNow, out var list) && list.Count > 0)
                {
                    int lastIndex = list.Count - 1;
                    item = list[lastIndex];
                    list.RemoveAt(lastIndex);

                    transform = item.transform;
                    transform.position = start.position;
                    item.gameObject.SetActive(true);
                    item.SetConveyor(dataNow); // безопасно, на случай смены data
                }
                else
                {
                    gameObject = Instantiate(dataNow.model, start.position, start.rotation, root);
                    gameObject.name = (nameId++).ToString();
                    transform = gameObject.transform;
                    item = gameObject.GetComponent<CollectibleEntityItem>();
                    item.SetConveyor(dataNow);
                }

                allObj[item] = new ConveyorSlot(transform);
            }
            catch (Exception e)
            {
                Debug.LogError(e.ToString());    
            }
        }
    }

    // Update is called once per frame

    void Update()
    {
        // --- Перемещение по конвееру
        foreach (var item in allObj)
        {
            if (item.Value.progress == -1) continue;
            // Вычисляем приращение прогресса  кадраза этот кадр
            // (скорость * время) / общая длина отрезка
            float progressIncrement = speed * Time.deltaTime / cashed.lengthStartEndPos;

            // Потенциально новый прогресс
            float newProgress = item.Value.progress + progressIncrement;

            // Проверяем, не перешёл ли прогресс за 1 (достижение конца)
            if (newProgress >= 1f)
            {
                // Принудительно ставим в конечную точку (чтобы избежать overshoot)
                item.Value.transform.position = end.position;

                // Фиксируем прогресс на максимуме
                item.Value.progress = 1f;



                if (remuvedSlotCount < remuvedSlotFromRate.Length)
                {
                    remuvedSlotFromRate[remuvedSlotCount++] = item.Key;
                    item.Key.gameObject.SetActive(false);
                    item.Value.progress = -1;
                }
                if(remuvedSlotCount < remuvedSlotFromRate.Length && item.Key.status != CollectibleEntityItem.Status.inConveyor)
                {
                    remuvedSlotFromRate[remuvedSlotCount++] = item.Key;
                    item.Value.progress = -1;
                }
            }
            else
            {
                if(remuvedSlotCount < remuvedSlotFromRate.Length && item.Key.status != CollectibleEntityItem.Status.inConveyor)
                {
                    remuvedSlotFromRate[remuvedSlotCount++] = item.Key;
                    item.Value.progress = -1;
                    continue;
                }
                // Обновляем прогресс
                item.Value.progress = newProgress;

                // Вычисляем и применяем новую позицию
                // start.position + (end.position - start.position) * progress
                Vector3 direction = end.position - start.position;
                item.Value.transform.position = start.position + direction * item.Value.progress;
                // Альтернативно: Vector3.Lerp(item.start.position, item.end.position, item.progress);
            }
        }
    }
    public void UpdateAllCashes()
    {
        cashed = new Cashed(this);
    }

#if UNITY_EDITOR
    [Header("Editor Cache Settings")]
    public bool autoRecacheInEditor = true;

    private void OnValidate()
    {
        if (!autoRecacheInEditor) return;
        //if (Application.isPlaying) return;

        UpdateAllCashes();
    }

    private void Reset()
    {
        UpdateAllCashes();
    }
#endif

}
