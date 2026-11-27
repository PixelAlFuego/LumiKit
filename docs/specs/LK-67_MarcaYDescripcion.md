# LK-67 — Marca de selección y descripción del efecto
Estado: ✅ verificado por el usuario (Sesión 16, 2026-11-27; revisor: aprobado con 8 cambios, aplicados) · Depende de: LK-09, LK-10, LK-11a, LK-12, LK-14, LK-65 (✅) · Diseño: GDD §1.6 (línea 136), líneas 409, 421 y 427; spec de LK-60 (filas 6 y 19)

## Objetivo
Marca propia del objeto seleccionado: cuatro esquinas en L en `LumiCyan`, no un contorno (chocaría con el Outline de la runa). Y descripción breve del efecto bajo el título del panel. Tiempo máximo: 2 h (BACKLOG > fase 9).

## Archivos
| Archivo | Cambio |
|---|---|
| `Runtime/Scripts/UI/SelectionMarker.cs` | Nuevo. Escucha `ObjectSelector.OnSelectionChanged` y recoloca el marco en `LateUpdate`. `ObjectSelector` no se toca |
| `Runtime/Scripts/UI/LumiTheme.cs` | Sólo una sección nueva (usuario): `SELECTION_MARKER_THICKNESS` (2), `SELECTION_MARKER_ARM` (16), `SELECTION_MARKER_MARGIN` (8) |
| `Runtime/Scripts/UI/ParameterPanelUI.cs` | Sólo el texto (usuario): campo opcional `_descriptionLabel`; `Build` pone `DescriptionEs` y lo apaga si está vacía |
| `Assets/Editor/ParameterPanelBuilder.cs` | Sólo el texto (usuario): familia `Body` (`FONT_BODY`, exigida ya), `BuildDescription` (la llama `BuildPanel`) y menú `LumiKit/UI/Añadir descripción al panel (LK-67)` |
| `Assets/Editor/EffectDescriptionWriter.cs` | Nuevo. Menú `LumiKit/Efectos/Escribir descripciones (LK-67)` |
| `Assets/Editor/DemoSceneBuilder.cs` | Sólo montar la marca y comprobarla (usuario) |
| `PRF_ParameterPanel.prefab`, `EFF_Outline2D`, `EFF_Glow2D`, `EFF_Dissolve2D`, `02_Demo_2D.unity` | Los escriben los menús anteriores |

`Core/` no se toca: `EffectDefinition` ya tiene `_descriptionEs` / `_descriptionEn` (LK-09) y los generadores de efectos ya los rellenan.
Relanzar `Generar Outline / Glow / Dissolve` devuelve la descripción vieja: después, relanzar `Escribir descripciones`. Unificarlo: LK-68 (decidido por Code, aceptado por el usuario).
El panel se cambia **en su sitio** (mismo GUID y mismos objetos), no borrando los seis prefabs: TestBench y la demo siguen enlazados (decidido por Code, aceptado por el usuario; precedente: LK-17 en `PRF_UIAudioManager`).

## Contrato
**Marca.** Objeto `SelectionMarker` (capa UI), **primer hijo** de `UI_Root`: el panel, la barra y Ajustes se pintan encima. A pantalla completa, sin gráfico propio. Hijo `Frame` (anclas y pivote al centro) con cuatro esquinas; cada esquina, dos `Image` (brazo × grosor y grosor × brazo) ancladas y con el pivote en su esquina del marco: forman la L.
- `Image` sin sprite (el blanco de uGUI: ningún arte nuevo), color `LumiCyan`, `raycastTarget` apagado en las ocho.
- `SelectionMarker`: `_selector`, `_camera` (vacía: `Camera.main`), `_frame`. Al activarse lee `Selected`; luego, sólo el evento. Sin selección, objeto destruido o sin `Collider2D`: `Frame` apagado.
- `LateUpdate` (tras el paneo y el zoom de `DemoCameraController.Update`): `Collider2D.bounds` del seleccionado (el `PolygonCollider2D`, no el `SpriteRenderer`) → `WorldToScreenPoint` de sus dos esquinas → `RectTransformUtility.ScreenPointToLocalPointInRectangle` en el padre de `Frame` (cámara `null` con el lienzo en Overlay; si no, la del lienzo) → `Frame` centrado y del tamaño de la caja más `SELECTION_MARKER_MARGIN` por lado. Grosor y brazo en unidades del lienzo: no cambian con el zoom.

**Descripción.** En `Surface`, `Body` ocupa el sitio de `Content` (arriba, bajo la cabecera de 48) con `VerticalLayoutGroup` (controla ancho y alto, sin forzar alto) y `ContentSizeFitter` vertical. Hijos: `Description` y `Content`, que se mueve dentro sin otro cambio (conserva layout, relleno y fitter).
- `Description`: Inter Regular (`FONT_BODY`), `TEXT_BODY` (14), `TextSecondary`, arriba a la izquierda, ajuste de línea, margen lateral `PANEL_PADDING`, sin `raycastTarget`. Interlineado el de la fuente: el 1,5 del GDD no (la unidad de `lineSpacing` de TMP, sin confirmar).
- Texto en español (`DescriptionEs`), como el título; el inglés llega con LK-19. Vacía: `Description` apagado, no ocupa sitio.
- Menú del panel: `LoadPrefabContents` → aborta sin tocar nada si falta la fuente, si `_descriptionLabel` ya está enlazado o si `Content` no es hijo de `Surface` → `BuildDescription` → `SaveAsPrefabAsset` en la misma ruta → `UnloadPrefabContents`. Sin diálogos (MCP).
- Menú de descripciones: escribe ES / EN en los tres `EFF_` (rutas fijas) por `SerializedObject`; aborta sin tocar nada si falta alguno; repetible. Textos (usuario, 2026-11-27):

| `EFF_` | ES | EN |
|---|---|---|
| Outline2D | Dibuja un borde alrededor del sprite. Ideal para resaltar objetos interactivos o seleccionados. | Draws an outline around the sprite. Ideal for highlighting interactive or selected objects. |
| Glow2D | Añade un halo de luz por dentro y por fuera del sprite, con pulso opcional. Para cristales, magia y objetos de valor. | Adds a glowing halo inside and outside the sprite, with an optional pulse. For crystals, magic and valuables. |
| Dissolve2D | Hace desaparecer el sprite con un patrón de ruido y un borde luminoso. Para muertes, teletransportes y apariciones. | Makes the sprite vanish with a noise pattern and a glowing edge. For deaths, teleports and spawns. |

Los 200 glifos del atlas estático de Inter Regular cubren los seis textos (ñ, ó incluidas; comprobado sobre el `.asset`).

## Banco de pruebas
Orden: `Escribir descripciones` → `Añadir descripción al panel` → `Generar 02_Demo_2D` (verificador, MCP). Usuario: `docs/PASOS_UNITY.md`. TestBench recibe la descripción por el prefab, no la marca.
Sin probar: `BuildPanel` con `BuildDescription` (menú de los seis prefabs), que aborta mientras existan; se probará la próxima vez que se regeneren.

## Criterios de aceptación
Verificador (MCP):
- [x] Compila sin errores ni avisos; los tres menús, sin errores. Relanzar el del panel aborta sin tocarlo, con su `LogError` "ya tiene descripción" (el único esperado); relanzar el de descripciones no cambia los `EFF_`.
- [x] Los tres `EFF_` con los textos exactos de la tabla. `PRF_ParameterPanel` con el mismo GUID, `Body` > `Description` y `Content`, `_descriptionLabel` enlazado, Inter Regular. `TestBench.unity` no cambia en git.
- [x] `02_Demo_2D`: `SelectionMarker` primer hijo de `UI_Root`, con `_selector`, `_camera` y `_frame`; ocho `Image` `LumiCyan` sin `raycastTarget`; `Frame` apagado.
- [x] Play sin entradas de consola; captura a 1920×1080; ningún `.mat` cambia tras Play y Stop.
Usuario:
- [x] Las esquinas, ceñidas al dibujo de los tres objetos; siguen al objeto al panear y al hacer zoom, con el mismo grosor.
- [x] Desaparecen al deseleccionar; no impiden seleccionar otro objeto.
- [x] Cada efecto muestra su descripción completa, sin cortes, con tildes y eñes; el resto del panel, igual. Consola limpia.

## Fuera de alcance
Descripción en inglés en pantalla (LK-19), interlineado 1,5, animación de la marca, marca en TestBench, etiqueta flotante (LK-31), objetos rotados (la caja es la alineada a los ejes), tocar `EffectAssetBuilder` o `DissolveAssetBuilder` (LK-68).
