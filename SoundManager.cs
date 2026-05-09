using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;

    [Header("Background Music")]
    public AudioClip menuMusic;
    public AudioClip forestMusic;
    public AudioClip neighbourhoodMusic;
    public AudioClip homeStretchMusic;

    [Header("Sound Effects")]
    public AudioClip collectSound;
    public AudioClip levelUpSound;

    [Header("Volume")]
    [Range(0f, 1f)] public float musicVolume = 0.5f;
    [Range(0f, 1f)] public float sfxVolume = 1f;

    private AudioSource musicSource;
    private AudioSource sfxSource;
    private AudioClip currentMusic;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // Create two audio sources on this object
        // One for music, one for SFX
        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.loop = true;
        musicSource.volume = musicVolume;

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.loop = false;
        sfxSource.volume = sfxVolume;
    }

    void Start()
    {
        PlayMenuMusic();
    }

    // -----------------------------------------------
    // Music Methods
    // -----------------------------------------------
    public void PlayMenuMusic()
    {
        PlayMusic(menuMusic);
    }

    public void PlayMusicForEnvironment(int environmentIndex)
    {
        switch (environmentIndex)
        {
            case 0: PlayMusic(forestMusic); break;
            case 1: PlayMusic(forestMusic); break;        // no park track, reuse forest
            case 2: PlayMusic(neighbourhoodMusic); break;
            case 3: PlayMusic(homeStretchMusic); break;
            default: PlayMusic(forestMusic); break;
        }
    }

    void PlayMusic(AudioClip clip)
    {
        if (clip == null) return;
        if (clip == currentMusic && musicSource.isPlaying) return;

        currentMusic = clip;
        musicSource.Stop();
        musicSource.clip = clip;
        musicSource.Play();
        Debug.Log("Now playing: " + clip.name);
    }

    public void StopMusic()
    {
        musicSource.Stop();
        currentMusic = null;
    }

    // -----------------------------------------------
    // SFX Methods
    // -----------------------------------------------
    public void PlayCollect()
    {
        PlaySFX(collectSound);
    }

    public void PlayLevelUp()
    {
        PlaySFX(levelUpSound);
    }

    void PlaySFX(AudioClip clip)
    {
        if (clip == null) return;
        sfxSource.PlayOneShot(clip, sfxVolume);
    }

    // -----------------------------------------------
    // Volume Control
    // -----------------------------------------------
    public void SetMusicVolume(float volume)
    {
        musicVolume = volume;
        musicSource.volume = volume;
    }

    public void SetSFXVolume(float volume)
    {
        sfxVolume = volume;
        sfxSource.volume = volume;
    }
}