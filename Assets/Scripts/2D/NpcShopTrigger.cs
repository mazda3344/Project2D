using UnityEngine;
using UnityEngine.UI;

public class NPCShopTrigger : MonoBehaviour
{
    [Header("Элементы интерфейса (UI)")]
    public GameObject promptObject;
    public Text promptText;
    public GameObject shopPanel;

    [Header("Настройки")]
    public string message = "Нажмите E чтобы открыть магазин";
    public KeyCode interactKey = KeyCode.E;

    private bool isPlayerNear = false;
    private bool isShopOpen = false;

    void Start()
    {
        if (promptObject != null) promptObject.SetActive(false);
        if (shopPanel != null) shopPanel.SetActive(false);
        if (promptText != null) promptText.text = message;
    }

    void Update()
    {
        if (isPlayerNear && Input.GetKeyDown(interactKey))
        {
            ToggleShop();
        }

        if (isShopOpen && Input.GetKeyDown(KeyCode.Escape))
        {
            CloseShop();
        }
    }

    public void ToggleShop()
    {
        if (isShopOpen)
            CloseShop();
        else
            OpenShop();
    }

    public void OpenShop()
    {
        isShopOpen = true;
        if (shopPanel != null) shopPanel.SetActive(true);
        if (promptObject != null) promptObject.SetActive(false);
    }

    public void CloseShop()
    {
        isShopOpen = false;
        if (shopPanel != null) shopPanel.SetActive(false);

        if (isPlayerNear && promptObject != null)
        {
            promptObject.SetActive(true);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNear = true;
            if (!isShopOpen && promptObject != null)
            {
                promptObject.SetActive(true);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNear = false;
            if (promptObject != null) promptObject.SetActive(false);

            if (isShopOpen)
            {
                CloseShop();
            }
        }
    }
}
