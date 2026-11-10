# Ellie es invisible y no te habías dado cuenta

> En The Last of Us, si vas en sigilo, los enemigos no ven a Ellie aunque se cruce delante de ellos. Y es a propósito.

![Demo: con la trampa apagada el ojo del cazador se llena al ver a Ellie; al encender la trampa, el cono sigue sobre ella y deja de verla](Docs/demo.gif)

## Qué muestra este proyecto
Una recreación en Unity de una compañera de IA diseñada para no molestar al jugador. Se ve por dentro lo que normalmente
no se ve:

1. **La trampa de la visión.** El cazador tiene un cono de visión y un ojo que se llena mientras ve a alguien. Si Ellie
   está dentro del cono y Joel va en sigilo, el cazador hace como que no la ha visto. Es una sola condición, en
   `Assets/_Project/Scripts/Domain/Watch.cs`. Con la trampa apagada (tecla **T**), Ellie cuenta como cualquiera y puede
   delatarte sin que hayas hecho nada mal.
2. **Los disparos de mentira.** Ellie no quiere disparar: necesita permiso. Lo tiene si Joel ha disparado hace poco o si
   corre peligro. Y aun así su disparo solo hace daño si Joel ve el impacto, si corre peligro o si hace tiempo que no la
   ve disparar. Si no, daño cero, pero se oye igual.
3. **Una compañera pegada a ti.** Ellie va a un punto fijo detrás y a un lado de Joel, y se agacha cuando él se agacha.

| Regla | Valor en la demo |
|---|---|
| Permiso tras un disparo de Joel | 5 s |
| Peligro: salud de Joel por debajo de | 40 |
| Peligro: cazador a menos de | 4 m |
| Su disparo cuenta si hace que no la ves disparar | 20 s |
| Daño de un disparo que cuenta | 34 (0 si no cuenta) |

**Qué es real y qué no.** Las ideas vienen de Max Dyckhoff, que trabajó en esta IA: ["Ellie: Buddy AI in The Last of
Us"](http://www.gameaipro.com/GameAIPro2/GameAIPro2_Chapter35_Ellie_Buddy_AI_in_The_Last_of_Us.pdf) (*Game AI Pro 2*,
cap. 35). Los números de la tabla son míos: él no da cifras y solo habla de "recientemente" o de "peligro inmediato".
En el juego real Ellie busca sitio puntuando muchas posiciones; aquí va siempre al mismo punto. Tampoco están recreados
los agarres ni los regalos de munición.

Todo lo que sale en pantalla es propio: los personajes son cápsulas de Unity "disfrazadas". No se usa código ni assets
de Naughty Dog.

## Vídeo
_(Enlace al vídeo completo cuando se publique.)_

## Cómo probarlo
1. Clona el repositorio.
2. Ábrelo con **Unity 6000.6.8f1** (plantilla Universal 3D / URP).
3. Abre la escena `Assets/_Project/Scenes/EllieInvisible.unity` y pulsa Play.

### Controles
| Tecla | Qué hace |
|---|---|
| W, A, S, D o flechas | Mover a Joel |
| Ratón | Mover la cámara |
| C | Agacharse / levantarse (agachado vas en sigilo) |
| Clic izquierdo | Disparar (rompe el sigilo) |
| T | Trampa sí / no (empieza encendida) |
| R | Reiniciar |
| Esc | Soltar el ratón (clic para volver a capturarlo) |
| 1 | Capa: cono de visión |
| 2 | Capa: ojo de detección |
| 3 | Capa: motivo de lo que ve el cazador |
| 4 | Capa: letrero de la trampa |
| 5 | Capa: líneas de disparo |
| 0 | Todas las capas |

Los números de la demo se editan en `Assets/_Project/ScriptableObjects/DemoSettings.asset`. Los del cono y el ojo se
pueden cambiar en Play.

## Estructura
El código sigue una arquitectura por capas, cada una con su asmdef (`Companion.<Capa>`) y dependencias solo hacia dentro:

- `Assets/_Project/Scripts/Domain` — C# puro, sin Unity: las reglas (detección, permiso de disparo, daño de Ellie,
  puntería) y la trampa.
- `Assets/_Project/Scripts/Application` — casos de uso: lo que hacen el cazador y Ellie en cada fotograma.
- `Assets/_Project/Scripts/Infrastructure` — Unity: el punto de arranque (`MainDemo`), el input, la física y la visión.
- `Assets/_Project/Scripts/Presentation` — lo que se ve, solo leyendo: cono, ojo, barras de vida, disparos y capas de
  debug.
- `Assets/_Project/Scripts/Tests/EditMode` — tests de Domain y Application.
- `Docs` — el GIF de este README.

## Licencia
MIT — consulta [LICENSE](LICENSE).
