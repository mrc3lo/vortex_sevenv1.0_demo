# Bitácora de Desarrollo — Vortex 7
**Fecha:** 26 de Noviembre de 2026  
**Motor / Versión:** Unity 6000.6.7f1  
**Documento Base:** GDD *Vortex 7* (`Marcelo_Díaz_Flores_Plantilla_GDD_E1.pdf`)  
**Estado de la Sesión:** Concluida exitosamente — Proyecto sin errores ni advertencias de compilación.

---

## 1. Resumen Ejecutivo
Durante la sesión se transformó el prototipo preliminar de *Vortex 7* en una primera etapa totalmente jugable y fiel al Game Design Document (GDD). Se resolvieron errores críticos de jugabilidad (física de salto descalibrada, sprites deformes con cambio de escala brusco en idle, fondo ocluyendo el plano de juego, duplicación de entidades al perder vidas) y se implementaron los sistemas de progresión, tiempo, interfaz de usuario y ciclo de vida de cámaras.

---

## 2. Registro Cronológico de Problemas y Soluciones

### 2.1. Corrección del Salto y Movimiento del Jugador (`PlayerController2D.cs`)
* **Problema:** El astronauta no respondía al comando de salto o su detección de suelo (`isGrounded`) fallaba constantemente.
* **Diagnóstico:** El raycast de detección de suelo utilizaba `boxCollider.size.y` en coordenadas locales sin considerar el escalado de componentes, provocando que el origen del rayo se proyectara ~11 unidades por debajo del suelo real.
* **Solución técnica:**
  * Sustitución del raycast simple por un `Physics2D.BoxCastAll` en espacio de coordenadas mundiales acotado al calzado del astronauta.
  * Incorporación de mecánicas avanzadas de plataforma descritas en el GDD:
    * *Coyote Time* (0.15s) y *Jump Buffer* (0.15s) para mayor responsividad.
    * Salto de altura variable (`jumpCutMultiplier = 0.65f` al soltar la tecla de salto).
    * Parámetros balanceados: `JumpForce = 10.0f`, `MaxSpeed = 5.5f`, gravedad base `1.8f` (18 u/s² en cámaras 1 a 5) y baja gravedad `1.2f` (12 u/s² en cámaras 6 y 7).
    * Reubicación de la primera plataforma (`Plat_1`) a `Y = -1.50f`, permitiendo un margen de salto cómodo de 2.23 unidades.

### 2.2. Normalización de Sprites y Consistencia Visual
* **Problema:** Al detenerse el jugador (estado *Idle*), el sprite aumentaba drásticamente de tamaño respecto a la animación de correr (*Run*).
* **Diagnóstico:** El archivo `player_idle.png` poseía dimensiones de $3544 \times 3544$ px con el personaje ocupando 2875 px de alto, mientras `player_run.png` medía $1024 \times 1024$ px con el personaje en 813 px de alto.
* **Solución técnica:**
  * Se procesaron todos los sprites del personaje (`player_idle.png`, `player_run.png`, `player_jump.png`, `player_fall.png`, `player_hit.png`) con un pipeline de recorte y alineación en Python (Pillow).
  * Todos los fotogramas quedaron normalizados a $1024 \times 1024$ px con altura fija de 820 px y apoyo de pies centrado en $Y = 935$ px.
  * Reimportación en Unity con Pixels Per Unit (PPU) = 512, permitiendo fijar la escala del GameObject `AstronautPlayer` en `Vector3.one` (1:1) y su `BoxCollider2D` en `(0.75, 1.45)`.

### 2.3. Corrección de Capas de Renderizado y Visibilidad
* **Problema:** La imagen de fondo de las cámaras se renderizaba por encima del jugador, las plataformas y los peligros, ocultando la acción.
* **Diagnóstico:** Las capas personalizadas de *Sorting Layers* añadidas dinámicamente en URP provocaban conflictos de iluminación 2D. Además, las plataformas usaban tamaños de sprite no normalizados respecto a su escala visual.
* **Solución técnica:**
  * Estandarización de todos los elementos en la capa `"Default"` utilizando valores de `sortingOrder` numéricos estrictos:
    * **Fondo (`ChamberBackground`):** `-50`
    * **Entorno y Plataformas:** `5`
    * **Peligros (Pinchos, Centinelas):** `10`
    * **Interactables (Botones, Llaves, Portal):** `15`
    * **Jugador (`AstronautPlayer`):** `20`
  * Normalización del escalado de bloques y plataformas mediante `size / sprite.bounds.size` en `GameBootstrap.cs`.

### 2.4. Implementación de Requerimientos del GDD
* **Portal de Descenso (`DescentPortal.cs`):**
  * Secuencia de emergencia de 0.6s con animación de escala y reproducción de sonido previo a la activación del trigger.
  * Transición de entrada de 0.8s al avanzar de cámara.
* **HUD y Menú de Pausa (`ChamberHUD.cs`):**
  * Marcadores en pantalla de vidas (corazones), puntuación, cronómetro de cuenta regresiva y requisitos de cámara (botones/llaves restantes).
  * Sistema de pausa interactivo vinculado a la tecla `Escape`.
* **Progresión de Cámaras (`GameManager.cs`):**
  * Configuración individual de las 7 cámaras según la Tabla 1 del GDD (cámaras 1 a 7 con progresión de botones, llaves de energía, plataformas móviles, centinelas y límites de tiempo).
  * Deducción de 50 puntos por daño y reversión de puntos de intento.
  * Cálculo de bono de tiempo al completar la cámara (`tiempo restante * 10`).

### 2.5. Corrección del Bug de Duplicación de Entidades al Morir
* **Problema:** Al ser golpeado por un centinela o caer en pinchos, al reaparecer se duplicaban los centinelas y las plataformas móviles en escena.
* **Diagnóstico:** En la consola de Unity se registró la excepción:
  > *`Destroying GameObjects immediately is not permitted during physics trigger/contact, animation event callbacks, rendering callbacks or OnValidate. You must use Destroy instead.`*
  
  Al recibir daño, `PlayerHealth` invocaba sincrónicamente `BuildChamber` mientras aún se procesaba el `OnTriggerEnter2D`. Al ejecutarse `DestroyImmediate`, Unity abortaba la destrucción de la geometría anterior y creaba una nueva raíz, duplicando todos los objetos de la cámara.
* **Solución técnica:**
  * En `GameBootstrap.BuildChamber`, se reemplazó por un protocolo de limpieza seguro: primero se desactivan inmediatamente los objetos viejos (`r.SetActive(false)`) para detener colisiones y scripts en el mismo fotograma, y luego se destruyen con `Destroy(r)` (o `DestroyImmediate` solo fuera de Play Mode).
  * En `PlayerHealth.DamageRoutine`, se desacopló la recarga de cámara: la recarga se ejecuta al término del segundo de congelamiento/daño (`yield return new WaitForSeconds(1.0f)`) y posicionamiento del respawn, fuera de cualquier callback de física.
  * Se implementó `OnDisable()` en `MovingPlatform` (`riders.Clear()`) y `DescentPortal` (`currentPortal = null`) para prevenir referencias huérfanas.
  * Se actualizaron llamadas deprecadas de `FindFirstObjectByType` a `FindAnyObjectByType` (eliminando advertencias CS0618 en Unity 6).

### 2.6. Corrección de Plataformas Unidireccionales (`PlatformEffector2D` — 3 de Diciembre de 2026)
* **Problema:** Al pasar por debajo de una plataforma y saltar, el personaje chocaba contra la parte inferior o quedaba atrapado sin poder salir (reportado por dos testers).
* **Diagnóstico:** En `GameBootstrap.cs`, tanto las plataformas estáticas (`CreateBlock` para `Plat_*`) como las plataformas móviles (`CreateMovingPlatform`) usaban únicamente un `BoxCollider2D` sólido sin `PlatformEffector2D`, bloqueando el paso ascendente del jugador.
* **Solución técnica:**
  * En `GameBootstrap.cs`, se añadió el parámetro opcional `isOneWayPlatform = false` a `CreateBlock(...)` (activado como `true` en todas las plataformas `Plat_*` de las cámaras 1 a 7, manteniendo `Ground_*` y `Wall_*` sólidos) y se creó el método `ConfigurePlatformEffector(GameObject obj, BoxCollider2D col)`.
  * `ConfigurePlatformEffector` habilita `col.usedByEffector = true`, agrega `PlatformEffector2D` con `useOneWay = true` y `surfaceArc = 180f`, aplicándose también en `CreateMovingPlatform(...)`.
  * En `PlayerController2D.cs` (`CheckGrounded()`), se ignoran colisiones con colliders que tengan `usedByEffector` activo mientras el jugador asciende (`body.linearVelocity.y > 0.1f`), evitando falsos positivos de suelo al atravesar plataformas desde abajo.
  * Cambios publicados en GitHub en el commit `ced0a6e` (`main`).

---

## 3. Estado Actual de la Base de Código

| Componente | Archivo Principal | Estado |
| :--- | :--- | :--- |
| **Controlador del Jugador** | `Assets/Scripts/PlayerController2D.cs` | Operativo (física balanceada, animaciones por sprite) |
| **Salud y Respawn** | `Assets/Scripts/PlayerHealth.cs` | Operativo (invulnerabilidad, congelamiento 1s, respawn limpio) |
| **Generador de Cámaras** | `Assets/Scripts/GameBootstrap.cs` | Operativo (cámaras 1-7, escalado normalizado, limpieza segura) |
| **Gestor de Partida** | `Assets/Scripts/GameManager.cs` | Operativo (puntuación GDD, temporizador, ranking) |
| **Plataformas Móviles** | `Assets/Scripts/MovingPlatform.cs` | Operativo (transporte suave de pasajeros, ciclo sin fugas) |
| **Enemigos Centinela** | `Assets/Scripts/SentinelEnemy.cs` | Operativo (patrulla con pausas, cambio de sprite) |
| **Botones y Llaves** | `Assets/Scripts/WallButton.cs` / `EnergyKey.cs` | Operativo (interacción con tecla E, recolección por proximidad) |
| **Portal de Descenso** | `Assets/Scripts/DescentPortal.cs` | Operativo (animación 0.6s, transición 0.8s) |
| **Interfaz y HUD** | `Assets/Scripts/ChamberHUD.cs` | Operativo (estado de juego, indicadores, pausa) |
| **Audio** | `Assets/Scripts/SoundManager.cs` | Operativo (SFX sintetizados proceduralmente para todas las acciones) |

---

## 4. Hoja de Ruta para la Próxima Sesión

1. **Pantallas de Entrada y Salida:**
   * Diseñar la pantalla de inicio / Título principal ("Vortex 7") con selector de inicio y controles.
   * Diseñar la pantalla de Victoria final con desglose de puntaje total, tiempo acumulado y medalla de rango (Bronce, Plata, Oro).
2. **Reemplazo / Enriquecimiento de Audio:**
   * Sustituir los efectos de sonido sintetizados proceduralmente por clips de audio WAV/OGG dedicados (pasos, propulsor, ambiente sci-fi para las cámaras estables vs núcleo).
   * Agregar música de fondo dinámica según la zona (Cámaras 1-2 Estables, 3-5 Transporte, 6-7 Núcleo).
3. **Efectos Visuales y Feedback (Juice):**
   * Partículas al aterrizar y saltar.
   * Partículas o distorsión de energía en el vórtice del portal.
   * Animación de shake de cámara suave al recibir daño o al emerger el portal.
