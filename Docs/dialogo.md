# Diálogo

Un solo cuadro para todo lo que se lee. Vive en `DialogueBox` (`Assets/Scripts/UI/DialogueBox.cs`), que cuelga de `text_bg` dentro del prefab `Assets/Prefabs/UI/DialogueCanvas.prefab`. Todas las escenas jugables (todas menos `Titulo`) llevan una instancia de ese prefab; el canvas viejo de cada escena ya no existe.

Jerarquía del prefab: `DialogueCanvas` (Canvas ScreenSpaceOverlay, CanvasScaler 320×240 con match en la altura) > `text_bg` (fondo `text_box.png`, anclado abajo al centro, mantiene su proporción y se ajusta a la pantalla) > `text_box` (el texto, TextMeshPro), `face_icon` (el icono de quien habla, por defecto `quote_0`), `objeto` (dibujo del cofre), `yes`, `no` y `manita`. El canvas empieza apagado.

No crees otro canvas ni otro lector de frases. El objeto que se usa guarda sus propias líneas y se las pasa a `Show`. Si quiere otro icono, pasa el sprite en `Show`; sin él se usa `defaultFace`. Un arreglo de sprites, uno por frase, cambia el icono en cada línea. Una entrada vacía de ese arreglo deja el de Quote.

## Texto que se escribe

Cada frase se escribe letra a letra en `text_box` (`charsPerSecond`, con tiempo sin escala porque el juego está en pausa). Por cada letra suena `typeSound` (`Assets/Sounds/Player/text.wav`) con `Sound.instance.Play`, como mucho una vez cada `blipInterval`. El salto mientras escribe completa la frase; el siguiente pasa a la otra. Si la escena no tiene `Sound`, el cuadro escribe en silencio.

## Cómo se usa

El jugador tiene que estar encima del objeto. Encima quiere decir que su `Hitbox` (etiqueta `Player`) toca el trigger de ese objeto.

1. Pulsa abajo (flecha o S). El `Canvas` se enciende con la primera frase de ese objeto. `Time.timeScale` pasa a 0: nadie se mueve y el salto de ese mismo frame no cuenta.
2. Cada salto (espacio, el botón `Fire1`) cambia `text_box` por la frase siguiente.
3. El salto que sigue a la última frase apaga el `Canvas`, esconde `objeto` si estaba visible y devuelve el tiempo a 1.

El punto de guardado usa el mismo cuadro, con una pregunta. `yes` y `no` salen debajo del texto. La manita (el hijo `manita`) marca la opción y empieza en `yes`. La flecha izquierda la deja en `yes` y la derecha en `no`. El salto confirma. `yes` sobreescribe el archivo elegido y cambia el texto a `Game Saved.`; el salto siguiente cierra. `no` cierra sin guardar.

Mientras el cuadro está abierto, `DialogueBox.IsOpen` es cierto. `Player` y `GunController` no leen input en ese rato, así que el salto que pasa de frase no hace brincar a Quote.

## Quién lo usa

| Objeto | Frases | Al cerrar |
|---|---|---|
| `LifeCapsule` | las dos cadenas de su componente | suena Got Heart Tank en la primera frase y el salto no la pasa hasta que esa música acaba; entonces pasa sola a la segunda. La segunda se salta con el salto. Al cerrar sube la vida máxima y se destruye |
| `KeyItem` | `obtained a Key.` | suena `pickupSound` al abrir y, al cerrar, anota la llave, guarda su `keyId` y se destruye. El disquete lo escribe en `file.N.keys` |
| `Door` con `keyId` | `opened the door.` o `couldn't open the door.` | cerrada se ve `PuertaCerrada` y abierta `Puerta_0`. Con esa llave, al cerrar el cuadro la puerta queda abierta y la llave se gasta. Sin ella, no pasa nada. Ya abierta, abajo cruza sin cuadro |
| `TreasureChest` | `opened the treatuse chest.` y después `Obtained the ` más `itemName` | el cofre se queda en `CofreAbierto` (el dibujo abierto, sin el rosa de fondo). En la segunda frase muestra `itemSprite` en `objeto`. Si el cofre tiene `grantGun`, la primera frase se salta con el salto. En la segunda suena Got Item y el salto no la pasa hasta que esa música acaba; entonces se cierra sola. Esa arma se puede usar desde ese momento. El nombre queda en `file.N.weapons` al guardar |
| `HeartComputer` | `life refilled` | la vida actual vuelve al máximo. Si ya tiene el Missile Launcher, los cohetes también. La computadora se queda y se puede usar otra vez |
| `SavePoint` | `Do you want to save`, con `yes` y `no` | `yes` sobreescribe el archivo elegido (escena, lugar, vida, armas, lo recogido y la hora), muestra `Game Saved.` y el salto siguiente cierra. `no` cierra. El disquete se queda |
| `Player` (al morir) | `you died` y después `try again?`, con `Yes` y `No` | el sprite se apaga, explota (`explosionPrefab`, suena `deathSound`), entra `Game_Over_Music` y a los `deathDelay` segundos sale el cuadro. El salto abre la pregunta. A y D (o las flechas) cambian la opción. Y carga el guardado del archivo activo, con su vida, XP y munición; si no hay guardado, carga `startScene` (`PrimeraCueva`) con las armas de inicio. N carga `Titulo`. Mientras tanto `Player.IsDead` es cierto y ni `GunController` ni `Door` hacen nada |
| `SextaIntro` | la transmisión de Booster, Sue, Curly y Quote, en inglés. `Face_18` es Booster, `Face_3` es Sue, `Face_20` es Curly y `quote_0` es Quote | la primera vez que carga SextaCueva. Quote no se mueve. El salto recorre las frases. Al cerrar se corta y el juego sigue. No vuelve a salir en esa partida |
| `BalrogIntro` | Balrog, Toroko y Quote, en inglés, con `Face_14`, `Face_8`, `quote_0` y, al caer, `Face_23` | en CuevaBalrogFinal. Al entrar, Quote no se mueve, la cámara va a Balrog y Toroko y suena Balrog's Theme. El secuestro está pausado. Al cerrar, Toroko se va y vuelve la cámara; el tema sigue hasta Gravity. Al caer en `Balrog_trigger`, hablan y empieza la pelea. Al ganar, Balrog dice la última frase y sale por el techo. Cuando ya se fue, Quote responde y suena Victory una sola vez; al acabar vuelve la música de la cueva |
| `OctavaFinale` | Balrog y Quote al entrar, en inglés, con `Face_14` y `quote_0`. Al caer, cuatro frases con `Face_23`. Después Toroko y Quote, con `Face_8` | en OctavaCueva. Al entrar, Balrog se gira, suena Seal Chamber y Quote no se mueve. Al cerrar empieza Last Battle: la vida de esa pelea (60) se multiplica por 4, corre a 3.5 y salta a 9 tras cada embestida. Cada golpe puede soltar un corazón, misiles o experiencia, una sola cosa. Al ganar, la música se corta, Balrog parpadea en blanco y salen explosiones mientras habla. Luego explota, desaparece y deja doce triángulos. Toroko cae delante de Quote con los cuadros del secuestro al revés y hablan. La pantalla se pone negra y salen los nombres del menú, con `Inspirado en un mod LM de cave story` abajo. Esc carga Titulo |

`itemName`, `itemSprite` y `grantGun` se llenan en el cofre de la escena, no en el prefab. SegundaCueva entrega el Missile Launcher, SextaCueva la Fireball y CuartaCueva el Bubbler.
