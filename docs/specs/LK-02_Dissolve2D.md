# LK-02 — Dissolve Shader 2D
Estado: ✅ verificado por el usuario (Sesión 16, 2026-11-27; implementado en la Sesión 15; revisor: aprobado con 7 cambios, aplicados) · Depende de: LK-09, LK-49, LK-01, LK-03 (estructura de `SH_Glow2D`), LK-14, LK-24 (TAB) · Diseño: GDD §3.2 (línea 658), líneas 155, 849 y 1131, D-001, D-002, D-005, D-010

## Objetivo
Disolución por ruido con borde de luz, en HLSL para URP (D-010). Objeto demo: `SPR_Lumi`, **tercer objeto** de `02_Demo_2D` (usuario, 2026-11-26; el GDD, línea 155, decía el cristal).
El cristal sigue con brillo y la runa con contorno: no se reasigna nada. Tiempo máximo: 5 h. Si no da el tiempo, se recorta primero el modo Ciclo.

## Archivos
| Archivo | Cambio |
|---|---|
| `Shaders/2D/SH_Dissolve2D.shader` | Nuevo, `LumiKit/2D/Dissolve`. Estructura de `SH_Glow2D`: pases `Universal2D` y `UniversalForward`, mismo color de sprite, CBUFFER en `HLSLINCLUDE`, sólo las `multi_compile` de URP. Sin keywords |
| `Assets/Editor/DissolveAssetBuilder.cs` | Nuevo. Menú `LumiKit/Efectos/Generar Dissolve 2D (LK-02)`: ruido, material y `EFF_`. `EffectAssetBuilder` (✅) no se toca: repite sus cuatro utilidades (aceptado por el usuario; unificarlos: LK-68, v1.1) |
| `Textures/Noise/TEX_NoisePerlin_512.png`, `Materials/2D/MAT_Dissolve2D_Default.mat`, `Runtime/Data/Effects/EFF_Dissolve2D.asset` | Generados por el menú anterior (D-002) |
| `Assets/Editor/DemoSceneBuilder.cs` | Sólo Lumi (usuario): rutas, carga, forma física y una llamada a `BuildDemoObject` en (0, 0). Nada más cambia |
| `Scenes/02_Demo_2D.unity` | Regenerada por su generador |

## Contrato — propiedades de `SH_Dissolve2D`
| Propiedad | Declaración | ParameterType | Rango | Defecto (shader y `EFF`) | Panel ES / EN |
|---|---|---|---|---|---|
| `_EffectEnabled` | `Float` | — (no va al panel) | 0 / 1 | 1 | — (D-005, TAB) |
| `_DissolveAmount` | `Range(0, 1)` | Float | 0 – 1 | 0,4 | Cantidad / Amount |
| `_EdgeColor` | `Color`, **sin** `[HDR]` | Color | — | `LumiCyan` `#00E5D4` | Color del borde / Edge color |
| `_EdgeWidth` | `Range(0, 0.2)` | Float | 0 – 0,2 | 0,05 | Grosor del borde / Edge width |
| `_EdgeIntensity` | `Range(0, 2)` | Float | 0 – 2 | 1,5 | Intensidad del borde / Edge intensity |
| `_DissolveMode` | `[Enum(Manual,0,Cycle,1)] Float` | Enum | "Manual", "Ciclo" | Manual | Modo / Mode |
| `_NoiseTexture` | `[NoScaleOffset] 2D` | — (nunca un widget) | — | `"gray"`; en el material, `TEX_NoisePerlin_512` | — |
| `_MainTex`, `_Color` | como `Sprite-Unlit-Default` | — | — | — | URP |

`EFF_Dissolve2D`: "Disolución 2D" / "Dissolve 2D"; descripción "Disolución por ruido con borde de luz, a mano o en ciclo." / "Noise dissolve with a glowing edge, by hand or cycling." Parámetros en el orden de la tabla.
**Fórmula.** n = ruido en la UV del sprite (canal G: 6 bits si la compresión es BC1). Cantidad a = `_DissolveAmount`; en Ciclo, a = 0,5 − 0,5 cos(2π `_Time.y` / 4): ida y vuelta
cada 4 s y el slider no manda. aa = max(fwidth(n), 1e-4). Corte c = lerp(−(w + aa), 1, a), con w = `_EdgeWidth`: a = 0 no quita nada ni pinta borde; a = 1 lo quita todo, borde incluido.
Visible = saturate((n − c) / aa): el corte se suaviza en un píxel. Borde = 1 − saturate((n − c) / max(w, 1e-4)). Emisión sumada (aceptado por el usuario): rgb + `_EdgeColor.rgb` ×
`_EdgeIntensity` × borde × `_EdgeColor.a`; intensidad 0, sin borde. Alfa × visible. Sin bloom (LK-03): por encima de 1 se recorta. Final: `lerp(sprite, conEfecto, _EffectEnabled)`.
**Ruido** (aceptado por el usuario). 512×512, Perlin periódico (se repite sin costura), 4 octavas desde 8 celdas, semilla fija: regenerar da los mismos bytes. Ecualizado: cada gris cubre
la misma área, así la Cantidad es la fracción disuelta (a mip 0; al alejar, los mipmaps lo aplanan). Cada octava, desplazada una fracción de celda: sin malla de empates.
PNG en gris (R = G = B, RGBA con alfa opaco, como `SceneBackgroundBuilder`; el GDD pide PNG-8). Import del GDD (línea 1131): Default, Wrap Repeat, compresión Normal Quality;
además sRGB apagado (es dato), sin alfa y mipmaps. Con zoom máximo (Size 1,5), sin escalones: se queda Normal Quality (usuario, 2026-11-27).
**Posición de Lumi** (aceptado por el usuario): (0, 0), escala 1. Su dibujo ocupa x ∈ [−0,44, 0,50] y y ∈ [−0,83, 0,87] del sprite; queda a 104 px del cristal (61 px de su halo) y a 67 px de la
runa (medido sobre el alfa, a 1920×1080). Sin margen: la disolución no muestrea fuera. Requisitos del sprite: los de LK-01 (Single, Full Rect, sin atlas).

## Banco de pruebas
`02_Demo_2D` regenerada, no TestBench. Verificador por MCP: los dos menús, Play y captura a 1920×1080. Usuario: `docs/PASOS_UNITY.md`.

## Criterios de aceptación
Verificador (MCP):
- [x] Shader sin errores ni avisos; declara `_EffectEnabled`; sin `[Toggle]`, `[KeywordEnum]` ni `shader_feature`; `multi_compile`, sólo las de URP.
- [x] El menú genera los tres assets; relanzarlo conserva sus GUID y el PNG (hash igual: git no sigue aún los archivos nuevos).
- [x] El `PolygonCollider2D` de Lumi no tiene islas fuera de su dibujo (caminos y límites leídos del `.unity`).
- [x] `EFF_Dissolve2D` con los cinco `propertyName` exactos, rangos y defectos de la tabla; el material usa `LumiKit/2D/Dissolve` y lleva el ruido.
- [x] Captura a 1920×1080: los tres a la vista, ninguno bajo el panel ni bajo el texto de controles; Lumi, disuelto al 0,4.
- [x] Play sin entradas de consola. Ningún `.mat` cambia tras Play y Stop (hash).
Usuario:
- [x] El efecto se ve al entrar. Los cinco controles hacen lo que dicen; Reset vuelve a 0,4.
- [x] TAB lo quita y lo devuelve. Ciclo anima; Manual devuelve el mando al slider.
- [x] Con zoom máximo, el borde no sale a escalones (si sale, decide el usuario).
- [x] Clic en Lumi, el cristal y la runa: cada uno su panel, como antes; la esquina transparente de Lumi no selecciona.
- [x] Consola limpia. Ningún `.mat` cambia tras Play y Stop.

## Fuera de alcance
Ruido elegible o como parámetro (Voronoi y Clouds, GDD línea 849), escala y dirección de la disolución, bloom, Shader Graph y `SUB_NoiseSampler` (D-010, LK-56), presets (LK-33), recomponer la escena (LK-55), limpiar los píxeles casi transparentes sueltos de `SPR_Lumi` (arte del usuario).
