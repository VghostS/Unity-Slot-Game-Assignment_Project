using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

[System.Serializable]
public class TimedEvent
{
    public float delay;
    public UnityEvent action;
}

public class dialogueType : MonoBehaviour
{
    // public GameObject dialoguePanel;
    public Animator DialoguePanelAnim;
    public TextMeshProUGUI speakerNameText;
    public TextMeshProUGUI dialogueTextMesh;

    public float typingSpeed = 0.05f;

    [Header("Auto Advance")]
    public bool autoAdvance = true;
    public float autoAdvanceDelay = 2f;

    public KeyCode skipKey = KeyCode.E;

    private List<DialogueLine> lines;
    private int currentLineIndex;

    private Coroutine typingCoroutine;
    private Coroutine autoAdvanceCoroutine;

    private bool isTyping;
    // UnityEvent unityEvent1;
    // Replace the old UnityEvent variable with the new array


    void Start()
    {

    }


    public void StartDialogue(List<DialogueLine> dialogueLines)
    {
        lines = dialogueLines;
        currentLineIndex = 0;
        // unityEvent1 = unityEvent;

        // dialoguePanel.SetActive(true);
        DialoguePanelAnim.SetBool("ON", true);

        ShowLine();
    }

    public void skipFromUIButton()
    {
        if (isTyping)
        {
            // Finish typing instantly
            StopCoroutine(typingCoroutine);
            dialogueTextMesh.text = lines[currentLineIndex].text;
            isTyping = false;

            StartAutoAdvance();
        }
        else
        {
            // Skip waiting / go next
            AdvanceLine();
        }
    }

    void Update()
    {
        // if (!dialoguePanel.activeSelf) return;
        if (!DialoguePanelAnim.GetBool("ON")) return;

        if (Input.GetKeyDown(skipKey))
        {
            if (isTyping)
            {
                // Finish typing instantly
                StopCoroutine(typingCoroutine);
                dialogueTextMesh.text = lines[currentLineIndex].text;
                isTyping = false;

                StartAutoAdvance();
            }
            else
            {
                // Skip waiting / go next
                AdvanceLine();
            }
        }
    }

    void ShowLine()
    {
        StopAllCoroutines();

        typingCoroutine = StartCoroutine(TypeLine(lines[currentLineIndex]));
    }

    IEnumerator TypeLine(DialogueLine line)
    {
        isTyping = true;
        speakerNameText.text = line.speaker;
        dialogueTextMesh.text = "";

        foreach (char c in line.text)
        {
            dialogueTextMesh.text += c;
            yield return new WaitForSeconds(typingSpeed);
        }

        isTyping = false;
        StartAutoAdvance();
    }

    void StartAutoAdvance()
    {
        if (!autoAdvance) return;

        if (autoAdvanceCoroutine != null)
            StopCoroutine(autoAdvanceCoroutine);

        autoAdvanceCoroutine = StartCoroutine(AutoAdvanceAfterDelay());
    }

    IEnumerator AutoAdvanceAfterDelay()
    {
        yield return new WaitForSeconds(autoAdvanceDelay);
        AdvanceLine();
    }

    void AdvanceLine()
    {
        if (autoAdvanceCoroutine != null)
            StopCoroutine(autoAdvanceCoroutine);

        currentLineIndex++;

        if (currentLineIndex < lines.Count)
        {
            ShowLine();
        }
        else
        {
            EndDialogue();
        }
    }



    void EndDialogue()
    {
        StopAllCoroutines();

        // dialoguePanel.SetActive(false);
        DialoguePanelAnim.SetBool("ON", false);
        dialogueTextMesh.text = "";

        // unityEvent1.Invoke();

    }


}
