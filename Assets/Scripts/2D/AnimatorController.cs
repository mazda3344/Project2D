using UnityEngine;

namespace Game.Scripts.PlayerControl {
    [RequireComponent(typeof(Animator), typeof(SpriteRenderer))]
    public class AnimatorController : MonoBehaviour {
        [SerializeField] private Animator animator;
        [SerializeField] private SpriteRenderer spriteRenderer;

        private static readonly int IsRunningHash = Animator.StringToHash("isRunning");
        private static readonly int IsDeadHash = Animator.StringToHash("isDead");
        private static readonly int JumpTriggerHash = Animator.StringToHash("isJump");
        private static readonly int IsGroundedHash = Animator.StringToHash("isGrounded");
        private static readonly int VerticalVelocityHash = Animator.StringToHash("verticalVelocity");

        private static readonly int[] AttackTriggers = {
            Animator.StringToHash("isAttack1"),
            Animator.StringToHash("isAttack2"),
            Animator.StringToHash("isAttack3")
        };

        private bool _isDead;

        private void Awake() {
            if (animator == null) animator = GetComponent<Animator>();
            if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
        }

        public void Move(float direction) {
            if (_isDead) return;

            bool isMoving = Mathf.Abs(direction) >= 0.01f;
            animator.SetBool(IsRunningHash, isMoving);

            if (isMoving) {
                spriteRenderer.flipX = direction < 0f;
            }
        }
        public void UpdateAirState(bool isGrounded, float verticalVelocity) {
            if (_isDead) return;

            animator.SetBool(IsGroundedHash, isGrounded);
            animator.SetFloat(VerticalVelocityHash, verticalVelocity);
        }

        public void Jump() {
            if (_isDead) return;

            animator.ResetTrigger(JumpTriggerHash);
            animator.SetTrigger(JumpTriggerHash);
        }

        public void Attack() {
            if (_isDead) return;
            foreach (int trigger in AttackTriggers) {
                animator.ResetTrigger(trigger);
            }

            int randomIndex = Random.Range(0, AttackTriggers.Length);
            animator.SetTrigger(AttackTriggers[randomIndex]);
        }

        public void Death() {
            if (_isDead) return;

            _isDead = true;
            animator.SetBool(IsRunningHash, false);
            animator.SetBool(IsDeadHash, true);
        }
    }
}
