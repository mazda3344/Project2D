using Game.Scripts.BattleScripts;
using UnityEngine;

namespace Game.Scripts.PlayerControl 
{
    public class CharacterDeath1 : MonoBehaviour 
    {
        [SerializeField] protected Health2 health;
        private AnimatorController animatorController;
        public GameObject Player;
        private EnemyReward enemyReward;

        protected void Start() 
        {
            if (Player == null) Player = gameObject;
            if (health == null) health = GetComponent<Health2>();
            
            animatorController = GetComponent<AnimatorController>();
            enemyReward = GetComponent<EnemyReward>();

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
            if (!health.IsAlive) 
            {
                if (animatorController != null) animatorController.Death();
                if (TryGetComponent(out Collider2D col)) col.enabled = false;

                if (enemyReward != null)
                {
                    enemyReward.Die();
                }
                else
                {
                    Destroy(Player, 0.5f);
                }
            }
        }
    }
}
