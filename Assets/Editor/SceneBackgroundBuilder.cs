using System.Collections.Generic;
using System.IO;
using LumiKit.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace LumiKit.Editor
{
    /// <summary>
    /// Fondo de escena del GDD (línea 543, LK-66): sus dos texturas y su montaje, que usan
    /// MainMenuSceneBuilder y DemoSceneBuilder. D-002: las texturas salen de aquí, no se pintan.
    /// </summary>
    /// <remarks>
    /// Lienzo Screen Space - Camera y no Overlay: sigue a la cámara en paneo y zoom y se dibuja
    /// detrás de los sprites (por sortingOrder y por distancia). Sin raycaster y con raycastTarget
    /// apagado: no cuenta para IsPointerOverGameObject y no bloquea la selección ni el paneo.
    /// Desviación del GDD (línea 1134), aceptada por el usuario: el degradado sin compresión y la
    /// retícula de tipo Sprite, para repetirse con Image Tiled sin código de runtime.
    /// Sin diálogos: lo lanza también el verificador por Unity MCP.
    /// </remarks>
    public static class SceneBackgroundBuilder
    {
        private const string LOG = "[LumiKit] ";

        private const string TEXTURE_FOLDER = "Assets/LumiKit/Textures/Demo";
        private const string GRADIENT_PATH = TEXTURE_FOLDER + "/TEX_BackgroundGradient_1024.png";
        private const string GRID_PATH = TEXTURE_FOLDER + "/TEX_BackgroundGrid_64.png";
        private const int GRADIENT_HEIGHT = 1024;

        // El PPU del sprite y el Reference PPU del lienzo, iguales: así cada baldosa mide 64 unidades
        // de lienzo, 64 px a 1920×1080 (usuario, LK-66).
        private const float GRID_PIXELS_PER_UNIT = 100f;

        private const string ROOT_NAME = "SceneBackground";
        // Los sprites de la demo van al orden 0 y a 10 unidades de la cámara: los dos criterios de
        // orden de URP dejan el fondo detrás.
        private const int SORTING_ORDER = -1000;
        private const float PLANE_DISTANCE = 100f;

        // ── Menús ──────────────────────────────────────────────────────────────────────

        [MenuItem("LumiKit/UI/Generar texturas del fondo (LK-66)", false, 103)]
        public static void GenerateTextures()
        {
            if (!AssetDatabase.IsValidFolder(TEXTURE_FOLDER))
            {
                Abort($"No existe '{TEXTURE_FOLDER}'. No se ha tocado nada.");
                return;
            }

            if (!WriteGradient() || !WriteGrid())
            {
                return;
            }

            Debug.Log($"{LOG}Texturas del fondo escritas: '{GRADIENT_PATH}' y '{GRID_PATH}'. Sin verificar en el editor.");
        }

        // ── Para los dos generadores de escena ─────────────────────────────────────────

        /// <summary>Antes de abrir la escena: o están las dos texturas o no se toca nada.</summary>
        internal static void AddMissingAssets(List<string> missing)
        {
            if (AssetDatabase.LoadAssetAtPath<Texture2D>(GRADIENT_PATH) == null)
            {
                missing.Add(GRADIENT_PATH);
            }

            if (AssetDatabase.LoadAssetAtPath<Sprite>(GRID_PATH) == null)
            {
                missing.Add($"{GRID_PATH} (como Sprite)");
            }
        }

        /// <summary>
        /// Raíz SceneBackground con el degradado y la retícula a pantalla completa. Sin cámara no se
        /// monta: el lienzo se portaría como Overlay y taparía la escena. IsMounted lo informa.
        /// </summary>
        internal static void Mount(Camera camera)
        {
            if (camera == null)
            {
                Abort("Sin cámara en la escena: el fondo no se monta.");
                return;
            }

            GameObject root = CreateUIObject(ROOT_NAME, null);
            Canvas canvas = root.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = camera;
            canvas.planeDistance = PLANE_DISTANCE;
            canvas.sortingOrder = SORTING_ORDER;

            // D-007, como UI_Root: 1920×1080 con match = height.
            CanvasScaler scaler = root.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(LumiTheme.REFERENCE_WIDTH, LumiTheme.REFERENCE_HEIGHT);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 1f;
            scaler.referencePixelsPerUnit = GRID_PIXELS_PER_UNIT;
            // Sin GraphicRaycaster, a propósito: nada de este lienzo recibe el puntero.

            RawImage gradient = CreateUIObject("Gradient", root.transform).AddComponent<RawImage>();
            gradient.texture = AssetDatabase.LoadAssetAtPath<Texture2D>(GRADIENT_PATH);
            gradient.color = Color.white;
            gradient.raycastTarget = false;
            Stretch(gradient.rectTransform);

            Image grid = CreateUIObject("Grid", root.transform).AddComponent<Image>();
            grid.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(GRID_PATH);
            grid.type = Image.Type.Tiled;
            grid.pixelsPerUnitMultiplier = 1f;
            // La textura es una máscara blanca: el color y el 20 % los pone LumiTheme.
            grid.color = LumiTheme.BackgroundGrid;
            grid.raycastTarget = false;
            Stretch(grid.rectTransform);
        }

        /// <summary>
        /// Lo que tiene que dejar Mount en la escena activa: lienzo Screen Space - Camera con cámara,
        /// sin raycaster y sin ningún gráfico que reciba el puntero. Por raíz y no por GameObject.Find.
        /// </summary>
        internal static bool IsMounted()
        {
            GameObject[] roots = SceneManager.GetActiveScene().GetRootGameObjects();
            for (int i = 0; i < roots.Length; i++)
            {
                if (roots[i].name != ROOT_NAME)
                {
                    continue;
                }

                Canvas canvas = roots[i].GetComponent<Canvas>();
                if (canvas == null || canvas.renderMode != RenderMode.ScreenSpaceCamera || canvas.worldCamera == null)
                {
                    return false;
                }

                if (roots[i].GetComponentsInChildren<BaseRaycaster>(true).Length > 0)
                {
                    return false;
                }

                Graphic[] graphics = roots[i].GetComponentsInChildren<Graphic>(true);
                if (graphics.Length != 2)
                {
                    return false;
                }

                for (int g = 0; g < graphics.Length; g++)
                {
                    if (graphics[g].raycastTarget)
                    {
                        return false;
                    }
                }

                return true;
            }

            return false;
        }

        // ── Texturas ───────────────────────────────────────────────────────────────────

        private static bool WriteGradient()
        {
            Color32[] pixels = new Color32[GRADIENT_HEIGHT];
            for (int y = 0; y < GRADIENT_HEIGHT; y++)
            {
                // Texture2D cuenta las filas desde abajo: y = 0 es Bottom y la última fila, Top.
                float t = y / (float)(GRADIENT_HEIGHT - 1);
                pixels[y] = Color.Lerp(LumiTheme.BackgroundBottom, LumiTheme.BackgroundTop, t);
            }

            WritePng(GRADIENT_PATH, 1, GRADIENT_HEIGHT, pixels);
            TextureImporter importer = GetImporter(GRADIENT_PATH);
            if (importer == null)
            {
                return false;
            }

            importer.textureType = TextureImporterType.Default;
            importer.sRGBTexture = true;
            importer.mipmapEnabled = false;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.filterMode = FilterMode.Bilinear;
            // Sin compresión (desviación del GDD): comprimido, un degradado tan oscuro sale a escalones.
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
            return true;
        }

        private static bool WriteGrid()
        {
            int size = LumiTheme.BACKGROUND_GRID_SPACING;
            Color32 line = Color.white;
            Color32 empty = line;
            empty.a = 0;

            // Línea de 1 px en la fila y la columna 0: al repetirse, una cada 64 px.
            Color32[] pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    pixels[y * size + x] = x == 0 || y == 0 ? line : empty;
                }
            }

            WritePng(GRID_PATH, size, size, pixels);
            TextureImporter importer = GetImporter(GRID_PATH);
            if (importer == null)
            {
                return false;
            }

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = GRID_PIXELS_PER_UNIT;
            importer.sRGBTexture = true;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.wrapMode = TextureWrapMode.Repeat;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;

            // Full Rect, que Image Tiled necesita, sólo está en TextureImporterSettings. Se lee
            // después de las propiedades: SetTextureSettings escribe todos los ajustes a la vez.
            TextureImporterSettings settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            importer.SetTextureSettings(settings);
            importer.SaveAndReimport();
            return true;
        }

        private static void WritePng(string path, int width, int height, Color32[] pixels)
        {
            // RGBA32: así EncodeToPNG guarda el alfa de la retícula.
            Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            texture.SetPixels32(pixels);
            texture.Apply();
            byte[] png = texture.EncodeToPNG();
            Object.DestroyImmediate(texture);

            // Mismo archivo, mismo .meta: reescribirlo conserva el GUID.
            File.WriteAllBytes(path, png);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        }

        private static TextureImporter GetImporter(string path)
        {
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null)
            {
                Abort($"Sin TextureImporter para '{path}'. El PNG queda escrito sin sus ajustes.");
            }

            return importer;
        }

        // ── Utilidades ─────────────────────────────────────────────────────────────────

        private static GameObject CreateUIObject(string name, Transform parent)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));

            int uiLayer = LayerMask.NameToLayer("UI");
            if (uiLayer >= 0)
            {
                go.layer = uiLayer;
            }

            if (parent != null)
            {
                go.transform.SetParent(parent, false);
            }

            return go;
        }

        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        /// <summary>Sólo consola, sin diálogo modal: lo lanza también el verificador por Unity MCP.</summary>
        private static void Abort(string message)
        {
            Debug.LogError($"{LOG}{message}");
        }
    }
}
