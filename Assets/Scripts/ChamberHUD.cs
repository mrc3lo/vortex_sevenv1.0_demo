using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Heads-Up Display rendering lives, keys, buttons, timer, score, and Game Over/Victory/Pause screens.
/// Implements Escape pause menu per GDD Section 4.2 Table 2.
/// </summary>
public class ChamberHUD : MonoBehaviour
{
    private Texture2D heartFullTex;
    private Texture2D heartLostTex;
    private Texture2D iconKeyTex;
    private Texture2D iconButtonTex;
    private Texture2D iconTimerTex;
    private Texture2D rankBronzeTex;
    private Texture2D rankSilverTex;
    private Texture2D rankGoldTex;
    private Texture2D solidTex;

    private Font pressStartFont;
    private Font dotGothicFont;

    private GUIStyle headerStyle;
    private GUIStyle scoreStyle;
    private GUIStyle bodyStyle;
    private GUIStyle bigStyle;
    private GUIStyle modalBodyStyle;
    private GUIStyle buttonStyle;

    private bool isPaused = false;
    private bool wasGameOver = false;
    private float gameOverCountdown = 10f;
    private double gameOverEndTime = 0.0;

    private void Awake()
    {
        LoadTextures();
        solidTex = new Texture2D(1, 1);
        solidTex.SetPixel(0, 0, Color.white);
        solidTex.Apply();
    }

    private void LoadTextures()
    {
        heartFullTex = LoadRes<Texture2D>("Art/UI/ui_heart_full", "Assets/Art/UI/ui_heart_full.png");
        heartLostTex = LoadRes<Texture2D>("Art/UI/ui_heart_lost", "Assets/Art/UI/ui_heart_lost.png");
        iconKeyTex = LoadRes<Texture2D>("Art/UI/ui_icon_key", "Assets/Art/UI/ui_icon_key.png");
        iconButtonTex = LoadRes<Texture2D>("Art/UI/ui_icon_button", "Assets/Art/UI/ui_icon_button.png");
        iconTimerTex = LoadRes<Texture2D>("Art/UI/ui_icon_timer", "Assets/Art/UI/ui_icon_timer.png");
        rankBronzeTex = LoadRes<Texture2D>("Art/UI/ui_rank_bronze", "Assets/Art/UI/ui_rank_bronze.png");
        rankSilverTex = LoadRes<Texture2D>("Art/UI/ui_rank_silver", "Assets/Art/UI/ui_rank_silver.png");
        rankGoldTex = LoadRes<Texture2D>("Art/UI/ui_rank_gold", "Assets/Art/UI/ui_rank_gold.png");
        pressStartFont = LoadRes<Font>("Art/UI/Fonts/PressStart2P-Regular", "Assets/Art/UI/Fonts/PressStart2P-Regular.ttf");
        dotGothicFont = LoadRes<Font>("Art/UI/Fonts/DotGothic16-Regular", "Assets/Art/UI/Fonts/DotGothic16-Regular.ttf");
    }

    private static T LoadRes<T>(string resourcePath, string editorPath) where T : UnityEngine.Object
    {
        var asset = Resources.Load<T>(resourcePath);
        if (asset != null) return asset;
#if UNITY_EDITOR
        return UnityEditor.AssetDatabase.LoadAssetAtPath<T>(editorPath);
#else
        return null;
#endif
    }

    private void InitStyles()
    {
        if (headerStyle != null) return;

        Font pixelTitle = pressStartFont != null ? pressStartFont : dotGothicFont;
        Font pixelBody = dotGothicFont != null ? dotGothicFont : pressStartFont;

        headerStyle = new GUIStyle(GUI.skin.label)
        {
            font = pixelTitle,
            fontSize = 12,
            alignment = TextAnchor.MiddleLeft,
            normal = { textColor = new Color(0.37f, 0.99f, 0.91f) }
        };

        scoreStyle = new GUIStyle(GUI.skin.label)
        {
            font = pixelTitle,
            fontSize = 12,
            alignment = TextAnchor.MiddleRight,
            normal = { textColor = new Color(1f, 0.88f, 0.35f) }
        };

        bodyStyle = new GUIStyle(GUI.skin.label)
        {
            font = pixelBody,
            fontSize = 15,
            alignment = TextAnchor.MiddleLeft,
            normal = { textColor = new Color(0.93f, 0.96f, 1f) }
        };

        bigStyle = new GUIStyle(GUI.skin.label)
        {
            font = pixelTitle,
            fontSize = 20,
            alignment = TextAnchor.MiddleCenter,
            normal = { textColor = Color.white }
        };

        modalBodyStyle = new GUIStyle(GUI.skin.label)
        {
            font = pixelBody,
            fontSize = 17,
            alignment = TextAnchor.MiddleCenter,
            normal = { textColor = new Color(0.93f, 0.96f, 1f) }
        };

        Texture2D btnNormal = MakeColorTex(new Color(0.11f, 0.06f, 0.28f, 0.95f));
        Texture2D btnHover = MakeColorTex(new Color(0.20f, 0.14f, 0.45f, 1f));
        buttonStyle = new GUIStyle(GUI.skin.button)
        {
            font = pixelBody,
            fontSize = 16,
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleCenter,
            normal = { background = btnNormal, textColor = new Color(0.37f, 0.99f, 0.91f) },
            hover = { background = btnHover, textColor = Color.white },
            active = { background = btnHover, textColor = new Color(1f, 0.88f, 0.35f) }
        };
    }

    private static Texture2D MakeColorTex(Color c)
    {
        var tex = new Texture2D(1, 1);
        tex.SetPixel(0, 0, c);
        tex.Apply();
        return tex;
    }

    private void DrawRetroPanel(Rect rect, Color fill, Color border)
    {
        DrawSolidRect(rect, fill);
        float b = 2f;
        DrawSolidRect(new Rect(rect.x, rect.y, rect.width, b), border);
        DrawSolidRect(new Rect(rect.x, rect.yMax - b, rect.width, b), border);
        DrawSolidRect(new Rect(rect.x, rect.y, b, rect.height), border);
        DrawSolidRect(new Rect(rect.xMax - b, rect.y, b, rect.height), border);
    }

    private void DrawSolidRect(Rect rect, Color color)
    {
        if (solidTex == null) return;
        Color prev = GUI.color;
        GUI.color = color;
        GUI.DrawTexture(rect, solidTex);
        GUI.color = prev;
    }

    private void Update()
    {
        var gm = GameManager.Instance;
        var kb = Keyboard.current;

        if (kb != null && kb.escapeKey.wasPressedThisFrame)
        {
            if (gm != null && gm.State != GamePlayState.Intro)
            {
                isPaused = false;
                wasGameOver = false;
                gm.ConsoleReset();
                return;
            }
        }

        if (gm == null || gm.State == GamePlayState.Intro || gm.State == GamePlayState.TitleInstructions)
            return;

        if (gm.State == GamePlayState.GameOver)
        {
            double now = Time.realtimeSinceStartupAsDouble;
            if (!wasGameOver)
            {
                wasGameOver = true;
                gameOverEndTime = now + 10.0;
            }

            gameOverCountdown = (float)(gameOverEndTime - now);

            bool enterPressed = kb != null && (kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame);
            if (enterPressed)
            {
                wasGameOver = false;
                SoundManager.Instance?.PlayPressEnter();
                gm.RestartGame();
            }
            else if (gameOverCountdown <= 0f)
            {
                wasGameOver = false;
                gm.ConsoleReset();
            }
            return;
        }
        else
        {
            wasGameOver = false;
        }

        if (kb != null)
        {
            if (kb.pKey.wasPressedThisFrame)
            {
                TogglePause();
            }
            else if (gm.State == GamePlayState.Victory && (kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame))
            {
                SoundManager.Instance?.PlayPressEnter();
                gm.RestartGame();
            }
        }
    }

    public void TogglePause()
    {
        var gm = GameManager.Instance;
        if (gm != null && gm.State != GamePlayState.Playing)
            return;

        isPaused = !isPaused;
        Time.timeScale = isPaused ? 0f : 1f;
        SoundManager.Instance?.SetChamberMusicPaused(isPaused);
    }

    private void OnGUI()
    {
        InitStyles();

        var gm = GameManager.Instance;
        var ph = PlayerHealth.Instance;
        if (gm == null || gm.State == GamePlayState.Intro || gm.State == GamePlayState.TitleInstructions) return;

        // Top HUD Panel (1990s SNES style)
        Rect hudRect = new Rect(16, 14, 520, 92);
        DrawRetroPanel(hudRect, new Color(0.05f, 0.025f, 0.14f, 0.88f), new Color(0.37f, 0.99f, 0.91f, 0.9f));

        // Chamber Title & Score
        GUI.Label(new Rect(32, 22, 290, 24), $"VORTEX 7 — CÁMARA {gm.CurrentChamber}/7", headerStyle);
        GUI.Label(new Rect(330, 22, 190, 24), $"PTS {gm.Score:D5}", scoreStyle);
        DrawSolidRect(new Rect(28, 48, 496, 1), new Color(0.72f, 0.51f, 1f, 0.45f));

        // Hearts (Lives)
        int maxL = ph != null ? ph.MaxLives : 3;
        int curL = ph != null ? ph.Lives : 3;
        for (int i = 0; i < maxL; i++)
        {
            Texture2D heart = (i < curL) ? heartFullTex : heartLostTex;
            if (heart != null)
            {
                GUI.DrawTexture(new Rect(32 + i * 36, 56, 28, 28), heart);
            }
            else
            {
                GUI.Label(new Rect(32 + i * 26, 56, 28, 28), (i < curL) ? "♥" : "♡", bodyStyle);
            }
        }

        // Keys & Buttons Counter
        float infoX = 166;
        if (iconButtonTex != null)
        {
            GUI.DrawTexture(new Rect(infoX, 58, 24, 24), iconButtonTex);
            GUI.Label(new Rect(infoX + 30, 58, 80, 24), $"{gm.ActivatedButtons}/{gm.RequiredButtons}", bodyStyle);
        }
        else
        {
            GUI.Label(new Rect(infoX, 58, 90, 24), $"Botones: {gm.ActivatedButtons}/{gm.RequiredButtons}", bodyStyle);
        }

        infoX += 105;
        if (gm.RequiredKeys > 0)
        {
            if (iconKeyTex != null)
            {
                GUI.DrawTexture(new Rect(infoX, 58, 24, 24), iconKeyTex);
                GUI.Label(new Rect(infoX + 30, 58, 80, 24), $"{gm.CollectedKeys}/{gm.RequiredKeys}", bodyStyle);
            }
            else
            {
                GUI.Label(new Rect(infoX, 58, 90, 24), $"Llaves: {gm.CollectedKeys}/{gm.RequiredKeys}", bodyStyle);
            }
            infoX += 95;
        }

        // Timer (Chambers 4-7)
        if (gm.TimerActive)
        {
            if (iconTimerTex != null)
            {
                GUI.DrawTexture(new Rect(infoX, 58, 24, 24), iconTimerTex);
                Color oldC = bodyStyle.normal.textColor;
                if (gm.LevelTimer <= 10f) bodyStyle.normal.textColor = new Color(1f, 0.35f, 0.35f);
                GUI.Label(new Rect(infoX + 30, 58, 80, 24), $"{Mathf.CeilToInt(gm.LevelTimer)}s", bodyStyle);
                bodyStyle.normal.textColor = oldC;
            }
        }

        // Modals: Pause, Game Over, Victory
        if (isPaused)
        {
            DrawPauseModal(gm);
        }
        else if (gm.State == GamePlayState.GameOver)
        {
            DrawGameOverModal(gm);
        }
        else if (gm.State == GamePlayState.Victory)
        {
            DrawVictoryModal(gm);
        }
    }

    private void DrawPauseModal(GameManager gm)
    {
        float w = 440;
        float h = 270;
        float x = (Screen.width - w) * 0.5f;
        float y = (Screen.height - h) * 0.5f;

        DrawRetroPanel(new Rect(x, y, w, h), new Color(0.05f, 0.025f, 0.14f, 0.94f), new Color(0.37f, 0.99f, 0.91f, 0.95f));
        GUI.color = new Color(0.37f, 0.99f, 0.91f);
        GUI.Label(new Rect(x, y + 24, w, 40), "JUEGO EN PAUSA", bigStyle);
        GUI.color = Color.white;

        if (GUI.Button(new Rect(x + 110, y + 84, 220, 44), "Continuar (P)", buttonStyle))
        {
            TogglePause();
        }

        if (GUI.Button(new Rect(x + 110, y + 138, 220, 44), "Reiniciar Nivel", buttonStyle))
        {
            TogglePause();
            GameBootstrap.ReloadCurrentChamberObjects();
        }

        if (GUI.Button(new Rect(x + 110, y + 192, 220, 44), "Reset Consola (Esc)", buttonStyle))
        {
            isPaused = false;
            gm.ConsoleReset();
        }
    }

    private void DrawGameOverModal(GameManager gm)
    {
        float w = 500;
        float h = 310;
        float x = (Screen.width - w) * 0.5f;
        float y = (Screen.height - h) * 0.5f;

        DrawRetroPanel(new Rect(x, y, w, h), new Color(0.08f, 0.02f, 0.12f, 0.94f), new Color(1f, 0.35f, 0.45f, 0.95f));
        GUI.color = new Color(1f, 0.35f, 0.45f);
        GUI.Label(new Rect(x, y + 24, w, 40), "¡SIN VIDAS!", bigStyle);
        GUI.color = Color.white;
        GUI.Label(new Rect(x, y + 76, w, 28), $"Puntaje alcanzado: {gm.Score} pts", modalBodyStyle);
        GUI.Label(new Rect(x, y + 106, w, 28), $"Alcanzaste la Cámara {gm.CurrentChamber} de 7", modalBodyStyle);

        int secsLeft = Mathf.Max(0, Mathf.CeilToInt(gameOverCountdown));
        GUI.color = secsLeft <= 3 ? new Color(1f, 0.35f, 0.35f) : new Color(1f, 0.88f, 0.35f);
        GUI.Label(new Rect(x, y + 148, w, 36), $"CONTINUAR: {secsLeft}", bigStyle);
        GUI.color = Color.white;

        bool blinkOn = (int)(Time.unscaledTime * 2.5f) % 2 == 0;
        if (blinkOn)
        {
            GUI.color = new Color(0.37f, 0.99f, 0.91f);
            GUI.Label(new Rect(x, y + 190, w, 28), "PRESS ENTER PARA REINTENTAR", modalBodyStyle);
            GUI.color = Color.white;
        }

        if (GUI.Button(new Rect(x + 140, y + 234, 220, 48), "Reintentar (Enter)", buttonStyle))
        {
            wasGameOver = false;
            SoundManager.Instance?.PlayPressEnter();
            gm.RestartGame();
        }
    }

    private void DrawVictoryModal(GameManager gm)
    {
        float w = 540;
        float h = 370;
        float x = (Screen.width - w) * 0.5f;
        float y = (Screen.height - h) * 0.5f;

        DrawRetroPanel(new Rect(x, y, w, h), new Color(0.05f, 0.025f, 0.14f, 0.95f), new Color(1f, 0.88f, 0.35f, 0.95f));
        GUI.color = new Color(0.37f, 0.99f, 0.91f);
        GUI.Label(new Rect(x, y + 22, w, 40), "¡FELICIDADES!", bigStyle);
        GUI.color = Color.white;
        GUI.Label(new Rect(x, y + 72, w, 30), "Has atravesado las siete etapas y sobrevivido.", modalBodyStyle);
        GUI.Label(new Rect(x, y + 108, w, 30), $"PUNTAJE TOTAL: {gm.Score}", modalBodyStyle);

        string rank = gm.GetRank();
        Texture2D rankTex = rank == "Oro" ? rankGoldTex : (rank == "Plata" ? rankSilverTex : rankBronzeTex);
        if (rankTex != null)
        {
            GUI.DrawTexture(new Rect(x + (w - 72) * 0.5f, y + 145, 72, 72), rankTex);
        }
        GUI.Label(new Rect(x, y + 226, w, 30), $"RANGO OBTENIDO: {rank.ToUpper()}", modalBodyStyle);

        if (GUI.Button(new Rect(x + 160, y + 282, 220, 50), "Jugar de nuevo (Enter)", buttonStyle))
        {
            SoundManager.Instance?.PlayPressEnter();
            gm.RestartGame();
        }
    }
}
