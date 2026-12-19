using Production;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(GamePhases))]
public sealed class GamePhasesEditor : Editor
{
    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        var roadmap = (GamePhases)target;
        var total = roadmap.FeatureCount;
        var completed = roadmap.CompletedFeatureCount;
        var progress = total == 0 ? 0f : (float)completed / total;

        EditorGUILayout.LabelField("Production Progress", EditorStyles.boldLabel);
        var progressRect = GUILayoutUtility.GetRect(18f, 22f);
        EditorGUI.ProgressBar(progressRect, progress, $"{completed}/{total} features ({progress:P0})");
        EditorGUILayout.Space();

        EditorGUILayout.PropertyField(serializedObject.FindProperty("Direction"));
        EditorGUILayout.Space();

        var phases = serializedObject.FindProperty("Phases");
        for (var phaseIndex = 0; phaseIndex < phases.arraySize; phaseIndex++)
        {
            var phase = phases.GetArrayElementAtIndex(phaseIndex);
            var name = phase.FindPropertyRelative("Name");
            var features = phase.FindPropertyRelative("Features");
            var phaseCompleted = 0;
            for (var featureIndex = 0; featureIndex < features.arraySize; featureIndex++)
            {
                if (features.GetArrayElementAtIndex(featureIndex).FindPropertyRelative("Completed").boolValue)
                {
                    phaseCompleted++;
                }
            }

            phase.isExpanded = EditorGUILayout.Foldout(
                phase.isExpanded,
                $"{name.stringValue} ({phaseCompleted}/{features.arraySize})",
                true);

            if (!phase.isExpanded)
            {
                continue;
            }

            using (new EditorGUI.IndentLevelScope())
            {
                EditorGUILayout.PropertyField(name);
                EditorGUILayout.PropertyField(phase.FindPropertyRelative("Priority"));
                EditorGUILayout.PropertyField(phase.FindPropertyRelative("Goal"));
                EditorGUILayout.PropertyField(features, true);
            }

            EditorGUILayout.Space();
        }

        serializedObject.ApplyModifiedProperties();
    }
}
