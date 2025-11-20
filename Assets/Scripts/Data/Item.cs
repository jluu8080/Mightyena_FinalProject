using UnityEngine;

[System.Serializable]
public class Item
{
    public GameObject Object;

    public string itemName;

    public bool isCrop = false;
    public float growthTime = 0f;
    public float growthLength = 0f;
    public int harvestAmount = 0;

    public int inventoryAmount = 0;



    public void setItemName(string name)
    {
        itemName = name;
    }

    public void setIsCrop(bool c)
    {
        isCrop = c;
    }

    public void setGrowthTime(float time)
    {
        growthTime = time;
    }

    public void setGrowthLength(float length)
    {
        growthTime = length;
    }
    
    public void setHarvestAmount(int amount)
    {
        harvestAmount = amount;
    }

    public void setInventoryAmount(int amount)
    {
        inventoryAmount = amount;
    }

    public GameObject getGameObject()
    {
        return Object;
    }

    public string getItemName()
    {
        return itemName;
    }

    public bool getIsCrop()
    {
        return isCrop;
    }

    public float getGrowthTime()
    {
        return growthTime;
    }

    public float getGrowthLength()
    {
        return growthLength;
    }

    public int getHarvestAmount()
    {
        return harvestAmount;
    }

    public int getInventoryAmount()
    {
        return inventoryAmount;
    
    }
}