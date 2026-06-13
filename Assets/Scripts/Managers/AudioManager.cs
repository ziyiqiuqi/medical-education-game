using UnityEngine;

/// <summary>
/// 音频管理器 - 处理游戏中的音效和背景音乐
/// </summary>
public class AudioManager : MonoBehaviour
{
    private static AudioManager _instance;
    
    public static AudioManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<AudioManager>();
                if (_instance == null)
                {
                    GameObject audioManagerObject = new GameObject("AudioManager");
                    _instance = audioManagerObject.AddComponent<AudioManager>();
                }
            }
            return _instance;
        }
    }

    [SerializeField] private AudioSource backgroundMusicSource;
    [SerializeField] private AudioSource sfxSource;
    
    [SerializeField] private AudioClip matchSuccessClip;
    [SerializeField] private AudioClip matchFailClip;
    [SerializeField] private AudioClip levelCompleteClip;
    [SerializeField] private AudioClip gameOverClip;

    [SerializeField] private float masterVolume = 1f;
    [SerializeField] private float musicVolume = 0.7f;
    [SerializeField] private float sfxVolume = 1f;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        ApplyVolume();
    }

    /// <summary>
    /// 播放匹配成功音效
    /// </summary>
    public void PlayMatchSuccess()
    {
        PlaySFX(matchSuccessClip);
    }

    /// <summary>
    /// 播放匹配失败音效
    /// </summary>
    public void PlayMatchFail()
    {
        PlaySFX(matchFailClip);
    }

    /// <summary>
    /// 播放关卡完成音效
    /// </summary>
    public void PlayLevelComplete()
    {
        PlaySFX(levelCompleteClip);
    }

    /// <summary>
    /// 播放游戏结束音效
    /// </summary>
    public void PlayGameOver()
    {
        PlaySFX(gameOverClip);
    }

    /// <summary>
    /// 播放音效
    /// </summary>
    private void PlaySFX(AudioClip clip)
    {
        if (sfxSource != null && clip != null)
        {
            sfxSource.PlayOneShot(clip, sfxVolume * masterVolume);
        }
    }

    /// <summary>
    /// 播放背景音乐
    /// </summary>
    public void PlayBackgroundMusic(AudioClip clip, bool loop = true)
    {
        if (backgroundMusicSource != null && clip != null)
        {
            backgroundMusicSource.clip = clip;
            backgroundMusicSource.loop = loop;
            backgroundMusicSource.volume = musicVolume * masterVolume;
            backgroundMusicSource.Play();
        }
    }

    /// <summary>
    /// 停止背景音乐
    /// </summary>
    public void StopBackgroundMusic()
    {
        if (backgroundMusicSource != null)
        {
            backgroundMusicSource.Stop();
        }
    }

    /// <summary>
    /// 应用音量设置
    /// </summary>
    private void ApplyVolume()
    {
        if (backgroundMusicSource != null)
            backgroundMusicSource.volume = musicVolume * masterVolume;
        
        if (sfxSource != null)
            sfxSource.volume = sfxVolume * masterVolume;
    }

    /// <summary>
    /// 设置音量
    /// </summary>
    public void SetMasterVolume(float volume)
    {
        masterVolume = Mathf.Clamp01(volume);
        ApplyVolume();
    }

    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);
        ApplyVolume();
    }

    public void SetSFXVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
        ApplyVolume();
    }
}
