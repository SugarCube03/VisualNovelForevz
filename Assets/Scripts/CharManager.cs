using UnityEngine;

public class CharManager : MonoBehaviour
{
    private SpriteRenderer sr;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    public void SetChar(Character character, string tag)
    {
        Sprite sprite = character.GetSprite(tag);
        if (sprite == null) return;

        sr.sprite = sprite;
    }
}