using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewCharacter", menuName = "VisualNovel/Character")]
public class Character : ScriptableObject
{
    [SerializeField] private Expression[] expressions;

    private Dictionary<string, Sprite> charExpressions = new Dictionary<string, Sprite>();

    private void OnEnable()
    {
        if (expressions == null)
        {
            return;
        } 
        
        PopulateDictionary();
    }

    private void PopulateDictionary()
    {
        charExpressions.Clear();

        foreach (var expression in expressions)
        {
            if (charExpressions.ContainsKey(expression.tag))
            {
                Debug.LogWarning($"{name} has a duplicate expression tag '{expression.tag}'");
                continue;
            }

            charExpressions.Add(expression.tag, expression.sprite);
        }
    }

    public Sprite GetSprite(string tag)
    {

        if (charExpressions.TryGetValue(tag, out Sprite sprite)){
            return sprite;
        }

        Debug.LogWarning($"{name} has no expression '{tag}'");
        return null;
    }
}