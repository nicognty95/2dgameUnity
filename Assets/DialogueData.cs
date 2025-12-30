// DialogueData.cs
using UnityEngine;

[CreateAssetMenu(menuName = "Dialogue/Dialogue Data", fileName = "NewDialogue")]
public class DialogueData : ScriptableObject
{
    [System.Serializable]
    public class Line
    {
        public string speaker;
        [TextArea(2, 6)]
        public string text;
    }

    public Line[] lines;
}
