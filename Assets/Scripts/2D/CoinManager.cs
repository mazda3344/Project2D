using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class CoinManager : MonoBehaviour
{
    public static CoinManager instance;

    [Header("Настройки")]
    public int coins = 0;
    public string coinTextObjectName = "CoinText";

    [Header("Улучшения магазина")]
    public float bonusMaxHealth = 0f;
    public float bonusDamage = 0f;

    [Header("Состояние покупок")]
    public bool potionBought = false;
    public bool maxHealthBought = false;
    public bool damageBought = false;

    private Text coinText;
    private int levelStartCoins;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            coins = PlayerPrefs.GetInt("SavedCoins", 0);
            bonusMaxHealth = PlayerPrefs.GetFloat("BonusHealth", 0f);
            bonusDamage = PlayerPrefs.GetFloat("BonusDamage", 0f);
            
            potionBought = PlayerPrefs.GetInt("PotionBought", 0) == 1;
            maxHealthBought = PlayerPrefs.GetInt("MaxHealthBought", 0) == 1;
            damageBought = PlayerPrefs.GetInt("DamageBought", 0) == 1;
            
            levelStartCoins = coins;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        FindCoinText();
        UpdateUI();
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        levelStartCoins = coins;
        FindCoinText();
        UpdateUI();
    }

    void FindCoinText()
    {
        GameObject textObj = GameObject.Find(coinTextObjectName);
        if (textObj != null)
        {
            coinText = textObj.GetComponent<Text>();
        }
    }

    public void AddCoins(int amount)
    {
        coins += amount;
        SaveProgress();
        UpdateUI();
    }

    public bool SpendCoins(int amount)
    {
        if (coins >= amount)
        {
            coins -= amount;
            SaveProgress();
            UpdateUI();
            return true;
        }
        return false;
    }

    public void ResetLevelProgress()
    {
        coins = levelStartCoins;
        SaveProgress();
        UpdateUI();
    }

    public void SaveProgress()
    {
        PlayerPrefs.SetInt("SavedCoins", coins);
        PlayerPrefs.SetFloat("BonusHealth", bonusMaxHealth);
        PlayerPrefs.SetFloat("BonusDamage", bonusDamage);
        
        PlayerPrefs.SetInt("PotionBought", potionBought ? 1 : 0);
        PlayerPrefs.SetInt("MaxHealthBought", maxHealthBought ? 1 : 0);
        PlayerPrefs.SetInt("DamageBought", damageBought ? 1 : 0);
        
        PlayerPrefs.Save();
    }

    void UpdateUI()
    {
        if (coinText != null)
        {
            coinText.text = "Монеты: " + coins;
        }
    }
}
