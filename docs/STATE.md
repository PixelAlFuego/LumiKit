# Estado del proyecto
Actualizado: 2026-11-27 · Sesión 16 (en curso)

## Ahora
- **MVP 2D entregado** (2026-10-02): build de Windows, `.unitypackage` (LK-27 🟡: falta la prueba de importación) y vídeo (LK-37 ✅, Sesión 13). Tag `mvp-1.0` en `9bc896e`. Fases 0 a 7 cerradas (tags `cp-01` a `cp-06`; LK-20, sin Lumi, pasa a "—"); LK-02, en la fase 9.
- **Modo sprint cerrado** (Sesión 13, sin decisión nueva): alcance en `docs/archive/MVP_SCOPE_2026-10.md`; lo aparcado y lo de fuera, en el BACKLOG (LK-53 a LK-59). Cómo verificar en Unity: `docs/PASOS_UNITY.md`.
- **Modo entrega** (usuario, Sesión 15): congelación el sábado 2026-11-28 a las 14:00; lo que no esté en ✅ se queda fuera. Si una tarea pasa del doble de su tiempo máximo (BACKLOG > fase 9), Claude para y avisa. Push: todos los `chore(...)` suben a `develop` al final de cada sesión; el código, sólo al cerrar en ✅ (usuario, Sesión 15).
- **Fase activa: 9** (Entrega SENA 2026-11-28; orden y tiempos en el BACKLOG, Sesión 15). **LK-60 ✅** y **LK-18 ✅** (usuario, 2026-11-26; tag `cp-07-ajustes`). **LK-66 ✅** (usuario, 2026-11-26; tag `cp-08-fondo`). **LK-02 ✅** (usuario, 2026-11-27; tag `cp-09-dissolve`). **LK-65 ✅** (usuario, 2026-11-27; tag `cp-10-barra`). **Siguiente tarea:** LK-67. **LK-27 🟡**: ensayo el sábado a las 9:00, antes de LK-25; la exportación final, tras la congelación (BACKLOG > fase 9). Rama de trabajo: `develop`, creada desde `main` tras la fusión de la Sesión 13.

## Últimas 3 sesiones
| Sesión | Fecha | Tarea | Resultado | Commit |
|---|---|---|---|---|
| 14 | 2026-11-19 y 25 | Alcance de CLAUDE.md por fases · hoja de ruta de las fases 9 a 12 (LK-60 a LK-64) · diff de `02_Demo_2D` · LK-60: capturas y spec · push de `develop` · `git restore` de `02_Demo_2D` · regla de push de `chore` | 🟠 LK-60 | d69dac0 · aa42a88 · 9400eca · 5bc06fd · 2012f9a · 3b7fc5b |
| 15 | 2026-11-26 | MCP reconectado · modo entrega: la fase 9 pasa a Entrega SENA 2026-11-28 (LK-65 a LK-67; fases 10 a 12 a la 9 o a v1.1) · LK-60: casillas · `SPR_Lumi` · mixer expuesto · LK-18 · cierre de LK-60 y LK-18 · Version 1.0.0 · LK-66 · LK-02 | ✅ LK-60 · ✅ LK-18 · ✅ LK-66 · 🟡 LK-02 | 5204c6a · 01ab617 · f304e50 · a33fb41 · f0271fd · 60b5321 · 470290a · d42d37b · 6a1ac9b · 8bd1d1b · 5d103a3 · 6c49ef0 |
| 16 | 2026-11-27 | Cierre de LK-02 · fase 9: vuelve LK-53 y ensayo de LK-27 (LK-68, deuda de LK-02) · LK-65 y su cierre | ✅ LK-02 · ✅ LK-65 | a8dbd40 · 572c711 · 83bb495 · este commit |

Sesiones 00 a 12 archivadas en `docs/archive/sesiones_2026-Q3.md`; desde la 13, en `docs/archive/sesiones_2026-Q4.md`. El número de sesión cambia al cerrarla aquí; lo hecho no se renumera (usuario, Sesión 12).

## Pendiente de verificación en Unity
Criterios sin confirmar (usuario):
- [ ] LK-27 (spec > Criterios), **con una exportación nueva al cerrar la fase 9** (usuario, Sesión 14): el menú exporta sin errores y sin cambios en git;
  se importa en un proyecto Universal 2D nuevo sin errores ni rosados; Play del menú a la demo y vuelta. Después, Claude lee el paquete. El v0.1.1 del 2026-11-13 no se lee: Dudas > exportador.
## Entorno confirmado
- Unity 6000.0.83f1 · URP 17.0.4 · Input System 1.19.0 · uGUI 2.0.0 · 2D Sprite 1.0.0.
- Active Input Handling = Input System Package (New) (`activeInputHandler: 1`), confirmado por el usuario. Única API y forma de lectura: D-006.
- Remoto `origin` = https://github.com/PixelAlFuego/LumiKit.git
- **Push:** el código, sólo al cerrar una tarea en ✅, con su tag `cp-NN-nombre` (usuario, Sesión 11). Commits sólo `chore(docs)` o `chore(tooling)`: a `develop` al final de cada sesión (CLAUDE.md > Git, Sesión 14). Fuera de eso, requiere autorización.
- Unity MCP: `com.coplaydev.unity-mcp` 10.2.0, fijado en el manifest a `#v10.2.0` (commit `30d2207`, Sesión 13), servidor 3.4.7, registrado en local como `UnityMCP` (HTTP, 127.0.0.1:8080). Reglas: CLAUDE.md. El registro stdio `unity-mcp`, que no conectaba, borrado (2026-09-30).
- Subagentes (`.claude/agents/`): `revisor` con el modelo de la sesión; `verificador` en Sonnet (usuario, `a2bf348`).
- Ventana MCP for Unity: cerrarla cuando no se use Code (con el servidor apagado congela el editor 0,25 s cada 2 s).
- Shaders del MVP: HLSL que escribe Claude (D-010). Los Shader Graph, aparcados, los construye el usuario con la especificación de Claude.
- D-001 confirmado en la práctica: tras salir de Play Mode, `MAT_Debug.mat` sin cambios en `git status` y el Mesh Renderer sin "(Instance)".

## Dudas abiertas y bloqueos
- **LK-13 + LK-17, sin certeza:** `Application.CanStreamedLevelBeLoaded` (existe en 6000.0, sin ver si está obsoleto) y `characterSpacing` de TMP en centésimas de em.
- **LK-03, limitación conocida** (usuario, 2026-10-02): a intensidad alta el halo muestra capas (cebolla, 4 anillos de muestras). Máximo del `EFF` a 2, medido en una simulación en CPU (capas tenues desde 2, claras desde 2,5), no en Unity; **a 2 siguen** (usuario, cierre de LK-13). Arreglo: LK-53, de vuelta en la fase 9 (usuario, 2026-11-27: escalonado también a intensidad normal; 1,5 h o se descarta).
- **Audio (LK-23).** Por LFS: `Audio/SFX/` con los cinco `SFX_UI_*`, recortados por el usuario (Sesión 12), y `Audio/Music/MUS_Ambient_Loop.mp3`.
  **`SFX_UI_Error` y `SFX_UI_Transition` no entran en LK-23**: el primero espera avisos en pantalla y el segundo el cambio de escena de LK-17. Música en MP3 (usuario, Sesión 09): de WAV (64 MB) a MP3 (4 MB), Streaming, Vorbis al 70 %, sin preload; en WAV no bajaba de 5 MB y recortar
  el bucle lo rompía. `*.mp3` por LFS; nada referenciaba el `.wav`. Hueco en el bucle → el usuario la pasa a OGG. `MUS_` en CONVENTIONS (Sesión 12). Mixer del usuario (D-011): `Assets/LumiKit/Audio/Mixers/AMX_LumiKit.mixer`, grupos UI (−6 dB) y Music. Hover: quitado en LK-18 (`_playHover`, apagado).
- **`LumiButton` pinta `Selected` como reposo** (usuario, Sesión 10; con el cursor encima, como hover): así un usuario de teclado o mando no ve qué botón tiene el foco. Mismo coste en el campo del slider (LK-52), que suelta la selección al terminar de editar. El GDD no define ese estado. Se decide antes de publicar. También en el panel de Ajustes (usuario, LK-18): LK-57.
- **Aviso de rango ancho:** el campo del valor (LK-52) muestra 6 caracteres (`-10.00`); con 7 o más, la máscara corta. Que el validador (LK-49) avise cuando el rango de un `Float` los necesite: fila 21 de LK-60, FUERA. `EFF_Dissolve2D` (LK-02) no los necesita: rangos hasta 2.
- **El pack no tiene dónde poner un script de editor propio.** `Assets/Editor/` no se exporta (CONVENTIONS) y ningún script bajo
  `Assets/LumiKit/` puede hacer `using UnityEditor`. Sale a la luz con LK-50: su `LumiButtonEditor` funcionará aquí pero el comprador
  no verá los campos del componente en el Inspector. Segunda herramienta, `FontFeatureCleaner` (LK-22b): D-009 da los `.ttf` al comprador, pero si regenera sin él sus fuentes vuelven a pesar 20 MB o más. Haría falta un tercer asmdef sólo-editor dentro del pack. Se decide en LK-58 (v1.1).
- **El `.unitypackage` v0.1 del 2026-10-02 trae 10 scripts de fuera del pack** (LK-27): los 7 de `Assets/Editor/` sin su asmdef, 2 de `TutorialInfo/` y `EffectDebugTester.cs`.
  Si se entregó a alguien, lo sustituye v0.1.1. Para LK-26: TMP Essentials, lista del build y capa 6 `Selectable` (spec de LK-27 > Fuera de alcance).
- **El exportador no sobrescribe** (`Assets/Editor/LumiKitExporter.cs:57`; nombre fijo `LumiKit_MVP_v0.1.1`): `Exports/LumiKit_MVP_v0.1.1.unitypackage` existe (2026-11-13) y no se lee (usuario, Sesión 14).
  La exportación nueva de LK-27 abortaría mientras siga ahí. Antes del ensayo (sábado 9:00; usuario, 2026-11-27), el nombre sale de `PlayerSettings.bundleVersion` (`1.0.0`, usuario, `d42d37b`), no de la constante (usuario, Sesión 14; BACKLOG > LK-27).
- **LK-02, decisiones aceptadas** (usuario, 2026-11-27; spec > Fórmula, Ruido y Posición): `DissolveAssetBuilder` aparte, que repite las cuatro utilidades de `EffectAssetBuilder` (deuda: unificarlos, LK-68, v1.1) · Lumi en (0, 0), escala 1 · Ciclo de 4 s · borde como emisión sumada (intensidad 0, sin borde) y grosor 0,05 · ruido ecualizado y con desplazamiento por octava · PNG RGBA y no PNG-8 (GDD línea 1131) · compresión Normal Quality, sin escalones con zoom máximo · `_NoiseTexture`, nombre de la spec vieja.
  `SPR_Lumi.png` tiene píxeles sueltos casi transparentes (alfa ≤ 35) en el borde izquierdo y arriba a la derecha: no generan islas en su collider (verificador). Los colliders del cristal (43 caminos) y de la runa (22) sí tienen islas, todas dentro de su dibujo: estaban antes (LK-14).
- **LK-65, decisiones aceptadas** (usuario, 2026-11-27; spec > Archivos y Contrato; la 3D monta su propia barra: BACKLOG > LK-15): desplazamiento del panel en `DemoSceneBuilder` y no en `ParameterPanelBuilder` (su "Montar HUD" sirve también a TestBench) · `ModalPanel` en `Demo/`, añadido a la instancia de la escena, sin tocar el prefab ni `AudioSettingsPanel` · la cámara corta el paneo en curso al abrir (escribe `_isPanning`; sin eso saltaría al cerrar) · botones de la barra con navegación `None` (revisor) · borde inferior de 1 px en `Border` · "Demo 2D" con el estilo de la cabecera del panel (Display 20) · botones de 36 px · "Ajustes" `Secondary` · alto = `PANEL_HEADER_HEIGHT`, sin literal (D-007) ni tocar `LumiTheme` · sin `PRF_TopBar` (GDD línea 905).
- **Comentarios que LK-02 deja obsoletos**, sin tocar: `EffectAssetBuilder.cs:16` ("LK-03 y LK-02 añaden aquí su menú"), `DemoSceneBuilder.cs:56` ("los dos sprites") y `:120` (sólo nombra cristal y runa).
- **`Assets/_Development/` tras cerrar la Fase 5** (usuario, Sesión 13). No se borra ni se toca ningún asset todavía.
  `EFF_Debug.asset` y `MAT_Debug.mat` **se quedan**: los usa TestBench, y el `_BaseColor` de `EFF_Debug` es el control negativo permanente de LK-49.
  `EffectDebugTester.cs` se retira cuando lo pida el usuario (LK-24 ya confirmada, 2026-11-10): ya no es el único que llama a `SetEffectEnabled` (también `ComparisonToggle`) y al retirarlo se cierra el issue `OnGUI` de la Sesión 02. Exige quitar el componente de `TestBench.unity` en Unity: irá en su propio PASOS_UNITY.
- **`Assets/_Development/TestBench.unity` no se borra:** banco de pruebas permanente, crece con cada tarea (sección "Banco de pruebas" de cada spec). No se exporta.
- `Assets/Settings/DefaultVolumeProfile.asset` cambió solo (migración de Unity al importar) y entró en el commit `2cc98ff` sin revisión. Fuera del alcance de LK-09.
- `EffectController.cs` salió de 316 líneas, más de las ~140 estimadas en el plan.
- `Assets/TutorialInfo/` y `Assets/Readme.asset` son plantilla de Unity, fuera del pack. También `Assets/InputSystem_Actions.inputactions`, asset de acciones del proyecto: D-006 prohíbe usarlo desde el pack.
- **Issue de la Sesión 02:** sigue abierto el `OnGUI` del `EffectDebugTester`, que no pasa por `EventSystem` y no bloquea el ratón. Se cierra al retirar el tester, tras verificar LK-24.
- **`Assets/TextMesh Pro/` (4 MB) entra al repositorio** (usuario, Sesión 05): los prefabs la referencian por GUID. Documentar en LK-26.
- **`LiberationSans SDF - Fallback.asset` se reescribe solo:** es dinámico y guarda los glifos que le piden. Con la prueba visual de las fuentes (Sesión 10) ganó 25 caracteres. No se commitea; lo revierte el usuario. Con LK-22b el HUD ya no se lo pide: no cambió tras Play (usuario, Sesión 10).
- **`EFF_Debug.asset` tiene seis parámetros** y dos son deliberadamente distintos: `_Color` existe en el shader de los sprites y `_BaseColor` **no**. `_BaseColor` se queda como control negativo permanente de LK-49. Los marcadores usan `Sprite-Unlit-Default` (`_MainTex` y `_Color`) y el cubo, un shader URP
  que declara `_BaseColor` **y también `_Color`** en `ObsoleteProperties` (`Unlit.shader` línea 28): por eso reporta cuatro ausentes y no cinco.
- **`MAT_Debug.mat` usa `Universal Render Pipeline/Unlit`** (usuario, Sesión 06; en disco, GUID `650dd952…`): sin iluminación, lo acordado en LK-09 para poder cerrar el criterio de Linear.
- **Los topes no se suben** (usuario, Sesión 05): al llegar al tope se condensa (Sesión 07: `ui-style.md`, D-001 a D-003, por D-009).
- `SPR_Crystal.png` y `SPR_RuneCoin.png` **definitivos** (LK-20, D-012): en `Assets/LumiKit/Sprites/`, 1024×1024, PPU 512, sin sufijo.
  Movidos por el usuario desde `_Development/` (mismo GUID). Siguen de marcadores en TestBench. `SPR_Lumi.png`, importado por el usuario (2026-11-26), con los ajustes de `SPR_Crystal` (`01ab617`). Objeto demo de LK-02.
  Full Rect por LK-01 (`83ad8a4`). El PPU a 256 fue por un collider viejo, no por diseño: vuelve a 512 y D-012 se mantiene (usuario, Sesión 12).
- **Nombres y posiciones de TestBench:** la spec de LK-12 escribió `Marker_Crystal` en (-3,0,0) y `Marker_RuneCoin` en (3,0,0). El estado
  real, confirmado en la Sesión 03, es `SPR_Crystal` en (3,0,0) y `SPR_RuneCoin` en (-3,0,0). LK-10 usa los nombres reales; LK-12 no se toca.
- `ProjectSettings/TagManager.asset` entró en el cierre de LK-10 con la capa `Selectable` (índice 6) que creó el usuario. Unity aprovechó
  para migrarlo a `serializedVersion: 3` y borrar las entradas de capa vacías del final. Migración del editor, no revisada línea a línea.
- **Enmienda pendiente a D-001:** autorizar la lectura de `sharedMaterials` (en plural) para validar todos los materiales de un `Renderer`,
  no sólo el primero. No instancia copias, que es lo que D-001 prohíbe, pero no está en su lista de permitidos. Hoy LK-49 valida el
  primero y cuenta el resto con `GetSharedMaterials`. Se decide cuando un objeto del pack lleve más de un material.
- **Referencias a "LK-22" a secas que el corte deja obsoletas**, sin tocar por estar en specs cerradas o fuera del alcance: `LK-11a` (líneas 18, 59, 78, 79), `LK-11b` (9, 39, 44, 74-76)
  y los widgets Color/Enum/Toggle. La de `ParameterPanelBuilder` la quitó LK-51. Casi todas apuntan a LK-50 o a LK-22b; se corrigen si toca abrir ese archivo.
- **Comentarios que LK-24 deja obsoletos**, sin tocar (fuera de su alcance): `ParameterPanelUI.cs:104`, `ParameterWidgetBase.cs:87` y la spec de LK-11a (45, 80)
  dicen que LK-24 llamará a `RefreshFromController`; no lo hace (Demo no conoce la UI y no hace falta). `EffectController.cs:369-371`: "ningún shader existe todavía".
- **`ENUM_OPTION_HEIGHT` (28) y `BUTTON_HEIGHT_COMPACT` (28) son el mismo número del GDD con dos nombres** en `LumiTheme`. No lo unifico sin que me lo pidas. LK-50 no lo hizo: las opciones de enum no son `LumiButton`.
- **Cerradas:** botón del pie, deuda de LK-22a (LK-51: `SPR_UI_Rect_R6_Outline` y `LumiTheme.Transparent`, vista por el usuario) · tamaño de texto sobre el GDD (Label y Mono a 16 px, GDD 13, a 1920×1080; en `LumiTheme`, D-007 y `ui-style.md`) · shaders del MVP (usuario, Sesión 11: HLSL, D-010 y `shaders.md`; `SH_` en CONVENTIONS, Sesión 12) · diferidos de LK-09 (LK-01, Sesión 12: `SetEffectEnabled` visto por el usuario; centro del trazo `#00E5D4` exacto, medido en `Temp/Captures`) · render del build (Sesión 13: `chore(build)` `9bc896e`, con el tag `mvp-1.0`) · LK-20 a "—" (Sesión 13: falta Lumi, la dibuja el usuario) · LK-13, LK-14 y LK-24, criterios pendientes confirmados (usuario, 2026-11-10: build en el menú y "Salir"; esquina transparente y build a 16:9 y 16:10; tester con su botón y TAB) · materiales de los sprites (LK-01, LK-03 y LK-02 traen su `MAT_*_Default` en `Assets/LumiKit/Materials/2D/`) · spec de LK-02 frente a D-010 (reescrita en la Sesión 15: HLSL, sin `SUB_NoiseSampler`) · aviso amarillo del `UIAudioManager` duplicado en cada cambio de escena (LK-18: sin `LogWarning` en `Singleton.cs`, visto por el usuario) · tirón del editor cada ~2 s (usuario, Sesión 13; ni en el `.exe` ni en el Profiler): la ventana `MCP for Unity` abierta llama cada 2,0 s a `IsLocalHttpServerReachable()`, que espera el connect hasta 250 ms en el hilo principal (`ServerManagementService.cs`, paquete 10.2.0). Con el servidor apagado agota la espera. No afecta al build ni al pack.
- **`02_Demo_2D` queda marcada como modificada tras generarla** (LK-14): se guarda con la raíz de `UI_Root` a escala 0 y el lienzo la dimensiona en la siguiente
  actualización del editor. Inofensivo; si la guardas tú, el `.unity` cambia según el tamaño del Game view. Regenerar también cambia el `.unity` (IDs nuevos).
  **2026-11-12:** guardada en disco fuera de Claude, 4 líneas (color y estilo de un texto, `m_SizeDelta` de un `RectTransform` de 100 a 0, canales del `Canvas`). Sin commitear ni deshacer: decide el usuario.
  **2026-11-25, diff leído:** `ControlsHint` (`m_fontColor32` y `m_TextStyleHashCode`), `MenuButton` (`m_SizeDelta`) y `Canvas` de `UI_Root` (`m_AdditionalShaderChannelsFlag` 0 → 25). Valores que Unity, TMP y el layout recalculan al abrir (usuario, Sesión 14): capturada así y restaurada con `git restore` (2026-11-25, `01_MainMenu` abierta, autorización de una vez ya usada). Que el generador los escriba (fila 17 de LK-60): FUERA (usuario, 2026-11-26).
- **`AudioMixer.FindMatchingGroups`, semántica sin confirmar** (LK-23): no sé si `subPath` compara por prefijo. `UIAudioBuilder` filtra además por nombre exacto del grupo.
- **Bloqueo por acción:** cerrado (2026-09-30). Hook PreToolUse `.claude/hooks/unity-mcp-guard.js`: menús sólo `LumiKit/`, `manage_scene` sin guardar/crear/borrar, `manage_editor` sólo Play, Pausa, Stop y consultas.
  **Límite aceptado para el MVP** (usuario, Sesión 12): si falta Node, el hook da error y deja pasar la llamada.
- Ramas: `main` (entregas y versiones), `sprint/mvp` (Sesión 11, desde el tag `v0.3-pre-mcp`; en `origin` desde la Sesión 12; cerrada) y `develop` (Sesión 13: rama de trabajo, en `origin`). `feature/LK-XX-*` del GDD §4.9, aún no creadas.

## Handoff
**Sesión 16 (2026-11-27):** modo entrega, fase 9. LK-60 y LK-18 ✅ (`cp-07-ajustes`); LK-66 ✅ (`cp-08-fondo`); LK-02 ✅ (`cp-09-dissolve`). LK-65 ✅ (`cp-10-barra`). Siguiente: LK-67 (2 h). Regenerar la barra: `LumiKit/Escenas/Generar 02_Demo_2D (LK-14)`. Regenerar el Dissolve: `LumiKit/Efectos/Generar Dissolve 2D (LK-02)`, luego `02_Demo_2D`. Regenerar el fondo: `LumiKit/UI/Generar texturas del fondo (LK-66)`, luego las dos escenas. Regenerar Ajustes: borrar el prefab, `LumiKit/UI/Generar panel de Ajustes (LK-18)`, luego `01_MainMenu`.
  LK-27 🟡: `Assets/Editor/LumiKitExporter.cs` (menú `LumiKit/Exportar paquete (LK-27)`); la importación, con una exportación nueva al cerrar la fase 9; después Claude lee el paquete con `tar`. **LK-13 + LK-17 ✅ (Sesión 12).** Nuevos: `Systems/SceneLoader.cs`, `Systems/SceneMenu.cs`, `Assets/Editor/MainMenuSceneBuilder.cs` (genera y guarda `01_MainMenu`, D-013). Orden: `LumiKit/Audio/Añadir sonido de transición (LK-17)`, luego las dos escenas.
  Regenerar una fuente: atlas → `Import Font Features` → `FontFeatureCleaner` (spec de LK-22b). Regenerar el panel: STATE > Pendiente de verificación.
No tocar: `Core/` y `Utils/` (LK-09, LK-49, LK-52, LK-18), `Demo/` (LK-10, LK-12), `SH_Outline2D.shader` y `SH_Glow2D.shader`, los cuatro widgets, `EffectDebugTester.cs` hasta que el usuario pida retirarlo,
`ProjectSettings/` (la lista del build la pone el usuario), `Packages/manifest.json`, nada de 3D ni de VFX en esta entrega. Las escenas generadas, sólo por sus generadores.
