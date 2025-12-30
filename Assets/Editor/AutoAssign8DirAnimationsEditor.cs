using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class AutoAssign8DirAnimationsUtil
{
    private const int START_FRAME_INDEX = 3;

    // Nom de sous-dossier -> nom de champ dans ton script
    private static readonly (string folder, string field)[] Map =
    {
        ("north",      "north"),
        ("north-east", "northEast"),
        ("east",       "east"),
        ("south-east", "southEast"),
        ("south",      "south"),
        ("south-west", "southWest"),
        ("west",       "west"),
        ("north-west", "northWest"),
    };

    public static void AssignFromRootFolder(UnityEngine.Object targetComponent, DefaultAsset rootFolderAsset)
    {
        if (targetComponent == null) throw new ArgumentNullException(nameof(targetComponent));
        if (rootFolderAsset == null) throw new ArgumentNullException(nameof(rootFolderAsset));

        string rootPath = AssetDatabase.GetAssetPath(rootFolderAsset);
        if (string.IsNullOrEmpty(rootPath) || !AssetDatabase.IsValidFolder(rootPath))
            throw new Exception("Le dossier racine n'est pas valide.");

        var so = new SerializedObject(targetComponent);

        foreach (var (folder, field) in Map)
        {
            // Ton champ public DirectionAnim north; etc.
            SerializedProperty dirProp = so.FindProperty(field);
            if (dirProp == null)
                continue; // le script n'a pas ce champ

            // Le tableau walkFrames à l'intérieur de DirectionAnim
            SerializedProperty framesProp = dirProp.FindPropertyRelative("walkFrames");
            if (framesProp == null)
                continue;

            string dirFolderPath = $"{rootPath}/{folder}";
            if (!AssetDatabase.IsValidFolder(dirFolderPath))
            {
                // Si le dossier n'existe pas, on saute
                continue;
            }

            // Récupère tous les sprites du dossier (incluant sprite sheets)
            string[] guids = AssetDatabase.FindAssets("t:Sprite", new[] { dirFolderPath });

            // Convertit en Sprites + tri par nom (frame_000, frame_001...)
            List<Sprite> sprites = guids
    .Select(g => AssetDatabase.GUIDToAssetPath(g))
    .Select(p => AssetDatabase.LoadAssetAtPath<Sprite>(p))
    .Where(s => s != null)
    .OrderBy(s => s.name, StringComparer.OrdinalIgnoreCase)
    .ToList();

            if (sprites.Count > START_FRAME_INDEX)
            {
                // Rotation circulaire : 03 04 05 06 00 01 02
                sprites = sprites
                    .Skip(START_FRAME_INDEX)
                    .Concat(sprites.Take(START_FRAME_INDEX))
                    .ToList();
            }


            framesProp.arraySize = sprites.Count;
            for (int i = 0; i < sprites.Count; i++)
            {
                framesProp.GetArrayElementAtIndex(i).objectReferenceValue = sprites[i];
            }
        }

        so.ApplyModifiedProperties();
        EditorUtility.SetDirty((UnityEngine.Object)targetComponent);
    }
}

[CustomEditor(typeof(MonoBehaviour), true)]
public class AutoAssign8DirAnimationsEditor : Editor
{
    private DefaultAsset rootFolder;

    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        // Affiche le bouton uniquement si le script inspecté contient des champs attendus
        var t = target;
        bool hasAnyDirField =
            serializedObject.FindProperty("north") != null &&
            serializedObject.FindProperty("east") != null &&
            serializedObject.FindProperty("south") != null &&
            serializedObject.FindProperty("west") != null;

        if (!hasAnyDirField) return;

        EditorGUILayout.Space(10);
        EditorGUILayout.LabelField("Auto-assign 8 directions", EditorStyles.boldLabel);

        rootFolder = (DefaultAsset)EditorGUILayout.ObjectField(
            "Root folder (walk)",
            rootFolder,
            typeof(DefaultAsset),
            false
        );

        using (new EditorGUI.DisabledScope(rootFolder == null))
        {
            if (GUILayout.Button("Auto-assign from folder structure"))
            {
                try
                {
                    AutoAssign8DirAnimationsUtil.AssignFromRootFolder(target, rootFolder);
                    Debug.Log($"Auto-assign OK pour {target.name}");
                }
                catch (Exception e)
                {
                    Debug.LogError(e.Message);
                }
            }
        }
    }
}
