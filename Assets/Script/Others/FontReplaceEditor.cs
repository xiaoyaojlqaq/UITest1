using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;


[CustomEditor(typeof(FontReplace))]
public class FontReplaceEditor : Editor
{

    override public void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        if (GUILayout.Button("Replace Font"))
        {
            ((FontReplace)target).Implement();
        }
    }
}
