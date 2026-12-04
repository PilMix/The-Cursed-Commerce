using System.Collections.Generic;
using CursedCommerce.Config;
using UnityEngine;

namespace CursedCommerce.Campaign
{
    /// <summary>
    /// La campagne : la suite des mois (saisons) et les événements possibles. Après le dernier mois, la partie est
    /// gagnée et le mode infini se débloque (les mois recommencent en boucle, de plus en plus durs).
    /// </summary>
    [CreateAssetMenu(menuName = AssetMenuPaths.Root + "Campagne", fileName = "Campaign")]
    public class CampaignDefinition : ScriptableObject
    {
        [Tooltip("Les mois de la campagne, dans l'ordre (1 mois = Économie > jours par mois).")]
        public List<SeasonDefinition> months = new List<SeasonDefinition>();

        [Tooltip("Événements pouvant tomber un jour donné.")]
        public List<DayEventDefinition> events = new List<DayEventDefinition>();

        [Header("Histoire")]
        [Tooltip("Pages affichées au tout début d'une nouvelle partie (avant le premier mois).")]
        public List<StoryPage> introPages = new List<StoryPage>();

        [Tooltip("Pages affichées après la victoire (fin de la campagne), avant l'écran de fin.")]
        public List<StoryPage> endingPages = new List<StoryPage>();

        [Header("Lettres d'Armand")]
        [Tooltip("Les lettres, trouvées dans l'ordre.")]
        public List<LetterDefinition> letters = new List<LetterDefinition>();

        [Tooltip("Chance de trouver la lettre suivante cachée dans un objet racheté à un client (%).")]
        [Range(0, 100)] public int letterInBuybackChancePercent = 5;

        [Tooltip("Le Colporteur (créature qui vend les lettres) : son type de client.")]
        public Customers.CustomerTypeDefinition peddler;

        [Tooltip("Objet « lettre scellée » qu'il vend (marqué « lettre d'histoire »).")]
        public Items.ItemDefinition letterItem;

        [Tooltip("Il passe tous les N jours, à partir du jour indiqué, tant qu'il reste des lettres.")]
        [Min(1)] public int peddlerEveryDays = 6;
        [Min(1)] public int peddlerFromDay = 4;

        [Tooltip("Heure de son passage.")]
        [Range(8f, 19f)] public float peddlerHour = 11f;

        [Header("Givre & Fils (boutique rivale)")]
        [Tooltip("À partir de ce jour, Givre & Fils propose la nuit de racheter tes objets maudits.")]
        [Min(1)] public int rivalFromDay = 29;

        [Tooltip("Prix de rachat, en % de la cote de chaque objet maudit.")]
        [Range(0, 300)] public int rivalPricePercent = 70;

        [Header("Objectifs du jour")]
        [Tooltip("Objectifs possibles (un tiré chaque matin parmi ceux disponibles).")]
        public List<DailyObjectiveDefinition> objectives = new List<DailyObjectiveDefinition>();

        [Tooltip("Chance qu'il y ait un objectif ce jour-là (%).")]
        [Range(0, 100)] public int objectiveChancePercent = 80;

        public DailyObjectiveDefinition FindObjective(string id)
        {
            foreach (DailyObjectiveDefinition objective in objectives)
            {
                if (objective != null && objective.Id == id) return objective;
            }
            return null;
        }

        /// <summary>Tire l'objectif du jour parmi ceux disponibles (jour atteint, amélioration possédée).</summary>
        public DailyObjectiveDefinition RollObjective(Core.RunState state, System.Func<float> random01)
        {
            if (random01() * 100f >= objectiveChancePercent) return null;
            var pool = new List<DailyObjectiveDefinition>();
            float total = 0f;
            foreach (DailyObjectiveDefinition objective in objectives)
            {
                if (objective == null || state.day < objective.minDay || objective.weight <= 0f) continue;
                if (objective.requiredUpgrade != null && !state.upgradeIds.Contains(objective.requiredUpgrade.Id)) continue;
                pool.Add(objective);
                total += objective.weight;
            }
            float roll = random01() * total;
            foreach (DailyObjectiveDefinition objective in pool)
            {
                roll -= objective.weight;
                if (roll < 0f) return objective;
            }
            return pool.Count > 0 ? pool[pool.Count - 1] : null;
        }

        [Header("Rumeurs du jour")]
        [Tooltip("Rumeurs possibles (règles temporaires annoncées le matin). Une au plus par jour, jamais un jour de boss, " +
                 "de nouveauté ou d'événement.")]
        public List<DailyRumorDefinition> rumors = new List<DailyRumorDefinition>();

        [Tooltip("Chance qu'une rumeur coure un jour sans boss, sans nouveauté et sans événement (%).")]
        [Range(0, 100)] public int rumorChancePercent = 40;

        [Tooltip("Premier jour où des rumeurs peuvent courir (avant : on apprend les bases).")]
        [Min(1)] public int rumorsFromDay = 11;

        public DailyRumorDefinition FindRumor(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            foreach (DailyRumorDefinition rumor in rumors)
            {
                if (rumor != null && rumor.Id == id) return rumor;
            }
            return null;
        }

        /// <summary>
        /// Tire la rumeur du jour parmi celles disponibles (jour, créature déjà apparue), selon leur poids.
        /// <paramref name="creatureArrived"/> dit si une créature est déjà apparue ce jour-là.
        /// </summary>
        public DailyRumorDefinition RollRumor(int day, System.Func<Customers.CustomerTypeDefinition, bool> creatureArrived,
            System.Func<float> random01, string yesterdayRumorId = null)
        {
            if (day < rumorsFromDay || random01() * 100f >= rumorChancePercent) return null;
            var pool = new List<DailyRumorDefinition>();
            float total = 0f;
            foreach (DailyRumorDefinition rumor in rumors)
            {
                if (rumor == null || !rumor.AvailableOn(day) || (!string.IsNullOrEmpty(yesterdayRumorId) && rumor.Id == yesterdayRumorId)) continue;
                if (rumor.requiresCreature != null && creatureArrived != null && !creatureArrived(rumor.requiresCreature)) continue;
                pool.Add(rumor);
                total += rumor.weight;
            }
            float roll = random01() * total;
            foreach (DailyRumorDefinition rumor in pool)
            {
                roll -= rumor.weight;
                if (roll < 0f) return rumor;
            }
            return pool.Count > 0 ? pool[pool.Count - 1] : null;
        }

        [Header("Fins")]
        [Tooltip("Fins possibles, essayées dans l'ordre : la première dont les conditions sont remplies est jouée.")]
        public List<EndingDefinition> endings = new List<EndingDefinition>();

        /// <summary>Prochaine lettre pas encore trouvée, ou null.</summary>
        public LetterDefinition NextLetter(Core.RunState state)
        {
            LetterDefinition next = null;
            foreach (LetterDefinition letter in letters)
            {
                if (letter == null || state.foundLetterIds.Contains(letter.Id)) continue;
                if (next == null || letter.order < next.order) next = letter;
            }
            return next;
        }

        public EndingDefinition PickEnding(Core.RunState state)
        {
            foreach (EndingDefinition ending in endings)
            {
                if (ending != null && ending.Matches(state)) return ending;
            }
            return null;
        }

        [Header("Mode infini")]
        [Tooltip("Points de % d'entités ajoutés à chaque tour complet des mois en mode infini.")]
        [Range(0, 50)] public int infiniteEntityBonusPerLoop = 5;

        /// <summary>Index du mois (0 = premier) pour un jour donné ; en boucle en mode infini.</summary>
        public int MonthIndex(int day, int daysPerMonth)
        {
            if (months.Count == 0) return 0;
            int index = (Mathf.Max(1, day) - 1) / Mathf.Max(1, daysPerMonth);
            return index % months.Count;
        }

        /// <summary>Nombre de tours complets de la campagne déjà faits (mode infini).</summary>
        public int Loop(int day, int daysPerMonth)
        {
            if (months.Count == 0) return 0;
            return (Mathf.Max(1, day) - 1) / Mathf.Max(1, daysPerMonth * months.Count);
        }

        public SeasonDefinition SeasonFor(int day, int daysPerMonth)
        {
            return months.Count == 0 ? null : months[MonthIndex(day, daysPerMonth)];
        }

        /// <summary>Durée totale de la campagne, en jours.</summary>
        public int TotalDays(int daysPerMonth) => Mathf.Max(1, months.Count) * Mathf.Max(1, daysPerMonth);

        /// <summary>Tire l'événement du jour (ou null), avec une valeur aléatoire par événement.</summary>
        public DayEventDefinition RollEvent(int day, System.Func<float> random01)
        {
            foreach (DayEventDefinition dayEvent in events)
            {
                if (dayEvent == null || day < dayEvent.minDay) continue;
                if (random01() * 100f < dayEvent.chancePercent) return dayEvent;
            }
            return null;
        }

        public DayEventDefinition FindEvent(string id)
        {
            foreach (DayEventDefinition dayEvent in events)
            {
                if (dayEvent != null && dayEvent.Id == id) return dayEvent;
            }
            return null;
        }
    }
}
