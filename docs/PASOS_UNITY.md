# Pasos en Unity
Sesión 15 · LK-02: Dissolve 2D sobre Lumi. Qué se verifica: `docs/STATE.md` > Pendiente de verificación y `docs/specs/LK-02_Dissolve2D.md` > Criterios. Aquí, cómo.
Este archivo se reemplaza entero en cada tarea que necesite acciones del usuario en el editor de Unity.

## Antes de empezar
- El ruido, el material, el `EFF_Dissolve2D` y `02_Demo_2D` ya están generados (verificador, por MCP). No regeneres nada.
- **No guardes ninguna escena.** Si Unity pregunta si guardar: **Don't Save**.
- Game view a `1920x1080` (desplegable de resolución arriba del Game view).
- Consola: `Window > General > Console`. Anota el texto de cualquier línea roja o amarilla que mencione `LumiKit`, por paso.

## Paso 1 — Al entrar
1. `Project` > `Assets/LumiKit/Scenes` > doble clic en `01_MainMenu`. Play. Clic en "Demo 2D".
2. **Esperado, sin seleccionar nada:** cristal a la izquierda (brillo violeta), Lumi en el centro y runa a la derecha (contorno). Lumi, con huecos y un borde cian en los huecos.
   Ninguno queda debajo del texto de controles de abajo.

## Paso 2 — Los cinco controles
1. Clic en Lumi. **Esperado:** panel "Disolución 2D" con Cantidad (0.40), Color del borde, Grosor del borde (0.05), Intensidad del borde (1.50) y Modo (Manual / Ciclo).
2. Cantidad a 0: Lumi entero y sin borde. A 1: desaparece del todo, borde incluido. Déjala en 0.40.
3. Color del borde: elige otra muestra (por ejemplo, magenta). El borde cambia de color.
4. Grosor del borde a 0: queda el corte, sin borde de color. A 0.20: borde ancho.
5. Intensidad del borde a 0: sin borde. A 2: borde más intenso.
6. Modo "Ciclo": Lumi se disuelve y vuelve solo (ida y vuelta cada 4 s); mover Cantidad no hace nada. "Manual": vuelve a mandar el slider.
7. Reset. **Esperado:** Cantidad 0.40, borde cian, Grosor 0.05, Intensidad 1.50, Manual.

## Paso 3 — TAB
1. Con Lumi seleccionado, mantén TAB: Lumi entero, sin efecto. Suelta: vuelve el efecto. Repite con "Ciclo".

## Paso 4 — Selección
1. Clic en el cristal: "Brillo 2D". En la runa: "Contorno 2D". En Lumi: "Disolución 2D". Como antes.
2. Clic en el vacío justo encima de la cabeza de Lumi, a un lado (dentro del cuadrado de su imagen, sin dibujo). **Esperado:** no selecciona a Lumi.
3. Un clic en un hueco de la disolución sí selecciona a Lumi: el collider sigue el dibujo, no el ruido. Esperado.

## Paso 5 — Zoom máximo
1. Rueda hasta el zoom máximo, sobre el borde cian de Lumi. Si el borde sale en escalones o cuadraditos, anótalo: decides tú (quitar la compresión del ruido).

## Paso 6 — Cierre
1. Stop. Escríbeme "listo LK-02" con las líneas rojas o amarillas de cada paso y qué paso no salió como el Esperado.
2. Miro `git status` y los hashes: ningún `.mat` cambiado tras Play y Stop.
3. Si todo está bien, escribe "verificado LK-02".
4. Cierra la ventana `MCP for Unity` (con el servidor apagado congela el editor cada 2 s).
