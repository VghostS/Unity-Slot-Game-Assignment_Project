using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class dialogueTrigger : MonoBehaviour
{
    public dialogueType dialogueTypeScript;
    public bool onEnable;
    public float delayBeforeStart = 0f;
    public List<DialogueLine> conversation;

    void OnEnable()
    {
        if (!onEnable) return;
        GetComponent<Collider2D>().enabled = false; // disable the collider to prevent multiple triggers
        // TriggerDialogue();
        Invoke(nameof(TriggerDialogue), delayBeforeStart);
    }

    void OnTriggerEnter2D(Collider2D hit)
    {
        if (hit.CompareTag("Player"))
        {
            GetComponent<Collider2D>().enabled = false; // disable the collider to prevent multiple triggers
            // TriggerDialogue();
            Invoke(nameof(TriggerDialogue), delayBeforeStart);
        }
    }

    void TriggerDialogue()
    {
        dialogueTypeScript.StartDialogue(conversation);
        // GetComponent<Collider2D>().enabled = false;
    }
}
