using UnityEngine;
using DG.Tweening;

public class AudioPlayer : MonoBehaviour
{
    public AudioSource bg1;
    public AudioSource bg2;
    public static AudioPlayer instance;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        bg1.Play();
        bg2.Play();
    } 

    public void LowerSound()
    {
        DOTween.To(() => bg1.volume, x => bg1.volume = x, 0.2f, 1f);
        DOTween.To(() => bg2.volume, x => bg2.volume = x, 0.2f, 1f);
    }

    public void HigherSound() { 
        DOTween.To(() => bg1.volume, x => bg1.volume = x, 1f, 1f);
        DOTween.To(() => bg2.volume, x => bg2.volume = x, 1f, 1f);  
    }
}
