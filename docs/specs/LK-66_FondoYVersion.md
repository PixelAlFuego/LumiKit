# LK-66 — Fondo de escena y versión del menú
Estado: 🟡 implementado sin verificar (Sesión 15, 2026-11-26) · Depende de: LK-13, LK-14, LK-18 (✅) · Diseño: GDD §2.6 (línea 543), líneas 430, 863 y 1134; spec de LK-60 (filas 22 y 23)

## Objetivo
Fondo del GDD en `01_MainMenu` y `02_Demo_2D`, fijo a la pantalla y detrás de todo, sin bloquear clics. El texto "v0.1 MVP" del menú pasa a "v" + `Application.version`. Tiempo máximo: 1,5 h (BACKLOG > fase 9).
Es fondo de escena, no interfaz: la regla "sin degradados en la interfaz" (GDD línea 430) no lo cubre aunque se monte con uGUI.
Desviación del GDD (línea 1134), aceptada por el usuario: el degradado sin compresión (comprimido saldría a escalones) y la retícula de tipo Sprite (se repite con Image Tiled, sin código de runtime).

## Archivos
| Archivo | Cambio |
|---|---|
| `Runtime/Scripts/UI/LumiTheme.cs` | Sólo una sección nueva: `BackgroundTop` (Void), `BackgroundBottom` (Surface), `BackgroundGrid` (Border al 20 %), `BACKGROUND_GRID_SPACING` (64) |
| `Assets/Editor/SceneBackgroundBuilder.cs` | Nuevo. Menú `LumiKit/UI/Generar texturas del fondo (LK-66)` y el montaje que usan los dos generadores de escena |
| `Assets/Editor/MainMenuSceneBuilder.cs` | Monta el fondo y lo comprueba. Versión: `VERSION_PREFIX` + `Application.version` |
| `Assets/Editor/DemoSceneBuilder.cs` | Monta el fondo y lo comprueba. Nada más |

## Contrato
- `Textures/Demo/TEX_BackgroundGradient_1024.png`: 1×1024, Default, sRGB, Clamp, Bilinear, sin compresión, sin mipmaps. Oscuro arriba (usuario): fila superior Void, inferior Surface (en `Texture2D`, y = 0 es la fila de abajo).
- `Textures/Demo/TEX_BackgroundGrid_64.png`: 64×64, máscara blanca de 1 px en la fila y la columna 0, resto transparente. Sprite, Full Rect, PPU 100, Point, Repeat, sin compresión. El color y el 20 % salen de `LumiTheme.BackgroundGrid`, no de la textura.
- Reescribir las texturas conserva su GUID. Sin diálogos (MCP).
- Raíz `SceneBackground` (capa UI): Canvas Screen Space - Camera (cámara de la escena, `planeDistance` 100, `sortingOrder` -1000), CanvasScaler 1920×1080 con match = height y Reference PPU 100 (el del sprite): baldosa de 64 px a 1920×1080. Sin ningún raycaster. Hijos a pantalla completa: `Gradient` (RawImage) y `Grid` (Image Tiled); `raycastTarget` apagado en los dos.
- Los generadores de escena abortan sin tocar nada si faltan las texturas, y no guardan si el fondo no tiene cámara (como Overlay taparía todo), si lleva raycaster o un gráfico con `raycastTarget`.
- Versión leída al generar, no en runtime: en el proyecto del comprador `Application.version` sería la suya. Cada cambio de Version obliga a regenerar `01_MainMenu` (LK-27). Vacía: el generador aborta.

## Banco de pruebas
Orden: texturas → `01_MainMenu` → `02_Demo_2D` (verificador, MCP). Usuario: `docs/PASOS_UNITY.md`.

## Criterios de aceptación
- [ ] Consola sin errores ni avisos al generar las texturas y las dos escenas, y en Play.
- [ ] Fondo con degradado (oscuro arriba) y retícula en las dos escenas, detrás de todo.
- [ ] Captura de la demo a 1920×1080 (verificador): 64 px entre dos líneas de la retícula.
- [ ] En la demo, paneo y zoom: el fondo no se mueve; selección, paneo y zoom como antes.
- [ ] El panel de Ajustes se ve por encima del fondo.
- [ ] El menú dice "v1.0.0".
- [ ] El fondo tiene cámara asignada (sin ella taparía la escena).

## Fuera de alcance
Escalones del degradado (si se ven, v1.1), fondo en otras escenas, retícula que se mueva con el mundo, shader propio.
