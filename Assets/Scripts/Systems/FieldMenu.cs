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
    //public Field_Manager plotManager;


    void Update()
    {
        if(Input.GetKeyDown(KeyCode.M))
        {
            plantingMenu.SetActive(!plantingMenu.activeSelf);
        }
    }

}
