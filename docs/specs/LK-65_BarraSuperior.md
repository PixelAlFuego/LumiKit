# LK-65 — Barra superior de la demo
Estado: 🟡 implementado sin verificar (Sesión 16, 2026-11-27; revisor: aprobado con 5 cambios, aplicados; verificador: todo lo de MCP en orden) · Depende de: LK-13, LK-14, LK-18, LK-10, LK-12, LK-24 (✅) · Diseño: GDD §1.6 (línea 135), líneas 566 y 609; spec de LK-60 (filas 1, 2, 5 y 18)

## Objetivo
Barra fija arriba de `02_Demo_2D` (no en el menú): ancho completo, 48 px, con "Menú", el nombre de la zona y "Ajustes". Ajustes abre `PRF_SettingsPanel`, el mismo del menú.
Con Ajustes abierto, ni cámara (WASD, paneo, rueda), ni selección, ni TAB. Sin pestañas 2D/3D/VFX (fila 1 de LK-60). Tiempo máximo: 2 h (BACKLOG > fase 9).

## Archivos
| Archivo | Cambio |
|---|---|
| `Runtime/Scripts/Demo/ModalPanel.cs` | Nuevo. Marca un panel modal: `IsAnyOpen` es true mientras haya alguno activo (cuenta en `OnEnable` / `OnDisable`, a cero al cargar el runtime). No conoce nada |
| `Demo/DemoCameraController.cs` | Sólo: con `ModalPanel.IsAnyOpen`, `Update` corta el paneo en curso y sale. Nada más cambia (usuario) |
| `Demo/ObjectSelector.cs` | Sólo: el clic no toca la selección con `ModalPanel.IsAnyOpen`, igual que sobre la UI |
| `Demo/ComparisonToggle.cs` | Sólo: `GetDesiredTarget` devuelve null con `ModalPanel.IsAnyOpen` (como al escribir) |
| `Assets/Editor/DemoSceneBuilder.cs` | Monta la barra, `PRF_SettingsPanel` y baja el panel de parámetros 48 px. `BuildMenuButton`: sólo `Secondary` y sin `ContentSizeFitter`; `BuildTopBar` lo pasa a la barra (revisor: sin borrar código) |
| `Scenes/02_Demo_2D.unity` | Regenerada por su generador |

`ParameterPanelBuilder` (✅) no se toca: el desplazamiento se aplica al montaje de la demo, no al menú genérico "Montar HUD" que usa también TestBench (decidido por Code).
`ModalPanel` en `Demo/` y no en `UI/` ni en `Systems/`: lo leen la cámara, el selector y TAB, y Demo no puede depender de capas superiores. No se toca `AudioSettingsPanel` (✅): el generador añade `ModalPanel` a la instancia de la escena.

## Contrato
- `TopBar` (capa UI), hijo de `UI_Root`: anclada arriba, ancho completo, alto `TOP_BAR_HEIGHT` = `LumiTheme.PANEL_HEADER_HEIGHT` (48, GDD líneas 135 y 609): derivada y no literal (D-007), sin tocar `LumiTheme`. Fondo `Image` en `LumiTheme.Surface` y borde inferior de 1 px (`PANEL_BORDER`) en `LumiTheme.Border`, como el borde del panel. Los dos con `raycastTarget` apagado: la barra no bloquea un clic fuera de sus botones.
- `HorizontalLayoutGroup` en la barra, relleno lateral `PANEL_PADDING` y separación `PANEL_PADDING`, centrado en vertical: `MenuButton` (SceneMenu, `Secondary`, `LoadScene` → `01_MainMenu`) · `ZoneName` "Demo 2D" (Space Grotesk `TEXT_H2`, `TextPrimary`, como la cabecera del panel) · hueco flexible · `SettingsButton` (SceneMenu, `Secondary`, `OpenPanel`). Botones de 36 px (los de `BuildSceneMenu`), con navegación `None` en su plantilla (revisor): el clic no los selecciona, el foco no vuelve a la barra al cerrar Ajustes y WASD no lo lleva sin verse a un slider del panel.
- `PRF_SettingsPanel` instanciado inactivo, último hijo de `UI_Root` (encima de la barra y del panel), con `ModalPanel` añadido y enlazado como `_target` de la entrada "Ajustes". Su bloqueador a pantalla completa ya tapa la barra y el panel.
- Panel de parámetros: raíz con `offsetMax.y` = −48, sólo en la demo. Cámara, objetos y `ControlsHint` no cambian.
- El generador aborta sin tocar nada si falta `PRF_SettingsPanel` o la fuente Display; no guarda si falta la barra, el enlace, el `ModalPanel` o el desplazamiento.

## Banco de pruebas
`02_Demo_2D` regenerada, no TestBench. Verificador por MCP: compilar, generar, inspeccionar la jerarquía, Play y captura a 1920×1080. Usuario: `docs/PASOS_UNITY.md`.

## Criterios de aceptación
Verificador (MCP):
- [ ] Compila sin errores ni avisos; el menú regenera la escena sin errores; Play sin entradas de consola.
- [ ] Jerarquía: `TopBar` de 48 px con fondo y borde sin `raycastTarget`, los dos botones `Secondary` y "Demo 2D"; `PRF_SettingsPanel` inactivo, último hijo, con `ModalPanel` y enlazado; raíz del panel con `offsetMax.y` −48.
- [ ] Captura a 1920×1080: barra visible a lo ancho; los tres objetos a la vista y fuera de la barra. Ningún `.mat` cambia tras Play y Stop.
Usuario:
- [ ] "Menú" vuelve al menú. "Ajustes" abre el panel.
- [ ] Con el panel abierto: WASD, rueda y clic derecho no mueven la cámara; el clic no selecciona; TAB no hace nada. Al cerrarlo, todo vuelve.
- [ ] El panel de parámetros empieza bajo la barra, no debajo de ella.
- [ ] Un objeto llevado bajo la barra (paneo) se selecciona con un clic en la barra fuera de los botones.
- [ ] Ajustes de la demo y del menú son los mismos: cambiar el volumen en uno se ve en el otro. Consola limpia.

## Fuera de alcance
Pestañas 2D/3D/VFX, iconos del GDD (líneas 491-493), `PRF_TopBar` como prefab (GDD línea 905: la barra sólo existe en la demo), cerrar Ajustes con ESC (spec de LK-18), foco visible (LK-57), recomponer la cámara (LK-55), barra en el menú principal.
