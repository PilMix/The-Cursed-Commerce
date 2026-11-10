using UnityEngine;

namespace CursedCommerce.Items
{
    /// <summary>
    /// Base des assets de contenu qui doivent être retrouvés dans une sauvegarde (objets, états…).
    /// Chaque asset reçoit automatiquement un identifiant stable (son GUID Unity) : renommer ou déplacer
    /// le fichier ne casse pas les sauvegardes.
    /// </summary>
    public abstract class ContentDefinition : ScriptableObject
    {
        [SerializeField, HideInInspector] private string id;

        /// <summary>Identifiant stable, utilisé dans les sauvegardes.</summary>
        public string Id => id;

        protected virtual void OnValidate()
        {
            EditorEnsureId();
        }

        /// <summary>
        /// (Éditeur) Recopie le GUID de l'asset dans l'identifiant. Renvoie true s'il a changé.
        /// Appelé automatiquement à la validation et à chaque import d'asset.
        /// </summary>
        public bool EditorEnsureId()
        {
#if UNITY_EDITOR
            string path = UnityEditor.AssetDatabase.GetAssetPath(this);
            if (string.IsNullOrEmpty(path)) return false;
            string guid = UnityEditor.AssetDatabase.AssetPathToGUID(path);
            if (id == guid) return false;
            id = guid;
            UnityEditor.EditorUtility.SetDirty(this);
            return true;
#else
            return false;
#endif
        }

        /// <summary>Réservé aux tests : fixe l'identifiant d'un asset créé en mémoire.</summary>
        public void SetIdForTests(string testId)
        {
            id = testId;
        }
    }
}
