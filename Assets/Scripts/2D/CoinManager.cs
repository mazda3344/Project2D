using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class CoinManager : MonoBehaviour
{
    public static CoinManager instance;

    [Header("Настройки монет")]
    public int coins = 0;
    public string coinTextObjectName = "CoinText";

    [Header("Текущие улучшения игрока")]
    public float bonusMaxHealth = 0f;
    public float bonusDamage = 0f;
    public bool maxHealthBought = false;
    public bool damageBought = false;
    public bool potionBought = false;

    private int levelStartCoins = 0;
    private float levelStartBonusHealth = 0f;
    private float levelStartBonusDamage = 0f;
    private bool levelStartHealthBought = false;
    private bool levelStartDamageBought = false;

    private Text coinText;
    private int currentSceneIndex = -1;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);

            coins = PlayerPrefs.GetInt("SavedCoins", 0);
            currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
            SaveLevelCheckpoint();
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
        if (scene.buildIndex == currentSceneIndex)
        {
            ResetLevelProgress();
        }
        else
        {
            currentSceneIndex = scene.buildIndex;
            potionBought = false; // На новом уровне зелье снова доступно для покупки
            SaveLevelCheckpoint();
        }

        FindCoinText();
        UpdateUI();
    }

    private void SaveLevelCheckpoint()
    {
        levelStartCoins = coins;
        levelStartBonusHealth = bonusMaxHealth;
        levelStartBonusDamage = bonusDamage;
        levelStartHealthBought = maxHealthBought;
        levelStartDamageBought = damageBought;

        PlayerPrefs.SetInt("SavedCoins", coins);
        PlayerPrefs.Save();
    }

    public void ResetLevelProgress()
    {
        coins = levelStartCoins;
        bonusMaxHealth = levelStartBonusHealth;
        bonusDamage = levelStartBonusDamage;
        maxHealthBought = levelStartHealthBought;
        damageBought = levelStartDamageBought;
        potionBought = false; // При смерти зелье снова доступно

        PlayerPrefs.SetInt("SavedCoins", coins);
        PlayerPrefs.Save();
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
        PlayerPrefs.SetInt("SavedCoins", coins);
        PlayerPrefs.Save();
        UpdateUI();
    }

    public bool SpendCoins(int amount)
    {
        if (coins >= amount)
        {
            coins -= amount;
            PlayerPrefs.SetInt("SavedCoins", coins);
            PlayerPrefs.Save();
            UpdateUI();
            return true;
        }
        return false;
    }

    void UpdateUI()
    {
        if (coinText != null)
        {
            coinText.text = "Монеты: " + coins;
        }
    }
}
