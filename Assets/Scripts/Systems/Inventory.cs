using UnityEngine;
using System.Collections.Generic;

public class Inventory : MonoBehaviour
{
    public CropData CD;
    public ItemData ID;
    public List<Item> inventory = new List<Item>();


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
        //inventory[0].setInventoryAmount(2); //Setting Corn Amount to 2
        //Debug.Log(inventory[0].getInventoryAmount()); 
        

    }
   

    // Update is called once per frame
    void Update()
    {
        //Testing Code
        inventory[0].setInventoryAmount(2); //Setting Corn Amount to 2
        Debug.Log(inventory[0].getInventoryAmount());
    }
}
