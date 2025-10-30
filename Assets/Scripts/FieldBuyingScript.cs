using UnityEngine;
using System.Collections;



public class FieldBuyingScript : MonoBehaviour
{
    private GameObject thisObject;  //Self Reference
    public GameObject Field;        //Field
    public GameObject FieldHandler; //Field Handler object for fields, determines active
    private bool inRange = false;   //If player is in range of the farms

    /// <summary>
    /// Function for finding children
    /// </summary>
    /// <param name="parent"> Parent Object </param>
    /// <param name="tag"> Tag of Child you want </param>
    /// <returns> Child with Tag entered </returns>
    GameObject FindChildWithTag(GameObject parent, string tag)
    {
        GameObject child = null;

        foreach (Transform transform in parent.transform)
        {
            if (transform.CompareTag(tag))
            {
                child = transform.gameObject;
            }
        }

        return child;
    }

    void Start()
    {

        thisObject = this.gameObject; 

        Field = FindChildWithTag(thisObject, "Field");              //Function Call for finding Child

        FieldHandler = FindChildWithTag(thisObject, "FieldHandler");//Function Call for finding Child

        Debug.Log("thisObject: " + thisObject.name);    //Debug
        Debug.Log("Field: " + Field.name);
        Debug.Log("FieldHandler: " + FieldHandler.name);
    }

    void OnTriggerEnter (Collider other)
    {
        Debug.Log("Enter"); //Debug
        inRange = true;
    }

    void OnTriggerExit (Collider other)
    {
        Debug.Log("Exit");  //Debug
        inRange = false;
    }

    void Update()
    {
        if (inRange)
        {
            if (Input.GetKeyDown("e"))
            {
                Debug.Log("e key was pressed"); //Debug
                Field.SetActive(true);          //Activate Children
                FieldHandler.SetActive(true);   //Activate Children
            }
        }
    }
}
