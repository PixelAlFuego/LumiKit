# Pasos en Unity
Sesión 14 · LK-60: capturas a 1920×1080 del menú y de la demo, para la auditoría. Qué se verifica: `docs/STATE.md` > Pendiente de verificación. Aquí, cómo.
Este archivo se reemplaza entero en cada tarea que necesite acciones del usuario en el editor de Unity.

## Antes de empezar
- `02_Demo_2D.unity` se captura tal cual (4 líneas que Unity recalcula: STATE > Dudas). La restauro en el paso 4.
- Proyecto `LumiKit_Project` abierto en Unity 6000.0.83f1 (rama `develop`).
- **No guardes ninguna escena.** Si Unity pregunta si guardar: **Don't Save**.
- Consola de Unity: `Window > General > Console`. Anota el texto de cualquier línea roja o amarilla que mencione `LumiKit`.
- Enciende el servidor de MCP for Unity (ventana `MCP for Unity`) y escríbeme "MCP listo".
- Pestaña `Game` visible (no detrás de `Scene`). Desplegable de resolución de esa pestaña: `1920x1080`; si no está, `+` > Fixed Resolution 1920 × 1080.
- Las capturas van a `Temp/Captures` (planeado; la crea la primera captura). Unity borra `Temp/` al cerrarse.

## Paso 1 — Menú
1. `Project` > `Assets/LumiKit/Scenes` > doble clic en `01_MainMenu`. Play.
2. Cuando se vea el menú, escríbeme "menú listo". No toques nada hasta que te diga "capturado".
3. Play otra vez para parar.

## Paso 2 — Demo sin selección
1. Doble clic en `02_Demo_2D`. Play. No hagas clic en nada.
2. Escríbeme "demo lista" y espera "capturado".

## Paso 3 — Demo con la runa
1. Sin parar Play: clic en la runa. **Esperado:** panel "Contorno 2D".
2. Escríbeme "runa lista" y espera "capturado".
3. Play otra vez para parar.

## Paso 4 — Cierre
1. Copia las capturas de `Temp/Captures` fuera de `Temp/` antes de cerrar Unity.
2. Doble clic en `01_MainMenu` (si pregunta por la 02: **Don't Save**). Escríbeme "menú abierto": restauro `02_Demo_2D.unity` con `git restore`.
3. Cierra la ventana `MCP for Unity` (con el servidor apagado congela el editor cada 2 s).
4. Repórtame las líneas rojas o amarillas de la consola, por paso.
