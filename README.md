<div align="center">

<img src="Assets/Art/UI/vortex7_logo.png" alt="Vortex 7 Logo" width="460"/>

### *Año 2194. El núcleo colapsa. 7 cámaras. Un solo descenso.*

**Plataformas 2D de acción, puzles y precisión con alma de Super Nintendo (16-bit), banda sonora dinámica y demo jugable en navegador.**

[![Jugar Demo WebGL](https://img.shields.io/badge/▶%20JUGAR%20DEMO%20AHORA-WebGL%20en%20GitHub%20Pages-5EFCE8?style=for-the-badge&labelColor=0B0520)](https://mrc3lo.github.io/vortex_sevenv1.0_demo/)
[![Unity 6](https://img.shields.io/badge/Motor-Unity%206%20(6000.6.7f1%20URP%202D)-B983FF?style=for-the-badge&labelColor=0B0520)](https://unity.com/)
[![Estado](https://img.shields.io/badge/Estado-Vertical%20Slice%20v1.0%20Jugable-00E676?style=for-the-badge&labelColor=0B0520)](#4-estado-de-implementación-respecto-al-gdd)

<br/>

<img src="game_view_perfect.png" alt="Vortex 7 Gameplay Screenshot" width="820"/>

</div>

---

## 1. La Propuesta e Historia

El mercado indie de plataformas de precisión (*Celeste*, *Shovel Knight*, *The Messenger*) demuestra una demanda constante por experiencias **exigentes, responsivas y con estética retro auténtica**. **Vortex 7** combina la nostalgia visual y sonora de la era **SNES de los años 90** con controles modernos de alta precisión (*Coyote Time*, *Jump Buffer*, salto de altura variable y física de baja gravedad).

En el año **2194**, el núcleo de la **Estación Espacial Vortex** ha entrado en colapso crítico. Encarnas a un astronauta atrapado en las profundidades de la estación que debe descender a través de **7 cámaras secuenciales** cada vez más hostiles, activando interruptores murales y recolectando llaves de energía para habilitar el portal del suelo antes de que los enemigos, los obstáculos o el temporizador agoten tus **3 vidas**.

Desarrollado en **Unity 6 (`6000.6.7f1`, URP 2D)** por **Marcelo Díaz Flores** para la asignatura **Desarrollo de Video Juegos (TILE22 · INACAP)**, el proyecto cuenta con un **Vertical Slice v1.0 100% jugable en navegador (WebGL)** y sirve como base validada para escalar hacia una **versión comercial completa** orientada a **Steam (PC/Mac/Linux)** y **Nintendo Switch**.

---

## 2. Cómo se juega

### Opción 1: Directo en tu Navegador (WebGL — Recomendado)
👉 **[https://mrc3lo.github.io/vortex_sevenv1.0_demo/](https://mrc3lo.github.io/vortex_sevenv1.0_demo/)**

### Opción 2: Ejecutar en Unity Editor
1. Clonar el repositorio:
   ```bash
   git clone https://github.com/mrc3lo/vortex_sevenv1.0_demo.git
   ```
2. Abrir el proyecto en **Unity `6000.6.7f1`** (Unity 6, URP 2D).
3. Abrir la escena [`Assets/Scenes/SampleScene.unity`](Assets/Scenes/SampleScene.unity) y presionar **Play**.

### Flujo de una partida
1. **Intro cinemática (`14,2 s`):** Secuencia narrativa en 3 tarjetas con tecleo armónico (saltable con `Enter` o `Espacio`).
2. **Pantalla de título e instructivo:** Portada 16-bit, controles y aviso `PRESS ENTER` parpadeante para iniciar en la Cámara 1.
3. **Objetivo en cada cámara:**
   - **Activa todos los interruptores murales** requeridos presionando `E` cerca del panel.
   - **Recolecta todas las llaves de energía** sorteando plataformas móviles, pinchos y drones *Centinela*.
   - **Alcanza el Portal de Descenso** que emerge en el suelo antes de que el temporizador llegue a cero (Cámaras 4 a 7).
4. **Victoria o Derrota:**
   - **Victoria:** Cruzar el portal de la Cámara 7 con al menos 1 vida muestra tu puntaje final y medalla (**Bronce**, **Plata** u **Oro**).
   - **Derrota (`¡SIN VIDAS!`):** Al perder tus 3 vidas inicia una cuenta regresiva arcade de `10 s` para reintentar al instante con `Enter` o volver a la intro.

### Controles

| Acción | Teclado | Gamepad |
| :--- | :--- | :--- |
| **Moverse** | `A / D` o `Flechas Izq / Der` | Stick Izquierdo / D-Pad |
| **Saltar (altura variable)** | `Espacio` / `W` / `↑` | Botón Sur / D-Pad Arriba |
| **Activar Botón Mural** | `E` (a `≤ 1,2 u` del panel) | Botón Oeste / RT |
| **Pausar / Reanudar** | `P` | — |
| **Reset de Consola (Intro)** | `Esc` | — |
| **Saltar Intro / Confirmar / Reintentar** | `Enter` *(o `Espacio` en la intro)* | — |

### Progresión de las 7 cámaras y tres biomas

| Cámara | Bioma / Sector | Gravedad | Botones | Llaves | Centinelas | Plat. Móviles | Tiempo | Música |
| :---: | :--- | :---: | :---: | :---: | :---: | :---: | :---: | :---: |
| **1** | **Cámara Estable** *(Tutorial)* | Estándar (`1.8`) | 1 | 0 | 0 | 0 | Sin límite | `96 BPM` |
| **2** | **Cámara Estable** | Estándar (`1.8`) | 2 | 1 | 0 | 0 | Sin límite | `104 BPM` |
| **3** | **Foso de Arrastre** | Estándar (`1.8`) | 2 | 1 | 1 | 1 | Sin límite | `114 BPM` |
| **4** | **Foso de Arrastre** | Estándar (`1.8`) | 3 | 1 | 2 | 1 | `60 s` | `122 BPM` |
| **5** | **Foso de Arrastre** | Estándar (`1.8`) | 3 | 2 | 2 | 2 | `50 s` | `130 BPM` |
| **6** | **Núcleo Inestable** | **Baja (`1.2`)** | 4 | 2 | 3 | 0 | `45 s` | `138 BPM` |
| **7** | **Núcleo Inestable** *(Final)* | **Baja (`1.2`)** | 4 | 3 | 4 | 2 | `40 s` | `146 BPM` |

### Sistema de puntuación y rangos

| Evento | Efecto |
| :--- | :--- |
| Activar un botón mural por primera vez | `+25 pts` |
| Recoger una llave de energía | `+100 pts` |
| Cruzar el Portal de Descenso | `+500 pts` |
| Tiempo restante al completar (Cámaras 4–7) | `+10 pts` por segundo entero restante |
| Recibir daño / perder una vida | `-50 pts` *(reversión del intento; nunca baja de `0`)* |

- **Rangos al ganar:** **Bronce** (`0 – 4.499 pts`) · **Plata** (`4.500 – 5.999 pts`) · **Oro** (`≥ 6.000 pts`).

---

## 3. Galería del Prototipo

<div align="center">

| Portada & Título 16-bit | Bioma: Cámara Estable |
| :---: | :---: |
| <img src="Assets/Art/Backgrounds/bg_title_cover.png" width="400"/> | <img src="Assets/Art/Backgrounds/bg_chamber_stable.png" width="400"/> |

| Bioma: Foso de Arrastre | Bioma: Núcleo Inestable |
| :---: | :---: |
| <img src="Assets/Art/Backgrounds/bg_chamber_haul.png" width="400"/> | <img src="Assets/Art/Backgrounds/bg_chamber_core.png" width="400"/> |

</div>

---

## 4. Estado de Implementación respecto al GDD

A continuación se contrasta cada mecánica definida en el **Game Design Document original (Evaluación 1)** contra la implementación real en `Assets/Scripts/`.

### ✅ Mecánicas del GDD implementadas

| Mecánica (GDD) | Estado | Implementación real en código |
| :--- | :---: | :--- |
| **Movimiento horizontal y límites laterales** | ✅ | `PlayerController2D.cs` + muros laterales (`Wall_Left` / `Wall_Right`) en `GameBootstrap.cs`. |
| **Salto desde suelo (sin doble salto) y velocidad terminal** | ✅ | `PlayerController2D.cs`: detección de suelo con `BoxCastAll`, sin doble salto, caída limitada a `-12 u/s`. |
| **Botones murales (`E`, `1,2 u`, `0,5 s` cooldown)** | ✅ | `WallButton.cs` y `PlayerController2D.cs`: activación permanente por intento, `+25 pts`, cantidades `1, 2, 2, 3, 3, 4, 4`. |
| **Llaves de energía (`0,6 u` diámetro, auto-recogida)** | ✅ | `EnergyKey.cs`: `CircleCollider2D` de radio `0,3 u`, `+100 pts`, cantidades `0, 1, 1, 1, 2, 2, 3`. |
| **Portal de descenso (`2 u × 0,5 u`, `0,8 s` transición)** | ✅ | `DescentPortal.cs`: oculto hasta cumplir requisitos, pausa el reloj, bloquea controles, suma `+500 pts` y avanza de cámara o muestra Victoria. |
| **Enemigo Centinela** | ✅ | `SentinelEnemy.cs`: patrulla horizontal a `2 u/s`, pausa de `0,5 s` en extremos, indestructible, quita 1 vida al contacto (`0, 0, 1, 2, 2, 3, 4` por cámara). |
| **Pinchos fijos (`1 u` de ancho)** | ✅ | `HazardSpikes.cs` + `GameBootstrap.cs`: obstáculos fijos indestructibles en el foso central que quitan 1 vida al contacto. |
| **Vacío inferior (`y < -12 u`)** | ✅ | `PlayerController2D.cs` (`fallDeathThreshold = -12f`): quita 1 vida y reinicia la cámara. |
| **Temporizador (Cámaras 4 a 7)** | ✅ | `GameManager.cs`: `60 s`, `50 s`, `45 s` y `40 s`; se pausa al pausar/entrar al portal; al llegar a `0` resta 1 vida y reinicia; otorga `+10 pts/s` restante. |
| **Vidas, daño, invulnerabilidad y reversión de puntos** | ✅ | `PlayerHealth.cs` y `GameManager.cs`: `3` vidas, `1,0 s` de bloqueo de controles, `1,5 s` de invulnerabilidad, reinicio de objetos/tiempo y `-50 pts` revirtiendo puntos del intento fallido. |
| **Tres ambientes con impacto jugable** | ✅ | `GameBootstrap.cs` y `MovingPlatform.cs`: *Cámara estable* (base), *Foso de arrastre* (plataformas móviles a `1,5 u/s` con pausa `0,5 s` que transportan al jugador) y *Núcleo inestable* (baja gravedad `1.2` + contrarreloj). |
| **Sistema de puntuación y rangos (Bronce / Plata / Oro)** | ✅ | `GameManager.cs` y `ChamberHUD.cs`: reglas exactas del GDD y medallas gráficas al ganar. |

### 🔧 Mecánicas del GDD implementadas con ajustes (y por qué)

| Elemento | Especificación en GDD | Implementación final | Por qué se ajustó |
| :--- | :--- | :--- | :--- |
| **Física de movimiento y salto** | `5 u/s`, acel. `20 u/s²`, frenado `25 u/s²`, salto rígido `8 u/s`. | `5,5 u/s`, acel. `25 u/s²`, frenado `30 u/s²`, salto `10 u/s` + **Coyote Time (`0,15 s`)**, **Jump Buffer (`0,15 s`)** y **salto variable** (`0,65x`). | En *playtesting*, el salto rígido resultaba demasiado punitivo en plataformas móviles y brechas con pinchos; estos ajustes estándar de precisión mejoran el *game feel* sin alterar los puzles. |
| **Tecla de Pausa vs. Reset** | `Esc` abre el menú de pausa. | `P` pausa/reanuda (con *Continuar*, *Reiniciar Nivel* y *Reset Consola*); `Esc` ejecuta *Reset de Consola* (vuelve a Intro). | En **WebGL**, la tecla `Esc` es interceptada por el navegador (p. ej. salir de pantalla completa); separar la pausa en `P` evita conflictos de UX en web. |
| **Pantalla de Derrota (`Game Over`)** | Mostrar puntaje durante `3 s` y volver al menú. | Cuenta regresiva arcade de `10 s` con `Enter` para reintentar al instante (y retorno automático a la intro al llegar a `0`). | `3 s` eran muy breves para leer puntaje y cámara alcanzada; los `10 s` con reintento rápido reducen la fricción y refuerzan el estilo arcade SNES. |
| **Aparición del portal** | Animación de `0,6 s`. | Animación de `0,75 s` con curva *overshoot*, doble rotación (anillo + vórtice) y partículas. | Da mayor legibilidad e impacto visual al desbloqueo de la salida. |
| **Recorridos de Centinelas y plataformas móviles** | `6 u` fijos para Centinelas y `4 u` para plataformas móviles. | Valores por defecto `6 u` / `4 u` en scripts, calibrados por cámara (`3,5–5 u` en Centinelas; `3,5–4 u` en plataformas) en `GameBootstrap.cs`. | Se adaptaron a la geometría de cada cámara para evitar colisiones con muros o superposiciones en niveles con 3 o 4 drones. |

### ❌ Mecánicas del GDD NO implementadas (y por qué)

| Mecánica / Requisito del GDD | Motivo de no implementación |
| :--- | :--- |
| **Creación libre de dos portales conectados por el jugador** *(GDD §5 — Alcance)* | **Descartada deliberadamente desde el diseño.** Transformar posiciones, dirección, cámara e impulso entre dos superficies arbitrarias multiplica la complejidad técnica y los casos de prueba. Se reemplazó por un portal fijo de salida en el suelo para asegurar un prototipo estable dentro del alcance académico. |
| **Velocidad máxima de caída diferenciada en *Núcleo Inestable* (`9 u/s`)** *(GDD §3 — Ambientes)* | La gravedad sí baja de `1.8` a `1.2` en Cámaras 6 y 7, pero se mantuvo el límite terminal global (`-12 u/s` en `PlayerController2D.cs`). En cámaras compactas, la baja gravedad ya entrega saltos largos y flotantes sin volver artificialmente lento el descenso bajo contrarreloj (`45 s` / `40 s`). |
| **Validación de licencia y logro externo "Cruzar los siete portales"** *(GDD §1.5 — Modelo de negocio)* | Corresponde exclusivamente a una versión comercial de pago único (tienda/SDK externo). Se omitió deliberadamente para que el prototipo funcione 100% *offline* / WebGL sin servidor ni dependencias externas. |
| **Botón gráfico "Menú" en la pantalla de Victoria** *(GDD §4.2 — Tabla 2)* | El modal de Victoria prioriza **"Jugar de nuevo (`Enter`)"**; el regreso al título/intro se resuelve con la tecla global `Esc` (*Reset de Consola*), simplificando el layout `OnGUI`. |
| **Binarios empaquetados offline (Windows/macOS 1920×1080)** *(GDD §1.3 — Plataforma)* | Se priorizó la **build WebGL en GitHub Pages** junto con el código fuente completo en Unity 6 para evaluación inmediata en cualquier navegador sin descargas ni alertas de firma del SO (Gatekeeper / SmartScreen). |

---

## 5. Tracción Técnica y Extras Construidos

Más allá del GDD base, la demo v1.0 resuelve pilares completos de producción:

- **Ciclo Arcade Completo:** Intro cinemática saltable de `14,2 s`, pantalla de título con *PRESS ENTER* parpadeante, 7 cámaras jugables, Pausa (`P`), Reset de consola (`Esc`), cuenta regresiva de *Game Over* (`10 s`) y pantalla de Victoria con medallas.
- **Game Feel Moderno:** Física responsiva con *Coyote Time*, *Jump Buffer*, plataformas atravesables desde abajo (`PlatformEffector2D`), volteo de sprite en tiempo real y soporte nativo para **Teclado y Gamepad** (Unity Input System).
- **Banda Sonora Dinámica e Ingeniosa:**
  - Tema de intro con progresión armónica inspirada en *The Beatles* (`Cm → Cm(maj7) → Cm7 → Cm6 → Fm → Ddim7 → G7 → Cmaj7`).
  - **Tecleo armónico en tiempo real:** Cada *blip* de texto en la intro ajusta su tono automáticamente a las notas del acorde que suena en ese instante.
  - **7 pistas musicales progresivas** que escalan de `96 BPM` (Cámara 1) a `146 BPM` (Cámara 7).
  - **Sistema de urgencia:** En los últimos `10 s`, la alarma acelera su cadencia (`0,95 s → 0,35 s`) y la música aumenta su *pitch/tempo* hasta `1,45x`.
- **Arquitectura Modular en Unity 6 (`6000.6.7f1`, URP 2D):** 13 scripts con responsabilidades separadas:
  - *Núcleo y Flujo:* `GameBootstrap.cs`, `GameManager.cs`, `IntroScreen.cs`, `ChamberHUD.cs`, `SoundManager.cs`
  - *Jugador:* `PlayerController2D.cs`, `PlayerHealth.cs`
  - *Interactuables y Obstáculos:* `WallButton.cs`, `EnergyKey.cs`, `DescentPortal.cs`, `MovingPlatform.cs`, `SentinelEnemy.cs`, `HazardSpikes.cs`

---

## 6. Visión Comercial: De Demo v1.0 a Lanzamiento Completo (v2.0)

> **Buscamos socios estratégicos e inversionistas** para escalar este prototipo validado hacia una **versión comercial completa** orientada a **Steam (PC/Mac/Linux)** y **Nintendo Switch**.

| Área | Demo Actual (`v1.0`) | Versión Comercial Completa (`v2.0`) |
| :--- | :--- | :--- |
| **Contenido** | 7 cámaras (3 biomas) | **30+ cámaras** en 5 sectores + niveles secretos y modo *New Game+* |
| **Combate y Jefes** | Dron *Centinela* + peligros ambientales | **5 Boss Fights** únicos al final de cada sector + nuevos arquetipos de enemigos |
| **Mecánicas** | Botones, llaves, plataformas, baja gravedad | **Creación táctica de portales**, mejoras de traje (*dash* / doble salto) y coleccionables |
| **Arte y VFX** | Sprites 16-bit y scanlines CRT | *Spritesheets* multi-frame completos, cinemáticas pixel-art e iluminación dinámica URP 2D |
| **Competitivo** | Ranking local (Bronce / Plata / Oro) | **Tablas de clasificación globales (Speedrun)**, logros y modo *Time Attack* |
| **Plataformas** | WebGL (Navegador) & Editor | **Steam (Windows / macOS / Linux)** y **Nintendo Switch** |

### Roadmap de Producción y Uso de Fondos

```text
[FASE 1: Vertical Slice v1.0] ──► [FASE 2: Producción] ──► [FASE 3: Pulido & Audio] ──► [FASE 4: Lanzamiento]
       ✅ COMPLETADA                 Meses 1 – 4               Meses 5 – 6                Meses 7 – 8
  • Core Loop & Física 2D       • 30+ niveles y 5 Bosses  • OST extendida y mastering  • Steam Next Fest & PR
  • Intro & Audio Reactivo      • Nuevas mecánicas        • QA, balance y Speedrun     • Release Steam & Switch
  • Build WebGL en vivo         • Spritesheets avanzados  • Integración SDKs           • Soporte post-lanzamiento
```

- **40% Arte, Animación & Diseño de Niveles:** *Spritesheets* profesionales, jefes finales, fondos con *parallax* y diseño de +30 cámaras.
- **30% Ingeniería & Porting:** Nuevas mecánicas, IA de jefes, integración de Steamworks / consolas y optimización.
- **15% Música & Diseño Sonoro:** Expansión de la banda sonora dinámica y masterización profesional.
- **15% QA, Marketing & Lanzamiento:** Pruebas de usabilidad, tráiler oficial, Steam Next Fest y difusión.

### Niveles de Respaldo e Inversión (Tiers)

| Nivel | Perfil | Beneficios Incluidos |
| :--- | :--- | :--- |
| **Cadete Orbital** | Early Backer | Copia digital del juego en lanzamiento + acceso a builds Beta privadas. |
| **Ingeniero de Vórtice** | Supporter | Todo lo anterior + Banda Sonora Original (OST) digital + tu nombre en los créditos. |
| **Comandante de Sector** | VIP / Collector | Todo lo anterior + Libro de Arte & GDD digital + diseño de una placa/terminal conmemorativa dentro de una cámara. |
| **Productor Ejecutivo** | Inversionista / Publisher | Acceso directo al repositorio privado y *roadmap*, crédito destacado de **Productor Ejecutivo**, reuniones mensuales de avance y **acuerdo de retorno / *revenue-share* o co-publicación** a definir. |

---

## 7. Créditos y Contacto

- **Creador y Desarrollador Principal:** Marcelo Díaz Flores ([@mrc3lo](https://github.com/mrc3lo))
- **Asignatura:** TILE22 · Desarrollo de Video Juegos — INACAP, Sede San Pedro de la Paz
- **Documentación Técnica y Diseño:** Consulta el [Game Design Document (GDD v2.0)](Assets/Docs/GDD_VORTEX_7_V2.md) incluido en el repositorio.
- **Contacto para Inversionistas y Publishers:** Abre un *Issue* o contáctame a través de mi perfil de GitHub [@mrc3lo](https://github.com/mrc3lo).

---

<div align="center">

**VORTEX 7** · *16-Bit Precision Platformer* · Desarrollado con Unity 6

</div>
