using System.Collections.Generic;
using LumiKit.Core;
using UnityEditor;
using UnityEngine;

namespace LumiKit.Editor
{
    /// <summary>
    /// Escribe la descripción ES / EN de los tres efectos 2D en sus EFF_ existentes (LK-67). Los
    /// textos son del usuario y no se escriben a mano en el Inspector.
    /// </summary>
    /// <remarks>
    /// EffectAssetBuilder y DissolveAssetBuilder (✅) no se tocan: relanzar sus menús devuelve la
    /// descripción vieja, y después hay que relanzar éste. Unificarlo: LK-68. Todo o nada: si
    /// falta un EFF_, no se escribe ninguno. Repetible. Sin diálogos: lo lanza también el
    /// verificador por Unity MCP.
    /// </remarks>
    public static class EffectDescriptionWriter
    {
        private const string LOG = "[LumiKit] ";
        private const string EFFECT_FOLDER = "Assets/LumiKit/Runtime/Data/Effects";

        private readonly struct Entry
        {
            public readonly string Path;
            public readonly string Es;
            public readonly string En;

            public Entry(string path, string es, string en)
            {
                Path = path;
                Es = es;
                En = en;
            }
        }

        // Textos del usuario (2026-11-27), literales.
        private static readonly Entry[] Entries =
        {
            new Entry(
                EFFECT_FOLDER + "/EFF_Outline2D.asset",
                "Dibuja un borde alrededor del sprite. Ideal para resaltar objetos interactivos o seleccionados.",
                "Draws an outline around the sprite. Ideal for highlighting interactive or selected objects."),
            new Entry(
                EFFECT_FOLDER + "/EFF_Glow2D.asset",
                "Añade un halo de luz por dentro y por fuera del sprite, con pulso opcional. Para cristales, magia y objetos de valor.",
                "Adds a glowing halo inside and outside the sprite, with an optional pulse. For crystals, magic and valuables."),
            new Entry(
                EFFECT_FOLDER + "/EFF_Dissolve2D.asset",
                "Hace desaparecer el sprite con un patrón de ruido y un borde luminoso. Para muertes, teletransportes y apariciones.",
                "Makes the sprite vanish with a noise pattern and a glowing edge. For deaths, teleports and spawns.")
        };

        [MenuItem("LumiKit/Efectos/Escribir descripciones (LK-67)", false, 303)]
        public static void WriteDescriptions()
        {
            // Todos cargados antes de escribir nada.
            EffectDefinition[] definitions = new EffectDefinition[Entries.Length];
            List<string> missing = new List<string>();
            for (int i = 0; i < Entries.Length; i++)
            {
                definitions[i] = AssetDatabase.LoadAssetAtPath<EffectDefinition>(Entries[i].Path);
                if (definitions[i] == null)
                {
                    missing.Add(Entries[i].Path);
                }
            }

            if (missing.Count > 0)
            {
                Debug.LogError($"{LOG}Faltan: {string.Join(", ", missing)}. No se ha escrito ninguna descripción.");
                return;
            }

            for (int i = 0; i < Entries.Length; i++)
            {
                SerializedObject serialized = new SerializedObject(definitions[i]);
                serialized.FindProperty("_descriptionEs").stringValue = Entries[i].Es;
                serialized.FindProperty("_descriptionEn").stringValue = Entries[i].En;
                serialized.ApplyModifiedPropertiesWithoutUndo();
                // Como en EffectAssetBuilder: que SaveAssets lo escriba seguro.
                EditorUtility.SetDirty(definitions[i]);
            }

            AssetDatabase.SaveAssets();
            Debug.Log($"{LOG}Descripciones escritas en {Entries.Length} EFF_ de '{EFFECT_FOLDER}'. Sin verificar en el editor.");
        }
    }
}
