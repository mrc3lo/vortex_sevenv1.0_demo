# Game Design Document (GDD v2.0) — Vortex 7

**Título:** Vortex 7  
**Género:** Plataformas 2D de acción y precisión (Estilo SNES 16-bit)  
**Motor:** Unity 6 (`6000.6.7f1`, URP 2D, Input System)  
**Fecha de actualización:** 26 de noviembre de 2026

---

## 1. Concepto y Visión

**Vortex 7** es un juego de plataformas 2D inspirado en la estética y diseño de los años 90 (Super Nintendo). En el año 2194, el núcleo de la Estación Espacial Vortex entra en colapso crítico; el jugador encarna a un astronauta que debe atravesar **7 cámaras secuenciales** activando paneles de pared, recolectando llaves de energía y esquivando centinelas y pinchos antes de que el vórtice colapse.

### Pilares de Diseño
1. **Estética 16-bit Cohesiva:** Paleta espacial índigo oscuro (`#0B0520`), cian neón (`#5EFCE8`) y violeta (`#B983FF`), tipografías pixel (`PressStart2P` y `DotGothic16`) y *scanlines* CRT.
2. **Plataformeo Preciso:** Física responsiva con *Coyote Time*, *Jump Buffer*, salto de altura variable y transición a baja gravedad en las cámaras finales.
3. **Tensión Progresiva (Audio + Tiempo):** Banda sonora dinámica de 7 piezas derivada del tema principal que escala en ritmo e intensidad, culminando en una alarma y aceleración musical en los últimos 10 segundos.

---

## 2. Flujo de Juego y Controles

### 2.1. Ciclo de Pantallas
1. **Intro Cinemática (`14.2 s`, saltable con `Enter` / `Espacio`):** Secuencia narrativa en 3 tarjetas con tecleo armónico y aparición final del logo `VORTEX 7` coincidiendo con la resolución musical en `Cmaj7`.
2. **Pantalla de Título e Instructivo (`PRESS ENTER`):** Portada ilustrada (`bg_title_cover.png`), logo flotante, panel `CÓMO JUGAR` con íconos y aviso `PRESS ENTER` parpadeante.
3. **Gameplay (Cámaras 1 a 7):** Progresión continua al cruzar el Portal de Descenso de cada cámara.
4. **Pausa (`P`):** Congela física y música; permite continuar, reiniciar nivel o hacer Reset de consola.
5. **Game Over (`¡SIN VIDAS!`):** Cuenta regresiva arcade de **10 segundos** en tiempo real; `Enter` reinicia la partida desde la Cámara 1, o al llegar a `0` regresa a la intro.
6. **Victoria (`¡FELICIDADES!`):** Al completar la Cámara 7 muestra puntaje total, medalla de rango y reinicio con `Enter`.

### 2.2. Controles
| Acción | Teclado | Gamepad |
| :--- | :--- | :--- |
| **Moverse** | `A / D` o `Flechas Izq/Der` | Stick Izquierdo / D-Pad |
| **Saltar (altura variable)** | `Espacio` / `W` / `↑` | Botón Sur / D-Pad Arriba |
| **Activar Switch (Botón)** | `E` (cerca del panel) | Botón Oeste / RT |
| **Pausar / Reanudar** | `P` | — |
| **Reset de Consola (volver a Intro)** | `Esc` | — |
| **Confirmar / Reintentar** | `Enter` | — |

---

## 3. Mecánicas y Reglas

- **Salud y Vidas:** 3 vidas (corazones). Al recibir daño por pinchos, centinela, caída o fin de tiempo: `1.0 s` de bloqueo, `1.5 s` de invulnerabilidad, reinicio de la cámara actual, reversión de puntos del intento y penalización de `-50 pts`.
- **Portal de Descenso:** Permanece invisible hasta activar todos los botones y recolectar todas las llaves requeridas. Al desbloquearse, emerge con partículas cian/violeta, el anillo exterior gira continuamente y el vórtice interior rota y alterna su prominencia. Al entrar, el temporizador se pausa y el jugador es absorbido en `0.8 s`.
- **Puntuación y Ranking:**
  - Botón activado: `+25 pts`
  - Llave recolectada: `+100 pts`
  - Completar cámara: `+500 pts` + bono de tiempo (`segundos restantes × 10`)
  - **Rangos finales:** **Bronce** (`< 4500`), **Plata** (`≥ 4500`), **Oro** (`≥ 6000`).

---

## 4. Diseño de las 7 Cámaras

| Cámara | Zona / Fondo | Gravedad | Botones | Llaves | Enemigos | Plat. Móviles | Tiempo | Música |
| :---: | :--- | :---: | :---: | :---: | :---: | :---: | :---: | :---: |
| **1** | Estable | `1.8` | 1 | 0 | 0 | 0 | Sin límite | `96 BPM` |
| **2** | Estable | `1.8` | 2 | 1 | 0 | 0 | Sin límite | `104 BPM` |
| **3** | Transporte | `1.8` | 2 | 1 | 1 | 1 | Sin límite | `114 BPM` |
| **4** | Transporte | `1.8` | 3 | 1 | 2 | 1 | `60 s` | `122 BPM` |
| **5** | Transporte | `1.8` | 3 | 2 | 2 | 2 | `50 s` | `130 BPM` |
| **6** | Núcleo (Baja G) | `1.2` | 4 | 2 | 3 | 0 | `45 s` | `138 BPM` |
| **7** | Núcleo Final (Baja G) | `1.2` | 4 | 3 | 4 | 2 | `40 s` | `146 BPM` |

---

## 5. Diseño Sonoro y Musical

- **Tema de Intro (`sfx_intro_jingle.wav`, `14.2 s`):** Progresión armónica inspirada en *The Beatles* (cromatismo `Cm → Cm(maj7) → Cm7 → Cm6 → Fm → Ddim7 → G7`) que desemboca en un acorde luminoso **`Cmaj7`** al aparecer el logo.
- **Tecleo Armónico (`sfx_text_blip.wav`):** Cada blip de texto ajusta su altura tonal en tiempo real a las notas del acorde que suena en ese instante.
- **Sistema de Urgencia (últimos 10 s):** En cámaras con límite de tiempo, al bajar de `10 s` suena `sfx_alarm_urgent.wav` cada vez más rápido (`0.95 s → 0.35 s`) y la música acelera su *pitch/tempo* hasta `1.45x`. Si el reloj llega a `0`, la música se detiene y suena `sfx_time_explosion.wav`.
