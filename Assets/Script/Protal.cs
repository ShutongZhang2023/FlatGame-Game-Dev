using UnityEngine;
using DG.Tweening;
using Unity.VisualScripting;
using System.Collections.Generic;

public class Protal : MonoBehaviour
{
    public SpriteRenderer oldMid;
    public SpriteRenderer newMid;
    public SpriteRenderer oldBG;
    public SpriteRenderer newBG;
    public BoxCollider2D newBound;
    public float duration = 2f;
    public float scale = 1.5f;
    public float newOriginalSize = 0.5f;

    public List<GameObject> toDisable;
    public List<GameObject> toEnable;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("player"))
        {
            StartTransition();
        }
    }

    private void StartTransition() { 
        CameraControl.instance.changeBound(newBound);
        PlayerController.instance.changeBound(newBound);

        oldMid.transform.DOScale(scale, duration);
        oldMid.DOFade(0, duration).OnComplete(() => Destroy(oldMid));
        oldBG.DOFade(0, duration).OnComplete(() => Destroy(oldBG));

        newMid.transform.localScale = Vector3.one * newOriginalSize;
        newMid.color = new Color(1, 1, 1, 0);
        newBG.color = new Color(1, 1, 1, 0);
        newMid.gameObject.SetActive(true);
        newBG.gameObject.SetActive(true);
        newMid.transform.DOScale(1, duration);
        newMid.DOFade(1, duration);
        newBG.DOFade(1, duration);

        Destroy(gameObject, duration);

        foreach (GameObject obj in toDisable)
        {
            if(obj!=null) obj.SetActive(false);
        }
        foreach (GameObject obj in toEnable)
        {
            obj.SetActive(true);
        }

    }
}
