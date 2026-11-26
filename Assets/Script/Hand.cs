using System;
using System.Diagnostics;
using Script;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;
using Debug = UnityEngine.Debug;

public class Hand : MonoBehaviour
{
    [SerializeField] private bool leftHand;

    [FormerlySerializedAs("closestIObject")] public float closestInteractiveObject;
    public TrackableObject trackedItem;
    public bool handHoldingObject = false;
    public Transform target;
    [SerializeField] private InputActionReference pickUpAction;
    public bool canGrab; 

    private void OnEnable()
    {
        SystemManager.HandCanGrab += setCanGrab;
        SystemManager.HandCannotGrab += setCanGrab;
        if (leftHand)
        {
            SystemManager.InteractLeft += grab;
            SystemManager.InteractLeftReleased += release;
        }
        else
        {
            SystemManager.InteractRight += grab;
            SystemManager.InteractRightReleased += release;
        }
        
    }

    private void OnDisable()
    {
        SystemManager.HandCanGrab -= setCanGrab;
        SystemManager.HandCannotGrab -= setCanGrab;
        if (leftHand)
        {
            SystemManager.InteractLeft -= grab;
            SystemManager.InteractLeftReleased -= release;
        }
        else
        {
            SystemManager.InteractRight -= grab;
            SystemManager.InteractRightReleased -= release;
        }
    }

    private void setCanGrab(bool canGrab)
    {
        this.canGrab = canGrab;
    }

    private void Update()
    {
        
    }
    

    public void grab(Vector3 position, Hand hand)
    {
        if (canGrab)
        {
            handHoldingObject = true;
            canGrab = false;
            if (trackedItem is TreatPouch treatPouch)
            {
                treatPouch.SpawnTreat(position, hand);
            }
        }
    }
    public void release(Vector3 position, Hand hand)
    {
        if (trackedItem != null && handHoldingObject)
        {
            handHoldingObject = false;
            trackedItem = null;
        }
    }

    public void setChild(Transform child, bool adopt)
    {
        if (adopt)
        {
            child.transform.SetParent(this.transform);
        }
        else
        {
            child.transform.SetParent(null);
        }
    }

    

    public void setGrabbableObject(TrackableObject closestItem, float maxDistance)
    {
        var Handedness = leftHand ? "Left Hand" : "Right Hand";
        closestInteractiveObject = Vector3.Distance(closestItem.transform.position, target.position);
        Debug.Log("Closest Object to " + Handedness + " is: " + closestItem.name);
        if (Vector3.Distance(transform.position, closestItem.transform.position) < maxDistance)
        {
            trackedItem = closestItem;
            canGrab = true;
            if (closestItem is InteractableObject interactableObject)
            {
                Debug.Log("Hand can grab " + interactableObject.name);
            }
        }else
        {
            canGrab = false;
            Debug.Log("Hand can't grab " + closestItem.name);
        }
    }
}
