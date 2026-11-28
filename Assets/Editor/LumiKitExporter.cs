using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LumiKit.Editor
{
    /// <summary>
    /// Exporta el pack a un .unitypackage (LK-27): sólo lo que hay bajo Assets/LumiKit, sin las escenas
    /// vacías ni las carpetas vacías. Procedimiento base: GDD §4.10.
    /// </summary>
    /// <remarks>
    /// Sin IncludeDependencies: en v0.1 metió todos los .cs del proyecto (Assets/Editor, TutorialInfo y
    /// _Development). En su lugar comprueba antes de exportar que nada del pack dependa de un asset de
    /// Assets/ que no viaja, y aborta si lo hay.
    /// No guarda nada: exporta lo que hay en disco. No sobrescribe: si el archivo existe, aborta.
    /// El nombre es LumiKit_v más Player Settings > Version (bundleVersion), como el GDD §4.10.
    /// </remarks>
    public static class LumiKitExporter
    {
        private const string ROOT = "Assets/LumiKit";
        private const string ASSETS_ROOT = "Assets";
        private const string TMP_ROOT = "Assets/TextMesh Pro";
        // Prefijo; la versión sale de Player Settings > Version al exportar (LK-27).
        private const string PACKAGE_PREFIX = "LumiKit_v";
        private const string OUTPUT_FOLDER = "Exports";
        private const int MAX_LISTED = 20;
        private const string LOG = "[LumiKit] ";

        // Escenas vacías: entran cuando tengan contenido. Rutas completas, nunca nombres sueltos.
        private static readonly string[] ExcludedPaths =
        {
            "Assets/LumiKit/Scenes/00_Splash.unity",
            "Assets/LumiKit/Scenes/03_Demo_3D.unity",
            "Assets/LumiKit/Scenes/04_Demo_VFX.unity",
        };

        // ── Menú ───────────────────────────────────────────────────────────────────────

        [MenuItem("LumiKit/Exportar paquete (LK-27)", false, 500)]
        public static void Export()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Abort("Sal de Play antes de exportar.");
                return;
            }

            if (EditorApplication.isCompiling || EditorApplication.isUpdating)
            {
                Abort("Unity está compilando o importando assets. Espera a que termine y vuelve a exportar.");
                return;
            }

            string projectRoot = Path.GetDirectoryName(Application.dataPath);

            // Misma fuente que la versión del menú (LK-66), que la graba al generar 01_MainMenu: si se
            // cambia Version sin regenerar la escena, el menú y el paquete no coinciden.
            string version = (PlayerSettings.bundleVersion ?? string.Empty).Trim();
            if (version.Length == 0 || version.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
            {
                Abort($"Player Settings > Version ('{PlayerSettings.bundleVersion}') está vacía o no vale para un nombre de archivo. " +
                      "No se exporta nada.");
                return;
            }

            string outputPath = Path.Combine(projectRoot, OUTPUT_FOLDER, PACKAGE_PREFIX + version + ".unitypackage");
            if (File.Exists(outputPath))
            {
                Abort($"Ya existe '{outputPath}' y no se ha tocado. Bórralo a mano, o cambia Player Settings > Version " +
                      "y regenera 01_MainMenu, para exportar otro.");
                return;
            }

            List<string> files = CollectFiles();
            if (files.Count == 0)
            {
                Abort($"No hay archivos bajo '{ROOT}'. No se exporta nada.");
                return;
            }

            if (!CheckDependencies(files))
            {
                return;
            }

            WarnUnsavedChanges();

            List<string> paths = AddFolders(files);

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
            AssetDatabase.ExportPackage(paths.ToArray(), outputPath, ExportPackageOptions.Default);

            if (!File.Exists(outputPath))
            {
                Abort($"Tras exportar no aparece '{outputPath}'.");
                return;
            }

            double megabytes = new FileInfo(outputPath).Length / (1024.0 * 1024.0);
            Debug.Log($"{LOG}Exportadas {paths.Count} rutas ({files.Count} archivos) a '{outputPath}', {megabytes:0.0} MB. " +
                      "Sin verificar la importación.");
        }

        // ── Pasos ──────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Archivos (no carpetas) bajo la raíz, menos los excluidos, en orden ordinal.
        /// </summary>
        private static List<string> CollectFiles()
        {
            HashSet<string> excluded = new HashSet<string>(ExcludedPaths);
            List<string> files = new List<string>();

            string[] all = AssetDatabase.GetAllAssetPaths();
            for (int i = 0; i < all.Length; i++)
            {
                string path = all[i];
                if (!IsUnder(path, ROOT) || AssetDatabase.IsValidFolder(path) || excluded.Contains(path))
                {
                    continue;
                }

                files.Add(path);
            }

            files.Sort(System.StringComparer.Ordinal);
            return files;
        }

        /// <summary>
        /// Falla si algún archivo del pack depende de un asset de Assets/ que no se exporta. Lo de
        /// Assets/TextMesh Pro sólo avisa: lo trae el comprador con TMP Essentials. Lo de fuera de
        /// Assets/ (Packages/, recursos internos) llega con sus paquetes y se ignora.
        /// </summary>
        private static bool CheckDependencies(List<string> files)
        {
            HashSet<string> exported = new HashSet<string>(files);
            List<string> outside = new List<string>();
            List<string> textMeshPro = new List<string>();

            string[] dependencies = AssetDatabase.GetDependencies(files.ToArray(), true);
            for (int i = 0; i < dependencies.Length; i++)
            {
                string path = dependencies[i];
                if (exported.Contains(path) || !IsUnder(path, ASSETS_ROOT))
                {
                    continue;
                }

                if (IsUnder(path, TMP_ROOT))
                {
                    textMeshPro.Add(path);
                }
                else
                {
                    outside.Add(path);
                }
            }

            if (outside.Count > 0)
            {
                outside.Sort(System.StringComparer.Ordinal);
                Abort($"{outside.Count} dependencias del pack no se exportarían (fuera de '{ROOT}' o excluidas). " +
                      $"No se exporta nada:{Format(outside)}");
                return false;
            }

            if (textMeshPro.Count > 0)
            {
                textMeshPro.Sort(System.StringComparer.Ordinal);
                Debug.LogWarning($"{LOG}{textMeshPro.Count} dependencias en '{TMP_ROOT}' no se exportan: " +
                                 $"el comprador importa TMP Essentials (LK-26).{Format(textMeshPro)}");
            }

            return true;
        }

        /// <summary>
        /// Sólo avisa: se exporta la versión del disco, no la del editor.
        /// </summary>
        private static void WarnUnsavedChanges()
        {
            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                Scene open = SceneManager.GetSceneAt(i);
                if (open.isDirty && IsUnder(open.path, ROOT))
                {
                    Debug.LogWarning($"{LOG}'{open.path}' tiene cambios sin guardar: se exporta la versión del disco.");
                }
            }

            PrefabStage stage = PrefabStageUtility.GetCurrentPrefabStage();
            if (stage != null && stage.scene.isDirty && IsUnder(stage.assetPath, ROOT))
            {
                Debug.LogWarning($"{LOG}'{stage.assetPath}' tiene cambios sin guardar en Prefab Mode: se exporta la versión del disco.");
            }
        }

        /// <summary>
        /// Los archivos más la raíz y cada carpeta que contenga alguno. Una carpeta sin archivos
        /// exportados (vacía o sólo con escenas excluidas) no entra.
        /// </summary>
        private static List<string> AddFolders(List<string> files)
        {
            HashSet<string> folders = new HashSet<string>();
            for (int i = 0; i < files.Count; i++)
            {
                // Al encontrar una carpeta ya añadida se para: sus padres ya están.
                string folder = ParentOf(files[i]);
                while (folder != null && IsUnder(folder, ROOT) && folders.Add(folder))
                {
                    folder = ParentOf(folder);
                }
            }

            List<string> paths = new List<string>(folders);
            paths.AddRange(files);
            paths.Sort(System.StringComparer.Ordinal);
            return paths;
        }

        // ── Utilidades ─────────────────────────────────────────────────────────────────

        /// <summary>
        /// La propia carpeta o algo dentro de ella. Nunca un prefijo suelto: "Assets/LumiKitX" no está bajo "Assets/LumiKit".
        /// </summary>
        private static bool IsUnder(string path, string folder)
        {
            return path == folder || path.StartsWith(folder + "/", System.StringComparison.Ordinal);
        }

        private static string ParentOf(string path)
        {
            int slash = path.LastIndexOf('/');
            return slash > 0 ? path.Substring(0, slash) : null;
        }

        private static string Format(List<string> paths)
        {
            int shown = Mathf.Min(paths.Count, MAX_LISTED);
            string list = "\n  " + string.Join("\n  ", paths.GetRange(0, shown));
            return paths.Count > shown ? $"{list}\n  … y {paths.Count - shown} más" : list;
        }

        /// <summary>
        /// Sólo consola, sin diálogo modal: el menú también lo lanza el verificador por Unity MCP,
        /// y un diálogo bloquearía el editor hasta que alguien lo cerrara.
        /// </summary>
        private static void Abort(string message)
        {
            Debug.LogError($"{LOG}{message}");
        }
    }
}
