# Pasos en Unity
Sesión 16 · LK-54: botón Comparar e indicador de controles. Qué se verifica: `docs/STATE.md` > Pendiente de verificación y `docs/specs/LK-54_CompararYControles.md` > Criterios. Aquí, cómo.
Este archivo se reemplaza entero en cada tarea que necesite acciones del usuario en el editor de Unity.

## Antes de empezar
- El verificador ya lanzó `LumiKit/UI/Añadir Comparar al panel (LK-54)` y regeneró `02_Demo_2D`. No regeneres nada más.
- **No guardes ninguna escena.** Si Unity pregunta si guardar: **Don't Save**.
- Game view a `1920x1080`. Consola abierta; anota el texto de cualquier línea roja o amarilla que mencione `LumiKit`, por paso.

## Paso 1 — Indicador de controles
1. `01_MainMenu` > Play > "Demo 2D". **Esperado:** abajo a la izquierda, "Clic: seleccionar · Clic derecho: mover · Rueda: zoom · TAB: comparar · H: ayuda".
2. Sin tocar nada, espera 10 s. **Esperado:** se desvanece.
3. Pulsa H: vuelve, con fundido. Espera más de 10 s: se queda. Pulsa H otra vez: se va.
4. Abre "Ajustes" y pulsa H: el indicador no cambia. Cierra Ajustes.
5. Clic en el cristal, clic en el número de "Intensidad" y pulsa H mientras escribes: el indicador no cambia. Enter para salir del campo.

## Paso 2 — Botón Comparar
1. Con el cristal seleccionado, mira el pie del panel: "Reset" a la izquierda y "Comparar" a la derecha, del mismo tamaño y estilo.
2. Mantén pulsado "Comparar": el brillo se va. Suelta: vuelve.
3. Mantén pulsado "Comparar" y saca el ratón del botón sin soltar: el brillo vuelve al salir. Si vuelves a entrar sin soltar, no se quita otra vez (decidido por Code, revisar).
4. Lo mismo con la runa (contorno) y Lumi (disolución).

## Paso 3 — TAB y el botón juntos
1. TAB solo: igual que antes. Mientras está pulsado, el efecto se va; al soltar, vuelve.
2. Mantén "Comparar", pulsa TAB y suelta "Comparar": sigue sin efecto hasta que sueltes TAB. Al revés, igual.

## Paso 4 — Reset y consola
1. Cambia la intensidad y pulsa "Reset": vuelve a 1,50.
2. Consola sin líneas rojas ni amarillas de `LumiKit`.

## Paso 5 — Cierre
1. Stop. Escríbeme "listo LK-54" con las líneas rojas o amarillas y qué no salió como el Esperado.
2. Miro `git status` y los hashes: ningún `.mat` cambiado tras Play y Stop.
3. Si todo está bien, escribe "verificado LK-54".
4. Cierra la ventana `MCP for Unity` (con el servidor apagado congela el editor cada 2 s).
