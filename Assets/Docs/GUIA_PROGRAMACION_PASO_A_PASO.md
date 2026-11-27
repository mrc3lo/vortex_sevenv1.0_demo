# Guía Paso a Paso de Programación — Vortex 7 (Nivel SNES 16-bit)

Esta guía documenta paso a paso cómo estructurar y programar **Vortex 7** en Unity 6 (2D + URP + Input System) hasta alcanzar el estado actual del proyecto.

---

## Paso 1: Configuración del Proyecto y Estructura de Carpetas

1. Crear un proyecto **Unity 2D (URP)** con el paquete **Input System** habilitado.
2. Organizar `Assets/` en carpetas claras:
   - `Assets/Art/Characters/` (sprites normalizados del astronauta: `1024×1024 px`, `PPU = 512`, escala `1:1`).
   - `Assets/Art/Environment/` (suelo, plataformas estáticas/móviles, pinchos).
   - `Assets/Art/Interactables/` (`button_wall_off`, `button_wall_on`, `key_energy`, `portal_floor_anim`, `portal_vortex_fx`).
   - `Assets/Art/Backgrounds/` (`bg_chamber_stable`, `bg_chamber_haul`, `bg_chamber_core`, `bg_title_cover`).
   - `Assets/Art/UI/` (íconos, corazones, medallas, `vortex7_logo.png`) y `Assets/Art/UI/Fonts/` (`PressStart2P-Regular.ttf`, `DotGothic16-Regular.ttf`).
   - `Assets/Audio/SFX/` y `Assets/Audio/Music/`.
   - `Assets/Scripts/`.

---

## Paso 2: Gestor Central de Audio (`SoundManager.cs`)

1. Implementar patrón Singleton (`SoundManager.Instance`) con cuatro `AudioSource`:
   - `sfxSource`: efectos generales (`PlayOneShot`).
   - `introSource`: pista de `14.2 s` de la intro (permite `StopIntroAudio()` al saltar o iniciar partida).
   - `blipSource`: canal exclusivo para `PlayTextBlip(float pitchMultiplier)` para variar el tono sin afectar otros SFX.
   - `bgmSource`: canal en bucle (`loop = true`) para las pistas `bgm_chamber_1` a `bgm_chamber_7`.
2. Exponer `UpdateMusicUrgency(bool timerActive, float timeRemaining)`:
   - Cuando `timerActive && timeRemaining <= 10f`, interpolar `bgmSource.pitch` de `1.0f` a `1.45f` conforme el reloj se acerca a `0`.
   - En pausa, llamar a `SetChamberMusicPaused(bool)`.

---

## Paso 3: Gestor de Estado y Progresión (`GameManager.cs`)

1. Definir el enum `GamePlayState`:
   ```csharp
   public enum GamePlayState { Intro, TitleInstructions, Playing, Transitioning, GameOver, Victory }
   ```
   Iniciar en `Intro` para que el jugador y el cronómetro no corran hasta presionar `Enter`.
2. Mantener la verdad única de la partida:
   - `currentChamber` (1 a 7), `score`, `chamberStartScore`, `levelTimer`, `requiredButtons` / `activatedButtons`, `requiredKeys` / `collectedKeys`.
3. Implementar reglas de puntuación y progresión:
   - Botón activado: `+25 pts`; Llave recolectada: `+100 pts`.
   - Al cumplirse ambos requisitos (`AreRequirementsMet()`), invocar `DescentPortal.ActivateCurrentPortal()`.
   - Al recibir daño (`OnPlayerDamaged()`): revertir puntos del intento y descontar `50 pts`, restaurando el temporizador y objetos de la cámara.
   - En `Update()`: en los últimos 10 s, disparar `PlayAlarmUrgent()` con intervalo decreciente (`0.95 s → 0.35 s`). Si llega a `0`, detener música, reproducir `PlayTimeExplosion()` y aplicar daño fatal/normal.
   - Implementar `StartGameFromTitle()`, `RestartGame()` y `ConsoleReset()` (restaura `Time.timeScale = 1`, detiene audios, limpia geometría y vuelve a `Intro`).

---

## Paso 4: Controlador del Jugador y Salud (`PlayerController2D.cs` y `PlayerHealth.cs`)

1. **Movimiento (`PlayerController2D.cs`):**
   - Usar `Rigidbody2D` (rotación congelada) y `BoxCollider2D` (`0.75 × 1.45`).
   - Detección de suelo con `Physics2D.BoxCastAll` desde el borde inferior del collider en espacio mundial.
   - Incluir *Coyote Time* (`0.15 s`), *Jump Buffer* (`0.15 s`) y salto variable (`jumpCutMultiplier = 0.65f` al soltar la tecla).
   - Leer entradas con `Keyboard.current` y `Gamepad.current` (`A/D`/Flechas, `Espacio/W/↑`, `E` para interactuar con `WallButton.TryInteractNearest` con cooldown de `0.5 s`).
   - Bloquear movimiento cuando `GameManager.Instance.State != GamePlayState.Playing`.
2. **Salud (`PlayerHealth.cs`):**
   - `maxLives = 3`, invulnerabilidad de `1.5 s` tras recibir daño y corrutina `DamageRoutine()` de `1.0 s` antes de reposicionar y recargar la cámara (fuera de callbacks de física).
   - Ignorar daño si `DescentPortal.CurrentPortal != null && DescentPortal.CurrentPortal.IsTransitioning`.

---

## Paso 5: Interactables, Enemigos y Portal (`WallButton`, `EnergyKey`, `MovingPlatform`, `SentinelEnemy`, `HazardSpikes`, `DescentPortal`)

1. **`WallButton.cs` & `EnergyKey.cs`:** cambian sprite/estado al interactuar (`E`) o al tocar el trigger y notifican a `GameManager`.
2. **`MovingPlatform.cs` & `SentinelEnemy.cs`:** movimiento cíclico horizontal; `MovingPlatform` transporta al jugador como pasajero y limpia referencias en `OnDisable()`.
3. **`DescentPortal.cs`:**
   - Inicializar referencias con `InitializeVisuals(ringObj, vortexObj)` y ocultar ambas piezas (`SetPortalVisible(false)`).
   - En `Activate()`: lanzar `SpawnSequence()` (`0.75 s` con curva *overshoot*), crear partículas ascendentes (`ParticleSystem`) y habilitar el trigger al finalizar la animación.
   - En `Update()`: rotar continuamente `Ring` (`-65°/s`) y `Vortex` (`+260°/s`) alternando escala, color y `sortingOrder` (`14 ↔ 16`).
   - En `EnterTransition()`: pausar el cronómetro (`PauseTimer()`), bloquear controles, encoger al jugador en `0.8 s` y llamar a `GameManager.CompleteChamber()`.

---

## Paso 6: Generador Maestro de Cámaras (`GameBootstrap.cs`)

1. Usar `[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]` para crear `Vortex7_System` automáticamente al dar Play.
2. Cargar todos los sprites en `LoadAllAssets()` y registrar los servicios (`SoundManager`, `GameManager`, `ChamberHUD`, `IntroScreen`).
3. En `Awake()`, ocultar fondo y jugador y fijar `GamePlayState.Intro`.
4. Implementar `BuildChamber(int index)`:
   - Limpiar raíces previas (`SetActive(false)` + `Destroy`) para evitar duplicación de entidades.
   - Activar fondo y jugador, reproducir `PlayChamberMusic(index)`, ajustar gravedad (`1.8f` en cámaras 1–5; `1.2f` en cámaras 6–7) y construir geometría, botones, llaves, plataformas, centinelas y portal (con *wrappers* de perspectiva `RingTilt` y `VortexTilt`).
5. Implementar `EnterIntroMode()` para el Reset de consola (`ESC`).

---

## Paso 7: Intro Cinemática, Instructivo y HUD Estilo SNES (`IntroScreen.cs` y `ChamberHUD.cs`)

1. **`IntroScreen.cs`:**
   - Renderizar en `OnGUI()` solo durante `Intro` y `TitleInstructions`.
   - Aplicar *scanlines* CRT con una textura `1×2` repetida y paneles índigo oscuro con borde cian.
   - En `Intro` (`14.2 s`, saltable con `Enter/Espacio`): reproducir `PlayIntroJingle()`, mostrar las 3 tarjetas narrativas con tecleo armónico (`GetHarmonicBlipPitch`) y cerrar con el *zoom-slam* del logo `vortex7_logo.png`.
   - En `TitleInstructions`: mostrar `bg_title_cover.png`, logo flotante, panel `CÓMO JUGAR` con íconos y `PRESS ENTER` parpadeando; al confirmar, reproducir `PlayPressEnter()`, hacer flash de `0.35 s` y llamar a `StartGameFromTitle()`.
2. **`ChamberHUD.cs`:**
   - Renderizar el panel superior SNES (`520×92 px`) con `PressStart2P` y `DotGothic16`, corazones, contadores y cronómetro.
   - Gestionar `ESC` (Reset de consola), `P` (Pausa), cuenta regresiva real de 10 s en `GameOver` con `Time.realtimeSinceStartupAsDouble` + `Enter` para reintentar, y pantalla de Victoria (`¡FELICIDADES!`).
