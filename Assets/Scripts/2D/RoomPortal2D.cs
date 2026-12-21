using UnityEngine;

public class RoomPortal2D : MonoBehaviour
{
    [Header("Настройки портала")]
    [Tooltip("Перетащите сюда второй портал или точку выхода в другой комнате")]
    public Transform destination;

    [Tooltip("Нужно ли нажимать клавишу для входа? (Если выключено — телепортирует сразу)")]
    public bool requireKeyPress = false;
    public KeyCode interactKey = KeyCode.E;

    [Header("Дополнительно")]
    [Tooltip("Перемещать ли камеру сразу за игроком (если камера без плавного следования)")]
    public bool snapCamera = false;

    private bool isPlayerInPortal = false;
    private GameObject playerObject;
    private static float lastTeleportTime = -10f;
    private const float teleportCooldown = 0.4f;

    private void Update()
    {
        if (requireKeyPress && isPlayerInPortal && playerObject != null)
        {
            if (Input.GetKeyDown(interactKey))
            {
                Teleport(playerObject);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        isPlayerInPortal = true;
        playerObject = other.gameObject;

        if (!requireKeyPress)
        {
            Teleport(playerObject);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInPortal = false;
            playerObject = null;
        }
    }

    public void Teleport(GameObject player)
    {
        if (destination == null)
        {
            Debug.LogWarning("У портала " + gameObject.name + " не назначена точка назначения (Destination)!");
            return;
        }

        if (Time.time < lastTeleportTime + teleportCooldown) return;
        lastTeleportTime = Time.time;

        Vector3 targetPos = destination.position;
        targetPos.z = player.transform.position.z;
        player.transform.position = targetPos;

        if (player.TryGetComponent(out Rigidbody2D rb))
        {
            rb.velocity = Vector2.zero;
        }

        if (snapCamera && Camera.main != null)
        {
            Vector3 camPos = destination.position;
            camPos.z = Camera.main.transform.position.z;
            Camera.main.transform.position = camPos;
        }
    }
}
