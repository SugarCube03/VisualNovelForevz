using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewStory", menuName = "VisualNovel/Story")]
public class Story : ScriptableObject
{
    [SerializeField] private Dialogue startingDialogue;
    [SerializeField] private List<Dialogue> dialogues = new List<Dialogue>();

    public void SetStartingDialogue(Dialogue startingDialogue) 
    {
        this.startingDialogue = startingDialogue;
    }
    public void SetDialogues(List<Dialogue> dialogues) 
    { 
        this.dialogues = dialogues;
    }
    public Dialogue GetStartingDialogue()
    {
        return startingDialogue;
    }

    public List<Dialogue> GetDialogues()
    {
        return dialogues;
    }

    public void Setup(Dialogue startingDialogue, List<Dialogue> dialogues)
    {
        this.startingDialogue = startingDialogue;
        this.dialogues = dialogues;
    }
}