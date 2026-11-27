using LumiKit.Core;
using LumiKit.Utils;
using UnityEditor;
using UnityEngine;

namespace LumiKit.Editor
{
    /// <summary>
    /// Prueba de LK-53, sólo en Play sobre 02_Demo_2D: pone el brillo del cristal a una intensidad,
    /// sin pulso, y acerca la cámara, para comparar capturas antes y después del cambio del shader.
    /// </summary>
    /// <remarks>
    /// Todo por MaterialPropertyBlock: ningún .mat ni el EFF_ cambian (D-001), y Stop lo deshace.
    /// Hasta el máximo del EFF (2) pasa por EffectController.SetFloat, que acota al rango; por
    /// encima, la prueba temporal a 5 que pidió el usuario escribe el bloque del renderer después
    /// del controller, con MaterialPropertyHelper. Sin diálogos: lo lanza el verificador por MCP.
    /// Assets/Editor no se exporta: no es parte del pack.
    /// </remarks>
    public static class GlowProbe
    {
        private const string LOG = "[LumiKit] ";
        private const string GLOW_DEFINITION_NAME = "EFF_Glow2D";
        private const string INTENSITY_PROPERTY = "_GlowIntensity";
        private const string PULSE_PROPERTY = "_PulseEnabled";
        // El zoom más cercano de la demo (MIN_CAMERA_SIZE de DemoSceneBuilder).
        private const float CLOSE_CAMERA_SIZE = 1.5f;

        [MenuItem("LumiKit/Pruebas/Brillo del cristal a 1 (LK-53)", false, 600)]
        private static void ApplyOne()
        {
            Apply(1f);
        }

        [MenuItem("LumiKit/Pruebas/Brillo del cristal a 2 (LK-53)", false, 601)]
        private static void ApplyTwo()
        {
            Apply(2f);
        }

        [MenuItem("LumiKit/Pruebas/Brillo del cristal a 5 (LK-53)", false, 602)]
        private static void ApplyFive()
        {
            Apply(5f);
        }

        private static void Apply(float intensity)
        {
            if (!EditorApplication.isPlaying)
            {
                Debug.LogError($"{LOG}La prueba de LK-53 sólo funciona en Play, con 02_Demo_2D.");
                return;
            }

            EffectController glow = FindGlow();
            if (glow == null)
            {
                Debug.LogError($"{LOG}No hay ningún objeto con {GLOW_DEFINITION_NAME} en la escena.");
                return;
            }

            glow.SetBool(PULSE_PROPERTY, false);
            glow.SetFloat(INTENSITY_PROPERTY, intensity);

            // Por encima del rango del EFF, el controller lo acota: se escribe después en el bloque.
            if (intensity > glow.GetFloat(INTENSITY_PROPERTY))
            {
                Renderer renderer = glow.GetComponent<Renderer>();
                MaterialPropertyBlock block = new MaterialPropertyBlock();
                renderer.GetPropertyBlock(block);
                MaterialPropertyHelper.SetFloat(block, Shader.PropertyToID(INTENSITY_PROPERTY), intensity);
                MaterialPropertyHelper.Apply(renderer, block);
            }

            Camera camera = Camera.main;
            if (camera != null)
            {
                Vector3 target = glow.transform.position;
                camera.transform.position = new Vector3(target.x, target.y, camera.transform.position.z);
                camera.orthographicSize = CLOSE_CAMERA_SIZE;
            }

            Debug.Log($"{LOG}LK-53: brillo del cristal a {intensity}, sin pulso, cámara a Size {CLOSE_CAMERA_SIZE}.");
        }

        private static EffectController FindGlow()
        {
            EffectController[] controllers = Object.FindObjectsByType<EffectController>(FindObjectsSortMode.None);
            for (int i = 0; i < controllers.Length; i++)
            {
                EffectDefinition definition = controllers[i].Definition;
                if (definition != null && definition.name == GLOW_DEFINITION_NAME)
                {
                    return controllers[i];
                }
            }

            return null;
        }
    }
}
