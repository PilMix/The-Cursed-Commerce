using System;
using UnityEngine;

namespace CursedCommerce.Config
{
    /// <summary>Page d'aide du registre (titre + texte), modifiable dans l'Inspector.</summary>
    [Serializable]
    public class HelpPage
    {
        public string title;
        [TextArea(4, 14)] public string body;

        public HelpPage(string title, string body)
        {
            this.title = title;
            this.body = body;
        }
    }

    /// <summary>Titre et message d'un écran de fin.</summary>
    [Serializable]
    public class EndingText
    {
        [Tooltip("Grand titre de l'écran de fin.")]
        public string title;

        [Tooltip("Phrase d'explication sous le titre.")]
        [TextArea(2, 4)] public string message;

        public EndingText(string title, string message)
        {
            this.title = title;
            this.message = message;
        }
    }

    /// <summary>
    /// Tous les textes de l'interface, en français. Les « {0} », « {1} » sont remplacés en jeu par des valeurs
    /// (numéro du jour, prix…) : garde-les dans tes reformulations.
    /// </summary>
    [CreateAssetMenu(menuName = AssetMenuPaths.Settings + "Textes de l'interface", fileName = "GameTexts")]
    public class GameTexts : ScriptableObject
    {
        [Header("Barre d'infos (HUD)")]
        [Tooltip("{0} = numéro du jour.")] public string dayFormat = "Jour {0}";
        [Tooltip("{0} = heures, {1} = minutes.")] public string clockFormat = "{0:00}h{1:00}";
        [Tooltip("{0} = argent.")] public string moneyFormat = "{0} €";
        [Tooltip("{0} = confiance (0-100).")] public string trustFormat = "Confiance {0}";
        [Tooltip("{0} = réputation (0-100).")] public string reputationFormat = "Réputation {0}";
        [Tooltip("{0} = PV actuels, {1} = PV max.")] public string healthFormat = "PV {0}/{1}";
        [Tooltip("{0} = balles dans le barillet, {1} = balles en réserve.")] public string ammoFormat = "Balles {0} + {1}";

        [Header("Moments de la journée")]
        public string phaseMorning = "Matin";
        public string phaseClosing = "Fermeture";
        public string phaseLunchBreak = "Pause de midi";
        public string phaseAfternoon = "Après-midi";
        public string phaseNight = "Nuit";

        [Header("Écrans de pause et de nuit")]
        public string lunchBreakTitle = "Pause de midi";
        [Tooltip("{0} = numéro du jour.")] public string nightTitleFormat = "Nuit du jour {0}";
        [Tooltip("{0} = montant payé.")] public string rentPaidFormat = "Loyer payé ce soir : {0} €";
        [Tooltip("{0} = montant, {1} = nombre de jours avant l'échéance.")] public string rentUpcomingFormat = "Prochain loyer : {0} € dans {1} jour(s)";
        [Tooltip("{0} = nombre de balles, {1} = prix.")] public string buyAmmoFormat = "Acheter {0} balles ({1} €)";
        [Tooltip("{0} = PV rendus, {1} = prix.")] public string healFormat = "Se soigner +{0} PV ({1} €)";
        [Tooltip("{0} = dégâts ajoutés, {1} = prix.")] public string upgradeFormat = "Améliorer l'arme : dégâts +{0} ({1} €)";
        public string upgradeMaxed = "Arme déjà au maximum";
        public string healthFull = "PV déjà au maximum";
        public string notEnoughMoney = "Pas assez d'argent.";
        public string resumeAfternoon = "Rouvrir la boutique";
        [Tooltip("{0} = numéro du jour suivant.")] public string sleepFormat = "Dormir jusqu'au jour {0}";

        [Header("Boutique de nuit (onglets et cartes)")]
        public string tabServices = "Services";
        public string tabWholesaler = "Grossiste";
        public string tabWorkshop = "Atelier";
        [Tooltip("Bouton d'une carte. {0} = prix.")] public string cardPriceFormat = "{0} €";
        [Tooltip("{0} = balles chargées, {1} = réserve.")] public string ammoCardDescFormat = "Arme : {0} + {1} balles";
        [Tooltip("{0} = PV, {1} = PV max.")] public string healCardDescFormat = "Tes PV : {0} / {1}";
        public string weaponCardDesc = "Chargeur plus grand, frappe plus forte contre les boss.";
        [Tooltip("{0} = en stock, {1} = prix conseillé de revente.")] public string wholesalerCardDescFormat = "En stock : {0} · se revend ~{1} €";
        [Tooltip("{0} = pellicules en stock.")] public string filmCardDescFormat = "Tu en as {0}.";
        [Tooltip("{0} = état, {1} = quantité.")] public string repairCardDescFormat = "{0} ×{1} » Authentique";
        public string rivalCardTitle = "Givre & Fils";
        [Tooltip("{0} = semaine du mois, {1} = mois.")] public string lockedCardFormat = "Mois {1}, semaine {0}";
        public string ownedBadge = "Installé";
        public string inCartBadge = "Au panier";
        [Tooltip("{0} = quantité au panier.")] public string inCartCountBadge = "+{0} au panier";
        [Tooltip("Ligne d'argent sous le total. {0} = argent, {1} = après le panier.")] public string cartMoneyFormat = "Argent : {0} € » {1} €";
        [Tooltip("{0} = total du panier.")] public string cartTotalOnlyFormat = "Total : -{0} €";

        [Header("Panier (pause et nuit)")]
        public string cartTitle = "Panier";
        public string cartEmpty = "Panier vide : clique sur un achat pour l'ajouter.";
        [Tooltip("Ligne du panier. {0} = achat, {1} = prix (€).")] public string cartRowFormat = "{0} : -{1} €";
        [Tooltip("{0} = argent actuel, {1} = argent après le panier, {2} = total du panier (€).")]
        public string cartTotalFormat = "Total : -{2} €   Argent : {0} € > {1} €";
        [Tooltip("Bouton « continuer » quand le panier n'est pas vide. {0} = total, {1} = texte habituel.")]
        public string payAndContinueFormat = "Payer {0} € — {1}";
        public string cartNoMoney = "Pas assez d'argent pour l'ajouter au panier.";
        public string cartLimit = "Déjà dans le panier.";
        [Tooltip("{0} = nombre de balles.")] public string cartAmmoFormat = "{0} balles";
        [Tooltip("{0} = PV rendus.")] public string cartHealFormat = "Soin +{0} PV";
        [Tooltip("{0} = taille du paquet.")] public string cartFilmFormat = "Pellicules ×{0}";
        [Tooltip("{0} = objet.")] public string cartRepairFormat = "Réparation : {0}";
        [Tooltip("Ajouté à une ligne. {0} = quantité dans le panier.")] public string inCartFormat = "  <color=#e8c46a>(+{0} au panier)</color>";
        public string inCartTag = "  <color=#e8c46a>(au panier)</color>";
        [Tooltip("Amélioration pas encore disponible. {0} = nom, {1} = semaine, {2} = mois, {3} = jour.")]
        public string upgradeLockedFormat = "{0} — dès la semaine {1} (mois {2})";

        [Tooltip("{0} = PV perdus à cause des objets maudits en stock.")] public string curseNightFormat = "Les objets maudits du stock t'ont tourmenté : -{0} PV.";

        [Tooltip("{0} = points de % d'entités en plus demain.")]
        public string curseEntitiesFormat = "Les objets maudits du stock attirent les créatures : +{0} % d'entités demain.";

        [Header("Campagne et événements")]
        [Tooltip("HUD. {0} = jour, {1} = mois (saison).")] public string dayWithSeasonFormat = "Jour {0} — {1}";
        [Tooltip("Annonce du premier jour d'un mois. {0} = nom du mois.")] public string seasonStartFormat = "Un nouveau mois commence : {0}";
        [Tooltip("{0} = objet livré.")] public string deliveryFormat = "Livraison mystère : {0} ajouté(e) au stock. Examine-le…";
        [Tooltip("{0} = nombre d'objets suspects, {1} = amende (€).")] public string policeFineFormat = "La police a fouillé le stock : {0} objet(s) suspect(s), amende de {1} €.";
        public string policeClear = "La police a fouillé le stock : rien à signaler.";
        [Tooltip("Ajouté à l'écran de fin en mode infini. {0} = jours tenus.")] public string infiniteScoreFormat = "Tu as tenu {0} jours.";
        public string infiniteMode = "Mode infini";
        [Tooltip("Sous le bouton du mode infini.")] public string infiniteDescription = "Les mois s'enchaînent sans fin, de plus en plus dangereux.";

        [Header("Bilan de fin de journée")]
        [Tooltip("{0} = numéro du jour.")] public string reportTitleFormat = "Bilan du jour {0}";
        [Tooltip("{0} = nombre, {1} = recette (€), {2} = marge (€).")] public string reportSalesFormat = "Ventes : {0}  ({1} €, marge {2} €)";
        [Tooltip("{0} = nombre, {1} = dépensé (€).")] public string reportPurchasesFormat = "Rachats : {0}  (-{1} €)";
        [Tooltip("{0} = primes (€).")] public string reportBountiesFormat = "Primes : +{0} €";
        [Tooltip("{0} = amendes (€).")] public string reportFinesFormat = "Amendes : -{0} €";
        [Tooltip("{0} = entités abattues, {1} = innocents abattus.")] public string reportKillsFormat = "Entités abattues : {0}   |   Innocents abattus : {1}";
        [Tooltip("{0} = clients repartis sans rien (refus, impatience, rupture).")] public string reportLostFormat = "Clients perdus : {0}";
        [Tooltip("{0} = loyer payé ce soir (€).")] public string reportRentFormat = "Loyer : -{0} €";
        [Tooltip("{0} = charges du soir (€).")] public string reportChargesFormat = "Charges (électricité, chauffage) : -{0} €";
        [Tooltip("{0} = gain net signé (€).")] public string reportNetFormat = "Bilan net : {0} €";
        public string reportContinue = "Passer à la nuit";

        [Header("Stock (touche I en journée)")]
        public string stockTitle = "Stock";
        [Tooltip("{0} = objet, {1} = quantité, {2} = prix payé moyen (€), {3} = demandes du jour.")]
        public string stockRowFormat = "{0} ×{1}   payé ~{2} €   demandé {3}×";
        public string stockEmpty = "Le stock est vide.";
        public string stockHint = "[I] fermer";

        [Header("Grossiste (la nuit)")]
        public string wholesalerTitle = "Grossiste";
        [Tooltip("{0} = objet, {1} = quantité en stock.")] public string wholesalerRowFormat = "{0} (stock : {1})";
        [Tooltip("{0} = prix.")] public string wholesalerBuyFormat = "Acheter {0} €";

        [Header("Comptoir")]
        [Tooltip("Bouton affiché en vue boutique quand un client attend au comptoir : passe en vue vendeur.")]
        public string talkToCustomer = "PARLER";
        [Tooltip("Bouton de la vue vendeur pour revenir à la boutique.")]
        public string backToShop = "Retour boutique  [Tab]";
        public string nobodyAtCounter = "Personne au comptoir.";
        public string talkMode = "PARLER";
        public string examineMode = "EXAMINER";
        [Tooltip("Client acheteur. {0} = objet, {1} = prix neuf, {2} = cote (revente), {3} = prix payé pour l'exemplaire, {4} = quantité en stock.")]
        public string buyerInfoFormat = "Veut : {0}\nPrix neuf : {1} €  |  Prix conseillé : {2} €\nPayé : {3} €  |  En stock : {4}";
        [Tooltip("Client vendeur. {0} = objet, {1} = prix neuf, {2} = prix de revente si authentique, {3} = prix demandé.")]
        public string sellerInfoFormat = "Apporte : {0}\nPrix neuf : {1} €\nPrix conseillé (si authentique) : {2} €\nDemande : {3} €";
        [Tooltip("Marge sous le prix (vert si positive, rouge si négative). {0} = marge signée, ex. +5.")]
        public string marginFormat = "{0} €";
        [Tooltip("{0} = prix.")] public string priceFormat = "{0} €";
        public string proposeSale = "Proposer ce prix de vente";
        public string proposePurchase = "Proposer ce prix de rachat";
        [Tooltip("{0} = prix de la contre-offre.")] public string acceptCounterFormat = "Accepter sa contre-offre ({0} €)";
        public string dismissCustomer = "Renvoyer le client";
        public string outOfStockAcknowledge = "Désolé, je n'en ai plus";
        public string nothingToExamine = "Ce client vient acheter : rien à examiner.";
        public string noClueWithTool = "Rien de suspect avec cet outil.";
        public string cannotAffordPurchase = "Tu n'as pas assez d'argent pour ce rachat.";

        [Header("Tir et entités")]
        public string zombieAlert = "Un zombie est entré !  [Tab]";
        public string noAmmo = "Barillet vide ! [R] pour recharger";
        public string noReserve = "Plus aucune balle en réserve.";
        public string reloading = "Rechargement…";
        public string waveMessage = "Une vague de zombies déboule !";
        [Tooltip("Bouton de tir en vue vendeur.")] public string shoot = "TIRER";
        [Tooltip("Attaque pendant la discussion (annonce du combat).")] public string talkAttackAnnounce = "Le client se jette soudain sur toi !";
        [Tooltip("Attaque après une transaction conclue (annonce du combat).")] public string dealAttackAnnounce = "Le client se jette sur toi !";
        [Tooltip("Attaque après un refus ou un renvoi (annonce du combat).")] public string refusalAttackAnnounce = "Furieux, le client t'attaque !";

        [Header("Combat (QTE)")]
        public string combatTitle = "COMBAT !";
        [Tooltip("Consigne pendant un QTE.")] public string qteClickPrompt = "Clique sur la cible !";
        [Tooltip("Consigne du combat à la barre de timing.")] public string qteBarPrompt = "ESPACE ou CLIC quand le curseur est dans la zone !";
        [Tooltip("{0} = numéro du QTE, {1} = nombre total.")] public string qteProgressFormat = "Coup {0} / {1}";
        public string qteHit = "Touché !";
        public string qteMiss = "Raté !";
        [Tooltip("Tutoriel : le joueur a fini avec le client avant l'étape demandée.")]
        public string tutorialSkippedAhead = "Tu as été plus rapide que le tutoriel : on passe à la suite.";
        public string combatWon = "Tu as terrassé la créature !";
        [Tooltip("Combat. {0} = PV, {1} = PV max.")] public string combatHealthFormat = "PV {0} / {1}";
        [Tooltip("{0} = PV perdus pendant le combat.")] public string combatSurvived = "La créature s'enfuit… (-{0} PV)";

        [Header("Atelier (nuit)")]
        public string workshopTitle = "Atelier";
        public string workshopUpgradesHeader = "— Améliorations —";
        public string workshopRepairsHeader = "— Réparations —";
        [Tooltip("{0} = nom, {1} = description.")] public string upgradeRowFormat = "{0} : {1}";
        [Tooltip("{0} = nom.")] public string upgradeOwnedFormat = "{0} (installé)";
        [Tooltip("{0} = prix.")] public string upgradeBuyFormat = "{0} €";
        [Tooltip("{0} = objet, {1} = état, {2} = quantité.")] public string repairRowFormat = "{0} ({1}) ×{2}";
        [Tooltip("{0} = prix.")] public string repairButtonFormat = "Réparer {0} €";
        public string noRepairs = "Rien à réparer.";
        [Tooltip("{0} = nom de l'amélioration, {1} = prix.")] public string weaponUpgradeFormat = "Arme : {0} ({1} €)";

        [Header("Fouille et outils")]
        [Tooltip("{0} = outil, {1} = mois de déblocage.")]
        public string toolLockedFormat = "{0} : pas encore disponible. À acheter à l'atelier, la nuit, à partir du mois {1}.";
        [Tooltip("{0} = outil, {1} = secondes restantes, {2} = indices trouvés.")]
        public string searchProgressFormat = "{0} : fouille en cours… {1} s — indices trouvés : {2}\nBalaie l'objet avec la souris.";
        [Tooltip("{0} = outil.")] public string searchDoneFormat = "{0} : fouille terminée.";
        [Tooltip("{0} = outil.")] public string searchStartFormat = "{0} : clique de nouveau sur l'outil pour fouiller l'objet.";
        public string searchNothing = "Rien trouvé… pour l'instant.";

        [Header("Infobulles du HUD")]
        public string tipDay = "Jour et saison de la campagne.";
        public string tipClock = "Heure : la boutique ouvre de 8 h à 12 h et de 14 h à 20 h.";
        public string tipPhase = "Moment de la journée.";
        public string tipMoney = "Argent : paie le loyer chaque semaine, le stock, les munitions et les améliorations. À 0 avec un loyer dû : faillite.";
        public string tipTrust = "Confiance (0–100) : monte quand tes prix sont justes. Plus elle est haute, plus les acheteurs acceptent de payer cher.";
        public string tipReputation = "Réputation (0–100) : fait venir les clients. Elle baisse quand tu renvoies, déçois ou abats un client.";
        public string tipHealth = "Points de vie du vendeur. À 0 : la partie s'arrête (reprise au début du jour).";
        public string tipAmmo = "Balles dans le barillet + balles en réserve. R pour recharger.";
        public string legendTitle = "Que veulent dire les icônes ?";

        [Header("Améliorations en jeu")]
        public string detectorAlert = "Bip… le détecteur de la porte a réagi.";
        [Tooltip("{0} = état réel de l'objet.")] public string expertVerdictFormat = "Verdict de l'expert : {0}";

        [Header("Marché")]
        [Tooltip("{0} = objets en vogue, {1} = objets boudés.")] public string trendsFormat = "Tendances de la semaine : en vogue {0} ; boudés {1}.";
        public string trendsNone = "aucun";
        [Tooltip("{0} = liste des commandes.")] public string ordersFormat = "Commandes en attente : {0}";
        [Tooltip("{0} = objet, {1} = jour, {2} = prix.")] public string orderEntryFormat = "{0} (jour {1}, {2} €)";
        [Tooltip("{0} = objet (avec article), {1} = jours, {2} = prix.")]
        public string orderPlacedFormat = "Tant pis. Mettez-moi {0} de côté, je repasse dans {1} jours : je vous en donnerai {2} €.";
        [Tooltip("{0} = objet (avec article), {1} = prix.")]
        public string orderPickupFormat = "Je viens chercher ma commande : {0}, pour {1} € comme convenu.";
        public string orderMissedLine = "Vous ne l'avez toujours pas ? On ne peut vraiment pas compter sur vous.";
        [Tooltip("{0} = réputation gagnée.")] public string orderFulfilledFormat = "Commande honorée ! Réputation +{0}";

        [Header("Objets mimics")]
        public string mimicItemAnnounce = "L'objet bouge… C'EST UN MIMIC !";
        [Tooltip("{0} = argent gagné.")] public string mimicItemWonFormat = "Tu as détruit l'objet mimic ! +{0} €";
        public string mimicItemEscaped = "L'objet mimic a filé sous les étagères… et s'est enfui.";

        [Header("Interrupteur, Polaroid, thermomètre")]
        public string lightsOutButton = "Éteindre la lumière";
        [Tooltip("{0} = secondes restantes.")] public string lightsOutActiveFormat = "Noir… {0} s";
        public string lightsOutUsed = "Interrupteur : déjà utilisé aujourd'hui.";
        [Tooltip("{0} = pellicules restantes.")] public string photoButtonFormat = "PHOTO ({0})";
        public string noFilm = "Plus de pellicule ! (à racheter la nuit, à l'atelier)";
        public string photoDeveloping = "La photo se développe…";
        public string photoUncertain = "La photo est floue… impossible de conclure.";
        public string photoNobody = "Sur la photo… il n'y a personne au comptoir.";
        public string photoNormal = "Sur la photo : un client tout à fait ordinaire.";
        public string photoTrueForm = "Sur la photo… CE N'EST PAS HUMAIN.";
        [Tooltip("{0} = paquet, {1} = pellicules en stock.")] public string filmRowFormat = "Pellicules ×{0} (tu en as {1})";
        [Tooltip("{0} = température (°C).")] public string thermometerFormat = "Thermomètre : {0:0.0} °C";

        [Header("Objectifs du jour et avance rapide")]
        [Tooltip("{0} = objectif, {1} = récompense.")] public string objectiveAnnounceFormat = "Objectif du jour : {0} ({1})";
        [Tooltip("{0} = €, {1} = réputation.")] public string objectiveRewardFormat = "+{0} €, réputation +{1}";
        [Tooltip("{0} = récompense.")] public string objectiveDoneFormat = "Objectif du jour atteint ! {0}";
        [Tooltip("{0} = objectif, {1} = progression, {2} = but.")] public string objectiveHudFormat = "Objectif : {0} ({1}/{2})";
        [Tooltip("{0} = objectif.")] public string objectiveHudNightFormat = "Objectif : {0} (vérifié ce soir)";
        [Tooltip("{0} = objectif.")] public string objectiveHudDoneFormat = "Objectif atteint : {0}";
        [Tooltip("{0} = objectif.")] public string objectiveNightDoneFormat = "Objectif du jour réussi : {0}";
        [Tooltip("{0} = objectif.")] public string objectiveNightFailedFormat = "Objectif du jour manqué : {0}";
        public string fastForwardOff = ">> Accélérer (F)";
        public string fastForwardOn = ">> Accéléré ! (F)";

        [Header("Explications (économie lisible)")]
        public string reasonFairPrice = "prix juste";
        public string reasonOverpriced = "prix trop élevé";
        public string reasonBadItem = "objet douteux revendu";
        public string reasonSatisfied = "client content";
        public string reasonVexed = "client vexé";
        public string reasonDismissed = "client renvoyé";
        public string reasonOutOfStock = "objet en rupture";
        [Tooltip("{0} = écart en %.")] public string refusalGapFormat = "Ton prix était environ {0} % trop loin de ce qu'il acceptait.";
        public string trustLabel = "Confiance";
        public string reputationLabel = "Réputation";
        public string impatientLeftMessage = "Un client est parti, lassé d'attendre (réputation -1).";
        [Tooltip("{0} = valeur du matin, {1} = valeur du soir, {2} = écart signé.")] public string reportTrustFormat = "Confiance : {0} » {1} ({2})";
        [Tooltip("{0} = valeur du matin, {1} = valeur du soir, {2} = écart signé.")] public string reportReputationFormat = "Réputation : {0} » {1} ({2})";

        [Header("Nouveautés")]
        [Tooltip("{0} = nom de l'amélioration.")] public string newInWorkshopFormat = "Nouveau à l'atelier ce soir : {0}.";

        [Header("Carnet et histoire")]
        [Tooltip("{0} = titre de la lettre.")] public string letterFoundFormat = "Une lettre d'Armand ! « {0} » — elle est dans ton carnet (J).";
        [Tooltip("{0} = jour, {1} = nom, {2} = réplique.")] public string regularNoteFormat = "Jour {0} — {1} : « {2} »";
        public string goodbye = "Au revoir";
        public string journalTitle = "Carnet";
        public string journalLettersTab = "Lettres d'Armand";
        public string journalBestiaryTab = "Bestiaire";
        public string journalRegularsTab = "Réguliers";
        public string journalClose = "Fermer (J)";
        public string journalEmptyLetters = "Aucune lettre pour l'instant. Armand cachait parfois des lettres dans ses objets… et quelqu'un d'étrange en vend.";
        public string journalEmptyBestiary = "Aucune créature identifiée. Abats-en une, ou photographie-la, pour la noter ici.";
        public string journalEmptyRegulars = "Tu ne connais encore aucun habitué.";

        [Header("Registre (livre ouvert depuis la feuille du comptoir ou la touche J)")]
        public string ledgerTitle = "Registre de la boutique";
        public string ledgerDaysTab = "Journées";
        public string ledgerClientsTab = "Clients";
        public string ledgerStatsTab = "Bilan";
        public string ledgerLettersTab = "Lettres";
        public string ledgerHelpTab = "Aide";
        public string ledgerClose = "Fermer (J)";
        [Tooltip("Infobulle de la feuille posée sur le comptoir.")]
        public string ledgerTooltip = "Registre (J) : journées, clients rencontrés, bilan, lettres";
        [Tooltip("{0} = page de gauche, {1} = nombre de pages.")] public string ledgerPageFormat = "{0} / {1}";
        [Tooltip("{0} = jour.")] public string ledgerDayTitleFormat = "Jour {0}";
        public string ledgerToday = "aujourd'hui, en cours";
        [Tooltip("{0} = événement.")] public string ledgerEventFormat = "Événement : {0}";
        public string ledgerNoObjective = "Pas d'objectif ce jour-là.";
        [Tooltip("{0} = objectif.")] public string ledgerObjectiveFormat = "Objectif : {0}";
        [Tooltip("{0} = récompense.")] public string ledgerObjectiveDone = "Réussi ! ({0})";
        public string ledgerObjectiveFailed = "Manqué.";
        [Tooltip("{0} = récompense.")] public string ledgerObjectivePending = "En cours. Récompense : {0}";
        [Tooltip("{0} ventes, {1} recette, {2} marge (avec signe), {3} rachats, {4} dépensé, {5} primes, {6} amendes, " +
                 "{7} créatures, {8} innocents, {9} clients perdus, {10} loyer + charges, {11}/{12} confiance, {13}/{14} réputation.")]
        [TextArea(4, 12)] public string ledgerDayStatsFormat =
            "Ventes : {0} ({1} €, marge {2} €)\nRachats : {3} (-{4} €)\nPrimes : +{5} €   Amendes : -{6} €\n" +
            "Créatures abattues : {7}   Innocents : {8}\nClients perdus : {9}\nLoyer et charges : -{10} €\n" +
            "Confiance : {11} » {12}   Réputation : {13} » {14}";
        [Tooltip("{0} = gain net avec signe.")] public string ledgerNetFormat = "Bilan de la journée : {0} €";
        public string ledgerBlankPage = "Page blanche.";
        [Tooltip("Page d'un jour sans notes (partie commencée avant l'arrivée du registre).")]
        public string ledgerMissingDay = "Rien n'a été noté ce jour-là : cette partie a commencé avant que tu tiennes ce registre.";
        public string ledgerUnknownName = "???";
        public string ledgerUnknownCreature = "Une créature que tu n'as pas encore identifiée. Abats-la ou photographie-la pour la noter ici.";
        public string ledgerUnknownRegular = "Un habitué que tu n'as pas encore rencontré.";
        public string ledgerUnknownBoss = "Quelque chose viendra, un soir…";
        [Tooltip("{0} = nombre.")] public string ledgerVisitsFormat = "Visites : {0}";
        [Tooltip("{0} = nombre.")] public string ledgerKillsFormat = "Abattus : {0}";
        [Tooltip("{0} = nombre.")] public string ledgerBossDefeatedFormat = "Vaincu {0} fois";
        public string ledgerRegularGone = "Ne reviendra plus jamais.";
        public string ledgerNormalTitle = "Les clients ordinaires";
        [TextArea(2, 5)] public string ledgerNormalText = "Des gens normaux, la plupart du temps. Les abattre coûte cher : amende de la police, confiance et réputation en baisse.";
        [Tooltip("{0} = nombre.")] public string ledgerInnocentsFormat = "Innocents abattus : {0}";
        public string ledgerStatsShopTitle = "La boutique";
        public string ledgerStatsHuntTitle = "La chasse";
        [Tooltip("{0} jours, {1} ventes, {2} recette, {3} marge, {4} rachats, {5} dépensé, {6} clients perdus, " +
                 "{7}/{8} objectifs, {9} meilleure journée, {10}/{11} lettres.")]
        [TextArea(4, 12)] public string ledgerStatsFormat =
            "Jours tenus : {0}\nVentes : {1} ({2} €)\nMarge totale : {3} €\nRachats : {4} ({5} €)\n" +
            "Clients perdus : {6}\nObjectifs réussis : {7} / {8}\nMeilleure journée : {9}\nLettres d'Armand : {10} / {11}";
        [Tooltip("{0} = jour, {1} = gain.")] public string ledgerBestDayFormat = "jour {0} (+{1} €)";
        public string ledgerNone = "aucune";
        [Tooltip("{0} primes, {1} amendes, {2} innocents.")]
        [TextArea(2, 6)] public string ledgerHuntFormat = "Primes gagnées : {0} €\nAmendes payées : {1} €\nInnocents abattus : {2}\n";
        public string ledgerHuntEmpty = "Aucune créature abattue pour l'instant.";
        [Tooltip("{0} = titre de la rumeur, {1} = texte.")] public string ledgerRumorFormat = "Rumeur : {0}\n<i>{1}</i>";
        [Tooltip("Titre de la partie « indices confirmés » d'une créature du bestiaire.")]
        public string ledgerTellsHeader = "Indices confirmés :";
        public string ledgerNoTellsYet = "aucun pour l'instant (identifie-la au comptoir après avoir vu ses indices).";
        [Tooltip("{0} = danger.")] public string ledgerDangerFormat = "Danger : {0}";
        [Tooltip("{0} = conduite à tenir.")] public string ledgerHowToFormat = "Que faire : {0}";
        [Tooltip("Page d'aide générée : {0} = loyer, {1} = jours avant le loyer, {2} = charges du soir, {3} = confiance, {4} = réputation.")]
        [TextArea(2, 6)] public string ledgerHelpNowFormat =
            "Prochain loyer : {0} €, {1}.\nCharges de ce soir : {2} €.\n\nConfiance : {3} / 100\nRéputation : {4} / 100";
        [Tooltip("Échéance du loyer : le soir même.")]
        public string ledgerRentTonight = "ce soir";
        [Tooltip("Échéance du loyer : dans {0} jours.")]
        public string ledgerRentInDaysFormat = "dans {0} jour(s)";
        public string ledgerHelpNowTitle = "Aujourd'hui";
        [Tooltip("Pages de l'onglet Aide, dans l'ordre (règles du jeu).")]
        public HelpPage[] ledgerHelpPages =
        {
            new HelpPage("Négocier",
                "Chaque client a un prix secret. Un acheteur paie au plus son prix ; un vendeur accepte au moins le sien.\n\n" +
                "Un prix refusé lui fait perdre de l'humeur (la barre à droite du buste). Plus l'écart est grand, plus il " +
                "s'agace ; à zéro, il s'en va.\n\nLe « prix conseillé » est le prix juste d'occasion du jour. Les tendances " +
                "du marché le font monter ou baisser."),
            new HelpPage("Confiance",
                "La confiance (0 à 100) mesure ton honnêteté.\n\nVendre au prix conseillé ou moins la fait monter ; vendre " +
                "trop cher, revendre un faux ou abattre un innocent la fait baisser.\n\nUne confiance élevée permet de " +
                "vendre jusqu'à 20 % plus cher : les clients paient plus volontiers une boutique honnête."),
            new HelpPage("Réputation",
                "La réputation (0 à 100) fait venir les clients.\n\nUn client content (humeur haute à la fin) la fait " +
                "monter ; un refus, une rupture de stock, un client lassé d'attendre ou renvoyé la fait baisser.\n\n" +
                "À réputation nulle, il ne vient presque plus personne."),
            new HelpPage("Loyer et charges",
                "Le loyer tombe le soir du dernier jour de chaque semaine. Il augmente chaque mois.\n\nDes charges sont " +
                "prélevées chaque soir.\n\nS'il te manque de quoi payer le loyer, c'est la fin : NO MONEY LEFT. Garde " +
                "toujours une réserve pour la fin de semaine."),
            new HelpPage("Créatures",
                "Dans la boutique, tout le monde a l'air normal. Observe : arrêts brusques, regards fixes, ombres " +
                "bizarres.\n\nAu comptoir, regarde le visage. Si tu es sûr de toi, TIRE. Abattre une créature rapporte " +
                "une prime ; abattre un innocent coûte une amende, de la confiance et de la réputation.\n\nLe bestiaire " +
                "(onglet Clients) note les indices que tu as confirmés."),
            new HelpPage("Rumeurs",
                "Certains matins, une rumeur court en ville : une règle change pour la journée (un indice qui ne se " +
                "voit pas, un faux objet qui circule, la police qui contrôle les prix…).\n\nElle est notée sur la page du " +
                "jour, dans l'onglet Journées."),
        };
        public string ledgerLetterLocked = "Lettre scellée";
        public string ledgerLetterLockedText = "Une lettre d'Armand reste à trouver. Il les cachait dans ses objets… et quelqu'un d'étrange en vend.";
        public string rivalHeader = "— Givre & Fils —";
        [Tooltip("{0} = nombre d'objets maudits, {1} = prix total.")] public string rivalOfferFormat = "Ils rachètent tes {0} objet(s) maudit(s)";
        [Tooltip("{0} = prix total.")] public string rivalButtonFormat = "+{0} €";

        [Header("Nouvelles créatures")]
        [Tooltip("{0} = argent perdu.")] public string vanishingCoinsFormat = "Les pièces anciennes de la caisse sont tombées en poussière : -{0} €.";
        [Tooltip("{0} = nom de la créature.")] public string journalNewCreatureFormat = "Nouvelle créature dans ton carnet : {0}";
        public string vampireServedMessage = "Il a l'air ravi… « Je reviendrai demain. Avec des amis. »";

        [Header("Clients réguliers")]
        [Tooltip("{0} = nom, {1} = réplique.")] public string regularLineFormat = "{0} : {1}";

        [Header("Histoire")]
        public string storyContinue = "Continuer";
        public string storySkip = "Passer";

        [Header("Boss")]
        [Tooltip("Annonce du matin d'un jour de boss.")]
        public string bossDayAnnouncement = "Un frisson parcourt la boutique… Quelque chose viendra ce soir, avant la fermeture.";
        [Tooltip("Annonce du matin quand le boss vient en forme finale (fin du mois).")]
        public string bossFinalAnnouncement = "Ce soir, la chose qui hante ce mois viendra pour de bon. Prépare-toi.";
        [Tooltip("{0} = numéro de la semaine.")] public string bossWeekFormat = "semaine {0}";
        public string bossFinalForm = "forme finale";
        [Tooltip("{0} = PV restants, {1} = PV max.")] public string bossHealthFormat = "{0} / {1}";
        [Tooltip("{0} = PV du vendeur, {1} = PV max.")] public string bossPlayerHealthFormat = "PV {0} / {1}";
        public string bossContinuePrompt = "Espace / clic : continuer";
        public string bossDodgePrompt = "Flèches / ZQSD : esquive !";
        public string bossAttackPrompt = "Espace / clic au centre : frappe !";
        [Tooltip("{0} = dégâts infligés.")] public string bossHitFormat = "-{0}";
        public string bossMiss = "Raté !";
        [Tooltip("{0} = argent gagné.")] public string bossRewardFormat = "Victoire ! +{0} €";
        [Tooltip("Message en boutique. {0} = nom du boss, {1} = argent gagné.")]
        public string bossVictoryFormat = "{0} est vaincu ! +{1} €";

        [Header("Tutoriel")]
        public string tutorialOk = "OK";
        public string tutorialSkip = "Passer le tutoriel";

        [Header("Conseils de première rencontre")]
        [Tooltip("Bouton de la bulle de conseil qui désactive tous les conseils (réactivables dans les paramètres).")]
        public string hintsOff = "Plus de conseils";

        [Tooltip("Conseil le matin du premier jour de boss.")]
        [TextArea(1, 3)] public string bossFirstHint = "Un boss viendra ce soir, déguisé en client. Fais-le passer au comptoir : le combat commence. Esquive avec les flèches, frappe avec Espace.";

        [Tooltip("{0} = texte de la rumeur (annonce du matin).")]
        [TextArea(1, 3)] public string rumorFormat = "Rumeur du jour : {0}";

        [Tooltip("{0} = montant de l'amende (vente au-dessus du plafond de la rumeur).")]
        public string rumorOverpriceFineFormat = "La police a vu ce prix : amende de {0} €.";

        [Tooltip("Conseil la première fois qu'une rumeur court.")]
        [TextArea(1, 3)] public string rumorFirstHint = "Une rumeur court ce matin : la règle annoncée ne vaut que pour aujourd'hui. Tu la retrouves sur la page du jour du registre (J).";

        [Tooltip("Conseil le premier jour où le loyer tombe ce soir.")]
        [TextArea(1, 3)] public string rentFirstHint = "Le loyer tombe ce soir. S'il te manque de l'argent, la partie s'arrête : vends avant la fermeture !";

        [Header("Fins")]
        public EndingText noMoneyLeft = new EndingText("NO MONEY LEFT", "Tu n'as plus de quoi payer. La boutique ferme ses portes.");
        public EndingText died = new EndingText("YOU DIED", "Une entité a eu raison de toi.");
        public EndingText commissionFailed = new EndingText("COMMISSION FAILED", "Cette vente était la dernière. Le client n'était pas humain.");
        public EndingText shopDeserted = new EndingText("BOUTIQUE DÉSERTÉE", "Plus personne n'ose entrer. La journée est perdue.");
        public EndingText victory = new EndingText("UN MOIS DE SURVIE", "Tu as tenu la boutique pendant un mois entier.");
        [Tooltip("{0} = numéro du jour.")] public string retryDayFormat = "Reprendre au début du jour {0}";
        public string backToMenu = "Menu principal";

        [Header("Menu principal")]
        public string gameTitle = "The Cursed Commerce";
        [Tooltip("{0} = numéro du jour sauvegardé.")] public string continueFormat = "Continuer (jour {0})";
        public string restart = "Recommencer";
        public string quit = "Quitter";
        public string newGame = "Nouvelle partie";
        public string play = "Jouer";
        public string pauseTitle = "Pause";
        public string resume = "Reprendre";
        [Tooltip("Rappel affiché dans le menu pause.")]
        public string pauseQuitWarning = "Retour au menu : la journée en cours sera rejouée depuis le matin.";
        public string slotsTitle = "Choisis un emplacement";
        [Tooltip("{0} = numéro de l'emplacement.")] public string slotEmptyFormat = "Emplacement {0} : vide";
        [Tooltip("{0} = numéro, {1} = jour, {2} = difficulté.")] public string slotFormat = "Emplacement {0} : jour {1} — {2}";
        public string slotContinue = "Continuer";
        public string loadGame = "Charger une sauvegarde";
        public string loadTitle = "Charger une partie";
        public string newGameTitle = "Nouvelle partie : choisis un emplacement";
        public string loadSelected = "Charger";
        public string startInSlot = "Commencer ici";
        public string settings = "Paramètres";
        public string back = "Retour";
        public string chooseDifficulty = "Choisis ta difficulté";
        [Tooltip("Avertissement affiché si une sauvegarde va être écrasée.")]
        public string overwriteWarning = "Attention : ta partie en cours sera effacée.";
        public string musicVolume = "Musique";
        public string sfxVolume = "Effets sonores";
        public string fullscreen = "Plein écran";
        public string hintsSetting = "Conseils";
        public string textSpeed = "Vitesse du texte";
        [Tooltip("{0} = difficulté de la partie sauvegardée.")] public string savedDifficultyFormat = "Difficulté : {0}";
    }
}
