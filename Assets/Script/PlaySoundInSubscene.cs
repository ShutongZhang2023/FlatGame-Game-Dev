using UnityEngine;
using System.Collections;
using UnityEngine.Audio;
using DG.Tweening;

public class PlaySoundInSubscene : MonoBehaviour
{
    public AudioClip clip;
    private AudioSource audioSource;
    private bool isPlay = false;
    public float duration = 10f;

    private void Awake()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.clip = clip;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("player"))
        {
            if (!isPlay)
            {
                isPlay = true;
                AudioPlayer.instance.LowerSound();
                audioSource.Play();
                audioSource.DOFade(1f, 1f);

                StartCoroutine(WaitAndUpper(duration));
            }
        }
    }

    private IEnumerator WaitAndUpper(float delay)
    {
        yield return new WaitForSeconds(delay);
        AudioPlayer.instance.HigherSound();
        audioSource.DOFade(0f, 1f);
    }
}