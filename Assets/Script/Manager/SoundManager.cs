using System;
using System.Collections;
using UnityEngine;

public enum SoundType
{
    BGM,
    Shoot,
    Explosion,
    Run,
    Walk,
    Reload
}

[RequireComponent(typeof(AudioSource))]
public class SoundManager : MonoBehaviour
{
    [SerializeField] private SoundList[] soundList;
    [SerializeField] private int sfxPoolSize = 10;

    private static SoundManager Instance;

    private AudioSource bgmSource;
    private AudioSource[] sfxPool;

    private static float bgmVolume = 1f;
    private static float sfxVolume = 1f;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        // BGM source
        bgmSource = gameObject.AddComponent<AudioSource>();
        bgmSource.loop = true;

        // SFX pool
        sfxPool = new AudioSource[sfxPoolSize];
        for (int i = 0; i < sfxPoolSize; i++)
        {
            GameObject sfxObj = new GameObject($"SFX_AudioSource_{i}");
            sfxObj.transform.SetParent(transform);
            AudioSource source = sfxObj.AddComponent<AudioSource>();
            source.playOnAwake = false;
            sfxPool[i] = source;
        }
    }

    // ====== PLAY SFX ======
    public static void PlaySound(SoundType sound)
    {
        if (Instance == null) return;
        PlaySoundRandom(sound, 1f, 1f);
    }

    public static void PlaySoundRandom(SoundType sound, float minPitch = 0.9f, float maxPitch = 1.1f, float volume = 1f)
    {
        if (Instance == null) return;

        AudioClip[] clips = Instance.soundList[(int)sound].Sounds;
        if (clips == null || clips.Length == 0) return;

        AudioClip randomClip = clips[UnityEngine.Random.Range(0, clips.Length)];
        AudioSource source = Instance.GetAvailableSFXSource();

        if (source == null)
        {
            // Create temporary AudioSource if pool is full
            GameObject temp = new GameObject("TempSFX");
            temp.transform.SetParent(Instance.transform);
            source = temp.AddComponent<AudioSource>();
            source.playOnAwake = false;
            Instance.StartCoroutine(Instance.DestroyAfterPlay(source, randomClip.length));
        }

        source.clip = randomClip;
        source.volume = sfxVolume * volume;
        source.pitch = UnityEngine.Random.Range(minPitch, maxPitch);
        source.loop = false;
        source.Play();
    }

    // Lấy AudioSource trống trong pool
    private AudioSource GetAvailableSFXSource()
    {
        foreach (AudioSource src in sfxPool)
        {
            if (!src.isPlaying)
            {
                return src;
            }
        }
        return null; // nếu không có trống
    }

    private IEnumerator DestroyAfterPlay(AudioSource src, float duration)
    {
        yield return new WaitForSeconds(duration + 0.1f);
        if (src != null) Destroy(src.gameObject);
    }

    // ====== PLAY BGM ======
    public static void PlayBGM()
    {
        if (Instance == null) return;
        Instance.StartCoroutine(Instance.PlayBGMWithDelay(0.25f));
    }

    private IEnumerator PlayBGMWithDelay(float delay)
    {
        yield return new WaitForSeconds(delay);

        AudioClip[] clips = soundList[(int)SoundType.BGM].Sounds;
        if (clips == null || clips.Length == 0)
        {
            Debug.LogWarning("No BGM clips found in SoundManager!");
            yield break;
        }

        AudioClip randomClip = clips[UnityEngine.Random.Range(0, clips.Length)];
        bgmSource.clip = randomClip;
        bgmSource.volume = bgmVolume;
        bgmSource.loop = true;
        bgmSource.Play();
    }

    public static void PauseBGM()
    {
        if (Instance == null) return;
        Instance.bgmSource.Pause();
    }

    public static void UnPauseBGM()
    {
        if (Instance == null) return;
        Instance.bgmSource.UnPause();
    }

    public static void StopBGM()
    {
        if (Instance == null) return;
        Instance.bgmSource.Stop();
    }

    public static void SetBGMVolume(float volume)
    {
        bgmVolume = Mathf.Clamp01(volume);
        if (Instance != null)
            Instance.bgmSource.volume = bgmVolume;
    }

    public static void SetSFXVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
    }
}

[Serializable]
public struct SoundList
{
    public AudioClip[] Sounds { get => sounds; }
    [SerializeField] private string name;
    [SerializeField] private AudioClip[] sounds;
}
