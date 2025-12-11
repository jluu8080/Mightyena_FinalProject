using UnityEngine;

public class ItemData : MonoBehaviour
{
    public Item Money;
    public Item Dept;

    private void Awake()
    {
        //Money Item
        Money.itemName = "Money";
        Money.inventoryAmount = 100;

        //Dept Item
        Dept.itemName = "Dept";
        Dept.inventoryAmount = -1000;
        //Rest of the values will be default to zero & false for isCrop

    }

    /*
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }*/
}
