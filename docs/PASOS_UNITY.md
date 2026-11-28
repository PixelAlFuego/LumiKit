# Pasos en Unity
Sesión 17 · Ensayo de LK-27 (tope 1 h: empezó a las 11:51 con la exportación, acaba a las 12:51). Qué se verifica: `docs/STATE.md` > Pendiente de verificación y `docs/specs/LK-27_PackageExport.md` > Criterios. Aquí, cómo.
Este archivo se reemplaza entero en cada tarea que necesite acciones del usuario en el editor de Unity.

## Antes de empezar
- Paquete ya exportado por Claude: `C:\Users\USUARIO\LumiKit_Project\Exports\LumiKit_v1.0.0.unitypackage` (7,1 MB, 111 rutas, todas bajo `Assets/LumiKit`). No lo muevas: Claude lo borra al final.
- **No guardes ninguna escena de `LumiKit_Project`.** `01_MainMenu` sale con cambios sin guardar (lo de siempre): si Unity pregunta, **Don't Save**.
- No uses `C:\Users\USUARIO\LumiKit_ImportTest` (proyecto viejo del 2026-11-18). El nuevo va en otra carpeta.
- Anota por paso el texto exacto de cada línea roja o amarilla y de cada diálogo.

## Paso 1 — Build de Windows (en `LumiKit_Project`)
1. `File > Build Profiles`. Plataforma activa: **Windows**. En **Scene List**: `01_MainMenu` primero, `02_Demo_2D` segundo, las dos marcadas.
2. **Development Build** sin marcar. **Build**. Carpeta nueva fuera del repositorio: `C:\Users\USUARIO\LumiKit_Builds\Ensayo_2026-11-28` (planeado; créala en el diálogo).
3. Al terminar, escríbeme "build listo": miro `git status` (el build del MVP tocó `Assets/Settings/`). No commitees nada.

## Paso 2 — El `.exe`
1. Abre el `.exe` de esa carpeta. **Primeros 3 s del menú: ¿la retícula del fondo cambia de tamaño o se mueve?** Anota sí o no.
2. Menú: título, botones y versión `v1.0.0`. "Ajustes": los dos sliders, Silenciar y Cerrar.
3. "Demo 2D": cristal (brillo), runa (contorno) y Lumi (disolución). Selecciona cada uno, mueve un parámetro, Reset, Comparar, TAB, H.
4. "Menú" vuelve al menú. "Salir" cierra.

## Paso 3 — Proyecto nuevo e importación
1. Unity Hub > New project > **6000.0.83f1** > plantilla **Universal 2D**. Ubicación: `C:\Users\USUARIO\LumiKit_ImportTest_v1` (planeado).
2. Con el proyecto abierto y la consola limpia: `Assets > Import Package > Custom Package…` > el `.unitypackage` > **Import** con todo marcado.
3. Anota TODO: errores de compilación, avisos y diálogos (texto exacto).

## Paso 4 — Riesgos, uno por uno (en el proyecto nuevo)
1. **Input System.** `Window > Package Manager > In Project`: ¿está "Input System"? `Edit > Project Settings > Player > Other Settings > Active Input Handling`: ¿qué valor tiene? Si la consola pide el paquete o el valor es "Input Manager (Old)", anótalo y corrígelo (instalar o poner "Input System Package (New)"; Unity reinicia).
2. **TMP Essential Resources.** Abre `Assets/LumiKit/Scenes/01_MainMenu`. ¿Sale el diálogo "TMP Importer"? Anótalo y pulsa **Import TMP Essentials**. Si no sale y el texto no se ve: `Window > TextMeshPro > Import TMP Essential Resources`.
3. **Shaders con el Renderer 2D.** Abre `02_Demo_2D` en la vista Scene: ¿algún sprite o texto rosado o negro? Anota cuál.
4. **Escena fuera de la lista.** Sin tocar Build Profiles, abre `01_MainMenu` > Play > "Demo 2D". Anota qué pasa y la línea roja. Stop.
5. Extra (Claude): la selección usa la capa 6 (`Selectable`), que en el proyecto nuevo no tiene nombre. Se comprueba en el paso 5 al hacer clic en los objetos.

## Paso 5 — Play en el proyecto nuevo
1. `File > Build Profiles > Scene List`: añade `01_MainMenu` (primera) y `02_Demo_2D`.
2. `01_MainMenu` > Play. Recorre lo del paso 2 (menú, Ajustes, demo, los tres efectos, "Menú"). "Salir" no cierra el editor: basta con que no dé error.

## Paso 6 — Tabla final
Escríbeme "listo ensayo" con esta tabla:

| Paso | Funciona (sí/no) | Qué salió |
|---|---|---|
| 1 Build | | |
| 2 `.exe` (retícula 3 s, menú, Ajustes, demo, efectos, Salir) | | |
| 3 Importación | | |
| 4.1 Input System | | |
| 4.2 TMP Essentials | | |
| 4.3 Shaders 2D | | |
| 4.4 Escena fuera de la lista | | |
| 5 Play en el proyecto nuevo | | |

Con la tabla, Claude propone un arreglo por fallo (tope 30 min cada uno) y tú apruebas. Al final, Claude borra el paquete de `Exports/`.
