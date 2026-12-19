using UnityEngine;

[System.Serializable]
public class DialogueLine
{
    [SerializeField] private Character character;
    [SerializeField] private string expressionTag;
    [SerializeField, TextArea(2, 5)] private string text;


    public DialogueLine(Character character, string expressionTag, string text)
    {
        this.character = character;
        this.expressionTag = expressionTag;
        this.text = text;
    }

    public Character GetCharacter()
    {
        return character;
    }

    public string GetExpressionTag()
    {
        return expressionTag;
    }

    public string GetText()
    {
        return text;
    }


}