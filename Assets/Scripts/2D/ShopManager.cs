using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Game.Scripts.BattleScripts;

public class ShopManager : MonoBehaviour
{
    [Header("Цены товаров")]
    public int potionPrice = 20;
    public int healthUpgradePrice = 40;
    public int damageUpgradePrice = 50;

    [Header("Бонусы за одну покупку (стакаются)")]
    public float healAmount = 50f;
    public float maxHealthBonus = 20f;
    public float damageBonus = 10f;

    [Header("Кнопки магазина")]
    public Button potionButton;
    public Button healthUpgradeButton;
    public Button damageUpgradeButton;

    private int potionBoughtScene = -1;
    private int healthBoughtScene = -1;
    private int damageBoughtScene = -1;

    private Health2 playerHealth;

    private void Awake()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void Start()
    {
        FindPlayer();
        UpdateButtonsState();
    }

    private void OnEnable()
    {
        Time.timeScale = 1f;
        FindPlayer();
        UpdateButtonsState();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        playerHealth = null;
        FindPlayer();
        UpdateButtonsState();
    }

    private void FindPlayer()
    {
        if (playerHealth == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                playerHealth = player.GetComponent<Health2>();
            }
        }
    }

    public void UpdateButtonsState()
    {
        int currentScene = SceneManager.GetActiveScene().buildIndex;

        if (potionButton != null)
            potionButton.interactable = (potionBoughtScene != currentScene);

        if (healthUpgradeButton != null)
            healthUpgradeButton.interactable = (healthBoughtScene != currentScene);

        if (damageUpgradeButton != null)
            damageUpgradeButton.interactable = (damageBoughtScene != currentScene);
    }

    public void BuyPotion()
    {
        FindPlayer();
        int currentScene = SceneManager.GetActiveScene().buildIndex;

        if (CoinManager.instance == null || potionBoughtScene == currentScene) return;

        if (playerHealth != null && playerHealth.CurrentHealth >= playerHealth.MaxHealth)
        {
            Debug.Log("Здоровье уже полное!");
            return;
        }

        if (CoinManager.instance.SpendCoins(potionPrice))
        {
            potionBoughtScene = currentScene;

            if (playerHealth != null)
            {
                playerHealth.Heal(healAmount);
            }
            UpdateButtonsState();
        }
    }

    public void BuyHealthUpgrade()
    {
        FindPlayer();
        int currentScene = SceneManager.GetActiveScene().buildIndex;

        if (CoinManager.instance == null || healthBoughtScene == currentScene) return;

        if (CoinManager.instance.SpendCoins(healthUpgradePrice))
        {
            healthBoughtScene = currentScene;

            CoinManager.instance.bonusMaxHealth += maxHealthBonus;
            CoinManager.instance.SaveProgress();

            if (playerHealth != null)
            {
                playerHealth.IncreaseMaxHealth(maxHealthBonus);
            }
            UpdateButtonsState();
        }
    }

    public void BuyDamageUpgrade()
    {
        int currentScene = SceneManager.GetActiveScene().buildIndex;

        if (CoinManager.instance == null || damageBoughtScene == currentScene) return;

        if (CoinManager.instance.SpendCoins(damageUpgradePrice))
        {
            damageBoughtScene = currentScene;

            CoinManager.instance.bonusDamage += damageBonus;
            CoinManager.instance.SaveProgress();

            UpdateButtonsState();
        }
    }
}
