using UnityEngine;
using DG.Tweening;

public class TextScale : MonoBehaviour
{
    public float scaleFactor = 1.5f;
    public float duration = 1f;

    private SpriteRenderer spriteRenderer;

    private Vector3 originalScale;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    void Start()
    {
        originalScale = transform.localScale;
        transform.DOScale(scaleFactor, duration).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("player")){ 
            spriteRenderer.DOFade(0, 0.5f).OnComplete(() => Destroy(gameObject));
        }
    }

}
