using System.Collections;
using UnityEngine;

[RequireComponent(typeof(PlayerMovement))]
[RequireComponent(typeof(Shooter))]
public class PlayerImput : MonoBehaviour
{
    [SerializeField] private float attackDuration = 0.4f;

    private PlayerMovement playerMovement;
    private Shooter shooter;
    private bool isShooting;

    private void Awake()
    {
        playerMovement = GetComponent<PlayerMovement>();
        shooter = GetComponent<Shooter>();
    }

    private void Update()
    {
        float horizontalDirection = Input.GetAxis(GlobalStringVars.HORIZONTAL_AXIS);
        bool isJumpButtonPressed = Input.GetButtonDown(GlobalStringVars.JUMP_BUTTON);

        if (!isShooting)
        {
            shooter.ChangeDirection(horizontalDirection);
        }

        if (Input.GetButtonDown(GlobalStringVars.FIRE_1) && playerMovement.IsGrounded && !isShooting)
        {
            StartCoroutine(ShootRoutine());
        }

        playerMovement.Move(horizontalDirection, isJumpButtonPressed);
    }

    private IEnumerator ShootRoutine()
    {
        isShooting = true;
        playerMovement.SetAttackState(true);

        shooter.Shoot();

        yield return new WaitForSeconds(attackDuration);

        playerMovement.SetAttackState(false);
        isShooting = false;
    }
}
