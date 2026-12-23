using System.Collections;
using UnityEngine;
using TMPro;

public class NpcDialogueTrigger : MonoBehaviour
{
    [Header("Настройки UI")]
    public GameObject dialoguePanel;
    public TextMeshProUGUI dialogueText;

    [Header("Настройки диалога")]
    [TextArea(3, 10)]
    public string phrase = "Стой, рыцарь! Впереди тебя ждут тяжелые испытания...";
    public float typingSpeed = 0.05f;
    public float hideDelay = 10f;

    [Header("Управление игроком")]
    public MonoBehaviour playerMovementScript; 
    private bool hasTriggered = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !hasTriggered)
        {
            hasTriggered = true;
            StartCoroutine(PlayDialogue(other.gameObject));
        }
    }

    private IEnumerator PlayDialogue(GameObject player)
    {
        if (playerMovementScript != null)
            playerMovementScript.enabled = false;

        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        if (rb != null)
            rb.velocity = Vector2.zero;


        dialoguePanel.SetActive(true);
        dialogueText.text = "";

        foreach (char letter in phrase.ToCharArray())
        {
            dialogueText.text += letter;
            yield return new WaitForSeconds(typingSpeed);
        }

        yield return new WaitForSeconds(hideDelay);

        dialoguePanel.SetActive(false);

        if (playerMovementScript != null)
            playerMovementScript.enabled = true;
    }
}
