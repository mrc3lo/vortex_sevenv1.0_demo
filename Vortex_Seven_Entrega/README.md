# Vortex Seven — Prototipo 2D jugable

Proyecto Unity para la Evaluación 2: Prototipo 2D jugable.

## Cómo ejecutar

1. Abrir el proyecto con Unity `6000.6.7f1`.
2. Abrir `Assets/Scenes/SampleScene.unity`.
3. Presionar Play.

El nivel se construye automáticamente al iniciar la escena, por lo que no requiere assets externos.

## Controles

- `A/D` o flechas izquierda/derecha: mover.
- `Espacio`, `W` o flecha arriba: saltar.
- `R`: reiniciar el prototipo.

## Requisitos implementados

- Personaje 2D controlado por teclado.
- Velocidad y fuerza de salto configurables desde el Inspector en `PlayerController2D`.
- Orientación visual del personaje según la dirección.
- Salto limitado por detección de suelo.
- Plataformas y colisiones 2D mediante `Rigidbody2D` y colliders.
- Tres coleccionables que actualizan el contador.
- Zonas de peligro que quitan vidas y devuelven al jugador al punto de inicio.
- Meta del nivel.
- Efectos de sonido generados en tiempo de ejecución para salto, coleccionable y daño.
- HUD con gemas, vidas, controles y mensajes de estado.

## Estructura principal

- `Assets/Scripts/GameBootstrap.cs`: crea el nivel, jugador, meta y HUD.
- `Assets/Scripts/PlayerController2D.cs`: movimiento, salto, orientación, vidas y reinicio.
- `Assets/Scripts/Collectible.cs`: coleccionables y sonido.
- `Assets/Scripts/Hazard.cs`: zonas de peligro.
- `Assets/Scripts/PrototypeHUD.cs`: interfaz de usuario.
- `Assets/Scripts/RuntimeAudio.cs`: generación de efectos de audio.

## Nota de entrega

El prototipo se ha mantenido autocontenido para facilitar su revisión. La escena inicial contiene la cámara y la luz 2D de la plantilla; el contenido jugable se crea al entrar en Play.
