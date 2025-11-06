using UnityEngine;
using TMPro;

public class BuynSellScript : MonoBehaviour
{
    public TextMeshProUGUI moneyText;
    public TextMeshProUGUI carrotAmount;
    public TextMeshProUGUI potatoAmount;
    public TextMeshProUGUI wheatAmount;
    public GameObject animalPrefab;
    private int money;
    private int carrot;
    private int potato;
    private int wheat;
    private int animal;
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
            print("Not Enough Money for Carrot");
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
            print("Not Enough Money for Potato");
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
            print("Not Enough Money for Wheat");
        }
    }

    public void BuyAnimal()
    {
        if (money >= 12)
        {
            money -= 12;
            moneyText.text = money.ToString();

            animal += 1;
            //Animal count text not added yet
            //animalAmount.text = animal.ToString();
            Instantiate(animalPrefab, transform.position, Quaternion.identity);
        }
        else
        {
            print("Not Enough Money for Animal");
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
            print("No carrot to sell");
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
            print("No potato to sell");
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
            print("No wheat to sell");
        }
    } 
}
