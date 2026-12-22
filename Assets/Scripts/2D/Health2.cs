using UnityEngine;
using UnityEngine.Events;

namespace Game.Scripts.BattleScripts
{
    public class Health2 : MonoBehaviour
    {
        [Header("Health Settings")]
        [SerializeField] private float maxHealth = 100f;

        public float MaxHealth => maxHealth;
        public float CurrentHealth => currentHealth;
        public bool IsAlive => currentHealth > 0;

        private float currentHealth;
        public UnityAction<float> HealthChanged;
        public UnityAction OnDeath;

        private void Awake()
        {
            if (CompareTag("Player") && CoinManager.instance != null)
            {
                maxHealth += CoinManager.instance.bonusMaxHealth;
            }

            currentHealth = maxHealth;
        }

        private void Start()
        {
            HealthChanged?.Invoke(currentHealth);
        }

        public void TakeDamage(float damage)
        {
            if (!IsAlive) return;
            currentHealth = Mathf.Clamp(currentHealth - damage, 0f, maxHealth);
            HealthChanged?.Invoke(currentHealth);

            if (currentHealth <= 0)
            {
                Die();
            }
        }

        public void Heal(float amount)
        {
            if (!IsAlive) return;
            currentHealth = Mathf.Clamp(currentHealth + amount, 0f, maxHealth);
            HealthChanged?.Invoke(currentHealth);
        }

        public void IncreaseMaxHealth(float amount)
        {
            maxHealth += amount;
            currentHealth = Mathf.Clamp(currentHealth + amount, 0f, maxHealth);
            HealthChanged?.Invoke(currentHealth);
        }

        private void Die()
        {
            OnDeath?.Invoke();
            if (TryGetComponent(out Collider2D col))
            {
                col.enabled = false;
            }
        }
    }
}
