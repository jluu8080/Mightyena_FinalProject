using UnityEngine;


public class Inventory : MonoBehaviour
{
    //public [][2] cropList

    public class Carrot
    {
        public GameObject carrot;

        public float growthLength = 0.10f; //Growth length per seconds for right now.
        public int growthTime = 0; //In seconds

        public int harvestAmount = 3; //Amount given when harvested
        public int sellPrice = 10; //How much the crop is worth

        public int inventoryAmount = 0; //How much does the player have of this crop.


        public Carrot(GameObject c)
        {
            carrot = c;
        }


        public int getHarvestAmount()
        {
            return harvestAmount;
        }

        public int getSellPrice()
        {
            return sellPrice;
        }

        public float getGrowthLength()
        {
            return growthLength;
        }

        public int getGrowthTime()
        {
            return growthTime;
        }

        public int getInventoryAmount()
        {
            return inventoryAmount;
        }
    }

    public class Corn
    {
        public GameObject corn;
        public float growthLength = 0.10f;
        public int growthTime = 0; //In seconds

        public int harvestAmount = 10; //Har
        public int inventoryAmount = 0;
    }

    public class Eggplant
    {
        public GameObject eggplant;
        public float growthLength = 0.10f;
        public int growthTime = 0; //In seconds

        public int harvestAmount = 8; //Amount given during harvest
    }

    public class Turnip
    {
        public GameObject turnip;
        public float growthLength = 0.10f;
        public int growthTime = 0; //In seconds

        public int harvestAmount = 12; //Amount given during harvest
    }

    public class Tomato
    {
        public GameObject tomato;
        public float growthLength = 0.10f;
        public int growthTime = 0; //In seconds

        public int harvestAmount = 20; //Amount given during harvest
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
