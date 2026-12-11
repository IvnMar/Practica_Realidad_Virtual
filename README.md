# Práctica de Realidad Virtual: Casa en Unity

Proyecto de Unity 6 (6000.6.6f1, URP) con una casa recorrible, un personaje controlado con teclado y mouse, iluminación de día y de noche, y sonidos controlados por scripts.

## Cómo abrirlo

1. Clona el repositorio y ábrelo desde Unity Hub con **Add → Add project from disk**.
2. Abre la escena `Assets/Scenes/Casa.unity`.
3. Dale **Play**.

Si la escena no existe o quieres regenerarla, usa el menú **Practica VR → Construir escena de la casa**.

## Controles

| Tecla | Acción |
|---|---|
| WASD / flechas | Moverse |
| Shift | Correr |
| Espacio | Saltar |
| Mouse | Mirar |
| E | Interactuar (puerta, luces, radio) |
| V | Primera / tercera persona |
| N | Día / noche |
| Esc | Soltar el mouse (clic para volver) |
| H | Mostrar u ocultar la ayuda |

## Contenido

- **Casa:** sala y recámara, ventanas con vidrio, muebles y jardín con árboles.
- **Personaje:** cuerpo hecho con primitivas, con animación de caminar por código.
- **Iluminación:** sol con sombras suaves, focos por cuarto con interruptor, luz de porche nocturna y post-procesado URP.
- **Sonido:** pasos, puerta, interruptores, campana al entrar (trigger), ambiente exterior y radio con audio 3D.

## Scripts (`Assets/Scripts`)

| Script | Qué hace |
|---|---|
| `PlayerMovement.cs` | Movimiento con CharacterController, salto, gravedad, cámara con mouse y sonido de pasos |
| `AnimacionPersonaje.cs` | Balancea brazos y piernas al caminar |
| `Interactuable.cs` | Clase base de los objetos que se usan con E |
| `Interactor.cs` | Detecta el objeto más cercano, lo usa con E y muestra la ayuda en pantalla |
| `Puerta.cs` | Abre y cierra la puerta con rotación suave y sonido |
| `Interruptor.cs` | Prende y apaga luces y la emisión de los focos |
| `Radio.cs` | Música 3D que se prende y se apaga |
| `SonidoTrigger.cs` | Reproduce un sonido al entrar a una zona trigger |
| `DiaNoche.cs` | Cambia sol, luz ambiental, cielo y luces nocturnas |

El constructor de la escena está en `Assets/Editor/ConstructorCasa.cs`.

> Nota: el proyecto usa DirectX 11 en Windows porque DirectX 12 daba un error de memoria al compilar los shaders de URP.
