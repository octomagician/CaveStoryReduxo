using UnityEngine;

public class Sound : MonoBehaviour
{
    public static Sound instance;
    AudioSource source;
    AudioSource music;
    AudioClip caveClip;
    float caveTime;
    bool jingle;
    bool jingleHeard;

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

        jingle = false;
        music.loop = true;
        music.clip = clip;
        music.Play();
    }

    // Fanfarria en la misma fuente. No hace loop: al acabar vuelve la cueva donde iba.
    public void PlayJingle(AudioClip clip)
    {
        if (clip == null || music == null)
            return;

        if (!jingle)
        {
            caveClip = music.clip;
            caveTime = music.isPlaying ? music.time : 0f;
        }

        jingle = true;
        jingleHeard = false;
        music.loop = false;
        music.clip = clip;
        music.Play();
    }

    void Update()
    {
        if (!jingle || music == null)
            return;

        if (music.isPlaying)
        {
            jingleHeard = true;
            return;
        }

        if (!jingleHeard)
            return;

        jingle = false;
        if (caveClip == null)
            return;

        music.loop = true;
        music.clip = caveClip;
        music.Play();
        music.time = Mathf.Min(caveTime, caveClip.length);
    }
}