using UnityEngine;

public abstract class PlayerInteractionObject : MonoBehaviour
{
    public float distanseVisible = 10;
    public bool canUpdate = true;
    public bool canActive = true;
    public bool canError = false;
    public Transform transformForTextView;
    public Transform transformCenter;

    [System.NonSerialized]
    public bool distanceIsVisible;
    [System.NonSerialized]
    public bool distanseIsActive;
    [System.NonSerialized]
    public bool isCanUpdate = true;
    [System.NonSerialized]
    public bool isCanActive = true;

    public virtual void OnEnable()
    {
        PlayerInteraction.Add(this);
    }
    public virtual void OnDisable()
    {
        PlayerInteraction.Remove(this);
    }
    public virtual void OnVisibleText()
    {
        if(transformForTextView) transformForTextView.gameObject.SetActive(true);
    }
    public virtual void OnDevisibleText()
    {
        if(transformForTextView) transformForTextView.gameObject.SetActive(false);
    }
    public virtual void OnActive()
    {

    }    
    public virtual void OnDeactive()
    {

    }
    public virtual void OnEnter(PlayerInteraction player)
    {

    }
    public virtual string GetEButtonName()
    {
        return "";
    }
    public virtual string GetEButtonDescription()
    {
        return "";
    }
    public virtual string GetError()
    {
        return "";
    }
}
