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
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // optional, but keeps it alive across scenes
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
        }
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        inventory.Add(CD.Carrot);
        inventory.Add(CD.Corn);
        inventory.Add(CD.Eggplant);
        inventory.Add(CD.Tomato);
        inventory.Add(CD.Turnip);

        inventory.Add(ID.Money);

        //Testing Code
        inventory[0].setInventoryAmount(5); //Setting Carrots Amount to 2
        Debug.Log(inventory[0].getInventoryAmount());

        inventory[1].setInventoryAmount(5); //Setting Corn Amount to 2
        Debug.Log(inventory[1].getInventoryAmount());

        inventory[2].setInventoryAmount(5); //Setting Carrots Amount to 2
        Debug.Log(inventory[2].getInventoryAmount());

        inventory[3].setInventoryAmount(5); //Setting Corn Amount to 2
        Debug.Log(inventory[3].getInventoryAmount());

        inventory[4].setInventoryAmount(5); //Setting Carrots Amount to 2
        Debug.Log(inventory[4].getInventoryAmount());

        inventory[5].setInventoryAmount(5); //Setting Carrots Amount to 2
        Debug.Log(inventory[5].getInventoryAmount());

    }
   

    /*
    // Update is called once per frame
    void Update()
    {

    }
    */
}
