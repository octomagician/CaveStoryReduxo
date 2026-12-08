using UnityEngine;

public class Sound : MonoBehaviour
{
    public static Sound instance;
    AudioSource source;
    AudioSource music;

    void Awake()
    {
        instance = this;
        AudioSource[] sources = GetComponents<AudioSource>();
        source = sources.Length > 0 ? sources[0] : null;
        if (sources.Length > 1)
            music = sources[1];
    }

    public void Play(AudioClip clip, float volume = 1f)
    {
        if (clip == null || source == null)
            return;

        source.PlayOneShot(clip, volume);
    }

    // La segunda fuente del objeto Audio es la música de la cueva. Esta la reemplaza.
    public void PlayMusic(AudioClip clip)
    {
        if (clip == null || music == null)
            return;

        music.loop = true;
        music.clip = clip;
        music.Play();
    }
}