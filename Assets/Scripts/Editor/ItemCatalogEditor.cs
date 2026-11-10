using System.Collections.Generic;
using CursedCommerce.Items;
using UnityEditor;
using UnityEngine;

namespace CursedCommerce.EditorTools
{
    /// <summary>Bouton « Rafraîchir » dans l'Inspector du catalogue d'objets.</summary>
    [CustomEditor(typeof(ItemCatalog))]
    public class ItemCatalogEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            EditorGUILayout.HelpBox("Ce catalogue se remplit tout seul avec tous les assets « Item » du projet. " +
                                    "Pour ajouter un objet : clic droit > Create > Cursed Commerce > Item.", MessageType.Info);
            if (GUILayout.Button("Rafraîchir")) ItemCatalogRefresher.RefreshAll();
            using (new EditorGUI.DisabledScope(true)) base.OnInspectorGUI();
        }
    }

    /// <summary>Remplit automatiquement les catalogues dès qu'un objet est créé, supprimé ou déplacé.</summary>
    public class ItemCatalogRefresher : AssetPostprocessor
    {
        private static void OnPostprocessAllAssets(string[] imported, string[] deleted, string[] moved, string[] movedFrom)
        {
            if (Touches(imported) || Touches(deleted) || Touches(moved)) EditorApplication.delayCall += RefreshAll;
        }

        private static bool Touches(string[] paths)
        {
            foreach (string path in paths)
            {
                if (path.EndsWith(".asset")) return true;
            }
            return false;
        }

        [MenuItem("Cursed Commerce/Rafraîchir le catalogue d'objets")]
        public static void RefreshAll()
        {
            // Identifiants stables (GUID) des objets, états… utilisés par les sauvegardes.
            foreach (string guid in AssetDatabase.FindAssets("t:" + nameof(ContentDefinition)))
            {
                var content = AssetDatabase.LoadAssetAtPath<ContentDefinition>(AssetDatabase.GUIDToAssetPath(guid));
                if (content != null && content.EditorEnsureId()) AssetDatabase.SaveAssetIfDirty(content);
            }

            var items = new List<ItemDefinition>();
            foreach (string guid in AssetDatabase.FindAssets("t:" + nameof(ItemDefinition)))
            {
                var item = AssetDatabase.LoadAssetAtPath<ItemDefinition>(AssetDatabase.GUIDToAssetPath(guid));
                if (item != null) items.Add(item);
            }
            items.Sort((a, b) => a.basePrice.CompareTo(b.basePrice));

            foreach (string guid in AssetDatabase.FindAssets("t:" + nameof(ItemCatalog)))
            {
                var catalog = AssetDatabase.LoadAssetAtPath<ItemCatalog>(AssetDatabase.GUIDToAssetPath(guid));
                if (catalog == null || SameItems(catalog.Items, items)) continue;
                catalog.SetItems(items);
                EditorUtility.SetDirty(catalog);
                AssetDatabase.SaveAssetIfDirty(catalog);
            }
        }

        private static bool SameItems(IReadOnlyList<ItemDefinition> current, List<ItemDefinition> wanted)
        {
            if (current.Count != wanted.Count) return false;
            for (int i = 0; i < wanted.Count; i++)
            {
                if (current[i] != wanted[i]) return false;
            }
            return true;
        }
    }
}
