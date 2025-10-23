using UnityEngine;
using UnityEngine.SceneManagement;

public class ShopScript : MonoBehaviour
{
    public GameObject shopMenuUI;
    public GameObject sellMenuUI;
    public GameObject toolsMenuUI;
    public GameObject animalsMenuUI;
    public GameObject cropsAmountUI;
    private bool shopOpen = false;
    private bool sellOpen = false;
    private bool toolsOpen = false;
    private bool penOpen = false;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            if (shopOpen)
                CloseShop();
            else
                OpenShop();
        }

        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            if (sellOpen)
                CloseSell();
            else
                OpenSell();
        }

        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            if (toolsOpen)
                CloseTools();
            else
                OpenTools();
        }

        if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            if (penOpen)
                ClosePen();
            else
                OpenPen();
        }
    }

    public void CloseShop()
    {
        shopMenuUI.SetActive(false);
        cropsAmountUI.SetActive(false);
        Time.timeScale = 1f;
        shopOpen = false;
    }

    public void OpenShop()
    {
        shopMenuUI.SetActive(true);
        cropsAmountUI.SetActive(true);
        Time.timeScale = 0f;
        shopOpen = true;
    }

    public void CloseSell()
    {
        sellMenuUI.SetActive(false);
        cropsAmountUI.SetActive(false);
        Time.timeScale = 1f;
        sellOpen = false;
    }

    public void OpenSell()
    {
        sellMenuUI.SetActive(true);
        cropsAmountUI.SetActive(true);
        Time.timeScale = 0f;
        sellOpen = true;
    }

    public void CloseTools()
    {
        toolsMenuUI.SetActive(false);
        Time.timeScale = 1f;
        toolsOpen = false;
    }

    public void OpenTools()
    {
        toolsMenuUI.SetActive(true);
        Time.timeScale = 0f;
        toolsOpen = true;
    }

    public void ClosePen()
    {
        animalsMenuUI.SetActive(false);
        Time.timeScale = 1f;
        penOpen = false;
    }

    public void OpenPen()
    {
        animalsMenuUI.SetActive(true);
        Time.timeScale = 0f;
        penOpen = true;
    }
}
