# LK-53 — Glow sin escalones
Estado: ✅ verificado por el usuario (Sesión 16, 2026-11-27; empezó a las 14:22, tope estricto 15:52; revisor: aprobado con 6 cambios, aplicados; verificador: capturas y hashes en orden) · Depende de: LK-03 (✅) · Diseño: spec de LK-03, D-005, D-010; STATE > Dudas (LK-03, capas)

## Objetivo
El halo de `SH_Glow2D` sale escalonado y tosco también a intensidad normal (usuario, 2026-11-27). Causa: 4 anillos × 24 direcciones. El borde exterior es la envolvente de 24 copias de la silueta: poligonal. Además, en cada anillo las muestras cruzan el borde casi a la vez: bandas.
Tiempo máximo: 1,5 h **estrictas**. Si a las 15:52 no está limpio, el shader vuelve a `cp-11-marca` sin commit y la tarea pasa a v1.1 (usuario).

## Archivos
| Archivo | Cambio |
|---|---|
| `Assets/LumiKit/Shaders/2D/SH_Glow2D.shader` | Sólo el muestreo del alfa difuminado (defines y bucle). Propiedades, rangos, defectos, CBUFFER, pases, `_EffectEnabled` y el `lerp` final (D-005), intactos |
| `Assets/Editor/GlowProbe.cs` | Nuevo, prueba (decidido por Code, aceptado por el usuario): menús `LumiKit/Pruebas/Brillo del cristal a 1 / 2 / 5 (LK-53)`, sólo en Play. Cristal sin pulso a esa intensidad por `MaterialPropertyBlock` y cámara a Size 1,5. Por encima de 2 (el máximo del `EFF`) escribe el bloque del renderer tras el controller: la captura a 5 se hace justo después del menú, sin tocar nada (TAB, Reset o el panel la devuelven a 2). Ningún `.mat` ni el `EFF` cambian |

`EFF_Glow2D` y `MAT_Glow2D_Default` no cambian. Intensidad máxima: el `EFF` sigue en 2; si a 5 se ve limpio, la sube el usuario en el Inspector (regenerar borraría la descripción, LK-68). **Se queda en 2** (usuario: a 5, exagerado).

## Contrato
- 60 muestras en espiral de ángulo áureo (2,39996 rad), cada una con su radio: u = 0,15 + 0,85 · (k + 0,5) / 60 de `GLOW_RADIUS` (0,2 u, sin cambio: el halo sigue dentro del margen transparente). Peso 1,125 − u, la rampa de los anillos de LK-03 (1 − (anillo − 0,5) / 4 en u = anillo / 4). Centro con peso 0,6.
- La espiral gira en cada píxel un ángulo de ruido de gradiente entrelazado (Jimenez 2014) sobre `SV_POSITION`. El error de muestreo queda como grano fino de 1 px, no como bandas ni copias de la silueta. El ruido va fijo a la pantalla: al panear, el grano se mueve sobre el halo (decidido por Code, aceptado por el usuario).
- Lecturas de textura por píxel: 1 (sprite) + 1 (centro) + 60 = **62** (tope del usuario: 64; LK-03 hacía 98).
- Ajuste sobre un borde recto, en CPU: a 1,5 (defecto), el perfil medio del halo exterior coincide con el de LK-03 a ±0,04 de alfa, con 0,30 frente a 0,26 a 0,06 u del borde. El interior coincide a ±0,01. Grano: desviación típica de 0,02 a 0,04 de alfa a 1,5 y 2.
- `B`, el brillo exterior e interior, el pulso, la conversión mundo → UV y `validDeterminant`: sin cambio.

## Banco de pruebas
`02_Demo_2D` en Play con `GlowProbe` (verificador, MCP): capturas a 1, 2 y 5 antes y después, en `Temp/Captures/lk53_antes_i*.png` y `lk53_despues_i*.png`. Usuario: `docs/PASOS_UNITY.md`.
En las de después, la retícula del fondo más grande y una franja oscura a la izquierda: la captura de la prueba, no el fondo (usuario, en Play).

## Criterios de aceptación
Verificador (MCP):
- [x] Shader sin errores ni avisos; sin `[Toggle]`, `[KeywordEnum]` ni `shader_feature`; `_EffectEnabled` y el `lerp` final intactos; 62 lecturas de textura.
- [x] `EFF_Glow2D` y los tres `.mat`, con el mismo hash antes y después (también tras Play y Stop). Play sin entradas de consola salvo los logs de la prueba.
- [x] Capturas después a 1, 2 y 5: el halo del mismo tamaño, sin anillos ni borde poligonal. A 5, el grano (×5 antes del `saturate`) se describe: de él depende subir el máximo.
Usuario:
- [x] Antes y después: halo sin escalones a 1 y 2, con pulso y sin él; el interior también suave.
- [x] En movimiento (WASD, rueda): el grano fijo a la pantalla no molesta.
- [x] TAB lo quita y lo devuelve; Reset funciona; consola limpia; los `.mat` no cambian tras Play y Stop.

## Fuera de alcance
Subir el máximo del `EFF` (lo hace el usuario si a 5 está limpio), bloom, mipmaps o cambios de importación de los sprites, ruido temporal o TAA, el halo de 0,2 u fijo (escala del radio con el sprite).
