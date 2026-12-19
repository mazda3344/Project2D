using System.Collections;
using Game.Scripts.BattleScripts;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.Scripts.PlayerControl 
{
    public class CharacterDeath : MonoBehaviour 
    {
        [SerializeField] protected Health2 health;
        [SerializeField] private float restartDelay = 2f;

        private AnimatorController animatorController;
        public GameObject Player;
        private PlayerInput Movement;
        private Shooter Shoot;
        private bool isDead = false;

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
            if (!health.IsAlive && !isDead) 
            {
                isDead = true;
                if (animatorController != null) animatorController.Death();
                DisableControls();

                if (CoinManager.instance != null)
                {
                    CoinManager.instance.ResetLevelProgress();
                }

                StartCoroutine(RestartLevelRoutine());
            }
        }

        private IEnumerator RestartLevelRoutine()
        {
            yield return new WaitForSeconds(restartDelay);
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        private void DisableControls()
        {
            if (Movement != null) Movement.enabled = false;
            if (Shoot != null) Shoot.enabled = false;
        }
    }
}
