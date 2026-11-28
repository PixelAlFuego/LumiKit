# LK-54 — Botón Comparar e indicador de controles
Estado: ✅ verificado por el usuario (Sesión 17, 2026-11-28; implementado en la Sesión 16, 2026-11-27; empezó a las 18:26, tope 2 h: 20:26; revisor: aprobado con 3 cambios y 2 menores, aplicados; verificador: los cinco criterios por MCP en orden) · Depende de: LK-24, LK-52, LK-65, LK-67 (✅) · Diseño: GDD §1.3 Mecánica 3 (línea 59), §1.6 (línea 137), líneas 588 y 609; spec de LK-60 (fila 9), spec de LK-24

## Objetivo
El texto fijo `ControlsHint` de `02_Demo_2D` pasa a ser el indicador del GDD: se desvanece a los 10 s y `H` lo trae o lo quita. Y un botón "Comparar" en el pie del panel que, mantenido, hace lo mismo que TAB (usuario, 2026-11-27).

## Archivos
| Archivo | Cambio |
|---|---|
| `Runtime/Scripts/UI/ControlsIndicator.cs` | Nuevo. Fundido del indicador y tecla `H` |
| `Runtime/Scripts/UI/ComparisonButton.cs` | Nuevo. Mantener pulsado = comparar |
| `Runtime/Scripts/Demo/ComparisonToggle.cs` | Sólo exponer empezar y terminar al botón (usuario): `BeginComparison()`, `EndComparison()` y su uso en `GetDesiredTarget`; `OnDisable` lo suelta |
| `Assets/Editor/ParameterPanelBuilder.cs` | Sólo Comparar en el pie (usuario): `BuildFooter` lo crea tras Reset; menú `LumiKit/UI/Añadir Comparar al panel (LK-54)` que cambia `PRF_ParameterPanel` en su sitio, como en LK-67 |
| `Assets/Editor/DemoSceneBuilder.cs` | Sólo el indicador (aceptado por el usuario: la escena sale del generador, D-013): texto con " · H: ayuda", `CanvasGroup` y `ControlsIndicator` en `ControlsHint`, su comprobación y sus comentarios |
| `PRF_ParameterPanel.prefab`, `02_Demo_2D.unity` | Los escriben los menús anteriores |

`LumiTheme` no se toca: el fundido usa `TRANSITION_SECONDS` (150 ms, GDD línea 588; aceptado por el usuario). Los 10 s, constante privada de `ControlsIndicator` (GDD línea 137).

## Contrato
**`ComparisonToggle`.** Campo `_heldByButton`. `BeginComparison()` lo pone a true y `EndComparison()` a false. Se compara si TAB **o** el botón están pulsados, y ni `TextInputFocus.IsTyping` ni `ModalPanel.IsAnyOpen`. El resto de LK-24, sin cambio: el seleccionado, el estado previo restaurado, `LateUpdate`, uno por escena. `OnDisable` también pone `_heldByButton` a false.

**`ComparisonButton`** (`LumiKit.UI`, `[DisallowMultipleComponent]`). Va en la raíz del `LumiButton` "Compare", con `IPointerDownHandler`, `IPointerUpHandler` e `IPointerExitHandler`.
- `_toggle` es opcional. Si está vacío, al pulsar busca `FindFirstObjectByType<ComparisonToggle>()` y sólo lo guarda si `isActiveAndEnabled` (revisor). Si no hay ninguno activo, da un `LogWarning` la primera vez y no hace nada.
- Al pulsar con el botón izquierdo, si el `Selectable` es interactuable, llama a `BeginComparison()`.
- Al soltar, al salir el puntero o en `OnDisable` (el panel se oculta), llama a `EndComparison()`, sólo si estaba pulsado.
- Si el puntero vuelve a entrar sin soltar, no reanuda la comparación (aceptado por el usuario).
- Enter o Espacio con el foco en el botón no comparan; sólo suena el clic y se ve pulsado (`LumiButton` hereda de `Button`; revisor). Soltar tras mantenerlo también toca el clic, como Reset.

**Pie.**
- `BuildFooter` crea `Compare` ("Comparar") con `CreateButton`, igual que Reset: Secondary y clic de `UISoundTrigger`.
- Queda segundo hijo con layout, a la derecha de Reset. A 280 px salen dos botones de 120 px.
- El menú hace `LoadPrefabContents`, busca el pie por el padre de `_resetButton`, llama a `BuildCompareButton`, `SaveAsPrefabAsset` en la misma ruta y `UnloadPrefabContents`.
- El menú aborta sin tocar nada en estos casos:
  - en Play o con Prefab Mode;
  - si faltan TMP Essentials, `FONT_LABEL`, los dos sprites del botón o el prefab;
  - si ya hay un `ComparisonButton`;
  - si no hay `_resetButton` o su padre no tiene `HorizontalLayoutGroup` (revisor).
- Sin diálogos (MCP).

**`ControlsIndicator`** (`LumiKit.UI`, `[RequireComponent(typeof(CanvasGroup))]`).
- En `OnEnable`: visible (alfa 1) y cuenta atrás de 10 s en `Time.unscaledDeltaTime`. Al llegar a 0, se oculta.
- `H` (`Keyboard.current.hKey.wasPressedThisFrame`, D-006) alterna visible y oculto, salvo con `IsTyping` o `IsAnyOpen`. Tras la primera `H`, la cuenta atrás se cancela: lo que se ve lo decide `H` (aceptado por el usuario).
- El alfa va hacia el objetivo con `MoveTowards`, lineal, en `TRANSITION_SECONDS`. El mismo fundido para los 10 s y para `H`.
- El `CanvasGroup` va sin raycasts y no interactuable: el generador y `Awake` lo dejan así.

**Indicador.** Mismo objeto, `ControlsHint`, en el mismo sitio (abajo a la izquierda).
- Texto: "Clic: seleccionar · Clic derecho: mover · Rueda: zoom · TAB: comparar · H: ayuda".
- `H` y los demás glifos están en el atlas de Inter Medium (comprobado en el `.asset`).

## Banco de pruebas
El verificador, por MCP, lanza `Añadir Comparar al panel` y luego `Generar 02_Demo_2D (LK-14)`, y comprueba las capturas en Play. El usuario sigue `docs/PASOS_UNITY.md`.

TestBench recibe Comparar por el prefab y ya tiene `ComparisonToggle`; `TestBench.unity` no cambia.

Sin probar: `BuildFooter` dentro del menú de los seis prefabs. Aborta mientras existan.

## Criterios de aceptación
Verificador (MCP):
- [x] Compila sin errores ni avisos.
- [x] Los dos menús corren sin errores. Relanzar el del panel aborta con su `LogError` "ya tiene Comparar", que es el único esperado.
- [x] `PRF_ParameterPanel` tiene el mismo GUID y `Footer` con `Reset` y `Compare`. `Compare` lleva `LumiButton` Secondary, `ComparisonButton` y "Comparar". `TestBench.unity` no cambia en git.
- [x] `02_Demo_2D`: `ControlsHint` con `CanvasGroup` sin raycasts y `ControlsIndicator`, y el texto nuevo.
- [x] En Play, sin entradas de consola. Una captura antes de 10 s (indicador visible) y otra después (oculto), a 1920×1080. Ningún `.mat` cambia.

Usuario:
- [x] El indicador desaparece a los 10 s. `H` lo trae y lo quita con fundido. Con Ajustes abierto o escribiendo en el valor, `H` no hace nada.
- [x] Mantener "Comparar" quita el efecto y soltar lo devuelve. Salir del botón sin soltar también lo devuelve.
- [x] TAB sigue igual. TAB y el botón juntos no se pisan. Reset sigue igual. Consola limpia.

## Fuera de alcance
- Copiar (LK-29) y `‹` para colapsar.
- El texto del GDD con `WASD`: se queda el del usuario más " · H: ayuda".
- Comparar con teclado o mando sobre el botón.
- Indicador en TestBench.
- Tocar `LumiTheme`, `ParameterPanelUI` o `LumiButton`.
