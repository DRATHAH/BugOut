using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem;

public class Test : MonoBehaviour
{
    public InputActionAsset actions;
    public InputAction checkInventory;
    public Bug bugToAdd;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (actions.FindAction("Previous").triggered)
        {
            Debug.Log("pressed");
            Inventory.instance.Add(bugToAdd);
        }
    }
}
