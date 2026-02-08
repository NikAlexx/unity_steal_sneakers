using UnityEngine;
using TMPro;
using System.Collections;

public class NotificationRoot : MonoBehaviour
{
    public TextMeshProUGUI textNotification;
    public static NotificationRoot Instance = new();
    public float TimeStd = 5f;
    private IEnumerator oneNotification;

    void Awake()
    {
        Instance = this;
    }
    public void ShowNotification(string message, float time = -1)
    {
        if (!textNotification) return;
        if(time == -1) time = TimeStd;
        textNotification.text = message;
        textNotification.gameObject.SetActive(true);
        if(oneNotification != null) StopCoroutine(oneNotification);
        oneNotification = _ShowNotification(time);
        StartCoroutine(oneNotification);
    }
    public IEnumerator _ShowNotification(float time)
    {
        yield return new WaitForSeconds(time);
        textNotification.gameObject.SetActive(false);
        oneNotification = null;
    }
}
