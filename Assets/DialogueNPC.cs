// DialogueNPC.cs (déclenche avec E quand le joueur est proche)
using UnityEngine;
using TMPro;

[RequireComponent(typeof(Collider2D))]
public class DialogueNPC : MonoBehaviour
{
    [Header("Dialogue")]
    [SerializeField] private DialogueData dialogue;

    [Header("Anchor (where the bubble appears)")]
    [SerializeField] private Transform bubbleAnchor; // un empty au-dessus de la tête

    [Header("Interaction")]
    [SerializeField] private KeyCode interactKey = KeyCode.E;
    [SerializeField] private string playerTag = "Player";

    [Header("Optional prompt (TMP)")]
    [SerializeField] private TMP_Text promptText;
    [SerializeField] private string promptMessage = "Appuie sur E";

    [Header("Pause NPC while talking")]
    [SerializeField] private MonoBehaviour[] npcComponentsToPause;


    private bool playerInRange;

    private void Reset()
    {
        var col = GetComponent<Collider2D>();
        if (col != null) col.isTrigger = true;
    }

    private void Start()
    {
        HidePrompt();

        if (bubbleAnchor == null)
        {
            // fallback: utilise le PNJ lui-même
            bubbleAnchor = transform;
        }
    }

    private void Update()
    {
        if (!playerInRange) return;
        if (DialogueManager.Instance == null) return;
        if (DialogueManager.Instance.IsOpen) return;

        if (Input.GetKeyDown(interactKey))
        {
            DialogueManager.Instance.StartDialogue(dialogue, bubbleAnchor, npcComponentsToPause);
        }

    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag(playerTag)) return;
        playerInRange = true;
        ShowPrompt();
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag(playerTag)) return;
        playerInRange = false;
        HidePrompt();
    }

    private void ShowPrompt()
    {
        if (promptText == null) return;
        promptText.gameObject.SetActive(true);
        promptText.text = promptMessage;
    }

    private void HidePrompt()
    {
        if (promptText == null) return;
        promptText.gameObject.SetActive(false);
    }
}
