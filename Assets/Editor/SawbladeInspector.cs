using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(Sawblade))]
public class SawbladInspector : Editor
{
    Sawblade script;
    void Awake()
    {
        script = (Sawblade)target;
    }
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        if(GUILayout.Button("Reset Blade"))
        {
            script.Reset();
        }
    }
}