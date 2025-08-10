using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

[CustomEditor(typeof(DeckManager))]
public class DeckManagerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        DeckManager deckManager = (DeckManager)target;

        if (GUILayout.Button("Auto-Fill Card Prefabs"))
        {
            string path = "Assets/GameAssets/Deck01"; // <-- Change this to your actual path
            string[] guids = AssetDatabase.FindAssets("t:Prefab", new[] { path });

            deckManager.cardPrefabs.Clear();

            foreach (string guid in guids)
            {
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(guid));
                if (prefab != null)
                {
                    deckManager.cardPrefabs.Add(prefab);
                }
            }

            EditorUtility.SetDirty(deckManager);
            Debug.Log($"Added {deckManager.cardPrefabs.Count} prefabs to DeckManager.");
        }
    }
}
