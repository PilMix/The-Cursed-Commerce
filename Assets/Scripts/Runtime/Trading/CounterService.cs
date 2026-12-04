using System.Collections.Generic;
using CursedCommerce.Combat;
using CursedCommerce.Config;
using CursedCommerce.Core;
using CursedCommerce.Customers;
using CursedCommerce.Interface;
using CursedCommerce.Items;
using CursedCommerce.Views;
using TMPro;
using UnityEngine;

namespace CursedCommerce.Trading
{
    /// <summary>
    /// Service au comptoir : accueille le client en tête de file, gère la négociation (PARLER),
    /// l'examen de l'objet apporté (EXAMINER) et applique les effets de la transaction.
    /// </summary>
    public class CounterService : MonoBehaviour
    {
        [Header("Références")]
        [SerializeField] private GameController game;
        [SerializeField] private CustomerManager customers;
        [SerializeField] private ViewManager viewManager;
        [SerializeField] private CounterPanel panel;
        [SerializeField] private CounterViewPresenter presenter;

        [Tooltip("Arme du vendeur (bouton TIRER).")]
        [SerializeField] private Combat.Gun gun;

        [Tooltip("Combats en QTE déclenchés par les attaques des entités.")]
        [SerializeField] private CombatController combat;

        [Tooltip("Polaroid (amélioration) : photo du client au comptoir.")]
        [SerializeField] private Visuals.PolaroidController polaroid;

        [Tooltip("Mini-jeu de fouille (loupe, lampe UV) en mode EXAMINER.")]
        [SerializeField] private ExamineSearch search;

        private readonly HashSet<ClueDefinition> foundClues = new HashSet<ClueDefinition>();

        [Tooltip("Combats de boss (écran d'esquive).")]
        [SerializeField] private BossFightController bossFight;

        [Tooltip("Délai entre l'arrivée en vue vendeur face à un boss et le début du combat (secondes réelles), " +
                 "le temps de lire sa réplique.")]
        [Min(0f)] [SerializeField] private float bossRevealDelay = 2f;

        private float bossRevealTimer = -1f;

        [Tooltip("Bouton « PARLER » affiché en vue boutique quand un client attend au comptoir : passe en vue vendeur.")]
        [SerializeField] private UnityEngine.UI.Button talkButton;

        [SerializeField] private TMP_Text talkButtonLabel;

        [Tooltip("Hauteur du bouton « PARLER » au-dessus des pieds du client, en tuiles (un personnage en mesure 4).")]
        [SerializeField] private float talkButtonHeightAboveFeet = 5f;

        [Tooltip("Délai avant le retour automatique à la boutique quand le client s'en va (secondes réelles), " +
                 "le temps de lire sa dernière réplique.")]
        [Min(0f)] [SerializeField] private float returnToShopDelay = 1.5f;

        private float returnTimer = -1f;

        [Tooltip("Alerte affichée en vue vendeur quand un zombie est dans la boutique.")]
        [SerializeField] private TMP_Text zombieAlert;

        /// <summary>Client actuellement servi au comptoir (ou null).</summary>
        public Customer CurrentCustomer => current;

        /// <summary>Le joueur est-il en mode EXAMINER ?</summary>
        public bool IsExamining => examining;

        private Customer current;
        private Negotiation negotiation;
        private ItemConditionDefinition saleCondition; // exemplaire vendu (acheteur) ou apporté (vendeur)
        private bool outOfStock;
        private int price;
        private bool examining;
        private ExaminationToolDefinition activeTool;

        private GameConfig Config => game.Config;
        private GameTexts Texts => game.Config.texts;
        private RunState State => game.State;

        private void Start()
        {
            NegotiationConfig rules = Config.negotiation;
            panel.Configure(Texts.talkMode, Texts.examineMode, Texts.backToShop, Texts.shoot, rules.priceStepSmall, rules.priceStepLarge);
            panel.ShootRequested = () => { if (current != null) gun.ShootAt(current); };
            var tools = new List<ExaminationToolDefinition>(Config.examinationTools);
            tools.Sort((a, b) => a.order.CompareTo(b.order));
            panel.BuildTools(tools);

            panel.PriceChangeRequested = delta => SetPrice(price + delta);
            panel.ProposeRequested = Propose;
            panel.AcceptCounterRequested = AcceptCounterOffer;
            panel.DismissRequested = Dismiss;
            panel.ExamineModeRequested = SetExamineMode;
            panel.ToolSelected = SelectTool;
            panel.BackRequested = () => viewManager.SwitchTo(ViewId.Shop);

            // On n'entre en vue vendeur qu'en « parlant » à un client présent au comptoir.
            viewManager.CounterViewAvailable = () => current != null;
            if (talkButton != null)
            {
                talkButtonLabel.text = Texts.talkToCustomer;
                talkButton.onClick.AddListener(() => { if (current != null) viewManager.SwitchTo(ViewId.Counter); });
            }

            if (polaroid != null)
            {
                polaroid.CurrentCustomer = () => current;
                polaroid.Photographed = ReactToPhoto;
            }

            viewManager.ViewChanged += OnViewChanged;
            customers.CustomerRemoved += OnCustomerRemoved;
            ShowNobody(Texts.nobodyAtCounter);
            OnViewChanged(viewManager.CurrentView);
            if (zombieAlert != null) zombieAlert.text = Texts.zombieAlert;
        }

        private void OnDestroy()
        {
            if (viewManager != null) viewManager.ViewChanged -= OnViewChanged;
            if (customers != null) customers.CustomerRemoved -= OnCustomerRemoved;
        }

        /// <summary>Client disparu (abattu au comptoir, par exemple) : le comptoir se vide.</summary>
        private void OnCustomerRemoved(Customer customer)
        {
            if (customer != current) return;
            if (search != null) search.Stop();
            current = null;
            negotiation = null;
            examining = false;
            ShowNobody(Texts.nobodyAtCounter);
            returnTimer = returnToShopDelay;
        }

        private void Update()
        {
            if (game.State == null) return;
            Customer atCounter = game.IsRunEnded ? null : customers.CustomerAtCounter;
            if (atCounter != null && atCounter != current) BeginService(atCounter);
            panel.SetShootAvailable(current != null && current.Boss == null && game.IsShopActive);
            UpdateBossReveal();
            UpdateTalkAttack();
            UpdateMood();
            UpdateEntityDiscretion();
            UpdateThermometer();
            if (search != null && search.IsSearching) UpdateSearchText();

            if (talkButton != null)
            {
                bool showTalk = current != null && viewManager.CurrentView == ViewId.Shop && game.IsShopActive;
                talkButton.gameObject.SetActive(showTalk);
                if (showTalk)
                {
                    // Le bouton flotte au-dessus de la tête du client au comptoir.
                    Vector3 above = current.transform.position + Vector3.up * talkButtonHeightAboveFeet;
                    talkButton.transform.position = viewManager.TargetCamera.WorldToScreenPoint(above);
                }
            }

            // Retour automatique à la boutique quand le client est parti.
            if (returnTimer >= 0f && !game.InCombat)
            {
                returnTimer -= Time.deltaTime;
                if (returnTimer < 0f) viewManager.SwitchTo(ViewId.Shop);
            }
            if (zombieAlert != null)
            {
                zombieAlert.gameObject.SetActive(viewManager.CurrentView == ViewId.Counter && customers.AnyRusherInside);
            }
        }

        private void OnViewChanged(ViewId view)
        {
            panel.SetVisible(view == ViewId.Counter);
        }

        // ------------------------------------------------------------ Début / fin de service

        private void BeginService(Customer customer)
        {
            if (customer.Boss != null)
            {
                BeginBossEncounter(customer);
                return;
            }
            current = customer;
            examining = false;
            activeTool = null;
            outOfStock = false;
            foundClues.Clear();
            if (search != null) search.Stop();
            RefreshToolLocks();
            negotiation = null;
            panel.SetFeedback(string.Empty);
            ItemDefinition item = customer.Item;
            NegotiationConfig rules = Config.negotiation;
            int reference = MarketRules.TrendPrice(State, Config.market, item); // cote du jour (tendance du marché)
            Upgrades.ShopUpgradeDefinition expert = game.OwnedUpgrade(Upgrades.ShopUpgradeKind.ExpertTools);
            customer.ExpertVerdict = expert != null && CombatRules.Roll(expert.verdictChancePercent, Random.value);

            if (customer.Kind == TradeKind.CustomerBuys)
            {
                saleCondition = StockService.PickConditionToSell(State, item, Config.itemCatalog);
                if (saleCondition == null)
                {
                    outOfStock = true;
                    panel.SetDialogue(string.Format(CustomerTypeDefinition.Pick(customer.Type.outOfStockLines), item.nameWithArticle));
                }
                else
                {
                    float visibleFactor = saleCondition.visibleToBuyers ? saleCondition.ValueFactor : 1f;
                    negotiation = Negotiation.ForBuyer(reference, visibleFactor, customer.PersonalPricePercent, State.trust, rules, ProfileOf(customer));
                    panel.SetDialogue(string.Format(CustomerTypeDefinition.Pick(customer.Type.buyGreetings), item.nameWithArticle));
                }
                price = customer.Order != null ? customer.Order.price : reference;
                if (customer.Order != null)
                {
                    panel.SetDialogue(outOfStock ? Texts.orderMissedLine : string.Format(Texts.orderPickupFormat, item.nameWithArticle, customer.Order.price));
                }
            }
            else
            {
                saleCondition = customer.BroughtCondition;
                negotiation = Negotiation.ForSeller(reference, customer.PersonalPricePercent, rules, ProfileOf(customer));
                panel.SetDialogue(string.Format(CustomerTypeDefinition.Pick(customer.Type.sellGreetings), item.nameWithArticle, negotiation.AskPrice));
                price = Mathf.RoundToInt(negotiation.AskPrice * rules.defaultBuybackOfferPercent / 100f);
            }

            // Double : il se présente sous le nom du régulier qu'il copie.
            if (customer.DoubleOf != null)
            {
                string line = customer.Kind == TradeKind.CustomerBuys && !outOfStock
                    ? string.Format(CustomerTypeDefinition.Pick(customer.Type.buyGreetings), item.nameWithArticle)
                    : string.Format(CustomerTypeDefinition.Pick(customer.Type.outOfStockLines), item.nameWithArticle);
                panel.SetDialogue(string.Format(Texts.regularLineFormat, customer.DoubleOf.displayName, line));
            }

            // Client régulier : sa propre réplique, précédée de son nom (et notée dans le carnet).
            if (customer.Visit != null && !string.IsNullOrEmpty(customer.Visit.greeting))
            {
                string line = string.Format(customer.Visit.greeting, item.nameWithArticle, negotiation != null ? negotiation.AskPrice : 0);
                panel.SetDialogue(string.Format(Texts.regularLineFormat, customer.Regular.displayName, line));
                game.NoteRegular(customer.Regular.displayName, line);
                game.MeetRegular(customer.Regular);
            }

            // Simple visite (huissier) : pas d'achat ni de vente, juste « Au revoir ».
            if (customer.Visit != null && customer.Visit.noTrade)
            {
                negotiation = null;
                outOfStock = false;
                panel.SetItemInfo(string.Empty);
                panel.SetPrice(string.Empty);
                panel.SetMargin(0, Texts.marginFormat, false);
                panel.SetTalkControls(false, string.Empty, null, true, Texts.goodbye);
                panel.ShowMode(false, false);
                presenter.ShowCustomer(customer.Portrait, null, customer.Tells, false);
                return;
            }

            presenter.ShowCustomer(customer.Portrait, item.icon, customer.Tells, customer.TellsAlwaysBlink);
            if (customer.Type.tellRevealSeconds > 0f && !customer.NoTalkAttack)
            {
                customer.VisibleTellCount = Mathf.FloorToInt(customer.CounterSeconds / (customer.Type.tellRevealSeconds * TellRevealScale));
                presenter.SetVisibleTellCount(customer.VisibleTellCount);
            }
            SetPrice(price);
            RefreshPanel();
        }

        /// <summary>Boss déguisé au comptoir : une réplique, puis le combat dès que le joueur vient lui parler.</summary>
        private void BeginBossEncounter(Customer customer)
        {
            current = customer;
            examining = false;
            outOfStock = false;
            negotiation = null;
            bossRevealTimer = -1f;
            ShowNobody(customer.Boss.greetingLine);
            presenter.ShowCustomer(customer.Portrait, null, customer.Tells, false);
        }

        private void UpdateBossReveal()
        {
            if (current == null || current.Boss == null || bossFight == null || bossFight.IsFighting) return;
            if (viewManager.CurrentView != ViewId.Counter || !game.IsShopActive)
            {
                bossRevealTimer = -1f;
                return;
            }
            if (bossRevealTimer < 0f) bossRevealTimer = bossRevealDelay;
            bossRevealTimer -= Time.deltaTime;
            if (bossRevealTimer > 0f) return;
            bossRevealTimer = -1f;
            bossFight.StartFight(current, won => { /* vaincu : OnCustomerRemoved libère le comptoir */ });
        }

        /// <summary>Le client repart : la dernière réplique reste affichée jusqu'au client suivant.</summary>
        private void EndService()
        {
            if (search != null) search.Stop();
            customers.SendAway(current);
            returnTimer = returnToShopDelay;
            current = null;
            negotiation = null;
            examining = false;
            presenter.ShowCustomer(null, null);
            panel.SetItemInfo(string.Empty);
            panel.SetPrice(string.Empty);
            panel.SetMargin(0, Texts.marginFormat, false);
            panel.SetTalkControls(false, string.Empty, null, false, string.Empty);
            panel.ShowMode(false, false);
        }

        private void ShowNobody(string line)
        {
            panel.SetDialogue(line);
            presenter.ShowCustomer(null, null);
            panel.SetItemInfo(string.Empty);
            panel.SetPrice(string.Empty);
            panel.SetMargin(0, Texts.marginFormat, false);
            panel.SetTalkControls(false, string.Empty, null, false, string.Empty);
            panel.ShowMode(false, false);
        }

        // ------------------------------------------------------------ Actions du joueur

        private void SetPrice(int value)
        {
            price = Mathf.Max(1, value);
            panel.SetPrice(string.Format(Texts.priceFormat, price));
            RefreshMargin();
        }

        /// <summary>
        /// Marge estimée : vente = prix proposé − prix payé pour l'exemplaire ;
        /// rachat = prix de revente (cote, si authentique) − prix proposé.
        /// </summary>
        private void RefreshMargin()
        {
            bool visible = current != null && negotiation != null && !negotiation.IsClosed;
            int margin = 0;
            if (visible)
            {
                margin = current.Kind == TradeKind.CustomerBuys
                    ? price - State.StockUnitCost(current.Item.Id, saleCondition.Id)
                    : MarketRules.TrendPrice(State, Config.market, current.Item) - price;
            }
            panel.SetMargin(margin, Texts.marginFormat, visible);
        }

        private void Propose()
        {
            if (current == null || negotiation == null || negotiation.IsClosed) return;
            if (current.Kind == TradeKind.CustomerSells && price > State.money)
            {
                panel.SetFeedback(Texts.cannotAffordPurchase);
                return;
            }

            panel.SetFeedback(string.Empty);
            OfferOutcome outcome = negotiation.Propose(price);
            CustomerTypeDefinition type = current.Type;
            switch (outcome)
            {
                case OfferOutcome.Accepted:
                    panel.SetDialogue(CustomerTypeDefinition.Pick(type.acceptLines));
                    Conclude(negotiation.AgreedPrice);
                    break;
                case OfferOutcome.CounterOffer:
                    if (type.erraticMoodJump > 0) negotiation.JumpMood(Random.Range(-type.erraticMoodJump, type.erraticMoodJump + 1));
                    panel.SetDialogue(string.Format(CustomerTypeDefinition.Pick(type.counterOfferLines), negotiation.PendingCounterOffer));
                    panel.SetFeedback(string.Format(Texts.refusalGapFormat, Mathf.RoundToInt(negotiation.LastGapPercent)));
                    RefreshPanel();
                    break;
                default:
                    panel.SetDialogue(CustomerTypeDefinition.Pick(type.refuseLines));
                    Snapshot();
                    State.ChangeTrust(-Config.negotiation.trustLossRefused);
                    State.ChangeReputation(-Config.negotiation.reputationLossRefused);
                    ExplainChanges(string.Empty, Texts.reasonVexed, string.Empty, Texts.reasonVexed,
                        string.Format(Texts.refusalGapFormat, Mathf.RoundToInt(negotiation.LastGapPercent)));
                    game.Report.RecordLostCustomer();
                    EndAfterRefusal();
                    break;
            }
        }

        private void AcceptCounterOffer()
        {
            if (current == null || negotiation == null || negotiation.PendingCounterOffer <= 0) return;
            if (current.Kind == TradeKind.CustomerSells && negotiation.PendingCounterOffer > State.money)
            {
                panel.SetFeedback(Texts.cannotAffordPurchase);
                return;
            }
            negotiation.AcceptCounterOffer();
            panel.SetDialogue(CustomerTypeDefinition.Pick(current.Type.acceptLines));
            Conclude(negotiation.AgreedPrice);
        }

        private void Conclude(int agreedPrice)
        {
            NegotiationConfig rules = Config.negotiation;
            AudioManager.Play(a => a.coins);
            Snapshot();

            // Lettre d'histoire (Colporteur) : elle va dans le carnet, pas dans le stock.
            if (current.Kind == TradeKind.CustomerSells && current.Item.isStoryLetter)
            {
                if (!State.TrySpend(agreedPrice))
                {
                    panel.SetFeedback(Texts.cannotAffordPurchase);
                    return;
                }
                game.FindNextLetter();
                negotiation = null;
                RefreshMargin();
                panel.SetTalkControls(false, string.Empty, null, false, string.Empty);
                EndService();
                return;
            }

            // Objet mimic : on l'a payé, mais il se jette sur le vendeur au lieu d'entrer en stock.
            if (current.Kind == TradeKind.CustomerSells && saleCondition != null && saleCondition.isLivingMimic)
            {
                if (!State.TrySpend(agreedPrice))
                {
                    panel.SetFeedback(Texts.cannotAffordPurchase);
                    return;
                }
                game.Report.RecordPurchase(agreedPrice);
                negotiation = null;
                RefreshMargin();
                panel.SetTalkControls(false, string.Empty, null, false, string.Empty);
                StartItemFight(saleCondition);
                return;
            }

            Campaign.CampaignDirector director = game.CampaignDirector;
            if (director != null)
            {
                director.Progress(current.Kind == TradeKind.CustomerBuys ? Campaign.ObjectiveKind.SellItems : Campaign.ObjectiveKind.BuyItems);
                if (negotiation != null && negotiation.IsSatisfied) director.Progress(Campaign.ObjectiveKind.SatisfyCustomers);
            }
            if (current.Kind == TradeKind.CustomerBuys)
            {
                game.Report.RecordSale(agreedPrice, State.StockUnitCost(current.Item.Id, saleCondition.Id));
                StockService.ApplySale(State, current.Item, saleCondition, agreedPrice, rules, negotiation.IsSatisfied);
                // Rumeur « la police contrôle les prix » : amende si on vend trop au-dessus du prix conseillé du jour.
                int overpriceFine = director != null && current.Order == null
                    ? director.OverpriceFine(agreedPrice, MarketRules.TrendPrice(State, Config.market, current.Item)) : 0;
                if (overpriceFine > 0)
                {
                    State.AddMoney(-overpriceFine);
                    game.Report.RecordFine(overpriceFine);
                    game.ShowMessage(string.Format(Texts.rumorOverpriceFineFormat, overpriceFine));
                }
            }
            else if (StockService.ApplyPurchase(State, current.Item, saleCondition, agreedPrice, rules, negotiation.IsSatisfied))
            {
                game.Report.RecordPurchase(agreedPrice);
                // Parfois, une lettre d'Armand est cachée dans l'objet racheté.
                if (Config.campaign != null && CombatRules.Roll(Config.campaign.letterInBuybackChancePercent, Random.value)) game.FindNextLetter();
            }
            else
            {
                panel.SetFeedback(Texts.cannotAffordPurchase);
            }

            if (current.Kind == TradeKind.CustomerBuys)
            {
                if (current.Type.vanishingPayment) State.vanishingCoins += agreedPrice; // pièces anciennes
                if (current.Type.friendsNextDayIfServed > 0)
                {
                    State.vampireGuestsTomorrow += current.Type.friendsNextDayIfServed;
                    game.ShowMessage(Texts.vampireServedMessage);
                }
            }

            ExplainChanges(Texts.reasonFairPrice, current.Kind == TradeKind.CustomerBuys ? Texts.reasonOverpriced : Texts.reasonBadItem,
                Texts.reasonSatisfied, Texts.reasonBadItem);

            if (current.Order != null && current.Kind == TradeKind.CustomerBuys && Config.market != null)
            {
                State.ChangeReputation(Config.market.orderFulfilledReputation);
                game.ShowMessage(string.Format(Texts.orderFulfilledFormat, Config.market.orderFulfilledReputation));
            }
            if (current.Visit != null && !string.IsNullOrEmpty(current.Visit.thanks))
            {
                panel.SetDialogue(string.Format(Texts.regularLineFormat, current.Regular.displayName, current.Visit.thanks));
            }

            // Une transaction conclue avec un mimic : il attaque (« COMMISSION FAILED » si c'est mortel).
            CustomerTypeDefinition type = current.Type;
            negotiation = null; // transaction terminée : plus de négociation possible pendant un éventuel combat
            RefreshMargin();
            panel.SetTalkControls(false, string.Empty, null, false, string.Empty);
            EndOrFight(type.attackOnDealChancePercent, type.dealAttackDamage, DamageSource.Commission, Texts.dealAttackAnnounce);
        }

        /// <summary>
        /// Entité au comptoir : à chaque intervalle, elle peut attaquer (plus le joueur traîne, plus c'est risqué).
        /// Le risque court dès qu'elle est au comptoir, que le joueur soit en train de lui parler ou non.
        /// </summary>
        private void UpdateTalkAttack()
        {
            if (current == null || game.IsRunEnded || !game.IsShopActive) return;
            CustomerTypeDefinition type = current.Type;
            if (type.talkAttackChancePercent <= 0 || current.NoTalkAttack) return;
            current.TalkAttackTimer += Time.deltaTime;
            if (current.TalkAttackTimer < type.talkAttackIntervalSeconds) return;
            current.TalkAttackTimer = 0f;
            if (!CombatRules.Roll(type.talkAttackChancePercent, Random.value)) return;
            StartFight(type.talkAttackDamage, DamageSource.Attack, Texts.talkAttackAnnounce);
        }

        /// <summary>
        /// Fin d'échange : l'entité peut attaquer (combat en QTE, le client part ensuite s'il survit),
        /// sinon le client s'en va tout de suite.
        /// </summary>
        private void EndOrFight(int attackChance, int damage, DamageSource source, string announce)
        {
            if (CombatRules.Roll(attackChance, Random.value)) StartFight(damage, source, announce);
            else EndService();
        }

        private void StartFight(int damage, DamageSource source, string announce)
        {
            game.ShowMessage(announce);
            Customer attacker = current;
            combat.StartCombat(attacker, damage, source, won =>
            {
                // Si elle s'est enfuie, le comptoir se libère (si elle est morte, OnCustomerRemoved s'en charge).
                if (!won && current == attacker) EndService();
            });
        }

        /// <summary>L'objet acheté est un mimic : combat en QTE contre l'objet (le client, lui, n'y est pour rien).</summary>
        private void StartItemFight(ItemConditionDefinition mimic)
        {
            game.ShowMessage(Texts.mimicItemAnnounce);
            Customer holder = current;
            CustomerTypeDefinition profile = Config.traffic.mimicCustomer != null ? Config.traffic.mimicCustomer : holder.Type;
            combat.StartCombat(holder, mimic.mimicAttackDamage, DamageSource.Commission, won =>
            {
                if (won)
                {
                    float bounty = game.CampaignDirector != null ? game.CampaignDirector.BountyMultiplier : 1f;
                    int money = Mathf.RoundToInt(mimic.mimicBounty * bounty);
                    State.AddMoney(money);
                    game.Report.RecordKill(money, true);
                    game.ShowMessage(string.Format(Texts.mimicItemWonFormat, money));
                }
                else
                {
                    game.ShowMessage(Texts.mimicItemEscaped);
                }
                if (current == holder) EndService();
            }, profile, false);
        }

        /// <summary>Fin d'échange par un refus ou un renvoi.</summary>
        private void EndAfterRefusal()
        {
            CustomerTypeDefinition type = current.Type;
            EndOrFight(type.attackOnRefusalChancePercent, type.refusalAttackDamage, DamageSource.Attack, Texts.refusalAttackAnnounce);
        }

        private void Dismiss()
        {
            if (current == null || current.Boss != null) return;
            if (current.Visit != null && current.Visit.noTrade)
            {
                EndService(); // l'huissier s'en va, sans conséquence
                return;
            }
            negotiation?.Abort();
            bool ordered = false;
            Snapshot();
            if (current.Kind == TradeKind.CustomerBuys)
            {
                MarketConfig market = Config.market;
                if (current.Order != null && outOfStock && market != null)
                {
                    State.ChangeReputation(-market.orderMissedReputation); // il était venu exprès
                }
                else if (outOfStock && current.Order == null && current.Visit == null && MarketRules.CanTakeOrder(State, market)
                         && State.day >= market.ordersFromDay
                         && current.Type == Config.traffic.normalCustomer && CombatRules.Roll(market.orderChancePercent, Random.value))
                {
                    CustomerOrder order = MarketRules.PlaceOrder(State, market, current.Item, State.day, Random.value);
                    panel.SetDialogue(string.Format(Texts.orderPlacedFormat, current.Item.nameWithArticle, order.dueDay - State.day, order.price));
                    ordered = true;
                }
                if (!ordered)
                {
                    game.Report.RecordLostCustomer();
                    State.ChangeReputation(outOfStock
                        ? -Config.negotiation.reputationLossOutOfStock
                        : -Config.negotiation.reputationLossDismissedBuyer);
                }
            }
            if (!outOfStock) panel.SetDialogue(CustomerTypeDefinition.Pick(current.Type.dismissedLines));
            ExplainChanges(string.Empty, string.Empty, string.Empty, outOfStock ? Texts.reasonOutOfStock : Texts.reasonDismissed);
            negotiation = null;
            panel.SetTalkControls(false, string.Empty, null, false, string.Empty);
            EndAfterRefusal();
        }

        private void SetExamineMode(bool examine)
        {
            if (current == null || current.Boss != null) return;
            examining = examine && current.Kind == TradeKind.CustomerSells;
            if (examining)
            {
                if (activeTool == null && Config.examinationTools.Count > 0) activeTool = FirstTool();
                ShowExamination();
            }
            else
            {
                if (search != null) search.Stop();
                presenter.HideExamine();
            }
            RefreshPanel();
        }

        private void SelectTool(ExaminationToolDefinition tool)
        {
            if (tool == null || !ToolAvailable(tool)) return;

            activeTool = tool;
            if (!examining) return;
            if (search != null) search.Stop();
            ShowExamination();
            // Un outil de fouille lance le mini-jeu dès qu'on le choisit (ou qu'on reclique dessus).
            if (tool.searchGame && search != null) StartSearch();
        }

        /// <summary>
        /// Entités discrètes : leurs indices de visage apparaissent un par un au fil du temps passé au comptoir,
        /// et leur ombre se dessine peu à peu sur le mur (plus nette quand on examine leur objet).
        /// </summary>
        private void UpdateEntityDiscretion()
        {
            if (current == null || current.Boss != null)
            {
                presenter.SetWallShadow(null, 0f);
                return;
            }
            CustomerTypeDefinition type = current.Type;
            if (game.IsShopActive) current.CounterSeconds += Time.deltaTime;

            // Fantôme : buste translucide qui tremble légèrement.
            presenter.SetBustAlpha(type.ghostly ? 0.72f + Mathf.Sin(Time.time * 7f) * 0.06f : 1f);

            // Hurleur : s'il reste trop longtemps au comptoir, il hurle et fait fuir les clients humains.
            if (type.screamAfterSeconds > 0f && current.CounterSeconds >= type.screamAfterSeconds && game.IsShopActive && !game.InCombat)
            {
                game.ShowMessage(type.screamMessage);
                AudioManager.Play(a => a.scream);
                game.RequestShake(0.6f);
                int fled = customers.ScareAwayHumans(current);
                State.ChangeReputation(-fled * type.screamReputationLossPerCustomer);
                panel.SetDialogue("AAAAAAAAAAAH !");
                EndService();
                return;
            }
            if (type.tellRevealSeconds > 0f && !current.NoTalkAttack && !examining)
            {
                current.VisibleTellCount = Mathf.FloorToInt(current.CounterSeconds / (type.tellRevealSeconds * TellRevealScale));
                presenter.SetVisibleTellCount(current.VisibleTellCount);
            }
            if (type.wallShadow != null)
            {
                float alpha = Mathf.Clamp01(current.CounterSeconds / type.wallShadowSeconds) * type.wallShadowMaxAlpha;
                if (examining) alpha += type.wallShadowExamineBonus;
                presenter.SetWallShadow(type.wallShadow, Mathf.Clamp01(alpha));
            }
            else presenter.SetWallShadow(null, 0f);
        }

        /// <summary>Le client réagit à la photo : réplique, humeur en baisse, et certaines entités attaquent aussitôt.</summary>
        private void ReactToPhoto(Customer customer)
        {
            if (customer != current || current == null) return;
            CustomerTypeDefinition type = customer.Type;
            string name = customer.DoubleOf != null ? customer.DoubleOf.displayName : customer.Regular != null ? customer.Regular.displayName : null;
            panel.SetDialogue(name != null ? string.Format(Texts.regularLineFormat, name, type.photoReaction) : type.photoReaction);
            if (negotiation != null && type.photoMoodLoss > 0) negotiation.LoseMood(type.photoMoodLoss);
            if (type.isEntity && !customer.NoTalkAttack && CombatRules.Roll(type.photoAttackChancePercent, Random.value))
            {
                StartFight(Mathf.Max(type.talkAttackDamage, 10), DamageSource.Attack, Texts.talkAttackAnnounce);
            }
        }

        /// <summary>Thermomètre : température du mois, moins le froid des entités présentes au comptoir.</summary>
        private void UpdateThermometer()
        {
            bool owned = game.OwnedUpgrade(Upgrades.ShopUpgradeKind.Thermometer) != null;
            if (!owned || current == null)
            {
                panel.SetThermometer(string.Empty, owned && viewManager.CurrentView == ViewId.Counter);
                if (owned) panel.SetThermometer(string.Format(Texts.thermometerFormat, BaseTemperature()), viewManager.CurrentView == ViewId.Counter);
                return;
            }
            float cold = current.Type.coldPresence * Mathf.Clamp01(current.CounterSeconds / 6f);
            float noise = Mathf.Sin(Time.time * 0.9f) * 0.4f;
            panel.SetThermometer(string.Format(Texts.thermometerFormat, BaseTemperature() - cold + noise), viewManager.CurrentView == ViewId.Counter);
        }

        private float BaseTemperature()
        {
            Campaign.SeasonDefinition season = game.CampaignDirector != null ? game.CampaignDirector.CurrentSeason : null;
            return season != null ? season.temperature : 19f;
        }

        private int trustBefore;
        private int reputationBefore;

        /// <summary>Mémorise confiance et réputation avant une action, pour en expliquer ensuite les changements.</summary>
        private void Snapshot()
        {
            trustBefore = State.trust;
            reputationBefore = State.reputation;
        }

        /// <summary>
        /// Explique au joueur ce que l'action vient de changer : « Confiance +2 (prix juste) · Réputation +1 (client content) ».
        /// </summary>
        private void ExplainChanges(string trustUpReason, string trustDownReason, string repUpReason, string repDownReason, string extra = null)
        {
            var parts = new List<string>();
            int trust = State.trust - trustBefore;
            int rep = State.reputation - reputationBefore;
            if (trust != 0) parts.Add(string.Format("{0} {1:+0;-0} ({2})", Texts.trustLabel, trust, trust > 0 ? trustUpReason : trustDownReason));
            if (rep != 0) parts.Add(string.Format("{0} {1:+0;-0} ({2})", Texts.reputationLabel, rep, rep > 0 ? repUpReason : repDownReason));
            string text = string.Join(" · ", parts);
            if (!string.IsNullOrEmpty(extra)) text = string.IsNullOrEmpty(text) ? extra : extra + "\n" + text;
            if (!string.IsNullOrEmpty(text)) panel.SetFeedback(text);
        }

        private float TellRevealScale => game.Difficulty != null ? game.Difficulty.tellRevealMultiplier : 1f;

        /// <summary>Outils verrouillés tant que leur amélioration n'est pas achetée (grisés, cadenas, infobulle).</summary>
        private void RefreshToolLocks()
        {
            foreach (ExaminationToolDefinition tool in Config.examinationTools)
            {
                if (tool == null) continue;
                Upgrades.ShopUpgradeDefinition unlock = Upgrades.UpgradeRules.UnlockFor(Config.shopUpgrades, tool);
                bool unlocked = ToolAvailable(tool);
                int month = unlock != null ? (unlock.minDay - 1) / Mathf.Max(1, Config.economy.daysPerMonth) + 1 : 1;
                panel.SetToolState(tool, unlocked, string.Format(Texts.toolLockedFormat, tool.displayName, month));
            }
        }

        /// <summary>Outil utilisable : débloqué (acheté). Le tutoriel n'en prête plus (il n'utilise que l'œil nu).</summary>
        private bool ToolAvailable(ExaminationToolDefinition tool)
        {
            return Upgrades.UpgradeRules.IsToolUnlocked(State, Config.shopUpgrades, tool);
        }

        private void StartSearch()
        {
            if (game.CampaignDirector != null) game.CampaignDirector.Progress(Campaign.ObjectiveKind.SearchItems);
            ExaminationToolDefinition tool = activeTool;
            search.Begin(tool, CluesFor(tool), foundClues, clue => ShowExamination(keepSearchAlpha: true), () =>
            {
                if (current == null || !examining || activeTool != tool) return;
                ShowExamination();
            });
            UpdateSearchText();
        }

        private void UpdateSearchText()
        {
            if (search == null || !search.IsSearching || activeTool == null) return;
            int count = 0;
            foreach (ClueDefinition clue in CluesFor(activeTool)) if (foundClues.Contains(clue)) count++;
            panel.SetClues(string.Format(Texts.searchProgressFormat, activeTool.displayName, Mathf.CeilToInt(search.TimeLeft), count)
                           + FoundLines(activeTool));
        }

        private List<ClueDefinition> CluesFor(ExaminationToolDefinition tool)
        {
            var result = new List<ClueDefinition>();
            ItemConditionOption option = current != null ? current.Item.FindOption(saleCondition) : null;
            if (option == null) return result;
            foreach (ClueDefinition clue in option.clues)
            {
                if (clue != null && clue.revealedBy == tool) result.Add(clue);
            }
            return result;
        }

        private string FoundLines(ExaminationToolDefinition tool)
        {
            var lines = new List<string>();
            foreach (ClueDefinition clue in CluesFor(tool))
            {
                if (!tool.searchGame || foundClues.Contains(clue)) lines.Add("• " + clue.description);
            }
            return lines.Count > 0 ? "\n" + string.Join("\n", lines) : string.Empty;
        }

        private void ShowExamination(bool keepSearchAlpha = false)
        {
            ItemDefinition item = current.Item;
            List<ClueDefinition> clues = CluesFor(activeTool);
            bool searchTool = activeTool != null && activeTool.searchGame;
            if (!keepSearchAlpha)
            {
                var overlays = new List<Sprite>();
                foreach (ClueDefinition clue in clues) overlays.Add(clue.overlay);
                Color tint = activeTool != null ? activeTool.objectTint : Color.white;
                presenter.ShowExamine(item.ExamineSprite, item.examineSprite != null, tint, overlays);
                // Outil de fouille : seuls les indices déjà trouvés restent visibles.
                for (int i = 0; i < clues.Count; i++) presenter.SetOverlayAlpha(i, !searchTool || foundClues.Contains(clues[i]) ? 1f : 0f);
            }

            string verdict = current.ExpertVerdict && saleCondition != null
                ? "\n" + string.Format(Texts.expertVerdictFormat, saleCondition.displayName)
                : string.Empty;
            if (search != null && search.IsSearching)
            {
                UpdateSearchText();
                return;
            }
            string found = FoundLines(activeTool);
            string text;
            if (!searchTool) text = activeTool != null ? activeTool.displayName + " :" + (found.Length > 0 ? found : "\n" + Texts.noClueWithTool) : string.Empty;
            else text = string.Format(Texts.searchStartFormat, activeTool.displayName) + (found.Length > 0 ? found : "\n" + Texts.searchNothing);
            panel.SetClues(text + verdict);
        }

        private ExaminationToolDefinition FirstTool()
        {
            ExaminationToolDefinition first = null;
            foreach (ExaminationToolDefinition tool in Config.examinationTools)
            {
                if (tool == null || !ToolAvailable(tool)) continue;
                if (first == null || tool.order < first.order) first = tool;
            }
            return first;
        }

        // ------------------------------------------------------------ Affichage

        /// <summary>Caractère du client pour la négociation (profil neutre s'il n'a pas de personnalité).</summary>
        private static NegotiatorProfile ProfileOf(Customer customer)
        {
            CustomerPersonality p = customer.Personality;
            if (p == null)
            {
                return new NegotiatorProfile { startMood = 70f, sensitivity = 1f, sellerFlexPercent = 20, buyerCounterDiscountPercent = 5 };
            }
            return new NegotiatorProfile
            {
                startMood = Random.Range(p.startMood.x, p.startMood.y + 1),
                sensitivity = p.sensitivity,
                sellerFlexPercent = p.sellerFlexPercent,
                buyerCounterDiscountPercent = p.buyerCounterDiscountPercent
            };
        }

        /// <summary>Humeur : baisse avec le temps pour un client pressé ; barre affichée à côté du client.</summary>
        private void UpdateMood()
        {
            bool open = current != null && negotiation != null && !negotiation.IsClosed;
            panel.SetMood(open ? negotiation.Mood / 100f : 0f, open);
            if (!open || !game.IsShopActive || current.Personality == null) return;

            float seasonLoss = game.CampaignDirector != null ? game.CampaignDirector.ExtraMoodLossPerSecond : 0f;
            if (negotiation.LoseMood((current.Personality.moodLossPerSecond + seasonLoss) * Time.deltaTime))
            {
                // Le client pressé craque et s'en va.
                panel.SetDialogue(CustomerTypeDefinition.Pick(current.Type.impatientLines));
                State.ChangeTrust(-Config.negotiation.trustLossRefused);
                State.ChangeReputation(-Config.negotiation.reputationLossRefused);
                game.Report.RecordLostCustomer();
                EndAfterRefusal();
            }
        }

        private void RefreshPanel()
        {
            if (current == null) return;
            ItemDefinition item = current.Item;
            bool isBuyer = current.Kind == TradeKind.CustomerBuys;

            int paid = saleCondition != null ? State.StockUnitCost(item.Id, saleCondition.Id) : 0;
            int reference = MarketRules.TrendPrice(State, Config.market, item);
            panel.SetItemInfo(isBuyer
                ? string.Format(Texts.buyerInfoFormat, item.displayName, item.newPrice, reference, paid, State.CountStock(item.Id))
                : string.Format(Texts.sellerInfoFormat, item.displayName, item.newPrice, reference, negotiation.AskPrice));
            RefreshMargin();

            bool canNegotiate = negotiation != null && !negotiation.IsClosed;
            string counterText = canNegotiate && negotiation.PendingCounterOffer > 0
                ? string.Format(Texts.acceptCounterFormat, negotiation.PendingCounterOffer)
                : null;
            panel.SetTalkControls(canNegotiate, isBuyer ? Texts.proposeSale : Texts.proposePurchase, counterText, true,
                outOfStock ? Texts.outOfStockAcknowledge : Texts.dismissCustomer);

            panel.ShowMode(examining, !isBuyer);
            if (isBuyer) panel.SetClues(Texts.nothingToExamine);
        }

        private void OnValidate()
        {
            if (game == null || customers == null || viewManager == null || panel == null || presenter == null)
            {
                Debug.LogWarning($"[{name}] CounterService : une référence de la scène n'est pas assignée.", this);
            }
        }
    }
}
