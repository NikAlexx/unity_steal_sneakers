using System;
using UnityEngine;

public class SettingsSkreen : MonoBehaviour
{
    public Data data = new();
    public SwitchBase unMuteSwith;
    public bool stdMute = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        unMuteSwith.startOn = !data.mute;
    }

    public void SettingsSetActive(bool active)
    {
        gameObject.SetActive(active);
    }
    public void SetMute(bool mute)
    {
        data.mute = mute;
    }
    [Serializable]
    public class Data
    {
        public bool mute
        {
            get
            {
                return PlayerPrefs.GetInt("mute_settings", stdMute ? 1 : 0) == 1;
            }
            set
            {
                PlayerPrefs.SetInt("mute_settings", value ? 1 : 0);
            }
        }
        public bool stdMute = false;
    }
}
