using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class SubScene : MonoBehaviour
{
    public SpriteRenderer oldMid;
    public SpriteRenderer newMid;
    public BoxCollider2D newBound;
    public BoxCollider2D oldBound;
    public float duration = 2f;
    public float scale = 1.5f;
    public float newOriginalSize = 0.5f;
    public GameObject toDisable;

    private Vector2 playerOriginalPos;
    private bool isUsed = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("player"))
        {
            if (!isUsed)
            {
                isUsed = true;
                StartTransition();
            }
        }
    }

    private void StartTransition()
    {
        playerOriginalPos = PlayerController.instance.transform.position;

        CameraControl.instance.changeBound(newBound);
        PlayerController.instance.changeBound(newBound);

        oldMid.transform.DOScale(scale, duration);
        oldMid.DOFade(0, duration).OnComplete(() => oldMid.gameObject.SetActive(false));

        newMid.transform.localScale = Vector3.one * newOriginalSize;
        newMid.color = new Color(1, 1, 1, 0);
        newMid.gameObject.SetActive(true);
        newMid.transform.DOScale(1, duration);
        newMid.DOFade(1, duration);

        if (toDisable != null) toDisable.SetActive(false);

        StartCoroutine(BackToOrigin());

    }

    private IEnumerator BackToOrigin() {
        yield return new WaitForSeconds(duration + 10f);

        CameraControl.instance.changeBound(oldBound);
        PlayerController.instance.changeBound(oldBound);

        PlayerController.instance.transform.position = playerOriginalPos;

        newMid.DOFade(0, duration).OnComplete(() => newMid.gameObject.SetActive(false));
        oldMid.color = new Color(1, 1, 1, 0);
        oldMid.transform.localScale = Vector3.one;
        oldMid.gameObject.SetActive(true);
        oldMid.DOFade(1, duration);

        if (toDisable != null) toDisable.SetActive(true);
    }
}
