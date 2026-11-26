# LK-60 — Interfaz final
Estado: 🟠 en curso (Sesión 14, 2026-11-25); sale de 🟠 cuando el usuario marque las casillas · Depende de: LK-13, LK-14, LK-17, LK-24 (✅) · Diseño: GDD §1.6 (líneas 129-142), §1.11 (240-251), §3.2 y §3.3 (655-702, estimaciones)

## Objetivo
Comparar la interfaz actual (menú y demo 2D) con el GDD y decidir qué entra en la fase 9. Sin código: el usuario marca una casilla por fila y Claude pasa lo que entra al BACKLOG.

## Archivos
- `docs/specs/LK-60_InterfazFinal.md`: esta spec. Sin código ni escenas.
- Leídos sin tocar: `Assets/Editor/MainMenuSceneBuilder.cs`, `Assets/Editor/DemoSceneBuilder.cs` y el encabezado de `Assets/Editor/ParameterPanelBuilder.cs`.

## Contrato — auditoría
Coste: días del GDD si la fila tiene LK; si no, S (≤ 1 día), M (2-3), L (> 3). Captura: C1 menú, C2 demo sin selección, C3 demo con la runa (Banco de pruebas).

### HUD (GDD §1.6)
| # | GDD (línea) | Hoy | LK · coste | Decisión |
|---|---|---|---|---|
| 1 | Barra superior fija, ancho completo, 48 px (135) | No existe. Sólo el botón "Menú" (`Tertiary`) arriba a la izquierda (C2) | — · M | [ ] ENTRA · [ ] FUERA |
| 2 | Barra: nombre de la zona actual (135) | No existe | — · S | [ ] ENTRA · [ ] FUERA |
| 3 | Barra: pestañas 2D / 3D / VFX (135) | No existen. 3D: requisito fijo abajo | — · M | [ ] ENTRA · [ ] FUERA |
| 4 | Pestaña VFX (135) | VFX fuera de la entrega SENA. ENTRA = visible y desactivada; FUERA = no se muestra | — · S | [ ] ENTRA · [ ] FUERA |
| 5 | Barra: botón de configuración (135) | No existe. Abre Ajustes (LK-18) | LK-18 · S | [ ] ENTRA · [ ] FUERA |
| 6 | Panel: descripción breve del efecto (136) | No existe. Hay nombre, controles y Reset, 280 px a la derecha (C3) | — · S | [ ] ENTRA · [ ] FUERA |
| 7 | Panel: botón Copiar (136) | No existe | LK-29 · 2 días | [ ] ENTRA · [ ] FUERA |
| 8 | Panel: colapsable con `‹` (136) | No existe | — · S | [ ] ENTRA · [ ] FUERA |
| 9 | Indicador: se desvanece a los 10 s y vuelve con `H` (137) | Texto fijo `ControlsHint` (C2), sin fundido ni `H`. LK-54 ya lo reemplaza | LK-54 · S | [ ] ENTRA · [ ] FUERA |
| 10 | Contador de exploración, arriba a la derecha (138) | No existe | LK-30 · 1 día | [ ] ENTRA · [ ] FUERA |
| 11 | Etiqueta flotante en hover (139) | No existe | LK-31 · 1 día | [ ] ENTRA · [ ] FUERA |
| 12 | Toast de confirmación (140) | No existe. Sin Copiar (7), sólo lo usaría Reset | LK-34 · 1 día | [ ] ENTRA · [ ] FUERA |

### Estados (GDD §1.11)
| # | GDD (línea) | Hoy | LK · coste | Decisión |
|---|---|---|---|---|
| 13 | `SPLASH`: logotipo, 2 s, al menú (242) | `00_Splash.unity` existe vacía (plantilla, 8 KB) y no está en el flujo | — · M | [ ] ENTRA · [ ] FUERA |
| 14 | `MAIN_MENU` → `CREDITS` (243, 250) | Menú con "Demo 2D" y "Salir" (C1). Sin créditos | LK-25 · 2 días | [ ] ENTRA · [ ] FUERA |
| 15 | `LOADING` (245) | Carga asíncrona con sonido (LK-17 ✅). Si algo se ve durante la carga: sin comprobar | — · S | [ ] ENTRA · [ ] FUERA |
| 16 | `PAUSED`, tecla ESC (249) | No existe | LK-32 · 2 días | [ ] ENTRA · [ ] FUERA |

`SETTINGS` (244) es LK-18 y `DEMO_COMPARING` en pantalla (248) es LK-54: ya en la fase 9, sin casilla.

### Fuera del GDD
| # | Hallazgo | LK · coste | Decisión |
|---|---|---|---|
| 17 | Las escenas generadas salen modificadas al abrirse (color32 y estilo de TMP, sizeDelta del contenedor del menú, canales del Canvas). El generador debe escribir esos valores. Afecta a 01 y 02 (usuario, Sesión 14) | — · S | [ ] ENTRA · [ ] FUERA |
| 18 | "Menú" `Tertiary` se ve poco (C2). Si entra la fila 1, va dentro de la barra | — · S | [ ] ENTRA · [ ] FUERA |
| 19 | El objeto seleccionado no muestra marca propia: sólo aparece el panel (C3). El GDD no la pide | — · S | [ ] ENTRA · [ ] FUERA |
| 20 | Sonido de hover: al usuario le suena raro (STATE > Audio) | — · S | [ ] ENTRA · [ ] FUERA |
| 21 | Campo del valor a 6 caracteres: que LK-49 avise si un rango `Float` necesita más (STATE > Dudas) | — · S | [ ] ENTRA · [ ] FUERA |

Ya en la fase 9, sin casilla: foco visible de `Selected` (LK-57) y composición a 4:3 (LK-55).

### Requisitos fijos (sin casilla)
- **Pestaña 3D:** si entra la fila 3, el generador la crea desactivada. Activarla es un criterio de cierre de LK-15 (en ✅); no se detecta sola (BACKLOG > LK-15).
- **Indicador de controles** (LK-54): un texto por escena, el de sus controles.
- **60 % central libre** (GDD línea 142): se cumple en C1, C2 y C3. Toda fila que entre lo respeta.
- **Ajustes** (LK-18): sliders Música y Efectos, y silencio. "Efectos" = grupo `UI` de `AMX_LumiKit`, no los shaders.
  Se abre desde el menú y, si entra la fila 1, desde la barra. Se guarda en `PlayerPrefs`.
- **Dependencia de LK-18:** `Assets/LumiKit/Audio/Mixers/AMX_LumiKit.mixer` no tiene parámetros expuestos (`m_ExposedParameters: []`).
  Unity no tiene API pública para exponerlos (mismo motivo que D-011): los expone el usuario en el editor antes de LK-18.

## Banco de pruebas
- `Assets/LumiKit/Scenes/01_MainMenu.unity` y `02_Demo_2D.unity` en Play, pestaña `Game` a 1920×1080 (`docs/PASOS_UNITY.md`).
- Capturas en `Temp/Captures`, que Unity borra al cerrarse (copia: usuario): C1 `LK60_01_MainMenu.png`, C2 `LK60_02_Demo2D_SinSeleccion.png`, C3 `LK60_02_Demo2D_Runa.png`.
- Consola sin errores ni avisos en las tres. `02_Demo_2D` capturada con sus 4 líneas sin commitear y restaurada después (STATE > Dudas).

## Criterios de aceptación
- [ ] Las filas 1 a 21 tienen una casilla marcada por el usuario.
- [ ] Claude pasa cada ENTRA al BACKLOG: si ya tiene LK, esa LK pasa a la fase 9; si no tiene, se suma a una LK de la fase 9 o va a una LK nueva en la fase 9. FUERA no cambia nada.
- [ ] El BACKLOG sigue en 80 líneas o menos.

## Fuera de alcance
- Programar o tocar escenas: lo hacen las tareas que salgan de aquí.
- 3D (fase 11), VFX (fuera de la entrega), idioma (LK-19), calidad y resolución (LK-64), aviso del `UIAudioManager` (LK-18).
