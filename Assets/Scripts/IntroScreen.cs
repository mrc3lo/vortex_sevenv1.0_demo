using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// 1990s SNES-inspired Intro sequence and Title / How-To-Play screen with blinking PRESS ENTER.
/// </summary>
public class IntroScreen : MonoBehaviour
{
    private static IntroScreen instance;

    private Texture2D coverTex;
    private Texture2D logoTex;
    private Texture2D buttonIconTex;
    private Texture2D keyIconTex;
    private Texture2D timerIconTex;
    private Texture2D heartIconTex;

    private Texture2D solidTex;
    private Texture2D scanlineTex;

    private Font pressStartFont;
    private Font dotGothicFont;

    private GUIStyle titleHeaderStyle;
    private GUIStyle narrativeStyle;
    private GUIStyle instrHeaderStyle;
    private GUIStyle instrBodyStyle;
    private GUIStyle instrKeyStyle;
    private GUIStyle pressEnterStyle;
    private GUIStyle skipHintStyle;

    private float introTimer = 0f;
    private bool introAudioStarted = false;
    private int lastBlipCharCount = 0;
    private int blipStepIndex = 0;

    // Pitch ratios relative to C5 (523.25 Hz) matching each chord of sfx_intro_jingle.wav
    private static readonly float[] CmB6Pitches  = { 1.0f, 1.1892f, 1.4983f, 1.5874f }; // C5, Eb5, G5, Ab5
    private static readonly float[] FmAdd9Pitches = { 1.0f, 1.3348f, 1.5874f, 1.4983f }; // C5, F5, Ab5, G5
    private static readonly float[] DDim7Pitches = { 1.1225f, 1.3348f, 1.5874f, 1.8877f }; // D5, F5, Ab5, B5
    private static readonly float[] G7B9Pitches  = { 1.1225f, 1.3348f, 1.4983f, 1.5874f }; // D5, F5, G5, Ab5

    private bool isStartingGame = false;
    private float startFlashTimer = 0f;

    private const float IntroTotalDuration = 14.2f;

    private struct IntroCard
    {
        public float StartTime;
        public float EndTime;
        public float TypeDuration;
        public string Header;
        public string Body;
    }

    private static readonly IntroCard[] IntroCards =
    {
        new IntroCard
        {
            StartTime = 1.6f,
            EndTime = 4.8f,
            TypeDuration = 1.5f,
            Header = "AÑO 2194 — SECTOR PROFUNDO",
            Body = "ESTACIÓN ESPACIAL VORTEX"
        },
        new IntroCard
        {
            StartTime = 4.9f,
            EndTime = 8.2f,
            TypeDuration = 1.8f,
            Header = "ALERTA CRÍTICA",
            Body = "EL NÚCLEO HA ENTRADO EN COLAPSO.\nLA ENERGÍA DEL VÓRTICE ES INESTABLE."
        },
        new IntroCard
        {
            StartTime = 8.3f,
            EndTime = 11.4f,
            TypeDuration = 2.0f,
            Header = "PROTOCOLO DE ESCAPE",
            Body = "ACCIONA EL SWITCH, ENCUENTRA LA(S) LLAVE(S).\nATRAVIESA LAS 7 CÁMARAS. SOBREVIVE."
        }
    };

    private void Awake()
    {
        instance = this;
        LoadAssets();
        CreateProceduralTextures();
    }

    public static void ResetIntro()
    {
        if (instance == null) instance = Object.FindAnyObjectByType<IntroScreen>();
        if (instance == null) return;

        instance.introTimer = 0f;
        instance.introAudioStarted = false;
        instance.lastBlipCharCount = 0;
        instance.blipStepIndex = 0;
        instance.isStartingGame = false;
        instance.startFlashTimer = 0f;
    }

    private void LoadAssets()
    {
        coverTex = LoadRes<Texture2D>("Art/Backgrounds/bg_title_cover", "Assets/Art/Backgrounds/bg_title_cover.png");
        logoTex = LoadRes<Texture2D>("Art/UI/vortex7_logo", "Assets/Art/UI/vortex7_logo.png");
        buttonIconTex = LoadRes<Texture2D>("Art/UI/ui_icon_button", "Assets/Art/UI/ui_icon_button.png");
        keyIconTex = LoadRes<Texture2D>("Art/UI/ui_icon_key", "Assets/Art/UI/ui_icon_key.png");
        timerIconTex = LoadRes<Texture2D>("Art/UI/ui_icon_timer", "Assets/Art/UI/ui_icon_timer.png");
        heartIconTex = LoadRes<Texture2D>("Art/UI/ui_heart_full", "Assets/Art/UI/ui_heart_full.png");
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

    private void CreateProceduralTextures()
    {
        solidTex = new Texture2D(1, 1);
        solidTex.SetPixel(0, 0, Color.white);
        solidTex.Apply();

        scanlineTex = new Texture2D(1, 2);
        scanlineTex.SetPixel(0, 0, new Color(0f, 0f, 0f, 0f));
        scanlineTex.SetPixel(0, 1, new Color(0f, 0f, 0f, 0.22f));
        scanlineTex.wrapMode = TextureWrapMode.Repeat;
        scanlineTex.filterMode = FilterMode.Point;
        scanlineTex.Apply();
    }

    private void InitStyles()
    {
        if (titleHeaderStyle != null) return;

        Font pixelTitle = pressStartFont != null ? pressStartFont : dotGothicFont;
        Font pixelBody = dotGothicFont != null ? dotGothicFont : pressStartFont;

        titleHeaderStyle = new GUIStyle(GUI.skin.label)
        {
            font = pixelTitle,
            fontSize = 18,
            alignment = TextAnchor.MiddleCenter,
            normal = { textColor = new Color(0.37f, 0.99f, 0.91f) }
        };

        narrativeStyle = new GUIStyle(GUI.skin.label)
        {
            font = pixelBody,
            fontSize = 24,
            alignment = TextAnchor.MiddleCenter,
            wordWrap = true,
            normal = { textColor = Color.white }
        };

        instrHeaderStyle = new GUIStyle(GUI.skin.label)
        {
            font = pixelTitle,
            fontSize = 18,
            alignment = TextAnchor.MiddleCenter,
            normal = { textColor = new Color(0.37f, 0.99f, 0.91f) }
        };

        instrKeyStyle = new GUIStyle(GUI.skin.label)
        {
            font = pixelBody,
            fontSize = 17,
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleLeft,
            normal = { textColor = new Color(1f, 0.88f, 0.35f) }
        };

        instrBodyStyle = new GUIStyle(GUI.skin.label)
        {
            font = pixelBody,
            fontSize = 17,
            alignment = TextAnchor.MiddleLeft,
            wordWrap = true,
            normal = { textColor = new Color(0.92f, 0.95f, 1f) }
        };

        pressEnterStyle = new GUIStyle(GUI.skin.label)
        {
            font = pixelTitle,
            fontSize = 22,
            alignment = TextAnchor.MiddleCenter,
            normal = { textColor = new Color(0.37f, 0.99f, 0.91f) }
        };

        skipHintStyle = new GUIStyle(GUI.skin.label)
        {
            font = pixelBody,
            fontSize = 14,
            alignment = TextAnchor.MiddleRight,
            normal = { textColor = new Color(0.75f, 0.78f, 0.9f, 0.8f) }
        };
    }

    private void Update()
    {
        var gm = GameManager.Instance;
        if (gm == null) return;

        var kb = Keyboard.current;

        if (gm.State == GamePlayState.Intro)
        {
            if (!introAudioStarted)
            {
                introAudioStarted = true;
                SoundManager.Instance?.PlayIntroJingle();
            }

            introTimer += Time.unscaledDeltaTime;

            bool skipPressed = kb != null && (
                kb.enterKey.wasPressedThisFrame ||
                kb.numpadEnterKey.wasPressedThisFrame ||
                kb.spaceKey.wasPressedThisFrame);

            if (skipPressed || introTimer >= IntroTotalDuration)
            {
                gm.SetState(GamePlayState.TitleInstructions);
            }
        }
        else if (gm.State == GamePlayState.TitleInstructions)
        {
            if (isStartingGame)
            {
                startFlashTimer += Time.unscaledDeltaTime;
                if (startFlashTimer >= 0.35f)
                {
                    isStartingGame = false;
                    startFlashTimer = 0f;
                    gm.StartGameFromTitle();
                }
                return;
            }

            bool enterPressed = kb != null && (
                kb.enterKey.wasPressedThisFrame ||
                kb.numpadEnterKey.wasPressedThisFrame);

            if (enterPressed)
            {
                isStartingGame = true;
                startFlashTimer = 0f;
                SoundManager.Instance?.PlayPressEnter();
            }
        }
    }

    private void OnGUI()
    {
        var gm = GameManager.Instance;
        if (gm == null) return;

        if (gm.State != GamePlayState.Intro && gm.State != GamePlayState.TitleInstructions)
            return;

        InitStyles();

        if (gm.State == GamePlayState.Intro)
        {
            DrawIntroSequence();
        }
        else
        {
            DrawTitleAndInstructions();
        }

        DrawCRTScanlines();
    }

    private void DrawIntroSequence()
    {
        // Dark backdrop
        DrawSolidRect(new Rect(0, 0, Screen.width, Screen.height), new Color(0.02f, 0.01f, 0.06f, 1f));

        if (coverTex != null)
        {
            float bgAlpha = Mathf.Clamp01((introTimer - 0.4f) / 2.2f) * 0.28f;
            GUI.color = new Color(1f, 1f, 1f, bgAlpha);
            DrawAspectFillTexture(new Rect(0, 0, Screen.width, Screen.height), coverTex);
            GUI.color = Color.white;
        }

        // Dramatic StarFox / Killer Instinct style title cards (1.6s to 11.4s)
        for (int i = 0; i < IntroCards.Length; i++)
        {
            var card = IntroCards[i];
            if (introTimer >= card.StartTime && introTimer < card.EndTime)
            {
                float cardElapsed = introTimer - card.StartTime;
                float cardLen = card.EndTime - card.StartTime;
                float fadeIn = Mathf.Clamp01(cardElapsed / 0.25f);
                float fadeOut = Mathf.Clamp01((cardLen - cardElapsed) / 0.30f);
                float cardAlpha = Mathf.Min(fadeIn, fadeOut);

                float textProgress = Mathf.Clamp01(cardElapsed / card.TypeDuration);
                int visibleChars = Mathf.FloorToInt(card.Body.Length * textProgress);

                if (visibleChars > lastBlipCharCount && visibleChars % 3 == 0)
                {
                    lastBlipCharCount = visibleChars;
                    SoundManager.Instance?.PlayTextBlip(GetHarmonicBlipPitch(introTimer));
                }

                string shown = card.Body.Substring(0, visibleChars);
                float boxW = Mathf.Min(820f, Screen.width * 0.84f);
                float boxH = 220f;
                float boxX = (Screen.width - boxW) * 0.5f;
                float boxY = (Screen.height - boxH) * 0.5f;

                GUI.color = new Color(1f, 1f, 1f, cardAlpha);
                DrawRetroPanel(new Rect(boxX, boxY, boxW, boxH), new Color(0.04f, 0.02f, 0.12f, 0.86f), new Color(0.72f, 0.51f, 1f, 0.92f));
                GUI.Label(new Rect(boxX + 20f, boxY + 26f, boxW - 40f, 34f), card.Header, titleHeaderStyle);
                GUI.Label(new Rect(boxX + 30f, boxY + 70f, boxW - 60f, boxH - 95f), shown, narrativeStyle);
                GUI.color = Color.white;
                break;
            }
            else if (introTimer >= card.EndTime && i == IntroCards.Length - 1)
            {
                lastBlipCharCount = 0;
            }
        }

        // Logo zoom-slam phase (11.4s to 14.2s)
        if (introTimer >= 11.4f && logoTex != null)
        {
            float t = Mathf.Clamp01((introTimer - 11.4f) / 0.55f);
            float scale = Mathf.Lerp(2.1f, 1.0f, t);
            float logoW = Mathf.Min(680f, Screen.width * 0.62f) * scale;
            float logoH = logoW * ((float)logoTex.height / logoTex.width);
            Rect logoRect = new Rect((Screen.width - logoW) * 0.5f, (Screen.height - logoH) * 0.5f, logoW, logoH);

            GUI.color = new Color(1f, 1f, 1f, t);
            GUI.DrawTexture(logoRect, logoTex);
            GUI.color = Color.white;

            // Dramatic impact flash
            if (introTimer < 11.75f)
            {
                float flashA = (1f - (introTimer - 11.4f) / 0.35f) * 0.65f;
                DrawSolidRect(new Rect(0, 0, Screen.width, Screen.height), new Color(0.82f, 0.96f, 1f, flashA));
            }
        }

        // Fade in from black at very start
        if (introTimer < 1.3f)
        {
            float blackA = 1f - (introTimer / 1.3f);
            DrawSolidRect(new Rect(0, 0, Screen.width, Screen.height), new Color(0f, 0f, 0f, blackA));
        }

        GUI.Label(new Rect(Screen.width - 280f, Screen.height - 38f, 260f, 28f), "ENTER / ESPACIO: SALTAR", skipHintStyle);
    }

    private float GetHarmonicBlipPitch(float t)
    {
        float[] pool;
        if (t < 4.8f) pool = CmB6Pitches;
        else if (t < 6.5f) pool = FmAdd9Pitches;
        else if (t < 8.2f) pool = DDim7Pitches;
        else pool = G7B9Pitches;

        float pitch = pool[blipStepIndex % pool.Length];
        blipStepIndex++;
        return pitch;
    }

    private void DrawTitleAndInstructions()
    {
        DrawSolidRect(new Rect(0, 0, Screen.width, Screen.height), new Color(0.03f, 0.015f, 0.08f, 1f));

        if (coverTex != null)
        {
            DrawAspectFillTexture(new Rect(0, 0, Screen.width, Screen.height), coverTex);
        }

        // Subtle right-side gradient scrim for crisp legibility over the vortex
        float rightPanelX = Screen.width * 0.44f;
        float rightPanelW = Screen.width * 0.52f;

        // Logo floating on upper-right area
        float topY = Screen.height * 0.05f;
        if (logoTex != null)
        {
            float bob = Mathf.Sin(Time.unscaledTime * 2.5f) * 4f;
            float maxLogoW = Mathf.Min(rightPanelW * 0.88f, 500f);
            float logoH = maxLogoW * ((float)logoTex.height / logoTex.width);
            float logoX = rightPanelX + (rightPanelW - maxLogoW) * 0.5f;
            GUI.DrawTexture(new Rect(logoX, topY + bob, maxLogoW, logoH), logoTex);
            topY += logoH + 14f;
        }
        else
        {
            GUI.Label(new Rect(rightPanelX, topY, rightPanelW, 40f), "VORTEX 7", titleHeaderStyle);
            topY += 50f;
        }

        // Instructions panel ("CÓMO JUGAR")
        float panelH = Mathf.Min(330f, Screen.height * 0.48f);
        Rect panelRect = new Rect(rightPanelX, topY, rightPanelW, panelH);
        DrawRetroPanel(panelRect, new Color(0.05f, 0.025f, 0.14f, 0.88f), new Color(0.37f, 0.99f, 0.91f, 0.9f));

        GUI.Label(new Rect(panelRect.x, panelRect.y + 14f, panelRect.width, 30f), "CÓMO JUGAR", instrHeaderStyle);

        float rowY = panelRect.y + 52f;
        float rowH = (panelH - 64f) / 6f;
        float iconColX = panelRect.x + 22f;
        float keyColX = panelRect.x + 56f;
        float keyColW = Mathf.Min(195f, panelRect.width * 0.38f);
        float descColX = keyColX + keyColW + 10f;
        float descColW = panelRect.width - (descColX - panelRect.x) - 18f;

        DrawInstructionRow(iconColX, keyColX, keyColW, descColX, descColW, rowY + rowH * 0, rowH, null, "A / D o FLECHAS", "Mover al astronauta");
        DrawInstructionRow(iconColX, keyColX, keyColW, descColX, descColW, rowY + rowH * 1, rowH, null, "ESPACIO / W / ↑", "Saltar (mantener = más alto)");
        DrawInstructionRow(iconColX, keyColX, keyColW, descColX, descColW, rowY + rowH * 2, rowH, buttonIconTex, "TECLA E", "Activar botones de pared");
        DrawInstructionRow(iconColX, keyColX, keyColW, descColX, descColW, rowY + rowH * 3, rowH, keyIconTex, "LLAVES", "Recoger llaves de energía");
        DrawInstructionRow(iconColX, keyColX, keyColW, descColX, descColW, rowY + rowH * 4, rowH, timerIconTex, "OBJETIVO", "Abrir y cruzar el Portal");
        DrawInstructionRow(iconColX, keyColX, keyColW, descColX, descColW, rowY + rowH * 5, rowH, heartIconTex, "P / ESC", "Pausar / Reset consola");

        // Blinking PRESS ENTER prompt
        float enterY = panelRect.yMax + 22f;
        bool blinkOn = isStartingGame ? ((int)(Time.unscaledTime * 20f) % 2 == 0) : ((int)(Time.unscaledTime * 2.2f) % 2 == 0);
        if (blinkOn)
        {
            // Drop shadow for SNES readability
            Color oldColor = pressEnterStyle.normal.textColor;
            pressEnterStyle.normal.textColor = new Color(0.05f, 0.02f, 0.12f, 0.95f);
            GUI.Label(new Rect(rightPanelX + 3f, enterY + 3f, rightPanelW, 36f), "PRESS ENTER", pressEnterStyle);
            pressEnterStyle.normal.textColor = isStartingGame ? Color.white : new Color(0.37f, 0.99f, 0.91f);
            GUI.Label(new Rect(rightPanelX, enterY, rightPanelW, 36f), "PRESS ENTER", pressEnterStyle);
            pressEnterStyle.normal.textColor = oldColor;
        }

        // Flash transition when Enter is pressed
        if (isStartingGame)
        {
            float a = Mathf.Clamp01(startFlashTimer / 0.35f) * 0.85f;
            DrawSolidRect(new Rect(0, 0, Screen.width, Screen.height), new Color(0.85f, 0.98f, 1f, a));
        }
    }

    private void DrawInstructionRow(float iconX, float keyX, float keyW, float descX, float descW, float y, float h, Texture2D icon, string keyText, string descText)
    {
        if (icon != null)
        {
            float iconSize = Mathf.Min(22f, h - 6f);
            GUI.DrawTexture(new Rect(iconX, y + (h - iconSize) * 0.5f, iconSize, iconSize), icon);
        }
        else
        {
            GUI.Label(new Rect(iconX + 4f, y, 22f, h), "▸", instrKeyStyle);
        }

        GUI.Label(new Rect(keyX, y, keyW, h), keyText, instrKeyStyle);
        GUI.Label(new Rect(descX, y, descW, h), descText, instrBodyStyle);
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

    private void DrawAspectFillTexture(Rect rect, Texture2D tex)
    {
        float screenAspect = rect.width / rect.height;
        float texAspect = (float)tex.width / tex.height;
        Rect uv = new Rect(0f, 0f, 1f, 1f);

        if (screenAspect > texAspect)
        {
            float scale = texAspect / screenAspect;
            uv.y = (1f - scale) * 0.5f;
            uv.height = scale;
        }
        else
        {
            float scale = screenAspect / texAspect;
            uv.x = (1f - scale) * 0.5f;
            uv.width = scale;
        }

        GUI.DrawTextureWithTexCoords(rect, tex, uv);
    }

    private void DrawCRTScanlines()
    {
        if (scanlineTex == null) return;
        Rect uv = new Rect(0f, 0f, Screen.width, Screen.height / 3f);
        GUI.DrawTextureWithTexCoords(new Rect(0, 0, Screen.width, Screen.height), scanlineTex, uv);
    }
}
