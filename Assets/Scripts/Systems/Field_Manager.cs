using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic; //For Lists


/*
None of the code below will work without dragging in
the "Crop_Buttons" & "Plot_Buttons" Game Objects onto the SCRIPT! so don't forget!
 */

public class Plot_Manager : MonoBehaviour
{
    //Game Objects
    public InventoryMenu inventoryMenu;

    //General Indexes
    public int Index; //Might need to make more index variables, gets confusing sometimes.
    public int cropSelectionIndex; //Set to -1 just in-case no crops were selected


    //Plot Hole Indexes
    public int PlotStart;  //For Plot Columns in the Menu, the starting Index.
    public int PlotEnd;    //For Plot Columns in the Menu, the ending Index.

    //Button & Plots Lists
    public Transform plotParent;
    public List<Transform> plotList = new List<Transform>(); //Making a List to Store the Plots Local Positions

    public Transform plotButtonParent;
    public List<Button> plotButtonList = new List<Button>(); //Making a list to store all Plot buttons, to detect their clicks later.

    public Transform cropButtonParent;
    public List<Button> cropButtonList = new List<Button>(); //Making a list to store all Crop buttons, to detect their clicks later.

    public Transform fillFieldButtonParent;
    public List<Button> fillFieldButtonList = new List<Button>();

    //Num of Crops Currently Planted Array
    public GameObject[] cropsPlantedArray = new GameObject[25];
    private string[] cropsTags  = { "carrotTag", "cornTag", "eggplantTag", "tomatoTag", "turnipTag" }; 
    public int cropsPlantedIterator = 0;
    public float timer = 0;


   // private bool isGrowing = false;

/*
    public void StartGrowthCycle()
    {
        if (isGrowing) return; // Prevent double-starts
        isGrowing = true;
        timer = 0f; // Optional reset
        Debug.Log("Growth cycle started!");
    }


    void GrowCrops()
    {
        for (int i = 0; i < cropsPlantedIterator; i++)
        {
            GameObject crop = cropsPlantedArray[i];
            if (crop == null) continue;

            for (int j = 0; j < cropsTags.Length; j++)
            {
                if (crop.CompareTag(cropsTags[j]))
                {
                    float growthTime = Inventory.Instance.inventory[j].getGrowthTime();
                    float growthHeight = Inventory.Instance.inventory[j].getGrowthLength();

                    if (timer <= growthTime)
                    {
                        float progress = timer / growthTime;

                        // Move the crop's root transform since it has no child
                        crop.transform.localPosition = new Vector3(
                            crop.transform.localPosition.x,
                            progress * growthHeight,
                            crop.transform.localPosition.z
                        );
                    }
                    else
                    {
                        crop.transform.localPosition = new Vector3(
                            crop.transform.localPosition.x,
                            growthHeight,
                            crop.transform.localPosition.z
                        );
                    }


                }
            }
        }
    }

*/

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (plotParent != null)
        {
            foreach (Transform child in plotParent) //Stores all the Plots locations into a list.
            {
                plotList.Add(child);
                //Debug.Log(child.name + " " + child.position); //Center of the Cylinders Positsion, I think the center will do for now.
            }
        }


        //Adding Buttion Functionality & into a list for later use
        if (plotButtonParent != null)
        {
            foreach (Transform child in plotButtonParent) //Stores all the buttons within the list.
            {
                Button plot_btn = child.GetComponent<Button>();

                if (plot_btn != null) //Extra precaution in-case something is actually not button.
                {
                    plotButtonList.Add(plot_btn); //Adds a Button to plotButtonList 
                    plot_btn.onClick.AddListener(() => OnPlotButtonClicked(plot_btn)); //Adds a Universal Listener to all the Plot_Buttons
                }
            }
        }


        //Adding Button Functionality & into a list for later use.
        if (cropButtonParent != null)
        {
            foreach (Transform child in cropButtonParent) //Stores all the buttons within the list.
            {
                Button crop_btn = child.GetComponent<Button>();

                if (crop_btn != null) //Extra precaution in-case something is actually not button.
                {
                    cropButtonList.Add(crop_btn); //Adds a Button to plotButtonList 
                    crop_btn.onClick.AddListener(() => OnCropButtonClicked(crop_btn)); //Adds a Universal Listener to all the Plot_Buttons
                }
            }
            cropSelectionIndex = -1;
        }


        //Adding Button Functionality & into a list for later use.
        if (fillFieldButtonParent != null)
        {
            foreach (Transform child in fillFieldButtonParent) //Stores all the buttons within the list.
            {
                Button fillField_btn = child.GetComponent<Button>();

                if (fillField_btn != null) //Extra precaution in-case something is actually not button.
                {
                    fillFieldButtonList.Add(fillField_btn); //Adds a Button to plotButtonList 
                    fillField_btn.onClick.AddListener(() => OnFillFieldButtonClicked(fillField_btn)); //Adds a Universal Listener to all the Plot_Buttons
                }
            }

        }

    }

    // Update is called once per frame
    /*
    void Update()
    {


    }*/

    void OnPlotButtonClicked(Button b)
    {
        Index = plotButtonList.IndexOf(b);  //Index is temporary

        //Test Code
        /*
        Debug.Log("Plot Button: " + b.name + " was clicked");
        Debug.Log("Plot to Plant in: " + plotList[Index].name);
        Debug.Log("Plot to Plant in: " + plotList[Index].position);
        Debug.Log("Crop Selection Index: " + cropSelectionIndex);
        */


        //If no crop is selected, cropSelectionIndex is set to -1 after all the Crop buttons have their Listeners.

        //Test Lines
        //Debug.Log("Inventory Amount: "+ Inventory.Instance.inventory[cropSelectionIndex].getInventoryAmount());
        //Debug.Log("Crop Selection Index: " + cropSelectionIndex);

        if (cropSelectionIndex != -1 && Inventory.Instance.inventory[cropSelectionIndex].getInventoryAmount() >0)
        {
            Debug.Log("Crop Placed..."); //Test Line

            int currentCropAmount = Inventory.Instance.inventory[cropSelectionIndex].getInventoryAmount();
            Inventory.Instance.inventory[cropSelectionIndex].setInventoryAmount(currentCropAmount-1);

            Debug.Log("Corn is at: " + Inventory.Instance.inventory[0].getInventoryAmount()); //Test Line

            GameObject cropObject = Instantiate(
                Inventory.Instance.inventory[cropSelectionIndex].getGameObject(),
                plotList[Index].position,
                Quaternion.identity,
                plotList[Index]   // parent to the plot
            );
            Debug.Log("I'm here");

            //Adds the Crop to the GrowthSystem, to start "Growing"
            float growthTime  = Inventory.Instance.inventory[cropSelectionIndex].getGrowthTime(); 
            float growthLength = Inventory.Instance.inventory[cropSelectionIndex].getGrowthLength(); 
            
            GrowthSystem.Instance.AddPlantedCrop(cropObject, growthTime, growthLength);
            
            //Test lines
            Debug.Log("Growth Time: " + growthTime);
            Debug.Log("Growth Length: " +  growthLength);

            Debug.Log("I'm also here");
            //Adds the Crop Objects to an Array, will remove this array set-up soon. Only used for testing
            cropsPlantedArray[cropsPlantedIterator] = cropObject;
            cropsPlantedIterator++;

            inventoryMenu.RefreshUI();
        }
        else
        {
            Debug.Log("No Crops Selected...");
        }


    }



    void OnCropButtonClicked(Button b)
    {
        Debug.Log("Crop Button: " + b.name + " was clicked");

        //Should update Index, no matter what Index is currently.
        cropSelectionIndex = cropButtonList.IndexOf(b);  //Gets index of the crop select, really don't need it again later on which is perfect for OnPlotButtonClicked(Button b)


        //Testing Code
        /*
        Debug.Log("Index of Button: " + cropSelectionIndex);
        Debug.Log("Inventory Index: " + Inventory.Instance.inventory[cropSelectionIndex].getInventoryAmount());
        Debug.Log(Inventory.Instance.inventory[cropSelectionIndex].getItemName() + " Selected...");
        */


    }


    void OnFillFieldButtonClicked(Button b)
    {
        Index = fillFieldButtonList.IndexOf(b); //The Index is also temp.
        int currentCropAmount = Inventory.Instance.inventory[cropSelectionIndex].getInventoryAmount();

        //Testing Code
        /*
        Debug.Log("OnFillButton Column: " + b.name);
        Debug.Log("cropSelectionIndex: " + cropSelectionIndex);
        */

        if (cropSelectionIndex != -1 && Inventory.Instance.inventory[cropSelectionIndex].getInventoryAmount() > 0)
        {
            //Test Code
            Debug.Log("Crop Placed...");


            if (Index != 5)
            {
                PlotStart = Index * 5;
                PlotEnd = PlotStart + 4;
            }
            else
            {
                PlotStart = 0;
                PlotEnd = 24;
            }

            //Plants all the crops within a column or the entire field
            for (int i = PlotStart; i <= PlotEnd; i++)
            {
                Debug.Log("Inventory Amount: "+ Inventory.Instance.inventory[cropSelectionIndex].getInventoryAmount()); //Test Line
                Debug.Log("Crop Selection Index: " + cropSelectionIndex); //Test Line

                if (currentCropAmount !=0)
                {
                    //Updated Player Inventory
                    currentCropAmount -= 1;
                    Inventory.Instance.inventory[cropSelectionIndex].setInventoryAmount(currentCropAmount); //Updates Inventory upon usage
                    
                    //Instantiates a Crop
                    GameObject cropObject = Instantiate(
                        Inventory.Instance.inventory[cropSelectionIndex].getGameObject(),
                        plotList[i].position,
                        Quaternion.identity,
                        plotList[i]   // parent each crop to its own plot
                    );

                    //Adds the Crop to the GrowthSystem, to start "Growing"
                    float growthTime  = Inventory.Instance.inventory[cropSelectionIndex].getGrowthTime(); 
                    float growthLength = Inventory.Instance.inventory[cropSelectionIndex].getGrowthLength(); 
                    
                    GrowthSystem.Instance.AddPlantedCrop(cropObject, growthTime, growthLength);


                    //Adds the Crop Objects to an Array, will remove this array set-up soon. Only used for testing
                    cropsPlantedArray[cropsPlantedIterator] = cropObject;
                    cropsPlantedIterator++;

                }
                else
                {
                    Debug.Log("You ran out of crops to plant...");
                    break;
                }

            }
            inventoryMenu.RefreshUI();
            Debug.Log("All Crops have been planted");


        }
        else
        {
            //Test Code
            Debug.Log("No Crops Selected...");
        }

        
    }

}
