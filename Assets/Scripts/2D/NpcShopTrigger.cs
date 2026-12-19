using UnityEngine;

public class NpcShopTrigger : MonoBehaviour
{
    [Header("Элементы интерфейса")]
    [Tooltip("Текст или панель с надписью 'Нажмите E, чтобы открыть магазин'")]
    public GameObject promptUI; 
    
    [Tooltip("Панель самого меню магазина")]
    public GameObject shopMenuUI; 

    private bool isPlayerNear = false;
    private bool isShopOpen = false;

    void Start()
    {
        if (promptUI != null) promptUI.SetActive(false);
        if (shopMenuUI != null) shopMenuUI.SetActive(false);
    }

    void Update()
    {
        if (isPlayerNear && Input.GetKeyDown(KeyCode.E))
        {
            ToggleShop();
        }
    }

    public void ToggleShop()
    {
        isShopOpen = !isShopOpen;

        if (shopMenuUI != null)
        {
            shopMenuUI.SetActive(isShopOpen);
        }
        if (promptUI != null)
        {
            promptUI.SetActive(!isShopOpen && isPlayerNear);
        }
        Time.timeScale = isShopOpen ? 0f : 1f;
    }
    public void CloseShop()
    {
        isShopOpen = false;
        if (shopMenuUI != null) shopMenuUI.SetActive(false);
        if (promptUI != null && isPlayerNear) promptUI.SetActive(true);
        Time.timeScale = 1f;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerNear = true;
            if (promptUI != null && !isShopOpen)
            {
                promptUI.SetActive(true);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerNear = false;
            
            if (promptUI != null)
            {
                promptUI.SetActive(false);
            }
            if (isShopOpen)
            {
                CloseShop();
            }
        }
    }
}
