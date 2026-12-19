using UnityEngine;
using Game.Scripts.BattleScripts; // Убедитесь, что пространство имен совпадает с Health2!

namespace Game.Scripts.BattleScripts {
    public class DamageDealer : MonoBehaviour {
        [SerializeField] private bool bullet = true;
        [SerializeField] private float damage = 50f;

        public void AddDamage(float bonus) {
            damage += bonus;
        }

        private void OnTriggerEnter2D(Collider2D collider) {
            // Игнорируем того, кто выстрелил (свой тег)
            if (!collider.CompareTag(gameObject.tag)) {
                // Ищем Health2 на самом объекте или на его родителе (если коллайдер на дочернем объекте!)
                Health2 otherHealth = collider.GetComponent<Health2>();
                if (otherHealth == null) {
                    otherHealth = collider.GetComponentInParent<Health2>();
                }

                if (otherHealth != null) {
                    otherHealth.TakeDamage(damage);
                    if (bullet) {
                        Destroy(gameObject);
                    }
                }
            }
        }
    }
}
