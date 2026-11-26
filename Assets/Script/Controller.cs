using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Script;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;
using UnityEngine.Serialization;
using Object = UnityEngine.Object;

public class Controller : MonoBehaviour
{
    [SerializeField] public InteractableObject Pouch, Clicker;
    [SerializeField] private Hand leftHand, rightHand;
    [SerializeField] private InputActionAsset actionAsset;
    [SerializeField] private InputActionReference commandWorm;
    [SerializeField] private InputActionReference interactLeft, interactRight, useObjectLeft, useObjectRight;
    [SerializeField] private Transform testPositionForWormMovement;
    public static List<TrackableObject> TrackableObjects;


    public float MaximumDistanceForGrab;
    
    [Header("Debugging")] 
    public bool printDistances;

    public Color closeEnoughColor, tooFarColor;
    private Color leftHandColor, rightHandColor;

    private void OnEnable()
    {
        
    }

    private void OnDisable()
    {
        
    }
    
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // commandWorm = actionAsset.FindAction("CommandThere");
        // if(commandWorm == null) Debug.LogError("CommandWorm action not found");
        // interactLeft = actionAsset.FindAction("Interact");
        // if(interactLeft == null) Debug.LogError("Interact action not found");
        // if (commandWorm != null)
        // {
        //     Debug.Log(commandWorm);
        //     commandWorm.Enable();
        // }
        findActions(commandWorm, "CommandThere");
        findActions(interactLeft, "InteractLeft");
        findActions(interactRight, "InteractRight");
        findActions(useObjectLeft, "UseObjectLeft");
        findActions(useObjectRight, "UseObjectRight");
        TrackableObjects = findObjectsInSceneByType<TrackableObject>();
        foreach (var interactableObject in TrackableObjects)
        {
            Debug.Log(interactableObject.ToString());
        }
        
        

    }

    private List<T> findObjectsInSceneByType<T>() where T : MonoBehaviour
    {
        var array = (T[])Resources.FindObjectsOfTypeAll(typeof(T));
        return array.ToList();
    }

    private void findActions(InputAction action, string actionName)
    {
        action = actionAsset.FindAction(actionName);
        if (action == null) Debug.LogError("Action not found: " + actionName);
        if (action != null)
        {
            action.Enable();
            Debug.Log("Action: " + action.name + " is enabled");
        }
    }

    // Update is called once per frame
    void Update()
    {
        setDistances(printDistances);
        //drawLinesFromHands();
        if (commandWorm.action.WasPressedThisFrame())
        {
            Debug.Log("Worm, follow my command");
            SystemManager.InvokeCommandWormToNewPosition(testPositionForWormMovement.position);
        }
        if (interactLeft.action.WasPressedThisFrame())
        {
            Debug.Log("Interact");
            switch (leftHand.canGrab)
            {
                case true:
                    SystemManager.InvokeLeftInteract(leftHand.target.transform.position, leftHand);
                    Debug.Log("Interacted with Left hand");
                    break;
                case false:
                    Debug.Log("No interacting on the left hand");
                    break;
            }
        }

        if (interactLeft.action.WasReleasedThisFrame())
        {
            Debug.Log("Stopped interacting with left hand");
            SystemManager.InvokeInteractLeftReleased(leftHand.target.transform.position, leftHand);
        }
        
        if (interactRight.action.WasPressedThisFrame())
        {
            Debug.Log("Interact");
            switch (rightHand.canGrab)
            {
                case true:
                    SystemManager.InvokeRightInteract(rightHand.target.transform.position, rightHand);
                    Debug.Log("Interacted with Right hand");
                    break;
                case false:
                    Debug.Log("No interacting on the right hand");
                    break;
            }
        }
        if (interactRight.action.WasReleasedThisFrame())
        {
            Debug.Log("Stopped interacting with right hand");
            SystemManager.InvokeInteractRightReleased(rightHand.target.transform.position, rightHand);
        }
    }

    private void setDistances(bool Print)
    {
        //Debug.Log("Print distances");
        var closestLeftObject = TrackableObjects[0];
        var closestLeftDistance = float.MaxValue;
        var closestRightObject = TrackableObjects[0];
        var closestRightDistance = float.MaxValue;
        for (int i = 1; i < TrackableObjects.Count; i++)
        {
            if (Vector3.Distance(leftHand.transform.position, TrackableObjects[i].transform.position) <= closestLeftDistance)
            {
                closestLeftObject = TrackableObjects[i];
                closestLeftDistance = Vector3.Distance(leftHand.transform.position, TrackableObjects[i].transform.position);
            }
            if(Vector3.Distance(rightHand.transform.position, TrackableObjects[i].transform.position) <= closestRightDistance)
            {
                closestRightObject = TrackableObjects[i];
                closestRightDistance = Vector3.Distance(rightHand.transform.position, TrackableObjects[i].transform.position);
            }
        }
        Debug.Log(closestLeftObject.name + " is " + closestLeftDistance + " away");
        if(!leftHand.handHoldingObject) leftHand.setGrabbableObject(closestLeftObject, MaximumDistanceForGrab);
        if(!rightHand.handHoldingObject) rightHand.setGrabbableObject(closestRightObject, MaximumDistanceForGrab);
        
    }
}
