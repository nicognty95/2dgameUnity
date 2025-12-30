// Assets/Editor/TopDown8DirAnimator_AssignFromSelection.cs
// Assigne automatiquement les sprites sélectionnés (Project) à une direction (walkFrames OU idleFrames)
// Tri NUMÉRIQUE (0,1,2,...,10,11...) au lieu du tri alphabétique (1,10,11,2...)

using System;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(TopDown8DirWalkAnimator))]
public class TopDown8DirAnimator_AssignFromSelection : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        EditorGUILayout.Space(10);
        EditorGUILayout.LabelField("Auto-assign (from Project selection)", EditorStyles.boldLabel);

        bool hasSpritesSelected = Selection.objects != null && Selection.objects.Any(o => o is Sprite);

        EditorGUILayout.HelpBox(
            "Verrouille l’Inspector (icône cadenas) sur le Player, puis sélectionne les sprites dans le Project.\n" +
            "Tri numérique basé sur le dernier nombre du nom (ex: ..._0, ..._1, ..._10...).",
            MessageType.Info
        );

        using (new EditorGUI.DisabledScope(!hasSpritesSelected))
        {
            EditorGUILayout.LabelField("WALK", EditorStyles.boldLabel);
            if (GUILayout.Button("Assign SOUTH WALK from Selection")) AssignToDirection("south", "walkFrames");
            if (GUILayout.Button("Assign NORTH WALK from Selection")) AssignToDirection("north", "walkFrames");
            if (GUILayout.Button("Assign EAST WALK from Selection")) AssignToDirection("east", "walkFrames");
            if (GUILayout.Button("Assign WEST WALK from Selection")) AssignToDirection("west", "walkFrames");

            EditorGUILayout.Space(6);

            if (GUILayout.Button("Assign NORTH-EAST WALK from Selection")) AssignToDirection("northEast", "walkFrames");
            if (GUILayout.Button("Assign NORTH-WEST WALK from Selection")) AssignToDirection("northWest", "walkFrames");
            if (GUILayout.Button("Assign SOUTH-EAST WALK from Selection")) AssignToDirection("southEast", "walkFrames");
            if (GUILayout.Button("Assign SOUTH-WEST WALK from Selection")) AssignToDirection("southWest", "walkFrames");

            EditorGUILayout.Space(12);

            EditorGUILayout.LabelField("IDLE", EditorStyles.boldLabel);
            if (GUILayout.Button("Assign SOUTH IDLE from Selection")) AssignToDirection("south", "idleFrames");
            if (GUILayout.Button("Assign NORTH IDLE from Selection")) AssignToDirection("north", "idleFrames");
            if (GUILayout.Button("Assign EAST IDLE from Selection")) AssignToDirection("east", "idleFrames");
            if (GUILayout.Button("Assign WEST IDLE from Selection")) AssignToDirection("west", "idleFrames");

            EditorGUILayout.Space(6);

            if (GUILayout.Button("Assign NORTH-EAST IDLE from Selection")) AssignToDirection("northEast", "idleFrames");
            if (GUILayout.Button("Assign NORTH-WEST IDLE from Selection")) AssignToDirection("northWest", "idleFrames");
            if (GUILayout.Button("Assign SOUTH-EAST IDLE from Selection")) AssignToDirection("southEast", "idleFrames");
            if (GUILayout.Button("Assign SOUTH-WEST IDLE from Selection")) AssignToDirection("southWest", "idleFrames");
        }
    }

    private void AssignToDirection(string directionFieldName, string framesFieldName)
    {
        var animator = (TopDown8DirWalkAnimator)target;

        var sprites = Selection.objects
            .OfType<Sprite>()
            .Where(s => s != null)
            .OrderBy(s => ExtractTrailingNumber(s.name))
            .ThenBy(s => s.name, StringComparer.OrdinalIgnoreCase)
            .ToArray();

        if (sprites.Length == 0)
        {
            Debug.LogWarning("Aucun Sprite sélectionné. Sélectionne les frames (sprites) dans le Project.");
            return;
        }

        var so = new SerializedObject(animator);

        var dirProp = so.FindProperty(directionFieldName);
        if (dirProp == null)
        {
            Debug.LogError($"Champ direction '{directionFieldName}' introuvable sur TopDown8DirWalkAnimator.");
            return;
        }

        // "walkFrames" ou "idleFrames" dans DirectionAnim
        var framesProp = dirProp.FindPropertyRelative(framesFieldName);
        if (framesProp == null)
        {
            Debug.LogError($"Champ '{framesFieldName}' introuvable dans '{directionFieldName}'. " +
                           $"Vérifie que DirectionAnim contient bien '{framesFieldName}'.");
            return;
        }

        framesProp.arraySize = sprites.Length;
        for (int i = 0; i < sprites.Length; i++)
            framesProp.GetArrayElementAtIndex(i).objectReferenceValue = sprites[i];

        so.ApplyModifiedProperties();
        EditorUtility.SetDirty(animator);

        Debug.Log($"Assign {directionFieldName.ToUpper()} {framesFieldName.ToUpper()} : {sprites.Length} frames sur {animator.name}");
    }

    private static int ExtractTrailingNumber(string name)
    {
        var match = Regex.Match(name, @"(\d+)(?!.*\d)");
        return match.Success ? int.Parse(match.Value) : int.MaxValue;
    }
}
