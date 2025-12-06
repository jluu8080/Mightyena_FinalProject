using UnityEngine;

public class CropData : MonoBehaviour
{
    //Crops are listed in order in which they're listed in the InventoryList
    public Item Carrot;  //Index 0
    public Item Corn;    //Index 1
    public Item Eggplant; //Index 2
    public Item Tomato;  //Index 3
    public Item Turnip;  //Index 4

    private void Awake() //Runs once when Game is runned
    {

        //Carrot Object Definition---------
        Carrot.itemName = "Carrots";
        Carrot.inventoryAmount = 100;

        Carrot.isCrop = true;
        Carrot.growthTime = 14f;//in Seconds
        Carrot.growthLength = 0.10f;
        Carrot.harvestAmount = 5;
        //----------------------------------




        //Corn Object Definition------------
        Corn.itemName = "Corn";
        Corn.inventoryAmount = 5;

        Corn.isCrop = true;
        Corn.growthTime = 10f;
        Corn.growthLength = 1f;
        Corn.harvestAmount = 10;
        //----------------------------------




        //Eggplant Object Definition--------
        Eggplant.itemName = "Eggplant";
        Eggplant.inventoryAmount = 5;

        Eggplant.isCrop = true;
        Eggplant.growthTime = 15f;
        Eggplant.growthLength = 1f;
        Eggplant.harvestAmount = 15;
        //----------------------------------




        //Tomato Object Definition----------
        Tomato.itemName = "Tomatoes";
        Tomato.inventoryAmount = 5;

        Tomato.isCrop = true;
        Tomato.growthTime = 10f;
        Tomato.growthLength = 1f;
        Tomato.harvestAmount = 20;
        //----------------------------------



        //Turnip Object Definition----------
        Turnip.itemName = "Turnip";
        Turnip.inventoryAmount = 5;

        Turnip.isCrop = true;
        Turnip.growthTime = 5f;
        Turnip.growthLength = 1f;
        Turnip.harvestAmount = 8;
        //----------------------------------
    }
}