using UnityEngine;
using TMPro;

public class BuynSellScript : MonoBehaviour
{
    public TextMeshProUGUI moneyText;
    public TextMeshProUGUI carrotAmount;
    public TextMeshProUGUI potatoAmount;
    public TextMeshProUGUI wheatAmount;
    public int money;
    private int carrot;
    private int potato;
    private int wheat;
    void Start()
    {
        money = 250;
        moneyText.text = money.ToString();
        carrotAmount.text = carrot.ToString();
        potatoAmount.text = potato.ToString();
        wheatAmount.text = wheat.ToString();
    }

    void Update()
    {
        debtText.text = quotaAmount[quota].ToString();
    }

    public void BuyCarrot()
    {
        if (money >= 12)
        {
            money -= 12;
            moneyText.text = money.ToString();

            carrot += 1;
            carrotAmount.text = carrot.ToString();
        }
        else
        {
            print("Not Enough Money");
        }
    }

    public void BuyPotato()
    {
        if (money >= 14)
        {
            money -= 14;
            moneyText.text = money.ToString();
            
            potato += 1;
            potatoAmount.text = potato.ToString();
        }
        else
        {
            print("Not Enough Money");
        }
    }

    public void BuyWheat()
    {
        if (money >= 16)
        {
            money -= 16;
            moneyText.text = money.ToString();

            wheat += 1;
            wheatAmount.text = wheat.ToString();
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
            money += 12;
            moneyText.text = money.ToString();

            carrot -= 1;
            carrotAmount.text = carrot.ToString();
        }
        else
        {
            print("Not Enough Money");
        }
    }

    public void SellPotato()
    {
        if (potato > 0)
        {
            money += 14;
            moneyText.text = money.ToString();
            
            potato -= 1;
            potatoAmount.text = potato.ToString();
        }
        else
        {
            print("Not Enough Money");
        }
    }

    public void SellWheat()
    {
        if (wheat > 0)
        {
            money += 16;
            moneyText.text = money.ToString();

            wheat -= 1;
            wheatAmount.text = wheat.ToString();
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
            debtText.text = "Debt has been paid";
            return;
        }

        int currentQuota = quotaAmount[quota];

        if (money >= currentQuota)
        {
            //Pay quota
            money -= currentQuota;
            debt += currentQuota;
            Inventory.Instance.inventory[5].setInventoryAmount(money); //Updating the Inventory with the new amount
            moneyText.text = money.ToString(); //Set the text for UI
            Inventory.Instance.inventory[6].setInventoryAmount(debt); //Updating the Inventory with the new amount
            debtText.text = debt.ToString(); //Set the text for UI

            //Next quota
            quota++;
        }
        else
        {
            print("Not Enough money to pay quota");
        }
    }
}