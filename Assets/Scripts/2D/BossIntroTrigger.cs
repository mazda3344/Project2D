using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using Game.Scripts.PlayerControl;

public class BossIntroTrigger : MonoBehaviour
{
    public GameObject dialoguePanel;
    public Text dialogueText;
    [TextArea] public string firstPhrase = "Мы пришли мстить за своих братьев";
    [TextArea] public string secondPhrase = "Мы привели старшего брата";

    public float freezeDelay = 1f;
    public float readTime = 2f;
    public float fadeDuration = 1.5f;
    public bool triggerOnce = true;

    private bool hasTriggered = false;
    private CanvasGroup canvasGroup;

    private void Start()
    {
        if (dialoguePanel != null)
        {
            if (dialoguePanel.GetComponent<Canvas>() != null)
            {
                Debug.LogWarning("BossIntroTrigger: В поле Dialogue Panel назначен весь Canvas! Назначьте отдельную дочернюю панель.");
                dialoguePanel = dialogueText != null ? dialogueText.gameObject : null;
            }

            if (dialoguePanel != null)
            {
                canvasGroup = dialoguePanel.GetComponent<CanvasGroup>();
                if (canvasGroup == null)
                {
                    canvasGroup = dialoguePanel.AddComponent<CanvasGroup>();
                }

                canvasGroup.alpha = 0f;
                dialoguePanel.SetActive(false);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasTriggered && triggerOnce) return;

        if (other.CompareTag("Player"))
        {
            hasTriggered = true;
            StartCoroutine(PlaySequenceRoutine(other.gameObject));
        }
    }

    private IEnumerator PlaySequenceRoutine(GameObject player)
    {
        StartCoroutine(FreezePlayerRoutine(player));

        if (dialoguePanel != null && dialogueText != null)
        {
            dialoguePanel.SetActive(true);
            dialogueText.text = firstPhrase;
            canvasGroup.alpha = 1f;
        }

        yield return new WaitForSeconds(readTime);

        if (dialogueText != null)
        {
            dialogueText.text = secondPhrase;
            canvasGroup.alpha = 1f;
        }

        yield return StartCoroutine(FadeOutRoutine());

        if (dialoguePanel != null)
        {
            dialoguePanel.SetActive(false);
        }

        UnfreezePlayer(player);
    }

    private IEnumerator FreezePlayerRoutine(GameObject player)
    {
        yield return new WaitForSeconds(freezeDelay);

        if (player != null)
        {
            if (player.TryGetComponent(out PlayerInput movement))
                movement.enabled = false;

            if (player.TryGetComponent(out Shooter shooter))
                shooter.enabled = false;

            if (player.TryGetComponent(out Rigidbody2D rb))
                rb.velocity = Vector2.zero;

            if (player.TryGetComponent(out AnimatorController anim))
                anim.Move(0f);
        }
    }

    private void UnfreezePlayer(GameObject player)
    {
        if (player != null)
        {
            if (player.TryGetComponent(out PlayerInput movement))
                movement.enabled = true;

            if (player.TryGetComponent(out Shooter shooter))
                shooter.enabled = true;
        }
    }

    private IEnumerator FadeOutRoutine()
    {
        if (canvasGroup == null) yield break;

        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(1f, 0f, elapsed / fadeDuration);
            yield return null;
        }

        canvasGroup.alpha = 0f;
    }
}
