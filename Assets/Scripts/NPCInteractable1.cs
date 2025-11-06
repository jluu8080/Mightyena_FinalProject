using UnityEngine;
public class NPCInteractable : MonoBehaviour
{
    [SerializeField] private string interactText;
    [SerializeField] private GameObject menuGameObject;
    [SerializeField] private GameObject shopGameObject;
    [SerializeField] private GameObject sellGameObject;
    [SerializeField] private GameObject counter;
    private bool isOpen = false;

    public void Interact()
    {
        if (isOpen)
            CloseShop();
        else
            OpenShop();
    }

    public void OpenShop()
    {
        menuGameObject.SetActive(true);
        isOpen = true;
        if (menuGameObject == shopGameObject || menuGameObject == sellGameObject)
        {
            counter.SetActive(true);
        }
    }
    
    public void CloseShop()
    {
        menuGameObject.SetActive(false);
        isOpen = false;
        if (menuGameObject == shopGameObject || menuGameObject == sellGameObject)
        {
            counter.SetActive(false);
        }

    }

    public string GetInteractText()
    {
        return interactText;
    }
    
    
}
