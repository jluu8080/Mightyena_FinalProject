using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InventoryMenu : MonoBehaviour
{
    //Importing Inventory Script
    //public Inventory INV;

    //Inventory Menu Canvas
    public GameObject inventoryMenu;

    //Money_Text
    public TextMeshProUGUI moneyText;

    //Carrot's Amount Text
    public TextMeshProUGUI carrotAmountText;

    //Corn Amount Text
    public TextMeshProUGUI cornAmountText;

    //Eggplant Amount Text
    public TextMeshProUGUI eggplantAmountText;

    //Tomato Amount Text
    public TextMeshProUGUI tomatoAmountText;

    //Turnip Amount Text
    public TextMeshProUGUI turnipAmountText;

    // Update is called once per frame
    void Update()
    {
        //Key Bind to Inventory Menu: I.Key on Keyboard.
        if (Input.GetKeyDown(KeyCode.I))
        {
            bool isActive = inventoryMenu.activeSelf;
            RefreshUI();
            inventoryMenu.SetActive(!isActive);

        }
    }

   
    public void RefreshUI()
    {
        Debug.Log("I ran");
        Debug.Log(Inventory.Instance.inventory[0].getInventoryAmount().ToString());

        //Grabs Current Amount of Money
        moneyText.text = "$" + (Inventory.Instance.inventory[5].getInventoryAmount()).ToString();

        //Grabs Current Amount for Carrots
        carrotAmountText.text = (Inventory.Instance.inventory[0].getInventoryAmount()).ToString();

        //Grabs Current Amount for Corn
        cornAmountText.text = (Inventory.Instance.inventory[1].getInventoryAmount()).ToString();

        //Grabs Current Amount for Eggplants
        eggplantAmountText.text = (Inventory.Instance.inventory[2].getInventoryAmount()).ToString();

        //Grabs Current Amount for Tomato
        tomatoAmountText.text = (Inventory.Instance.inventory[3].getInventoryAmount()).ToString();

        //Grabs Current Amount for Turnips
        turnipAmountText.text = (Inventory.Instance.inventory[4].getInventoryAmount()).ToString();


    }
}
