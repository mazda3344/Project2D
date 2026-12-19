using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.BattleScripts {
    public class HealthBarCanvas : MonoBehaviour {
        [SerializeField] private Image healthImage;
        [SerializeField] private Health2 health;

        private void Start() {
            if (!health) {
                health = transform.parent.GetComponent<Health2>();
            }
            if (health != null) {
                health.HealthChanged += HealthChanged;
                HealthChanged(health.CurrentHealth); // Сразу синхронизируем полоску HP
            }
        }

        private void OnDestroy() {
            if (health != null) {
                health.HealthChanged -= HealthChanged;
            }
        }

        private void HealthChanged(float currentHealth) {
            if (health != null && health.MaxHealth > 0) {
                SetHealthFillAmount(currentHealth / health.MaxHealth);
            }
        }

        private void SetHealthFillAmount(float fillAmount) {
            if (healthImage != null) {
                healthImage.fillAmount = fillAmount;
            }
        }
    }
}
