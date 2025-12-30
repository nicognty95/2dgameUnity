// DialogueManager.cs (gère l'affichage au-dessus du PNJ + bloque le joueur)
using System.Collections.Generic;
using UnityEngine;
using System;
using TMPro;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance { get; private set; }

    [Header("Bubble Prefab (World-Space)")]
    [SerializeField] private DialogueBubbleUI bubblePrefab;
    [SerializeField] private Vector3 bubbleLocalOffset = new Vector3(0f, 0f, 0f);

    [Header("Controls")]
    [SerializeField] private KeyCode nextKey = KeyCode.Space;
    [SerializeField] private KeyCode closeKey = KeyCode.Escape;

    [Header("Freeze Player While Dialogue")]
    [Tooltip("Glisse ici les scripts de mouvement du joueur (ex: TopDown8DirWalkAnimator).")]
    [SerializeField] private MonoBehaviour[] movementComponentsToDisable;
    [Tooltip("Optionnel: Rigidbody2D du joueur pour couper la vitesse.")]
    [SerializeField] private Rigidbody2D playerRb;
    [SerializeField] private bool zeroVelocityOnOpen = true;

    public bool IsOpen { get; private set; }

    private readonly Queue<DialogueData.Line> queue = new Queue<DialogueData.Line>();
    private DialogueBubbleUI bubbleInstance;
    private Transform currentAnchor;
    private MonoBehaviour[] pausedNpcComponents;
    private Action onDialogueEnd;
    private bool savedPlayerRbSimulated;



    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void Update()
    {
        if (!IsOpen) return;

        if (Input.GetKeyDown(nextKey))
            Next();

        if (Input.GetKeyDown(closeKey))
            EndDialogue();
    }

    public void StartDialogue(DialogueData data, Transform anchor, MonoBehaviour[] npcComponentsToPause = null, Action onEnd = null)
    {
        if (data == null || data.lines == null || data.lines.Length == 0) return;
        if (bubblePrefab == null) { Debug.LogError("DialogueManager: bubblePrefab non assigné."); return; }
        if (anchor == null) { Debug.LogError("DialogueManager: anchor null."); return; }

        currentAnchor = anchor;

        // Instantiate bubble if needed
        if (bubbleInstance == null)
            bubbleInstance = Instantiate(bubblePrefab);

        // Attach to PNJ anchor so it follows
        bubbleInstance.transform.SetParent(currentAnchor, worldPositionStays: false);
        bubbleInstance.transform.localPosition = bubbleLocalOffset;

        // Queue
        queue.Clear();
        foreach (var line in data.lines)
            queue.Enqueue(line);

        // Stocke quoi pauser côté PNJ + callback de fin
        pausedNpcComponents = npcComponentsToPause;
        onDialogueEnd = onEnd;

        // Ouvre
        IsOpen = true;
        bubbleInstance.Show();

        // Freeze player
        FreezePlayer(true);

        // Pause PNJ
        SetNpcPaused(true);

        Next();
    }


    public void Next()
    {
        if (!IsOpen) return;

        // 1) Si le texte est encore en train de s'écrire → on termine
        if (bubbleInstance != null && bubbleInstance.IsTyping())
        {
            bubbleInstance.ForceCompleteLine();
            return;
        }

        // 2) Sinon → on passe à la ligne suivante
        if (queue.Count == 0)
        {
            EndDialogue();
            return;
        }

        var line = queue.Dequeue();
        bubbleInstance.SetLine(line.speaker, line.text);
        bubbleInstance.SetNextLabel(queue.Count == 0);
    }



    public void EndDialogue()
    {
        if (!IsOpen) return;

        IsOpen = false;
        queue.Clear();

        if (bubbleInstance != null)
        {
            bubbleInstance.Hide();
            // Optionnel: détacher
            bubbleInstance.transform.SetParent(null, true);
        }

        FreezePlayer(false);
        // Reprend PNJ
        SetNpcPaused(false);

        // callback fin dialogue
        onDialogueEnd?.Invoke();
        onDialogueEnd = null;

        pausedNpcComponents = null;

        currentAnchor = null;
    }

    private void SetNpcPaused(bool pause)
    {
        if (pausedNpcComponents == null) return;

        foreach (var c in pausedNpcComponents)
        {
            if (c == null) continue;

            // Priorité: méthodes Pause/Resume si elles existent
            var m = c.GetType().GetMethod(pause ? "Pause" : "Resume");
            if (m != null)
            {
                m.Invoke(c, null);
                continue;
            }

            // Fallback: disable/enable
            c.enabled = !pause;
        }
    }



    private void FreezePlayer(bool freeze)
    {
        // Disable/enable movement scripts
        if (movementComponentsToDisable != null)
        {
            foreach (var mb in movementComponentsToDisable)
            {
                if (mb == null) continue;
                mb.enabled = !freeze;
            }
        }

        if (playerRb == null) return;

        if (freeze)
        {
            // Stop net + bloque toute inertie
            playerRb.velocity = Vector2.zero;
            playerRb.angularVelocity = 0f;

            savedPlayerRbSimulated = playerRb.simulated;
            playerRb.simulated = false;
        }
        else
        {
            // Reprend
            playerRb.simulated = savedPlayerRbSimulated;
            playerRb.velocity = Vector2.zero;
            playerRb.angularVelocity = 0f;
        }
    }

}
