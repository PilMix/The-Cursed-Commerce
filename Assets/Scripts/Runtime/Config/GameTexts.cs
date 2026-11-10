using System;
using UnityEngine;

namespace CursedCommerce.Config
{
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
    }
}
