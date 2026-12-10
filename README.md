<div align="center">

<img src="Assets/Art/UI/vortex7_logo.png" alt="Vortex 7 Logo" width="440"/>

### *Año 2194. El núcleo colapsa. 7 cámaras. Un solo descenso.*

**Videojuego 2D de puzles y plataformas de precisión con estética 16-bit (SNES), desarrollado en Unity 6 y jugable directamente en navegador.**

[![Jugar Demo WebGL](https://img.shields.io/badge/▶%20JUGAR%20EN%20NAVEGADOR-WebGL%20GitHub%20Pages-5EFCE8?style=for-the-badge&labelColor=0B0520)](https://mrc3lo.github.io/vortex_sevenv1.0_demo/)
[![Unity 6](https://img.shields.io/badge/Motor-Unity%206%20(6000.6.7f1)-B983FF?style=for-the-badge&labelColor=0B0520)](https://unity.com/)
[![Versión](https://img.shields.io/badge/Versión-v1.0%20Final%20Demo-00E676?style=for-the-badge&labelColor=0B0520)](https://github.com/mrc3lo/vortex_sevenv1.0_demo)

<br/>

<img src="game_view_perfect.png" alt="Vortex 7 Gameplay" width="800"/>

</div>

---

## 1. Descripción del Proyecto

**Vortex 7** es un videojuego 2D de plataformas y puzles de descenso secuencial desarrollado por **Marcelo Díaz Flores** para la asignatura **Desarrollo de Video Juegos (TILE22 · INACAP)**.

En el año **2194**, el núcleo de la Estación Espacial Vortex entra en colapso crítico. El jugador encarna a un astronauta que debe descender a través de **7 cámaras consecutivas**, activando interruptores murales y reuniendo llaves de energía para habilitar el portal del suelo antes de que los enemigos, los obstáculos o el temporizador agoten sus **3 vidas**.

---

## 2. Cómo se juega

### Opciones para ejecutarlo

1. **Directo en navegador (WebGL — Recomendado):**  
   👉 **[https://mrc3lo.github.io/vortex_sevenv1.0_demo/](https://mrc3lo.github.io/vortex_sevenv1.0_demo/)**

2. **Desde Unity Editor:**
   ```bash
   git clone https://github.com/mrc3lo/vortex_sevenv1.0_demo.git
   ```
   - Abrir el proyecto en **Unity `6000.6.7f1`** (URP 2D).
   - Abrir la escena [`Assets/Scenes/SampleScene.unity`](Assets/Scenes/SampleScene.unity) y presionar **Play**.

### Flujo de una partida

1. **Intro cinemática (`14,2 s`):** Presenta el contexto narrativo en 3 tarjetas con tecleo armónico (saltable con `Enter` o `Espacio`).
2. **Pantalla de título e instructivo:** Muestra controles, objetivo y el aviso `PRESS ENTER` para iniciar en la Cámara 1.
3. **Objetivo en cada cámara:**
   - Activa todos los **botones murales** exigidos presionando `E` a corta distancia.
   - Recoge todas las **llaves de energía** requeridas al tocarlas.
   - Evita los **pinchos**, los drones **Centinela** y el **vacío inferior** (`y < -12 u`), y completa el recorrido antes de que expire el **temporizador** (Cámaras 4 a 7).
   - Al cumplir todos los requisitos, aparece el **Portal de Descenso** en el foso central: cae sobre él para avanzar a la siguiente cámara.
4. **Victoria o Derrota:**
   - **Victoria:** Cruzar el portal de la Cámara 7 con al menos 1 vida muestra tu puntaje total y medalla (**Bronce**, **Plata** u **Oro**).
   - **Derrota (`¡SIN VIDAS!`):** Si pierdes tus 3 vidas, inicia una cuenta regresiva arcade de `10 s` para reintentar con `Enter` o regresar a la intro.

### Controles

| Acción | Teclado | Gamepad |
| :--- | :--- | :--- |
| **Moverse** | `A / D` o `Flechas Izq / Der` | Stick Izquierdo / D-Pad |
| **Saltar (altura variable)** | `Espacio` / `W` / `↑` | Botón Sur / D-Pad Arriba |
| **Activar botón mural** | `E` (a `≤ 1,2 u` del panel) | Botón Oeste / RT |
| **Pausar / Reanudar** | `P` | — |
| **Reset de consola (volver a Intro)** | `Esc` | — |
| **Saltar Intro / Confirmar / Reintentar** | `Enter` *(o `Espacio` en la intro)* | — |

### Progresión de las 7 cámaras

| Cámara | Ambiente / Bioma | Gravedad | Botones | Llaves | Centinelas | Plat. Móviles | Tiempo |
| :---: | :--- | :---: | :---: | :---: | :---: | :---: | :---: |
| **1** | Cámara estable (Tutorial) | `1.8` (estándar) | 1 | 0 | 0 | 0 | Sin límite |
| **2** | Cámara estable | `1.8` (estándar) | 2 | 1 | 0 | 0 | Sin límite |
| **3** | Foso de arrastre | `1.8` (estándar) | 2 | 1 | 1 | 1 | Sin límite |
| **4** | Foso de arrastre | `1.8` (estándar) | 3 | 1 | 2 | 1 | `60 s` |
| **5** | Foso de arrastre | `1.8` (estándar) | 3 | 2 | 2 | 2 | `50 s` |
| **6** | Núcleo inestable | `1.2` (baja) | 4 | 2 | 3 | 0 | `45 s` |
| **7** | Núcleo inestable (Final) | `1.2` (baja) | 4 | 3 | 4 | 2 | `40 s` |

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

## 3. Estado de Implementación respecto al GDD

A continuación se contrasta cada mecánica definida en el **Game Design Document original (Evaluación 1)** contra el código final de la demo (`Assets/Scripts/`).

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

---

### 🔧 Mecánicas del GDD implementadas con ajustes (y por qué)

Durante el desarrollo y las pruebas jugables se realizaron ajustes puntuales sobre los parámetros originales del GDD para mejorar la experiencia:

| Elemento | Especificación en GDD | Implementación final | Por qué se ajustó |
| :--- | :--- | :--- | :--- |
| **Física de movimiento y salto** | `5 u/s`, acel. `20 u/s²`, frenado `25 u/s²`, salto rígido `8 u/s`. | `5,5 u/s`, acel. `25 u/s²`, frenado `30 u/s²`, salto `10 u/s` + **Coyote Time (`0,15 s`)**, **Jump Buffer (`0,15 s`)** y **salto variable** (`0,65x`). | En *playtesting*, el salto rígido resultaba excesivamente punitivo en plataformas móviles y saltos sobre pinchos. Estos ajustes estándar de plataformas de precisión (estilo *Celeste*) mejoran la respuesta sin alterar los puzles. |
| **Tecla de Pausa vs. Reset** | `Esc` abre el menú de pausa. | `P` pausa/reanuda (con opciones *Continuar*, *Reiniciar Nivel* y *Reset Consola*); `Esc` ejecuta *Reset de Consola* (volver a Intro). | En la versión **WebGL**, la tecla `Esc` es interceptada por el navegador (p. ej. al salir de pantalla completa). Separar la pausa en `P` evita conflictos en web. |
| **Pantalla de Derrota (`Game Over`)** | Mostrar puntaje durante `3 s` y volver automáticamente al menú. | Cuenta regresiva arcade de `10 s` con `Enter` para reintentar al instante (y retorno automático a la intro al llegar a `0`). | `3 s` resultaban muy cortos para leer puntaje y progreso; los `10 s` con reintento rápido reducen la fricción y refuerzan el estilo arcade SNES. |
| **Aparición del portal** | Animación de `0,6 s`. | Animación de `0,75 s` con curva *overshoot*, doble rotación (anillo + vórtice) y partículas. | Mejora la legibilidad y el impacto visual cuando se desbloquea la salida. |
| **Recorridos de Centinelas y plataformas móviles** | `6 u` fijos para Centinelas y `4 u` para plataformas móviles. | Valores por defecto `6 u` / `4 u` en scripts, calibrados por cámara (`3,5–5 u` en Centinelas; `3,5–4 u` en plataformas) en `GameBootstrap.cs`. | Se ajustaron a la geometría real de cada cámara para evitar que los enemigos atraviesen muros o se superpongan en niveles con 3 o 4 drones. |

> **Extras agregados sobre el GDD original:** despliegue jugable en **WebGL**, soporte nativo de **Gamepad**, plataformas atravesables desde abajo (`PlatformEffector2D`), **intro cinemática de `14,2 s`** con tecleo armónico, **7 pistas musicales progresivas (`96 → 146 BPM`)** con aceleración de urgencia (`1,45x`) y alarma en los últimos `10 s`, y filtro visual *scanlines* CRT.

---

### ❌ Mecánicas del GDD NO implementadas (y por qué)

| Mecánica / Requisito del GDD | Motivo de no implementación |
| :--- | :--- |
| **Creación libre de dos portales conectados por el jugador** *(GDD §5 — Alcance)* | **Descartada deliberadamente desde el diseño.** Transformar posiciones, dirección, cámara e impulso entre dos superficies arbitrarias multiplica la complejidad técnica y los casos de prueba. Se reemplazó por un único portal fijo en el suelo para garantizar un prototipo estable y completo dentro del plazo académico. |
| **Velocidad máxima de caída diferenciada en *Núcleo Inestable* (`9 u/s`)** *(GDD §3 — Ambientes)* | Aunque la gravedad sí se reduce correctamente (`1.8 → 1.2` en Cámaras 6 y 7), se mantuvo el límite terminal global (`-12 u/s` en `PlayerController2D.cs`). En cámaras compactas de una sola pantalla, la gravedad reducida ya genera saltos largos y flotantes sin volver artificialmente lento el descenso al portal bajo presión de tiempo (`45 s` / `40 s`). |
| **Validación de licencia y logro externo "Cruzar los siete portales"** *(GDD §1.5 — Modelo de negocio)* | Corresponde exclusivamente a una distribución comercial de pago único (tienda/SDK externo). Se omitió deliberadamente para mantener el prototipo 100% funcional *offline* y en WebGL sin servidor ni dependencias de terceros. |
| **Botón gráfico "Menú" en la pantalla de Victoria** *(GDD §4.2 — Tabla 2)* | El modal de Victoria prioriza la acción directa **"Jugar de nuevo (`Enter`)"**; volver a la pantalla de título/intro se resuelve mediante la tecla global `Esc` (*Reset de Consola*), simplificando el layout `OnGUI`. |
| **Binarios empaquetados offline (Windows/macOS 1920×1080)** *(GDD §1.3 — Plataforma)* | En el repositorio de entrega se priorizó la **build WebGL publicada en GitHub Pages** junto con el código fuente completo en Unity 6, para permitir jugar y evaluar de inmediato en cualquier equipo sin descargas ni bloqueos de firma del sistema operativo (Gatekeeper / SmartScreen). |

---

## 4. Arquitectura Técnica

El proyecto utiliza una arquitectura modular en **Unity 6 (`6000.6.7f1`, URP 2D, Input System)** donde `GameBootstrap` construye y configura dinámicamente cada cámara a partir de sus parámetros:

- **Núcleo y Flujo:** `GameBootstrap.cs`, `GameManager.cs`, `IntroScreen.cs`, `ChamberHUD.cs`, `SoundManager.cs`
- **Jugador:** `PlayerController2D.cs`, `PlayerHealth.cs`
- **Interactuables y Obstáculos:** `WallButton.cs`, `EnergyKey.cs`, `DescentPortal.cs`, `MovingPlatform.cs`, `SentinelEnemy.cs`, `HazardSpikes.cs`

---

## 5. Créditos y Documentación

- **Autor:** Marcelo Díaz Flores ([@mrc3lo](https://github.com/mrc3lo))
- **Asignatura:** TILE22 · Desarrollo de Video Juegos — INACAP, Sede San Pedro de la Paz
- **Documentación adicional en el repositorio:** [`Assets/Docs/GDD_VORTEX_7_V2.md`](Assets/Docs/GDD_VORTEX_7_V2.md)
