using System.Collections;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class ConveyorRewardSpawn : PlayerInteractionObject
{
    public Image image;
    public float time;
    public override void OnEnter(PlayerInteraction player)
    {
    }
    public override void OnActive()
    {
        if (!Conveyor.Instance.rewardSpawn)
        {
            StartCoroutine(roundReward());
        }
        
    }
    public override void OnDeactive()
    {
        StopAllCoroutines();
        image.fillAmount = 0;
    }
    private IEnumerator roundReward()
    {
        float timeStart = Time.time;
        float timeOfset = 0f;
        while(timeOfset < time)
        {
            yield return null;
            timeOfset = Time.time - timeStart;
            image.fillAmount = timeOfset / time;
        }
        image.fillAmount = 1f;
        SDKManager.instance.RewardOne(() =>
        {
            Conveyor.Instance.rewardSpawn = true;
            image.fillAmount = 0f;
        });
    }
}
