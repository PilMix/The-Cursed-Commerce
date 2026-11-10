using UnityEngine;

namespace CursedCommerce.Config
{
    /// <summary>Règles de négociation au comptoir et effets des ventes sur la confiance et la réputation.</summary>
    [CreateAssetMenu(menuName = AssetMenuPaths.Settings + "Négociation", fileName = "Negotiation")]
    public class NegotiationConfig : ScriptableObject
    {
        [Header("Négociation")]
        [Tooltip("Bonus maximum sur le prix accepté par un acheteur quand la confiance est à 100 (%). " +
                 "À confiance 50 : la moitié.")]
        [Range(0, 100)] public int maxTrustMarkupPercent = 20;

        [Header("Humeur pendant la négociation (le caractère du client vient de sa personnalité)")]
        [Tooltip("Humeur perdue à chaque prix refusé, quel que soit l'écart (× sensibilité du client).")]
        [Min(0f)] public float moodLossPerRefusedOffer = 8f;

        [Tooltip("Humeur perdue en plus par point de % d'écart avec ce qu'il accepterait (× sensibilité). " +
                 "1 → un prix 20 % trop haut coûte 20 points d'humeur de plus.")]
        [Min(0f)] public float moodLossPerPercentGap = 1f;

        [Tooltip("Humeur gagnée au maximum quand ton prix est une bonne affaire pour lui.")]
        [Min(0f)] public float moodGainGoodDeal = 15f;

        [Tooltip("Humeur minimale à la fin d'une transaction pour que le client reparte satisfait (réputation +).")]
        [Range(0, 100)] public int satisfiedMoodThreshold = 50;

        [Header("Boutons de prix")]
        [Tooltip("Petit pas des boutons de prix (€).")]
        [Min(1)] public int priceStepSmall = 1;

        [Tooltip("Grand pas des boutons de prix (€).")]
        [Min(1)] public int priceStepLarge = 10;

        [Tooltip("Prix proposé par défaut à un client vendeur, en % de son prix demandé.")]
        [Range(0, 100)] public int defaultBuybackOfferPercent = 70;

        [Header("Effets d'une vente à un acheteur")]
        [Tooltip("Vendre à ce % de la cote ou moins est jugé honnête.")]
        [Range(0, 200)] public int fairPricePercent = 100;

        [Tooltip("Confiance gagnée pour une vente honnête.")]
        [Min(0)] public int trustGainFairSale = 2;

        [Tooltip("Au-delà de ce % de la cote, la vente est jugée abusive (même si le client accepte).")]
        [Range(100, 300)] public int overpricedPercent = 110;

        [Tooltip("Confiance perdue pour une vente abusive.")]
        [Min(0)] public int trustLossOverpriced = 3;

        [Header("Effets sur la réputation")]
        [Tooltip("Réputation gagnée pour chaque client reparti satisfait (vente ou rachat conclu).")]
        [Min(0)] public int reputationGainSatisfied = 1;

        [Tooltip("Confiance perdue quand un client refuse ton prix et s'en va.")]
        [Min(0)] public int trustLossRefused = 1;

        [Tooltip("Réputation perdue quand un client refuse ton prix et s'en va.")]
        [Min(0)] public int reputationLossRefused = 1;

        [Tooltip("Réputation perdue quand tu renvoies un client acheteur sans rien lui vendre.")]
        [Min(0)] public int reputationLossDismissedBuyer = 1;

        [Tooltip("Réputation perdue quand l'objet demandé n'est pas en stock.")]
        [Min(0)] public int reputationLossOutOfStock = 1;

        [Tooltip("Réputation perdue quand un client quitte la file, lassé d'attendre.")]
        [Min(0)] public int reputationLossImpatient = 1;
    }
}
