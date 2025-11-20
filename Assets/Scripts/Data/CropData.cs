using UnityEngine;

public class CropData : MonoBehaviour
{
    public Item Carrot;
    public Item Corn;
    public Item Eggplant;
    public Item Tomato;
    public Item Turnip;

    private void Awake() //Runs once when Game is runned
    {

        //Carrot Object Definition---------
        Carrot.itemName = "Carrots";
        Carrot.inventoryAmount = 0;

        Carrot.isCrop = true;
        Carrot.growthTime = 5f;//in Seconds
        Carrot.growthLength = 1f;
        Carrot.harvestAmount = 5;
        //----------------------------------




        //Corn Object Definition------------
        Corn.itemName = "Corn";
        Corn.inventoryAmount = 0;

        Corn.isCrop = true;
        Corn.growthTime = 10f;
        Corn.growthLength = 1f;
        Corn.harvestAmount = 10;
        //----------------------------------




        //Eggplant Object Definition--------
        Eggplant.itemName = "Eggplant";
        Eggplant.inventoryAmount = 0;

        Eggplant.isCrop = true;
        Eggplant.growthTime = 15f;
        Eggplant.growthLength = 1f;
        Eggplant.harvestAmount = 15;
        //----------------------------------




        //Tomato Object Definition----------
        Tomato.itemName = "Tomatoes";
        Tomato.inventoryAmount = 0;

        Tomato.isCrop = true;
        Tomato.growthTime = 10f;
        Tomato.growthLength = 1f;
        Tomato.harvestAmount = 20;
        //----------------------------------



        //Turnip Object Definition----------
        Turnip.itemName = "Turnip";
        Turnip.inventoryAmount = 0;

        Turnip.isCrop = true;
        Turnip.growthTime = 5f;
        Turnip.growthLength = 1f;
        Turnip.harvestAmount = 8;
        //----------------------------------
    }
}