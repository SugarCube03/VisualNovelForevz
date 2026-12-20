using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewStory", menuName = "VisualNovel/Story")]
public class Story : ScriptableObject
{
    [SerializeField] private List<Dialogue> dialogues = new List<Dialogue>();

    public Dialogue GetStartingDialogue()
    {
        if (dialogues.Count == 0) return null;
        return dialogues[0];
    }

    public List<Dialogue> GetDialogues()
    {
        return dialogues;
    }

    public void SetDialogues(List<Dialogue> dialogues)
    {
        this.dialogues = dialogues;
    }
}