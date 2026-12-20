using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewDialogue", menuName = "VisualNovel/Dialogue")]
public class Dialogue : ScriptableObject
{
    [SerializeField] private List<DialogueLine> lines;
    [SerializeField] private List<Choice> choices;
    [SerializeField] private Dialogue nextDialogue;


    public void SetLines(List<DialogueLine> lines) 
    { 
        this.lines = lines; 
    }
    public void SetChoices(List<Choice> choices)
    {
        this.choices = choices;
    }
    public void SetNextDialogue(Dialogue nextDialogue)
    {
        this.nextDialogue = nextDialogue;
    }

    public List<DialogueLine> GetLines()
    {
        return lines;
    }

    public bool HasChoices()
    {
        return choices.Count > 0;
    }

    public List<Choice> GetChoices()
    {
        return choices;
    }

    public Dialogue GetNextDialogue()
    {
        return nextDialogue;
    }
}