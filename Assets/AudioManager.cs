using UnityEngine;
using System.Collections.Generic;

public class AudioManager : MonoBehaviour
{
    [Header("Audio Sources")]
    public AudioSource musicSource;
    public AudioSource sfxSource;
    public AudioSource ambientSource;
    
    [Header("Background Music")]
    public AudioClip mainMenuMusic;
    public AudioClip level1Music;
    public AudioClip level2Music;
    public float musicVolume = 0.5f;
    public bool loopMusic = true;
    
    [Header("Sound Effects")]
    public AudioClip coinCollectSound;
    public AudioClip oxygenBubbleSound;
    public AudioClip playerJumpSound;
    public AudioClip playerLandSound;
    public AudioClip sharkAttackSound;
    public AudioClip dolphinSwimSound;
    public AudioClip doorOpenSound;
    public AudioClip victorySound;
    public float sfxVolume = 0.7f;
    
    [Header("Ambient Sounds")]
    public AudioClip underwaterAmbience;
    public AudioClip waterSplashSound;
    public AudioClip bubblePopSound;
    public float ambientVolume = 0.3f;
    
    [Header("Audio Settings")]
    public bool enableAudio = true;
    public float masterVolume = 1f;
    public bool muteMusic = false;
    public bool muteSFX = false;
    public bool muteAmbient = false;
    
    private static AudioManager instance;
    private Dictionary<string, AudioClip> audioClips = new Dictionary<string, AudioClip>();
    
    public static AudioManager Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindObjectOfType<AudioManager>();
                if (instance == null)
                {
                    GameObject go = new GameObject("AudioManager");
                    instance = go.AddComponent<AudioManager>();
                    DontDestroyOnLoad(go);
                }
            }
            return instance;
        }
    }
    
    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            SetupAudioSources();
            LoadAudioClips();
        }
        else if (instance != this)
        {
            Destroy(gameObject);
        }
    }
    
    void SetupAudioSources()
    {
        // Create music source
        if (musicSource == null)
        {
            GameObject musicGO = new GameObject("MusicSource");
            musicGO.transform.SetParent(transform);
            musicSource = musicGO.AddComponent<AudioSource>();
            musicSource.loop = true;
            musicSource.volume = musicVolume;
        }
        
        // Create SFX source
        if (sfxSource == null)
        {
            GameObject sfxGO = new GameObject("SFXSource");
            sfxGO.transform.SetParent(transform);
            sfxSource = sfxGO.AddComponent<AudioSource>();
            sfxSource.volume = sfxVolume;
        }
        
        // Create ambient source
        if (ambientSource == null)
        {
            GameObject ambientGO = new GameObject("AmbientSource");
            ambientGO.transform.SetParent(transform);
            ambientSource = ambientGO.AddComponent<AudioSource>();
            ambientSource.loop = true;
            ambientSource.volume = ambientVolume;
        }
    }
    
    void LoadAudioClips()
    {
        // Load all audio clips into dictionary for easy access
        if (mainMenuMusic != null) audioClips["MainMenuMusic"] = mainMenuMusic;
        if (level1Music != null) audioClips["Level1Music"] = level1Music;
        if (level2Music != null) audioClips["Level2Music"] = level2Music;
        if (coinCollectSound != null) audioClips["CoinCollect"] = coinCollectSound;
        if (oxygenBubbleSound != null) audioClips["OxygenBubble"] = oxygenBubbleSound;
        if (playerJumpSound != null) audioClips["PlayerJump"] = playerJumpSound;
        if (playerLandSound != null) audioClips["PlayerLand"] = playerLandSound;
        if (sharkAttackSound != null) audioClips["SharkAttack"] = sharkAttackSound;
        if (dolphinSwimSound != null) audioClips["DolphinSwim"] = dolphinSwimSound;
        if (doorOpenSound != null) audioClips["DoorOpen"] = doorOpenSound;
        if (victorySound != null) audioClips["Victory"] = victorySound;
        if (underwaterAmbience != null) audioClips["UnderwaterAmbience"] = underwaterAmbience;
        if (waterSplashSound != null) audioClips["WaterSplash"] = waterSplashSound;
        if (bubblePopSound != null) audioClips["BubblePop"] = bubblePopSound;
    }
    
    // Music Methods
    public void PlayMusic(string musicName)
    {
        Debug.Log($"PlayMusic called with: {musicName}");
        Debug.Log($"Audio enabled: {enableAudio}, Music muted: {muteMusic}");
        
        if (!enableAudio || muteMusic) 
        {
            Debug.Log("Audio disabled or music muted, returning");
            return;
        }
        
        AudioClip clip = GetAudioClip(musicName);
        if (clip != null)
        {
            if (musicSource == null)
            {
                Debug.LogError("Music source is null!");
                return;
            }
            
            musicSource.clip = clip;
            musicSource.Play();
            Debug.Log($"Playing music: {musicName}");
        }
        else
        {
            Debug.LogWarning($"Audio clip not found: {musicName}");
        }
    }
    
    public void StopMusic()
    {
        musicSource.Stop();
        Debug.Log("Music stopped");
    }
    
    public void PauseMusic()
    {
        musicSource.Pause();
        Debug.Log("Music paused");
    }
    
    public void ResumeMusic()
    {
        musicSource.UnPause();
        Debug.Log("Music resumed");
    }
    
    // Sound Effect Methods
    public void PlaySFX(string sfxName)
    {
        if (!enableAudio || muteSFX) return;
        
        AudioClip clip = GetAudioClip(sfxName);
        if (clip != null)
        {
            sfxSource.PlayOneShot(clip);
            Debug.Log($"Playing SFX: {sfxName}");
        }
    }
    
    public void PlaySFXAtPosition(string sfxName, Vector3 position)
    {
        if (!enableAudio || muteSFX) return;
        
        AudioClip clip = GetAudioClip(sfxName);
        if (clip != null)
        {
            AudioSource.PlayClipAtPoint(clip, position, sfxVolume * masterVolume);
            Debug.Log($"Playing SFX at position: {sfxName}");
        }
    }
    
    // Ambient Methods
    public void PlayAmbient(string ambientName)
    {
        if (!enableAudio || muteAmbient) return;
        
        AudioClip clip = GetAudioClip(ambientName);
        if (clip != null)
        {
            ambientSource.clip = clip;
            ambientSource.Play();
            Debug.Log($"Playing ambient: {ambientName}");
        }
    }
    
    public void StopAmbient()
    {
        ambientSource.Stop();
        Debug.Log("Ambient stopped");
    }
    
    // Volume Control Methods
    public void SetMasterVolume(float volume)
    {
        masterVolume = Mathf.Clamp01(volume);
        UpdateAllVolumes();
        Debug.Log($"Master volume set to: {masterVolume}");
    }
    
    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);
        if (musicSource != null)
        {
            musicSource.volume = musicVolume * masterVolume;
        }
        Debug.Log($"Music volume set to: {musicVolume}");
    }
    
    public void SetSFXVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
        if (sfxSource != null)
        {
            sfxSource.volume = sfxVolume * masterVolume;
        }
        Debug.Log($"SFX volume set to: {sfxVolume}");
    }
    
    public void SetAmbientVolume(float volume)
    {
        ambientVolume = Mathf.Clamp01(volume);
        if (ambientSource != null)
        {
            ambientSource.volume = ambientVolume * masterVolume;
        }
        Debug.Log($"Ambient volume set to: {ambientVolume}");
    }
    
    // Mute Methods
    public void ToggleMusicMute()
    {
        muteMusic = !muteMusic;
        musicSource.mute = muteMusic;
        Debug.Log($"Music mute: {muteMusic}");
    }
    
    public void ToggleSFXMute()
    {
        muteSFX = !muteSFX;
        sfxSource.mute = muteSFX;
        Debug.Log($"SFX mute: {muteSFX}");
    }
    
    public void ToggleAmbientMute()
    {
        muteAmbient = !muteAmbient;
        ambientSource.mute = muteAmbient;
        Debug.Log($"Ambient mute: {muteAmbient}");
    }
    
    // Helper Methods
    private AudioClip GetAudioClip(string clipName)
    {
        if (audioClips.ContainsKey(clipName))
        {
            return audioClips[clipName];
        }
        Debug.LogWarning($"Audio clip not found: {clipName}");
        return null;
    }
    
    private void UpdateAllVolumes()
    {
        if (musicSource != null) musicSource.volume = musicVolume * masterVolume;
        if (sfxSource != null) sfxSource.volume = sfxVolume * masterVolume;
        if (ambientSource != null) ambientSource.volume = ambientVolume * masterVolume;
    }
    
    // Scene-specific audio setup
    public void SetupLevelAudio(string levelName)
    {
        switch (levelName.ToLower())
        {
            case "level1":
                PlayMusic("Level1Music");
                PlayAmbient("UnderwaterAmbience");
                break;
            case "level2":
                PlayMusic("Level2Music");
                PlayAmbient("UnderwaterAmbience");
                break;
            case "mainmenu":
                PlayMusic("MainMenuMusic");
                StopAmbient();
                break;
            default:
                Debug.Log($"No specific audio setup for level: {levelName}");
                break;
        }
    }
    
    // Context menu methods for testing
    [ContextMenu("Test Coin Collect Sound")]
    public void TestCoinSound()
    {
        PlaySFX("CoinCollect");
    }
    
    [ContextMenu("Test Player Jump Sound")]
    public void TestJumpSound()
    {
        PlaySFX("PlayerJump");
    }
    
    [ContextMenu("Test Victory Sound")]
    public void TestVictorySound()
    {
        PlaySFX("Victory");
    }
}
