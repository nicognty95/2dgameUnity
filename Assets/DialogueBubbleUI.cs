using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DialogueBubbleUI : MonoBehaviour
{
    [SerializeField] private GameObject root;
    [SerializeField] private TMP_Text speakerText;
    [SerializeField] private TMP_Text bodyText;
    [SerializeField] private TypewriterTMP typewriter;
    [SerializeField] private Button nextButton;
    [SerializeField] private TMP_Text nextButtonLabel;
    [SerializeField] private DialogueNextIndicator nextIndicator;


    private void Awake()
    {
        if (typewriter == null && bodyText != null)
            typewriter = bodyText.GetComponent<TypewriterTMP>();

        if (typewriter != null)
            typewriter.OnFinished += OnLineFullyDisplayed;

        if (nextButton != null)
            nextButton.onClick.AddListener(() => DialogueManager.Instance.Next());

        Hide();
    }


    private void OnNextClicked()
    {
        if (typewriter != null && typewriter.IsTyping)
        {
            typewriter.Skip();
            return;
        }

        if (DialogueManager.Instance != null)
            DialogueManager.Instance.Next();
    }

    public void Show()
    {
        if (root != null) root.SetActive(true);
    }

    public void Hide()
    {
        if (root != null) root.SetActive(false);
        if (speakerText != null) speakerText.text = "";
        if (bodyText != null) bodyText.text = "";
    }

    public void SetLine(string speaker, string text)
    {
        if (speakerText != null)
            speakerText.text = speaker;

        if (nextIndicator != null)
            nextIndicator.Hide();

        if (typewriter != null)
            typewriter.Play(text);
        else if (bodyText != null)
            bodyText.text = text;
    }

    public void OnLineFullyDisplayed()
    {
        if (nextIndicator != null)
            nextIndicator.Show();
    }



    public bool IsTyping()
    {
        return typewriter != null && typewriter.IsTyping;
    }

    public void ForceCompleteLine()
    {
        if (typewriter != null)
            typewriter.Skip();

        OnLineFullyDisplayed();
    }



    public void SetNextLabel(bool isLast)
    {
        if (nextButtonLabel != null)
            nextButtonLabel.text = isLast ? "Terminer" : "Suivant";
    }
}
