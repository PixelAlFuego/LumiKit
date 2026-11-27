using LumiKit.UI;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LumiKit.Systems
{
    /// <summary>
    /// Panel de Ajustes de audio (LK-18): une sus dos sliders y sus dos botones con
    /// UIAudioManager, que guarda y aplica el volumen.
    /// </summary>
    /// <remarks>
    /// Componente propio porque los widgets del panel de parámetros están atados a un
    /// EffectController, y el manager vive en DontDestroyOnLoad: la escena no puede guardar
    /// una referencia a él, así que se busca al abrir. Lo abre una entrada OpenPanel de
    /// SceneMenu; "Cerrar" lo desactiva y devuelve la selección a quien lo abrió.
    /// En Systems, como SceneMenu: conoce LumiButton (UI) y UIAudioManager.
    /// </remarks>
    [AddComponentMenu("LumiKit/Audio Settings Panel")]
    [DisallowMultipleComponent]
    public class AudioSettingsPanel : MonoBehaviour
    {
        private const string MUTE_TEXT = "Silenciar";
        private const string UNMUTE_TEXT = "Quitar silencio";

        [SerializeField] private Slider _musicSlider;

        [Tooltip("Volumen del grupo UI de AMX_LumiKit: \"Efectos\" en el panel.")]
        [SerializeField] private Slider _uiSlider;

        [SerializeField] private LumiButton _muteButton;

        [Tooltip("Texto del botón de silencio: cambia entre Silenciar y Quitar silencio.")]
        [SerializeField] private TMP_Text _muteLabel;

        [SerializeField] private LumiButton _closeButton;

        private GameObject _returnSelection;
        private bool _warnedMissingManager;

        // Listeners en Awake, una sola vez: en OnEnable se sumarían en cada apertura.
        private void Awake()
        {
            if (_musicSlider != null)
            {
                _musicSlider.onValueChanged.AddListener(value => SetVolume(AudioChannel.Music, value));
            }

            if (_uiSlider != null)
            {
                _uiSlider.onValueChanged.AddListener(value => SetVolume(AudioChannel.UI, value));
            }

            if (_muteButton != null)
            {
                _muteButton.onClick.AddListener(ToggleMute);
            }

            if (_closeButton != null)
            {
                _closeButton.onClick.AddListener(Close);
            }
        }

        private void OnEnable()
        {
            EventSystem eventSystem = EventSystem.current;
            _returnSelection = eventSystem != null ? eventSystem.currentSelectedGameObject : null;

            Refresh();

            // Foco dentro del panel: si se quedara en "Ajustes", Enter llegaría a los botones de detrás.
            if (eventSystem != null)
            {
                Selectable first = _musicSlider != null && _musicSlider.interactable ? _musicSlider : _closeButton;
                eventSystem.SetSelectedGameObject(first != null ? first.gameObject : null);
            }
        }

        /// <summary>Guarda las preferencias, se oculta y devuelve la selección a quien lo abrió.</summary>
        public void Close()
        {
            PlayerPrefs.Save();
            gameObject.SetActive(false);

            EventSystem eventSystem = EventSystem.current;
            if (eventSystem != null && _returnSelection != null && _returnSelection.activeInHierarchy)
            {
                eventSystem.SetSelectedGameObject(_returnSelection);
            }
        }

        /// <summary>Pinta los valores del manager sin escribir claves: abrir no guarda nada.</summary>
        private void Refresh()
        {
            bool hasManager = UIAudioManager.HasInstance;
            if (!hasManager && !_warnedMissingManager)
            {
                _warnedMissingManager = true;
                Debug.LogWarning($"[LumiKit] AudioSettingsPanel en '{name}': no hay UIAudioManager en la escena. Ajustes desactivados.", this);
            }

            SetInteractable(_musicSlider, hasManager);
            SetInteractable(_uiSlider, hasManager);
            SetInteractable(_muteButton, hasManager);

            if (!hasManager)
            {
                return;
            }

            UIAudioManager manager = UIAudioManager.Instance;
            if (_musicSlider != null)
            {
                _musicSlider.SetValueWithoutNotify(manager.GetVolume(AudioChannel.Music));
            }

            if (_uiSlider != null)
            {
                _uiSlider.SetValueWithoutNotify(manager.GetVolume(AudioChannel.UI));
            }

            RefreshMuteLabel(manager.Muted);
        }

        private static void SetVolume(AudioChannel channel, float value)
        {
            if (UIAudioManager.HasInstance)
            {
                UIAudioManager.Instance.SetVolume(channel, value);
            }
        }

        private void ToggleMute()
        {
            if (!UIAudioManager.HasInstance)
            {
                return;
            }

            UIAudioManager manager = UIAudioManager.Instance;
            manager.Muted = !manager.Muted;
            RefreshMuteLabel(manager.Muted);
        }

        private void RefreshMuteLabel(bool muted)
        {
            if (_muteLabel != null)
            {
                _muteLabel.text = muted ? UNMUTE_TEXT : MUTE_TEXT;
            }
        }

        private static void SetInteractable(Selectable selectable, bool interactable)
        {
            if (selectable != null)
            {
                selectable.interactable = interactable;
            }
        }
    }
}
