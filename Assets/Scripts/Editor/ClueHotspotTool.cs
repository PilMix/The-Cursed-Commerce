using System.IO;
using CursedCommerce.Items;
using UnityEditor;
using UnityEngine;

namespace CursedCommerce.EditorTools
{
    /// <summary>
    /// Calcule la zone de chaque indice (centre et taille des pixels visibles de son calque) pour le mini-jeu de fouille.
    /// À relancer après avoir redessiné un calque d'indice : menu Cursed Commerce > Calculer les zones des indices.
    /// </summary>
    public static class ClueHotspotTool
    {
        [MenuItem("Cursed Commerce/Calculer les zones des indices")]
        public static void ComputeAll()
        {
            int count = 0;
            foreach (string guid in AssetDatabase.FindAssets("t:" + nameof(ClueDefinition)))
            {
                var clue = AssetDatabase.LoadAssetAtPath<ClueDefinition>(AssetDatabase.GUIDToAssetPath(guid));
                if (clue == null || clue.overlay == null) continue;
                string path = AssetDatabase.GetAssetPath(clue.overlay.texture);
                if (string.IsNullOrEmpty(path) || !File.Exists(path)) continue;

                var texture = new Texture2D(2, 2);
                texture.LoadImage(File.ReadAllBytes(path));
                int minX = int.MaxValue, minY = int.MaxValue, maxX = -1, maxY = -1;
                for (int y = 0; y < texture.height; y++)
                    for (int x = 0; x < texture.width; x++)
                    {
                        if (texture.GetPixel(x, y).a < 0.1f) continue;
                        minX = Mathf.Min(minX, x); maxX = Mathf.Max(maxX, x);
                        minY = Mathf.Min(minY, y); maxY = Mathf.Max(maxY, y);
                    }
                if (maxX >= 0)
                {
                    clue.hotspot = new Vector2((minX + maxX + 1) * 0.5f / texture.width, (minY + maxY + 1) * 0.5f / texture.height);
                    float half = Mathf.Max(maxX - minX + 1, maxY - minY + 1) * 0.5f / texture.width;
                    clue.hotspotRadius = Mathf.Clamp(half * 0.6f, 0.04f, 0.8f);
                    EditorUtility.SetDirty(clue);
                    count++;
                }
                Object.DestroyImmediate(texture);
            }
            AssetDatabase.SaveAssets();
            Debug.Log($"Zones des indices calculées : {count}.");
        }
    }
}
