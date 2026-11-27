# Pasos en Unity
Sesión 15 · LK-66: fondo de escena y versión del menú. Qué se verifica: `docs/STATE.md` > Pendiente de verificación y `docs/specs/LK-66_FondoYVersion.md` > Criterios. Aquí, cómo.
Este archivo se reemplaza entero en cada tarea que necesite acciones del usuario en el editor de Unity.

## Antes de empezar
- La Version `1.0.0` ya está en disco y commiteada (`chore(build)`): no hace falta guardar el proyecto.
- Las texturas del fondo, `01_MainMenu` y `02_Demo_2D` ya están generadas (verificador, por MCP). No regeneres nada.
- **No guardes ninguna escena.** Si Unity pregunta si guardar: **Don't Save**.
- Game view a `1920x1080` (desplegable de resolución arriba del Game view).
- Consola: `Window > General > Console`. Anota el texto de cualquier línea roja o amarilla que mencione `LumiKit`, por paso.

## Paso 1 — Menú
1. `Project` > `Assets/LumiKit/Scenes` > doble clic en `01_MainMenu`. Play.
2. **Esperado:** fondo oscuro, un poco más oscuro arriba que abajo, con una retícula tenue de cuadros de 64 px. Abajo a la derecha, "v1.0.0".

## Paso 2 — Ajustes por encima del fondo
1. Clic en "Ajustes". **Esperado:** el panel se ve entero por encima del fondo; alrededor del panel se sigue viendo la retícula.
2. "Cerrar".

## Paso 3 — Demo
1. Clic en "Demo 2D". **Esperado:** el mismo fondo detrás del cristal y la runa.
2. Clic en la runa. **Esperado:** se selecciona y sale el panel, como antes. Clic en el vacío: se deselecciona.
3. Mueve la cámara con WASD y con clic derecho arrastrando. **Esperado:** el cristal y la runa se mueven; el fondo y la retícula se quedan quietos.
4. Rueda del ratón. **Esperado:** el cristal y la runa se acercan o alejan; los cuadros de la retícula no cambian de tamaño.

## Paso 4 — Escalones
1. Mira el degradado de arriba abajo. Si ves franjas o escalones, anótalo: va a la v1.1, no se arregla ahora.

## Paso 5 — Cierre
1. Stop. Escríbeme "listo LK-66" con las líneas rojas o amarillas de cada paso y qué paso no salió como el Esperado.
2. Miro `git status`: ningún `.mat` ni `AMX_LumiKit.mixer` cambiados tras Play y Stop.
3. Si todo está bien, escribe "verificado LK-66".
4. Cierra la ventana `MCP for Unity` (con el servidor apagado congela el editor cada 2 s).
