# Pasos en Unity
Sesión 13 · LK-27: exportar el pack e importarlo en un proyecto nuevo. Qué se verifica: `docs/STATE.md` > Pendiente de verificación y la spec `docs/specs/LK-27_PackageExport.md` > Criterios. Aquí, cómo.
Este archivo se reemplaza entero en cada tarea que necesite acciones del usuario en el editor de Unity.

## Antes de empezar
- Proyecto `LumiKit_Project` abierto en Unity 6000.0.83f1 (rama `develop`). Si ya estaba abierto, haz clic en su ventana para que recompile.
- Consola de Unity: `Window > General > Console`. Anota el texto de cualquier línea roja (error) o amarilla (aviso) que mencione `LumiKit`.
- **No guardes ninguna escena.** Si Unity pregunta si guardar: **Don't Save**.
- Consola en la carpeta `LumiKit_Project`: `git status`. Anota lo que salga (el 2026-11-12 ya salía `02_Demo_2D.unity` modificada).

## Paso 1 — Exportar (LumiKit_Project)
1. Espera a que termine de compilar (sin la rueda girando abajo a la derecha). **Esperado:** consola sin errores rojos.
2. Barra de menús: `LumiKit > Exportar paquete (LK-27)`. **Esperado:** una línea `[LumiKit] Exportadas … rutas (… archivos) a '…\LumiKit_Project\Exports\LumiKit_MVP_v0.1.1.unitypackage', … MB.`
   - Un aviso amarillo `… dependencias en 'Assets/TextMesh Pro' no se exportan` es **esperado**: copia su texto completo.
   - Un aviso `'Assets/LumiKit/Scenes/02_Demo_2D.unity' tiene cambios sin guardar` también es esperado (STATE: la escena queda marcada al generarla).
   - Si sale un error rojo con una lista de dependencias: **para aquí** y copia la lista entera.
3. Consola en la carpeta `LumiKit_Project`: `git status`. **Esperado:** lo mismo que anotaste al empezar.
   Si sale cualquier otro archivo, no lo deshagas: cópialo en el reporte.
4. Escríbeme "exportado". Reviso el contenido del paquete mientras sigues con el paso 2.

## Paso 2 — Proyecto nuevo e importación
1. Unity Hub > `New project` > editor **6000.0.83f1** > plantilla **Universal 2D**. Nombre `LumiKit_ImportTest`, en una carpeta **fuera** de `LumiKit_Project`
   (por ejemplo `C:\Users\USUARIO\`). `Create project`.
2. Al abrirse, mira la consola. Si ya hay errores rojos antes de importar nada, cópialos (no son del pack).
3. **Antes de importar:** `Window > TextMeshPro > Import TMP Essential Resources` > `Import`. Si el menú no está ahí, anota dónde lo encontraste.
4. `Assets > Import Package > Custom Package…` > elige `C:\Users\USUARIO\LumiKit_Project\Exports\LumiKit_MVP_v0.1.1.unitypackage`.
   **Esperado:** en la lista sólo aparece `LumiKit` y lo que cuelga de él; nada de `Editor`, `TutorialInfo` ni `_Development`. `Import`.
5. Espera a que compile. **Esperado:** consola sin errores rojos.
   - Sólo si un error habla de `InputSystem`: `Window > Package Manager` > `Unity Registry` > `Input System` > `Install`; si pide reiniciar, `Yes`. Anótalo.
   - Sólo si un aviso habla de Active Input Handling: `Edit > Project Settings > Player > Other Settings > Active Input Handling` > `Input System Package (New)` o `Both`. Anótalo.
   - Cualquier otro cambio que parezca necesario: **no lo hagas**, cópialo en el reporte.

## Paso 3 — Escenas sin rosado (proyecto nuevo)
1. `Project` > `Assets > LumiKit > Scenes`. **Esperado:** sólo `01_MainMenu` y `02_Demo_2D`.
2. Doble clic en `01_MainMenu`. **Esperado:** título, subtítulo, botones "Demo 2D" y "Salir" y número de versión. Texto legible, nada rosa ni magenta.
3. Doble clic en `02_Demo_2D`. **Esperado:** cristal y runa visibles, nada rosa.

## Paso 4 — Play del menú a la demo (proyecto nuevo)
1. `File > Build Profiles` > `Scene List`: arrastra desde `Project` `01_MainMenu` y luego `02_Demo_2D`. Deja la escena de ejemplo de la plantilla como esté. Cierra la ventana.
2. Abre `01_MainMenu` > Play. **Esperado:** suena la música. Clic en "Demo 2D": suena la transición y carga la demo.
3. Clic en el cristal: panel "Brillo 2D". Clic en la runa: panel "Contorno 2D". Runa seleccionada y TAB mantenido: sin contorno; al soltar, vuelve.
4. Botón "Menú" (arriba a la izquierda): vuelve al menú. Play otra vez para parar.
5. **Esperado:** consola sin errores rojos durante todo el paso. Copia cualquier línea roja o amarilla.

## Paso 5 — Cierre
1. Cierra `LumiKit_ImportTest` (**Don't Save** si pregunta). Puedes borrar su carpeta cuando quieras; no está en ningún repositorio.
2. Repórtame por paso: **pasa** o **falla** con el texto copiado, y cuáles de estos usaste: TMP Essentials, lista del build, Input System, Active Input Handling.
