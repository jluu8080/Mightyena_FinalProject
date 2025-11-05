using UnityEngine;
public class NPCInteractable : MonoBehaviour
{
    [SerializeField] private string interactText;
    [SerializeField] private GameObject menuGameObject;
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
    }
    
    public void CloseShop()
    {
        menuGameObject.SetActive(false);
        isOpen = false;
    }

    public string GetInteractText()
    {
        return interactText;
    }
    
    
}
