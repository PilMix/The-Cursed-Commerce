using System.Collections.Generic;

namespace CursedCommerce.Core
{
    /// <summary>
    /// Ce qui s'est passé pendant la journée (pour le bilan du soir et la demande observée).
    /// Classe pure, remise à zéro chaque matin. Non sauvegardée (une journée se rejoue depuis le matin).
    /// </summary>
    public class DayReport
    {
        public int StartMoney { get; private set; }
        public int Sales { get; private set; }
        public int SalesRevenue { get; private set; }
        public int SalesMargin { get; private set; }
        public int Purchases { get; private set; }
        public int PurchasesSpent { get; private set; }
        public int Bounties { get; private set; }
        public int Fines { get; private set; }
        public int EntitiesKilled { get; private set; }
        public int InnocentsKilled { get; private set; }
        public int CustomersLost { get; private set; }
        public int Rent { get; private set; }

        /// <summary>Nombre de clients ayant demandé chaque objet aujourd'hui (identifiant → nombre).</summary>
        public IReadOnlyDictionary<string, int> Demand => demand;

        private readonly Dictionary<string, int> demand = new Dictionary<string, int>();

        /// <summary>Confiance et réputation du matin (pour le bilan).</summary>
        public int StartTrust { get; private set; }
        public int StartReputation { get; private set; }

        public void Reset(int startMoney, int startTrust = 50, int startReputation = 50)
        {
            StartTrust = startTrust;
            StartReputation = startReputation;
            StartMoney = startMoney;
            Sales = SalesRevenue = SalesMargin = Purchases = PurchasesSpent = 0;
            Bounties = Fines = EntitiesKilled = InnocentsKilled = CustomersLost = Rent = Charges = 0;
            demand.Clear();
        }

        public void RecordSale(int price, int unitCost)
        {
            Sales++;
            SalesRevenue += price;
            SalesMargin += price - unitCost;
        }

        public void RecordPurchase(int price)
        {
            Purchases++;
            PurchasesSpent += price;
        }

        /// <summary>Un client abattu : <paramref name="money"/> &gt; 0 = prime, &lt; 0 = amende.</summary>
        public void RecordKill(int money, bool wasEntity)
        {
            if (money >= 0) Bounties += money;
            else Fines -= money;
            if (wasEntity) EntitiesKilled++;
            else InnocentsKilled++;
        }

        public void RecordLostCustomer() => CustomersLost++;

        /// <summary>Amende hors tir (visite de la police…).</summary>
        public void RecordFine(int amount) => Fines += amount;

        public void RecordRent(int amount) => Rent += amount;

        /// <summary>Charges du soir (électricité…).</summary>
        public int Charges { get; private set; }

        public void RecordCharges(int amount) => Charges += amount;

        public void RecordDemand(string itemId)
        {
            if (string.IsNullOrEmpty(itemId)) return;
            demand.TryGetValue(itemId, out int count);
            demand[itemId] = count + 1;
        }

        public int DemandFor(string itemId) => demand.TryGetValue(itemId, out int count) ? count : 0;

        /// <summary>Résumé de la journée pour le registre (les textes sont remplis par l'appelant).</summary>
        public DayRecord ToRecord(RunState state)
        {
            return new DayRecord
            {
                day = state.day,
                sales = Sales, salesRevenue = SalesRevenue, salesMargin = SalesMargin,
                purchases = Purchases, purchasesSpent = PurchasesSpent,
                bounties = Bounties, fines = Fines,
                entitiesKilled = EntitiesKilled, innocentsKilled = InnocentsKilled, customersLost = CustomersLost,
                rent = Rent, charges = Charges,
                startMoney = StartMoney, endMoney = state.money,
                startTrust = StartTrust, endTrust = state.trust,
                startReputation = StartReputation, endReputation = state.reputation,
            };
        }

        /// <summary>Gain (ou perte) net de la journée.</summary>
        public int Net(int currentMoney) => currentMoney - StartMoney;
    }
}
