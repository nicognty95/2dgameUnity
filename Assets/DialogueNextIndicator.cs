using UnityEngine;

public class DialogueNextIndicator : MonoBehaviour
{
    [SerializeField] private float amplitude = 6f;
    [SerializeField] private float speed = 3f;

    private Vector3 startPos;
    private bool isActive;

    private void Awake()
    {
        startPos = transform.localPosition;
        gameObject.SetActive(false);
    }

    private void Update()
    {
        if (!isActive) return;

        float yOffset = Mathf.Sin(Time.time * speed) * amplitude;
        transform.localPosition = startPos + new Vector3(0f, yOffset, 0f);
    }

    public void Show()
    {
        isActive = true;
        gameObject.SetActive(true);
        startPos = transform.localPosition;
    }

    public void Hide()
    {
        isActive = false;
        gameObject.SetActive(false);
        transform.localPosition = startPos;
    }
}
