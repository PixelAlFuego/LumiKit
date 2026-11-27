# Pasos en Unity
Sesión 16 · LK-67: marca de selección y descripción del efecto. Qué se verifica: `docs/STATE.md` > Pendiente de verificación y `docs/specs/LK-67_MarcaYDescripcion.md` > Criterios. Aquí, cómo.
Este archivo se reemplaza entero en cada tarea que necesite acciones del usuario en el editor de Unity.

## Antes de empezar
- Las descripciones, el panel (`PRF_ParameterPanel`, cambiado en su sitio) y `02_Demo_2D` ya están generados (verificador, por MCP). No regeneres ni borres ningún prefab.
- **No guardes ninguna escena.** Si Unity pregunta si guardar: **Don't Save**.
- Game view a `1920x1080` (desplegable de resolución arriba del Game view).
- Consola: `Window > General > Console`. Anota el texto de cualquier línea roja o amarilla que mencione `LumiKit`, por paso.

## Paso 1 — Las esquinas
1. `Project` > `Assets/LumiKit/Scenes` > doble clic en `01_MainMenu`. Play. Clic en "Demo 2D".
2. Sin seleccionar nada: **ninguna esquina** en pantalla.
3. Clic en el cristal, luego en Lumi, luego en la runa. **Esperado:** cuatro esquinas cian en L alrededor de cada uno, cerca del dibujo (a unos 8 px), no en el cuadrado grande de la imagen. En el cristal, el halo violeta puede pasar por encima de las esquinas: es normal.

## Paso 2 — Siguen al objeto
1. Con un objeto seleccionado, mueve la cámara con WASD y con clic derecho: las esquinas van con el objeto.
2. Rueda hacia delante y hacia atrás: la caja crece y encoge con el objeto, pero **el grosor de las líneas no cambia**.
3. Lleva el objeto bajo el panel de la derecha o bajo la barra: las esquinas quedan **detrás** del panel y de la barra.

## Paso 3 — Desaparecen y no estorban
1. Clic en el vacío: las esquinas desaparecen (y el panel se cierra).
2. Con uno seleccionado, clic en otro objeto: las esquinas pasan a ese.
3. Clic justo encima de una línea de una esquina: cuenta como clic en la escena, no en la interfaz. Allí no hay dibujo, así que deselecciona. Si la esquina bloqueara el clic, no pasaría nada.

## Paso 4 — La descripción
1. Selecciona cada objeto y lee el panel. **Esperado**, bajo el título, en gris claro y más pequeño, en varias líneas, sin cortes:
   - Contorno 2D (runa): "Dibuja un borde alrededor del sprite. Ideal para resaltar objetos interactivos o seleccionados."
   - Brillo 2D (cristal): "Añade un halo de luz por dentro y por fuera del sprite, con pulso opcional. Para cristales, magia y objetos de valor."
   - Disolución 2D (Lumi): "Hace desaparecer el sprite con un patrón de ruido y un borde luminoso. Para muertes, teletransportes y apariciones."
2. Mira la "ñ" de "Añade" y la "ó" de "patrón": bien dibujadas, sin cuadraditos.
3. El resto del panel, como antes: controles, abrir el color, Reset. Con la descripción, todo cabe sobre el pie.

## Paso 5 — Cierre
1. Stop. Escríbeme "listo LK-67" con las líneas rojas o amarillas de cada paso y qué paso no salió como el Esperado.
2. Miro `git status` y los hashes: ningún `.mat` cambiado tras Play y Stop.
3. Si todo está bien, escribe "verificado LK-67".
4. Cierra la ventana `MCP for Unity` (con el servidor apagado congela el editor cada 2 s).
