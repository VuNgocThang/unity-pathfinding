using TMPro;
using UnityEngine;

public class Cell : MonoBehaviour
{
    [SerializeField] SpriteRenderer spriteRenderer;
    [SerializeField] TextMeshPro txt;

    public void Init(string text, Color color)
    {
        txt.text = text;
        spriteRenderer.color = color;
    }
}
