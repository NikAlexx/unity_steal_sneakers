using UnityEngine;
using TMPro;
using System.Collections;

public class ScreenInterADSAndReward : ScreenInterADSBase
{
    public TextMeshProUGUI textDescription;
    [TextArea(2, 10)]
    public string formatDescription = @"Вы получите
<color=#0f0>+${0}</color> как приз!";

    public float rewardMiltiplerMin = .005f;
    public float rewardMiltiplerMax = .01f;
    public float secondThreshold = 3f;
    public float miltiplerThreshold = 5f;
    public float minAmout = 200f;
    public float timeUpdateRew = 0.5f;
    public float miltiplerFromTimeStart = 0.0002f;

    [Header("Плавность роста множителя")]
    public float growthRate = 0.15f;           // 0.08 — очень медленно и красиво, 0.25 — быстро
    public float minStartMultiplier = 0.0012f; // чтобы никогда не начиналось с жалких 1-2

    private float timeStartAds;
    private float rewardMiltipler;

    private Coroutine rewRoutine;
    private float targetMultiplier;        // РАССЧИТЫВАЕТСЯ ТОЛЬКО ОДИН РАЗ

    private void OnEnable()
    {
        base.OnEnable();

        // ОДИН РАЗ ЗА ВЕСЬ ПОКАЗ — вот тут и только тут
        targetMultiplier = Random.Range(rewardMiltiplerMin, rewardMiltiplerMax);

        rewardMiltipler = miltiplerFromTimeStart;
        rewardMiltipler = Mathf.Max(rewardMiltipler, minStartMultiplier); 
        // если хочешь минимальный порог — оставь, если нет — удали и эту строку

        rewRoutine = StartCoroutine(StartRew());
        UpdateTextImmediately();
    }

    public override void OnOpen()
    {
        if (rewRoutine != null)
        {
            StopCoroutine(rewRoutine);
            rewRoutine = null;
        }

        // В момент показа рекламы — мгновенно доводим до цели
        rewardMiltipler = targetMultiplier;

        UpdateTextImmediately();

        timeStartAds = Time.realtimeSinceStartup;
    }

    public override void OnClose()
    {
        bool fullWatch = Time.realtimeSinceStartup - timeStartAds > secondThreshold;


        if (fullWatch)
            rewardMiltipler *= miltiplerThreshold;

        PayOut();
        base.OnClose();
    }

    public override void OnError()
    {
        if (rewRoutine != null)
        {
            StopCoroutine(rewRoutine);
            rewRoutine = null;
        }

        PayOut();
        base.OnError();
    }

    private void PayOut()
    {
        float amount = GetPayOutAmount();
        SaveManager.Data.AddBalanse(amount);
        NotificationRoot.Instance.ShowNotification("<color=#0f0>+$" + CollectionEntityFull.FormatWithSuffix(amount));
    }

    private float GetPayOutAmount()
    {
        return rewardMiltipler * Mathf.Max(SaveManager.Data.balance, minAmout);
    }

    private void UpdateTextImmediately()
    {
        if (textDescription == null) return;

        float amount = GetPayOutAmount();
        int displayValue = Mathf.Max(1, Mathf.RoundToInt(amount));

        // Подставляем только число в строку
        textDescription.text = string.Format(formatDescription, CollectionEntityFull.FormatWithSuffix(displayValue));
        // Если хочешь полностью динамический текст — просто сделай formatDescription = "Вы получите\n<color=#0f0>+$%s</color> как приз!"
        // и используй string.Format(formatDescription, CollectionEntityFull.FormatWithSuffix(displayValue))
    }

    private IEnumerator StartRew()
    {
        while (true)
        {
            // Классическая геометрическая прогрессия — именно то, что ты хотел
            float delta = targetMultiplier - rewardMiltipler;
            rewardMiltipler += delta * growthRate;

            // Если уже почти пришли — просто фиксируем
            if (Mathf.Abs(delta) < 0.00001f)
                rewardMiltipler = targetMultiplier;

            UpdateTextImmediately();

            yield return new WaitForSeconds(timeUpdateRew);
        }
    }
}