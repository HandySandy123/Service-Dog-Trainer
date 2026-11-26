using System;
using System.Collections.Generic;
using Script;
using UnityEngine;
using Random = UnityEngine.Random;

public class TreatPouch : TrackableObject
{
    public Treat Treat;
    public float scaleIncrease = 4f;
    public int maxTreatsInScene = 50;
    private Queue<Treat> treats = new Queue<Treat>();
    
    private void AddToTreatsArray(Treat newTreat)
    {
        if(treats.Count >= maxTreatsInScene) {Destroy(treats.Dequeue());}
        treats.Enqueue(newTreat);
    }

    public void SpawnTreat(Vector3 position, Hand hand)
    {
        var treatMat = Instantiate(Treat.GetComponent<MeshRenderer>().material);
        treatMat.SetFloat("_DisplaceValue", Random.value*360.0f);
        //Debug.Log(treatMat.GetFloat("_DisplaceValue"));
        var newTreat = Instantiate(Treat, position, Quaternion.identity, hand.target.transform);
        hand.setChild(newTreat.transform, true);
        newTreat.gameObject.SetActive(true);
        newTreat.transform.localScale *= scaleIncrease;
        newTreat.GetComponent<MeshRenderer>().material = treatMat;
        newTreat.transform.SetParent(hand.transform);
        newTreat.transform.position = hand.target.transform.position;
        newTreat.transform.rotation = hand.transform.rotation;
        newTreat.Interact(position, hand);
        Debug.Log("Getting treat from bag");
        AddToTreatsArray(newTreat);
    }

    
}
