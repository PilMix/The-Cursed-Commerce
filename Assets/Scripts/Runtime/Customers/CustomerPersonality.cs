using CursedCommerce.Config;
using UnityEngine;

namespace CursedCommerce.Customers
{
    /// <summary>
    /// Caractère d'un client pour la négociation : facile, normal, coriace, radin pressé…
    /// Chaque client en tire un au hasard (selon les poids). Le joueur le devine à sa barre d'humeur.
    /// </summary>
    [CreateAssetMenu(menuName = AssetMenuPaths.Root + "Personnalité de client", fileName = "Personality_")]
    public class CustomerPersonality : ScriptableObject
    {
        [Tooltip("Nom de la personnalité (pour l'éditeur).")]
        public string displayName = "Normal";

        [Tooltip("Fréquence relative de cette personnalité parmi les clients.")]
        [Min(0f)] public float weight = 1f;

        [Header("Humeur (0 = furieux, 100 = ravi)")]
        [Tooltip("Humeur au début de la discussion (min / max).")]
        public Vector2Int startMood = new Vector2Int(60, 80);

        [Tooltip("Sensibilité : multiplie l'humeur perdue quand ton prix ne lui convient pas (0,5 = cool, 2 = susceptible).")]
        [Range(0.1f, 4f)] public float sensitivity = 1f;

        [Tooltip("Humeur perdue chaque seconde passée au comptoir (client pressé). 0 = patient.")]
        [Min(0f)] public float moodLossPerSecond;

        [Header("Prix")]
        [Tooltip("Décalage (en points de %) appliqué au prix maximum d'un acheteur et au prix demandé par un vendeur. " +
                 "+10 = paie plus cher / demande plus ; −10 = radin / brade moins.")]
        [Range(-50, 50)] public int pricePercentOffset;

        [Tooltip("Un vendeur accepte de descendre jusqu'à ce % sous son prix demandé.")]
        [Range(0, 90)] public int sellerFlexPercent = 20;

        [Tooltip("Un acheteur contre-propose ce % en dessous de son vrai maximum.")]
        [Range(0, 50)] public int buyerCounterDiscountPercent = 5;
    }
}
