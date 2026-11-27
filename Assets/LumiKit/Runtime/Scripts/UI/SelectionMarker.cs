using LumiKit.Core;
using LumiKit.Demo;
using UnityEngine;

namespace LumiKit.UI
{
    /// <summary>
    /// Marca de selección (LK-67): cuatro esquinas en L alrededor del objeto seleccionado, ceñidas
    /// a su Collider2D y no a su sprite, que lleva margen transparente.
    /// </summary>
    /// <remarks>
    /// Interfaz en pantalla y no en el mundo: grosor y brazo están en px del lienzo y no cambian
    /// con el zoom. Se recoloca en LateUpdate, después del paneo y el zoom de DemoCameraController
    /// (Update). Escucha OnSelectionChanged como ParameterPanelUI; ObjectSelector no la conoce.
    /// No es un contorno: chocaría con el Outline de la runa (fila 19 de LK-60). Sus Image no
    /// reciben rayos: nunca bloquea un clic. La monta DemoSceneBuilder.
    /// </remarks>
    [AddComponentMenu("LumiKit/Selection Marker")]
    [DisallowMultipleComponent]
    public class SelectionMarker : MonoBehaviour
    {
        [Header("Fuente de la selección")]
        [SerializeField] private ObjectSelector _selector;

        [Tooltip("Cámara de la escena. Si se deja vacío, se usa Camera.main.")]
        [SerializeField] private Camera _camera;

        [Header("Jerarquía")]
        [Tooltip("Marco con las cuatro esquinas, hijo de este objeto. Se apaga sin selección.")]
        [SerializeField] private RectTransform _frame;

        private Collider2D _target;
        private Canvas _canvas;

        private void OnEnable()
        {
            if (_selector == null || _frame == null || _frame == transform)
            {
                Debug.LogWarning(
                    $"[LumiKit] SelectionMarker en '{name}' sin ObjectSelector o sin un marco hijo. Se desactiva.", this);
                enabled = false;
                return;
            }

            // Comparación de Unity: un campo serializado vacío no es null para ??.
            if (_camera == null)
            {
                _camera = Camera.main;
            }

            _canvas = GetComponentInParent<Canvas>();
            _selector.OnSelectionChanged += HandleSelectionChanged;

            // El evento sólo se dispara al cambiar: el estado inicial se lee aquí.
            HandleSelectionChanged(_selector.Selected);
        }

        private void OnDisable()
        {
            // enabled = false dentro de OnEnable también llega aquí: puede faltar cualquiera.
            if (_selector != null)
            {
                _selector.OnSelectionChanged -= HandleSelectionChanged;
            }

            _target = null;
            if (_frame != null && _frame != transform)
            {
                ShowFrame(false);
            }
        }

        private void HandleSelectionChanged(EffectController selected)
        {
            _target = selected != null ? selected.GetComponent<Collider2D>() : null;
            UpdateFrame();
        }

        private void LateUpdate()
        {
            UpdateFrame();
        }

        /// <summary>
        /// Lleva el marco a la caja del collider en pantalla, más el margen por cada lado. Sin
        /// objeto (o destruido), sin collider o sin cámara, el marco se apaga.
        /// </summary>
        private void UpdateFrame()
        {
            // Comparación de Unity: un objeto destruido cuenta como null.
            if (_target == null || _camera == null)
            {
                ShowFrame(false);
                return;
            }

            RectTransform parent = (RectTransform)_frame.parent;
            Bounds bounds = _target.bounds;
            if (!ToLocal(parent, bounds.min, out Vector2 min) || !ToLocal(parent, bounds.max, out Vector2 max))
            {
                ShowFrame(false);
                return;
            }

            float margin = 2f * LumiTheme.SELECTION_MARKER_MARGIN;
            _frame.localPosition = (min + max) * 0.5f;
            _frame.sizeDelta = new Vector2(Mathf.Abs(max.x - min.x) + margin, Mathf.Abs(max.y - min.y) + margin);
            ShowFrame(true);
        }

        /// <summary>
        /// Punto del mundo a coordenadas locales del rect. Con el lienzo en Overlay la cámara de la
        /// UI es null; en los otros modos, la del lienzo.
        /// </summary>
        private bool ToLocal(RectTransform rect, Vector3 world, out Vector2 local)
        {
            Camera uiCamera = _canvas != null && _canvas.renderMode != RenderMode.ScreenSpaceOverlay
                ? _canvas.worldCamera
                : null;
            Vector3 screen = _camera.WorldToScreenPoint(world);
            return RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, screen, uiCamera, out local);
        }

        private void ShowFrame(bool visible)
        {
            if (_frame.gameObject.activeSelf != visible)
            {
                _frame.gameObject.SetActive(visible);
            }
        }
    }
}
