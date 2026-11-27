using System;
using UnityEngine;

public enum GamePlayState
{
    Intro,
    TitleInstructions,
    Playing,
    Transitioning,
    GameOver,
    Victory
}

/// <summary>
/// Single source of truth for the game state, score, chamber progression, and timer.
/// Implements GDD scoring, attempt reversion on damage, and chamber transitions.
/// </summary>
public class GameManager : MonoBehaviour
{
    private static GameManager instance;
    public static GameManager Instance
    {
        get
        {
            if (instance == null) instance = UnityEngine.Object.FindAnyObjectByType<GameManager>();
            return instance;
        }
    }

    public event Action OnStateChanged;
    public event Action<int> OnChamberChanged;

    [SerializeField] private int currentChamber = 1;
    [SerializeField] private int score = 0;
    [SerializeField] private int chamberStartScore = 0;
    [SerializeField] private float levelTimer = 0f;
    [SerializeField] private bool timerActive = false;
    [SerializeField] private int requiredButtons = 1;
    [SerializeField] private int activatedButtons = 0;
    [SerializeField] private int requiredKeys = 0;
    [SerializeField] private int collectedKeys = 0;
    [SerializeField] private GamePlayState state = GamePlayState.Intro;

    private float tickTimer = 0f;

    public int CurrentChamber => currentChamber;
    public int Score => score;
    public float LevelTimer => levelTimer;
    public bool TimerActive => timerActive;
    public int RequiredButtons => requiredButtons;
    public int ActivatedButtons => activatedButtons;
    public int RequiredKeys => requiredKeys;
    public int CollectedKeys => collectedKeys;
    public GamePlayState State => state;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
    }

    private void Update()
    {
        if (state != GamePlayState.Playing) return;

        if (timerActive && levelTimer > 0f)
        {
            levelTimer -= Time.deltaTime;
            tickTimer += Time.deltaTime;

            SoundManager.Instance?.UpdateMusicUrgency(true, levelTimer);

            if (levelTimer <= 10f)
            {
                float alarmInterval = Mathf.Lerp(0.95f, 0.35f, 1f - (levelTimer / 10f));
                if (tickTimer >= alarmInterval)
                {
                    tickTimer = 0f;
                    SoundManager.Instance?.PlayAlarmUrgent();
                }
            }

            if (levelTimer <= 0f)
            {
                levelTimer = 0f;
                OnTimerExpired();
            }
        }
        else
        {
            SoundManager.Instance?.UpdateMusicUrgency(false, 0f);
        }
    }

    public void SetupChamber(int chamberIndex, int buttonsReq, int keysReq, float timeLimit)
    {
        currentChamber = chamberIndex;
        chamberStartScore = score;
        requiredButtons = buttonsReq;
        activatedButtons = 0;
        requiredKeys = keysReq;
        collectedKeys = 0;
        levelTimer = timeLimit;
        timerActive = timeLimit > 0f;
        tickTimer = 0f;
        state = GamePlayState.Playing;

        OnChamberChanged?.Invoke(currentChamber);
        OnStateChanged?.Invoke();
    }

    public void RegisterButtonActivated()
    {
        activatedButtons++;
        AddScore(25);
        CheckPortalCondition();
        OnStateChanged?.Invoke();
    }

    public void RegisterKeyCollected()
    {
        collectedKeys++;
        AddScore(100);
        CheckPortalCondition();
        OnStateChanged?.Invoke();
    }

    public bool AreRequirementsMet()
    {
        return activatedButtons >= requiredButtons && collectedKeys >= requiredKeys;
    }

    private void CheckPortalCondition()
    {
        if (AreRequirementsMet())
        {
            DescentPortal.ActivateCurrentPortal();
        }
    }

    public void AddScore(int amount)
    {
        score = Mathf.Max(0, score + amount);
        OnStateChanged?.Invoke();
    }

    public void OnPlayerDamaged()
    {
        // Revert attempt points and deduct 50 points per GDD 2.2 & 2.3
        score = Mathf.Max(0, chamberStartScore - 50);
        chamberStartScore = score;
        activatedButtons = 0;
        collectedKeys = 0;

        if (timerActive)
        {
            levelTimer = GetChamberTimeLimit(currentChamber);
        }

        GameBootstrap.ReloadCurrentChamberObjects();
        OnStateChanged?.Invoke();
    }

    private void OnTimerExpired()
    {
        SoundManager.Instance?.StopChamberMusic();
        SoundManager.Instance?.PlayTimeExplosion();
        PlayerHealth.Instance?.TakeDamage(true);
    }

    public void PauseTimer()
    {
        timerActive = false;
        SoundManager.Instance?.UpdateMusicUrgency(false, 0f);
    }

    public void CompleteChamber()
    {
        if (state != GamePlayState.Playing) return;
        state = GamePlayState.Transitioning;

        int timeBonus = timerActive ? Mathf.FloorToInt(levelTimer) * 10 : 0;
        AddScore(500 + timeBonus);
        chamberStartScore = score;

        if (currentChamber >= 7)
        {
            state = GamePlayState.Victory;
            SoundManager.Instance?.StopChamberMusic();
            SoundManager.Instance?.PlayVictory();
        }
        else
        {
            currentChamber++;
            GameBootstrap.LoadChamber(currentChamber);
        }
        OnStateChanged?.Invoke();
    }

    public void TriggerGameOver()
    {
        state = GamePlayState.GameOver;
        SoundManager.Instance?.StopChamberMusic();
        SoundManager.Instance?.PlayGameOver();
        OnStateChanged?.Invoke();
    }

    public void SetState(GamePlayState newState)
    {
        state = newState;
        OnStateChanged?.Invoke();
    }

    public void StartGameFromTitle()
    {
        SoundManager.Instance?.StopIntroAudio();
        RestartGame();
    }

    public void ConsoleReset()
    {
        Time.timeScale = 1f;
        SoundManager.Instance?.StopIntroAudio();
        SoundManager.Instance?.StopChamberMusic();
        score = 0;
        chamberStartScore = 0;
        currentChamber = 1;
        activatedButtons = 0;
        collectedKeys = 0;
        timerActive = false;
        levelTimer = 0f;
        PlayerHealth.Instance?.ResetLives();
        GameBootstrap.EnterIntroMode();
        IntroScreen.ResetIntro();
        state = GamePlayState.Intro;
        OnStateChanged?.Invoke();
    }

    public void RestartGame()
    {
        score = 0;
        chamberStartScore = 0;
        currentChamber = 1;
        state = GamePlayState.Playing;
        PlayerHealth.Instance?.ResetLives();
        GameBootstrap.LoadChamber(1);
        OnStateChanged?.Invoke();
    }

    public string GetRank()
    {
        if (score >= 6000) return "Oro";
        if (score >= 4500) return "Plata";
        return "Bronce";
    }

    public static float GetChamberTimeLimit(int chamber)
    {
        return chamber switch
        {
            4 => 60f,
            5 => 50f,
            6 => 45f,
            7 => 40f,
            _ => 0f
        };
    }
}
