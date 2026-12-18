using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class npcsays : MonoBehaviour

{
    [Header("Настройки UI")]
    public Text dialogueText;           // Стандартный компонент Text
    public CanvasGroup textCanvasGroup; // Ссылка на CanvasGroup для плавного затухания

    [Header("Тексты и тайминги")]
    [TextArea]
    public string promptText = "Нажмите E чтобы поговорить";
    [TextArea]
    public string npcPhrase = "Продолжай свой путь, путник, надеюсь у тебя не будет проблем, пожалуйста, защити нашу деревню";
    
    public float typingSpeed = 0.04f;
    public float waitBeforeFade = 3f;
    public float fadeDuration = 2f;

    private bool isPlayerNear = false;
    private bool isTalking = false;
    private Coroutine activeCoroutine;

    void Start()
    {
        if (dialogueText == null)
        {
            Debug.LogError("Не назначен Dialogue Text на объекте: " + gameObject.name);
            enabled = false;
            return;
        }

        if (textCanvasGroup == null)
        {
            textCanvasGroup = dialogueText.GetComponent<CanvasGroup>();
            if (textCanvasGroup == null)
            {
                textCanvasGroup = dialogueText.gameObject.AddComponent<CanvasGroup>();
            }
        }

        HideTextImmediate();
    }

    void Update()
    {
        if (isPlayerNear && !isTalking && Input.GetKeyDown(KeyCode.E))
        {
            StartDialogue();
        }
    }

    private void StartDialogue()
    {
        if (activeCoroutine != null) StopCoroutine(activeCoroutine);
        activeCoroutine = StartCoroutine(DialogueRoutine());
    }

    private IEnumerator DialogueRoutine()
    {
        isTalking = true;
        textCanvasGroup.alpha = 1f;
        dialogueText.text = "";

        foreach (char letter in npcPhrase)
        {
            dialogueText.text += letter;
            yield return new WaitForSeconds(typingSpeed);
        }

        yield return new WaitForSeconds(waitBeforeFade);

        float elapsedTime = 0f;
        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            textCanvasGroup.alpha = Mathf.Lerp(1f, 0f, elapsedTime / fadeDuration);
            yield return null;
        }

        HideTextImmediate();
        isTalking = false;
    }

    private void ShowPrompt()
    {
        dialogueText.text = promptText;
        textCanvasGroup.alpha = 1f;
    }

    private void HideTextImmediate()
    {
        if (textCanvasGroup != null) textCanvasGroup.alpha = 0f;
        if (dialogueText != null) dialogueText.text = "";
    }

    private void HandlePlayerEnter()
    {
        isPlayerNear = true;
        if (!isTalking) ShowPrompt();
    }

    private void HandlePlayerExit()
    {
        isPlayerNear = false;
        if (activeCoroutine != null) StopCoroutine(activeCoroutine);
        isTalking = false;
        HideTextImmediate();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) HandlePlayerEnter();
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player")) HandlePlayerExit();
    }
}




