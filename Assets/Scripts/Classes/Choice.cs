using UnityEngine;

[System.Serializable]
public class Choice
{
    [SerializeField] private string text;
    [SerializeField] private Dialogue target;

    public Choice(string text, Dialogue target)
    {
        this.text = text;
        this.target = target;
    }

    public string GetText()
    {
        return text;
    }

    public Dialogue GetTarget()
    {
        return target;
    }
}