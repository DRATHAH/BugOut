using UnityEngine;

public class Catchable : MonoBehaviour
{
    public Bug bug;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Catch()
    {
        Debug.Log("Caught " + bug.name + "!");
        Destroy(gameObject);
    }
}
