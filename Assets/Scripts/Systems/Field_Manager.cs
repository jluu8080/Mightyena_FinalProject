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
    public int Index; //Might need to make more index variables, gets confusing sometimes, Changes all the time in the beginning of functions/methods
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

    public List<Outline> cropButtonOutlineList = new List<Outline>(); 

    public Transform fillFieldButtonParent;
    public List<Button> fillFieldButtonList = new List<Button>();

    public Button harvestBtn;

    //Num of Crops Currently Planted Array
    public GameObject[] cropsPlantedArray = new GameObject[25];
    private string[] cropsTags  = { "carrotTag", "cornTag", "eggplantTag", "tomatoTag", "turnipTag" }; 

    public int cropsPlantedIterator = 0;
    public float timer = 0;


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
                Outline crop_btn_outline = child.GetComponent<Outline>();

                //Adds all buttons to a list & makes the button's text show how much of each crop the user has.
                if (crop_btn != null) //Extra precaution in-case something is actually not button.
                {
                    cropButtonOutlineList.Add(crop_btn_outline); //Adds Button Outline to a list
                    cropButtonList.Add(crop_btn); //Adds a Button to plotButtonList 

                    TMP_Text btnText = crop_btn.GetComponentInChildren<TMP_Text>(); //Gets Text Component of a Button
                    Index = cropButtonList.IndexOf(crop_btn); //Grabs Index of the button

                    //Makes Button Text show Inventory Amount of each crop ths Player has
                    btnText.text = Inventory.Instance.inventory[Index].getItemName() + ": " + Inventory.Instance.inventory[Index].getInventoryAmount();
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

        //Adding Button Functionality for Harvest Button
        if (harvestBtn != null)
        {
            harvestBtn.onClick.AddListener(() => OnHarvestButtonClicked(harvestBtn));

        }

    }

    void RefreshCropButtons()
    {
        for (int i = 0; i<5; i++)
        {
            TMP_Text btnText = cropButtonList[i].GetComponentInChildren<TMP_Text>(); //Gets Text Component of a Button
            //Makes Button Text show Inventory Amount of each crop ths Player has
            btnText.text = Inventory.Instance.inventory[i].getItemName() + ": " + Inventory.Instance.inventory[i].getInventoryAmount();
        }
    }

    void OnHarvestButtonClicked(Button b)
    {
        int index = 1;

    }

    void OnPlotButtonClicked(Button b)
    {
        int PlotIndex = plotButtonList.IndexOf(b);  //Index is temporary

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

            Debug.Log(Inventory.Instance.inventory[cropSelectionIndex].getItemName() + " is at " + Inventory.Instance.inventory[cropSelectionIndex].getInventoryAmount()); //Test Line


            //Add the crop(Game Object) to the Plot Ho
            GameObject cropObject = Instantiate(
                Inventory.Instance.inventory[cropSelectionIndex].getGameObject(),
                plotList[PlotIndex].position,
                Quaternion.identity,
                plotList[PlotIndex]   // parent to the plot
            );
            

            //Adds the Crop to the GrowthSystem, to start "Growing"
            float growthTime  = Inventory.Instance.inventory[cropSelectionIndex].getGrowthTime(); //Gets how much time it takes for the crop to grow
            float growthLength = Inventory.Instance.inventory[cropSelectionIndex].getGrowthLength(); //Gets the rate of: move this many units per second
            
            GrowthSystem.Instance.AddPlantedCrop(cropObject, growthTime, growthLength); //Adds the Crop's Prefab, growthTime, & growthLength to the GrowthSystem.
            
            
            //Test lines
            //Debug.Log("Growth Time: " + growthTime);
            //Debug.Log("Growth Length: " +  growthLength);

            //Debug.Log("I'm also here");
            //Adds the Crop Objects to an Array, will remove this array set-up soon. Only used for testing
            cropsPlantedArray[cropsPlantedIterator] = cropObject;
            cropsPlantedIterator++;

            RefreshCropButtons();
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
        
        //Runs through all the cropButton to set all their outlines false, to ensure multiple buttons are outlined.
        foreach (var outline in cropButtonOutlineList)
        {
            outline.enabled = false;
        }
        
        cropButtonOutlineList[cropSelectionIndex].enabled = true;


        //Testing Code
        /*
        Debug.Log("Index of Button: " + cropSelectionIndex);
        Debug.Log("Inventory Index: " + Inventory.Instance.inventory[cropSelectionIndex].getInventoryAmount());
        Debug.Log(Inventory.Instance.inventory[cropSelectionIndex].getItemName() + " Selected...");
        */


    }


    void OnFillFieldButtonClicked(Button b)
    {
        Index = fillFieldButtonList.IndexOf(b); //The Index is also temp, grabs the index of the button in the list. Helps the method know where to START planting.
        int currentCropAmount = Inventory.Instance.inventory[cropSelectionIndex].getInventoryAmount();
        //Testing Code
        /*
        Debug.Log("OnFillButton Column: " + b.name);
        Debug.Log("cropSelectionIndex: " + cropSelectionIndex);
        */
        Debug.Log("Index is " + Index);
        //If a crop has been selected and the player has more than zero of that crop, it can plant/place a crop down.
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
                Debug.Log("I made it here");
                PlotStart = 0;
                PlotEnd = 24;
            }

            //Plants all the crops within a column or the entire field
            for (int i = PlotStart; i <= PlotEnd; i++)
            {
                //Debug.Log("Inventory Amount: "+ Inventory.Instance.inventory[cropSelectionIndex].getInventoryAmount()); //Test Line
                //Debug.Log("Crop Selection Index: " + cropSelectionIndex); //Test Line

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

                    //Adds the Crop(s) to the GrowthSystem, to start "Growing"
                    float growthTime  = Inventory.Instance.inventory[cropSelectionIndex].getGrowthTime(); 
                    float growthLength = Inventory.Instance.inventory[cropSelectionIndex].getGrowthLength(); 
                    
                    GrowthSystem.Instance.AddPlantedCrop(cropObject, growthTime, growthLength);


                    //Adds the Crop Objects to an Array, will remove this array set-up soon. Only used for testing
                    //Test Lines below aren't working as of rn, without them all the code is working like it's supposed to be.
                    //cropsPlantedArray[cropsPlantedIterator] = cropObject;
                    //cropsPlantedIterator++;

                }
                else
                {
                    Debug.Log("You ran out of crops to plant..."); //Test Line
                    break;
                }

            }
            RefreshCropButtons();
            Debug.Log("All Crops have been planted"); //Test Line


        }
        else
        {
            //Test Code
            Debug.Log("No Crops Selected...");
        }
        

        
    }

}
