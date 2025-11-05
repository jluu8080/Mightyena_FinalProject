using UnityEngine;
using TMPro;

public class BuynSellScript : MonoBehaviour
{
    public TextMeshProUGUI moneyText;
    public TextMeshProUGUI carrotAmount;
    public TextMeshProUGUI potatoAmount;
    public TextMeshProUGUI wheatAmount;
    private int money;
    private int carrot;
    private int potato;
    private int wheat;
    void Start()
    {
        money = 100;
        moneyText.text = money.ToString();
        carrotAmount.text = carrot.ToString();
        potatoAmount.text = potato.ToString();
        wheatAmount.text = wheat.ToString();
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
