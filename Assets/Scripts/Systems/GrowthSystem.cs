using UnityEngine;
using System.Collections.Generic;

public class GrowthSystem : MonoBehaviour
{
    public static GrowthSystem Instance;
    public List<PlantedCrop> activeCrops = new List<PlantedCrop>();

    //gT = growthTime, gL = growthLength, isG = isGrown -- all related to the PlantedCrop Class
    public void AddPlantedCrop(GameObject cObject, float gT, float gL)
    {
        PlantedCrop pc = new PlantedCrop();

        pc.cropObject = cObject;

        pc.growthTime = gT;
        pc.growthLength = gL;
        pc.plantedAt = Time.time;

        activeCrops.Add(pc);
    }

    void Awake()
    {
        Instance = this;
    }


    void Update()
    {
        float gameTime = Time.time;

        if (activeCrops.Count > 0)
        {

            for (int i = activeCrops.Count - 1; i >= 0; i--)
            {
                PlantedCrop crop = activeCrops[i];

                //A Method in Planted Crop
                if (crop.isGrowing(gameTime))
                {
                    //Destroy(crop.cropObject);
                    activeCrops.RemoveAt(i);
                    
                }
                else
                {
                    float delta = Time.deltaTime; // Moves a certain units up within said frame
                    crop.cropObject.transform.localPosition += new Vector3(0,crop.growthLength * delta,0);
                }
            }
        }
    }
}