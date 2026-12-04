using System;
using System.Collections.Generic;
using CursedCommerce.Combat;
using CursedCommerce.Config;
using CursedCommerce.Core;
using CursedCommerce.DayCycle;
using CursedCommerce.Items;
using CursedCommerce.Trading;
using UnityEngine;
using Random = UnityEngine.Random;

namespace CursedCommerce.Customers
{
    /// <summary>
    /// Fait vivre les clients en vue boutique : arrivées réparties sur la journée (clients, zombies, mimics),
    /// flânerie, file d'attente, patience, zombies qui foncent au comptoir, vagues, morts et départs.
    /// Le client en tête de file, arrivé au comptoir, est servi par CounterService.
    /// </summary>
    public class CustomerManager : MonoBehaviour
    {
        [Header("Références")]
        [SerializeField] private GameController game;
        [SerializeField] private ShopLayout layout;

        [Tooltip("Modèle de client (sprite, collision). Son apparence est remplacée par celle du type de client.")]
        [SerializeField] private Customer customerPrefab;

        [Tooltip("Parent des clients créés (rangement de la hiérarchie).")]
        [SerializeField] private Transform customersRoot;

        /// <summary>Déclenché quand un client disparaît (sorti ou abattu).</summary>
        public event Action<Customer> CustomerRemoved;

        /// <summary>Déclenché quand un zombie entre dans la boutique.</summary>
        public event Action<Customer> ZombieEntered;

        private readonly List<Customer> customers = new List<Customer>();
        private readonly List<Customer> queue = new List<Customer>();
        private readonly List<float> arrivalHours = new List<float>();
        private int pendingWaveZombies;
        private float waveTimer;
        private float zombieBonusPercent; // augmente à chaque zombie abattu, remis à zéro chaque matin
        private bool bossPending;         // un boss doit venir ce soir

        /// <summary>Client arrivé face au comptoir et prêt à être servi (ou null).</summary>
        public Customer CustomerAtCounter
        {
            get
            {
                if (queue.Count == 0) return null;
                Customer front = queue[0];
                return front.State == CustomerState.AtCounter ? front : null;
            }
        }

        public int CustomersInside => customers.Count;

        /// <summary>Y a-t-il un zombie vivant dans la boutique ?</summary>
        public bool AnyRusherInside
        {
            get
            {
                foreach (Customer customer in customers)
                {
                    if (customer.Type.behaviour == CustomerBehaviour.CounterRusher && !customer.IsDead) return true;
                }
                return false;
            }
        }

        private GameConfig Config => game.Config;

        private void Awake()
        {
            game.IsShopEmpty = () => customers.Count == 0 && pendingWaveZombies == 0 && !bossPending;
            game.DayStarted += PlanDay;
        }

        private void OnDestroy()
        {
            if (game != null) game.DayStarted -= PlanDay;
        }

        // ------------------------------------------------------------ Planning de la journée

        /// <summary>Prévoit les heures d'arrivée des visiteurs de la journée.</summary>
        private void PlanDay()
        {
            arrivalHours.Clear();
            pendingWaveZombies = 0;
            zombieBonusPercent = 0f;
            PlanSpecialVisits();
            bossPending = game.CampaignDirector != null && game.CampaignDirector.TodayBoss != null;
            DayScheduleConfig schedule = Config.daySchedule;
            TrafficConfig traffic = Config.traffic;
            int count = traffic.CustomersForDay(game.State.day, game.TotalDays, game.State.reputation);
            if (game.CampaignDirector != null) count = Mathf.RoundToInt(count * game.CampaignDirector.CustomerMultiplier);
            if (count <= 0) return;

            float morningLength = schedule.morningClosingHour - schedule.morningOpeningHour;
            float afternoonLength = schedule.afternoonClosingHour - schedule.afternoonOpeningHour;
            float openLength = morningLength + afternoonLength;
            float spacing = openLength / count;
            float jitter = traffic.arrivalJitterPercent / 100f;

            for (int i = 0; i < count; i++)
            {
                float openTime = (i + 0.5f + Random.Range(-jitter, jitter) * 0.5f) * spacing;
                openTime = Mathf.Clamp(openTime, 0f, openLength - 0.01f);
                float hour = openTime < morningLength
                    ? schedule.morningOpeningHour + openTime
                    : schedule.afternoonOpeningHour + (openTime - morningLength);
                arrivalHours.Add(hour);
            }
            arrivalHours.Sort();
        }

        private void Update()
        {
            if (game.State == null || game.IsRunEnded || game.InCombat) return;

            SpawnDueVisitors();
            SpawnWave();
            SpawnBoss();
            SpawnPlannedVisits();

            // Copie : la liste peut changer pendant la boucle (départs, morts).
            foreach (Customer customer in customers.ToArray()) UpdateCustomer(customer);
        }

        private void SpawnDueVisitors()
        {
            if (game.ClockPaused) return; // tutoriel : seuls les visiteurs préparés entrent
            DayClock clock = game.Clock;
            if (!clock.IsDoorOpen)
            {
                // Porte fermée : les arrivées prévues avant la fermeture sont perdues.
                arrivalHours.RemoveAll(hour => hour <= clock.Hour);
                return;
            }

            while (arrivalHours.Count > 0 && arrivalHours[0] <= clock.Hour)
            {
                if (customers.Count >= Config.traffic.maxCustomersInShop) return; // on attend qu'une place se libère
                arrivalHours.RemoveAt(0);
                int campaignBonus = game.CampaignDirector != null ? game.CampaignDirector.EntityPercentBonus : 0;
                DifficultyProfile difficulty = game.Difficulty;
                Spawn(CombatRules.PickArrivalType(Config.traffic, game.State.day, game.TotalDays, Random.value, zombieBonusPercent,
                    game.State.entityBonusPercent + campaignBonus,
                    difficulty != null ? difficulty.entityPercentMultiplier : 1f, difficulty != null ? difficulty.creatureDelayDays : 0,
                    game.CampaignDirector != null ? (System.Func<CustomerTypeDefinition, float>)game.CampaignDirector.CreatureBonusPercent : null));
            }
        }

        private void SpawnWave()
        {
            if (pendingWaveZombies <= 0 || Config.traffic.zombieCustomer == null) return;
            if (!game.Clock.IsDoorOpen)
            {
                pendingWaveZombies = 0; // porte fermée : la vague n'entre plus
                return;
            }
            if (customers.Count >= Config.traffic.maxCustomersInShop) return;
            waveTimer -= Time.deltaTime;
            if (waveTimer > 0f) return;
            waveTimer = Config.traffic.waveSpawnIntervalSeconds;
            pendingWaveZombies--;
            Spawn(Config.traffic.zombieCustomer);
        }

        /// <summary>Le boss du soir entre à l'heure prévue, déguisé en client, et va faire la queue.</summary>
        private void SpawnBoss()
        {
            if (!bossPending || game.ClockPaused) return;
            DayClock clock = game.Clock;
            if (!clock.IsDoorOpen)
            {
                // Porte fermée avant son heure (ne devrait pas arriver) : il ne viendra pas.
                if (clock.Hour >= Config.daySchedule.afternoonClosingHour) bossPending = false;
                return;
            }
            if (Config.bossFight == null || clock.Hour < Config.bossFight.arrivalHour) return;
            bossPending = false;

            Campaign.CampaignDirector campaign = game.CampaignDirector;
            BossDefinition boss = campaign.TodayBoss;
            CustomerTypeDefinition disguise = boss.disguise != null ? boss.disguise : Config.traffic.normalCustomer;
            Sprite portrait = boss.disguisePortrait != null ? boss.disguisePortrait
                : disguise.portraits.Count > 0 ? disguise.portraits[Random.Range(0, disguise.portraits.Count)] : null;
            Customer customer = CreateCustomer(disguise, portrait, TradeKind.CustomerBuys, null, null, 0);
            customer.name = "Boss_" + boss.name;
            customer.Boss = boss;
            customer.BossStrength = campaign.TodayBossStrength;
            customer.NoTalkAttack = true;
            customer.Patience = float.MaxValue;
            customer.SetShopSprite(boss.shopSprite);
            OnVisitorEntered(customer);
            TryJoinQueue(customer);
        }

        /// <summary>Hurlement : tous les clients humains (hors celui-ci) s'enfuient. Renvoie leur nombre.</summary>
        public int ScareAwayHumans(Customer screamer)
        {
            int fled = 0;
            foreach (Customer customer in customers.ToArray())
            {
                if (customer == screamer || customer.Type.isEntity || customer.State == CustomerState.Leaving) continue;
                SendAway(customer);
                fled++;
            }
            return fled;
        }

        /// <summary>Tous les clients présents (lecture seule) : interrupteur, thermomètre…</summary>
        public IReadOnlyList<Customer> Inside => customers;

        /// <summary>Le client disparaît sans conséquence (boss vaincu, qui s'évanouit).</summary>
        public void Vanish(Customer customer)
        {
            if (customer == null || !customers.Contains(customer)) return;
            Remove(customer);
        }

        // ------------------------------------------------------------ Apparition

        /// <param name="demo">Créature « de démonstration » (premier jour de son apparition) : tous ses indices,
        /// pas d'attaque pendant la discussion, indices fixes.</param>
        private void Spawn(CustomerTypeDefinition type, bool demo = false)
        {
            if (type == null) return;
            if (type.behaviour == CustomerBehaviour.CounterRusher)
            {
                Customer zombie = CreateCustomer(type, null, TradeKind.CustomerBuys, null, null, 0);
                zombie.State = CustomerState.Rushing;
                zombie.WalkTo(layout.counterAttackSpot != null ? layout.counterAttackSpot : layout.queueSlots[0], layout);
                ZombieEntered?.Invoke(zombie);
                return;
            }

            ItemCatalog catalog = Config.itemCatalog;
            bool isSeller = Random.Range(0, 100) < type.sellerChancePercent;
            RunState state = game.State;
            ItemDefinition item = catalog.PickWeighted(state.day, isSeller, Random.value,
                isSeller ? (System.Func<ItemDefinition, float>)null : i => MarketRules.DemandFactor(state, Config.market, i));
            if (item == null) return;

            CustomerPersonality personality = type.PickPersonality(Random.value);
            int offset = personality != null ? personality.pricePercentOffset : 0;
            ItemConditionDefinition brought = null;
            int personalPercent;
            if (isSeller)
            {
                // État imposé par le type (mimic : maudit), puis par la rumeur du jour (« une fausse GameBoy circule »).
                ItemConditionDefinition rumored = game.CampaignDirector != null ? game.CampaignDirector.RumorCondition(item, Random.value) : null;
                brought = type.forcedBroughtCondition != null ? type.forcedBroughtCondition
                    : rumored != null ? rumored : item.RollCondition(Random.value);
                personalPercent = Random.Range(item.sellerAskPercent.x, item.sellerAskPercent.y + 1) + offset;
            }
            else
            {
                personalPercent = Random.Range(item.buyerMaxPricePercent.x, item.buyerMaxPricePercent.y + 1) + offset;
            }
            personalPercent = Mathf.Max(5, personalPercent);

            Sprite portrait = type.portraits.Count > 0 ? type.portraits[Random.Range(0, type.portraits.Count)] : null;
            Customer customer = CreateCustomer(type, portrait, isSeller ? TradeKind.CustomerSells : TradeKind.CustomerBuys,
                item, brought, personalPercent);
            customer.SetTells(demo ? VisibleTells(type, type.tellPool) : RollTells(type));
            RollShopTells(customer);
            customer.TellsAlwaysBlink = !demo && TrafficConfig.Progress(game.State.day, game.TotalDays) >= type.allTellsBlinkFromProgress
                                        && type.allTellsBlinkFromProgress < 1f;
            if (demo)
            {
                customer.NoTalkAttack = true;
                customer.name = "Demo_" + type.name;
            }
            customer.Personality = personality;
            if (!isSeller) game.Report.RecordDemand(item.Id);
            OnVisitorEntered(customer);

            bool hasShopTells = customer.WillStare || customer.CirclesLeft > 0;
            if ((isSeller && !hasShopTells) || layout.shelfSpots.Count == 0)
            {
                TryJoinQueue(customer);
            }
            else
            {
                customer.State = CustomerState.Browsing;
                customer.BrowseTimer = Random.Range(type.browseSeconds.x, type.browseSeconds.y);
                customer.WalkTo(layout.shelfSpots[Random.Range(0, layout.shelfSpots.Count)], layout);
            }
        }

        /// <summary>
        /// Fait entrer un visiteur préparé à l'avance (tutoriel) : type, objet, état, caractère et indices imposés.
        /// </summary>
        public Customer SpawnScripted(CustomerTypeDefinition type, ItemDefinition item, bool isSeller,
            ItemConditionDefinition condition, CustomerPersonality personality, List<TellDefinition> tells, bool noTalkAttack)
        {
            if (type == null || item == null) return null;
            ItemConditionDefinition brought = null;
            int personalPercent;
            if (isSeller)
            {
                brought = condition != null ? condition : Config.economy.standardCondition;
                personalPercent = (item.sellerAskPercent.x + item.sellerAskPercent.y) / 2;
            }
            else
            {
                personalPercent = (item.buyerMaxPricePercent.x + item.buyerMaxPricePercent.y) / 2;
            }
            if (personality != null) personalPercent += personality.pricePercentOffset;

            Sprite portrait = type.portraits.Count > 0 ? type.portraits[0] : null;
            Customer customer = CreateCustomer(type, portrait, isSeller ? TradeKind.CustomerSells : TradeKind.CustomerBuys,
                item, brought, Mathf.Max(5, personalPercent));
            customer.SetTells(tells);
            customer.Personality = personality;
            customer.NoTalkAttack = noTalkAttack;
            if (!isSeller) game.Report.RecordDemand(item.Id);

            if (isSeller || layout.shelfSpots.Count == 0)
            {
                TryJoinQueue(customer);
            }
            else
            {
                customer.State = CustomerState.Browsing;
                customer.BrowseTimer = type.browseSeconds.x;
                customer.WalkTo(layout.shelfSpots[0], layout);
            }
            return customer;
        }

        /// <summary>Améliorations : le détecteur bipe quand une entité entre ; la caméra la repère parfois.</summary>
        private void OnVisitorEntered(Customer customer)
        {
            if (!customer.Type.isEntity && customer.Boss == null) return;
            if (game.OwnedUpgrade(Upgrades.ShopUpgradeKind.DoorDetector) != null)
            {
                AudioManager.Play(a => a.detectorBeep);
                game.ShowMessage(Config.texts.detectorAlert);
            }
            Upgrades.ShopUpgradeDefinition camera = game.OwnedUpgrade(Upgrades.ShopUpgradeKind.Camera);
            if (camera != null && customer.Boss == null && CombatRules.Roll(camera.cameraRevealChancePercent, Random.value))
            {
                customer.ShowCameraMark(camera.cameraMarkSprite);
            }
        }

        // ------------------------------------------------------------ Visites prévues : commandes et clients réguliers

        private struct PlannedVisit
        {
            public float hour;
            public CustomerTypeDefinition type;          // visiteur imposé (vampire revenu avec ses amis)
            public bool demo;                            // créature de démonstration (premier jour de son apparition)
            public RegularCustomerDefinition doubleOf;   // Double d'un client régulier
            public bool peddler;                         // le Colporteur et sa lettre
            public CustomerOrder order;
            public RegularCustomerDefinition regular;
            public RegularVisit visit;
        }

        private readonly List<PlannedVisit> plannedVisits = new List<PlannedVisit>();

        private void PlanSpecialVisits()
        {
            plannedVisits.Clear();
            DayScheduleConfig schedule = Config.daySchedule;
            foreach (CustomerOrder order in MarketRules.TakeDueOrders(game.State, game.State.day))
            {
                float hour = Random.Range(schedule.morningOpeningHour + 0.5f, schedule.afternoonClosingHour - 1.5f);
                plannedVisits.Add(new PlannedVisit { hour = hour, order = order });
            }
            foreach (RegularCustomerDefinition regular in Config.regulars)
            {
                if (regular == null || game.State.deadRegularIds.Contains(regular.Id)) continue;
                RegularVisit visit = regular.VisitOn(game.State.day);
                if (visit != null) plannedVisits.Add(new PlannedVisit { hour = visit.arrivalHour, regular = regular, visit = visit });
            }

            // Le Colporteur : il vend la prochaine lettre d'Armand, tous les N jours.
            Campaign.CampaignDefinition campaign = Config.campaign;
            if (campaign != null && campaign.peddler != null && campaign.letterItem != null && campaign.NextLetter(game.State) != null
                && game.State.day >= campaign.peddlerFromDay && (game.State.day - campaign.peddlerFromDay) % campaign.peddlerEveryDays == 0)
            {
                plannedVisits.Add(new PlannedVisit { hour = campaign.peddlerHour, peddler = true });
            }

            // Première apparition d'une créature : une « démonstration » entre le matin, avec tous ses indices.
            foreach (CustomerTypeDefinition type in TypesIntroducedToday())
            {
                if (type.introVisitOnFirstDay) plannedVisits.Add(new PlannedVisit { hour = type.introVisitHour, type = type, demo = true });
            }

            // Vampires servis hier : ils reviennent avec leurs amis.
            ExtraEntity vampire = Config.traffic.extraEntities.Find(e => e != null && e.type != null && e.type.friendsNextDayIfServed > 0);
            for (int i = 0; i < game.State.vampireGuestsTomorrow && vampire != null; i++)
            {
                plannedVisits.Add(new PlannedVisit { hour = Random.Range(schedule.afternoonOpeningHour, schedule.afternoonClosingHour - 1f), type = vampire.type });
            }
            game.State.vampireGuestsTomorrow = 0;

            // Le Double : il copie un régulier qui est déjà venu… mais qui n'est pas censé venir aujourd'hui.
            TrafficConfig traffic = Config.traffic;
            int delay = game.Difficulty != null ? game.Difficulty.creatureDelayDays : 0;
            if (traffic.doubleCustomer != null && game.State.day >= traffic.doubleFromDay + delay && CombatRules.Roll(traffic.doubleChancePercent, Random.value))
            {
                var candidates = new List<RegularCustomerDefinition>();
                foreach (RegularCustomerDefinition regular in Config.regulars)
                {
                    if (regular == null || game.State.deadRegularIds.Contains(regular.Id) || regular.VisitOn(game.State.day) != null) continue;
                    bool cameBefore = regular.visits.Exists(v => v != null && v.day < game.State.day);
                    if (cameBefore) candidates.Add(regular);
                }
                if (candidates.Count > 0)
                {
                    plannedVisits.Add(new PlannedVisit
                    {
                        hour = Random.Range(schedule.morningOpeningHour + 0.5f, schedule.afternoonClosingHour - 1.5f),
                        doubleOf = candidates[Random.Range(0, candidates.Count)]
                    });
                }
            }
        }

        /// <summary>Créatures dont c'est le premier jour d'apparition (selon la difficulté).</summary>
        public List<CustomerTypeDefinition> TypesIntroducedToday()
        {
            var result = new List<CustomerTypeDefinition>();
            TrafficConfig traffic = Config.traffic;
            int day = game.State.day;
            int delay = game.Difficulty != null ? game.Difficulty.creatureDelayDays : 0;
            if (traffic.mimicCustomer != null && day == traffic.mimicFromDay + delay) result.Add(traffic.mimicCustomer);
            if (traffic.zombieCustomer != null && day == traffic.zombieFromDay + delay) result.Add(traffic.zombieCustomer);
            foreach (ExtraEntity extra in traffic.extraEntities)
            {
                if (extra != null && extra.type != null && day == extra.fromDay + delay) result.Add(extra.type);
            }
            return result;
        }

        private void SpawnPlannedVisits()
        {
            if (plannedVisits.Count == 0 || game.ClockPaused) return;
            DayClock clock = game.Clock;
            if (!clock.IsDoorOpen) return; // ils attendent la réouverture (perdus si la journée se termine)
            for (int i = plannedVisits.Count - 1; i >= 0; i--)
            {
                PlannedVisit planned = plannedVisits[i];
                if (clock.Hour < planned.hour) continue;
                plannedVisits.RemoveAt(i);
                if (planned.order != null) SpawnOrderPickup(planned.order);
                else if (planned.type != null) Spawn(planned.type, planned.demo);
                else if (planned.doubleOf != null) SpawnDouble(planned.doubleOf);
                else if (planned.peddler) SpawnPeddler();
                else SpawnRegular(planned.regular, planned.visit);
            }
        }

        private void SpawnOrderPickup(CustomerOrder order)
        {
            ItemDefinition item = Config.itemCatalog.FindItem(order.itemId);
            if (item == null) return;
            Customer customer = SpawnScripted(Config.traffic.normalCustomer, item, false, null, null, null, true);
            if (customer == null) return;
            customer.Order = order;
            int reference = MarketRules.TrendPrice(game.State, Config.market, item);
            customer.SetPersonalPricePercent(Mathf.CeilToInt(order.price * 100f / Mathf.Max(1, reference)) + 2);
        }

        private void SpawnPeddler()
        {
            Campaign.CampaignDefinition campaign = Config.campaign;
            Customer customer = SpawnScripted(campaign.peddler, campaign.letterItem, true, Config.economy.standardCondition, null, null, true);
            if (customer != null) customer.name = "Peddler";
        }

        private void SpawnDouble(RegularCustomerDefinition original)
        {
            CustomerTypeDefinition type = Config.traffic.doubleCustomer;
            ItemDefinition item = Config.itemCatalog.PickWeighted(game.State.day, false, Random.value);
            if (item == null) return;
            Customer customer = SpawnScripted(type, item, false, null, original.personality, RollTells(type), false);
            if (customer == null) return;
            customer.name = "Double_" + original.displayName;
            customer.DoubleOf = original;
            customer.SetPortrait(original.portrait);
            ApplyBodyLook(customer);
            OnVisitorEntered(customer);
        }

        private void SpawnRegular(RegularCustomerDefinition regular, RegularVisit visit)
        {
            CustomerTypeDefinition type = visit.becomes != null ? visit.becomes : Config.traffic.normalCustomer;
            ItemDefinition item = visit.item != null ? visit.item : Config.itemCatalog.Items[0]; // visite sans échange : objet sans importance
            Customer customer = SpawnScripted(type, item, visit.isSeller, visit.condition, regular.personality, visit.tells,
                visit.becomes == null);
            if (customer == null) return;
            customer.name = "Regular_" + regular.displayName;
            customer.Regular = regular;
            customer.Visit = visit;
            customer.SetPortrait(regular.portrait);
            ApplyBodyLook(customer);
            if (visit.becomes != null) OnVisitorEntered(customer);
        }

        /// <summary>Donne au client le corps assorti à son buste (GameConfig.characterLooks), s'il existe.</summary>
        private void ApplyBodyLook(Customer customer)
        {
            Visuals.CharacterLook found = null;
            foreach (Visuals.CharacterLook look in Config.characterLooks)
            {
                if (look != null && look.portrait == customer.Portrait) { found = look; break; }
            }
            customer.ApplyBodyLook(found);
        }

        private Customer CreateCustomer(CustomerTypeDefinition type, Sprite portrait, TradeKind kind, ItemDefinition item,
            ItemConditionDefinition brought, int personalPercent)
        {
            Customer customer = Instantiate(customerPrefab, customersRoot);
            customer.name = item != null
                ? $"{type.name}_{(kind == TradeKind.CustomerSells ? "Seller" : "Buyer")}_{item.displayName}"
                : type.name;
            customer.Setup(type, portrait, kind, item, brought, personalPercent, layout.door);
            customer.ApplyLook();
            ApplyBodyLook(customer);
            customers.Add(customer);
            AudioManager.Play(a => a.doorBell);
            return customer;
        }

        /// <summary>Indices de visage : ceux du type (mimic), ou un faux indice selon la difficulté.</summary>
        private List<TellDefinition> RollTells(CustomerTypeDefinition type)
        {
            var result = new List<TellDefinition>();
            float progress = TrafficConfig.Progress(game.State.day, game.TotalDays);
            int count = type.RollTellCount(progress, Random.value);
            var pool = VisibleTells(type, type.tellPool);
            for (int i = 0; i < count && pool.Count > 0; i++)
            {
                int index = Random.Range(0, pool.Count);
                result.Add(pool[index]);
                pool.RemoveAt(index);
            }

            DifficultyProfile difficulty = game.Difficulty;
            List<TellDefinition> falsePool = VisibleTells(type, type.falseTellPool);
            if (result.Count == 0 && difficulty != null && falsePool.Count > 0
                && CombatRules.Roll(difficulty.falseTellChancePercent, Random.value))
            {
                result.Add(falsePool[Random.Range(0, falsePool.Count)]);
            }
            return result;
        }

        /// <summary>Indices qui peuvent se montrer aujourd'hui (la rumeur du jour peut en masquer un).</summary>
        private List<TellDefinition> VisibleTells(CustomerTypeDefinition type, List<TellDefinition> tells)
        {
            var visible = new List<TellDefinition>(tells);
            Campaign.CampaignDirector director = game.CampaignDirector;
            if (director != null) visible.RemoveAll(t => director.IsTellHidden(type, t));
            return visible;
        }

        // ------------------------------------------------------------ Comportements

        private void UpdateCustomer(Customer customer)
        {
            customer.InsideSeconds += Time.deltaTime;
            CustomerTypeDefinition next = customer.Type.transformInto;
            if (next != null && customer.InsideSeconds >= customer.Type.transformSeconds)
            {
                customer.TransformInto(next, RollTells(next));
                customer.ApplyLook();
            }

            switch (customer.State)
            {
                case CustomerState.Browsing:
                    UpdateBrowsing(customer);
                    break;

                case CustomerState.WaitingForQueue:
                    LosePatience(customer);
                    if (customer.State == CustomerState.WaitingForQueue) TryJoinQueue(customer);
                    break;

                case CustomerState.Queueing:
                    if (queue.Count > 0 && queue[0] == customer && !customer.IsWalking)
                    {
                        customer.State = CustomerState.AtCounter;
                        return;
                    }
                    LosePatience(customer);
                    break;

                case CustomerState.Rushing:
                    if (customer.IsWalking) return;
                    customer.State = CustomerState.Attacking;
                    customer.AttackTimer = 0.5f; // court temps de réaction avant la première morsure
                    break;

                case CustomerState.Attacking:
                    customer.AttackTimer -= Time.deltaTime;
                    if (customer.AttackTimer > 0f) return;
                    customer.AttackTimer = customer.Type.attackIntervalSeconds;
                    game.Hurt(customer.Type.attackDamage, DamageSource.Attack);
                    game.ShowMessage(string.Format(customer.Type.attackMessage, customer.Type.attackDamage));
                    break;

                case CustomerState.Leaving:
                    if (!customer.IsWalking) Remove(customer);
                    break;
            }
        }

        /// <summary>
        /// Flânerie aux rayons, avec les indices discrets des entités : tourner en rond (plusieurs rayons de suite)
        /// et fixer le vendeur (immobile) avant d'aller faire la queue.
        /// </summary>
        private void UpdateBrowsing(Customer customer)
        {
            if (customer.IsWalking) return;

            if (customer.StareTimer > 0f)
            {
                customer.StareTimer -= Time.deltaTime;
                if (customer.StareTimer <= 0f)
                {
                    customer.SetStaring(false);
                    TryJoinQueue(customer);
                }
                return;
            }

            customer.BrowseTimer -= Time.deltaTime;
            if (customer.BrowseTimer > 0f) return;

            if (customer.CirclesLeft > 0 && layout.shelfSpots.Count > 1)
            {
                customer.CirclesLeft--;
                ShopWaypoint next = layout.shelfSpots[Random.Range(0, layout.shelfSpots.Count)];
                if (next == customer.Node) next = layout.shelfSpots[(layout.shelfSpots.IndexOf(next) + 1) % layout.shelfSpots.Count];
                customer.BrowseTimer = 0.4f; // à peine un regard : il repart aussitôt
                customer.WalkTo(next, layout);
                return;
            }

            if (customer.WillStare)
            {
                customer.WillStare = false;
                customer.StareTimer = customer.Type.stareSeconds;
                customer.SetStaring(true);
                return;
            }

            TryJoinQueue(customer);
        }

        /// <summary>Tire les indices discrets de boutique d'un visiteur selon son type.</summary>
        private static void RollShopTells(Customer customer)
        {
            CustomerTypeDefinition type = customer.Type;
            customer.WillStare = CombatRules.Roll(type.stareChancePercent, Random.value);
            customer.CirclesLeft = CombatRules.Roll(type.circlingChancePercent, Random.value) ? type.circlingLaps : 0;
            if (CombatRules.Roll(type.oddShadowChancePercent, Random.value)) customer.SetOddShadow(type.oddShadowSprite);
        }

        private void TryJoinQueue(Customer customer)
        {
            if (queue.Count >= layout.queueSlots.Count)
            {
                customer.State = CustomerState.WaitingForQueue; // file pleine : il patiente là où il est
                return;
            }
            queue.Add(customer);
            customer.State = CustomerState.Queueing;
            customer.WalkTo(layout.queueSlots[queue.Count - 1], layout);
        }

        private void LosePatience(Customer customer)
        {
            if (customer.Boss != null) return; // le boss attend son heure
            customer.Patience -= Time.deltaTime;
            if (customer.Patience > 0f) return;
            game.State.ChangeReputation(-Config.negotiation.reputationLossImpatient);
            game.Report.RecordLostCustomer();
            game.ShowMessage(Config.texts.impatientLeftMessage);
            SendAway(customer);
        }

        // ------------------------------------------------------------ Départs et morts

        /// <summary>Le client quitte la boutique (après une transaction, un refus, ou par impatience).</summary>
        public void SendAway(Customer customer)
        {
            if (customer == null || customer.State == CustomerState.Leaving || customer.IsDead) return;
            LeaveQueue(customer);
            customer.State = CustomerState.Leaving;
            customer.WalkTo(layout.door, layout);
        }

        /// <summary>
        /// Un tir touche ce client. S'il meurt : conséquences (amende, prime…), éventuelle vague, disparition.
        /// Renvoie true si le client est abattu.
        /// </summary>
        public bool Shoot(Customer customer, int damage)
        {
            if (customer == null || customer.IsDead || !customers.Contains(customer)) return false;
            if (customer.Type.immuneToBullets)
            {
                game.ShowMessage(customer.Type.immuneMessage);
                return false;
            }
            if (!customer.TakeHit(damage)) return false;

            CustomerTypeDefinition type = customer.Type;
            if (customer.Regular != null && type == Config.traffic.normalCustomer && !game.State.deadRegularIds.Contains(customer.Regular.Id))
            {
                game.State.deadRegularIds.Add(customer.Regular.Id); // un innocent : il ne reviendra plus
            }
            if (!type.isEntity) game.State.innocentsKilled++;
            else
            {
                game.CountKill(type.name);
                game.LearnCreature(type, customer.SeenTells);
                if (game.CampaignDirector != null) game.CampaignDirector.Progress(Campaign.ObjectiveKind.KillEntities);
            }
            CombatRules.ApplyKill(game.State, type, game.CampaignDirector != null ? game.CampaignDirector.BountyMultiplier : 1f);
            game.Report.RecordKill(CombatRules.KillMoney(type, game.CampaignDirector != null ? game.CampaignDirector.BountyMultiplier : 1f), type != Config.traffic.normalCustomer);
            game.ShowMessage(string.Format(type.killMessage, Mathf.Abs(type.moneyOnKill)));

            if (type == Config.traffic.zombieCustomer) zombieBonusPercent += Config.traffic.zombiePercentBonusPerKill;

            if (type == Config.traffic.zombieCustomer && game.Clock.IsDoorOpen
                && CombatRules.Roll(Config.traffic.waveChancePercent, Random.value))
            {
                pendingWaveZombies += Config.traffic.WaveSize(game.State.day, game.TotalDays, Random.value);
                waveTimer = Config.traffic.waveSpawnIntervalSeconds;
                game.ShowMessage(Config.texts.waveMessage);
            }

            RemoveWithDeath(customer);
            return true;
        }

        private void LeaveQueue(Customer customer)
        {
            int index = queue.IndexOf(customer);
            if (index < 0) return;
            queue.RemoveAt(index);
            // Les suivants avancent d'une place.
            for (int i = index; i < queue.Count; i++)
            {
                queue[i].WalkTo(layout.queueSlots[i], layout);
                if (queue[i].State == CustomerState.AtCounter) queue[i].State = CustomerState.Queueing;
            }
        }

        /// <summary>Retire le client de la boutique et le laisse jouer son animation de mort avant de disparaître.</summary>
        private void RemoveWithDeath(Customer customer)
        {
            LeaveQueue(customer);
            customers.Remove(customer);
            CustomerRemoved?.Invoke(customer);
            customer.Die(() => { if (customer != null) Destroy(customer.gameObject); });
        }

        private void Remove(Customer customer)
        {
            LeaveQueue(customer);
            customers.Remove(customer);
            CustomerRemoved?.Invoke(customer);
            Destroy(customer.gameObject);
        }

        private void OnValidate()
        {
            if (game == null) Debug.LogWarning($"[{name}] CustomerManager : GameController non assigné.", this);
            if (layout == null) Debug.LogWarning($"[{name}] CustomerManager : ShopLayout non assigné.", this);
            if (customerPrefab == null) Debug.LogWarning($"[{name}] CustomerManager : modèle de client non assigné.", this);
        }
    }
}
