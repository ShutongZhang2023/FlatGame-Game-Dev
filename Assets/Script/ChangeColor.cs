using UnityEngine;
using DG.Tweening;

public class ChangeColor : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        ChangeToRandomColor();
    }

    private void ChangeToRandomColor()
    {
        Color randomColor = new Color(Random.value, Random.value, Random.value);
        spriteRenderer.DOColor(randomColor, 1.5f).OnComplete(ChangeToRandomColor);
    }   
}
