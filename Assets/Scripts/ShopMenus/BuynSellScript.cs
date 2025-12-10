using UnityEngine;
using TMPro;

public class BuynSellScript : MonoBehaviour
{
    //Money//
    public TextMeshProUGUI moneyText;
    private int money;
    public TextMeshProUGUI deptText;
    private int dept;
    private int quota = 0;
    private int[] quotaAmount = {100, 150, 200, 250, 300};

    //Crops//
    //TextMesh
    public TextMeshProUGUI carrotTXT;
    public TextMeshProUGUI cornTXT;
    public TextMeshProUGUI eggplantTXT;
    //public TextMeshProUGUI sheepTXT;

    //Animal//
    public GameObject sheepPrefab;
    public GameObject cowPrefab;

    //Variables
    private int carrot;
    private int corn;
    private int eggplant;
    private int sheep;
    private int cow;


    //private int tomato = Inventory.Instance.inventory[3].getInventoryAmount();
    //private int turnip = Inventory.Instance.inventory[4].getInventoryAmount();


    void Start()
    {   
        //Giving Variables their values
        money = Inventory.Instance.inventory[5].getInventoryAmount();
        dept = Inventory.Instance.inventory[6].getInventoryAmount();

        carrot = Inventory.Instance.inventory[0].getInventoryAmount();
        corn = Inventory.Instance.inventory[1].getInventoryAmount();
        eggplant = Inventory.Instance.inventory[2].getInventoryAmount();

        //Setting Text to TextMesh Objects
        moneyText.text = money.ToString();
        deptText.text = dept.ToString();

        carrotTXT.text = carrot.ToString();
        cornTXT.text = corn.ToString();
        eggplantTXT.text = eggplant.ToString();

        Debug.Log("Carrot: " + carrot);
        Debug.Log("Money: " + money);
    }

    void Update()
    {
        deptText.text = quotaAmount[quota].ToString();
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
            carrotTXT.text = carrot.ToString();

            print("Money Amount: " + Inventory.Instance.inventory[5].getInventoryAmount()); //Test Code
        }
        else
        {
            print("Not Enough Money");
            //print("Money: " + money);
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
            cornTXT.text = corn.ToString();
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
            eggplantTXT.text = eggplant.ToString();
        }
        else
        {
            print("Not Enough Money");
        }
    }

    public void BuySheep()
    {
        if (money >= 20)
        {
            //Updates Money
            money -= 20; //Adjust via Subtracting $12
            Inventory.Instance.inventory[5].setInventoryAmount(money); //Updating the Inventory with the new amount
            moneyText.text = money.ToString(); //Set the text for UI
            
            //Updates Sheep Amount
            sheep += 1;
            //Inventory.Instance.inventory[3].setInventoryAmount(sheep);
            //sheepTXT.text = sheep.ToString();
            Instantiate(sheepPrefab, transform.position, Quaternion.identity);
        }
        else
        {
            print("Not Enough Money");
            //print("Money: " + money);
        }
    }

    public void BuyCow()
    {
        if (money >= 30)
        {
            //Updates Money
            money -= 30; //Adjust via Subtracting $12
            Inventory.Instance.inventory[5].setInventoryAmount(money); //Updating the Inventory with the new amount
            moneyText.text = money.ToString(); //Set the text for UI
            
            //Updates Cow Amount
            cow += 1;
            //Inventory.Instance.inventory[3].setInventoryAmount(cow);
            //sheepTxt.text = cow.ToString();
            Instantiate(cowPrefab, transform.position, Quaternion.identity);
        }
        else
        {
            print("Not Enough Money");
            //print("Money: " + money);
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
            carrotTXT.text = carrot.ToString();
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
            cornTXT.text = corn.ToString();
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
            eggplantTXT.text = eggplant.ToString();
        }
        else
        {
            print("Not Enough Money");
        }
    } 

    public void payQuota()
    {
        if (quota >= quotaAmount.Length)
        {
            deptText.text = "Dept has been paid";
            return;
        }

        int currentQuota = quotaAmount[quota];

        if (money >= currentQuota)
        {
            //Pay quota
            money -= currentQuota;
            dept += currentQuota;
            Inventory.Instance.inventory[5].setInventoryAmount(money); //Updating the Inventory with the new amount
            moneyText.text = money.ToString(); //Set the text for UI
            Inventory.Instance.inventory[6].setInventoryAmount(dept); //Updating the Inventory with the new amount
            deptText.text = dept.ToString(); //Set the text for UI

            //Next quota
            quota++;
        }
        else
        {
            print("Not Enough money to pay quota");
        }
    }
}