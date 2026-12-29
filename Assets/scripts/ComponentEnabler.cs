using System;
using UnityEngine;
using UnityEngine.UI;

public class ComponentEnabler : MonoBehaviour
{
    [SerializeField]
    GameObject glowObject;

    [SerializeField]
    BoxCollider targetCollider;

    void Start()
    {
        targetCollider = GetComponent<BoxCollider>();
    }

    public void EnableComponent(Behaviour targetComponent)
    {
        targetComponent.enabled = true;
    }

    public void DisableComponent(Behaviour targetComponent)
    {
        targetComponent.enabled = false;
    }

    public void BlockRaycast(CanvasGroup target)
    {
        // if (target == null)
        // {
        //     return;
        // }
        // if (glowObject == null)
        // {
        //     return;
        // }

        if (target != null)
        {
            target.blocksRaycasts = false;
        }
        if (glowObject != null)
        {
            glowObject.SetActive(false);
        }

        if (targetCollider != null)
        {
            targetCollider.enabled = true;
        }
    }

    public void UnblockRaycast(CanvasGroup target)
    {
        // if (target == null)
        // {
        //     return;
        // }
        // if (glowObject == null)
        // {
        //     return;
        // }

        if (target != null)
        {
            target.blocksRaycasts = true;
        }
        if (glowObject != null)
        {
            glowObject.SetActive(true);
        }

        if (targetCollider != null)
        {
            targetCollider.enabled = false;
        }
    }


}
