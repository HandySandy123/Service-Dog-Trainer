using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CommandBuilder : MonoBehaviour
{
    [SerializeField] List<GameObject> hotspots ;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SystemManager.ClickerClicked += checkForCommand;
        hotspots = GameObject.FindGameObjectsWithTag("HotSpot").ToList();
        Debug.Log(hotspots.Count);
    }

    public void checkForCommand()
    {
        Debug.Log("Checking for command");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
