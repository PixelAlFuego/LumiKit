using LumiKit.Demo;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LumiKit.UI
{
    /// <summary>
    /// Botón "Comparar" del pie del panel (LK-54, GDD línea 59): mientras se mantiene pulsado, el
    /// objeto seleccionado se ve sin efecto, igual que con TAB. Al soltar, o si el puntero sale
    /// del botón sin soltar, el efecto vuelve.
    /// </summary>
    /// <remarks>
    /// Va en la raíz del LumiButton: el raycast cae en su hijo Fill y el módulo de entrada sube a
    /// la raíz, donde ejecuta los handlers de todos sus componentes. La comparación la hace
    /// ComparisonToggle (Demo); este componente sólo le dice cuándo empieza y cuándo termina.
    /// Enter o Espacio con el foco aquí no comparan: no se puede mantener un Submit.
    /// </remarks>
    [AddComponentMenu("LumiKit/Comparison Button")]
    [DisallowMultipleComponent]
    public class ComparisonButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        [Tooltip("Comparación de la escena. Si se deja vacío, se busca al pulsar.")]
        [SerializeField] private ComparisonToggle _toggle;

        private Selectable _selectable;
        private bool _holding;
        private bool _warned;

        private void Awake()
        {
            _selectable = GetComponent<Selectable>();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left)
            {
                return;
            }

            if (_selectable != null && !_selectable.IsInteractable())
            {
                return;
            }

            ComparisonToggle toggle = FindToggle();
            if (toggle == null)
            {
                return;
            }

            toggle.BeginComparison();
            _holding = true;
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left)
            {
                Release();
            }
        }

        /// <summary>
        /// Salir sin soltar también termina; volver a entrar sin soltar no la reanuda.
        /// </summary>
        public void OnPointerExit(PointerEventData eventData)
        {
            Release();
        }

        /// <summary>El panel se oculta al deseleccionar: la comparación no se queda colgada.</summary>
        private void OnDisable()
        {
            Release();
        }

        private void Release()
        {
            if (!_holding)
            {
                return;
            }

            _holding = false;

            // Comparación de Unity: un toggle destruido cuenta como null.
            if (_toggle != null)
            {
                _toggle.EndComparison();
            }
        }

        /// <summary>
        /// El del campo o, si está vacío, el primero activo de la escena. Uno desactivado no se
        /// guarda: con dos, el segundo se apaga solo (LK-24) y el botón no haría nada.
        /// </summary>
        private ComparisonToggle FindToggle()
        {
            if (_toggle == null)
            {
                ComparisonToggle found = Object.FindFirstObjectByType<ComparisonToggle>();
                if (found != null && found.isActiveAndEnabled)
                {
                    _toggle = found;
                }
                else if (!_warned)
                {
                    _warned = true;
                    Debug.LogWarning(
                        $"[LumiKit] ComparisonButton en '{name}': no hay ningún ComparisonToggle activo en la escena.", this);
                }
            }

            return _toggle;
        }
    }
}
