using UnityEngine;
using UnityEngine.UI;

public class PlantingMenu : MonoBehaviour
{

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    /*
    void Start()
    {
        
    }*/

    // Update is called once per frame
    public GameObject plantingMenu;
    public Plot_Manager plotManager;


    void Update()
    {
        //Key Bind to Plant Menu: P.Key on Keyboard.
        if (Input.GetKeyDown(KeyCode.M))
        {
            bool isActive = plantingMenu.activeSelf;
            plantingMenu.SetActive(!isActive);

            if (isActive == true)
            {
                plotManager.StartGrowthCycle();
                Debug.Log("Menu closed — crops start growing!");
            }

        }
    }
}
