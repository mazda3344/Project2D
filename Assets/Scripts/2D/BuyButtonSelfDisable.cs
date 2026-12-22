using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class BuyButtonSelfDisable : MonoBehaviour
{
    public int itemPrice = 380;
    public string saveKey = "SpecialShopItem380_Bought";

    private void Start()
    {
        if (!string.IsNullOrEmpty(saveKey) && PlayerPrefs.GetInt(saveKey, 0) == 1)
        {
            gameObject.SetActive(false);
            return;
        }

        Button btn = GetComponent<Button>();
        btn.onClick.RemoveAllListeners();
        btn.onClick.AddListener(OnButtonClicked);
    }

    private void OnButtonClicked()
    {
        if (CoinManager.instance == null) return;

        if (CoinManager.instance.SpendCoins(itemPrice))
        {
            if (!string.IsNullOrEmpty(saveKey))
            {
                PlayerPrefs.SetInt(saveKey, 1);
                PlayerPrefs.Save();
            }

            gameObject.SetActive(false);
        }
    }
}
