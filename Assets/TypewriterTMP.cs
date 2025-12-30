using System;
using System.Collections;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_Text))]
public class TypewriterTMP : MonoBehaviour
{
    [SerializeField] private float charactersPerSecond = 35f;

    private TMP_Text tmp;
    private Coroutine typingRoutine;
    private string fullText = "";
    private bool isTyping;

    public bool IsTyping => isTyping;
    public event Action OnFinished;

    private void Awake()
    {
        tmp = GetComponent<TMP_Text>();
    }

    public void Play(string text)
    {
        if (typingRoutine != null)
            StopCoroutine(typingRoutine);

        fullText = text ?? "";
        typingRoutine = StartCoroutine(TypeRoutine());
    }

    public void Skip()
    {
        if (!isTyping) return;

        if (typingRoutine != null)
            StopCoroutine(typingRoutine);

        tmp.text = fullText;
        isTyping = false;
        OnFinished?.Invoke();
    }

    private IEnumerator TypeRoutine()
    {
        isTyping = true;
        tmp.text = "";

        float delay = 1f / Mathf.Max(1f, charactersPerSecond);

        for (int i = 0; i < fullText.Length; i++)
        {
            tmp.text += fullText[i];
            yield return new WaitForSeconds(delay);
        }

        isTyping = false;
        OnFinished?.Invoke();
    }
}
