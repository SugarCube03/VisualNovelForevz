using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class DialogueManager : MonoBehaviour
{
    [SerializeField] private CharManager charManager;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text dialogueText;
    [SerializeField] private ChoicePanel choicePanel;
    [SerializeField] private Story story;

    private Dialogue currentDialogue;
    private int index;
    private bool waitingForChoice;
    private bool ended;

    void Start()
    {
        choicePanel.gameObject.SetActive(false);
        StartDialogue(story.GetStartingDialogue());
    }

    public void OnAdvance(InputValue value)
    {
        if (!value.isPressed || waitingForChoice || ended) return;

        NextLine();
    }

    public void SelectChoice(int choiceIndex)
    {
        waitingForChoice = false;
        List<Choice> choices = currentDialogue.GetChoices();
        Choice picked = choices[choiceIndex];
        StartDialogue(picked.GetTarget());
    }

    private void StartDialogue(Dialogue dialogue)
    {
        if (dialogue == null)
        {
            EndDialogue();
            return;
        }

        currentDialogue = dialogue;
        index = 0;

        if (currentDialogue.GetLines().Count == 0)
        {
            Debug.LogWarning($"{currentDialogue.name} has no lines");
            FinishCurrent();
            return;
        }

        ShowLine(currentDialogue.GetLines()[index]);
    }

    private void NextLine()
    {
        index++;

        if (index < currentDialogue.GetLines().Count)
        {
            ShowLine(currentDialogue.GetLines()[index]);
        }
        else
        {
            FinishCurrent();
        }
    }

    private void FinishCurrent()
    {
        if (currentDialogue.GetNextDialogue() != null)
        {
            StartDialogue(currentDialogue.GetNextDialogue());
        }
        else
        {
            EndDialogue();
        }
    }

    private void ShowLine(DialogueLine line)
    {
        Character speaker = line.GetCharacter();

        if (speaker != null)
        {
            charManager.SetChar(speaker, line.GetExpressionTag());
            nameText.text = speaker.name;
        }
        else
        {
            nameText.text = "";
        }

        dialogueText.text = line.GetText();

        bool isLastLine = index == currentDialogue.GetLines().Count - 1;

        if (isLastLine && currentDialogue.HasChoices())
        {
            waitingForChoice = true;
            choicePanel.ShowButtons(currentDialogue.GetChoices(), this);
        }
    }

    private void EndDialogue()
    {
        ended = true;
        Debug.Log("Dialogue finished");
    }
}