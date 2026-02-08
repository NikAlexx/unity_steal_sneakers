using System.Collections.Generic;
using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    public float distanseActivate;
    public static HashSet<PlayerInteractionObject> interactions = new(128);
    public static HashSet<PlayerInteractionObject> interactionsDistanseActive = new(8);
    public static PlayerInteractionObject active;
    private static PlayerInteractionObject activeOld;
    private RobloxLikeCamera cam => RobloxLikeCamera.Instance;
    private MonoBehaviour player => RobloxLikeMovement.Instance;
    public Transform slot;
    public static PlayerInteractionObject ItemInHand;
    public static void Add(PlayerInteractionObject interaction)
    {
        interactions.Add(interaction);
    }
    public static void Remove(PlayerInteractionObject interaction)
    {
        interactions.Remove(interaction);
        if(interactionsDistanseActive.Contains(active))
        {
            RemoveActive(interaction);
        }
    }
    private static void AddActive(PlayerInteractionObject interaction)
    {
        interactionsDistanseActive.Add(interaction);
        if (active == null)
        {
            _addActive(interaction);
        }
    }
    private static void RemoveActive(PlayerInteractionObject interaction)
    {
        interactionsDistanseActive.Remove(interaction);
        if(active == interaction)
        {
            var enumerator = interactionsDistanseActive.GetEnumerator();
            if (enumerator.MoveNext())
            {
                _addActive(enumerator.Current);
            }
            else
            {
                _removeActive();
            }
        }
    }
    private static void _addActive(PlayerInteractionObject interaction)
    {
        active = interaction;
        EButtonManager.Instance.EButtonNew(active.GetEButtonName(), active.GetEButtonDescription());
    }
    private static void _removeActive()
    {
        active = null;
        EButtonManager.Instance.EButtonOff();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InputManager.Instance.onClikKeyCodeE += OnClikKeyCodeE;
    }

    private void OnClikKeyCodeE()
    {
        if(active != null)
        {
            active.OnEnter(this);
        }
    }

    // Update is called once per frame
    void LateUpdate()
    {
        var enumerator = interactions.GetEnumerator();
        while (enumerator.MoveNext())
        {
            var obj = enumerator.Current;
            

            if(obj.canUpdate)
            {
                if(!obj.isCanUpdate)
                {
                    obj.isCanUpdate = true;
                    if (obj.transformForTextView) obj.transformForTextView.gameObject.SetActive(true);
                }
            }
            else
            {
                if (obj.isCanUpdate)
                {
                    obj.isCanUpdate = false;
                    if (active)
                    {
                        RemoveActive(obj);
                    }
                    if (obj.transformForTextView) obj.transformForTextView.gameObject.SetActive(false);
                }
                continue;
            }
            float d = (obj.transform.position - transform.position).sqrMagnitude;
            bool isVisble = d <= obj.distanseVisible * obj.distanseVisible;


            if (isVisble)
            {
                if(!obj.distanceIsVisible)
                {
                    obj.distanceIsVisible = true;

                    // onVisable
                    obj.OnVisibleText();
                }
                if (obj.transformForTextView != null && obj.transformForTextView.rotation != cam.transform.rotation)
                {
                    obj.transformForTextView.rotation = cam.transform.rotation;
                }


                if (obj.canActive != obj.isCanActive)
                {
                    obj.isCanActive = obj.canActive;
                    if (obj.distanseIsActive)
                    {
                        if (obj.transformCenter) RemoveActive(obj);
                        else obj.OnDeactive();
                    }
                    continue;
                }
                if (!obj.canActive || ItemInHand == obj) continue;

                bool isActive = d <= distanseActivate * distanseActivate;
                if (isActive != obj.distanseIsActive)
                {
                    obj.distanseIsActive = isActive;

                    if (isActive)
                    {
                        if (obj.transformCenter) AddActive(obj);
                        else obj.OnActive();
                    }
                    else
                    {
                        if (obj.transformCenter) RemoveActive(obj);
                        else obj.OnDeactive();
                    }
                }
            }
            else if (obj.distanceIsVisible && !isVisble)
            {
                obj.distanceIsVisible = false;
                // onDisactive
                obj.OnDevisibleText();
            }
        }

        if (active)
        {
            EButtonManager.Instance.EButtonNewPos(active.transformCenter.position);
        }
    }
}
