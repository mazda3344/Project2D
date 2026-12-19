using UnityEngine;

public class EnemyReward : MonoBehaviour
{
    [Header("Награда")]
    public int coinReward = 10;

    private bool isDead = false;

    public void Die()
    {
        if (isDead) return;
        isDead = true;

        if (gameObject.CompareTag("Enemy") && CoinManager.instance != null)
        {
            CoinManager.instance.AddCoins(coinReward);
        }

        Destroy(gameObject, 0.5f);
    }

    private void OnDestroy()
    {
        if (!isDead && gameObject.scene.isLoaded && gameObject.CompareTag("Enemy"))
        {
            if (CoinManager.instance != null)
            {
                CoinManager.instance.AddCoins(coinReward);
            }
        }
    }
}
