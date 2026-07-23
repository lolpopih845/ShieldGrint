#if UNITY_EDITOR
using UnityEditor;

[CustomEditor(typeof(EventRaiser))]
public class GameEventTesterEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        if (UnityEngine.GUILayout.Button("Raise"))
        {
            ((EventRaiser)target).Raise();
        }
    }
}
#endif