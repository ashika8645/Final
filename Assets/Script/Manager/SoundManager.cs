using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum SoundType
{
    BGM,
    Shoot,
    Explosion,
    Run,
    Walk,
    Reload,
    MainMenuBGM,
    Scene1BGM
}

[RequireComponent(typeof(AudioSource))]
public class SoundManager : MonoBehaviour
{
    [SerializeField] private SoundList[] soundList;
    [SerializeField] private int sfxPoolSize = 10;

    private static SoundManager Instance;

    private AudioSource bgmSource;
    private AudioSource[] sfxPool;

    // PlayerPrefs Keys
    private const string PREF_MASTER_VOLUME = "MasterVolume";
    private const string PREF_BGM_VOLUME = "BGMVolume";
    private const string PREF_SFX_VOLUME = "SFXVolume";

    public static float MasterVolume { get; private set; }
    public static float BGMVolume { get; private set; }
    public static float SFXVolume { get; private set; }

    // Initialize Singleton and Audio sources
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        MasterVolume = PlayerPrefs.GetFloat(PREF_MASTER_VOLUME, 1f);
        BGMVolume = PlayerPrefs.GetFloat(PREF_BGM_VOLUME, 1f);
        SFXVolume = PlayerPrefs.GetFloat(PREF_SFX_VOLUME, 1f);

        AudioListener.volume = MasterVolume;

        bgmSource = gameObject.AddComponent<AudioSource>();
        bgmSource.loop = true;
        bgmSource.playOnAwake = false;
        bgmSource.volume = BGMVolume;

        sfxPool = new AudioSource[sfxPoolSize];
        for (int i = 0; i < sfxPoolSize; i++)
        {
            GameObject sfxObj = new GameObject($"SFX_AudioSource_{i}");
            sfxObj.transform.SetParent(transform);

            AudioSource source = sfxObj.AddComponent<AudioSource>();
            source.playOnAwake = false;

            sfxPool[i] = source;
        }

        PlayMusicForScene();
    }

    // Subscribe to scene load event
    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    // Unsubscribe from scene load event
    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    // Handle scene loaded event
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        PlayMusicForScene();
    }


    // Play a sound by type (2D)
    public static void PlaySound(SoundType sound, Vector3? position = null)
    {
        if (Instance == null) return;
        PlaySoundRandom(sound, 1f, 1f, 1f, position);
    }

    // Play a sound with randomization and positioning
    public static void PlaySoundRandom(
        SoundType sound,
        float minPitch = 0.9f,
        float maxPitch = 1.1f,
        float volumeMultiplier = 1f,
        Vector3? position = null)
    {
        if (Instance == null) return;

        if ((int)sound >= Instance.soundList.Length) return;

        AudioClip[] clips = Instance.soundList[(int)sound].Sounds;
        if (clips == null || clips.Length == 0) return;

        AudioClip clip = clips[UnityEngine.Random.Range(0, clips.Length)];
        AudioSource source = Instance.GetAvailableSFXSource();

        if (source == null)
        {
            GameObject temp = new GameObject("TempSFX");
            temp.transform.SetParent(Instance.transform);
            source = temp.AddComponent<AudioSource>();
            source.playOnAwake = false;
            Instance.StartCoroutine(Instance.DestroyAfterPlay(source, clip.length));
        }

        source.clip = clip;
        source.volume = SFXVolume * volumeMultiplier;
        source.pitch = UnityEngine.Random.Range(minPitch, maxPitch);
        source.loop = false;

        if (position.HasValue)
        {
            source.transform.position = position.Value;
            source.spatialBlend = 1f;
            source.rolloffMode = AudioRolloffMode.Linear;
            source.minDistance = 2f;
            source.maxDistance = 20f;
        }
        else
        {
            source.spatialBlend = 0f;
            source.transform.localPosition = Vector3.zero;
        }

        source.Play();
    }

    // Get an available audio source from the pool
    private AudioSource GetAvailableSFXSource()
    {
        foreach (AudioSource src in sfxPool)
        {
            if (!src.isPlaying)
                return src;
        }
        return null;
    }

    // Destroy temporary audio source after playing
    private IEnumerator DestroyAfterPlay(AudioSource src, float duration)
    {
        yield return new WaitForSeconds(duration + 0.1f);
        if (src != null)
            Destroy(src.gameObject);
    }

    // Play background music based on the current scene
    public void PlayMusicForScene()
    {
        string sceneName = SceneManager.GetActiveScene().name;
        SoundType bgm = SoundType.BGM;

        if (sceneName == "MainMenu")
            bgm = SoundType.MainMenuBGM;
        else if (sceneName == "Map1")
            bgm = SoundType.Scene1BGM;

        PlayBGM(bgm);
    }

    // Play specific background music
    public static void PlayBGM(SoundType bgmType)
    {
        if (Instance == null) return;
        Instance.StartCoroutine(Instance.PlayBGMWithDelay(0.25f, bgmType));
    }

    // Coroutine to play BGM with a delay
    private IEnumerator PlayBGMWithDelay(float delay, SoundType bgmType)
    {
        yield return new WaitForSeconds(delay);

        if ((int)bgmType >= soundList.Length)
        {
            Debug.LogWarning($"SoundManager: Missing SoundType {bgmType}");
            yield break;
        }

        AudioClip[] clips = soundList[(int)bgmType].Sounds;
        if (clips == null || clips.Length == 0)
            yield break;

        AudioClip clip = clips[UnityEngine.Random.Range(0, clips.Length)];

        if (bgmSource.isPlaying && bgmSource.clip == clip)
            yield break;

        bgmSource.Stop(); 
        bgmSource.clip = clip;
        bgmSource.volume = BGMVolume;
        bgmSource.loop = true;
        bgmSource.Play();
    }

    // Pause background music
    public static void PauseBGM()
    {
        if (Instance == null) return;
        Instance.bgmSource.Pause();
    }

    // Unpause background music
    public static void UnPauseBGM()
    {
        if (Instance == null) return;
        Instance.bgmSource.UnPause();
    }

    // Stop background music
    public static void StopBGM()
    {
        if (Instance == null) return;
        Instance.bgmSource.Stop();
    }

    // Set master volume
    public static void SetMasterVolume(float volume)
    {
        MasterVolume = Mathf.Clamp01(volume);
        AudioListener.volume = MasterVolume;
        PlayerPrefs.SetFloat(PREF_MASTER_VOLUME, MasterVolume);
    }

    // Set BGM volume
    public static void SetBGMVolume(float volume)
    {
        BGMVolume = Mathf.Clamp01(volume);
        if (Instance != null)
            Instance.bgmSource.volume = BGMVolume;
        PlayerPrefs.SetFloat(PREF_BGM_VOLUME, BGMVolume);
    }

    // Set SFX volume
    public static void SetSFXVolume(float volume)
    {
        SFXVolume = Mathf.Clamp01(volume);
        PlayerPrefs.SetFloat(PREF_SFX_VOLUME, SFXVolume);
    }
}

[Serializable]
public struct SoundList
{
    [SerializeField] private string name;
    [SerializeField] private AudioClip[] sounds;

    public AudioClip[] Sounds => sounds;
}
