
# El regreso del conejo

## 1. Descripción

El regreso del conejo es un videojuego de plataformas 2D desarrollado en Unity con C#. El jugador controla a un conejo que se desplaza por el escenario, recolecta zanahorias, evita al zorro enemigo y llega a la meta.

El juego incluye movimiento, carrera, salto, sistema de vidas, animaciones, efectos de sonido e interfaz gráfica.

## 2. Stack del proyecto

- **Motor de desarrollo:** Unity 6000.6.3f1.
- **Lenguaje de programación:** C#.
- **Física y colisiones:** Unity 2D Physics.
- **Sistema de entrada:** Unity Input System.
- **Interfaz gráfica:** Unity UI y TextMesh Pro.
- **Control de versiones:** Git.
- **Repositorio:** GitHub.

## 3. Arquitectura

El proyecto organiza sus recursos y scripts en las siguientes carpetas:

```text
BUNNY_GAME/
├── Assets/
│   ├── Audio/
│   ├── Prefabs/
│   ├── Scenes/
│   ├── Scripts/
│   ├── Settings/
│   ├── Sprites/
│   ├── TextMesh Pro/
│   └── Welcome/
├── Packages/
├── ProjectSettings/
├── UserSettings/
└── README.md
```

### Scripts principales

| Script | Función |
|---|---|
| PlayerController.cs | Controla el movimiento, la carrera y el salto del conejo. |
| GameManager.cs | Administra las vidas, las zanahorias y el estado de la partida. |
| Zorro.cs | Controla la patrulla, la persecución y el daño del enemigo. |
| Zanahoria.cs | Gestiona la recolección de zanahorias normales y doradas. |
| Meta.cs | Detecta el contacto del jugador con la meta. |
| HUD.cs | Actualiza el contador, las vidas y los paneles de la interfaz. |
| AudioManager.cs | Administra los efectos de sonido. |
| AnimadorSprites.cs | Actualiza los sprites según el movimiento del personaje. |
| CamaraSigue.cs | Controla el seguimiento de la cámara. |

## 4. Ejecución

### Requisitos

- Unity Hub.
- Unity 6000.6.3f1 o una versión compatible.
- Archivos completos del proyecto.

### Pasos para ejecutar

1. Descargar o clonar el repositorio.
2. Abrir Unity Hub.
3. Seleccionar la opción para agregar un proyecto existente desde el disco.
4. Seleccionar la carpeta raíz `BUNNY_GAME`.
5. Esperar a que Unity cargue el proyecto.
6. Abrir la escena `Pieza1_Montejo.unity`, ubicada en `Assets/Scenes/`.
7. Presionar el botón Play en el editor de Unity.


## 5. Colaboradores

- Deysi Guadalupe Montejo García
- Clara Belén Gómez Gómez
- Adrián Oswaldo López Suárez

### Público / descargar

Repositorio del proyecto:

https://github.com/montejodeysi5-arch/bunny_game

Para descargar el proyecto:

1. Abrir el repositorio en GitHub.
2. Seleccionar el botón Code.
3. Elegir Download ZIP.
4. Extraer los archivos descargados.
5. Abrir la carpeta del proyecto desde Unity Hub.
