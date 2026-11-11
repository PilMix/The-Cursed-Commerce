using System;
using CursedCommerce.Config;
using UnityEngine;

namespace CursedCommerce.Trading
{
    /// <summary>Sens de la transaction, vu du client.</summary>
    public enum TradeKind
    {
        /// <summary>Le client achète un objet du stock : le joueur fixe un prix de vente.</summary>
        CustomerBuys,

        /// <summary>Le client vend un objet : le joueur propose un prix de rachat.</summary>
        CustomerSells
    }

    /// <summary>Réponse du client à une proposition de prix.</summary>
    public enum OfferOutcome
    {
        Accepted,
        CounterOffer,
        Refused
    }

    /// <summary>Caractère du client pour une négociation (tiré de sa personnalité).</summary>
    public struct NegotiatorProfile
    {
        public float startMood;
        public float sensitivity;
        public int sellerFlexPercent;
        public int buyerCounterDiscountPercent;
    }

    /// <summary>
    /// Négociation d'un prix avec un client, pilotée par son HUMEUR (0 = part furieux, 100 = ravi).
    /// Acheteur : accepte tout prix ≤ son maximum secret. Au-dessus, il contre-propose mais perd de l'humeur,
    /// d'autant plus que l'écart est grand et qu'il est susceptible. À 0, il part.
    /// Vendeur : symétrique (minimum secret sous son prix demandé).
    /// Classe pure (testable) : seuils dans NegotiationConfig, caractère dans NegotiatorProfile.
    /// </summary>
    public class Negotiation
    {
        private readonly NegotiationConfig config;
        private readonly NegotiatorProfile profile;

        public TradeKind Kind { get; }

        /// <summary>Maximum secret de l'acheteur, ou minimum secret du vendeur.</summary>
        public int SecretLimit { get; }

        /// <summary>Prix annoncé par un client vendeur (0 pour un acheteur).</summary>
        public int AskPrice { get; }

        /// <summary>Humeur actuelle (0..100).</summary>
        public float Mood { get; private set; }

        /// <summary>Dernière contre-offre du client (0 s'il n'y en a pas en cours).</summary>
        public int PendingCounterOffer { get; private set; }

        /// <summary>Prix final quand la transaction est conclue.</summary>
        public int AgreedPrice { get; private set; }

        public bool IsClosed { get; private set; }

        /// <summary>Le client repart-il content (humeur au-dessus du seuil) ?</summary>
        public bool IsSatisfied => Mood >= config.satisfiedMoodThreshold;

        private Negotiation(TradeKind kind, int secretLimit, int askPrice, NegotiationConfig config, NegotiatorProfile profile)
        {
            this.config = config ?? throw new ArgumentNullException(nameof(config));
            this.profile = profile;
            Kind = kind;
            SecretLimit = Mathf.Max(1, secretLimit);
            AskPrice = askPrice;
            Mood = Mathf.Clamp(profile.startMood, 1f, 100f);
        }

        /// <summary>
        /// Client acheteur. <paramref name="valueFactor"/> = valeur de l'exemplaire s'il la voit (1 sinon),
        /// <paramref name="personalPercent"/> = tirage dans la fourchette de l'objet (déjà décalé par la personnalité),
        /// <paramref name="trust"/> = 0..100.
        /// </summary>
        public static Negotiation ForBuyer(int basePrice, float valueFactor, int personalPercent, int trust,
            NegotiationConfig config, NegotiatorProfile profile)
        {
            float trustBonus = 1f + config.maxTrustMarkupPercent / 100f * Mathf.Clamp(trust, 0, 100) / 100f;
            int limit = Mathf.RoundToInt(basePrice * valueFactor * personalPercent / 100f * trustBonus);
            return new Negotiation(TradeKind.CustomerBuys, limit, 0, config, profile);
        }

        /// <summary>Client vendeur. <paramref name="askPercent"/> = tirage dans la fourchette de l'objet.</summary>
        public static Negotiation ForSeller(int basePrice, int askPercent, NegotiationConfig config, NegotiatorProfile profile)
        {
            int ask = Mathf.Max(1, Mathf.RoundToInt(basePrice * askPercent / 100f));
            int limit = Mathf.Max(1, Mathf.RoundToInt(ask * (1f - profile.sellerFlexPercent / 100f)));
            return new Negotiation(TradeKind.CustomerSells, limit, ask, config, profile);
        }

        /// <summary>Écart (en %) entre la dernière offre du joueur et ce que le client acceptait (positif = trop loin).</summary>
        public float LastGapPercent { get; private set; }

        /// <summary>Le joueur propose un prix.</summary>
        public OfferOutcome Propose(int price)
        {
            if (IsClosed) throw new InvalidOperationException("Négociation déjà terminée.");
            PendingCounterOffer = 0;

            // Écart en % entre ton prix et ce qu'il accepterait (positif = pas assez bien pour lui).
            float gapPercent = Kind == TradeKind.CustomerBuys
                ? 100f * (price - SecretLimit) / SecretLimit
                : 100f * (SecretLimit - price) / SecretLimit;
            LastGapPercent = gapPercent;

            if (gapPercent <= 0f)
            {
                // Bonne affaire pour lui : il est d'autant plus content que l'écart est grand.
                Mood = Mathf.Min(100f, Mood + Mathf.Min(config.moodGainGoodDeal, -gapPercent));
                return Close(price);
            }

            Mood -= (config.moodLossPerRefusedOffer + gapPercent * config.moodLossPerPercentGap) * profile.sensitivity;
            if (Mood <= 0f)
            {
                Mood = 0f;
                IsClosed = true;
                return OfferOutcome.Refused;
            }

            PendingCounterOffer = Kind == TradeKind.CustomerBuys
                ? Mathf.Max(1, Mathf.RoundToInt(SecretLimit * (1f - profile.buyerCounterDiscountPercent / 100f)))
                : Mathf.RoundToInt((SecretLimit + Mathf.Max(SecretLimit, AskPrice)) / 2f); // le vendeur coupe la poire en deux
            return OfferOutcome.CounterOffer;
        }

        /// <summary>Le joueur accepte la contre-offre en cours.</summary>
        public void AcceptCounterOffer()
        {
            if (IsClosed || PendingCounterOffer <= 0) throw new InvalidOperationException("Aucune contre-offre en cours.");
            Close(PendingCounterOffer);
        }

        /// <summary>Le temps passe (client pressé) : l'humeur baisse. Renvoie true s'il craque et part.</summary>
        /// <summary>Saut d'humeur sans fermer la discussion (client à l'humeur imprévisible).</summary>
        public void JumpMood(float delta)
        {
            if (IsClosed) return;
            Mood = Mathf.Clamp(Mood + delta, 5f, 100f);
        }

        public bool LoseMood(float amount)
        {
            if (IsClosed || amount <= 0f) return false;
            Mood = Mathf.Max(0f, Mood - amount);
            if (Mood > 0f) return false;
            IsClosed = true;
            return true;
        }

        /// <summary>Le joueur met fin à la discussion.</summary>
        public void Abort()
        {
            IsClosed = true;
            PendingCounterOffer = 0;
        }

        private OfferOutcome Close(int price)
        {
            AgreedPrice = price;
            IsClosed = true;
            PendingCounterOffer = 0;
            return OfferOutcome.Accepted;
        }
    }
}
