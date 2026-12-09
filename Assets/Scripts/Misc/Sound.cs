using System;
using UnityEngine;

public class Sound : MonoBehaviour
{
    public static Sound instance;
    public event Action JingleEnded;
    AudioSource source;
    AudioSource music;
    AudioClip caveClip;
    float caveTime;
    bool jingle;
    bool jingleHeard;
    bool bossTrack;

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
        bossTrack = false;
        music.loop = true;
        music.clip = clip;
        music.Play();
    }

    // Música de una pelea, en loop, en la misma fuente. La primera vez recuerda la cueva.
    // EndBoss la devuelve. Otra llamada cambia el tema sin olvidar esa cueva.
    public void PlayBoss(AudioClip clip)
    {
        if (clip == null || music == null)
            return;

        if (!bossTrack && !jingle)
        {
            caveClip = music.clip;
            caveTime = music.isPlaying ? music.time : 0f;
        }

        jingle = false;
        bossTrack = true;
        music.loop = true;
        music.clip = clip;
        music.Play();
    }

    public void EndBoss()
    {
        if (!bossTrack || music == null)
            return;

        bossTrack = false;
        if (caveClip == null)
            return;

        music.loop = true;
        music.clip = caveClip;
        music.Play();
        if (caveClip.length > 0.05f)
            music.time = Mathf.Min(caveTime, caveClip.length - 0.05f);
    }

    // Corta la música y no devuelve la cueva. El final de Octava se queda en silencio.
    public void StopMusic()
    {
        jingle = false;
        bossTrack = false;
        if (music == null)
            return;

        music.Stop();
    }

    // Fanfarria en la misma fuente. No hace loop: al acabar avisa y vuelve la cueva donde iba.
    public bool PlayJingle(AudioClip clip)
    {
        if (clip == null || music == null)
            return false;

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
        return true;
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
        JingleEnded?.Invoke();
        if (caveClip == null)
            return;

        music.loop = true;
        music.clip = caveClip;
        music.Play();
        music.time = Mathf.Min(caveTime, caveClip.length);
    }
}