using UnityEngine;

/// <summary>
/// Central audio manager that plays game sound effects.
/// </summary>
public class SoundManager : MonoBehaviour
{
    private static SoundManager instance;
    public static SoundManager Instance
    {
        get
        {
            if (instance == null) instance = UnityEngine.Object.FindAnyObjectByType<SoundManager>();
            return instance;
        }
    }

    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource introSource;
    [SerializeField] private AudioSource blipSource;
    [SerializeField] private AudioSource bgmSource;

    private AudioClip jumpClip;
    private AudioClip keyClip;
    private AudioClip buttonClip;
    private AudioClip portalSpawnClip;
    private AudioClip portalEnterClip;
    private AudioClip hurtClip;
    private AudioClip tickClip;
    private AudioClip gameOverClip;
    private AudioClip victoryClip;
    private AudioClip introJingleClip;
    private AudioClip pressEnterClip;
    private AudioClip textBlipClip;
    private AudioClip alarmUrgentClip;
    private AudioClip timeExplosionClip;
    private readonly AudioClip[] chamberBgmClips = new AudioClip[7];

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;

        if (sfxSource == null)
        {
            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.playOnAwake = false;
        }

        if (introSource == null)
        {
            introSource = gameObject.AddComponent<AudioSource>();
            introSource.playOnAwake = false;
        }

        if (blipSource == null)
        {
            blipSource = gameObject.AddComponent<AudioSource>();
            blipSource.playOnAwake = false;
        }

        if (bgmSource == null)
        {
            bgmSource = gameObject.AddComponent<AudioSource>();
            bgmSource.playOnAwake = false;
            bgmSource.loop = true;
            bgmSource.volume = 0.50f;
        }

        LoadAudioClips();
    }

    private void LoadAudioClips()
    {
        jumpClip = Resources.Load<AudioClip>("Audio/SFX/sfx_jump") ?? LoadDirect("Assets/Audio/SFX/sfx_jump.wav");
        keyClip = Resources.Load<AudioClip>("Audio/SFX/sfx_key_pickup") ?? LoadDirect("Assets/Audio/SFX/sfx_key_pickup.wav");
        buttonClip = Resources.Load<AudioClip>("Audio/SFX/sfx_button_press") ?? LoadDirect("Assets/Audio/SFX/sfx_button_press.wav");
        portalSpawnClip = Resources.Load<AudioClip>("Audio/SFX/sfx_portal_spawn") ?? LoadDirect("Assets/Audio/SFX/sfx_portal_spawn.wav");
        portalEnterClip = Resources.Load<AudioClip>("Audio/SFX/sfx_portal_enter") ?? LoadDirect("Assets/Audio/SFX/sfx_portal_enter.wav");
        hurtClip = Resources.Load<AudioClip>("Audio/SFX/sfx_player_hurt") ?? LoadDirect("Assets/Audio/SFX/sfx_player_hurt.wav");
        tickClip = Resources.Load<AudioClip>("Audio/SFX/sfx_timer_tick") ?? LoadDirect("Assets/Audio/SFX/sfx_timer_tick.wav");
        gameOverClip = Resources.Load<AudioClip>("Audio/SFX/sfx_game_over") ?? LoadDirect("Assets/Audio/SFX/sfx_game_over.wav");
        victoryClip = Resources.Load<AudioClip>("Audio/SFX/sfx_victory") ?? LoadDirect("Assets/Audio/SFX/sfx_victory.wav");
        introJingleClip = Resources.Load<AudioClip>("Audio/SFX/sfx_intro_jingle") ?? LoadDirect("Assets/Audio/SFX/sfx_intro_jingle.wav");
        pressEnterClip = Resources.Load<AudioClip>("Audio/SFX/sfx_press_enter") ?? LoadDirect("Assets/Audio/SFX/sfx_press_enter.wav");
        textBlipClip = Resources.Load<AudioClip>("Audio/SFX/sfx_text_blip") ?? LoadDirect("Assets/Audio/SFX/sfx_text_blip.wav");
        alarmUrgentClip = Resources.Load<AudioClip>("Audio/SFX/sfx_alarm_urgent") ?? LoadDirect("Assets/Audio/SFX/sfx_alarm_urgent.wav");
        timeExplosionClip = Resources.Load<AudioClip>("Audio/SFX/sfx_time_explosion") ?? LoadDirect("Assets/Audio/SFX/sfx_time_explosion.wav");

        for (int i = 0; i < 7; i++)
        {
            int num = i + 1;
            chamberBgmClips[i] = Resources.Load<AudioClip>($"Audio/Music/bgm_chamber_{num}")
                ?? LoadDirect($"Assets/Audio/Music/bgm_chamber_{num}.wav");
        }
    }

    private AudioClip LoadDirect(string path)
    {
#if UNITY_EDITOR
        return UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>(path);
#else
        return null;
#endif
    }

    public void PlayJump() => PlayClip(jumpClip);
    public void PlayKeyPickup() => PlayClip(keyClip);
    public void PlayButtonPress() => PlayClip(buttonClip);
    public void PlayPortalSpawn() => PlayClip(portalSpawnClip);
    public void PlayPortalEnter() => PlayClip(portalEnterClip);
    public void PlayHurt() => PlayClip(hurtClip);
    public void PlayTimerTick() => PlayClip(tickClip);
    public void PlayGameOver() => PlayClip(gameOverClip);
    public void PlayVictory() => PlayClip(victoryClip);
    public void PlayPressEnter() => PlayClip(pressEnterClip);
    public void PlayAlarmUrgent() => PlayClip(alarmUrgentClip ?? tickClip);
    public void PlayTimeExplosion() => PlayClip(timeExplosionClip ?? hurtClip);

    public void PlayChamberMusic(int chamberIndex)
    {
        if (bgmSource == null) return;
        int idx = Mathf.Clamp(chamberIndex - 1, 0, chamberBgmClips.Length - 1);
        AudioClip clip = chamberBgmClips[idx];
        if (clip == null) return;

        bgmSource.pitch = 1f;
        bgmSource.volume = 0.50f;
        if (bgmSource.clip == clip && bgmSource.isPlaying) return;

        bgmSource.clip = clip;
        bgmSource.Play();
    }

    public void StopChamberMusic()
    {
        if (bgmSource != null)
        {
            bgmSource.Stop();
            bgmSource.pitch = 1f;
        }
    }

    public void SetChamberMusicPaused(bool paused)
    {
        if (bgmSource == null) return;
        if (paused) bgmSource.Pause();
        else bgmSource.UnPause();
    }

    public void UpdateMusicUrgency(bool timerActive, float timeRemaining)
    {
        if (bgmSource == null) return;
        if (timerActive && timeRemaining > 0f && timeRemaining <= 10f)
        {
            float urgency = Mathf.Clamp01(1f - (timeRemaining / 10f));
            bgmSource.pitch = Mathf.Lerp(1.0f, 1.45f, urgency);
        }
        else
        {
            bgmSource.pitch = 1.0f;
        }
    }

    public void PlayTextBlip(float pitchMultiplier = 1f)
    {
        if (textBlipClip != null && blipSource != null)
        {
            blipSource.pitch = pitchMultiplier;
            blipSource.PlayOneShot(textBlipClip);
        }
    }

    public void PlayIntroJingle()
    {
        if (introJingleClip != null && introSource != null)
        {
            introSource.Stop();
            introSource.clip = introJingleClip;
            introSource.volume = 0.85f;
            introSource.Play();
        }
    }

    public void StopIntroAudio()
    {
        if (introSource != null && introSource.isPlaying)
        {
            introSource.Stop();
        }
    }

    private void PlayClip(AudioClip clip)
    {
        if (clip != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }
}
