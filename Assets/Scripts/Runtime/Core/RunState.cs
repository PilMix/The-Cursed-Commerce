using System;
using System.Collections.Generic;
using CursedCommerce.Config;
using CursedCommerce.Items;
using UnityEngine;

namespace CursedCommerce.Core
{
    /// <summary>Origine des dégâts subis par le vendeur (détermine l'écran de fin en cas de mort).</summary>
    public enum DamageSource
    {
        /// <summary>Attaque hors vente (zombie qui atteint le comptoir…) → « YOU DIED ».</summary>
        Attack,

        /// <summary>Attaque déclenchée par une transaction avec un mimic → « COMMISSION FAILED ».</summary>
        Commission
    }

    /// <summary>Les différentes façons de terminer une partie ou une journée.</summary>
    public enum RunEnding
    {
        NoMoneyLeft,
        Died,
        CommissionFailed,
        ShopDeserted,
        Victory
    }

    /// <summary>Ligne de stock : un objet, un état, une quantité (identifiants stables des assets).</summary>
    [Serializable]
    public class StockEntry
    {
        public string itemId;
        public string conditionId;
        public int quantity;

        /// <summary>Somme payée pour les exemplaires de cette ligne (€), pour calculer la marge à la revente.</summary>
        public int totalCost;

        /// <summary>Coût moyen d'un exemplaire (€).</summary>
        public int AverageCost => quantity > 0 ? UnityEngine.Mathf.RoundToInt((float)totalCost / quantity) : 0;
    }

    /// <summary>Commande d'un client : il reviendra chercher un objet à un prix convenu.</summary>
    [Serializable]
    public class CustomerOrder
    {
        public string itemId;

        /// <summary>Jour où le client revient chercher l'objet.</summary>
        public int dueDay;

        /// <summary>Prix promis (€).</summary>
        public int price;
    }

    /// <summary>Résumé d'une journée terminée, gardé pour le registre (une page par jour).</summary>
    [Serializable]
    public class DayRecord
    {
        public int day;
        public string seasonName;
        public string eventName;

        /// <summary>Rumeur du jour (titre et texte), vide s'il n'y en avait pas.</summary>
        public string rumorName;
        public string rumorText;

        /// <summary>Texte de l'objectif du jour (vide = aucun) et résultat.</summary>
        public string objectiveText;
        public bool objectiveDone;

        public int sales;
        public int salesRevenue;
        public int salesMargin;
        public int purchases;
        public int purchasesSpent;
        public int bounties;
        public int fines;
        public int entitiesKilled;
        public int innocentsKilled;
        public int customersLost;
        public int rent;
        public int charges;
        public int startMoney;
        public int endMoney;
        public int startTrust;
        public int endTrust;
        public int startReputation;
        public int endReputation;

        public int Net => endMoney - startMoney;
    }

    /// <summary>Compteur par identifiant (créatures abattues, visites…), sérialisable en JSON.</summary>
    [Serializable]
    public class IdCount
    {
        public string id;
        public int count;
    }

    /// <summary>
    /// État d'une partie en cours : tout ce qui est sauvegardé au début de chaque journée.
    /// Classe de données pure (sans MonoBehaviour) pour être testable et sérialisable en JSON.
    /// </summary>
    [Serializable]
    public class RunState
    {
        public int day;
        public int money;
        public int trust;
        public int reputation;
        public int health;
        public int maxHealth;
        public int loadedAmmo;
        public int reserveAmmo;
        public int weaponLevel;
        public List<StockEntry> stock = new List<StockEntry>();

        /// <summary>Identifiant de la difficulté choisie pour cette partie.</summary>
        public string difficultyId;

        /// <summary>Le tutoriel du jour 1 a-t-il été terminé (ou passé) ?</summary>
        public bool tutorialDone;

        /// <summary>Améliorations de boutique achetées (identifiants).</summary>
        public List<string> upgradeIds = new List<string>();

        /// <summary>Tendances du marché : semaine de calcul, objets en vogue et boudés (identifiants).</summary>
        public int trendWeek;
        public List<string> hotItemIds = new List<string>();
        public List<string> coldItemIds = new List<string>();

        /// <summary>Commandes de clients en attente.</summary>
        public List<CustomerOrder> orders = new List<CustomerOrder>();

        /// <summary>Objectif du jour : identifiant, jour du tirage, progression, atteint ou non.</summary>
        public string objectiveId;
        public int objectiveDay;
        public int objectiveProgress;
        public bool objectiveDone;

        /// <summary>Vampires qui reviendront demain (servis aujourd'hui).</summary>
        public int vampireGuestsTomorrow;

        /// <summary>Argent payé en pièces anciennes (fantôme) : il tombe en poussière ce soir.</summary>
        public int vanishingCoins;

        /// <summary>Pellicules du Polaroid.</summary>
        public int films;

        /// <summary>Jour où l'interrupteur a été utilisé (une fois par jour).</summary>
        public int lightsOutDay;

        /// <summary>Carnet : lettres d'Armand trouvées, créatures connues, notes sur les réguliers.</summary>
        public List<string> foundLetterIds = new List<string>();
        public List<string> knownCreatureIds = new List<string>();
        public List<string> regularNotes = new List<string>();

        /// <summary>Conseils de première rencontre déjà montrés (identifiants des créatures, outils, événements…).</summary>
        public List<string> seenHintIds = new List<string>();

        /// <summary>Objets maudits vendus à Givre & Fils (fins multiples).</summary>
        public int soldToRival;

        /// <summary>Innocents abattus depuis le début de la partie (fins multiples).</summary>
        public int innocentsKilled;

        /// <summary>Clients réguliers abattus (ils ne reviendront plus).</summary>
        public List<string> deadRegularIds = new List<string>();

        /// <summary>Dernier mois dont l'histoire a été montrée (0 = aucun, pas même l'intro).</summary>
        public int storyMonthShown;

        /// <summary>Points de % d'entités en plus aujourd'hui (attirées par les objets maudits gardés la nuit).</summary>
        public int entityBonusPercent;

        /// <summary>Mode infini (débloqué après la campagne) : pas de victoire, on tient le plus longtemps possible.</summary>
        public bool infinite;

        /// <summary>Événement du jour (identifiant) et jour pour lequel il a été tiré (pour ne pas le retirer en rejouant).</summary>
        public string eventId;
        public int eventDay;

        /// <summary>Rumeur du jour (identifiant, vide = aucune) et jour pour lequel elle a été tirée.</summary>
        public string rumorId;
        public int rumorDay;

        /// <summary>Bestiaire : indices confirmés sur chaque créature (« créature|indice », noms des assets).</summary>
        public List<string> confirmedTells = new List<string>();

        /// <summary>La livraison mystère du jour a-t-elle déjà été ajoutée au stock ?</summary>
        public bool eventDeliveryDone;

        /// <summary>Registre : résumé de chaque journée terminée.</summary>
        public List<DayRecord> history = new List<DayRecord>();

        /// <summary>Registre : créatures et boss abattus (identifiant → nombre).</summary>
        public List<IdCount> killCounts = new List<IdCount>();

        /// <summary>Registre : visites des clients réguliers (identifiant → nombre).</summary>
        public List<IdCount> regularVisits = new List<IdCount>();

        /// <summary>Ajoute 1 au compteur <paramref name="id"/> de la liste.</summary>
        public static void Increment(List<IdCount> counts, string id)
        {
            if (string.IsNullOrEmpty(id)) return;
            foreach (IdCount entry in counts)
            {
                if (entry.id != id) continue;
                entry.count++;
                return;
            }
            counts.Add(new IdCount { id = id, count = 1 });
        }

        /// <summary>Valeur du compteur <paramref name="id"/> (0 s'il n'existe pas).</summary>
        public static int CountOf(List<IdCount> counts, string id)
        {
            foreach (IdCount entry in counts) if (entry.id == id) return entry.count;
            return 0;
        }

        /// <summary>Origine des derniers dégâts subis (non sauvegardé).</summary>
        [NonSerialized] public DamageSource lastDamageSource;

        /// <summary>Nouvelle partie au jour 1, d'après les réglages.</summary>
        public static RunState CreateNew(EconomyConfig economy, WeaponConfig weapon)
        {
            var state = new RunState
            {
                day = 1,
                money = economy.startingMoney,
                trust = economy.startingTrust,
                reputation = economy.startingReputation,
                health = economy.maxHealth,
                maxHealth = economy.maxHealth,
                loadedAmmo = weapon.magazineSize,
                reserveAmmo = weapon.startingReserveAmmo,
                weaponLevel = 0
            };

            if (economy.standardCondition != null)
            {
                foreach (ItemStack stack in economy.startingStock)
                {
                    if (stack.item != null) state.AddStock(stack.item.Id, economy.standardCondition.Id, stack.quantity, stack.item.wholesalePrice);
                }
            }
            return state;
        }

        // ------------------------------------------------------------ Stock

        /// <summary>Ajoute des exemplaires d'un objet dans un état donné, payés <paramref name="unitCost"/> € pièce.</summary>
        public void AddStock(string itemId, string conditionId, int quantity, int unitCost = 0)
        {
            if (quantity <= 0) return;
            StockEntry entry = FindEntry(itemId, conditionId);
            if (entry == null)
            {
                entry = new StockEntry { itemId = itemId, conditionId = conditionId };
                stock.Add(entry);
            }
            entry.quantity += quantity;
            entry.totalCost += unitCost * quantity;
        }

        /// <summary>Retire un exemplaire. Renvoie false s'il n'y en a pas.</summary>
        public bool RemoveStock(string itemId, string conditionId)
        {
            StockEntry entry = FindEntry(itemId, conditionId);
            if (entry == null) return false;
            entry.totalCost -= entry.AverageCost;
            entry.quantity--;
            if (entry.quantity <= 0) stock.Remove(entry);
            return true;
        }

        /// <summary>Coût moyen d'un exemplaire en stock (0 s'il n'y en a pas).</summary>
        public int StockUnitCost(string itemId, string conditionId)
        {
            StockEntry entry = FindEntry(itemId, conditionId);
            return entry != null ? entry.AverageCost : 0;
        }

        private StockEntry FindEntry(string itemId, string conditionId)
        {
            foreach (StockEntry entry in stock)
            {
                if (entry.itemId == itemId && entry.conditionId == conditionId) return entry;
            }
            return null;
        }

        /// <summary>Nombre d'exemplaires d'un objet, tous états confondus.</summary>
        public int CountStock(string itemId)
        {
            int count = 0;
            foreach (StockEntry entry in stock)
            {
                if (entry.itemId == itemId) count += entry.quantity;
            }
            return count;
        }

        public bool IsDead => health <= 0;

        /// <summary>Dépense si l'argent suffit. Renvoie false (sans rien changer) sinon.</summary>
        public bool TrySpend(int amount)
        {
            if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));
            if (money < amount) return false;
            money -= amount;
            return true;
        }

        /// <summary>Ajoute de l'argent (ou en retire si négatif, ex. amende : peut passer sous zéro).</summary>
        public void AddMoney(int amount)
        {
            money += amount;
        }

        public void ChangeTrust(int delta)
        {
            trust = Mathf.Clamp(trust + delta, 0, 100);
        }

        public void ChangeReputation(int delta)
        {
            reputation = Mathf.Clamp(reputation + delta, 0, 100);
        }

        public void TakeDamage(int amount, DamageSource source)
        {
            if (amount <= 0) return;
            health = Mathf.Max(0, health - amount);
            lastDamageSource = source;
        }

        public void Heal(int amount)
        {
            if (amount <= 0) return;
            health = Mathf.Min(maxHealth, health + amount);
        }

        /// <summary>Copie indépendante (pour sauvegarder un instantané).</summary>
        public RunState Clone()
        {
            return JsonUtility.FromJson<RunState>(JsonUtility.ToJson(this));
        }
    }
}
