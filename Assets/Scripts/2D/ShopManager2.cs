using UnityEngine;
using UnityEngine.UI;
using Game.Scripts.BattleScripts;

public class ShopManager2 : MonoBehaviour
{
    [Header("Цены товаров (враг = 10 монет)")]
    public int potionPrice = 20;
    public int healthUpgradePrice = 40;
    public int damageUpgradePrice = 50;

    [Header("Бонусы")]
    public float healAmount = 50f;
    public float maxHealthBonus = 20f;
    public float damageBonus = 10f;

    [Header("Кнопки магазина")]
    public Button potionButton;
    public Button healthUpgradeButton;
    public Button damageUpgradeButton;

    private Health2 playerHealth;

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
        if (CoinManager.instance == null) return;

        if (potionButton != null)
            potionButton.interactable = !CoinManager.instance.potionBought;

        if (healthUpgradeButton != null)
            healthUpgradeButton.interactable = !CoinManager.instance.maxHealthBought;

        if (damageUpgradeButton != null)
            damageUpgradeButton.interactable = !CoinManager.instance.damageBought;
    }

    public void BuyPotion()
    {
        FindPlayer();
        if (CoinManager.instance == null || CoinManager.instance.potionBought) return;

        if (playerHealth != null && playerHealth.CurrentHealth >= playerHealth.MaxHealth)
        {
            Debug.Log("Здоровье уже полное!");
            return;
        }

        if (CoinManager.instance.SpendCoins(potionPrice))
        {
            CoinManager.instance.potionBought = true;
            CoinManager.instance.SaveProgress();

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
        if (CoinManager.instance == null || CoinManager.instance.maxHealthBought) return;

        if (CoinManager.instance.SpendCoins(healthUpgradePrice))
        {
            CoinManager.instance.maxHealthBought = true;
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
        if (CoinManager.instance == null || CoinManager.instance.damageBought) return;

        if (CoinManager.instance.SpendCoins(damageUpgradePrice))
        {
            CoinManager.instance.damageBought = true;
            CoinManager.instance.bonusDamage += damageBonus;
            CoinManager.instance.SaveProgress();

            UpdateButtonsState();
        }
    }
}
