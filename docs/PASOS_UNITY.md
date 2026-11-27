# Pasos en Unity
Sesión 16 · LK-65: barra superior de la demo. Qué se verifica: `docs/STATE.md` > Pendiente de verificación y `docs/specs/LK-65_BarraSuperior.md` > Criterios. Aquí, cómo.
Este archivo se reemplaza entero en cada tarea que necesite acciones del usuario en el editor de Unity.

## Antes de empezar
- `02_Demo_2D` ya está regenerada (verificador, por MCP). No regeneres nada.
- **No guardes ninguna escena.** Si Unity pregunta si guardar: **Don't Save**.
- Game view a `1920x1080` (desplegable de resolución arriba del Game view).
- Consola: `Window > General > Console`. Anota el texto de cualquier línea roja o amarilla que mencione `LumiKit`, por paso.

## Paso 1 — La barra
1. `Project` > `Assets/LumiKit/Scenes` > doble clic en `01_MainMenu`. Play. Clic en "Demo 2D".
2. **Esperado:** arriba, una barra oscura a lo ancho con una línea fina debajo: "Menú" (botón con borde) a la izquierda, "Demo 2D" al lado y "Ajustes" (botón con borde) a la derecha. El menú principal no tiene barra.
3. Clic en Lumi. **Esperado:** el panel de parámetros empieza justo bajo la barra; su cabecera ("Disolución 2D") no queda tapada.

## Paso 2 — Ajustes abierto bloquea la demo
1. Con Lumi seleccionado, clic en "Ajustes". **Esperado:** se abre el panel de Ajustes, el mismo del menú.
2. Con el panel abierto, prueba una cosa cada vez:
   - WASD: la cámara **no** se mueve. Ojo: A/D mueven el slider de Música y W/S cambian de fila (es el teclado del panel, LK-18). No es un fallo.
   - Rueda: sin zoom. Clic derecho y arrastrar: sin paneo.
   - Clic sobre el cristal o la runa (fuera del panel de Ajustes): no cambia la selección.
   - Mantén TAB: Lumi **no** pierde el efecto.
3. "Cerrar". **Esperado:** todo vuelve: WASD y clic derecho mueven la cámara, la rueda hace zoom, el clic selecciona y TAB quita el efecto mientras lo mantienes.

## Paso 3 — Los mismos Ajustes en la demo y en el menú
1. En la demo: "Ajustes", baja Música a la mitad, "Cerrar".
2. "Menú" (vuelve al menú principal). "Ajustes": **Esperado:** Música a la mitad.
3. Cambia Efectos ahí, "Cerrar", "Demo 2D", "Ajustes": **Esperado:** Efectos como lo dejaste. Devuelve los volúmenes a tu gusto.

## Paso 4 — La barra no bloquea un objeto debajo
1. En la demo, sin nada abierto, mantén S (o arrastra con clic derecho hacia arriba) hasta que la parte de arriba del cristal o de Lumi quede **tapada por la barra**.
2. Clic sobre la barra, fuera de los botones, justo donde está la parte tapada del objeto. **Esperado:** se selecciona ese objeto (sale su panel).
3. Clic justo debajo del borde de la barra, sobre la parte visible del objeto: también lo selecciona.

## Paso 5 — Cierre
1. Stop. Escríbeme "listo LK-65" con las líneas rojas o amarillas de cada paso y qué paso no salió como el Esperado.
2. Miro `git status` y los hashes: ningún `.mat` cambiado tras Play y Stop.
3. Si todo está bien, escribe "verificado LK-65".
4. Cierra la ventana `MCP for Unity` (con el servidor apagado congela el editor cada 2 s).
