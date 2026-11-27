using LumiKit.Demo;
using LumiKit.Utils;
using UnityEngine;
using UnityEngine.InputSystem;

namespace LumiKit.UI
{
    /// <summary>
    /// Indicador de controles (LK-54, GDD línea 137): visible al entrar, se desvanece a los 10 s
    /// y la tecla H lo trae o lo quita, con el mismo fundido.
    /// </summary>
    /// <remarks>
    /// Tras la primera H, la cuenta atrás ya no lo oculta: lo que se ve lo decide H. H calla
    /// escribiendo en un campo de texto (LK-52) y con un panel modal abierto (LK-65), igual que TAB.
    /// Input leído de Keyboard.current (D-006). Tiempo sin escalar: el fundido no se para con
    /// Time.timeScale a 0. El CanvasGroup no bloquea rayos: el texto no tapa la escena.
    /// </remarks>
    [AddComponentMenu("LumiKit/Controls Indicator")]
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CanvasGroup))]
    public class ControlsIndicator : MonoBehaviour
    {
        // GDD línea 137: se desvanece a los 10 segundos.
        private const float HIDE_AFTER_SECONDS = 10f;

        private CanvasGroup _group;
        private float _hideCountdown;
        private bool _visible;

        private void Awake()
        {
            _group = GetComponent<CanvasGroup>();
            _group.interactable = false;
            _group.blocksRaycasts = false;
        }

        private void OnEnable()
        {
            _visible = true;
            _hideCountdown = HIDE_AFTER_SECONDS;
            _group.alpha = 1f;
        }

        private void Update()
        {
            if (WasTogglePressed())
            {
                _visible = !_visible;
                _hideCountdown = 0f;
            }
            else if (_hideCountdown > 0f)
            {
                _hideCountdown -= Time.unscaledDeltaTime;
                if (_hideCountdown <= 0f)
                {
                    _visible = false;
                }
            }

            // Lineal, como el fundido de LumiButton: de 0 a 1 en TRANSITION_SECONDS.
            float target = _visible ? 1f : 0f;
            _group.alpha = Mathf.MoveTowards(
                _group.alpha, target, Time.unscaledDeltaTime / LumiTheme.TRANSITION_SECONDS);
        }

        private static bool WasTogglePressed()
        {
            Keyboard keyboard = Keyboard.current;
            return keyboard != null && keyboard.hKey.wasPressedThisFrame &&
                   !TextInputFocus.IsTyping && !ModalPanel.IsAnyOpen;
        }
    }
}
