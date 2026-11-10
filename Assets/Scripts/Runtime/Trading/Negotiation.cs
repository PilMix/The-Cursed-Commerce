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

    /// <summary>
    /// Négociation d'un prix avec un client. Classe pure (testable) : tous les seuils viennent des réglages.
    /// Acheteur : accepte tout prix ≤ son maximum secret ; un peu au-dessus, il contre-propose ; trop haut, il part.
    /// Vendeur : accepte toute offre ≥ son minimum secret ; un peu en dessous, il contre-propose ; trop bas, il part.
    /// </summary>
    public class Negotiation
    {
        private readonly NegotiationConfig config;

        public TradeKind Kind { get; }

        /// <summary>Maximum secret de l'acheteur, ou minimum secret du vendeur.</summary>
        public int SecretLimit { get; }

        /// <summary>Prix annoncé par un client vendeur (0 pour un acheteur).</summary>
        public int AskPrice { get; }

        public int CounterOffersLeft { get; private set; }

        /// <summary>Dernière contre-offre du client (0 s'il n'y en a pas en cours).</summary>
        public int PendingCounterOffer { get; private set; }

        /// <summary>Prix final quand la transaction est conclue.</summary>
        public int AgreedPrice { get; private set; }

        public bool IsClosed { get; private set; }

        private Negotiation(TradeKind kind, int secretLimit, int askPrice, NegotiationConfig config)
        {
            this.config = config ?? throw new ArgumentNullException(nameof(config));
            Kind = kind;
            SecretLimit = Mathf.Max(1, secretLimit);
            AskPrice = askPrice;
            CounterOffersLeft = config.maxCounterOffers;
        }

        /// <summary>
        /// Client acheteur. <paramref name="valueFactor"/> = valeur de l'exemplaire si l'acheteur la voit (1 sinon),
        /// <paramref name="personalPercent"/> = tirage dans la fourchette de l'objet, <paramref name="trust"/> = 0..100.
        /// </summary>
        public static Negotiation ForBuyer(int basePrice, float valueFactor, int personalPercent, int trust, NegotiationConfig config)
        {
            float trustBonus = 1f + config.maxTrustMarkupPercent / 100f * Mathf.Clamp(trust, 0, 100) / 100f;
            int limit = Mathf.RoundToInt(basePrice * valueFactor * personalPercent / 100f * trustBonus);
            return new Negotiation(TradeKind.CustomerBuys, limit, 0, config);
        }

        /// <summary>Client vendeur. <paramref name="askPercent"/> = tirage dans la fourchette de l'objet.</summary>
        public static Negotiation ForSeller(int basePrice, int askPercent, NegotiationConfig config)
        {
            int ask = Mathf.Max(1, Mathf.RoundToInt(basePrice * askPercent / 100f));
            int limit = Mathf.Max(1, Mathf.RoundToInt(ask * (1f - config.sellerFlexPercent / 100f)));
            return new Negotiation(TradeKind.CustomerSells, limit, ask, config);
        }

        /// <summary>Le joueur propose un prix.</summary>
        public OfferOutcome Propose(int price)
        {
            if (IsClosed) throw new InvalidOperationException("Négociation déjà terminée.");
            PendingCounterOffer = 0;
            float tolerance = config.counterOfferTolerancePercent / 100f;

            if (Kind == TradeKind.CustomerBuys)
            {
                if (price <= SecretLimit) return Close(price);
                if (CounterOffersLeft > 0 && price <= SecretLimit * (1f + tolerance))
                {
                    int counter = Mathf.RoundToInt(SecretLimit * (1f - config.buyerCounterDiscountPercent / 100f));
                    return Counter(Mathf.Max(1, counter));
                }
            }
            else
            {
                if (price >= SecretLimit) return Close(price);
                if (CounterOffersLeft > 0 && price >= SecretLimit * (1f - tolerance))
                {
                    // Le vendeur coupe la poire en deux entre son minimum et son prix demandé.
                    int counter = Mathf.RoundToInt((SecretLimit + Mathf.Max(SecretLimit, AskPrice)) / 2f);
                    return Counter(counter);
                }
            }

            IsClosed = true;
            return OfferOutcome.Refused;
        }

        /// <summary>Le joueur accepte la contre-offre en cours.</summary>
        public void AcceptCounterOffer()
        {
            if (IsClosed || PendingCounterOffer <= 0) throw new InvalidOperationException("Aucune contre-offre en cours.");
            Close(PendingCounterOffer);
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

        private OfferOutcome Counter(int counterPrice)
        {
            CounterOffersLeft--;
            PendingCounterOffer = counterPrice;
            return OfferOutcome.CounterOffer;
        }
    }
}
