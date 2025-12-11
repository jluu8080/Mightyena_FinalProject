using UnityEngine;
using System;

[System.Serializable]
public class PlantedCrop
{
    public GameObject cropObject;
    
    public float growthTime;
    public float growthLength;
    public float plantedAt = 0f;
    public bool isGrown = false;

    public bool isGrowing(float gameTime)
    {
        if ((gameTime-plantedAt) >= growthTime)
        {
            isGrown = true;
            return true;
        }
        return false;
    }
}
