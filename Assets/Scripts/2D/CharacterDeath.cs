using Game.Scripts.BattleScripts;
using UnityEngine;

namespace Game.Scripts.PlayerControl 
{
    public class CharacterDeath : MonoBehaviour 
    {
        [SerializeField] protected Health2 health;
        private AnimatorController animatorController;
        public GameObject Player;
        private PlayerInput Movement;
        private Shooter Shoot;

        protected void Start() 
        {
            if (Player == null) Player = gameObject;
            if (health == null) health = GetComponent<Health2>();
            
            animatorController = GetComponent<AnimatorController>();
            Movement = GetComponent<PlayerInput>();
            Shoot = GetComponent<Shooter>();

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
                DisableControls();
            }
        }

        private void DisableControls()
        {
            if (Movement != null) Movement.enabled = false;
            if (Shoot != null) Shoot.enabled = false;
        }
    }
}
