using TMPro;
using UnityEngine;

public class BalanseViever : MonoBehaviour
{
    public TextMeshProUGUI text;
    public string format = "${0}";
    public void OnEnable()
    {
        NewBalanse(SaveManager.Data.balance);
        SaveManager.Data.OnNewBalanse += NewBalanse;
    }
    public void OnDisable()
    {
        SaveManager.Data.OnNewBalanse -= NewBalanse;
    }
    public void NewBalanse(float newValue)
    {
        string text = CollectionEntityFull.FormatWithSuffix(newValue);
        this.text.text = string.Format(format, text);
    }
}
