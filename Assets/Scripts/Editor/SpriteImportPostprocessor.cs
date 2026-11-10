using UnityEditor;
using UnityEngine;

namespace CursedCommerce.EditorTools
{
    /// <summary>
    /// Impose les réglages d'import pixel art à toute image placée sous Assets/Art/ :
    /// Sprite, filtre Point, sans compression, sans mipmaps, PPU 16.
    /// Le pivot n'est réglé qu'au tout premier import (bas-centre pour les personnages et le mobilier,
    /// centre sinon) : si tu le modifies ensuite à la main, ton réglage est conservé,
    /// y compris quand tu écrases le PNG par une nouvelle version.
    /// </summary>
    public class SpriteImportPostprocessor : AssetPostprocessor
    {
        /// <summary>Dossier racine des images du jeu.</summary>
        public const string ArtRoot = "Assets/Art/";

        /// <summary>Norme du projet : 16 pixels = 1 unité Unity (1 tuile).</summary>
        public const int PixelsPerUnit = 16;

        // Dossiers dont les sprites ont les pieds comme pivot (tri par profondeur en vue 3/4).
        private static readonly string[] BottomPivotFolders =
        {
            ArtRoot + "Characters/",
            ArtRoot + "Props/"
        };

        private void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith(ArtRoot)) return;

            var importer = (TextureImporter)assetImporter;
            bool firstImport = importer.importSettingsMissing;

            // Réglages imposés à chaque import.
            importer.textureType = TextureImporterType.Sprite;
            importer.spritePixelsPerUnit = PixelsPerUnit;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.wrapMode = TextureWrapMode.Clamp;

            if (!firstImport) return;

            // Réglages par défaut du premier import seulement (modifiables ensuite à la main).
            importer.spriteImportMode = SpriteImportMode.Single;
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            settings.spriteAlignment = (int)(UsesBottomPivot(assetPath) ? SpriteAlignment.BottomCenter : SpriteAlignment.Center);
            importer.SetTextureSettings(settings);
        }

        private static bool UsesBottomPivot(string path)
        {
            foreach (string folder in BottomPivotFolders)
            {
                if (path.StartsWith(folder)) return true;
            }
            return false;
        }
    }
}
