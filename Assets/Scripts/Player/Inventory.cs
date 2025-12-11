using UnityEngine;
using System.Collections.Generic;

public class Inventory : MonoBehaviour
{
    public CropData CD;
    public ItemData ID;
    public static Inventory Instance;
    public List<Item> inventory = new List<Item>();

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        //}


        // Start is called once before the first execution of Update after the MonoBehaviour is created
        //void Start()
        //{
        //Crops
        inventory.Add(CD.Carrot); //Index 0
        inventory.Add(CD.Corn);   //Index 1
        inventory.Add(CD.Eggplant); //Index 2
        inventory.Add(CD.Tomato); //Index 3
        inventory.Add(CD.Turnip); //Index 4

        //Items
        inventory.Add(ID.Money);//Index 5
        inventory.Add(ID.Dept);//Index 6
    }
    /*
    // Update is called once per frame
    void Update()
    {

    }
    */
}
