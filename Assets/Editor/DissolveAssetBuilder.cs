using System.IO;
using LumiKit.Core;
using LumiKit.UI;
using UnityEditor;
using UnityEngine;

namespace LumiKit.Editor
{
    /// <summary>
    /// Generador de los assets del Dissolve 2D (LK-02): la textura de ruido, el material por defecto
    /// con el ruido fijo y su EffectDefinition. D-002: nada de esto se escribe a mano.
    /// </summary>
    /// <remarks>
    /// Aparte de EffectAssetBuilder, que está cerrado: repite sus cuatro utilidades con el mismo
    /// comportamiento (si el asset existe, lo actualiza en su sitio y conserva el GUID). Decidido por
    /// Code, anotado en STATE. El material lleva el ruido por SetTexture sobre el material temporal:
    /// un shader no puede apuntar a un asset por defecto. Es edición de un asset en el editor, no el
    /// MaterialPropertyBlock de runtime de D-001. Sin diálogos: el verificador lo lanza por Unity MCP.
    /// </remarks>
    public static class DissolveAssetBuilder
    {
        private const string LOG = "[LumiKit] ";

        private const string SHADER_PATH = "Assets/LumiKit/Shaders/2D/SH_Dissolve2D.shader";
        private const string MATERIAL_PATH = "Assets/LumiKit/Materials/2D/MAT_Dissolve2D_Default.mat";
        private const string DEFINITION_PATH = "Assets/LumiKit/Runtime/Data/Effects/EFF_Dissolve2D.asset";
        private const string NOISE_FOLDER = "Assets/LumiKit/Textures/Noise";
        private const string NOISE_PATH = NOISE_FOLDER + "/TEX_NoisePerlin_512.png";
        private const string NOISE_PROPERTY = "_NoiseTexture";

        // Perlin periódico: NOISE_OCTAVES octavas desde NOISE_BASE_CELLS celdas por lado, cada una con el
        // doble de celdas y NOISE_PERSISTENCE de la amplitud anterior. Se repite sin costura (Wrap
        // Repeat). Semilla fija: regenerar da los mismos bytes y git no ve cambios.
        private const int NOISE_SIZE = 512;
        private const int NOISE_BASE_CELLS = 8;
        private const int NOISE_OCTAVES = 4;
        private const float NOISE_PERSISTENCE = 0.5f;
        private const int NOISE_SEED = 2026;

        // ── Menú ───────────────────────────────────────────────────────────────────────

        [MenuItem("LumiKit/Efectos/Generar Dissolve 2D (LK-02)", false, 302)]
        public static void GenerateDissolve2D()
        {
            Shader shader = AssetDatabase.LoadAssetAtPath<Shader>(SHADER_PATH);
            if (shader == null)
            {
                Abort($"No existe '{SHADER_PATH}'. No se genera nada.");
                return;
            }

            if (shader.FindPropertyIndex(NOISE_PROPERTY) < 0)
            {
                Abort($"'{SHADER_PATH}' no declara '{NOISE_PROPERTY}'. No se genera nada.");
                return;
            }

            if (!AssetDatabase.IsValidFolder(NOISE_FOLDER))
            {
                Abort($"No existe '{NOISE_FOLDER}'. No se genera nada.");
                return;
            }

            if (!WriteNoise())
            {
                return;
            }

            // Sin el ruido, el material se quedaría con "gray": n = 0,5 en todo el sprite y, a 0,4, no
            // se disolvería nada sin ningún error a la vista.
            Texture2D noise = AssetDatabase.LoadAssetAtPath<Texture2D>(NOISE_PATH);
            if (noise == null)
            {
                Abort($"'{NOISE_PATH}' no se ha importado como textura. El material y el EFF no se tocan.");
                return;
            }

            bool materialCreated = CreateOrUpdateMaterial(shader, MATERIAL_PATH, noise);

            bool definitionCreated;
            EffectDefinition definition = LoadOrCreate(DEFINITION_PATH, out definitionCreated);
            SerializedObject serialized = new SerializedObject(definition);
            SetIdentity(
                serialized, shader,
                "Disolución 2D", "Dissolve 2D",
                "Disolución por ruido con borde de luz, a mano o en ciclo.",
                "Noise dissolve with a glowing edge, by hand or cycling.");

            SerializedProperty parameters = serialized.FindProperty("_parameters");
            parameters.arraySize = 5;
            SetParameter(
                parameters.GetArrayElementAtIndex(0), "Cantidad", "Amount", "_DissolveAmount",
                ParameterType.Float, 0f, 1f, 0.4f, Color.white, 0, new string[0]);
            SetParameter(
                parameters.GetArrayElementAtIndex(1), "Color del borde", "Edge color", "_EdgeColor",
                ParameterType.Color, 0f, 1f, 0f, LumiTheme.LumiCyan, 0, new string[0]);
            SetParameter(
                parameters.GetArrayElementAtIndex(2), "Grosor del borde", "Edge width", "_EdgeWidth",
                ParameterType.Float, 0f, 0.2f, 0.05f, Color.white, 0, new string[0]);
            SetParameter(
                parameters.GetArrayElementAtIndex(3), "Intensidad del borde", "Edge intensity", "_EdgeIntensity",
                ParameterType.Float, 0f, 2f, 1.5f, Color.white, 0, new string[0]);
            // Ciclo: la cantidad la mueve el shader con el tiempo y el slider no manda.
            SetParameter(
                parameters.GetArrayElementAtIndex(4), "Modo", "Mode", "_DissolveMode",
                ParameterType.Enum, 0f, 1f, 0f, Color.white, 0, new[] { "Manual", "Ciclo" });

            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(definition);
            AssetDatabase.SaveAssets();

            Debug.Log(
                $"{LOG}Dissolve 2D: '{NOISE_PATH}' escrito, '{MATERIAL_PATH}' {Verb(materialCreated)} y " +
                $"'{DEFINITION_PATH}' {Verb(definitionCreated)}. Sin verificar en el editor.");
        }

        // ── Ruido ──────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Escribe el PNG en su sitio (mismo archivo, mismo .meta: conserva el GUID) y le pone los
        /// ajustes de import. Gris en R, G y B con alfa opaco, por RGBA32 como SceneBackgroundBuilder.
        /// </summary>
        private static bool WriteNoise()
        {
            Color32[] pixels = Equalize(GenerateNoise());

            Texture2D texture = new Texture2D(NOISE_SIZE, NOISE_SIZE, TextureFormat.RGBA32, false);
            texture.SetPixels32(pixels);
            texture.Apply();
            byte[] png = texture.EncodeToPNG();
            Object.DestroyImmediate(texture);

            File.WriteAllBytes(NOISE_PATH, png);
            AssetDatabase.ImportAsset(NOISE_PATH, ImportAssetOptions.ForceUpdate);

            TextureImporter importer = AssetImporter.GetAtPath(NOISE_PATH) as TextureImporter;
            if (importer == null)
            {
                Abort($"Sin TextureImporter para '{NOISE_PATH}'. El PNG queda escrito sin sus ajustes.");
                return false;
            }

            // GDD línea 1131: Default, Wrap Repeat, compresión Normal Quality. sRGB apagado: es un dato
            // que el shader compara con la cantidad, no un color. Sin alfa: el shader no lo usa.
            importer.textureType = TextureImporterType.Default;
            importer.sRGBTexture = false;
            importer.alphaSource = TextureImporterAlphaSource.None;
            importer.mipmapEnabled = true;
            importer.wrapMode = TextureWrapMode.Repeat;
            importer.filterMode = FilterMode.Bilinear;
            importer.textureCompression = TextureImporterCompression.Compressed;
            importer.SaveAndReimport();
            return true;
        }

        /// <summary>Suma de octavas de Perlin periódico, sin normalizar: Equalize lo pasa a 0-255.</summary>
        private static float[] GenerateNoise()
        {
            System.Random random = new System.Random(NOISE_SEED);
            float[] values = new float[NOISE_SIZE * NOISE_SIZE];

            int cells = NOISE_BASE_CELLS;
            float amplitude = 1f;
            for (int octave = 0; octave < NOISE_OCTAVES; octave++)
            {
                Vector2[] gradients = RandomGradients(random, cells);
                // Desplazamiento propio de cada octava, en fracción de celda: sin él, junto a los nodos de
                // la rejilla gruesa todas las octavas se acercan a 0 a la vez y sale una malla regular
                // de puntos que se disuelven juntos. Desplazar no rompe la repetición.
                float offsetX = (float)random.NextDouble();
                float offsetY = (float)random.NextDouble();
                float cellsPerPixel = cells / (float)NOISE_SIZE;

                for (int y = 0; y < NOISE_SIZE; y++)
                {
                    for (int x = 0; x < NOISE_SIZE; x++)
                    {
                        float u = (x + 0.5f) * cellsPerPixel + offsetX;
                        float v = (y + 0.5f) * cellsPerPixel + offsetY;
                        values[y * NOISE_SIZE + x] += amplitude * Perlin(u, v, cells, gradients);
                    }
                }

                cells *= 2;
                amplitude *= NOISE_PERSISTENCE;
            }

            return values;
        }

        private static Vector2[] RandomGradients(System.Random random, int cells)
        {
            Vector2[] gradients = new Vector2[cells * cells];
            for (int i = 0; i < gradients.Length; i++)
            {
                float angle = (float)(random.NextDouble() * 2.0 * System.Math.PI);
                gradients[i] = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            }

            return gradients;
        }

        /// <summary>Perlin clásico en (u, v), en celdas. Los índices dan la vuelta cada `cells`.</summary>
        private static float Perlin(float u, float v, int cells, Vector2[] gradients)
        {
            int x0 = Mathf.FloorToInt(u);
            int y0 = Mathf.FloorToInt(v);
            float fx = u - x0;
            float fy = v - y0;

            int ix0 = Wrap(x0, cells);
            int ix1 = Wrap(x0 + 1, cells);
            int iy0 = Wrap(y0, cells);
            int iy1 = Wrap(y0 + 1, cells);

            float n00 = Vector2.Dot(gradients[iy0 * cells + ix0], new Vector2(fx, fy));
            float n10 = Vector2.Dot(gradients[iy0 * cells + ix1], new Vector2(fx - 1f, fy));
            float n01 = Vector2.Dot(gradients[iy1 * cells + ix0], new Vector2(fx, fy - 1f));
            float n11 = Vector2.Dot(gradients[iy1 * cells + ix1], new Vector2(fx - 1f, fy - 1f));

            float sx = Fade(fx);
            float sy = Fade(fy);
            return Mathf.Lerp(Mathf.Lerp(n00, n10, sx), Mathf.Lerp(n01, n11, sx), sy);
        }

        private static int Wrap(int index, int cells)
        {
            return ((index % cells) + cells) % cells;
        }

        // 6t⁵ − 15t⁴ + 10t³: sin saltos de pendiente en los bordes de celda.
        private static float Fade(float t)
        {
            return t * t * t * (t * (t * 6f - 15f) + 10f);
        }

        /// <summary>
        /// Ecualiza por rango: cada gris cubre la misma área, así que con la cantidad a 0,4 se disuelve
        /// el 40 % del sprite. Conserva las curvas de nivel: las formas de la disolución son las de Perlin.
        /// </summary>
        private static Color32[] Equalize(float[] values)
        {
            int count = values.Length;
            float[] keys = (float[])values.Clone();
            int[] order = new int[count];
            for (int i = 0; i < count; i++)
            {
                order[i] = i;
            }

            System.Array.Sort(keys, order);

            Color32[] pixels = new Color32[count];
            for (int rank = 0; rank < count; rank++)
            {
                byte gray = (byte)(rank * 256L / count);
                pixels[order[rank]] = new Color32(gray, gray, gray, 255);
            }

            return pixels;
        }

        // ── Utilidades (las de EffectAssetBuilder, más la textura del ruido) ─────────────

        /// <summary>
        /// Crea el material con los valores por defecto del shader y el ruido, o, si existe, le pone el
        /// shader y le devuelve esos valores copiándolos del temporal. Devuelve true si lo creó.
        /// </summary>
        private static bool CreateOrUpdateMaterial(Shader shader, string path, Texture2D noise)
        {
            Material fresh = new Material(shader);
            fresh.SetTexture(NOISE_PROPERTY, noise);
            Material existing = AssetDatabase.LoadAssetAtPath<Material>(path);

            if (existing == null)
            {
                AssetDatabase.CreateAsset(fresh, path);
                return true;
            }

            existing.shader = shader;
            existing.CopyPropertiesFromMaterial(fresh);
            Object.DestroyImmediate(fresh);
            EditorUtility.SetDirty(existing);
            return false;
        }

        private static EffectDefinition LoadOrCreate(string path, out bool created)
        {
            EffectDefinition definition = AssetDatabase.LoadAssetAtPath<EffectDefinition>(path);
            created = definition == null;
            if (created)
            {
                definition = ScriptableObject.CreateInstance<EffectDefinition>();
                AssetDatabase.CreateAsset(definition, path);
            }

            return definition;
        }

        private static void SetIdentity(
            SerializedObject serialized, Shader shader,
            string nameEs, string nameEn, string descriptionEs, string descriptionEn)
        {
            serialized.FindProperty("_displayNameEs").stringValue = nameEs;
            serialized.FindProperty("_displayNameEn").stringValue = nameEn;
            serialized.FindProperty("_descriptionEs").stringValue = descriptionEs;
            serialized.FindProperty("_descriptionEn").stringValue = descriptionEn;
            serialized.FindProperty("_shader").objectReferenceValue = shader;
        }

        /// <summary>
        /// Escribe todos los campos del parámetro, también los que su tipo no usa: al actualizar en
        /// su sitio no queda ningún valor viejo.
        /// </summary>
        private static void SetParameter(
            SerializedProperty parameter, string nameEs, string nameEn, string propertyName,
            ParameterType type, float min, float max, float defaultFloat, Color defaultColor,
            int defaultEnumIndex, string[] enumOptions)
        {
            parameter.FindPropertyRelative("_displayNameEs").stringValue = nameEs;
            parameter.FindPropertyRelative("_displayNameEn").stringValue = nameEn;
            parameter.FindPropertyRelative("_propertyName").stringValue = propertyName;
            parameter.FindPropertyRelative("_type").enumValueIndex = (int)type;
            parameter.FindPropertyRelative("_minValue").floatValue = min;
            parameter.FindPropertyRelative("_maxValue").floatValue = max;
            parameter.FindPropertyRelative("_defaultFloat").floatValue = defaultFloat;
            parameter.FindPropertyRelative("_defaultColor").colorValue = defaultColor;
            parameter.FindPropertyRelative("_defaultBool").boolValue = false;
            parameter.FindPropertyRelative("_defaultEnumIndex").intValue = defaultEnumIndex;

            SerializedProperty options = parameter.FindPropertyRelative("_enumOptions");
            options.arraySize = enumOptions.Length;
            for (int i = 0; i < enumOptions.Length; i++)
            {
                options.GetArrayElementAtIndex(i).stringValue = enumOptions[i];
            }
        }

        private static string Verb(bool created)
        {
            return created ? "creado" : "actualizado";
        }

        /// <summary>Sólo consola, sin diálogo modal: lo lanza también el verificador por Unity MCP.</summary>
        private static void Abort(string message)
        {
            Debug.LogError($"{LOG}{message}");
        }
    }
}
