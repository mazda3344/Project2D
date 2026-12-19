using UnityEngine;
using Game.Scripts.BattleScripts;

namespace Game.Scripts.PlayerControl 
{
    public class DamageDealler : MonoBehaviour
    {
        [SerializeField] private float damage = 10f;

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.isTrigger) return;

            if (collision.CompareTag("Damageable") || collision.CompareTag("Enemy") || collision.CompareTag("Player"))
            {
                if (collision.TryGetComponent(out Health health))
                {
                    health.TakeDamage(damage);
                }
                else if (collision.TryGetComponent(out Health2 health2))
                {
                    health2.TakeDamage(damage);
                }
            }

            Destroy(gameObject);
        }
    }
}
