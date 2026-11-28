# LK-27 — Exportación y validación del `.unitypackage`
Estado: ✅ verificado por el usuario (Sesión 17, 2026-11-28; implementado en la Sesión 13, 2026-11-12; arreglo del ensayo, `f59506d`). Revisor: APROBADO CON CAMBIOS, 2 bloqueantes; aplicados los 8, carpetas vacías fuera y nombre `v0.1.1` (usuario) · Depende de: LK-13 y LK-14 (las dos escenas que se entregan) · Diseño: GDD §4.10 (líneas 1256-1267), §4.2 (línea 965, `Editor/LumiKitExporter.cs`), CONVENTIONS > Qué se exporta

## Objetivo
Exportar sólo `Assets/LumiKit/` con un menú repetible y probar que el paquete se importa en un proyecto URP vacío sin errores ni materiales rosados.
El paquete del 2026-10-02 (`LumiKit_MVP_v0.1`) trae 10 scripts de fuera del pack: los 7 de `Assets/Editor/` (sin su asmdef), 2 de `Assets/TutorialInfo/`
y `_Development/Tests/EffectDebugTester.cs`. Su contenido de `Assets/LumiKit/` no cambió desde entonces (único commit posterior en `Assets/`: `9bc896e`, sólo `Assets/Settings/`).

## Archivos
- `Assets/Editor/LumiKitExporter.cs` (planeado) · `LumiKit.Editor`. Nuevo. Único archivo de código de la tarea hasta el ensayo. Tras el ensayo (usuario, 2026-11-28): `Systems/SceneLoader.cs` (en el editor, una escena fuera de la lista se busca y se carga con aviso amarillo; en el build, igual que antes) y `Documentation/LEEME.md` (requisitos, demo y licencias de las fuentes, ES/EN; sin audio).
- `docs/PASOS_UNITY.md`: exportar e importar. `CONVENTIONS.md` > Qué se exporta: apunta al menú y a las escenas que quedan fuera.
- Sin tocar: el resto de `Assets/LumiKit/`, los demás generadores, `LumiKit.Editor.asmdef`, `ProjectSettings/`, `.gitignore` (ya ignora `*.unitypackage`).

## Contrato
Clase estática `LumiKitExporter`. Menú `LumiKit/Exportar paquete (LK-27)`, prioridad 500. Sin diálogos (lo lanza también el verificador por MCP).
Constantes: raíz `Assets/LumiKit`, prefijo `LumiKit_v` (GDD línea 1263; usuario, 2026-11-28; antes `LumiKit_MVP_v`) más Player Settings > Version (`bundleVersion`; 2026-11-27, antes `LumiKit_MVP_v0.1.1` fijo, usuario) y escenas excluidas por ruta completa: `Assets/LumiKit/Scenes/00_Splash.unity`,
`03_Demo_3D.unity` y `04_Demo_VFX.unity` (vacías; entran cuando tengan contenido). "Bajo X" = `p == X || p.StartsWith(X + "/")`, nunca un prefijo suelto.

1. En Play o entrando en Play, compilando (`isCompiling`) o refrescando assets (`isUpdating`): aborta.
2. Lista: de `AssetDatabase.GetAllAssetPaths()`, los archivos bajo la raíz (`!IsValidFolder`) menos las excluidas, más la raíz y cada carpeta
   que contenga alguno. Las carpetas vacías (sólo `.gitkeep`: `Shaders/3D`, `VFX`, `Models`…) no se exportan (usuario). Ordenada.
3. Dependencias: `AssetDatabase.GetDependencies(archivos de la lista, true)`. Cada ruta, por su prefijo:
   - En la lista: bien. · Excluida, o bajo `Assets/` y fuera de la raíz salvo `Assets/TextMesh Pro/`: **error**. Las lista todas y aborta.
   - Bajo `Assets/TextMesh Pro/`: **aviso**, no se exporta. El comprador importa TMP Essentials (STATE: los prefabs la referencian por GUID).
   - Fuera de `Assets/` (`Packages/`, recursos internos): se ignora; llega con los paquetes del comprador.
4. Escena abierta, o prefab abierto en Prefab Mode, bajo la raíz y con cambios sin guardar: aviso. Se exporta lo que hay en disco. No llama a `AssetDatabase.SaveAssets`
   (guardaría assets que Unity reescribe solo, como `LiberationSans SDF - Fallback`).
5. Destino: `<proyecto>/Exports/LumiKit_v<Version>.unitypackage`, fuera de `Assets/`. Version vacía o con caracteres no válidos en un nombre de archivo: aborta. Si existe, aborta sin tocarlo. Crea la carpeta si falta.
6. `AssetDatabase.ExportPackage(lista, destino, ExportPackageOptions.Default)`: sin `Recurse` (la lista ya va completa) y **sin `IncludeDependencies`**,
   que en v0.1 metió todos los `.cs` del proyecto. Se aparta del paso 5 del GDD §4.10; la comprobación 3 sustituye a `Select Dependencies` (paso 1).
7. Log final: número de rutas, ruta del archivo y peso en MB. Si el archivo no aparece tras exportar: error.

Sin confirmar: que `ExportPackage` sin `Interactive` termine antes de volver (se comprueba con el paso 7), que no guarde assets modificados
(se comprueba con `git status` tras exportar) y qué devuelve `GetDependencies` para recursos internos de Unity (por eso se filtra por `Assets/`).

## Banco de pruebas
- Exportar: `LumiKit_Project`, rama `develop`, sin Play. No hace falta escena concreta.
- Importar: proyecto nuevo fuera de `LumiKit_Project`, Unity 6000.0.83f1, plantilla **Universal 2D** (la del comprador de un pack 2D; el proyecto
  de desarrollo cubre el renderer Universal). Se borra al terminar si el usuario quiere; no entra en ningún repositorio.
  **Pasos permitidos en él, lista cerrada** (cada uno es un dato para LK-26, no un fallo): a) `Window > TextMeshPro > Import TMP Essential Resources`
  **antes** de abrir escenas: hará falta seguro, `Inter-Regular SDF.asset` usa `Assets/TextMesh Pro/Shaders/TMP_SDF.shader`; b) `01_MainMenu` y
  `02_Demo_2D` en la lista del build; c) sólo si la consola lo pide: instalar Input System o poner Active Input Handling en New o Both (D-006).
  Cualquier otro cambio necesario = criterio fallido.
- Contenido del paquete: Claude lista sus rutas (`tar`, sólo lectura) tras exportar.

## Criterios de aceptación
**Claude (lectura del paquete).** Todas las rutas empiezan por `Assets/LumiKit`. No están `00_Splash`, `03_Demo_3D` ni `04_Demo_VFX` ni carpetas vacías.
Están los 24 `.cs` de `Assets/LumiKit/` y el asmdef del runtime, y `01_MainMenu` y `02_Demo_2D`. Pesa menos de 150 MB (GDD línea 345).
Los 4 `.ttf` de `Fonts/Source/` y las 3 `OFL_*.txt` (D-009; entran por recorrer la carpeta, nada los referencia). Ningún `.png`, `.wav`, `.mp3`
ni `.ttf` es un puntero de LFS (≈130 B, empieza por `version https://git-lfs`).

**Usuario (ojo).**
- [x] `LumiKit_Project` compila sin errores ni warnings nuevos y aparece `LumiKit > Exportar paquete (LK-27)`.
- [x] El menú termina sin errores rojos. Los avisos de `Assets/TextMesh Pro/`, si salen, se copian en el reporte. Tras exportar, `git status` sin cambios.
- [x] Proyecto nuevo: el `.unitypackage` se importa y compila sin errores rojos.
- [x] `01_MainMenu` y `02_Demo_2D` se abren sin materiales rosados en sprites ni en texto (tras TMP Essentials, si Unity lo pide).
- [x] Play desde `01_MainMenu` (con las dos escenas en la lista del build): "Demo 2D" carga la demo; cristal y runa se seleccionan, el panel abre,
      TAB quita el efecto; "Menú" vuelve; consola sin excepciones.
- [x] Proyecto nuevo, sin `01_MainMenu` ni `02_Demo_2D` en la lista del build: Play en `01_MainMenu` > "Demo 2D" carga la demo con un aviso amarillo y sin rojos (usuario, 2026-11-28).

## Fuera de alcance
- El resto de `Documentation/` (README completo, changelog; paso 3 del GDD; el `LEEME.md` corto entra tras el ensayo) y avisar al comprador de TMP Essentials, la lista del build y la capa 6
  `Selectable` (está en `ProjectSettings/TagManager.asset`, no viaja; la selección va por máscara `m_Bits: 64` y choca si el comprador usa la capa 6): LK-26.
- Scripts de editor para el comprador (`LumiButtonEditor`, `FontFeatureCleaner`): LK-58.
- Publicar en itch.io (paso 8), tag de versión y flujo desde `00_Splash` (paso 2: la escena está vacía).
- Probar la plantilla Universal 3D en un proyecto aparte.

## Resultado (2026-11-28)
- Ensayo: paquete de las 11:51, importado en un proyecto Universal 2D nuevo; todo sí salvo la escena fuera de la lista (rojo de `SceneLoader.cs:43`) → `f59506d`. Active Input Handling estaba en Both; sale TMP Importer (sólo Essentials).
- Final: exportado por MCP a las 15:13 (113 rutas bajo `Assets/LumiKit`, 7,1 MB, 0 punteros LFS); importado con aviso amarillo y sin rojos; build final y `LumiKit.exe` (usuario).
- Cada build deja `InputSystem_Actions` en `preloadedAssets`: `git restore` (usuario); arreglo en v1.1 (STATE > Dudas).
