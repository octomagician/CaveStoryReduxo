# Diálogo

Un solo cuadro para todo lo que se lee. Vive en `DialogueBox` (`Assets/Scripts/UI/DialogueBox.cs`), colgado del `Canvas` de la escena. El `Canvas` empieza apagado. El texto es el hijo `msj`. El dibujo, cuando un objeto lo trae, es el hijo `objeto`.

No crees otro canvas ni otro lector de frases. El objeto que se usa guarda sus propias líneas y se las pasa a `Show`.

## Cómo se usa

El jugador tiene que estar encima del objeto. Encima quiere decir que su `Hitbox` (etiqueta `Player`) toca el trigger de ese objeto.

1. Pulsa abajo (flecha o S). El `Canvas` se enciende con la primera frase de ese objeto. `Time.timeScale` pasa a 0: nadie se mueve y el salto de ese mismo frame no cuenta.
2. Cada salto (espacio, el botón `Fire1`) cambia `msj` por la frase siguiente.
3. El salto que sigue a la última frase apaga el `Canvas`, esconde `objeto` si estaba visible y devuelve el tiempo a 1.

Mientras el cuadro está abierto, `DialogueBox.IsOpen` es cierto. `Player` y `GunController` no leen input en ese rato, así que el salto que pasa de frase no hace brincar a Quote.

## Quién lo usa

| Objeto | Frases | Al cerrar |
|---|---|---|
| `LifeCapsule` | las dos cadenas de su componente | sube la vida máxima y se destruye |
| `TreasureChest` | `opened the treatuse chest.` y después `Obtained the ` más `itemName` | el cofre se queda en `CofreAbierto` (el dibujo abierto, sin el rosa de fondo). En la segunda frase muestra `itemSprite` en `objeto` |
| `HeartComputer` | `life refilled` | la vida actual vuelve al máximo. La computadora se queda y se puede usar otra vez |

`itemName` e `itemSprite` se llenan en el cofre de la escena, no en el prefab.
