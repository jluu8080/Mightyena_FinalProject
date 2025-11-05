using UnityEngine;
using System.Collections.Generic;

public class Inventory : MonoBehaviour
{
<<<<<<<< HEAD:Assets/Scripts/Inventory.cs
    //public CropData CD;
    public ItemData ID;
========
    public CropData CD;
>>>>>>>> parent of 81281f8 (Small Fixes to Inventory UI):Assets/Scripts/Data/Inventory.cs
    public List<Item> inventory = new List<Item>();


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        /*inventory.Add(CD.Carrot);
        inventory.Add(CD.Corn);
        inventory.Add(CD.Eggplant);
        inventory.Add(CD.Tomato);
        inventory.Add(CD.Turnip);

        //Testing Code
        inventory[0].setInventoryAmount(2); //Setting Corn Amount to 2
        Debug.Log(inventory[0].getInventoryAmount()); 
        */

    }


        

    // Update is called once per frame
    void Update()
    {
        
    }
   
}
