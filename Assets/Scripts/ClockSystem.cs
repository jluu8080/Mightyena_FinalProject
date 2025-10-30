using UnityEngine;
using System;

public class ClockSystem : MonoBehaviour
{
    public DateTime timeNow;
    public string SaveTime;

    //Get the system time
    void Awake()
    {
        timeNow = DateTime.Now;
        SaveTime = timeNow.ToString();

        Debug.Log("Current time: " + SaveTime);

    }

    //Save it
    private void saveTime()
    {
        Debug.Log("Saved Time: " + SaveTime);
    }

    //Load it


    //Show time passed


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Awake();
        saveTime();
    }
    /*

    // Update is called once per frame
    void Update()
    {
        
    }
    */
}
