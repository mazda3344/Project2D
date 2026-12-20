using UnityEngine;

namespace Game.Scripts.BattleScripts 
{
    public class DamageDealer : MonoBehaviour 
    {
        [SerializeField] private bool bullet = true;
        [SerializeField] private float damage = 15f;
        [SerializeField] private float hitCooldown = 1f;

        private float lastHitTime = -10f;

        public void AddDamage(float bonus) 
        {
            damage += bonus;
        }

        private void OnTriggerEnter2D(Collider2D collider) 
        {
            if (collider.isTrigger) return;

            TryDealDamage(collider.gameObject);
        }

        private void OnCollisionEnter2D(Collision2D collision) 
        {
            TryDealDamage(collision.gameObject);
        }

        private void OnCollisionStay2D(Collision2D collision) 
        {
            if (!bullet)
            {
                TryDealDamage(collision.gameObject);
            }
        }

        private void TryDealDamage(GameObject target) 
        {
            if (target.CompareTag(gameObject.tag)) return;

            if (!bullet && Time.time < lastHitTime + hitCooldown) return;

            Health2 otherHealth = target.GetComponent<Health2>();
            if (otherHealth == null) 
            {
                otherHealth = target.GetComponentInParent<Health2>();
            }

            if (otherHealth != null) 
            {
                otherHealth.TakeDamage(damage);
                lastHitTime = Time.time;

                if (bullet) 
                {
                    Destroy(gameObject);
                }
            }
        }
    }
}
