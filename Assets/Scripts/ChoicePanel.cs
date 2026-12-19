using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ChoicePanel : MonoBehaviour
{
    [SerializeField] private GameObject[] buttons;

    private DialogueManager manager;

    public void ShowButtons(List<Choice> choices, DialogueManager manager)
    {
        this.manager = manager;

        if (choices.Count > buttons.Length)
        {
            Debug.LogWarning($"{choices.Count} choices but only {buttons.Length} buttons");
        }

        gameObject.SetActive(true);

        for (int i = 0; i < buttons.Length; i++)
        {
            bool used = i < choices.Count;
            buttons[i].SetActive(used);

            if (used)
            {
                buttons[i].GetComponentInChildren<TMP_Text>().text = choices[i].GetText();
            }
        }
    }

    public void OnChoiceClicked(int choiceIndex)
    {
        gameObject.SetActive(false);
        manager.SelectChoice(choiceIndex);
    }
}