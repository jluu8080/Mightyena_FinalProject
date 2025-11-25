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

        //Testing Code
        inventory[0].setInventoryAmount(5); //Setting Carrots Amount to 5
        Debug.Log(inventory[0].getInventoryAmount());

        inventory[1].setInventoryAmount(5); //Setting Corn Amount to 5
        Debug.Log(inventory[1].getInventoryAmount());

        inventory[2].setInventoryAmount(5); //Setting Eggplant Amount to 5
        Debug.Log(inventory[2].getInventoryAmount());

        inventory[3].setInventoryAmount(5); //Setting Tomato Amount to 5
        Debug.Log(inventory[3].getInventoryAmount());

        inventory[4].setInventoryAmount(5); //Setting Turnip Amount to 5
        Debug.Log(inventory[4].getInventoryAmount());

        inventory[5].setInventoryAmount(100); //Setting Money Amount to 
        Debug.Log(inventory[5].getInventoryAmount());

    }
   

    /*
    // Update is called once per frame
    void Update()
    {

    }
    */
}
