using CursedCommerce.Config;
using CursedCommerce.Core;
using CursedCommerce.Items;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.Tilemaps;

namespace CursedCommerce.Campaign
{
    /// <summary>
    /// Applique la campagne à la journée : mois en cours (décor, lumière, règles spéciales), événement du jour
    /// (tiré au matin, gardé dans la sauvegarde), effets des événements (livraison, panne, police, nuit sanglante).
    /// </summary>
    public class CampaignDirector : MonoBehaviour
    {
        [Header("Références")]
        [SerializeField] private GameController game;

        [Tooltip("Lumière globale 2D de la scène (ambiance des saisons, panne de courant).")]
        [SerializeField] private Light2D globalLight;

        [Tooltip("Tilemap du sol de la boutique (décor des saisons).")]
        [SerializeField] private Tilemap floorMap;

        [Tooltip("Tilemap des murs de la boutique.")]
        [SerializeField] private Tilemap wallMap;

        [Tooltip("Tuile de sol d'origine (remplacée par celle du mois).")]
        [SerializeField] private TileBase baseFloorTile;

        [Tooltip("Tuile de mur d'origine (remplacée par celle du mois).")]
        [SerializeField] private TileBase baseWallTile;

        private TileBase currentFloor;
        private TileBase currentWall;
        private string pendingDeliveryMessage;

        /// <summary>Mois (saison) du jour en cours, ou null s'il n'y a pas de campagne.</summary>
        public SeasonDefinition CurrentSeason { get; private set; }

        /// <summary>Événement du jour, ou null.</summary>
        public DayEventDefinition TodayEvent { get; private set; }

        private CampaignDefinition Campaign => game.Config.campaign;
        private int DaysPerMonth => game.Config.economy.daysPerMonth;

        /// <summary>Points de % d'entités en plus aujourd'hui (mois + nuit sanglante + tours du mode infini).</summary>
        public int EntityPercentBonus
        {
            get
            {
                int bonus = CurrentSeason != null ? CurrentSeason.entityPercentBonus : 0;
                if (TodayEvent != null && TodayEvent.kind == DayEventKind.BloodyNight) bonus += TodayEvent.entityPercentBonus;
                if (Campaign != null && game.State != null && game.State.infinite)
                {
                    bonus += Campaign.Loop(game.State.day, DaysPerMonth) * Campaign.infiniteEntityBonusPerLoop;
                }
                return bonus;
            }
        }

        public float CustomerMultiplier => CurrentSeason != null ? CurrentSeason.customerMultiplier : 1f;

        public float ExtraMoodLossPerSecond => CurrentSeason != null ? CurrentSeason.extraMoodLossPerSecond : 0f;

        public float BountyMultiplier => TodayEvent != null && TodayEvent.kind == DayEventKind.BloodyNight ? TodayEvent.bountyMultiplier : 1f;

        private void Awake()
        {
            currentFloor = baseFloorTile;
            currentWall = baseWallTile;
        }

        /// <summary>
        /// Avant la sauvegarde du matin : tire l'événement du jour (une seule fois par jour) et applique la livraison
        /// mystère au stock, pour qu'une journée rejouée retrouve le même événement.
        /// </summary>
        public void PrepareDay(RunState state)
        {
            pendingDeliveryMessage = null;
            if (Campaign == null) return;

            if (state.eventDay != state.day)
            {
                DayEventDefinition rolled = Campaign.RollEvent(state.day, () => Random.value);
                state.eventId = rolled != null ? rolled.Id : null;
                state.eventDay = state.day;
                state.eventDeliveryDone = false;
            }

            DayEventDefinition today = Campaign.FindEvent(state.eventId);
            if (today != null && today.kind == DayEventKind.MysteryDelivery && !state.eventDeliveryDone)
            {
                Deliver(state, today);
                state.eventDeliveryDone = true;
            }
        }

        private void Deliver(RunState state, DayEventDefinition dayEvent)
        {
            GameConfig config = game.Config;
            ItemDefinition item = config.itemCatalog.PickWeighted(state.day, true, Random.value);
            if (item == null) return;
            bool cursed = dayEvent.cursedCondition != null && Random.value * 100f < dayEvent.deliveryCursedChancePercent;
            ItemConditionDefinition condition = cursed ? dayEvent.cursedCondition : config.economy.standardCondition;
            if (condition == null) return;
            state.AddStock(item.Id, condition.Id, 1, 0);
            pendingDeliveryMessage = string.Format(config.texts.deliveryFormat, item.displayName);
        }

        /// <summary>Début de journée : mois, décor, lumière, annonces.</summary>
        public void ApplyDay(RunState state)
        {
            CurrentSeason = Campaign != null ? Campaign.SeasonFor(state.day, DaysPerMonth) : null;
            TodayEvent = Campaign != null ? Campaign.FindEvent(state.eventId) : null;

            ApplyTiles(CurrentSeason);
            if (globalLight != null)
            {
                globalLight.color = CurrentSeason != null ? CurrentSeason.ambientLight : Color.white;
                globalLight.intensity = TodayEvent != null && TodayEvent.kind == DayEventKind.PowerOutage ? TodayEvent.lightIntensity : 1f;
            }

            // Annonces : nouveau mois, événement, livraison.
            GameTexts texts = game.Config.texts;
            bool firstDayOfMonth = (state.day - 1) % Mathf.Max(1, DaysPerMonth) == 0;
            if (CurrentSeason != null && firstDayOfMonth)
            {
                string intro = string.Format(texts.seasonStartFormat, CurrentSeason.displayName);
                if (!string.IsNullOrEmpty(CurrentSeason.introText)) intro += "\n" + CurrentSeason.introText;
                game.ShowMessage(intro);
            }
            if (TodayEvent != null) game.ShowMessage(TodayEvent.announcement);
            if (!string.IsNullOrEmpty(pendingDeliveryMessage)) game.ShowMessage(pendingDeliveryMessage);
        }

        private void ApplyTiles(SeasonDefinition season)
        {
            TileBase floor = season != null && season.floorTile != null ? season.floorTile : baseFloorTile;
            TileBase wall = season != null && season.wallTile != null ? season.wallTile : baseWallTile;
            if (floorMap != null && currentFloor != null && floor != null && floor != currentFloor) floorMap.SwapTile(currentFloor, floor);
            if (wallMap != null && currentWall != null && wall != null && wall != currentWall) wallMap.SwapTile(currentWall, wall);
            currentFloor = floor;
            currentWall = wall;
        }

        /// <summary>
        /// Début de nuit : visite de la police (amende par objet faux ou maudit en stock).
        /// Renvoie une ligne à afficher sur l'écran de nuit (ou null).
        /// </summary>
        public string OnNightStart(RunState state, DayReport report)
        {
            if (TodayEvent == null || TodayEvent.kind != DayEventKind.PoliceInspection) return null;
            int suspicious = 0;
            foreach (StockEntry entry in state.stock)
            {
                ItemConditionDefinition condition = game.Config.itemCatalog.FindCondition(entry.conditionId);
                if (condition != null && (condition.isCursed || !condition.visibleToBuyers)) suspicious += entry.quantity;
            }
            GameTexts texts = game.Config.texts;
            if (suspicious == 0) return texts.policeClear;
            int fine = suspicious * TodayEvent.finePerSuspiciousItem;
            state.AddMoney(-fine);
            report.RecordFine(fine);
            return string.Format(texts.policeFineFormat, suspicious, fine);
        }
    }
}
