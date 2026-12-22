using Game.Scripts.PlayerControl;
using Game.Scripts.BattleScripts;
using UnityEngine;

public class Shooter : MonoBehaviour
{
    [SerializeField] private GameObject bullet;
    [SerializeField] private float fireSpeed = 10f;
    [SerializeField] private Transform firePoint1, firePoint2;

    private Transform lastShootPoint;
    private float lastShootDirection = 1f;
    private AnimatorController animatorController;

    private void Awake()
    {
        animatorController = GetComponent<AnimatorController>();
        lastShootPoint = firePoint1 != null ? firePoint1 : transform;
    }

    private void Start() 
    {
        ChangeDirection(1);
    }

    public void ChangeDirection(float direction) 
    {
        if (Mathf.Abs(direction) > 0.01f) 
        {
            if (direction > 0) 
            {
                lastShootPoint = firePoint1 != null ? firePoint1 : transform;
                lastShootDirection = 1f;
            } 
            else 
            {
                lastShootPoint = firePoint2 != null ? firePoint2 : transform;
                lastShootDirection = -1f;
            }
        }
    }

    public void Shoot() 
    {
        if (bullet == null)
        {
            Debug.LogWarning($"У объекта {gameObject.name} не назначен префаб пули (Bullet) в Shooter!");
            return;
        }

        Transform spawnPoint = lastShootPoint != null ? lastShootPoint : transform;
        GameObject currentBullet = Instantiate(bullet, spawnPoint.position, Quaternion.identity);
        currentBullet.tag = gameObject.tag;

        if (CompareTag("Player") && CoinManager.instance != null)
        {
            if (currentBullet.TryGetComponent(out DamageDealer dealer))
            {
                dealer.AddDamage(CoinManager.instance.bonusDamage);
            }
        }

        if (currentBullet.TryGetComponent(out Rigidbody2D currentBulletRigidbody2D))
        {
            currentBulletRigidbody2D.velocity = new Vector2(fireSpeed * lastShootDirection, 0f);
        }

        if (animatorController != null)
        {
            animatorController.Attack();
        }
    }

    public void Shoot(float value)
    {
        Debug.Log("Shooter::Shoot(); -- value:" + value);
    }
}
