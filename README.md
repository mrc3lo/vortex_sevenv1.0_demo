<div align="center">

<img src="Assets/Art/UI/vortex7_logo.png" alt="Vortex 7 Logo" width="460"/>

### *Año 2194. El núcleo colapsa. 7 cámaras. Un solo descenso.*

**Plataformas 2D de acción y precisión con alma de Super Nintendo (16-bit), banda sonora dinámica y demo jugable en navegador.**

[![Jugar Demo WebGL](https://img.shields.io/badge/▶%20JUGAR%20DEMO%20AHORA-WebGL%20en%20GitHub%20Pages-5EFCE8?style=for-the-badge&labelColor=0B0520)](https://mrc3lo.github.io/vortex_sevenv1.0_demo/)
[![Unity 6](https://img.shields.io/badge/Motor-Unity%206%20(URP%202D)-B983FF?style=for-the-badge&labelColor=0B0520)](https://unity.com/)
[![Estado](https://img.shields.io/badge/Estado-Vertical%20Slice%20v1.0%20Jugable-00E676?style=for-the-badge&labelColor=0B0520)](#lo-que-ya-est%C3%A1-construido-tracci%C3%B3n-t%C3%A9cnica)

<br/>

<img src="game_view_perfect.png" alt="Vortex 7 Gameplay Screenshot" width="820"/>

</div>

---

## La Propuesta: ¿Por qué *Vortex 7*?

El mercado indie de plataformas de precisión (*Celeste*, *Shovel Knight*, *The Messenger*) demuestra una demanda constante por experiencias **exigentes, responsivas y con estética retro auténtica**. **Vortex 7** combina la nostalgia visual y sonora de la era **SNES de los años 90** con controles modernos de alta precisión (*Coyote Time*, *Jump Buffer*, salto de altura variable y física de baja gravedad).

A diferencia de proyectos en etapa de idea o simple arte conceptual, **Vortex 7 ya cuenta con un Vertical Slice v1.0 100% jugable en navegador (WebGL)**, con arquitectura modular en Unity 6, ciclo completo de juego, sistema de puntuación competitiva y una identidad audiovisual cohesiva.

> **Buscamos socios estratégicos e inversionistas** para escalar este prototipo validado hacia una **versión comercial completa** orientada a **Steam (PC/Mac/Linux)** y **consolas (Nintendo Switch)**.

---

## La Historia y Experiencia de Juego

En el año **2194**, el núcleo de la **Estación Espacial Vortex** ha entrado en colapso crítico. Encarnas a un astronauta atrapado en las profundidades de la estación que debe descender a través de cámaras secuenciales cada vez más hostiles:

1. **Activa los interruptores murales** para desbloquear la energía del sector.
2. **Recolecta las llaves de energía** sorteando plataformas móviles, pinchos y drones *Centinela*.
3. **Alcanza el Portal de Descenso** antes de que el temporizador llegue a cero y el vórtice colapse.

### Tres Biomas, Físicas Cambiantes
| Sector | Cámaras | Gravedad | Desafío Principal |
| :--- | :---: | :---: | :--- |
| **Cámara Estable** | 1 – 2 | Estándar (`1.8`) | Introducción fluida a mecánicas de switch, llaves y salto de precisión. |
| **Foso de Arrastre** | 3 – 5 | Estándar (`1.8`) | Plataformas móviles, patrullas de *Centinelas* y presión de reloj (`60s` → `50s`). |
| **Núcleo Inestable** | 6 – 7 | **Baja Gravedad (`1.2`)** | Saltos extendidos, múltiples enemigos, plataformas y contrarreloj extremo (`45s` → `40s`). |

---

## Galería del Prototipo

<div align="center">

| Portada & Título 16-bit | Bioma: Cámara Estable |
| :---: | :---: |
| <img src="Assets/Art/Backgrounds/bg_title_cover.png" width="400"/> | <img src="Assets/Art/Backgrounds/bg_chamber_stable.png" width="400"/> |

| Bioma: Foso de Arrastre | Bioma: Núcleo Inestable |
| :---: | :---: |
| <img src="Assets/Art/Backgrounds/bg_chamber_haul.png" width="400"/> | <img src="Assets/Art/Backgrounds/bg_chamber_core.png" width="400"/> |

</div>

---

## Lo que ya está construido (Tracción Técnica)

Un inversionista no financia promesas; financia ejecución comprobada. Esta demo v1.0 ya resuelve los pilares más complejos del desarrollo:

- **Ciclo Arcade Completo:** Intro cinemática saltable de `14.2 s` con tarjetas narrativas, pantalla de título con *PRESS ENTER* parpadeante, 7 cámaras jugables, Pausa (`P`), Reset de consola (`Esc`), cuenta regresiva de *Game Over* (`10 s`) y pantalla de Victoria con medallas (**Bronce**, **Plata**, **Oro**).
- **Game Feel Moderno:** Física responsiva con *Coyote Time*, *Jump Buffer*, aceleración/frenado calibrados, volteo de sprite en tiempo real y soporte nativo para **Teclado y Gamepad** (Unity Input System).
- **Banda Sonora Dinámica e Ingeniosa:**
  - Tema de intro con progresión armónica inspirada en *The Beatles* (`Cm → Cm(maj7) → Cm7 → Cm6 → Fm → Ddim7 → G7 → Cmaj7`).
  - **Tecleo armónico en tiempo real:** Cada *blip* de texto en la intro ajusta su tono automáticamente a las notas del acorde que suena en ese instante.
  - **7 pistas musicales progresivas** que escalan de `96 BPM` (Cámara 1) a `146 BPM` (Cámara 7).
  - **Sistema de urgencia:** En los últimos `10 s`, la alarma acelera su cadencia y la música aumenta su *pitch/tempo* hasta `1.45x`.
- **Arquitectura Escalable en Unity 6 (`6000.6.7f1`, URP 2D):** 13 scripts modulares (`GameManager`, `GameBootstrap`, `IntroScreen`, `PlayerController2D`, `PlayerHealth`, `SoundManager`, `ChamberHUD`, entre otros) con responsabilidades separadas y despliegue directo a WebGL.

---

## La Oportunidad: De Demo v1.0 a Lanzamiento Comercial

Con el *core loop*, la física, el sistema de audio reactivo y la identidad visual ya validados, el capital recaudado permitirá transformar las 7 cámaras actuales en un título comercial completo:

| Área | Demo Actual (`v1.0`) | Versión Comercial Completa (`v2.0`) |
| :--- | :--- | :--- |
| **Contenido** | 7 cámaras (3 biomas) | **30+ cámaras** en 5 sectores + niveles secretos y modo *New Game+* |
| **Combate y Jefes** | Dron *Centinela* + peligros ambientales | **5 Boss Fights** únicos al final de cada sector + nuevos arquetipos de enemigos |
| **Mecánicas** | Botones, llaves, plataformas, baja gravedad | **Creación táctica de portales**, mejoras de traje (*dash* / doble salto) y coleccionables |
| **Arte y VFX** | Sprites 16-bit y scanlines CRT | *Spritesheets* multi-frame completos, cinemáticas pixel-art e iluminación dinámica URP 2D |
| **Competitivo** | Ranking local (Bronce / Plata / Oro) | **Tablas de clasificación globales (Speedrun)**, logros y modo *Time Attack* |
| **Plataformas** | WebGL (Navegador) & Editor | **Steam (Windows / macOS / Linux)** y **Nintendo Switch** |

---

## Roadmap de Producción y Uso de Fondos

```text
[FASE 1: Vertical Slice v1.0] ──► [FASE 2: Producción] ──► [FASE 3: Pulido & Audio] ──► [FASE 4: Lanzamiento]
       ✅ COMPLETADA                 Meses 1 – 4               Meses 5 – 6                Meses 7 – 8
  • Core Loop & Física 2D       • 30+ niveles y 5 Bosses  • OST extendida y mastering  • Steam Next Fest & PR
  • Intro & Audio Reactivo      • Nuevas mecánicas        • QA, balance y Speedrun     • Release Steam & Switch
  • Build WebGL en vivo         • Spritesheets avanzados  • Integración SDKs           • Soporte post-lanzamiento
```

### Distribución Estimada del Capital
- **40% Arte, Animación & Diseño de Niveles:** *Spritesheets* profesionales, jefes finales, fondos con *parallax* y diseño de +30 cámaras.
- **30% Ingeniería & Porting:** Nuevas mecánicas, IA de jefes, integración de Steamworks / consolas y optimización.
- **15% Música & Diseño Sonoro:** Expansión de la banda sonora dinámica y masterización profesional.
- **15% QA, Marketing & Lanzamiento:** Pruebas de usabilidad, tráiler oficial, presencia en festivales (Steam Next Fest) y difusión.

---

## Niveles de Respaldo e Inversión (Tiers)

| Nivel | Perfil | Beneficios Incluidos |
| :--- | :--- | :--- |
| **Cadete Orbital** | Early Backer | Copia digital del juego en lanzamiento + acceso a builds Beta privadas. |
| **Ingeniero de Vórtice** | Supporter | Todo lo anterior + Banda Sonora Original (OST) digital + tu nombre en los créditos. |
| **Comandante de Sector** | VIP / Collector | Todo lo anterior + Libro de Arte & GDD digital + diseño de una placa/terminal conmemorativa dentro de una cámara del juego. |
| **Productor Ejecutivo** | Inversionista / Publisher | Acceso directo al repositorio privado y *roadmap*, crédito destacado de **Productor Ejecutivo**, reuniones mensuales de avance y **acuerdo de retorno / *revenue-share* o co-publicación** a definir. |

---

## Cómo Probar la Demo Ahora Mismo

### Opción 1: Directo en tu Navegador (Recomendado)
Haz clic aquí para jugar la versión WebGL sin instalar nada:  
👉 **[https://mrc3lo.github.io/vortex_sevenv1.0_demo/](https://mrc3lo.github.io/vortex_sevenv1.0_demo/)**

### Opción 2: Ejecutar en Unity Editor
1. Clonar el repositorio:
   ```bash
   git clone https://github.com/mrc3lo/vortex_sevenv1.0_demo.git
   ```
2. Abrir el proyecto en **Unity `6000.6.7f1`** (Unity 6).
3. Abrir la escena [`Assets/Scenes/SampleScene.unity`](Assets/Scenes/SampleScene.unity) y presionar **Play**.

### Controles
| Acción | Teclado | Gamepad |
| :--- | :--- | :--- |
| **Moverse** | `A / D` o `Flechas Izq / Der` | Stick Izquierdo / D-Pad |
| **Saltar (altura variable)** | `Espacio` / `W` / `↑` | Botón Sur / D-Pad Arriba |
| **Activar Botón Mural** | `E` | Botón Oeste / RT |
| **Pausar / Reanudar** | `P` | — |
| **Reset de Consola (Intro)** | `Esc` | — |
| **Confirmar / Reintentar** | `Enter` | — |

---

## Contacto para Inversionistas y Publishers

¿Te interesa financiar, co-publicar o conocer los detalles financieros y métricas del proyecto?

- **Creador y Desarrollador Principal:** Marcelo Díaz Flores ([@mrc3lo](https://github.com/mrc3lo))
- **Documentación Técnica y Diseño:** Consulta el [Game Design Document (GDD v2.0)](Assets/Docs/GDD_VORTEX_7_V2.md) incluido en este repositorio.
- **Contacto directo:** Abre un *Issue* o contáctame a través de mi perfil de GitHub [@mrc3lo](https://github.com/mrc3lo) *(puedes agregar aquí tu correo o LinkedIn antes de publicar)*.

---

<div align="center">

**VORTEX 7** · *16-Bit Precision Platformer* · Desarrollado con Unity 6

</div>
