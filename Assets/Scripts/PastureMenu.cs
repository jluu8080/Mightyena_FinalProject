using UnityEngine;

public class PastureMenu : MonoBehaviour
{

    private bool inRange = false;

    void OnTriggerEnter(Collider other)
    {
        Debug.Log("Enter"); //Debug
        inRange = true;
    }

    void OnTriggerExit(Collider other)
    {
        Debug.Log("Exit");  //Debug
        inRange = false;
    }

    void Update()
    {
        
    }
}
