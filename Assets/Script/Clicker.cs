using Script;
using UnityEngine;

public class Clicker : InteractableObject
{
    
    public void click()
    {
        Debug.Log("Click Clicker");
        SystemManager.InvokeClickerClicked();
    }
    
}
