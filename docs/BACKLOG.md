# Backlog
Fuente: GDD §3.2–3.4 (líneas 653-721). Estados: ⬜ 🟠 🟡 ✅ ⛔ (ver CLAUDE.md).

## Orden de ejecución
Una tarea por sesión. No adelantar fases. 3D: post-entrega (v1.1). VFX: fuera de la entrega SENA. Ideas nuevas: una fila con fase "—".

| Fase | Tareas | Entregable |
|---|---|---|
| 0–7 | Andamiaje, LK-09, LK-12, LK-10, LK-11a, LK-11b, LK-49, LK-22a, LK-50, LK-51, LK-22b, LK-52, LK-23, LK-01, LK-24, LK-03, LK-20, LK-14, LK-13, LK-17 | MVP 2D, cerradas; detalle en `docs/archive/MVP_SCOPE_2026-10.md` y en el tag `mvp-1.0`. LK-20, sin Lumi, pasa a "—" (Sesión 13) |
| 9 | LK-60 · en orden, con su tiempo máximo: 1. LK-18 (3 h) · 2. LK-66 (1,5 h) · 3. LK-02 (5 h, usuario, 2026-11-26) · 4. LK-65 (2 h) · 5. LK-67 (2 h) · 6. LK-53 (1,5 h; si no sale limpio, se descarta y el Glow queda como está) · 7. LK-54 (2 h, usuario, 2026-11-27) · 8. ensayo de LK-27, sábado 9:00 (exportar, importar en un proyecto URP vacío y probar los tres efectos; la retícula del menú en el `.exe`: STATE) · 9. LK-69, en vez de LK-25 (usuario, 2026-11-28) · 10. LK-27 (tras la congelación). Orden del 4 al 9: usuario, 2026-11-27 | Entrega SENA 2026-11-28 (sustentación: 2026-11-30). **Cerrada: entregado al SENA el 2026-11-28** (tag `v1.0.0`). Congelación: sábado 2026-11-28, 16:00 (antes 14:00; usuario, 2026-11-28); lo que no esté en ✅ se queda fuera. Tarea que pase del doble de su tiempo: Claude para y avisa |
| v1.1 | LK-25, LK-62, LK-63, LK-21, LK-04, LK-05, LK-15, LK-58, LK-61, LK-55, LK-57, LK-68 | Post-entrega. **Siguiente fase, sin activar** (la activa el usuario) |
| — | LK-06, LK-07, LK-08, LK-16 | VFX: fuera de la entrega SENA |

## Ítems

| ID | Funcionalidad | Cat. | Fase | Estado |
|---|---|---|---|---|
| LK-01 | Outline Shader 2D: color, grosor, modo | Shader | 5 | ✅ |
| LK-02 | Dissolve Shader 2D: ruido + borde emisivo. Objeto demo: Lumi (`SPR_Lumi`), no el cristal. HLSL (D-010), sin `SUB_NoiseSampler`. `_EdgeColor` sin HDR (el widget va de 0 a 1) y un Float `_EdgeIntensity`. Una textura de ruido fija, generada por un script de editor; nunca un widget de textura. La spec se reescribe al llegar | Shader | 9 | ✅ |
| LK-03 | Glow / Inner Glow Shader 2D: intensidad, pulso | Shader | 5 | ✅ |
| LK-04 | Toon / Cel Shader 3D con bandas | Shader | v1.1 | ⬜ |
| LK-05 | Water Shader 3D: ondas + transparencia | Shader | v1.1 | ⬜ |
| LK-06 | Partículas Fire & Smoke | VFX | — | ⬜ fuera de alcance |
| LK-07 | Partículas Magic Sparkles | VFX | — | ⬜ fuera de alcance |
| LK-08 | Partículas Hit Flash / Impact | VFX | — | ⬜ fuera de alcance |
| LK-09 | Arquitectura `EffectDefinition` (ScriptableObject) | Sistema | 1 | ✅ |
| LK-10 | Selección de objetos por raycast | Sistema | 2 | ✅ |
| LK-11a | Panel de parámetros + widget `Float` (slider) | UI | 3 | ✅ |
| LK-11b | Widgets `Color`, `Toggle` y `Enum` | UI | 3 | ✅ |
| LK-12 | Controlador de cámara (ortográfica 2D) | Sistema | 2 | ✅ |
| LK-13 | Escena de menú principal con navegación | UI | 7 | ✅ |
| LK-14 | Escena `02_Demo_2D` construida y poblada | Escena | 7 | ✅ |
| LK-15 | Escena `03_Demo_3D` construida y poblada. La escena 3D tendrá que montar su propia barra y el desplazamiento de 48 px del panel: no hay `PRF_TopBar` (usuario, LK-65) | Escena | v1.1 | ⬜ |
| LK-16 | Escena `04_Demo_VFX` construida y poblada | Escena | — | ⬜ fuera de alcance |
| LK-17 | Carga asíncrona entre escenas | Sistema | 7 | ✅ |
| LK-18 | Pantalla de configuración: audio (Música, Efectos y silencio), desde el menú (fila 5 de LK-60). Quitar el sonido de hover (fila 20). Calidad y resolución: LK-64; idioma: LK-19. Quitar el aviso `Ya existe una instancia de UIAudioManager` en cada cambio de escena; el comprador lo vería como un error. Exige tocar `Singleton.cs` (`Utils/`): autorizado sólo para eso dentro de LK-18 | UI | 9 | ✅ |
| LK-19 | Localización ES / EN, con el selector de idioma de Ajustes (sale de LK-18) | Sistema | — | ⬜ |
| LK-20 | Objetos demo 2D (Lumi, cristal, runa). Cristal y Runa definitivos; falta Lumi, la dibuja el usuario | Arte | — | ⬜ |
| LK-21 | Objetos demo 3D low-poly en Blender | Arte | v1.1 | ⬜ |
| LK-22a | Pie del panel con Reset y `ui-style.md` al día | UI | 3 | ✅ |
| LK-22b | Fuentes TMP del pack y sus licencias | Arte | 3 | ✅ |
| LK-23 | Efectos de sonido de interfaz y música | Audio | 4 | ✅ |
| LK-24 | Comparación antes / después (TAB) | Sistema | 5 | ✅ |
| LK-25 | Pantalla de créditos e info del pack. Reducida (fila 14 de LK-60): autor, Pixel Coded Dragons, versión y licencias. En la entrega, sólo LK-69 (usuario, 2026-11-28) | UI | v1.1 | ⬜ |
| LK-26 | Documentación técnica bilingüe | Doc | — | ⬜ |
| LK-27 | Exportación y validación del `.unitypackage`. Prueba de importación con una exportación nueva al cerrar la fase 9. El nombre del paquete sale de `PlayerSettings.bundleVersion`, no de una constante (`LumiKit_v<Version>`, prefijo del GDD: usuario, 2026-11-28; final `LumiKit_v1.0.0`, 2026-11-28). La versión del menú se graba al generar `01_MainMenu` (LK-66): tras cambiar Version, regenerarla | Distrib. | 9 | ✅ |
| LK-28 | Página del producto en itch.io | Distrib. | — | ⬜ |
| LK-29 | Copiar valores al portapapeles | Deseable | — | ⬜ |
| LK-30 | Contador de exploración (X / 8) | Deseable | — | ⬜ |
| LK-31 | Etiqueta flotante con nombre del efecto (hover) | Deseable | — | ⬜ |
| LK-32 | Menú de pausa (ESC) en escenas demo | Deseable | — | ⬜ |
| LK-33 | Presets por efecto (3 por shader) | Deseable | — | ⬜ |
| LK-34 | Toasts de confirmación | Deseable | — | ⬜ |
| LK-35 | Persistencia en `PlayerPrefs` | Deseable | — | ⬜ |
| LK-36 | Escena `_Playground` con todos los efectos | Deseable | — | ⬜ |
| LK-37 | Video de demostración para itch.io | Deseable | — | ✅ |
| LK-49 | Validar `propertyName` contra el shader del material | Sistema | 3 | ✅ |
| LK-50 | Componente de botón con la jerarquía del GDD §2.7 | UI | 3 | ✅ |
| LK-51 | Arte de interfaz: sprites propios del pack | Arte | 3 | ✅ |
| LK-52 | Valor editable en el slider y foco de texto para los atajos | UI | 4 | ✅ |
| LK-53 | Halo de LK-03 sin capas (espiral de 60 muestras girada por píxel). Vuelve a la fase 9 (usuario, 2026-11-27): el halo se ve escalonado y tosco también a intensidad normal. Tope 1,5 h; si no sale limpio, se descarta. El `EFF` no se toca: su máximo se queda en 2 (usuario) | Shader | 9 | ✅ |
| LK-54 | Botón "Comparar" en pantalla e indicador de controles (GDD líneas 59 y 137; fila 9 de LK-60); quita el texto fijo de `02_Demo_2D` | UI | 9 | ✅ |
| LK-55 | Composición de `02_Demo_2D` a 4:3 | Escena | v1.1 | ⬜ |
| LK-56 | Versiones Shader Graph de LK-01, LK-02 y LK-03 (D-010) | Futura v1.1 | — | ⬜ |
| LK-57 | Foco visible de `LumiButton` y del campo del slider (teclado y mando). Observado también en el panel de Ajustes (usuario, LK-18, 2026-11-26): con teclado, el foco no se ve | UI | v1.1 | ⬜ |
| LK-58 | asmdef sólo-editor dentro del pack (`LumiButtonEditor`, `FontFeatureCleaner`) | Distrib. | v1.1 | ⬜ |
| LK-59 | `LumiSkin`: arte de UI cambiable sin regenerar (spec de LK-51, línea 78) | UI | — | ⬜ |
| LK-60 | Interfaz final: capturas y auditoría de menú, demo y Ajustes contra el GDD; casillas ENTRA / FUERA | UI | 9 | ✅ |
| LK-61 | Retirar `EffectDebugTester` de `TestBench` (cierra el issue `OnGUI` de la Sesión 02) | Sistema | v1.1 | ⬜ |
| LK-62 | Cámara orbital 3D | Sistema | v1.1 | ⬜ |
| LK-63 | Selección de objetos 3D | Sistema | v1.1 | ⬜ |
| LK-64 | Calidad y resolución en Ajustes (salen de LK-18) | UI | — | ⬜ |
| LK-65 | Barra superior de `02_Demo_2D` (filas 1, 2 y 18 de LK-60): 48 px, nombre de la zona, "Menú" dentro y botón Ajustes; sin pestañas. Con Ajustes abierto en la demo, el panel bloquea también la cámara (WASD, rueda) y la selección, no sólo los clics | UI | 9 | ✅ |
| LK-66 | Fondo del GDD (línea 543) en `01_MainMenu` y `02_Demo_2D` (fila 22 de LK-60) y versión del menú desde `PlayerSettings.bundleVersion` (fila 23) | Escena | 9 | ✅ |
| LK-67 | Marca de selección que no sea un contorno cian (fila 19 de LK-60) y descripción breve del efecto en el panel (fila 6) | UI | 9 | ✅ |
| LK-68 | Unificar `DissolveAssetBuilder` con `EffectAssetBuilder` (deuda de LK-02: repite sus cuatro utilidades) | Sistema | v1.1 | ⬜ |
| LK-69 | Línea "© 2026 Steven Muñoz · Pixel Coded Dragons" junto a la versión de `01_MainMenu`, mismo estilo (en vez de LK-25) | UI | 9 | ✅ |

Futuras, fase "—", ⬜: LK-38 port de shaders a Godot 4.x (v2.0) · LK-39 Unity Asset Store (v1.1) · LK-40 Fab, Epic Games (v2.0) · LK-41 Built-in Render Pipeline (v1.2) · LK-42 HDRP (v2.1) · LK-43 15+ efectos (v2.0) · LK-44 Editor Window (v2.0) · LK-45 demo WebGL (v1.2) · LK-46 configuraciones `.json` (v2.0) · LK-47 móviles (v2.1) · LK-48 documentación en video (v1.1).
Estimaciones y prioridades originales: GDD §3.2 (líneas 655-686). LK-22 se partió en LK-22a y LK-22b; no queda ninguna LK-22 a secas. Fuera del GDD: LK-49 (verificar LK-11b, Sesión 05), LK-50 (corte de LK-22, Sesión 07), LK-51 (rediseño de UI, Sesión 08), LK-52 (verificar LK-22b, Sesión 10), LK-53 a LK-59 (MVP_SCOPE, Aparcado y Fuera, Sesión 13), LK-60 a LK-64 (hoja de ruta, Sesión 14: la fase 8 se reparte en las 9 a 12), LK-65 a LK-67 (casillas de LK-60, Sesión 15: las fases 10 a 12 pasan a la 9 o a v1.1), LK-68 (deuda de LK-02, Sesión 16), LK-69 (en vez de LK-25, Sesión 17).
