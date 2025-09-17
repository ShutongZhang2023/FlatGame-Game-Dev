using UnityEngine;

public class PlaySoundAtHit : MonoBehaviour
{
    public AudioClip clip;
    private AudioSource audioSource;
    private bool isPlay = false;

    private void Awake()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("player"))
        {
            if (!isPlay)
            {
                isPlay = true;
                audioSource.PlayOneShot(clip);
            }
        }
    }
}
