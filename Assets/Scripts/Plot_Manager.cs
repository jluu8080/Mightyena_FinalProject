using UnityEngine;
using UnityEngine.UI;

public class Plot_Array : MonoBehaviour
{

    public GameObject[] plotList;
    public GameObject[] crops;

    public GameObject plantMenu;
    public Button plot0;
    public Button plot1;
    public Button plot2;
    public Button corn;
    public Button carrot;

    private Vector3 plotLocation;
    private Quaternion baseRot = Quaternion.identity;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        plot0.onClick.AddListener(OnPlot0_Clicked);
        plot1.onClick.AddListener(OnPlot1_Clicked);
        plot2.onClick.AddListener(OnPlot2_Clicked);

        corn.onClick.AddListener(corn_Clicked);
        carrot.onClick.AddListener(carrot_Clicked);
    }

    // Update is called once per frame
    void Update()
    {
        //Pulling up the plant menu
        if (Input.GetKeyDown(KeyCode.P))
        {
            bool isActive = plantMenu.activeSelf;
            plantMenu.SetActive(!isActive);
        }
    }

    void OnPlot0_Clicked()
    {
        Debug.Log("Plot 0 selected...");
        plotLocation = plotList[0].transform.position;
    }

    void OnPlot1_Clicked()
    {
        Debug.Log("Plot 1 selected...");
        plotLocation = plotList[1].transform.position;
    }


    void OnPlot2_Clicked()
    {
        Debug.Log("Plot 2 selected...");
        plotLocation = plotList[2].transform.position;
    }

    void corn_Clicked()
    {
        Debug.Log("Planted Corn...");
        plotLocation.y += 1f;
        GameObject cornPlaced = Instantiate(crops[0],plotLocation,baseRot); 
    }

    void carrot_Clicked()
    {
        Debug.Log("Planted Carrot...");
        plotLocation.y += 1f;
        GameObject carrotPlaced = Instantiate(crops[1], plotLocation, baseRot);
    }


}
