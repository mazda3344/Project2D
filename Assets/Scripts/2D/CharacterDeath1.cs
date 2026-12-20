using Game.Scripts.BattleScripts;
using UnityEngine;

namespace Game.Scripts.PlayerControl 
{
    public class CharacterDeath1 : MonoBehaviour 
    {
        [SerializeField] protected Health2 health;
        [SerializeField] private float destroyDelay = 0.5f;

        private AnimatorController animatorController;
        private EnemyReward enemyReward;
        private Shooter shoot;
        private bool isDead = false;

        protected void Start() 
        {
            if (CompareTag("Player"))
            {
                Debug.LogError("На игроке висит вражеский скрипт CharacterDeath1! Удалите его с игрока и поставьте CharacterDeath.");
                enabled = false;
                return;
            }

            if (health == null) health = GetComponent<Health2>();
            
            animatorController = GetComponent<AnimatorController>();
            enemyReward = GetComponent<EnemyReward>();
            shoot = GetComponent<Shooter>();

            if (health != null)
            {
                health.HealthChanged += HealthChanged;
            }
        }

        private void OnDestroy()
        {
            if (health != null)
            {
                health.HealthChanged -= HealthChanged;
            }
        }

        private void HealthChanged(float currentHealth) 
        {
            if (!health.IsAlive && !isDead) 
            {
                isDead = true;

                if (animatorController != null) 
                    animatorController.Death();

                if (shoot != null) 
                    shoot.enabled = false;

                if (TryGetComponent(out Collider2D col)) 
                    col.enabled = false;

                if (TryGetComponent(out Rigidbody2D rb))
                {
                    rb.velocity = Vector2.zero;
                    rb.isKinematic = true;
                }

                if (enemyReward != null)
                {
                    enemyReward.Die();
                }
                else
                {
                    Destroy(gameObject, destroyDelay);
                }
            }
        }
    }
}
