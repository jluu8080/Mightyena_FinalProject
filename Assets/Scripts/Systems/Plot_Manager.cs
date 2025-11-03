using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic; //For Lists


/*
None of the code below will work without dragging in
the "Crop_Buttons" & "Plot_Buttons" Game Objects onto the SCRIPT! so don't forget!
 */

public class Plot_Manager : MonoBehaviour
{
    public GameObject plantingMenu;

    //General Indexes
    public Inventory inv;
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


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        
        //Must run at all cost!
        if (plotParent != null)
        {
            foreach (Transform child in plotParent) //Stores all the Plots locations into a list.
            {
                plotList.Add(child);
                //Debug.Log(child.name + " " + child.position); //Center of the Cylinders Positsion, I think the center will do for now.
            }
        }


        //Adding Buttion Functionality & into a list for late ruse.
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


        //Adding Button Functionality & into a list for late use.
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


        //Adding Button Functionality & into a list for late use.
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

        //cropSelectionIndex = 0; //Resets to zero, because all the CropButtons use cropSelectionIndex. might not need it afteall?




        //plot0.onClick.AddListener(OnPlot0_Clicked);
        //plot1.onClick.AddListener(OnPlot1_Clicked);
        //plot2.onClick.AddListener(OnPlot2_Clicked);

        //corn.onClick.AddListener(corn_Clicked);
        //carrot.onClick.AddListener(carrot_Clicked);
    }

    // Update is called once per frame
    /*
    void Update()
    {


    }*/

    void OnPlotButtonClicked(Button b)
    {
        Debug.Log("Plot Button: " + b.name + " was clicked");
        Index = plotButtonList.IndexOf(b);  //Index is temporary

        Debug.Log("Plot to Plant in: " + plotList[Index].name);
        Debug.Log("Plot to Plant in: " + plotList[Index].position);


        Debug.Log("Crop Selection Index: " + cropSelectionIndex);

        //If no crop is selected, cropSelectionIndex is set to -1 after all the Crop buttons have their Listeners.
        if (cropSelectionIndex != -1)
        {
            Debug.Log("Crop Placed...");
            Instantiate(inv.inventory[cropSelectionIndex].getGameObject(), plotList[0].position, Quaternion.identity); //Quarternion.identity just means no rotation please.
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
        Debug.Log("Index of Button: " + cropSelectionIndex);
        Debug.Log("Inventory Index: " + inv.inventory[cropSelectionIndex].getInventoryAmount());
        Debug.Log(inv.inventory[cropSelectionIndex].getItemName() + " Selected...");



    }


    void OnFillFieldButtonClicked(Button b)
    {
        Index = fillFieldButtonList.IndexOf(b); //The Index is also temp.

        Debug.Log("OnFillButton Column: " + b.name);
        Debug.Log("cropSelectionIndex: " + cropSelectionIndex);


        if (cropSelectionIndex != -1)
        {
            Debug.Log("Crop Placed...");
            //Quarternion.identity just means no rotation please.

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

            for (int i = PlotStart; i <= PlotEnd; i++)
            {
                Instantiate(inv.inventory[cropSelectionIndex].getGameObject(), plotList[i].position, Quaternion.identity); //Quarternion.identity just means no rotation please.

            }

        }
        else
        {
            Debug.Log("No Crops Selected...");
        }

        
    }

}
