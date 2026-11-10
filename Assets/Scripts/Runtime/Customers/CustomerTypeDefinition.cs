using System.Collections.Generic;
using CursedCommerce.Config;
using UnityEngine;

namespace CursedCommerce.Customers
{
    /// <summary>
    /// Un type de client (normal pour l'instant ; zombies et mimics à l'étape 3) : apparence, comportement, répliques.
    /// Dans les répliques, « {0} » et « {1} » sont remplacés en jeu (objet, prix…) : voir l'infobulle de chaque liste.
    /// </summary>
    [CreateAssetMenu(menuName = AssetMenuPaths.Root + "Type de client", fileName = "Customer_")]
    public class CustomerTypeDefinition : ScriptableObject
    {
        [Header("Apparence")]
        [Tooltip("Nom du type (pour l'éditeur et le débogage).")]
        public string displayName = "Client";

        [Tooltip("Sprite 32×64 en vue boutique (pivot aux pieds).")]
        public Sprite shopSprite;

        [Tooltip("Bustes possibles en vue vendeur (128×128). Un buste est tiré au hasard pour chaque client.")]
        public List<Sprite> portraits = new List<Sprite>();

        [Header("Comportement")]
        [Tooltip("Vitesse de marche, en tuiles (unités) par seconde réelle.")]
        [Min(0.1f)] public float walkSpeed = 3f;

        [Tooltip("Probabilité (%) qu'un client de ce type vienne VENDRE un objet (sinon il vient acheter).")]
        [Range(0, 100)] public int sellerChancePercent = 35;

        [Tooltip("Temps passé devant une étagère avant d'aller faire la queue (secondes réelles, min / max).")]
        public Vector2 browseSeconds = new Vector2(3f, 8f);

        [Tooltip("Patience dans la file d'attente (secondes réelles). Au-delà, le client repart mécontent.")]
        [Min(1f)] public float queuePatienceSeconds = 60f;

        [Header("Répliques — acheteur")]
        [Tooltip("{0} = objet avec article (ex. « une montre »).")]
        public List<string> buyGreetings = new List<string> { "Bonjour. Je cherche {0}.", "Vous auriez {0} ?" };

        [Tooltip("{0} = objet avec article.")]
        public List<string> outOfStockLines = new List<string> { "Vous n'avez pas {0} ? Tant pis…" };

        [Header("Répliques — vendeur")]
        [Tooltip("{0} = objet avec article, {1} = prix demandé (€).")]
        public List<string> sellGreetings = new List<string> { "J'aimerais vous vendre {0}. J'en demande {1} €.", "J'ai {0} à vendre. {1} €, ça vous va ?" };

        [Header("Répliques — négociation")]
        [Tooltip("Le client accepte.")]
        public List<string> acceptLines = new List<string> { "Marché conclu.", "Parfait, merci !" };

        [Tooltip("Le client fait une contre-offre. {0} = son prix (€).")]
        public List<string> counterOfferLines = new List<string> { "Disons plutôt {0} €.", "{0} €, c'est mon dernier mot." };

        [Tooltip("Le client refuse et s'en va.")]
        public List<string> refuseLines = new List<string> { "Vous vous moquez de moi ?", "Hors de question. Au revoir." };

        [Tooltip("Le vendeur renvoie le client.")]
        public List<string> dismissedLines = new List<string> { "Bon… au revoir." };

        [Tooltip("Le client part, lassé d'attendre dans la file.")]
        public List<string> impatientLines = new List<string> { "J'ai pas que ça à faire !" };

        /// <summary>Réplique au hasard d'une liste (ou chaîne vide).</summary>
        public static string Pick(List<string> lines)
        {
            if (lines == null || lines.Count == 0) return string.Empty;
            return lines[Random.Range(0, lines.Count)];
        }

        private void OnValidate()
        {
            if (shopSprite == null) Debug.LogWarning($"[{name}] Sprite de boutique manquant.", this);
            if (portraits.Count == 0) Debug.LogWarning($"[{name}] Aucun buste pour la vue vendeur.", this);
            if (browseSeconds.x > browseSeconds.y) Debug.LogError($"[{name}] Temps devant l'étagère : min > max.", this);
        }
    }
}
