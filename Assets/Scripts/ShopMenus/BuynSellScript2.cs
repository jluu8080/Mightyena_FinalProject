using UnityEngine;
using TMPro;

public class BuynSellScript2 : MonoBehaviour
{
    //Money//
    public TextMeshProUGUI moneyText;
    private int money;

    //Crops//
    //TextMesh, Grabbed from CropAmounts, must be dragged in.
    public TextMeshProUGUI carrotAmountTXT;
    public TextMeshProUGUI cornAmountTXT;
    public TextMeshProUGUI eggplantAmountTXT;

    //Variables
    private int carrot;
    private int corn;
    private int eggplant;
    
    //private int tomato = Inventory.Instance.inventory[3].getInventoryAmount();
    //private int turnip = Inventory.Instance.inventory[4].getInventoryAmount();


    void Start()
    {   
        //Giving Variables their values
        money = Inventory.Instance.inventory[5].getInventoryAmount();

        carrot = Inventory.Instance.inventory[0].getInventoryAmount();
        corn = Inventory.Instance.inventory[1].getInventoryAmount();
        eggplant = Inventory.Instance.inventory[2].getInventoryAmount();

        //Setting Text to TextMesh Objects
        moneyText.text = money.ToString();
        
        carrotAmountTXT.text = carrot.ToString();
        cornAmountTXT.text = corn.ToString();
        eggplantAmountTXT.text = eggplant.ToString();

        Debug.Log("Carrot: " + carrot);
        Debug.Log("Money: " + money);
    }

    public void BuyCarrot()
    {
        if (money >= 12)
        {
            //Updates Money
            money -= 12; //Adjust via Subtracting $12
            Inventory.Instance.inventory[5].setInventoryAmount(money); //Updating the Inventory with the new amount
            moneyText.text = money.ToString(); //Set the text for UI
            
            //Updates Carrots Amount
            carrot += 1;
            Inventory.Instance.inventory[0].setInventoryAmount(carrot);
            carrotAmountTXT.text = carrot.ToString();

            Debug.Log("Money Amount: " + Inventory.Instance.inventory[5].getInventoryAmount()); //Test Code
        }
        else
        {
            print("Not Enough Money");
            //Debug.Log("Money: " + money);
        }
    }

    public void BuyCorn()
    {
        if (money >= 14)
        {
            //Updates Money
            money -= 14; //Adjust via Subtracting $12
            Inventory.Instance.inventory[5].setInventoryAmount(money); //Updating the Inventory with the new amount
            moneyText.text = money.ToString(); //Set the text for UI
            
            //Updates Carrots Amount
            corn += 1;
            Inventory.Instance.inventory[1].setInventoryAmount(corn);
            cornAmountTXT.text = corn.ToString();
        }
        else
        {
            print("No Enough Money");
        }
    }

    public void BuyEggplant()
    {
        if (money >= 16)
        {
            //Updates Money
            money -= 16; //Adjust via Subtracting $12
            Inventory.Instance.inventory[5].setInventoryAmount(money); //Updating the Inventory with the new amount
            moneyText.text = money.ToString(); //Set the text for UI
            
            //Updates Carrots Amount
            eggplant += 1;
            Inventory.Instance.inventory[2].setInventoryAmount(eggplant);
            eggplantAmountTXT.text = eggplant.ToString();
        }
        else
        {
            print("Not Enough Money");
        }
    }

    public void SellCarrot()
    {
        if (carrot > 0)
        {
            //Updates Money
            money += 12; //Adjust via Adding $12
            Inventory.Instance.inventory[5].setInventoryAmount(money); //Updating the Inventory with the new amount
            moneyText.text = money.ToString(); //Set the text for UI
            
            //Updates Carrots Amount
            carrot -= 1;
            Inventory.Instance.inventory[0].setInventoryAmount(carrot);
            carrotAmountTXT.text = carrot.ToString();
        }
        else
        {
            print("Not Enough Money");
        }
    }

    public void SellCorn()
    {
        if (corn > 0)
        {
            //Updates Money
            money += 14; //Adjust via Subtracting $12
            Inventory.Instance.inventory[5].setInventoryAmount(money); //Updating the Inventory with the new amount
            moneyText.text = money.ToString(); //Set the text for UI
            
            //Updates Carrots Amount
            corn -= 1;
            Inventory.Instance.inventory[1].setInventoryAmount(corn);
            cornAmountTXT.text = corn.ToString();
        }
        else
        {
            print("Not Enough Money");
        }
    }

    public void SellEggplant()
    {
        if (eggplant > 0)
        {
            //Updates Money
            money += 16; //Adjust via Subtracting $12
            Inventory.Instance.inventory[5].setInventoryAmount(money); //Updating the Inventory with the new amount
            moneyText.text = money.ToString(); //Set the text for UI
            
            //Updates Carrots Amount
            eggplant -= 1;
            Inventory.Instance.inventory[2].setInventoryAmount(eggplant);
            eggplantAmountTXT.text = eggplant.ToString();
        }
        else
        {
            print("Not Enough Money");
        }
    } 
}
