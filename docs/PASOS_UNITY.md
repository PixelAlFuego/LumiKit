# Pasos en Unity
Sesión 16 · LK-53: Glow sin escalones. Qué se verifica: `docs/STATE.md` > Pendiente de verificación y `docs/specs/LK-53_GlowSinEscalones.md` > Criterios. Aquí, cómo.
Este archivo se reemplaza entero en cada tarea que necesite acciones del usuario en el editor de Unity.

## Antes de empezar
- Sólo cambió `SH_Glow2D.shader`. No regeneres nada: ni el `EFF_Glow2D` (perdería su descripción, LK-68) ni el material.
- **No guardes ninguna escena.** Si Unity pregunta si guardar: **Don't Save**.
- Game view a `1920x1080`. Consola abierta; anota el texto de cualquier línea roja o amarilla que mencione `LumiKit`, por paso.
- Capturas del verificador en `Temp/Captures/` (carpeta del proyecto, fuera de `Assets`): `lk53_antes_i1.png`, `lk53_antes_i2.png`, `lk53_antes_i5.png` y las mismas con `despues`. En las de después, la cuadrícula del fondo sale más grande: es la captura, no el shader. Compara sólo el halo del cristal.

## Paso 1 — Comparar las capturas
1. Abre `lk53_antes_i2.png` y `lk53_despues_i2.png` y compáralas. **Esperado** después: el halo del mismo tamaño, sin bandas ni borde en dientes de sierra, con un grano muy fino en el filo.
2. Lo mismo con `i1` y con `i5`. A 5 el grano se ve más: ahí decides si subes el máximo.

## Paso 2 — En la demo
1. `01_MainMenu` > Play > "Demo 2D". Clic en el cristal. Rueda hasta el zoom máximo, sobre el cristal.
2. Intensidad a 1 y a 2 (slider del panel), con "Pulso" apagado y encendido. **Esperado:** halo continuo, sin escalones; el brillo de dentro del cristal, junto a sus bordes, también suave.
3. Mueve la cámara con WASD y haz zoom con la rueda mirando el halo: el grano está fijo a la pantalla y se desliza un poco sobre el halo. Dime si molesta.
4. Mantén TAB: el brillo se va; suelta: vuelve. Reset: todo a sus valores (intensidad 1,50).

## Paso 3 — Intensidad 5 (opcional, sólo si quieres subir el máximo)
1. Con el cristal de cerca, Play, menú `LumiKit > Pruebas > Brillo del cristal a 5 (LK-53)`. No toques nada después (TAB, Reset o el slider la devuelven a 2).
2. Si a 5 lo ves limpio, sube tú el máximo de Intensidad en el Inspector de `EFF_Glow2D` (no lo regeneres). Si no, se queda en 2.

## Paso 4 — Cierre
1. Stop. Escríbeme "listo LK-53" con las líneas rojas o amarillas y qué no salió como el Esperado.
2. Miro `git status` y los hashes: ningún `.mat` cambiado tras Play y Stop.
3. Si todo está bien, escribe "verificado LK-53". Si el halo no te parece limpio, dímelo: el shader vuelve a como estaba en `cp-11-marca` y LK-53 pasa a v1.1.
4. Cierra la ventana `MCP for Unity` (con el servidor apagado congela el editor cada 2 s).
