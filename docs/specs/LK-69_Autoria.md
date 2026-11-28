# LK-69 — Línea de autoría en el menú principal
Estado: ✅ verificado por el usuario (Sesión 17, 2026-11-28; editor y `.exe`; en vez de LK-25, que pasa a v1.1: usuario) · Depende de: LK-66 (✅) · Diseño: decisión del usuario (2026-11-28), sin GDD · Revisor: aprobado con cambios (junto con los arreglos del ensayo de LK-27)

## Objetivo
"© 2026 Steven Muñoz · Pixel Coded Dragons" en `01_MainMenu`, junto a la versión y con su mismo estilo (usuario, 2026-11-28).

## Archivos
| Archivo | Cambio |
|---|---|
| `Assets/Editor/MainMenuSceneBuilder.cs` | Constante `COPYRIGHT_TEXT` delante de la versión, en el mismo TMP `Version`, y su comentario |
| `Assets/LumiKit/Scenes/01_MainMenu.unity` | La escribe `LumiKit/Escenas/Generar 01_MainMenu (LK-13)` |

## Contrato
- Una sola línea abajo a la derecha: `© 2026 Steven Muñoz · Pixel Coded Dragons · v` + `Application.version` leída al generar (LK-66). Mismo objeto, para el mismo estilo sin calcular anchos (decisión de Code).
- Glifos ©, ñ y · presentes en el atlas estático `Inter-Regular SDF.asset` (Unicode 169, 241, 183).

## Banco de pruebas
`01_MainMenu`, regenerada con su menú. Sin TestBench: es texto del menú.

## Criterios de aceptación
**Usuario.**
- [x] En `01_MainMenu` (editor y `.exe`), abajo a la derecha: "© 2026 Steven Muñoz · Pixel Coded Dragons · v1.0.0", con el estilo de antes, sin cuadros en ©, ñ ni ·.

## Fuera de alcance
- Pantalla de créditos y licencias en el menú: LK-25 (v1.1). Licencias de las fuentes: `Documentation/LEEME.md` (LK-27).
