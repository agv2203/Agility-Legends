# Agility Legends

Crea desde cero "Agility Legends", un juego de agility canino en Unity 6 LTS (C#), 2D con vista cenital. Los textos del juego van en español.

Antes de empezar, revisa las skills disponibles, dime cuáles de Unity vas a usar y úsalas. Si hay un MCP de Unity conectado, úsalo para montar y probar escenas.

## Objetivo principal

El juego debe ser lo más realista y divertido posible. El reglamento y el comportamiento del perro han de ser fieles, y el control, ágil y satisfactorio. Si el realismo perjudica la diversión, propónme opciones antes de decidir.

## Forma de trabajo

- Primero propón arquitectura y plan por fases, y espera mi aprobación.
- Fases:
  1. Proyecto, pista y guía.
  2. Perro y órdenes.
  3. Obstáculos y física.
  4. Reglas, cronómetro y marcador.
  5. Menús, animaciones, sonido y extras.
- Al final de cada fase: compila, prueba, haz commit y pídeme que juegue y valore sensaciones antes de seguir.
- Crea un `CLAUDE.md` breve con las reglas de trabajo y una referencia a este archivo.

## Git y GitHub

- Repositorio: https://github.com/agv2203/Agility-Legends
- Antes de crear nada, conecta la carpeta con el repositorio y revisa qué contiene. Si ya hay archivos, dímelo y no los borres ni sobrescribas sin mi permiso.
- Añade un `.gitignore` para Unity (Library, Temp, Logs, Obj, Build, UserSettings) y usa Git LFS para imágenes, audio y otros binarios grandes.
- Haz commit al terminar cada cambio que funcione, con mensajes claros en español, y push al cerrar cada fase.
- No uses push forzado ni subas contraseñas, tokens o claves.
- Anota estas normas en `CLAUDE.md`.

## Identidad

- Nombre: Agility Legends.
- Eslogan: "Train. Run. Become a legend."
- Tono alegre, deportivo y competitivo, para todos los públicos.
- Menú principal con título, eslogan y botones Jugar, Perros, Cómo se juega y Salir.
- Al dar la orden de salto, muestra un "¡HOOP!" animado sobre el guía.

## Realismo

- Movimiento con aceleración, frenada, inercia y radios de giro según velocidad.
- El perro lee el cuerpo del guía: sigue su posición y dirección, y puede equivocarse si la orden llega tarde o pronto.
- Animaciones de carrera, salto, aterrizaje, slalom, túnel y contactos.
- Sombra que muestre la altura, y barras que reboten y caigan.
- Sonidos de ladridos, pisadas, barras, túnel, público y pitido del juez.

## Diversión

- Controles que respondan al instante y una partida de 30 a 60 segundos.
- Reintentar con una sola tecla.
- Efectos al hacer un obstáculo perfecto, y combo por órdenes a tiempo (solo visual, sin alterar la puntuación oficial).
- Mejor marca y fantasma del mejor recorrido.
- Medallas, y perros desbloqueables con atributos y personalidad propios.
- Tutorial corto que enseñe cada orden, y modo Fácil con ayudas visuales.

## Pista

- 1 unidad = 1 m. Pista de 20 x 40 m.
- Cada pista tiene entre 16 y 23 obstáculos numerados, además de salida y meta.
- La mayoría son vallas (más de la mitad). El resto combina pasarela, empalizada, slalom, doble salto, túnel y aro.
- El recorrido se hace en orden, del 1 al último. El siguiente obstáculo se resalta.
- Un mismo obstáculo físico puede llevar más de un número.
- Recorrido de 100 a 250 m, con 6 a 8 m entre obstáculos.
- Categoría estándar (L), Grado 1.
- Define cada pista como dato (ScriptableObject), para añadir más sin tocar código, y valida al cargarla que cumple estas reglas.

## Obstáculos (todos como prefabs)

- **Valla:** barra a 55-60 cm, derribable.
- **Doble salto:** dos barras, la trasera a 55-60 cm, la delantera 15-25 cm más baja, separación máxima 50 cm.
- **Aro (rueda):** centro a 80 cm, abertura de 60 cm.
- **Túnel:** 60 cm de diámetro, 3 a 6 m de largo, curvable.
- **Slalom:** 12 picas separadas 60 cm; la primera queda a la izquierda del perro.
- **Pasarela:** altura 1,20-1,30 m, tres tablones de 3,60-3,80 m x 30 cm, zonas de contacto de 90 cm.
- **Empalizada:** dos rampas de 2,65-2,75 m, cima a 1,70 m, zonas de contacto de 106 cm.

## Física y colisiones

- Simula la altura como un eje propio (salto en parábola, subida y bajada de rampas) aunque la vista sea cenital.
- Colliders para barras, picas, aro y rampas. Las barras caen si el perro salta tarde o bajo. El guía no puede atravesar obstáculos.

## Guía

Se maneja con teclado (Input System nuevo, preparado para añadir mando).

- Moverse: WASD o flechas.
- Atributos: velocidad, radio (distancia a la que el perro obedece) y giro (rapidez al cambiar de dirección).

## Perro

Se mueve solo, según la posición y las órdenes del guía.

- Atributos: velocidad, precisión, agilidad, inteligencia.
- Órdenes:

| Orden | Tecla | Efecto |
|---|---|---|
| para | Q | Detiene al perro hasta la siguiente orden |
| hoop | Espacio | Salta valla, doble salto o aro |
| pasa | E | Hace el slalom |
| zona | R | Frena para pisar el contacto de pasarela o empalizada |

- Entra en el túnel sin orden, si el guía lo dirige hacia él.
- La inteligencia reduce el retardo y los errores de comprensión; la precisión afecta a barras, contactos y slalom; la agilidad, a saltos y giros. El radio y la posición del guía modifican la probabilidad de obedecer.
- Define perros y guías con ScriptableObjects, para añadir más sin tocar código. Crea 2 perros y 1 guía con valores distintos.

## Reglas

- **Falta (+5):** derribar una barra, no pisar el contacto de bajada, fallo en el slalom (se penaliza una vez y hay que corregirlo), guía que toca al perro.
- **Rehúse (+5):** pararse ante el obstáculo, pasar de largo, entrar y salir del túnel, entrada incorrecta al slalom, bajar de la pasarela antes de la rampa de descenso.
- La orden "para" lejos de un obstáculo no es rehúse.
- **Eliminación:** 3 rehúses, orden incorrecto, obstáculo en sentido contrario, superar el TMR o que el guía derribe o ejecute un obstáculo.
- TRS = longitud / 3,2 m/s. TMR = longitud / 2,5 m/s.
- Penalización = faltas y rehúses + 1 punto por segundo sobre el TRS.
- **Calificación:** Excelente 0-5,99; Muy bueno 6-15,99; Bueno 16-25,99; No clasificado desde 26.
- El cronómetro va de la salida a la meta, en centésimas. Muestra tiempo, faltas, rehúses y resultado final.

Deja medidas, atributos y tiempos configurables y añade tests de las reglas.
