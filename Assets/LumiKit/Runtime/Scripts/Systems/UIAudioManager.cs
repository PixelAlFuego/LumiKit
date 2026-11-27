using LumiKit.Utils;
using UnityEngine;
using UnityEngine.Audio;

namespace LumiKit.Systems
{
    /// <summary>Sonidos de interfaz que reproduce UIAudioManager (GDD §4.7).</summary>
    public enum UISound
    {
        Hover,
        Click,
        Select,
        // LK-17: cambio de escena. Al final: el aviso de clip nulo usa el índice como bit.
        Transition
    }

    /// <summary>Canal de volumen de los Ajustes (LK-18): un grupo de AMX_LumiKit cada uno.</summary>
    public enum AudioChannel
    {
        Music,
        // "Efectos" en el panel: el grupo UI, no los shaders.
        UI
    }

    /// <summary>
    /// Manager persistente del audio de interfaz (LK-23): los sonidos cortos por el grupo UI de
    /// AMX_LumiKit y la música en bucle por el grupo Music.
    /// </summary>
    /// <remarks>
    /// Las dos AudioSource, sus grupos y el clip de música los configura UIAudioBuilder en el
    /// prefab PRF_UIAudioManager. Aquí sólo se reproducen.
    /// Sobrevive al cambio de escena: el duplicado que traiga la escena nueva lo destruye la base
    /// y nunca llama a Play, así que la música ni se corta ni se reinicia. DontDestroyOnLoad exige
    /// que el objeto esté en la raíz de la escena.
    /// </remarks>
    [AddComponentMenu("LumiKit/UI Audio Manager")]
    [DisallowMultipleComponent]
    public class UIAudioManager : Singleton<UIAudioManager>
    {
        /// <summary>
        /// Separación mínima entre dos Hover, en segundos. Es el tope de duración del clip
        /// (spec LK-23): dos no se solapan y recorrer las opciones del enum no suena a ráfaga.
        /// </summary>
        private const float HOVER_MIN_INTERVAL = 0.15f;

        // LK-18: parámetros que el usuario expuso en AMX_LumiKit (volumen de cada grupo).
        private const string MUSIC_PARAMETER = "MusicVolume";
        private const string UI_PARAMETER = "UIVolume";

        private const string MUSIC_KEY = "LumiKit.Audio.Music";
        private const string UI_KEY = "LumiKit.Audio.UI";
        private const string MUTED_KEY = "LumiKit.Audio.Muted";

        // 20·log10(0,0001) = −80 dB: el mínimo del mixer.
        private const float MIN_DECIBELS = -80f;
        private const float MIN_LINEAR = 0.0001f;

        [Tooltip("Fuente de los sonidos cortos. Salida: grupo UI de AMX_LumiKit.")]
        [SerializeField] private AudioSource _sfxSource;

        [Tooltip("Fuente de la música, en bucle. Salida: grupo Music de AMX_LumiKit.")]
        [SerializeField] private AudioSource _musicSource;

        [SerializeField] private AudioClip _hoverClip;
        [SerializeField] private AudioClip _clickClip;
        [SerializeField] private AudioClip _selectClip;
        [SerializeField] private AudioClip _transitionClip;

        private float _lastHoverTime = float.NegativeInfinity;

        // Un bit por UISound: el aviso de clip nulo sale una sola vez por sonido.
        private int _warnedMissingClips;

        private bool _warnedMissingSource;

        // Volúmenes lineales 0-1 (LK-18). Se guardan aunque haya silencio: al quitarlo, vuelven.
        private float _musicVolume = 1f;
        private float _uiVolume = 1f;
        private bool _muted;
        private bool _warnedMixer;

        protected override void Awake()
        {
            base.Awake();
            if (Instance != this)
            {
                // La base ya destruyó este duplicado.
                return;
            }

            DontDestroyOnLoad(gameObject);
        }

        /// <summary>
        /// Volumen guardado y, después, la música (LK-18): así un silencio guardado no deja oír
        /// el arranque. En Start y no en Awake: no sé si el mixer acepta SetFloat antes (sin certeza).
        /// </summary>
        private void Start()
        {
            // El Destroy del duplicado es diferido: el guard evita que toque el mixer.
            if (Instance != this)
            {
                return;
            }

            LoadVolumes();
            ApplyVolumes();
            StartMusic();
        }

        /// <summary>Silencio de los dos grupos. Conserva los volúmenes: al quitarlo, vuelven.</summary>
        public bool Muted
        {
            get => _muted;
            set
            {
                _muted = value;
                PlayerPrefs.SetInt(MUTED_KEY, value ? 1 : 0);
                ApplyVolumes();
            }
        }

        /// <summary>Volumen lineal 0-1 del canal, el guardado; en silencio no baja a 0.</summary>
        public float GetVolume(AudioChannel channel)
        {
            return channel == AudioChannel.Music ? _musicVolume : _uiVolume;
        }

        /// <summary>Guarda el volumen lineal 0-1 del canal. En silencio, se guarda sin sonar.</summary>
        public void SetVolume(AudioChannel channel, float volume)
        {
            volume = Mathf.Clamp01(volume);
            if (channel == AudioChannel.Music)
            {
                _musicVolume = volume;
                PlayerPrefs.SetFloat(MUSIC_KEY, volume);
            }
            else
            {
                _uiVolume = volume;
                PlayerPrefs.SetFloat(UI_KEY, volume);
            }

            ApplyVolumes();
        }

        /// <summary>Reproduce un sonido de interfaz por el grupo UI.</summary>
        public void Play(UISound sound)
        {
            if (sound == UISound.Hover)
            {
                float now = Time.unscaledTime;
                if (now - _lastHoverTime < HOVER_MIN_INTERVAL)
                {
                    return;
                }

                _lastHoverTime = now;
            }

            if (_sfxSource == null)
            {
                if (!_warnedMissingSource)
                {
                    _warnedMissingSource = true;
                    Debug.LogWarning($"[LumiKit] UIAudioManager en '{name}' no tiene fuente de SFX. No suena nada.", this);
                }

                return;
            }

            AudioClip clip = GetClip(sound);
            if (clip == null)
            {
                int bit = 1 << (int)sound;
                if ((_warnedMissingClips & bit) == 0)
                {
                    _warnedMissingClips |= bit;
                    Debug.LogWarning($"[LumiKit] UIAudioManager en '{name}' no tiene clip para {sound}.", this);
                }

                return;
            }

            _sfxSource.PlayOneShot(clip);
        }

        private void StartMusic()
        {
            if (_musicSource == null || _musicSource.clip == null)
            {
                Debug.LogWarning($"[LumiKit] UIAudioManager en '{name}' no tiene música asignada. Sin música.", this);
                return;
            }

            if (!_musicSource.isPlaying)
            {
                _musicSource.Play();
            }
        }

        // ── Volumen (LK-18) ────────────────────────────────────────────────────────────

        private void LoadVolumes()
        {
            AudioMixer mixer = GetMixer();
            _musicVolume = LoadVolume(MUSIC_KEY, mixer, MUSIC_PARAMETER);
            _uiVolume = LoadVolume(UI_KEY, mixer, UI_PARAMETER);
            _muted = PlayerPrefs.GetInt(MUTED_KEY, 0) == 1;
        }

        /// <summary>Lo guardado; sin clave, lo que tenga el mixer (UI a −6 dB); sin mixer, 1.</summary>
        private static float LoadVolume(string key, AudioMixer mixer, string parameter)
        {
            if (PlayerPrefs.HasKey(key))
            {
                return Mathf.Clamp01(PlayerPrefs.GetFloat(key));
            }

            if (mixer != null && mixer.GetFloat(parameter, out float decibels))
            {
                return DecibelsToLinear(decibels);
            }

            return 1f;
        }

        private void ApplyVolumes()
        {
            AudioMixer mixer = GetMixer();
            bool applied = mixer != null;
            if (applied)
            {
                applied &= mixer.SetFloat(MUSIC_PARAMETER, _muted ? MIN_DECIBELS : LinearToDecibels(_musicVolume));
                applied &= mixer.SetFloat(UI_PARAMETER, _muted ? MIN_DECIBELS : LinearToDecibels(_uiVolume));
            }

            if (!applied && !_warnedMixer)
            {
                _warnedMixer = true;
                Debug.LogWarning(
                    $"[LumiKit] UIAudioManager en '{name}': sin mixer en sus fuentes o sin los parámetros " +
                    $"'{MUSIC_PARAMETER}' y '{UI_PARAMETER}' expuestos. Los Ajustes no cambian el volumen.",
                    this);
            }
        }

        /// <summary>El mixer de los grupos de las fuentes (AMX_LumiKit): sin campo propio.</summary>
        private AudioMixer GetMixer()
        {
            AudioSource source = _sfxSource != null && _sfxSource.outputAudioMixerGroup != null ? _sfxSource : _musicSource;
            if (source == null || source.outputAudioMixerGroup == null)
            {
                return null;
            }

            return source.outputAudioMixerGroup.audioMixer;
        }

        private static float LinearToDecibels(float volume)
        {
            return volume <= MIN_LINEAR ? MIN_DECIBELS : Mathf.Max(MIN_DECIBELS, 20f * Mathf.Log10(volume));
        }

        private static float DecibelsToLinear(float decibels)
        {
            return decibels <= MIN_DECIBELS ? 0f : Mathf.Clamp01(Mathf.Pow(10f, decibels / 20f));
        }

        private AudioClip GetClip(UISound sound)
        {
            switch (sound)
            {
                case UISound.Hover:
                    return _hoverClip;
                case UISound.Click:
                    return _clickClip;
                case UISound.Select:
                    return _selectClip;
                case UISound.Transition:
                    return _transitionClip;
                default:
                    return null;
            }
        }
    }
}
