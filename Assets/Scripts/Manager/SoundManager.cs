using System;
using System.Collections.Generic;
using UnityEngine;
using static SoundType;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    [Serializable]
    public struct SeEntry
    {
        public SeType type;
        public AudioClip clip;
    }

    [Header("AudioSource 参照")]
    [SerializeField] private AudioSource bgmSource;
    [SerializeField] private AudioSource seSource;

    [Header("SE 登録リスト")]
    [SerializeField] private List<SeEntry> seEntries = new List<SeEntry>();

    [Header("初期音量（0.0 〜 1.0）")]
    [Range(0f, 1f)][SerializeField] private float defaultMasterVolume = 1f;
    [Range(0f, 1f)][SerializeField] private float defaultBgmVolume = 0.8f;
    [Range(0f, 1f)][SerializeField] private float defaultSeVolume = 0.8f;

    private const string MasterKey = "Vol_Master";
    private const string BgmKey = "Vol_BGM";
    private const string SeKey = "Vol_SE";

    private Dictionary<SeType, AudioClip> seDictionary = new Dictionary<SeType, AudioClip>();

    public float MasterVolume { get; private set; }
    public float BgmVolume { get; private set; }
    public float SeVolume { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            EnsureAudioSources();
            BuildSeDictionary();
            LoadVolumes();
            ApplyVolumes();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void BuildSeDictionary()
    {
        seDictionary.Clear();
        foreach (var entry in seEntries)
        {
            if (entry.clip != null && !seDictionary.ContainsKey(entry.type))
            {
                seDictionary.Add(entry.type, entry.clip);
            }
        }
    }

    private void EnsureAudioSources()
    {
        if (bgmSource == null)
        {
            GameObject bgmObj = new GameObject("BGM_Source");
            bgmObj.transform.SetParent(transform);
            bgmSource = bgmObj.AddComponent<AudioSource>();
            bgmSource.loop = true;
            bgmSource.playOnAwake = false;
        }

        if (seSource == null)
        {
            GameObject seObj = new GameObject("SE_Source");
            seObj.transform.SetParent(transform);
            seSource = seObj.AddComponent<AudioSource>();
            seSource.loop = false;
            seSource.playOnAwake = false;
        }
    }

    private void LoadVolumes()
    {
        MasterVolume = PlayerPrefs.GetFloat(MasterKey, defaultMasterVolume);
        BgmVolume = PlayerPrefs.GetFloat(BgmKey, defaultBgmVolume);
        SeVolume = PlayerPrefs.GetFloat(SeKey, defaultSeVolume);
    }

    private void ApplyVolumes()
    {
        AudioListener.volume = Mathf.Clamp01(MasterVolume);

        if (bgmSource != null)
        {
            bgmSource.volume = Mathf.Clamp01(BgmVolume);
        }

        if (seSource != null)
        {
            seSource.volume = Mathf.Clamp01(SeVolume);
        }
    }

    public void SetMasterVolume(float value)
    {
        MasterVolume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(MasterKey, MasterVolume);
        ApplyVolumes();
    }

    public void SetBgmVolume(float value)
    {
        BgmVolume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(BgmKey, BgmVolume);
        ApplyVolumes();
    }

    public void SetSeVolume(float value)
    {
        SeVolume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(SeKey, SeVolume);
        ApplyVolumes();
    }

    public void PlayBGM(AudioClip clip, bool loop = true)
    {
        if (bgmSource == null || clip == null) return;

        if (bgmSource.clip == clip && bgmSource.isPlaying)
        {
            bgmSource.loop = loop;
            return;
        }

        bgmSource.clip = clip;
        bgmSource.loop = loop;
        bgmSource.Play();
    }

    public void StopBGM()
    {
        if (bgmSource != null)
        {
            bgmSource.Stop();
        }
    }

    /// <summary>
    /// enum 指定でSEを再生する
    /// </summary>
    public void PlaySE(SeType type, float volumeScale = 1f)
    {
        if (seSource == null) return;

        if (seDictionary.TryGetValue(type, out AudioClip clip) && clip != null)
        {
            seSource.PlayOneShot(clip, Mathf.Clamp01(volumeScale));
        }
        else
        {
            Debug.LogWarning($"SE '{type}' の AudioClip が SoundManager に登録されていません。");
        }
    }

    /// <summary>
    /// AudioClip を直接渡してSEを再生したい場合用
    /// </summary>
    public void PlaySE(AudioClip clip, float volumeScale = 1f)
    {
        if (seSource != null && clip != null)
        {
            seSource.PlayOneShot(clip, Mathf.Clamp01(volumeScale));
        }
    }
}