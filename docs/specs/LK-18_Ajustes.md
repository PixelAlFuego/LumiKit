# LK-18 — Ajustes de audio
Estado: ✅ verificado por el usuario (Sesión 15, 2026-11-26; foco con teclado no visible: LK-57) · Depende de: LK-13, LK-17, LK-23 (✅) · Diseño: GDD §1.11 (línea 246) y línea 229; spec de LK-60 (filas 5 y 20, Requisitos fijos > Ajustes)

## Objetivo
Panel de Ajustes en `01_MainMenu`: volumen de Música y de Efectos (grupo `UI`) y silencio, guardados en `PlayerPrefs`. Quita el sonido de hover y el aviso del `UIAudioManager` duplicado. Tiempo máximo: 3 h (BACKLOG > fase 9).
Desviación del GDD: sin SettingsManager; el audio lo lleva UIAudioManager.

## Archivos
| Archivo | Cambio |
|---|---|
| `Runtime/Scripts/Utils/Singleton.cs` | Sin el `LogWarning` del duplicado. Único cambio autorizado |
| `Runtime/Scripts/Systems/UISoundTrigger.cs` | `_playHover`, apagado por defecto: los prefabs generados no lo guardan |
| `Runtime/Scripts/Systems/UIAudioManager.cs` | `AudioChannel`, `GetVolume`/`SetVolume`, `Muted` y `PlayerPrefs`. La música arranca en `Start`, tras aplicar el volumen |
| `Runtime/Scripts/Systems/SceneMenu.cs` | `MenuAction.OpenPanel` (al final del enum) y `_target` en `MenuEntry` |
| `Runtime/Scripts/Systems/AudioSettingsPanel.cs` | Nuevo, único componente nuevo: une los controles del panel con `UIAudioManager` |
| `Assets/Editor/ParameterPanelBuilder.cs` | Sólo un menú nuevo, `LumiKit/UI/Generar panel de Ajustes (LK-18)` → `Prefabs/UI/PRF_SettingsPanel.prefab`. Ningún método existente cambia |
| `Assets/Editor/MainMenuSceneBuilder.cs` | Entrada "Ajustes" y el panel montado y enlazado |

## Contrato
- Parámetros expuestos de `AMX_LumiKit` (usuario, `f304e50`): `MusicVolume` (grupo Music) y `UIVolume` (grupo UI).
- Slider 0-1 → dB = 20·log10(v), mínimo −80 dB (v ≤ 0,0001). Silencio: los dos a −80 dB; los volúmenes se conservan y vuelven al quitarlo. En silencio, mover un slider guarda sin sonar.
- `PlayerPrefs`: `LumiKit.Audio.Music` y `LumiKit.Audio.UI` (0-1), `LumiKit.Audio.Muted` (0/1). Sin clave (`HasKey`), el valor del mixer (UI −6 dB ≈ 0,50; Music 0 dB = 1). Se aplica en `Start` de la instancia que sobrevive. `PlayerPrefs.Save()` al cerrar el panel.
- Panel: bloqueador a pantalla completa (transparente, recibe clics), título "Ajustes", sliders "Música" y "Efectos", botones "Silenciar" / "Quitar silencio" y "Cerrar". Efectos suena al soltar, de muestra. Navegación explícita dentro del panel; al abrir, foco en Música; al cerrar, vuelve a "Ajustes". Sin manager: controles apagados y un aviso.
- Menú: "Demo 2D", "Ajustes", "Salir". El generador de la escena aborta, sin diálogos, si falta el prefab o el enlace.

## Banco de pruebas
`01_MainMenu` en Play, pasos en `docs/PASOS_UNITY.md`. Ajustes en la demo: LK-65.

## Criterios de aceptación
- [x] Consola sin errores ni avisos al generar el panel y la escena, y en Play.
- [x] Música cambia al momento; Efectos se oye al soltar su slider.
- [x] Con el panel abierto, un clic sobre "Salir" (detrás) no hace nada; con teclado, la selección no sale del panel.
- [x] Silenciar y quitar el silencio devuelve los volúmenes de antes.
- [x] Tras Stop y Play, los volúmenes y el silencio se conservan.
- [x] Demo y vuelta: sin el aviso amarillo de `UIAudioManager` y la música no se corta.
- [x] El hover no suena en el menú, el panel ni la demo.
- [x] Tras Stop, `git status` sin cambios en `AMX_LumiKit.mixer`.

## Fuera de alcance
Ajustes en la demo (LK-65), calidad y resolución (LK-64), idioma (LK-19), cerrar con ESC, valor numérico en los sliders.
