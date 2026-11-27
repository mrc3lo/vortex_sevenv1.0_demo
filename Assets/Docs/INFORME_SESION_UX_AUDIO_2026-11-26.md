# Informe de Sesión — Experiencia de Usuario, Arte, Audio y Pulido Final (Vortex 7)

**Fecha:** 26 de noviembre de 2026  
**Motor:** Unity 6 (`6000.6.7f1`)  
**Estado de compilación:** 0 errores y 0 advertencias (`Unity_GetConsoleLogs`)

---

## 1. Resumen Ejecutivo

Durante esta sesión se transformó **Vortex 7** en una experiencia completa con identidad de **Super Nintendo (años 90)**: se incorporó arte de portada y logo estilo 16-bit, tipografías pixel libres de licencia, una intro cinemática dramática, pantalla de instructivo con `PRESS ENTER`, rediseño completo del HUD, controles ergonómicos (`P` para pausa, `ESC` como reset de consola), cuenta regresiva real de 10 segundos en Game Over, espectáculo visual en el Portal de Descenso y una banda sonora dinámica de 7 pistas progresivas con alarma y explosión en los últimos 10 segundos.

---

## 2. Gráficas, Tipografías y Estética SNES

| Elemento | Archivo | Detalle |
| :--- | :--- | :--- |
| **Logo del juego** | `Assets/Art/UI/vortex7_logo.png` | Logo estilo 16-bit (*VORTEX 7*) en PNG transparente (`1266×532`) con acabados cromados, cian y violeta neón. |
| **Portada / Fondo de título** | `Assets/Art/Backgrounds/bg_title_cover.png` | Ilustración 16:9 con el astronauta frente al vórtice púrpura/cian y plataformas flotantes. |
| **Fuentes Pixel (OFL)** | `Assets/Art/UI/Fonts/PressStart2P-Regular.ttf`<br>`Assets/Art/UI/Fonts/DotGothic16-Regular.ttf` | Tipografías retro libres para uso comercial; aplicadas en Intro, Instructivo, HUD y Modales. |
| **Efecto CRT** | `Assets/Scripts/IntroScreen.cs` | *Scanlines* horizontales procedimentales y paneles índigo oscuro (`#0B0520`) con borde cian (`#5EFCE8`). |

---

## 3. Flujo de Entrada, Controles y UX

### 3.1. Intro Cinemática + Instructivo (`IntroScreen.cs` y `GameManager.cs`)
- Agregados los estados `GamePlayState.Intro` y `GamePlayState.TitleInstructions` en `GameManager.cs`.
- **Intro (`14.2 s`, saltable con `Enter` o `Espacio`):**
  - *Fade-in* lento desde negro al espacio profundo.
  - Tres tarjetas narrativas progresivas con texto tipo máquina de escribir:
    1. `AÑO 2194 — SECTOR PROFUNDO` / `ESTACIÓN ESPACIAL VORTEX`
    2. `ALERTA CRÍTICA` / `EL NÚCLEO HA ENTRADO EN COLAPSO. LA ENERGÍA DEL VÓRTICE ES INESTABLE.`
    3. `PROTOCOLO DE ESCAPE` / `ACCIONA EL SWITCH, ENCUENTRA LA(S) LLAVE(S). ATRAVIESA LAS 7 CÁMARAS. SOBREVIVE.`
  - Impacto final (`11.4 s`) con destello y *zoom-slam* del logo `VORTEX 7`.
- **Pantalla de Título + Instructivo:**
  - Muestra la portada, el logo flotante, el panel `CÓMO JUGAR` con los íconos de UI (`A/D o Flechas`, `Espacio/W/↑`, `E`, `Llaves`, `Portal`, `P / Esc`) y el texto **`PRESS ENTER`** parpadeando.

### 3.2. Rediseño del HUD y Controles (`ChamberHUD.cs`)
- Panel superior reestilizado al formato SNES (`520×92 px`), eliminando la barra redundante de controles.
- **Reasignación ergonómica de teclas:**
  - Se eliminó la tecla `R` para evitar reinicios accidentales al presionar `E`.
  - **`P`:** Pausa / Reanudar (también pausa/reanuda la música de cámara).
  - **`ESC`:** **Reset de Consola** (`GameManager.ConsoleReset()`), que limpia la cámara actual (`GameBootstrap.EnterIntroMode()`), reinicia puntaje y vidas y regresa a la intro (`IntroScreen.ResetIntro()`).

### 3.3. Game Over con Cuenta Regresiva Real y Victoria
- **Game Over (`¡SIN VIDAS!`):** cuenta regresiva de **10 segundos de reloj humano** usando `Time.realtimeSinceStartupAsDouble` (inmune a variaciones de fotogramas), con opción de presionar **`Enter`** para reintentar desde la Cámara 1 o regresar automáticamente a la intro al llegar a `0`.
- **Victoria (`¡FELICIDADES!`):** corregida la condición de carrera durante los `0.8 s` de transición del portal (`GameManager.PauseTimer()` + inmunidad en `PlayerHealth.TakeDamage` mientras `DescentPortal.IsTransitioning` es verdadero), asegurando que al cruzar el séptimo portal siempre aparezca la pantalla **`¡FELICIDADES!`** con puntaje, medalla de rango y reinicio con `Enter`.

---

## 4. Portal de Descenso (`DescentPortal.cs` y `GameBootstrap.cs`)

- **Oculto hasta cumplir requisitos:** corregido el orden de inicialización mediante `DescentPortal.InitializeVisuals(ringObj, vortexObj)` para que el portal permanezca invisible hasta activar todos los botones y llaves de la cámara.
- **Rotación en perspectiva y espectáculo:**
  - Implementados *wrappers* de inclinación elíptica (`RingTilt` y `VortexTilt`) para que las dos formas giren limpiamente en 2D sin deformarse.
  - Al activarse, emerge con curva *overshoot* (`0.75 s`) y chispas ascendentes (`ParticleSystem` en cian y violeta).
  - **El Anillo (`Ring`)** permanece siempre visible girando a `-65°/s`, mientras **la Espiral (`Vortex`)** gira a `+260°/s` alternando su escala, color y orden de capa (`sortingOrder` `14 ↔ 16`) sobre el anillo.

---

## 5. Audio, Música Progresiva y Tensión (`SoundManager.cs`)

| Audio | Archivo(s) | Función |
| :--- | :--- | :--- |
| **Música de Intro** | `Assets/Audio/SFX/sfx_intro_jingle.wav` | Pieza de `14.2 s` inspirada en **The Beatles** (*Cm → Cm(maj7) → Cm7 → Cm6 → Fm → Ddim7 → G7*) que rompe la tormenta en un **`Cmaj7`** luminoso al aparecer el logo. |
| **Tecleo Armónico** | `Assets/Audio/SFX/sfx_text_blip.wav` | Blip afinado en Do5 (`523.25 Hz`) con *pitch* dinámico en `blipSource` adaptado al acorde activo de cada tarjeta. |
| **Confirmación** | `Assets/Audio/SFX/sfx_press_enter.wav` | Sonido 16-bit ascendente al presionar `Enter`. |
| **7 Pistas por Cámara** | `Assets/Audio/Music/bgm_chamber_1.wav` .. `7.wav` | Loops sin cortes derivados del motivo principal, escalando de `96 BPM` (Cámara 1) a `146 BPM` (Cámara 7). |
| **Alarma y Explosión** | `Assets/Audio/SFX/sfx_alarm_urgent.wav`<br>`Assets/Audio/SFX/sfx_time_explosion.wav` | En los últimos 10 s, la música acelera su *pitch* (`1.0x → 1.45x`), la alarma acelera su pulso (`0.95 s → 0.35 s`) y al llegar a `0` estalla una explosión 16-bit. |
