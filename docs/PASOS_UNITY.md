# Pasos en Unity
Sesión 17 · Entrega final: prueba de LK-27 (paquete final) y LK-69 (autoría). Qué se verifica: `docs/STATE.md` > Pendiente de verificación, `docs/specs/LK-27_PackageExport.md` y `docs/specs/LK-69_Autoria.md` > Criterios. Aquí, cómo.
Este archivo se reemplaza entero en cada tarea que necesite acciones del usuario en el editor de Unity.

## Antes de empezar
- Paquete final, exportado por Claude a las 15:13: `C:\Users\USUARIO\LumiKit_Project\Exports\LumiKit_v1.0.0.unitypackage` (7,1 MB, 113 rutas, todas bajo `Assets/LumiKit`). El del ensayo, borrado.
- **No guardes ninguna escena de `LumiKit_Project`.** Si Unity pregunta, **Don't Save**.
- Anota por paso el texto exacto de cada línea roja o amarilla.

## Paso 1 — Importación rápida (en el proyecto de prueba del ensayo)
1. `File > Build Profiles > Scene List`: quita `01_MainMenu` y `02_Demo_2D` (la lista queda sin ellas).
2. `Assets > Import Package > Custom Package…` > el paquete final > **Import** con todo marcado. Anota errores y avisos.
3. Comprueba que existe `Assets/LumiKit/Documentation/LEEME.md`.
4. Abre `01_MainMenu` > Play. Abajo a la derecha: **"© 2026 Steven Muñoz · Pixel Coded Dragons · v1.0.0"**, sin cuadros en ©, ñ ni ·.
5. "Demo 2D": carga la demo, con **un aviso amarillo** `[LumiKit] La escena '02_Demo_2D' no está en Build Profiles > Scene List: se carga desde '…' sólo en el editor…` y **sin rojos**. "Menú" vuelve, con el mismo aviso para `01_MainMenu`. Stop.

## Paso 2 — Build final de Windows (en `LumiKit_Project`)
1. `File > Build Profiles`: Windows; **Scene List** con `01_MainMenu` primero y `02_Demo_2D` segundo, las dos marcadas. **Development Build** sin marcar.
2. **Build** en una carpeta nueva y vacía fuera del repositorio, por ejemplo `C:\Users\USUARIO\Documents\LumiKit_v1.0.0` (planeado; créala en el diálogo). Con Product Name = LumiKit, el ejecutable sale como `LumiKit.exe` junto a `LumiKit_Data`.
3. **Ojo:** este build es la primera vez que se compila la parte de `SceneLoader.cs` del build (sin editor). Si falla, copia la línea roja.
4. Al terminar, escríbeme "build final listo": miro `git status` (`preloadedAssets` y `Assets/Resources/`, como en el ensayo). No commitees nada.

## Paso 3 — Prueba completa del `.exe`
1. Abre `LumiKit.exe` de esa carpeta. Menú: título, botones, la línea de autoría y versión. Primeros 3 s: ¿la retícula cambia?
2. "Ajustes": los dos sliders, Silenciar y Cerrar. Los valores vuelven a los de fábrica: el nombre nuevo (Company y Product Name) guarda los ajustes en otro sitio.
3. "Demo 2D": cristal (brillo), runa (contorno) y Lumi (disolución). Selecciona cada uno, mueve un parámetro, Reset, Comparar, TAB, H.
4. "Menú" vuelve al menú. "Salir" cierra.

## Paso 4 — Comprimir
Comprime la carpeta entera del build (con `LumiKit_Data`, `UnityPlayer.dll` y lo demás) en un `.zip`.

## Paso 5 — Tabla y cierre
Escríbeme esta tabla. Si todo sale bien, añade "verificado LK-27" y "verificado LK-69": Claude cierra los docs, pone sus tags `cp-NN` y sigue con `git switch main`, `git merge --ff-only develop`, tag `v1.0.0` y push de `main`, `develop` y tags.

| Paso | Funciona (sí/no) | Qué salió |
|---|---|---|
| 1 Importación (aviso amarillo, sin rojos; autoría) | | |
| 2 Build final | | |
| 3 `.exe` (autoría, Ajustes, demo, efectos, Salir) | | |
| 4 Zip | | |
