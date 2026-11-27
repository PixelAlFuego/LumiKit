# Pasos en Unity
Sesión 15 · LK-18: prueba del panel de Ajustes en `01_MainMenu`. Qué se verifica: `docs/STATE.md` > Pendiente de verificación y `docs/specs/LK-18_Ajustes.md` > Criterios. Aquí, cómo.
Este archivo se reemplaza entero en cada tarea que necesite acciones del usuario en el editor de Unity.

## Antes de empezar
- El panel (`PRF_SettingsPanel`) y `01_MainMenu` ya están generados (verificador, por MCP). No regeneres nada.
- **No guardes ninguna escena.** Si Unity pregunta si guardar: **Don't Save**.
- Consola: `Window > General > Console`. Anota el texto de cualquier línea roja o amarilla que mencione `LumiKit`, por paso.
- Con Play parado: `Edit > Clear All PlayerPrefs`, para empezar sin volúmenes guardados.
- Auriculares o altavoces encendidos.

## Paso 1 — Valores por defecto
1. `Project` > `Assets/LumiKit/Scenes` > doble clic en `01_MainMenu`. Play.
2. **Esperado:** tres botones, "Demo 2D", "Ajustes" y "Salir". Música de fondo.
3. Clic en "Ajustes". **Esperado:** panel en el centro con "Ajustes", "Música" (slider al tope), "Efectos" (slider a la mitad: −6 dB), "Silenciar" y "Cerrar".

## Paso 2 — Sliders
1. Arrastra Música hacia la izquierda. **Esperado:** la música baja al momento; del todo a la izquierda, no se oye.
2. Arrastra Efectos y suelta el ratón encima del slider. **Esperado:** suena un clic, al volumen nuevo. (Sin certeza: si no suena al soltar, anótalo.)

## Paso 3 — El panel bloquea lo de detrás
1. Con el panel abierto, clic fuera del panel, donde estaría "Salir" o "Demo 2D". **Esperado:** no pasa nada.
2. Teclado: flechas arriba y abajo. **Esperado:** recorren Música, Efectos, Silenciar y Cerrar, sin salir del panel. Izquierda y derecha mueven el slider seleccionado.

## Paso 4 — Silencio
1. Deja Música y Efectos en una posición que recuerdes. Clic en "Silenciar". **Esperado:** no se oye nada, el botón dice "Quitar silencio" y los sliders no se mueven.
2. Clic en "Quitar silencio". **Esperado:** vuelven los volúmenes de antes.

## Paso 5 — Guardado
1. Cambia los dos sliders, pulsa "Silenciar" y luego "Cerrar". Stop.
2. Play. **Esperado:** sin música desde el primer instante (sin golpe de sonido al arrancar).
3. "Ajustes". **Esperado:** los sliders donde los dejaste y el botón en "Quitar silencio". Púlsalo: vuelve la música.

## Paso 6 — Hover y cambio de escena
1. Cierra el panel. Pasa el ratón por los botones del menú. **Esperado:** sin sonido al pasar; al hacer clic, sí suena.
2. "Demo 2D". En la demo, pasa el ratón por el botón "Menú" y, tras seleccionar la runa, por el panel. **Esperado:** sin sonido al pasar.
3. Clic en "Menú". **Esperado:** la música no se corta y la consola **no** muestra `Ya existe una instancia de UIAudioManager`.
4. Stop.

## Paso 7 — Cierre
1. Escríbeme "listo LK-18" con las líneas rojas o amarillas de cada paso, y qué paso no salió como el Esperado.
2. Miro `git status`: `AMX_LumiKit.mixer` sin cambios tras Play y Stop.
3. Si todo está bien, escribe "verificado LK-18".
4. Cierra la ventana `MCP for Unity` (con el servidor apagado congela el editor cada 2 s).
