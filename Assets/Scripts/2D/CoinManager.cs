using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class CoinManager : MonoBehaviour
{
    public static CoinManager instance;

    [Header("Настройки")]
    public int coins = 0;
    public string coinTextObjectName = "CoinText";

    private Text coinText;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            coins = PlayerPrefs.GetInt("SavedCoins", 0);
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
