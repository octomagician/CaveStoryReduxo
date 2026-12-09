# Mapa de herencia

Referencia de padres, interfaces y tipos anidados de `Assets/Scripts`. Si una clase cambia de padre, actualiza este archivo y `.cursor/rules/herencia.mdc`.

Ningún script hereda de otro fuera de los árboles de abajo. Lo que no aparece como hijo cuelga directo de `MonoBehaviour`, de `ScriptableObject`, o no hereda de Unity.

## Árbol

```
System.Object
├── enum Direction                          Assets/Scripts/Misc/General.cs
├── class General                           Assets/Scripts/Misc/General.cs
│       utilidad estática: Direction2Vector. No es un componente.
├── class SaveSlots                         Assets/Scripts/World/SaveSlots.cs
│       tres archivos en PlayerPrefs. El título elige uno y el disquete lo sobreescribe. Cada guardado anota la hora en file.N.savedAt. VisitedSeptima pasa a true al cargar SeptimaCueva y se guarda con el archivo. file.N.weapons guarda el nombre de cada arma entregada por un cofre. No es un componente.
├── interface IHittable                     Assets/Scripts/World/IHittable.cs
│       void OnHit(Vector3 position, Projectile projectile)
│
└── UnityEngine.Object
    ├── ScriptableObject
    │   └── Gun                             Assets/Scripts/Guns/Gun.cs
    │           datos de un arma (nombre, sprite, tag del proyectil). Asset, no está en la escena.
    │
    └── MonoBehaviour
        ├── Entity                          Assets/Scripts/AI/Entity.cs
        │   │   salud: maxHealth, health, Health, AddHealth, SubtractHealth, IncreaseMaxHealth, RefillHealth, Restore, Die
        │   ├── Player                      Assets/Scripts/Player/Player.cs
        │   │       también usa esa salud. Exige Controller2D en el mismo objeto. Empieza con 6. Cada cápsula suma 3 al máximo y a la vida actual.
        │   │       Die: el sprite se apaga, explota (explosionPrefab, deathSound), suena Game_Over_Music, espera deathDelay y abre DialogueBox con «you died». El salto pregunta «try again?». A y D mueven la opción. Y carga el guardado (vida, XP y munición); si no hay, PrimeraCueva con armas de inicio. N carga Titulo. Al morir no se conserva el progreso de esa vida. Un golpe puede bajar el nivel si la XP pasa de 0. Con vida o XP en 0, esa barra se esconde. Player.IsDead bloquea disparo y puertas.
        │   └── Enemy : IHittable           Assets/Scripts/AI/Enemy.cs
        │       │   recibe balas: OnHit resta projectile.damage, muestra un letrero -N en el impacto
        │       │   y suelta tres círculos en el centro del sprite. Suena hurtSound; si big, hurtSoundBig (Balrog y los grandes)
        │       │   Die reproduce deathSound con Sound.Play, suelta experiencia, tira el corazón y, si ya tiene el Missile Launcher y está en 0, a veces suelta BalasMisil. FinishDeath apaga el objeto con SetActive(false). No lo destruye. Mannan no se apaga.
        │       │   sightDistance y SeesPlayer: el jugador está cerca si entra en esa distancia y un muro (capa Obstacles) no lo tapa.
        │       │   El rayo sale del centro del sprite. Cualquier hijo puede cambiar de actitud con eso.
        │       ├── BatBehaviour            Assets/Scripts/AI/BatBehaviour.cs
        │       │   │   movimiento propio del murciélago (sube y baja) y mira al jugador.
        │       │   └── BatBlackBehaviour  Assets/Scripts/AI/BatBlackBehaviour.cs
        │       │           idle hasta ver al jugador. Entonces fly: el mismo vuelo y un infinito de ancho width. Vida 4.
        │       ├── MannanBehaviour         Assets/Scripts/AI/MannanBehaviour.cs
        │       │       idle hasta ver al jugador. shot lanza MannanShot (BasuShot) con el mismo flipX; 4 s entre disparos. Con vida 0 se queda en dead, el sprite sigue y los colliders se apagan.
        │       ├── BalrogBehaviour         Assets/Scripts/AI/BalrogBehaviour.cs
        │       │       si ve al jugador, el baile: tres embestidas y un pisotón, y otra vez. 2 s entre embestidas. Walk en la carrera, el cuadro de salto en el brinco. Al caer, mueve la cámara un par de píxeles. El daño de contacto lo pone ContactHazard. Si trae shotPrefab, ya empezado el baile dispara BasuShot hacia el jugador cada 1.5 s. Al empezar la pelea enciende BossHealthBar. En CuevaBalrogFinal espera a BeginFight: no pega ni recibe. Al quedarse sin vida dice la frase y sale por el techo. En OctavaCueva espera el diálogo: la vida 60 se multiplica por 4 al pelear, corre a 3.5, salta a 9 tras cada embestida y dispara BasuShot. Cada golpe puede soltar una sola cosa. Al quedarse sin vida no se apaga: avisa y OctavaFinale lo explota.
        │       ├── FollowerBehaviour       Assets/Scripts/AI/FollowerBehaviour.cs
        │       │   │   mira al jugador. Si lo ve, lo sigue. flies en falso: brinca (hopSpeed, jumpSpeed, jumpSound).
        │       │   │   flies en verdadero: sin gravedad, vuela hacia él a hopSpeed. keepDistance, si es mayor que cero, es el radio al que no entra.
        │       │   │   El prefab Critter usa esta clase con flies en falso.
        │       │   ├── EggCritterBehaviour Assets/Scripts/AI/EggCritterBehaviour.cs
        │       │   │       flies en falso. Vida 4, vista 10 y salto 10. Espera 1.5 s en el suelo entre salto y salto.
        │       │   ├── BeetleBehaviour     Assets/Scripts/AI/BeetleBehaviour.cs
        │       │   │       flies en verdadero. Vuela a 2.5 y entra hasta el jugador. Si lo ve, el Animator pasa de Walk a Alert.
        │       │   ├── BasuBehaviour       Assets/Scripts/AI/BasuBehaviour.cs
        │       │   │       flies en verdadero. Vuela a 2 y se queda a attackDistance (3.5). Ahí carga y dispara BasuShot. Si el jugador se acerca, retrocede.
        │       │   ├── JellyBehaviour       Assets/Scripts/AI/JellyBehaviour.cs
        │       │   │       flies en verdadero. Idle corre tres veces, flipX, y otras tres. En QuintaCueva aparece siempre.
        │       │   ├── KuraraBehaviour      Assets/Scripts/AI/KuraraBehaviour.cs
        │       │   │       flies en verdadero. Idle mientras persigue. attack mientras no ve al jugador. En QuintaCueva aparece siempre.
        │       │   └── PowerCritterBehaviour Assets/Scripts/AI/PowerCritterBehaviour.cs
        │       │       │   idle hasta ver al jugador. Pasa a jump y luego a fly: se acerca 3 s, cae, espera 3 s en idle y lo sigue otra vez. Vida 16.
        │       │       └── AquaCritterBehaviour Assets/Scripts/AI/AquaCritterBehaviour.cs
        │       │               el mismo ciclo. Vida 6, salto 4 y avance 2.2.
        │       └── WalkerBehaviour         Assets/Scripts/AI/WalkerBehaviour.cs
        │           │   camina a moveSpeed. Al rayo de un muro (capa Obstacles) da la vuelta. El jugador no lo frena. No voltea el sprite.
        │           └── WalkGazeBehaviour   Assets/Scripts/AI/WalkGazeBehaviour.cs
        │               │   la mirada sigue el paso. Solo cambia flipX cuando la caminata da la vuelta, y una vez al empezar.
        │               ├── BastlBehaviour  Assets/Scripts/AI/BastlBehaviour.cs
        │               │       usa esa caminata. Vida 2, velocidad 8. El dibujo son las nubes de NpcEggs1.
        │               └── BehemothBehaviour Assets/Scripts/AI/BehemothBehaviour.cs
        │                       camina a 3. Si ve al jugador, pasa a los cuadros rojos y corre a angrySpeed (6).
        │
        ├── Projectile                      Assets/Scripts/Guns/Projectile.cs
        │   │   damage, speed, range. Al chocar llama OnHit en cada IHittable del collider.
        │   └── Missile                     Assets/Scripts/Guns/Missile.cs
        │           igual que la bala, con aceleración y explosión al morir.
        │
        ├── Surface : IHittable             Assets/Scripts/World/Surface.cs
        │       al recibir un disparo suelta partículas (en el murciélago, sangre).
        │
        ├── ContactHazard                   Assets/Scripts/World/ContactHazard.cs
        │       daño por contacto al jugador, en colisión o en trigger. No hereda de Enemy.
        │
        ├── Controller2D                    Assets/Scripts/Player/Controller2D.cs
        │   ├── struct RaycastOrigins       anidado, privado. Esquinas del collider para los rayos.
        │   └── struct CollisionInfo        anidado, público. above, below, left, right, pendientes.
        │
        ├── GunController                   Assets/Scripts/Guns/GunController.cs
        │       cambia de arma, la apunta y dispara usando el pool. Vive en Holster, hijo del prefab Player, con el sprite Gun. Las armas van en este orden: Polar Star, misil, Fireball y Bubbler. El misil, Fireball y Bubbler tienen unlockedByChest: no se equipan ni salen en el HUD hasta abrir el cofre de SegundaCueva, SextaCueva y CuartaCueva. SaveSlots copia nivel, experiencia, munición, cuál está equipada y esas armas al cruzar una puerta.
        ├── ObjectPoolManager               Assets/Scripts/Misc/ObjectPoolManager.cs
        │   └── class Pool                  anidada, serializable. tag, prefab y tamaño de un pool.
        │           recicla balas y partículas con SetActive. Los enemigos no entran en el pool. El prefab Assets/Prefabs/Misc/ObjectPoolManager.prefab está en cada cueva jugable. Sin él, GunController no tiene de dónde sacar el disparo.
        ├── PoolableParticleSystem          Assets/Scripts/Misc/PoolableParticleSystem.cs
        │       al activarse reproduce el ParticleSystem y se apaga al terminar.
        ├── PoolableAnimator                Assets/Scripts/Misc/PoolableAnimator.cs
        │       al activarse reinicia el Animator y apaga el objeto cuando el clip termina.
        │       No cambia sprites ni los mueve: eso vive en el clip.
        ├── BasuShot                        Assets/Scripts/AI/BasuShot.cs
        │       bala de Basu. Launch(dirección, velocidad) la mueve, lastima al jugador una vez y se destruye en un muro o a los 2.5 s.
        ├── DamagePopup                     Assets/Scripts/AI/DamagePopup.cs
        │       letrero rojo en píxeles. Show(posición, cantidad) arma "-N", salta y se borra. No es hijo del enemigo.
        ├── ExperienceDrop                  Assets/Scripts/AI/ExperienceDrop.cs
        │       triángulo naranja que suelta un enemigo. Al aparecer sale empujado, una animación gira su sprite, cae y rebota en el suelo. Guarda value. El jugador lo recoge y la experiencia va al arma equipada.
        ├── HeartDrop                       Assets/Scripts/AI/HeartDrop.cs
        │       corazón que suelta un enemigo. No cae: se queda donde salió. Al tocarlo, AddHealth suma healAmount y se destruye. CorazonVida trae 1. Corazones trae 3.
        ├── MissileAmmoDrop                 Assets/Scripts/AI/MissileAmmoDrop.cs
        │       BalasMisil. No cae. Al tocarlo suma 3 al Missile Launcher, sin mirar el nivel.
        ├── Sound                           Assets/Scripts/Misc/Sound.cs
        │       reproductor único. Play(AudioClip) hace PlayOneShot en el AudioSource del mismo objeto. El clip no vive aquí. PlayBoss pone un tema en loop y EndBoss devuelve la cueva. StopMusic la corta y no la devuelve.
        ├── Door                            Assets/Scripts/World/Door.cs
        │       encima, abajo, carga sceneName y recuerda spawnName. Cada instancia trae los suyos. Si keyId tiene texto, empieza cerrada: el cuadro dice opened the door. o couldn't open the door. Con la llave se abre y se gasta; el siguiente abajo cruza. Cerrada dibuja closedSprite (PuertaCerrada, 16×24) y abierta openSprite (Puerta_0). Door_Adelante de CuartaCueva pide CuartaCueva. Door_Adelante_2 de QuintaCueva pide QuintaCueva.
        ├── PlayerArrival                   Assets/Scripts/World/PlayerArrival.cs
        │       en el prefab del jugador. Si se continúa, lo pone donde se guardó. Si hay un spawn pendiente, en ese objeto vacío.
        ├── MapBackground                   Assets/Scripts/World/MapBackground.cs
        │       repite la imagen de fondo de la cueva y la mueve a la mitad de la velocidad de la cámara.
        ├── WeaponInventoryUI               Assets/Scripts/UI/WeaponInventoryUI.cs
        │       fila de iconos de las armas (Gun.inventoryIcon) al borde derecho del área 4:3, en la misma altura que el HUD de vida. Vive en el prefab WeaponInventoryCanvas. Cada icono mide lo mismo que todo el bloque de vida (el rect `hud`); la equipada va primero con su munición y las demás a su derecha. Entre el HUD y la equipada queda el hueco de la llave (`KeyIndicator`), siempre reservado para que la fila no salte al recogerla. El canvas es Screen Space Overlay con un CanvasScaler de 960×540 que ajusta por altura, y todo el bloque (barras, cifras y armas) está anclado arriba al centro en el prefab, con el borde izquierdo a unos 48 puntos del borde del área 4:3 de juego. Ese área es la del `PixelPerfectCamera` (320×240); a los lados de una pantalla ancha quedan franjas negras y el HUD no debe caer ahí. Crece con la pantalla como el cuadro de diálogo. No lo pases a World Space ni le pongas escala en la escena. El script no reancla nada al arrancar. Se actualiza con GunController.OnGunChanged.
        ├── KeyIndicator                    Assets/Scripts/UI/KeyIndicator.cs
        │       en el mismo canvas, dentro de la fila de armas. Icono de la llave (Llave_0), del mismo alto que el arma equipada y a su izquierda. Sale si queda alguna llave. El disquete las escribe en file.N.keys.
        ├── StatusHud                       Assets/Scripts/UI/StatusHud.cs
        │       en el mismo canvas. HP_bar y XP_bar son sliders. lvl_count, hp_digit_1 y hp_digit_2 son sprites numbers_0 a numbers_9: nivel del arma equipada y la vida en dos dígitos.
        ├── BossHealthBar                  Assets/Scripts/UI/BossHealthBar.cs
        │       en el mismo canvas, abajo al centro. El dibujo es boss_hp y el relleno es la vida de Balrog. Apagada hasta que la pelea empieza, en CuevaBalrogFinal y en OctavaCueva.
        ├── BalrogIntro                    Assets/Scripts/World/BalrogIntro.cs
        │       en el trigger Balrog_trigger de CuevaBalrogFinal. Pausa a Quote y a Toroko, lleva la cámara, abre el cuadro y, al caer ahí, empieza la pelea.
        ├── SextaIntro                     Assets/Scripts/World/SextaIntro.cs
        │       en SextaCueva. La primera vez que Quote entra, abre solo la transmisión. Al cerrar, el juego sigue.
        ├── OctavaFinale                   Assets/Scripts/World/OctavaFinale.cs
        │       en OctavaCueva. Al entrar abre el cuadro con Seal Chamber. La pelea usa Last Battle. Al caer, silencio, parpadeo blanco y explosiones, y después Toroko y los créditos del menú. Esc carga Titulo. El velo negro va en el canvas del HUD.
        ├── TitleMenu                       Assets/Scripts/UI/TitleMenu.cs
        │       en la escena Titulo. «continue» o «new game», y después file 1, file 2 o file 3. Un archivo usado muestra la hora del guardado, la vida actual y máxima, y las armas (Polar Star más las de cofre). Uno vacío dice empty. La manita marca la opción. TitleCanvas usa el mismo CanvasScaler que el cuadro: 320×240, ajustado por altura.
        ├── DialogueBox                     Assets/Scripts/UI/DialogueBox.cs
        │       en text_bg, dentro del prefab DialogueCanvas (una instancia en cada escena menos Titulo), apagado. El texto es text_box y se escribe letra a letra con typeSound. face_icon es el icono de quien habla. El dibujo del cofre es el hijo objeto. yes, no y manita salen en la pregunta del guardado. Abajo abre; el salto avanza y cierra. El flujo está en Docs/dialogo.md.
        ├── LifeCapsule                     Assets/Scripts/World/LifeCapsule.cs
        │       en CapsulaCorazon. Abajo, estando encima, abre el cuadro con sus frases. Al cerrar sube la vida máxima 3 y se destruye.
        ├── KeyItem                         Assets/Scripts/World/KeyItem.cs
        │       en Llave. Abajo, estando encima, abre «obtained a Key.», suena pickupSound y al cerrar anota el objeto, guarda su keyId y se destruye. Si ya se recogió, Start lo borra. La de CuartaCueva es CuartaCueva y la de QuintaCueva es QuintaCueva.
        ├── TreasureChest                   Assets/Scripts/World/TreasureChest.cs
        │       en Cofre. Abajo lo abre. La segunda frase es «Obtained the » más itemName. El dibujo es itemSprite, en el cuadro objeto. Los dos se ponen en la instancia de la escena. Si grantGun está puesto, esa arma pasa a poder usarse.
        ├── HeartComputer                   Assets/Scripts/World/HeartComputer.cs
        │       en ComputadoraCorazon. Abajo abre «life refilled». Al cerrar, RefillHealth deja la vida actual en el máximo y, si ya tiene el Missile Launcher, RefillAmmo deja los cohetes al máximo. Se puede usar otra vez.
        └── SavePoint                       Assets/Scripts/World/SavePoint.cs
                en el prefab SavePoint. Abajo abre «Do you want to save». La manita marca yes o no. Yes sobreescribe el archivo elegido y deja «Game Saved.».
```

`General` y `Direction` no declaran padre: en C# quedan bajo `System.Object`. `IHittable` no hereda de nada.

## Quién implementa IHittable

| Clase | Qué hace OnHit |
|---|---|
| `Enemy` | Resta `projectile.damage` a la salud heredada de `Entity`, muestra `-{daño}` con `DamagePopup` y suelta `particle_enemyhit` en el centro del sprite. |
| `Surface` | Spawnea las partículas indicadas en `surfaceHitParticlesTag`. |

Un mismo objeto puede llevar las dos. El murciélago las lleva: la bala baja la vida y suelta sangre en el mismo impacto. `Projectile.CheckForCollisions2D` recorre todos los `IHittable` del collider.

## Composición, no herencia

Estas piezas se juntan en el GameObject. No son hijas unas de otras.

| Pieza | Pregunta que responde |
|---|---|
| `Enemy` (vía `BatBehaviour`) | Tiene vida y se le puede disparar. |
| `ContactHazard` | Al tocarlo, lastima al jugador (`damageOnHit` → `Player.ApplyDamage`). |
| `Surface` | Al dispararle, suelta partículas. |

`ContactHazard` está aparte porque los pinchos también lastiman y no son enemigos. El tilemap `Hazards` (capa 13) en `PrimeraCueva`, `SegundaCueva` y `SampleScene` lleva `ContactHazard` y no lleva `Enemy`. `EscenaBase` tiene el objeto `Hazards` sin ese script.

El murciélago lleva los tres: `BatBehaviour`, `ContactHazard` (`damageOnHit: 1`) y `Surface` (`particle_blood`).

## Hechos que evitan releer las escenas

- El prefab del murciélago es `Assets/Prefabs/Enemies/Bat/Bat.prefab`. En la misma carpeta están `Idle.anim` y `BatAnimatorController.controller` (un estado, Idle). El dibujo salió de `NpcCemet.png` y ahora vive en `Assets/Textures/Sprites/NPC/Bat.png` (tres cuadros, 16×16).
- El critter usa `Assets/Textures/Sprites/NPC/Critter.png` (tres cuadros, 16×16), también sacados de `NpcCemet.png`: dos de espera y el salto.
- El prefab de Bastl es `Assets/Prefabs/Enemies/Bastl/Bastl.prefab`, con `Walk.anim` y `BastlAnimatorController.controller`. El dibujo son seis cuadros de 32×16 en `NpcEggs1.png`, pivote abajo. El collider sólido excluye la capa Player; un trigger del mismo tamaño sigue lastimando por `ContactHazard`. El rigidbody ignora a otros enemigos, tiene gravedad y la rotación congelada. La caminata vive en `WalkerBehaviour`; Bastl solo fija la vida. Bastl y Behemoth cuelgan de `WalkGazeBehaviour`: el sprite solo se voltea al dar la vuelta.
- Beetle está en `Assets/Prefabs/Enemies/Beetle/Beetle.prefab`. `Walk.anim` son los cuadros verdes y `Alert.anim` los oscuros. El bool del Animator es `Alert`. `flies` está encendido: sin gravedad, mira al jugador y vuela hacia él cuando lo ve.
- Balrog está en `Assets/Prefabs/Enemies/Balrog/Balrog.prefab`. El dibujo sale de `NpcBllg.png`: catorce cuadros de 40×24, solo el lado izquierdo (el otro es el volteo). `Idle.anim` recorre las caras. `Walk.anim` es el paso y el cuadro de salto es `jumpSprite`. `BalrogBehaviour`: si ve al jugador, tres embestidas (`chargeSpeed` 5) y un pisotón, y se repite. 2 s de pausa entre embestidas. Cada embestida mira hacia Quote y corre hasta un muro, hasta pasarlo, o 3 s. Al caer del pisotón, la cámara (hija del jugador, sin script) tiembla 2 píxeles un instante y vuelve a (0, 0, -10). Vida 30, daño de contacto 4. El prefab no trae bala. Si la instancia pone `shotPrefab`, ya empezado el baile dispara `BasuShot` hacia el jugador a `shotSpeed` 5, cada 1.5 s, el mismo orbe que Basu. En `OctavaCueva` esa instancia tiene vida 60, `chargeSpeed` 5.5 y el prefab `BasuShot`. Al empezar la pelea, `OctavaFinale` pasa la vida a 240, la carrera a 3.5 y el salto a 9, uno después de cada embestida. En `CuevaBalrogFinal` queda el prefab tal cual. El humo y la roca de esa hoja no van en el prefab.
- De `NpcWeed.png` salieron los enemigos de Grasstown, en `Assets/Prefabs/Enemies/`: `PowerCritter` (`PowerCritterBehaviour`: idle, al ver al jugador jump y luego fly 3 s, cae, espera 3 s y lo sigue; vida 16), `AquaCritter` (`AquaCritterBehaviour`: el ciclo de PowerCritter, vida 6, salto 4 y avance 2.2; en la hoja se llama critter), `BatBlack` (el murciélago negro, `BatBlackBehaviour`: idle hasta ver al jugador, luego fly con el vuelo del murciélago y un infinito de ancho `width`; vida 4), `Mannan` (`MannanBehaviour`: idle, shot cada 4 s con el mismo flipX, y dead se queda en el sitio sin poder recibir golpes), `Jelly` (`JellyBehaviour`: Idle tres veces, flipX y otras tres; vida 4) y `Kurara` (`KuraraBehaviour`: Idle al perseguir, attack mientras no ve al jugador; vida 40). Los dos están en `QuintaCueva` y aparecen siempre. Los que brincan o vuelan usan `FollowerBehaviour`. El corte de los cuadros está en el `.meta` de esa hoja. Frog, petit y el arte sin usar de esa hoja no tienen prefab.
- Basu está en `Assets/Prefabs/Enemies/Basu/Basu.prefab`. `Fly.anim` son las alas y `Charge.anim` la mancha verde. El bool es `Charging`. La bala es `BasuShot.prefab`, el orbe verde. `flies` está encendido y no tiene gravedad. Sigue al jugador y se detiene a `attackDistance` (3.5) para disparar. Si el jugador entra en ese radio, Basu se aleja.
- El prefab del critter usa `FollowerBehaviour` con `flies` en falso: en el suelo brinca hacia el jugador. EggCritter está en `Assets/Prefabs/Enemies/EggCritter/EggCritter.prefab`. Usa `EggCritterBehaviour`: la misma lógica, con `flies` en falso, vida 4, vista 10 y salto 10. En el suelo espera 1.5 s entre un salto y el siguiente, y parpadea; al saltar usa el cuadro de la boca abierta.
- El prefab de Behemoth es `Assets/Prefabs/Enemies/Behemoth/Behemoth.prefab`, con `Walk.anim`, `Angry.anim` y `BehemothAnimatorController.controller` (bool `Angry`). El dibujo sale de `Assets/Textures/Sprites/NPC/NpcEggs1.png`: ocho cuadros grises de 32×24 (caminar) y cuatro rojos (enfado). Pivote abajo. Hay una instancia en `PrimeraCueva`, en (12.5, -9.5), el mismo suelo que el critter. Misma idea de colliders y rigidbody que Bastl. Vida 6. Camina a 3 y, si `SeesPlayer` es cierto, a `angrySpeed` (6). Si el jugador se va o un muro lo tapa, vuelve al paso gris.
- De `NpcSym.png` salieron hojas propias y prefabs en `Assets/Prefabs/Objetos/`: `IconoGuardado` (el disquete), `Cofre`, `ComputadoraCorazon`, `CapsulaCorazon`, `CorazonVida`, `Corazones`, `MunicionMisil` (el rombo que gira), `BalasMisil` (las barras azules) y `Llave`. `Llave` lleva `KeyItem`: un trigger, la frase en el componente y `pickupSound` (el clip `Assets/Sounds/Items/key.wav`). Al pulsar abajo suena y abre el cuadro; al cerrar `MarkTaken` evita que vuelva, `GrantKey` guarda su `keyId` y se destruye. Si esa llave ya está en `taken`, `Start` la borra. El icono es `KeyIndicator`, a la izquierda del arma equipada, mientras quede alguna. El disquete las escribe en `file.N.keys`. La de `CuartaCueva` (`keyId` CuartaCueva) abre `Door_Adelante`. La de `QuintaCueva` (`keyId` QuintaCueva) abre `Door_Adelante_2`. El cuadro dice `opened the door.` o `couldn't open the door.`; si se abre, esa llave se gasta y el siguiente abajo cruza. Cerrada se ve `PuertaCerrada` (16×24, el rosa del arco queda transparente) y abierta `Puerta_0`. `CapsulaCorazon` lleva `LifeCapsule`: un trigger, las frases en el propio componente y, al cerrar el cuadro, +3 de vida máxima. `Cofre` lleva `TreasureChest`: un trigger, orden de dibujo -1, y en la instancia de la escena `itemName`, `itemSprite` y `grantGun`. El de SegundaCueva da el Missile Launcher, el de SextaCueva la Fireball y el de CuartaCueva el Bubbler. `ComputadoraCorazon` lleva `HeartComputer`: un trigger, orden de dibujo -1 y, al cerrar el cuadro, la vida actual vuelve al máximo. `SavePoint` lleva el mismo nombre de script: un trigger, orden de dibujo -1, y al confirmar `yes` sobreescribe en `PlayerPrefs` el archivo elegido: escena, posición, vida, armas y lo recogido. El cuadro es el `Canvas` de la escena, apagado. El texto es `msj` y el dibujo del cofre es `objeto`. La puerta está en `Assets/Prefabs/Enemies/Puerta/Puerta.prefab`, con sus tres cuadros. El viaje no va en el prefab: en la escena se le agrega `Door` (`sceneName`, `spawnName`) y el `BoxCollider2D` queda en trigger. `PlayerArrival` va en el prefab del jugador.
- Instancias: una en `SampleScene` (en -3, 3) y tres en `PrimeraCueva` (`Bat`, `Bat (1)`, `Bat (2)`). Cada una solo cambia la posición. El prefab trae la capa Enemies (11), SpriteRenderer, Animator, CircleCollider2D, Rigidbody2D (sin gravedad, rotación congelada), BatBehaviour (`life: 5`), ContactHazard (`damageOnHit: 1`) y Surface (`particle_blood`).
- `Site_Bat_01`, `Site_Bat_02` y `Site_Bat_03` en `PrimeraCueva` son transforms vacíos. No tienen script.
- `Enemy` no está colgado solo. En la escena el componente es `BatBehaviour`. En `Awake` copia su `life` a `maxHealth` y luego `Entity` llena la vida actual. Un jefe que herede de `Enemy` hace lo mismo con otro número.
- La salud vive en `Entity`. `Player` también hereda de ahí. Mover la salud a `Enemy` deja al jugador sin ella.
- `Die` de `Enemy` llama a `Sound.instance.Play(deathSound)`, luego a `base.Die()`, suelta `ExperienceDrop` con `experience` (cada enemigo trae 3), tira el corazón, suelta munición de misil y llama a `FinishDeath`. El cierre de costumbre hace `SetActive(false)`. `MannanBehaviour` lo cambia: pasa a `dead`, deja el sprite y apaga los dos colliders, así la bala ya no lo toca. El sorteo del corazón es 1 de cada 7 para `CorazonVida`. Si al jugador le faltan más de 1 de vida, además 1 de cada 5 suelta `Corazones`. Los dos pueden salir en la misma muerte. El murciélago y el critter tienen `ID39_snd_enemy_damage.wav` en `deathSound`. La vida se asigna en `Awake`, que no vuelve a correr si el objeto se reenciende.
- El objeto `Audio` está solo en `PrimeraCueva`. Lleva `Sound` y un `AudioSource` sin clip y sin loop. `Awake` de `Sound` llena `instance`. Sin ese objeto en la escena que corre, `Sound.instance` es null y `Die` lanza `NullReferenceException` antes de apagar al enemigo.
- Ese apagado no se guarda en el `.unity`. `SceneManager.LoadScene` en modo Single descarga la copia y crea otra desde el archivo, activa y con la vida llena. En modo Additive, si la escena sigue cargada, el murciélago apagado sigue muerto.
- El pool (`ObjectPoolManager`) recicla proyectiles y partículas. Los enemigos no entran en él. El cristal `ExperienceDrop` se instancia al morir: sale empujado, cae y rebota. El giro es la animación `ExperienceDropSpin`, que rota el transform del hijo `Sprite`. El dibujo es un solo sprite, `Assets/Textures/Sprites/Weapons/ExperienceDrop.png`. A los 5 segundos parpadea y a los 6,5 desaparece. En cada bote contra el suelo suena `bounceSound` y vuelve a subir un poco. Guarda `value`. Al tocar al jugador, la experiencia va al arma equipada. El collider sólido ignora Player y Enemies; el trigger sigue pudiendo tocar al jugador. `CorazonVida` y `Corazones` usan `HeartDrop`: no caen, el sólido se apaga, se quedan donde salieron y a los 5 segundos parpadean y desaparecen. Al recogerlos suena `health_refill`. `healAmount` 1 y 3. El enemigo los referencia en `smallHeartPrefab` y `bigHeartPrefab`. `BalasMisil` usa `MissileAmmoDrop`: tampoco cae, parpadea igual y al recogerlo suma 3 al Missile Launcher. Sale 1 de cada 4, y solo si ya tiene el Missile Launcher y está en 0. El enemigo lo referencia en `missileAmmoPrefab`.
- El golpe de una bala en un enemigo, aparte de la sangre de `Surface`, nace en el centro del `SpriteRenderer`. El prefab `Assets/Prefabs/Particles/EnemyHitCaret.prefab` trae tres círculos (`Circle`, `Circle (1)`, `Circle (2)`). La animación `EnemyHitCaret` pasa por `Caret_11`, `Caret_12`, `Caret_13` y `Caret_14` y los separa. Ese movimiento no está en código. `PoolableAnimator` reinicia el estado `Pop` y apaga el objeto al terminar el clip, para que el pool lo reutilice. El tag es `particle_enemyhit` (tamaño 8) en el prefab `ObjectPoolManager`, que está en cada cueva jugable. El murciélago y el critter lo traen en `hitCaretTag`.
- Capas en `ProjectSettings/TagManager.asset`: 9 Player, 10 Obstacles, 11 Enemies, 12 PlayerProjectiles, 13 Hazards. La Polar Star pega en Obstacles y Enemies (`hittableMask` bits 3072).
- La `Main Camera` es hija del jugador en `PrimeraCueva`, `SegundaCueva` y `SampleScene`. No hay script que la mueva: su posición local es (0, 0, -10) y se desplaza con él. `BalrogBehaviour` la corre un par de píxeles al caer del pisotón y la deja otra vez en (0, 0, -10). Sigue teniendo `PixelPerfectCamera` (16 píxeles por unidad, referencia 320×240). `EscenaBase` no tiene jugador, así que ahí la cámara queda en la raíz.
