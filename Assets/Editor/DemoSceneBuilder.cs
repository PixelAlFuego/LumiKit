using System.Collections.Generic;
using LumiKit.Core;
using LumiKit.Demo;
using LumiKit.Systems;
using LumiKit.UI;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace LumiKit.Editor
{
    /// <summary>
    /// Generador de la escena 02_Demo_2D (LK-14): la que se enseña y con la que arranca el build.
    /// D-002: la escena no se monta a mano, sale de aquí.
    /// </summary>
    /// <remarks>
    /// Regenera desde cero: abre la escena, destruye sus raíces y la reconstruye, así que lo hecho a
    /// mano en ella se pierde. Única excepción a "las escenas las guarda el usuario": ésta la guarda
    /// el propio generador (D-013). Sin diálogos: el verificador lo lanza por Unity MCP.
    /// El HUD y el audio no se duplican aquí: los montan ParameterPanelBuilder y UIAudioBuilder.
    /// El botón "Menú" sale de MainMenuSceneBuilder.BuildSceneMenu (LK-13).
    /// LK-65: la barra superior ("Menú", la zona y "Ajustes"), PRF_SettingsPanel con ModalPanel y el
    /// panel de parámetros bajo la barra. Sólo en esta escena: el menú principal no lleva barra.
    /// </remarks>
    public static class DemoSceneBuilder
    {
        private const string LOG = "[LumiKit] ";

        private const string SCENE_PATH = "Assets/LumiKit/Scenes/02_Demo_2D.unity";
        private const string CRYSTAL_SPRITE_PATH = "Assets/LumiKit/Sprites/SPR_Crystal.png";
        private const string RUNE_SPRITE_PATH = "Assets/LumiKit/Sprites/SPR_RuneCoin.png";
        private const string OUTLINE_MATERIAL_PATH = "Assets/LumiKit/Materials/2D/MAT_Outline2D_Default.mat";
        private const string OUTLINE_DEFINITION_PATH = "Assets/LumiKit/Runtime/Data/Effects/EFF_Outline2D.asset";
        private const string GLOW_MATERIAL_PATH = "Assets/LumiKit/Materials/2D/MAT_Glow2D_Default.mat";
        private const string GLOW_DEFINITION_PATH = "Assets/LumiKit/Runtime/Data/Effects/EFF_Glow2D.asset";
        private const string LUMI_SPRITE_PATH = "Assets/LumiKit/Sprites/SPR_Lumi.png";
        private const string DISSOLVE_MATERIAL_PATH = "Assets/LumiKit/Materials/2D/MAT_Dissolve2D_Default.mat";
        private const string DISSOLVE_DEFINITION_PATH = "Assets/LumiKit/Runtime/Data/Effects/EFF_Dissolve2D.asset";
        private const string PANEL_PREFAB_PATH = "Assets/LumiKit/Prefabs/UI/PRF_ParameterPanel.prefab";
        private const string AUDIO_PREFAB_PATH = "Assets/LumiKit/Prefabs/Systems/PRF_UIAudioManager.prefab";
        // Familia Label (ui-style.md > Tipografía), la misma que hornea ParameterPanelBuilder.
        private const string HINT_FONT_PATH = "Assets/LumiKit/Fonts/Inter-Medium SDF.asset";

        private const string SELECTABLE_LAYER = "Selectable";
        private const string UI_LAYER = "UI";
        private const string CANVAS_NAME = "UI_Root";
        private const string CRYSTAL_NAME = "SPR_Crystal";
        private const string RUNE_NAME = "SPR_RuneCoin";
        private const string LUMI_NAME = "SPR_Lumi";
        // Lumi (LK-02), en el centro, entre el cristal y la runa, que no se mueven. Su dibujo ocupa
        // x de −0,44 a 0,50 del sprite: a 1920×1080 queda a 104 px del cristal y a 67 px de la runa.
        private const float LUMI_X = 0f;
        private const string SYSTEMS_NAME = "Systems";

        // Composición de partida: se ajusta aquí y se regenera. Con Size 2,5 los dos sprites
        // (2 u cada uno) caben a la izquierda del panel a 16:9 y 16:10.
        private const float CAMERA_SIZE = 2.5f;
        private const float CAMERA_Z = -10f;
        private const float MIN_CAMERA_SIZE = 1.5f;
        private const float MAX_CAMERA_SIZE = 5f;
        private const float OBJECT_OFFSET_X = 1.5f;
        private static readonly Rect CameraBounds = new Rect(-4f, -3f, 8f, 6f);

        // Indicador de controles (LK-54, GDD línea 137): ControlsIndicator lo desvanece a los 10 s y
        // H lo trae o lo quita. "·" está en el atlas (183), y "H" también (72).
        private const string CONTROLS_HINT_NAME = "ControlsHint";
        private const string CONTROLS_HINT_TEXT =
            "Clic: seleccionar · Clic derecho: mover · Rueda: zoom · TAB: comparar · H: ayuda";

        // Botón de vuelta al menú (LK-13). Escape no: está reservado.
        private const string MENU_BUTTON_NAME = "MenuButton";
        private const string MENU_BUTTON_LABEL = "Menú";
        private const string MENU_SCENE_NAME = "01_MainMenu";

        // Barra superior (LK-65, GDD línea 135). Mide lo mismo que la cabecera del panel (48, GDD
        // línea 609): derivada de LumiTheme y no literal (D-007), sin tocar LumiTheme.
        private const string TOP_BAR_NAME = "TopBar";
        private const string TOP_BAR_BORDER_NAME = "Border";
        private const float TOP_BAR_HEIGHT = LumiTheme.PANEL_HEADER_HEIGHT;
        private const string ZONE_NAME = "ZoneName";
        private const string ZONE_TEXT = "Demo 2D";
        private const string SPACER_NAME = "Spacer";
        private const string SETTINGS_BUTTON_NAME = "SettingsButton";
        private const string SETTINGS_BUTTON_LABEL = "Ajustes";
        // LK-18: el mismo prefab que monta MainMenuSceneBuilder.
        private const string SETTINGS_PREFAB_PATH = "Assets/LumiKit/Prefabs/UI/PRF_SettingsPanel.prefab";
        // Familia Display, la del nombre del efecto en la cabecera del panel.
        private const string ZONE_FONT_PATH = "Assets/LumiKit/Fonts/SpaceGrotesk-Medium SDF.asset";

        // Marca de selección (LK-67): cuatro esquinas en L. Medidas y color, de LumiTheme.
        private const string SELECTION_MARKER_NAME = "SelectionMarker";
        private const string SELECTION_FRAME_NAME = "Frame";

        // ── Menús ──────────────────────────────────────────────────────────────────────

        [MenuItem("LumiKit/Escenas/Generar 02_Demo_2D (LK-14)", false, 400)]
        public static void Generate()
        {
            // Todas las comprobaciones antes de tocar nada: o se regenera todo o nada.
            if (!CanOpenScene())
            {
                return;
            }

            DemoAssets check = DemoAssets.Load();
            List<string> missing = check.FindMissing();
            AddIfMissing(missing, AssetDatabase.LoadAssetAtPath<GameObject>(PANEL_PREFAB_PATH), PANEL_PREFAB_PATH);
            AddIfMissing(missing, AssetDatabase.LoadAssetAtPath<GameObject>(AUDIO_PREFAB_PATH), AUDIO_PREFAB_PATH);
            AddIfMissing(missing, AssetDatabase.LoadAssetAtPath<GameObject>(SETTINGS_PREFAB_PATH), SETTINGS_PREFAB_PATH);
            AddIfMissing(missing, AssetDatabase.LoadAssetAtPath<SceneAsset>(SCENE_PATH), SCENE_PATH);
            SceneBackgroundBuilder.AddMissingAssets(missing);
            if (missing.Count > 0)
            {
                Abort($"Faltan assets: {string.Join(", ", missing)}. No se ha tocado nada.");
                return;
            }

            // Sin forma física, el collider saldría vacío y el objeto no se podría seleccionar.
            if (check.Crystal.GetPhysicsShapeCount() == 0 || check.Rune.GetPhysicsShapeCount() == 0 ||
                check.Lumi.GetPhysicsShapeCount() == 0)
            {
                Abort("Un sprite no tiene forma física (Generate Physics Shape en su import). No se ha tocado nada.");
                return;
            }

            int selectableLayer = LayerMask.NameToLayer(SELECTABLE_LAYER);
            if (selectableLayer < 0)
            {
                Abort($"No existe la capa '{SELECTABLE_LAYER}' (Tags and Layers). No se ha tocado nada.");
                return;
            }

            Scene scene = EditorSceneManager.OpenScene(SCENE_PATH, OpenSceneMode.Single);
            int removed = ClearRoots(scene);
            DemoAssets assets = DemoAssets.Load();

            Camera camera = BuildCamera();
            // LK-66: fondo fijo a la pantalla, detrás de los sprites.
            SceneBackgroundBuilder.Mount(camera);
            // El cristal lleva el brillo (LK-03) y la runa el contorno (usuario, LK-13).
            BuildDemoObject(
                CRYSTAL_NAME, assets.Crystal, -OBJECT_OFFSET_X, selectableLayer, assets.GlowMaterial, assets.GlowDefinition);
            BuildDemoObject(RUNE_NAME, assets.Rune, OBJECT_OFFSET_X, selectableLayer, assets.Material, assets.Definition);
            // Lumi, tercer objeto, con la disolución (usuario, LK-02).
            BuildDemoObject(
                LUMI_NAME, assets.Lumi, LUMI_X, selectableLayer, assets.DissolveMaterial, assets.DissolveDefinition);
            // Antes que el HUD y el audio: los dos montajes buscan el ObjectSelector en la escena.
            ObjectSelector selector = BuildSystems(camera, selectableLayer);

            ParameterPanelBuilder.BuildSceneRig();
            UIAudioBuilder.MountInScene();
            BuildControlsHint(assets.HintFont);
            // LK-67: primer hijo del lienzo, detrás del panel, la barra y Ajustes.
            BuildSelectionMarker(camera, selector);
            BuildMenuButton();
            // LK-65: "Menú" pasa a la barra; el panel de parámetros baja bajo ella y Ajustes, encima de todo.
            SceneMenu settingsMenu = BuildTopBar(assets.ZoneFont);
            OffsetParameterPanel();
            MountSettingsPanel(settingsMenu);

            if (!CheckMounted(selector))
            {
                return;
            }

            if (!EditorSceneManager.SaveScene(scene))
            {
                Abort($"No se pudo guardar '{SCENE_PATH}'. La escena queda abierta sin guardar.");
                return;
            }

            Debug.Log(
                $"{LOG}'{SCENE_PATH}' regenerada y guardada (D-013); {removed} raíces anteriores borradas. Los avisos de " +
                "\"NO se ha guardado\" de arriba son de los montajes reutilizados. No deshagas con Ctrl+Z: relanza el menú. " +
                "Sin verificar en el editor.");
        }

        // ── Escena ─────────────────────────────────────────────────────────────────────

        /// <summary>
        /// OpenScene en modo Single cierra lo que haya abierto sin preguntar: con cambios sin guardar
        /// se perderían, y con un prefab abierto podría salir un diálogo que colgara el MCP.
        /// </summary>
        private static bool CanOpenScene()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Abort("Sal de Play antes de generar la escena.");
                return false;
            }

            if (PrefabStageUtility.GetCurrentPrefabStage() != null)
            {
                Abort("Hay un prefab abierto en Prefab Mode. Ciérralo antes de generar la escena.");
                return false;
            }

            // Las dos escenas generadas (D-013) no cuentan: se regeneran desde cero y quedan marcadas
            // tras generarlas: el lienzo da tamaño a su RectTransform raíz en la primera actualización
            // del editor, ya guardada la escena. Sin esto, generar una tras otra se abortaría (LK-13).
            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                Scene open = SceneManager.GetSceneAt(i);
                if (open.isDirty && !MainMenuSceneBuilder.IsGeneratedScene(open.path))
                {
                    Abort($"'{open.name}' tiene cambios sin guardar. Guárdala o descártala antes de generar.");
                    return false;
                }
            }

            return true;
        }

        private static int ClearRoots(Scene scene)
        {
            GameObject[] roots = scene.GetRootGameObjects();
            for (int i = 0; i < roots.Length; i++)
            {
                Object.DestroyImmediate(roots[i]);
            }

            return roots.Length;
        }

        private static Camera BuildCamera()
        {
            GameObject go = new GameObject("Main Camera");
            go.tag = "MainCamera";
            go.transform.position = new Vector3(GetCameraOffsetX(), 0f, CAMERA_Z);

            Camera camera = go.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = CAMERA_SIZE;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = LumiTheme.Void;

            // Lo añade el generador y no el Inspector de URP al seleccionar la cámara: si no, la
            // escena quedaría sucia tras regenerar. Post apagado, como en la medida de color de LK-01.
            UniversalAdditionalCameraData cameraData = camera.GetUniversalAdditionalCameraData();
            cameraData.renderPostProcessing = false;

            // Sin AudioListener no suena nada (LK-23).
            go.AddComponent<AudioListener>();

            DemoCameraController controller = go.AddComponent<DemoCameraController>();
            SerializedObject serialized = new SerializedObject(controller);
            serialized.FindProperty("_bounds").rectValue = CameraBounds;
            serialized.FindProperty("_minOrthographicSize").floatValue = MIN_CAMERA_SIZE;
            serialized.FindProperty("_maxOrthographicSize").floatValue = MAX_CAMERA_SIZE;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            return camera;
        }

        /// <summary>
        /// Medio ancho del panel, en unidades de mundo: la cámara se desplaza eso a la derecha y la
        /// composición queda centrada en la zona libre a la izquierda del panel.
        /// </summary>
        /// <remarks>
        /// Con match = height (D-007) el panel ocupa PANEL_WIDTH / REFERENCE_HEIGHT de la altura de
        /// pantalla, y esa altura son 2 × Size unidades: el resultado no depende del aspecto.
        /// </remarks>
        private static float GetCameraOffsetX()
        {
            float panelWorldWidth = LumiTheme.PANEL_WIDTH / LumiTheme.REFERENCE_HEIGHT * 2f * CAMERA_SIZE;
            return panelWorldWidth * 0.5f;
        }

        private static void BuildDemoObject(
            string name, Sprite sprite, float x, int layer, Material material, EffectDefinition definition)
        {
            GameObject go = new GameObject(name);
            go.layer = layer;
            go.transform.position = new Vector3(x, 0f, 0f);

            SpriteRenderer spriteRenderer = go.AddComponent<SpriteRenderer>();
            spriteRenderer.sprite = sprite;

            // Por SerializedObject y no por sharedMaterial: D-001 sólo permite leerlo. Los sprites con
            // el mismo efecto comparten material; cada uno lleva sus valores en su MaterialPropertyBlock.
            SerializedObject rendererSerialized = new SerializedObject(spriteRenderer);
            SerializedProperty materials = rendererSerialized.FindProperty("m_Materials");
            materials.arraySize = 1;
            materials.GetArrayElementAtIndex(0).objectReferenceValue = material;
            rendererSerialized.ApplyModifiedPropertiesWithoutUndo();

            PolygonCollider2D polygon = go.AddComponent<PolygonCollider2D>();
            CopyPhysicsShape(sprite, polygon);

            EffectController controller = go.AddComponent<EffectController>();
            SerializedObject serialized = new SerializedObject(controller);
            serialized.FindProperty("_targetRenderer").objectReferenceValue = spriteRenderer;
            serialized.FindProperty("_definition").objectReferenceValue = definition;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>
        /// Copia la forma física del sprite y no la deja a la generación automática del collider:
        /// con Mesh Type Full Rect (LK-01) el collider tiene que seguir la silueta, no el rectángulo.
        /// </summary>
        private static void CopyPhysicsShape(Sprite sprite, PolygonCollider2D polygon)
        {
            int count = sprite.GetPhysicsShapeCount();
            polygon.pathCount = count;

            List<Vector2> points = new List<Vector2>();
            for (int i = 0; i < count; i++)
            {
                points.Clear();
                sprite.GetPhysicsShape(i, points);
                polygon.SetPath(i, points);
            }
        }

        private static ObjectSelector BuildSystems(Camera camera, int selectableLayer)
        {
            GameObject go = new GameObject(SYSTEMS_NAME);

            ObjectSelector selector = go.AddComponent<ObjectSelector>();
            SerializedObject selectorSerialized = new SerializedObject(selector);
            selectorSerialized.FindProperty("_camera").objectReferenceValue = camera;
            selectorSerialized.FindProperty("_selectableLayers").intValue = 1 << selectableLayer;
            selectorSerialized.ApplyModifiedPropertiesWithoutUndo();

            ComparisonToggle toggle = go.AddComponent<ComparisonToggle>();
            SerializedObject toggleSerialized = new SerializedObject(toggle);
            toggleSerialized.FindProperty("_selector").objectReferenceValue = selector;
            toggleSerialized.ApplyModifiedPropertiesWithoutUndo();

            return selector;
        }

        /// <summary>
        /// Indicador de controles (LK-54), abajo a la izquierda y sin entrar bajo el panel. Primer hijo
        /// del lienzo: si se cruzan, el panel se pinta encima.
        /// </summary>
        /// <remarks>
        /// raycastTarget a false: si no, el cursor sobre el texto contaría como UI y bloquearía clic,
        /// rueda y paneo (IsPointerOverGameObject en LK-10 y LK-12).
        /// </remarks>
        private static void BuildControlsHint(TMP_FontAsset font)
        {
            GameObject canvas = GameObject.Find(CANVAS_NAME);
            if (canvas == null)
            {
                // CheckMounted lo da por fallo: sin lienzo tampoco hay panel.
                return;
            }

            GameObject go = new GameObject(CONTROLS_HINT_NAME, typeof(RectTransform));
            int uiLayer = LayerMask.NameToLayer(UI_LAYER);
            if (uiLayer >= 0)
            {
                go.layer = uiLayer;
            }

            go.transform.SetParent(canvas.transform, false);
            go.transform.SetAsFirstSibling();

            RectTransform rect = (RectTransform)go.transform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = new Vector2(1f, 0f);
            rect.pivot = Vector2.zero;
            rect.offsetMin = new Vector2(LumiTheme.PANEL_PADDING, LumiTheme.PANEL_PADDING);
            rect.offsetMax = new Vector2(
                -(LumiTheme.PANEL_WIDTH + LumiTheme.PANEL_PADDING),
                LumiTheme.PANEL_PADDING + LumiTheme.WIDGET_LABEL_HEIGHT);

            TextMeshProUGUI text = go.AddComponent<TextMeshProUGUI>();
            // Asignar la fuente cambia también el material al de su atlas.
            text.font = font;
            text.fontSize = LumiTheme.TEXT_LABEL;
            text.color = LumiTheme.TextSecondary;
            text.alignment = TextAlignmentOptions.BottomLeft;
            text.textWrappingMode = TextWrappingModes.NoWrap;
            text.raycastTarget = false;
            text.text = CONTROLS_HINT_TEXT;

            // LK-54: fundido a los 10 s y tecla H. El grupo no bloquea rayos ni es interactuable.
            CanvasGroup group = go.AddComponent<CanvasGroup>();
            group.interactable = false;
            group.blocksRaycasts = false;
            go.AddComponent<ControlsIndicator>();
        }

        /// <summary>
        /// Botón "Menú" (LK-13): un SceneMenu de una entrada que vuelve a 01_MainMenu. Nace en el
        /// lienzo y BuildTopBar lo pasa a la barra (LK-65), cuyo layout le pone anclas y posición.
        /// Secondary (LK-65): el Tertiary se veía poco (fila 18 de LK-60). Sin ContentSizeFitter:
        /// su padre final es un layout group.
        /// </summary>
        private static void BuildMenuButton()
        {
            GameObject canvas = GameObject.Find(CANVAS_NAME);
            if (canvas == null)
            {
                // CheckMounted lo da por fallo: sin lienzo tampoco hay panel.
                return;
            }

            SceneMenu menu = MainMenuSceneBuilder.BuildSceneMenu(
                canvas.transform, MENU_BUTTON_NAME, 0f, false,
                new[]
                {
                    new MainMenuSceneBuilder.EntrySpec(
                        MENU_BUTTON_LABEL, LumiButtonStyle.Secondary, MenuAction.LoadScene, MENU_SCENE_NAME)
                });

            RectTransform rect = (RectTransform)menu.transform;
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = new Vector2(LumiTheme.PANEL_PADDING, -LumiTheme.PANEL_PADDING);
            rect.SetAsLastSibling();
        }

        /// <summary>
        /// Barra superior (LK-65): fija arriba, a lo ancho y de TOP_BAR_HEIGHT, con "Menú", el
        /// nombre de la zona, un hueco y "Ajustes". Devuelve el SceneMenu de "Ajustes", que enlaza
        /// MountSettingsPanel.
        /// </summary>
        /// <remarks>
        /// Ni el fondo ni el borde reciben rayos: con el cursor sobre la barra fuera de sus botones,
        /// IsPointerOverGameObject es false y un objeto que quede debajo se sigue seleccionando.
        /// </remarks>
        private static SceneMenu BuildTopBar(TMP_FontAsset zoneFont)
        {
            GameObject canvas = GameObject.Find(CANVAS_NAME);
            if (canvas == null)
            {
                // CheckMounted lo da por fallo: sin lienzo tampoco hay panel.
                return null;
            }

            GameObject bar = CreateUIObject(TOP_BAR_NAME, canvas.transform);
            RectTransform rect = (RectTransform)bar.transform;
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(0f, TOP_BAR_HEIGHT);

            Image background = bar.AddComponent<Image>();
            background.color = LumiTheme.Surface;
            background.raycastTarget = false;

            // Borde inferior de 1 px, como el borde izquierdo del panel. Fuera del layout.
            GameObject borderObject = CreateUIObject(TOP_BAR_BORDER_NAME, bar.transform);
            borderObject.AddComponent<LayoutElement>().ignoreLayout = true;
            RectTransform borderRect = (RectTransform)borderObject.transform;
            borderRect.anchorMin = Vector2.zero;
            borderRect.anchorMax = new Vector2(1f, 0f);
            borderRect.pivot = new Vector2(0.5f, 0f);
            borderRect.anchoredPosition = Vector2.zero;
            borderRect.sizeDelta = new Vector2(0f, LumiTheme.PANEL_BORDER);
            Image border = borderObject.AddComponent<Image>();
            border.color = LumiTheme.Border;
            border.raycastTarget = false;

            int padding = (int)LumiTheme.PANEL_PADDING;
            HorizontalLayoutGroup layout = bar.AddComponent<HorizontalLayoutGroup>();
            layout.padding = new RectOffset(padding, padding, 0, 0);
            layout.spacing = LumiTheme.PANEL_PADDING;
            layout.childAlignment = TextAnchor.MiddleLeft;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;

            // "Menú" nació en el lienzo (BuildMenuButton): primer hijo con layout de la barra.
            GameObject menuButton = GameObject.Find(MENU_BUTTON_NAME);
            if (menuButton != null)
            {
                menuButton.transform.SetParent(bar.transform, false);
                DisableNavigation(menuButton.GetComponent<SceneMenu>());
            }

            TextMeshProUGUI zone = CreateUIObject(ZONE_NAME, bar.transform).AddComponent<TextMeshProUGUI>();
            // Asignar la fuente cambia también el material al de su atlas.
            zone.font = zoneFont;
            zone.fontSize = LumiTheme.TEXT_H2;
            zone.color = LumiTheme.TextPrimary;
            zone.alignment = TextAlignmentOptions.MidlineLeft;
            zone.textWrappingMode = TextWrappingModes.NoWrap;
            zone.raycastTarget = false;
            zone.text = ZONE_TEXT;

            // Hueco flexible: empuja "Ajustes" al borde derecho.
            CreateUIObject(SPACER_NAME, bar.transform).AddComponent<LayoutElement>().flexibleWidth = 1f;

            SceneMenu settingsMenu = MainMenuSceneBuilder.BuildSceneMenu(
                bar.transform, SETTINGS_BUTTON_NAME, 0f, false,
                new[]
                {
                    new MainMenuSceneBuilder.EntrySpec(
                        SETTINGS_BUTTON_LABEL, LumiButtonStyle.Secondary, MenuAction.OpenPanel, string.Empty)
                });
            DisableNavigation(settingsMenu);

            bar.transform.SetAsLastSibling();
            return settingsMenu;
        }

        /// <summary>
        /// Botones de la barra sin navegación de teclado (revisor, LK-65). Con Mode None el clic no
        /// los selecciona (Selectable.OnPointerDown): al cerrar Ajustes el foco no vuelve a la barra,
        /// y WASD, que es también la acción Navigate de la UI, no lo mueve sin verse (LK-57) hasta
        /// un slider del panel. Se cambia la plantilla: los botones se clonan de ella en Awake.
        /// </summary>
        private static void DisableNavigation(SceneMenu menu)
        {
            if (menu == null)
            {
                return;
            }

            LumiButton template =
                new SerializedObject(menu).FindProperty("_buttonTemplate").objectReferenceValue as LumiButton;
            if (template == null)
            {
                return;
            }

            Navigation navigation = template.navigation;
            navigation.mode = Navigation.Mode.None;
            template.navigation = navigation;
        }

        /// <summary>
        /// La raíz del panel de parámetros, a pantalla completa en el prefab, baja TOP_BAR_HEIGHT por
        /// arriba: la superficie se estira en vertical dentro de ella y empieza bajo la barra (LK-65).
        /// </summary>
        /// <remarks>
        /// Aquí y no en ParameterPanelBuilder: su "Montar HUD" sirve también a escenas sin barra
        /// (TestBench). Es una instancia de prefab: el cambio se registra como override.
        /// </remarks>
        private static void OffsetParameterPanel()
        {
            ParameterPanelUI panel = Object.FindFirstObjectByType<ParameterPanelUI>(FindObjectsInactive.Include);
            if (panel == null)
            {
                // CheckMounted lo da por fallo.
                return;
            }

            RectTransform rect = (RectTransform)panel.transform;
            rect.offsetMax = new Vector2(0f, -TOP_BAR_HEIGHT);
            PrefabUtility.RecordPrefabInstancePropertyModifications(rect);
        }

        /// <summary>
        /// PRF_SettingsPanel (LK-18) en la demo, el mismo del menú: cerrado, último hijo del lienzo
        /// (encima de la barra y del panel), con ModalPanel y enlazado a la entrada "Ajustes".
        /// </summary>
        /// <remarks>
        /// Como MainMenuSceneBuilder.MountSettingsPanel (✅, privado, no se toca), con dos cambios:
        /// recibe el SceneMenu de "Ajustes" (buscarlo encontraría antes "Menú") y añade ModalPanel
        /// a la instancia de la escena, sin tocar el prefab ni AudioSettingsPanel.
        /// </remarks>
        private static void MountSettingsPanel(SceneMenu settingsMenu)
        {
            GameObject canvas = GameObject.Find(CANVAS_NAME);
            if (canvas == null || settingsMenu == null)
            {
                // CheckMounted lo da por fallo.
                return;
            }

            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(SETTINGS_PREFAB_PATH);
            GameObject panel = (GameObject)PrefabUtility.InstantiatePrefab(prefab, canvas.transform);
            panel.transform.SetAsLastSibling();
            panel.SetActive(false);
            panel.AddComponent<ModalPanel>();

            SerializedObject serialized = new SerializedObject(settingsMenu);
            SerializedProperty list = serialized.FindProperty("_entries");
            for (int i = 0; i < list.arraySize; i++)
            {
                SerializedProperty element = list.GetArrayElementAtIndex(i);
                if (element.FindPropertyRelative("_action").enumValueIndex == (int)MenuAction.OpenPanel)
                {
                    element.FindPropertyRelative("_target").objectReferenceValue = panel;
                }
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>
        /// Lo que LK-65 tiene que dejar: barra sin rayos con sus dos botones, Ajustes cerrado,
        /// último, con ModalPanel y enlazado, y el panel de parámetros bajo la barra.
        /// </summary>
        private static void CheckTopBar(List<string> missing)
        {
            GameObject bar = GameObject.Find(TOP_BAR_NAME);
            if (bar == null)
            {
                missing.Add($"{TOP_BAR_NAME} (LK-65)");
                return;
            }

            Image background = bar.GetComponent<Image>();
            Transform borderTransform = bar.transform.Find(TOP_BAR_BORDER_NAME);
            Image border = borderTransform != null ? borderTransform.GetComponent<Image>() : null;
            if (background == null || background.raycastTarget || border == null || border.raycastTarget)
            {
                missing.Add("fondo y borde de la barra sin raycastTarget");
            }

            if (bar.transform.Find(MENU_BUTTON_NAME) == null)
            {
                missing.Add($"{MENU_BUTTON_NAME} dentro de la barra");
            }

            Transform settingsButton = bar.transform.Find(SETTINGS_BUTTON_NAME);
            SceneMenu settingsMenu = settingsButton != null ? settingsButton.GetComponent<SceneMenu>() : null;
            AudioSettingsPanel settings = Object.FindFirstObjectByType<AudioSettingsPanel>(FindObjectsInactive.Include);
            if (settingsMenu == null || settings == null || !IsLinked(settingsMenu, settings.gameObject))
            {
                missing.Add("PRF_SettingsPanel enlazado a la entrada \"Ajustes\" de la barra");
            }
            else
            {
                Transform panelTransform = settings.transform;
                bool isLast = panelTransform.GetSiblingIndex() == panelTransform.parent.childCount - 1;
                if (settings.gameObject.activeSelf || !isLast || settings.GetComponent<ModalPanel>() == null)
                {
                    missing.Add("PRF_SettingsPanel cerrado, último hijo del lienzo y con ModalPanel");
                }
            }

            ParameterPanelUI panel = Object.FindFirstObjectByType<ParameterPanelUI>(FindObjectsInactive.Include);
            if (panel != null && !Mathf.Approximately(((RectTransform)panel.transform).offsetMax.y, -TOP_BAR_HEIGHT))
            {
                missing.Add("panel de parámetros bajo la barra");
            }
        }

        /// <summary>Hay al menos una entrada OpenPanel y todas apuntan a target.</summary>
        private static bool IsLinked(SceneMenu menu, GameObject target)
        {
            SerializedProperty list = new SerializedObject(menu).FindProperty("_entries");
            bool found = false;
            for (int i = 0; i < list.arraySize; i++)
            {
                SerializedProperty element = list.GetArrayElementAtIndex(i);
                if (element.FindPropertyRelative("_action").enumValueIndex != (int)MenuAction.OpenPanel)
                {
                    continue;
                }

                if (element.FindPropertyRelative("_target").objectReferenceValue != target)
                {
                    return false;
                }

                found = true;
            }

            return found;
        }

        /// <summary>
        /// Marca de selección (LK-67): SelectionMarker a pantalla completa como primer hijo del
        /// lienzo (el panel, la barra y Ajustes se pintan encima), con un marco y cuatro esquinas en
        /// L. El marco nace apagado: lo enciende y lo coloca el componente en Play.
        /// </summary>
        /// <remarks>
        /// Sin gráfico en la raíz ni en el marco, y las ocho Image sin raycastTarget: nunca bloquea
        /// un clic. Sin sprite: el blanco de uGUI teñido de LumiCyan, ningún arte nuevo.
        /// </remarks>
        private static void BuildSelectionMarker(Camera camera, ObjectSelector selector)
        {
            GameObject canvas = GameObject.Find(CANVAS_NAME);
            if (canvas == null)
            {
                // CheckMounted lo da por fallo: sin lienzo tampoco hay panel.
                return;
            }

            GameObject root = CreateUIObject(SELECTION_MARKER_NAME, canvas.transform);
            root.transform.SetAsFirstSibling();
            RectTransform rootRect = (RectTransform)root.transform;
            rootRect.anchorMin = Vector2.zero;
            rootRect.anchorMax = Vector2.one;
            rootRect.offsetMin = Vector2.zero;
            rootRect.offsetMax = Vector2.zero;

            GameObject frame = CreateUIObject(SELECTION_FRAME_NAME, root.transform);
            RectTransform frameRect = (RectTransform)frame.transform;
            frameRect.anchorMin = new Vector2(0.5f, 0.5f);
            frameRect.anchorMax = new Vector2(0.5f, 0.5f);
            frameRect.pivot = new Vector2(0.5f, 0.5f);
            frameRect.anchoredPosition = Vector2.zero;
            frameRect.sizeDelta = Vector2.zero;

            BuildMarkerCorner(frame.transform, "TopLeft", new Vector2(0f, 1f));
            BuildMarkerCorner(frame.transform, "TopRight", new Vector2(1f, 1f));
            BuildMarkerCorner(frame.transform, "BottomLeft", new Vector2(0f, 0f));
            BuildMarkerCorner(frame.transform, "BottomRight", new Vector2(1f, 0f));
            frame.SetActive(false);

            SelectionMarker marker = root.AddComponent<SelectionMarker>();
            SerializedObject serialized = new SerializedObject(marker);
            serialized.FindProperty("_selector").objectReferenceValue = selector;
            serialized.FindProperty("_camera").objectReferenceValue = camera;
            serialized.FindProperty("_frame").objectReferenceValue = frameRect;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>
        /// Una L: brazo horizontal y brazo vertical, anclados y con el pivote en la misma esquina del
        /// marco, así que siguen a la esquina cuando el marco cambia de tamaño.
        /// </summary>
        private static void BuildMarkerCorner(Transform frame, string name, Vector2 corner)
        {
            float arm = LumiTheme.SELECTION_MARKER_ARM;
            float thickness = LumiTheme.SELECTION_MARKER_THICKNESS;
            BuildMarkerBar(frame, name + "_H", corner, new Vector2(arm, thickness));
            BuildMarkerBar(frame, name + "_V", corner, new Vector2(thickness, arm));
        }

        private static void BuildMarkerBar(Transform frame, string name, Vector2 corner, Vector2 size)
        {
            GameObject go = CreateUIObject(name, frame);
            RectTransform rect = (RectTransform)go.transform;
            rect.anchorMin = corner;
            rect.anchorMax = corner;
            rect.pivot = corner;
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = size;

            Image image = go.AddComponent<Image>();
            image.color = LumiTheme.LumiCyan;
            image.raycastTarget = false;
        }

        /// <summary>
        /// Lo que LK-67 tiene que dejar: la marca, primer hijo del lienzo, enlazada al selector, a la
        /// cámara y a su marco apagado, y ninguna de sus Image con raycastTarget.
        /// </summary>
        private static void CheckSelectionMarker(List<string> missing, ObjectSelector selector)
        {
            SelectionMarker marker = Object.FindFirstObjectByType<SelectionMarker>(FindObjectsInactive.Include);
            if (marker == null)
            {
                missing.Add($"{SELECTION_MARKER_NAME} (LK-67)");
                return;
            }

            if (marker.transform.GetSiblingIndex() != 0)
            {
                missing.Add($"{SELECTION_MARKER_NAME} como primer hijo del lienzo");
            }

            SerializedObject serialized = new SerializedObject(marker);
            RectTransform frame = serialized.FindProperty("_frame").objectReferenceValue as RectTransform;
            if (serialized.FindProperty("_selector").objectReferenceValue != selector ||
                serialized.FindProperty("_camera").objectReferenceValue == null ||
                frame == null || frame.parent != marker.transform || frame.gameObject.activeSelf)
            {
                missing.Add($"{SELECTION_MARKER_NAME} con selector, cámara y marco apagado");
            }

            Image[] images = marker.GetComponentsInChildren<Image>(true);
            bool anyRaycast = images.Length != 8;
            for (int i = 0; i < images.Length; i++)
            {
                anyRaycast |= images[i].raycastTarget;
            }

            if (anyRaycast)
            {
                missing.Add($"ocho Image de {SELECTION_MARKER_NAME} sin raycastTarget");
            }
        }

        private static GameObject CreateUIObject(string name, Transform parent)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            int uiLayer = LayerMask.NameToLayer(UI_LAYER);
            if (uiLayer >= 0)
            {
                go.layer = uiLayer;
            }

            go.transform.SetParent(parent, false);
            return go;
        }

        /// <summary>
        /// Los montajes reutilizados sólo avisan y vuelven si algo falla. Aquí se comprueba lo que
        /// tenían que dejar; si falta algo, la escena no se guarda.
        /// </summary>
        private static bool CheckMounted(ObjectSelector selector)
        {
            List<string> missing = new List<string>();

            ParameterPanelUI panel = Object.FindFirstObjectByType<ParameterPanelUI>(FindObjectsInactive.Include);
            if (panel == null)
            {
                missing.Add("ParameterPanelUI");
            }
            else if (new SerializedObject(panel).FindProperty("_selector").objectReferenceValue != selector)
            {
                missing.Add("'_selector' del panel");
            }

            if (Object.FindFirstObjectByType<UIAudioManager>(FindObjectsInactive.Include) == null)
            {
                missing.Add("UIAudioManager");
            }

            if (selector.GetComponent<UISelectionSound>() == null)
            {
                missing.Add("UISelectionSound");
            }

            if (!SceneBackgroundBuilder.IsMounted())
            {
                missing.Add("fondo de escena con cámara y sin raycast (LK-66)");
            }

            GameObject hint = GameObject.Find(CONTROLS_HINT_NAME);
            if (hint == null || hint.GetComponent<ControlsIndicator>() == null)
            {
                missing.Add($"{CONTROLS_HINT_NAME} con ControlsIndicator (LK-54)");
            }

            if (Object.FindFirstObjectByType<SceneMenu>(FindObjectsInactive.Include) == null)
            {
                missing.Add($"SceneMenu ({MENU_BUTTON_NAME})");
            }

            CheckTopBar(missing);
            CheckSelectionMarker(missing, selector);

            EffectController[] controllers = Object.FindObjectsByType<EffectController>(FindObjectsSortMode.None);
            for (int i = 0; i < controllers.Length; i++)
            {
                if (controllers[i].Definition == null)
                {
                    missing.Add($"EffectDefinition en '{controllers[i].name}'");
                }
            }

            if (missing.Count == 0)
            {
                return true;
            }

            Abort($"Falta {string.Join(", ", missing)}. La escena queda abierta y SIN guardar; revisa los avisos de arriba.");
            return false;
        }

        // ── Utilidades ─────────────────────────────────────────────────────────────────

        /// <summary>
        /// Assets con los que se construye la escena. Se cargan dos veces: antes de abrirla, para
        /// abortar sin tocar nada si falta alguno, y después, para construir.
        /// </summary>
        /// <remarks>
        /// OpenScene en modo Single descarga los assets que nada referencia y lo cargado antes puede
        /// quedar destruido: la primera verificación guardó _definition vacío así (causa probable, sin
        /// confirmar). El material y los sprites salieron bien, pero se recargan todos por igual.
        /// </remarks>
        private sealed class DemoAssets
        {
            public Sprite Crystal { get; private set; }
            public Sprite Rune { get; private set; }
            public Material Material { get; private set; }
            public EffectDefinition Definition { get; private set; }
            public Material GlowMaterial { get; private set; }
            public EffectDefinition GlowDefinition { get; private set; }
            public Sprite Lumi { get; private set; }
            public Material DissolveMaterial { get; private set; }
            public EffectDefinition DissolveDefinition { get; private set; }
            public TMP_FontAsset HintFont { get; private set; }
            public TMP_FontAsset ZoneFont { get; private set; }

            public static DemoAssets Load()
            {
                return new DemoAssets
                {
                    Crystal = AssetDatabase.LoadAssetAtPath<Sprite>(CRYSTAL_SPRITE_PATH),
                    Rune = AssetDatabase.LoadAssetAtPath<Sprite>(RUNE_SPRITE_PATH),
                    Material = AssetDatabase.LoadAssetAtPath<Material>(OUTLINE_MATERIAL_PATH),
                    Definition = AssetDatabase.LoadAssetAtPath<EffectDefinition>(OUTLINE_DEFINITION_PATH),
                    GlowMaterial = AssetDatabase.LoadAssetAtPath<Material>(GLOW_MATERIAL_PATH),
                    GlowDefinition = AssetDatabase.LoadAssetAtPath<EffectDefinition>(GLOW_DEFINITION_PATH),
                    Lumi = AssetDatabase.LoadAssetAtPath<Sprite>(LUMI_SPRITE_PATH),
                    DissolveMaterial = AssetDatabase.LoadAssetAtPath<Material>(DISSOLVE_MATERIAL_PATH),
                    DissolveDefinition = AssetDatabase.LoadAssetAtPath<EffectDefinition>(DISSOLVE_DEFINITION_PATH),
                    HintFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(HINT_FONT_PATH),
                    ZoneFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(ZONE_FONT_PATH)
                };
            }

            public List<string> FindMissing()
            {
                List<string> missing = new List<string>();
                AddIfMissing(missing, Crystal, CRYSTAL_SPRITE_PATH);
                AddIfMissing(missing, Rune, RUNE_SPRITE_PATH);
                AddIfMissing(missing, Material, OUTLINE_MATERIAL_PATH);
                AddIfMissing(missing, Definition, OUTLINE_DEFINITION_PATH);
                AddIfMissing(missing, GlowMaterial, GLOW_MATERIAL_PATH);
                AddIfMissing(missing, GlowDefinition, GLOW_DEFINITION_PATH);
                AddIfMissing(missing, Lumi, LUMI_SPRITE_PATH);
                AddIfMissing(missing, DissolveMaterial, DISSOLVE_MATERIAL_PATH);
                AddIfMissing(missing, DissolveDefinition, DISSOLVE_DEFINITION_PATH);
                AddIfMissing(missing, HintFont, HINT_FONT_PATH);
                AddIfMissing(missing, ZoneFont, ZONE_FONT_PATH);
                return missing;
            }
        }

        private static void AddIfMissing(List<string> missing, Object asset, string path)
        {
            if (asset == null)
            {
                missing.Add(path);
            }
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
