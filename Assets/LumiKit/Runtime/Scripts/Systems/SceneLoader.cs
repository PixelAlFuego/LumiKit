#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
#endif
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LumiKit.Systems
{
    /// <summary>
    /// Carga de escenas por nombre, asíncrona, con el sonido de transición (LK-17). También cierra
    /// la aplicación. Estática: la llama cualquier botón sin buscar un objeto en la escena.
    /// </summary>
    /// <remarks>
    /// El sonido va por UIAudioManager, que sobrevive al cambio de escena: no se corta al cargar.
    /// Sin pantalla de carga ni GameStateManager del GDD (§4.4): fuera del MVP.
    /// </remarks>
    public static class SceneLoader
    {
        private static bool _isLoading;

        /// <summary>True mientras hay una carga en curso; otra petición se ignora.</summary>
        public static bool IsLoading => _isLoading;

        /// <summary>
        /// Con el recargado de dominio desactivado, los estáticos sobreviven entre dos Play.
        /// </summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _isLoading = false;
        }

        /// <summary>
        /// Carga la escena en modo Single. Devuelve false si no la carga: otra carga en curso o
        /// escena fuera de la lista del build. En el editor, una escena fuera de la lista se busca
        /// en el proyecto y se carga con un aviso (ensayo de LK-27, usuario, 2026-11-28).
        /// </summary>
        public static bool Load(string sceneName)
        {
            if (_isLoading)
            {
                return false;
            }

            if (string.IsNullOrEmpty(sceneName))
            {
                Debug.LogError(
                    $"[LumiKit] La escena '{sceneName}' no está en la lista del build (Build Profiles). No se carga.");
                return false;
            }

            AsyncOperation operation;
            if (Application.CanStreamedLevelBeLoaded(sceneName))
            {
                operation = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
            }
            else
            {
#if UNITY_EDITOR
                operation = LoadOutsideBuildList(sceneName);
                if (operation == null)
                {
                    return false;
                }
#else
                Debug.LogError(
                    $"[LumiKit] La escena '{sceneName}' no está en la lista del build (Build Profiles). No se carga.");
                return false;
#endif
            }

            if (operation == null)
            {
                Debug.LogError($"[LumiKit] No se pudo empezar a cargar '{sceneName}'.");
                return false;
            }

            _isLoading = true;
            operation.completed += OnLoadCompleted;

            if (UIAudioManager.HasInstance)
            {
                UIAudioManager.Instance.Play(UISound.Transition);
            }

            return true;
        }

        /// <summary>
        /// Cierra la aplicación. En el editor Application.Quit no hace nada: se prueba en el build.
        /// </summary>
        public static void Quit()
        {
            Application.Quit();
        }

        private static void OnLoadCompleted(AsyncOperation operation)
        {
            _isLoading = false;
        }

#if UNITY_EDITOR
        /// <summary>
        /// Sólo editor: busca la escena en el proyecto por su nombre exacto y la carga aunque no esté
        /// en la lista del build. Nombres de UnityEditor completos y sin using: excepción a
        /// CONVENTIONS autorizada por el usuario sólo aquí (2026-11-28). En el player no existe.
        /// </summary>
        private static AsyncOperation LoadOutsideBuildList(string sceneName)
        {
            List<string> paths = new List<string>();
            string[] guids = UnityEditor.AssetDatabase.FindAssets("t:Scene " + sceneName);
            for (int i = 0; i < guids.Length; i++)
            {
                string path = UnityEditor.AssetDatabase.GUIDToAssetPath(guids[i]);
                if (string.Equals(Path.GetFileNameWithoutExtension(path), sceneName, StringComparison.Ordinal))
                {
                    paths.Add(path);
                }
            }

            if (paths.Count != 1)
            {
                Debug.LogError(paths.Count == 0
                    ? $"[LumiKit] La escena '{sceneName}' no está en la lista del build ni en el proyecto. No se carga."
                    : $"[LumiKit] Hay {paths.Count} escenas '{sceneName}' en el proyecto: {string.Join(", ", paths)}. " +
                      "Añade la buena a Build Profiles > Scene List. No se carga.");
                return null;
            }

            Debug.LogWarning(
                $"[LumiKit] La escena '{sceneName}' no está en Build Profiles > Scene List: se carga desde '{paths[0]}' " +
                "sólo en el editor. Añádela a la lista: en el build no cargará.");
            return UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(
                paths[0], new LoadSceneParameters(LoadSceneMode.Single));
        }
#endif
    }
}
