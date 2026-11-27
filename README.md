# Vortex Seven — Prototipo 2D Jugable

Proyecto Unity para la **Evaluación 2: Prototipo 2D jugable** (TILE22 · Desarrollo de Video Juegos).  
Construido estrictamente sobre el Game Design Document (GDD) y la guía oficial de creación de assets.

---

## Cómo ejecutar

1. Abrir el proyecto en Unity Editor (`6000.6.7f1`).
2. Abrir la escena principal [Assets/Scenes/SampleScene.unity](file:///Users/familiadiazcarrasco/Vortex_Seven/Assets/Scenes/SampleScene.unity).
3. Presionar **Play**. Las 7 cámaras de descenso vertical y la interfaz se ensamblan automáticamente en tiempo de ejecución.

---

## Controles

* **`A` / `D`** o **flechas izquierda/derecha**: Desplazamiento horizontal (aceleración 20 u/s², frenado 25 u/s²).
* **`Espacio`**, **`W`** o **flecha arriba**: Salto (impulso vertical 8 u/s con detección de suelo mediante Raycast).
* **`E`**: Activar botón mural interactivo (distancia máxima de interacción: 1.2 unidades).
* **`R`**: Reiniciar partida completa desde la Cámara 1.

---

## Requisitos de la Pauta Cubiertos

* **Jugabilidad**:
  * Personaje astronauta 2D controlado por teclado con velocidad máxima (5 u/s), fuerza de salto y aceleración configurables en el Inspector.
  * Volteo del sprite en tiempo real (`flipX`) según la dirección del movimiento.
  * Salto con `Rigidbody2D` y comprobación de suelo sólida (evita saltos infinitos en el aire).
  * Estados visuales dinámicos del jugador: reposo (`idle`), carrera (`run`), salto (`jump`), caída (`fall`) y daño (`hit`).
  * Llaves de energía coleccionables que aumentan el contador y otorgan 100 puntos.
  * Botones murales interactivos con la tecla `E` que cambian a estado activo e iluminado y otorgan 25 puntos.
  * Portal de descenso en el suelo: Permanece inactivo hasta completar todos los botones y llaves exigidas; al activarse muestra su vórtice cósmico y al caer dentro otorga 500 puntos (+ bonus de tiempo) y carga la siguiente cámara.
  * Enemigo *Centinela*: Patrulla horizontalmente una distancia de 6 u a 2 u/s con pausa de 0.5s en cada extremo, alternando sprites entre patrulla y alerta. Quita 1 vida y 50 puntos al contacto con invulnerabilidad temporal de 1.5s.
  * Zonas de peligro (pinchos metálicos en suelo y caída al vacío en y < -12) que descuentan vida y devuelven al punto de reaparición.
  * Temporizador de nivel para las cámaras 4 a 7 (60s, 50s, 45s y 40s) con alerta sonora en los últimos 10 segundos.
  * Variación de ambientes y físicas según el GDD:
    * Cámaras 1 y 2 (*Cámara Estable*): Fondo de laboratorio espacial y física estándar (gravedad 18 u/s²).
    * Cámaras 3 a 5 (*Foso de Arrastre*): Fondo industrial y plataformas móviles con pausa en extremos.
    * Cámaras 6 y 7 (*Núcleo Inestable*): Fondo de reactor y baja gravedad (12 u/s²).
  * HUD completo: Vidas con iconos de corazón activos y perdidos, contador de llaves, botones y temporizador, pantalla de Derrota y pantalla de Victoria final con asignación de rango (*Bronce*, *Plata* y *Oro*).
  * 9 Efectos de sonido reales en formato WAV disparados por eventos del juego (salto, llave, botón, portal spawn, entrada al portal, daño, alerta de temporizador, derrota y victoria).

* **Arquitectura de Código**:
  * Más de 3 scripts con responsabilidades altamente separadas (10 scripts modulares).
  * Todos los campos serializados expuestos con `[SerializeField] private`.
  * Estado de vida del jugador centralizado únicamente en su script de vida (`PlayerHealth.cs`), sin variables duplicadas.
  * Nomenclatura uniforme, profesional y legible en idioma inglés.
  * Sin scripts muertos ni bloques comentados.

---

## Requerimientos que quedaron fuera y justificación

* **Creación manual de portales por el jugador**: Excluida deliberadamente según el GDD para enfocar el desarrollo en 14 sesiones en la solidez del descenso vertical y el puzle de botones y llaves.
* **Música de fondo en loop (BGM)**: Quedaron implementados los 9 efectos de sonido principales (SFX); la música ambiente se puede vincular fácilmente añadiendo un componente `AudioSource` en loop a la escena.

---

## Descripción de Scripts

* [GameManager.cs](file:///Users/familiadiazcarrasco/Vortex_Seven/Assets/Scripts/GameManager.cs): Única fuente de verdad del flujo de juego, puntuación, temporizador, requisitos del nivel y rangos.
* [PlayerHealth.cs](file:///Users/familiadiazcarrasco/Vortex_Seven/Assets/Scripts/PlayerHealth.cs): Gestiona las vidas del jugador, daño, ventana de invulnerabilidad y reaparición.
* [PlayerController2D.cs](file:///Users/familiadiazcarrasco/Vortex_Seven/Assets/Scripts/PlayerController2D.cs): Controla física de movimiento, aceleración, salto con detección de suelo, cambio de sprites y tecla de interacción.
* [SentinelEnemy.cs](file:///Users/familiadiazcarrasco/Vortex_Seven/Assets/Scripts/SentinelEnemy.cs): Comportamiento de patrulla horizontal del dron enemigo con pausas y cambio de estado visual.
* [EnergyKey.cs](file:///Users/familiadiazcarrasco/Vortex_Seven/Assets/Scripts/EnergyKey.cs): Llave coleccionable con animación de flotación que suma puntos y registra la recolección.
* [WallButton.cs](file:///Users/familiadiazcarrasco/Vortex_Seven/Assets/Scripts/WallButton.cs): Interruptor mural interactivo activado con tecla `E` que conmuta entre estados visuales apagado/encendido.
* [MovingPlatform.cs](file:///Users/familiadiazcarrasco/Vortex_Seven/Assets/Scripts/MovingPlatform.cs): Plataforma móvil con vaivén horizontal y transporte fluido del jugador.
* [HazardSpikes.cs](file:///Users/familiadiazcarrasco/Vortex_Seven/Assets/Scripts/HazardSpikes.cs): Zona de daño por pinchos y obstáculos físicos.
* [DescentPortal.cs](file:///Users/familiadiazcarrasco/Vortex_Seven/Assets/Scripts/DescentPortal.cs): Portal de descenso en el suelo que emerge con vórtice al cumplirse los requisitos del nivel.
* [SoundManager.cs](file:///Users/familiadiazcarrasco/Vortex_Seven/Assets/Scripts/SoundManager.cs): Reproductor centralizado de efectos de audio WAV.
* [ChamberHUD.cs](file:///Users/familiadiazcarrasco/Vortex_Seven/Assets/Scripts/ChamberHUD.cs): Interfaz de usuario con vidas, medidores, temporizador y modales de Victoria/Derrota con rangos.
* [GameBootstrap.cs](file:///Users/familiadiazcarrasco/Vortex_Seven/Assets/Scripts/GameBootstrap.cs): Orquestador maestro que instancia y configura las 7 cámaras de descenso vertical y la cámara de seguimiento.
