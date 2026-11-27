using UnityEngine;

namespace LumiKit.Demo
{
    /// <summary>
    /// Marca un panel modal (LK-65): mientras haya alguno activo, la cámara, la selección y la
    /// comparación con TAB de la demo no escuchan.
    /// </summary>
    /// <remarks>
    /// En Demo y no en UI ni en Systems: lo leen DemoCameraController, ObjectSelector y
    /// ComparisonToggle, y Demo no puede depender de las capas de encima. No conoce el panel:
    /// sólo cuenta cuántos objetos con este componente están activos. En la demo lo añade
    /// DemoSceneBuilder a la instancia de PRF_SettingsPanel.
    /// </remarks>
    [AddComponentMenu("LumiKit/Modal Panel")]
    [DisallowMultipleComponent]
    public class ModalPanel : MonoBehaviour
    {
        private static int _openCount;

        /// <summary>True mientras haya al menos un ModalPanel activo en la jerarquía.</summary>
        public static bool IsAnyOpen => _openCount > 0;

        /// <summary>
        /// A cero al arrancar el runtime: sin recarga de dominio (Enter Play Mode Options), el
        /// estático conservaría la cuenta del Play anterior.
        /// </summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetCount()
        {
            _openCount = 0;
        }

        private void OnEnable()
        {
            _openCount++;
        }

        // También al destruirse o al descargar la escena: Unity llama antes a OnDisable.
        private void OnDisable()
        {
            _openCount = Mathf.Max(0, _openCount - 1);
        }
    }
}
