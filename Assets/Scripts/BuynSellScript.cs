using UnityEngine;
using TMPro;

public class BuynSellScript : MonoBehaviour
{
    
    public TextMeshProUGUI moneyText;
    public TextMeshProUGUI carrotAmount;
    public TextMeshProUGUI potatoAmount;
    public TextMeshProUGUI wheatAmount;

    private int money;
    private int carrot = 0;
    private int potato = 0;
    private int wheat = 0;


    void Start()
    {
        money = Inventory.Instance.inventory[5].getInventoryAmount();
        //money = 100;
        moneyText.text = money.ToString();
        carrotAmount.text = carrot.ToString();
        potatoAmount.text = potato.ToString();
        wheatAmount.text = wheat.ToString();
    }

    public void BuyCarrot()
    {
        if (money >= 12)
        {
            money -= 12; //Adjust via Subtracting $12
            Inventory.Instance.inventory[5].setInventoryAmount(money); //Updating the Inventory with the new amount
            moneyText.text = money.ToString(); //Set the text for UI

            
            carrot += 1;
            carrotAmount.text = carrot.ToString();

            Debug.Log("Money Amount: " + Inventory.Instance.inventory[5].getInventoryAmount());
        }
        else
        {
            print("Not Enough Money");
            Debug.Log(money);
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
}
