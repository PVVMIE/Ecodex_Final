using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Sonido de UI (clicks)")]
    public AudioSource audioSourceClick;
    public AudioClip clickSound;

    [Header("Narracion")]
    public AudioSource audioSourceNarracion;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void ReproducirClick()
    {
        if (audioSourceClick != null && clickSound != null)
            audioSourceClick.PlayOneShot(clickSound);
    }

    public void PlayNarracion(AudioClip clip)
    {
        if (clip == null || audioSourceNarracion == null) return;

        if (audioSourceNarracion.isPlaying)
            audioSourceNarracion.Stop();

        audioSourceNarracion.clip = clip;
        audioSourceNarracion.Play();
    }

    public void DetenerNarracion()
    {
        if (audioSourceNarracion != null && audioSourceNarracion.isPlaying)
            audioSourceNarracion.Stop();
    }
}
