using UnityEngine;
using System.Collections.Generic;

public class GrowthSystem : MonoBehaviour
{
    public static GrowthSystem Instance;
    public List<PlantedCrop> activeCrops = new List<PlantedCrop>();
    //public int cropsGrown = 0;

    //gT = growthTime, gL = growthLength, isG = isGrown -- all related to the PlantedCrop Class
    public void AddPlantedCrop(GameObject cObject, int cropIndex, float gT, float gL, int numInLine, Field_Manager fm)
    {
        PlantedCrop pc = new PlantedCrop();

        pc.cropObject = cObject;
        pc.field_Manager = fm;

        pc.growthTime = gT;
        pc.growthLength = gL;
        pc.plantedAt = Time.time;

        pc.cropSelectionIndex = cropIndex;
        pc.placeInLine = numInLine;

        activeCrops.Add(pc);
    }

    public void HarvestCrop(int numInLine, Field_Manager fm)
    {
        //Debug.Log("I got to the method at least!");
        //Debug.Log(activeCrops.Count);

        for (int i = 0; i<activeCrops.Count; i++)
        {
            Debug.Log(i);
            if (activeCrops[i].placeInLine == numInLine && activeCrops[i].field_Manager == fm)
            {
                int harvestAmount =  Inventory.Instance.inventory[activeCrops[i].cropSelectionIndex].getHarvestAmount();
                int currentAmount =  Inventory.Instance.inventory[activeCrops[i].cropSelectionIndex].getInventoryAmount();
                int newAmount = harvestAmount + currentAmount;
                
                Inventory.Instance.inventory[activeCrops[i].cropSelectionIndex].setInventoryAmount(newAmount);

                Destroy(activeCrops[i].cropObject);
                activeCrops.RemoveAt(i);
                break;
            }
        }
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

            for (int i = activeCrops.Count-1; i >= 0; i--)
            {
                PlantedCrop crop = activeCrops[i];

                //A Method in Planted Crop
                if (crop.isGrowing(gameTime) && crop.isGrown != true)
                {
                    float delta = Time.deltaTime; // Moves a certain units up within said frame
                    crop.cropObject.transform.localPosition += new Vector3(0, crop.growthLength * delta, 0);
                }
                
            }
           
        }
    }
}