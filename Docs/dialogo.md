# Diálogo

Un solo cuadro para todo lo que se lee. Vive en `DialogueBox` (`Assets/Scripts/UI/DialogueBox.cs`), colgado del `Canvas` de la escena. El `Canvas` empieza apagado. El texto es el hijo `msj`. El dibujo, cuando un objeto lo trae, es el hijo `objeto`.

No crees otro canvas ni otro lector de frases. El objeto que se usa guarda sus propias líneas y se las pasa a `Show`.

## Cómo se usa

El jugador tiene que estar encima del objeto. Encima quiere decir que su `Hitbox` (etiqueta `Player`) toca el trigger de ese objeto.

1. Pulsa abajo (flecha o S). El `Canvas` se enciende con la primera frase de ese objeto. `Time.timeScale` pasa a 0: nadie se mueve y el salto de ese mismo frame no cuenta.
2. Cada salto (espacio, el botón `Fire1`) cambia `msj` por la frase siguiente.
3. El salto que sigue a la última frase apaga el `Canvas`, esconde `objeto` si estaba visible y devuelve el tiempo a 1.

El punto de guardado usa el mismo cuadro, con una pregunta. `yes` y `no` salen debajo de `msj`. La manita (el hijo `manita`) marca la opción y empieza en `yes`. La flecha izquierda la deja en `yes` y la derecha en `no`. El salto confirma. `yes` sobreescribe el archivo elegido y cambia el texto a `Game Saved.`; el salto siguiente cierra. `no` cierra sin guardar.

Mientras el cuadro está abierto, `DialogueBox.IsOpen` es cierto. `Player` y `GunController` no leen input en ese rato, así que el salto que pasa de frase no hace brincar a Quote.

## Quién lo usa

| Objeto | Frases | Al cerrar |
|---|---|---|
| `LifeCapsule` | las dos cadenas de su componente | sube la vida máxima y se destruye |
| `KeyItem` | `obtained a Key.` | suena `pickupSound` al abrir y, al cerrar, la llave se destruye. El guardado no está |
| `TreasureChest` | `opened the treatuse chest.` y después `Obtained the ` más `itemName` | el cofre se queda en `CofreAbierto` (el dibujo abierto, sin el rosa de fondo). En la segunda frase muestra `itemSprite` en `objeto` |
| `HeartComputer` | `life refilled` | la vida actual vuelve al máximo. La computadora se queda y se puede usar otra vez |
| `SavePoint` | `Do you want to save`, con `yes` y `no` | `yes` sobreescribe el archivo elegido (escena, lugar, vida, armas y lo recogido), muestra `Game Saved.` y el salto siguiente cierra. `no` cierra. El disquete se queda |

`itemName` e `itemSprite` se llenan en el cofre de la escena, no en el prefab.
