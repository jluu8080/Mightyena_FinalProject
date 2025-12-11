using UnityEngine;
using System;

[System.Serializable]
public class PlantedCrop
{
    public GameObject cropObject;
    public Field_Manager field_Manager;
    
    public float growthTime;
    public float growthLength;
    public float plantedAt = 0f;

    public int placeInLine;
    public int cropSelectionIndex;
    public bool isGrown = false;

    //A Method to tell GrowthSystem's update method, to transform/move-up the crop and that it's still growing.
    public bool isGrowing(float gameTime)
    {
        //Stop growing if it's passed growing time.
        if ((gameTime-plantedAt) >= growthTime)
        {
            isGrown = true;
            field_Manager.CropFinishedGrowing(placeInLine);
            return false;
        }
        return true;
    }
}
