using System.Collections.Generic;
using CursedCommerce.Items;
using UnityEngine;

namespace CursedCommerce.Config
{
    /// <summary>
    /// Point d'entrée de tous les réglages : les scènes ne référencent que cet asset,
    /// qui pointe vers les réglages détaillés (journée, économie, arme, textes).
    /// </summary>
    [CreateAssetMenu(menuName = AssetMenuPaths.Settings + "Configuration du jeu", fileName = "GameConfig", order = 0)]
    public class GameConfig : ScriptableObject
    {
        [Header("Réglages détaillés")]
        [Tooltip("Horaires et rythme d'une journée.")]
        public DayScheduleConfig daySchedule;

        [Tooltip("Argent, loyer, confiance, réputation, santé.")]
        public EconomyConfig economy;

        [Tooltip("Munitions, rechargement, dégâts, améliorations.")]
        public WeaponConfig weapon;

        [Tooltip("Tous les textes de l'interface.")]
        public GameTexts texts;

        [Tooltip("Nombre de clients par jour, effet de la réputation, types de clients.")]
        public TrafficConfig traffic;

        [Tooltip("Règles de négociation et effets des ventes.")]
        public NegotiationConfig negotiation;

        [Tooltip("Difficulté par défaut (si la sauvegarde n'en précise pas, ou en lançant directement la scène de jeu).")]
        public DifficultyProfile difficulty;

        [Tooltip("Difficultés proposées sur la page d'accueil, dans l'ordre d'affichage.")]
        public List<DifficultyProfile> difficulties = new List<DifficultyProfile>();

        /// <summary>Retrouve une difficulté par son identifiant (sinon la difficulté par défaut).</summary>
        public DifficultyProfile FindDifficulty(string id)
        {
            foreach (DifficultyProfile profile in difficulties)
            {
                if (profile != null && profile.Id == id) return profile;
            }
            return difficulty;
        }

        [Tooltip("Réglages communs des combats en QTE.")]
        public QteConfig qte;

        [Tooltip("Améliorations de boutique achetables la nuit.")]
        public List<Upgrades.ShopUpgradeDefinition> shopUpgrades = new List<Upgrades.ShopUpgradeDefinition>();

        [Tooltip("Réglages du marché : tendances de la semaine et commandes de clients.")]
        public MarketConfig market;

        [Tooltip("Clients réguliers (personnages nommés qui reviennent avec leur histoire).")]
        public List<Customers.RegularCustomerDefinition> regulars = new List<Customers.RegularCustomerDefinition>();

        [Tooltip("Apparences : chaque buste et le personnage assorti en boutique (Data/Looks/). Un client qui reçoit ce buste prend ce corps.")]
        public List<Visuals.CharacterLook> characterLooks = new List<Visuals.CharacterLook>();

        [Tooltip("Réglages communs des combats de boss (arrivée, esquive, jauge de frappe).")]
        public BossFightConfig bossFight;

        [Tooltip("Campagne : les mois (saisons) et les événements. Vide = une seule période de « Journée > jours pour gagner ».")]
        public Campaign.CampaignDefinition campaign;

        [Tooltip("Tutoriel joué au jour 1 d'une nouvelle partie (vide = pas de tutoriel).")]
        public Tutorial.TutorialDefinition tutorial;

        [Header("Contenu")]
        [Tooltip("Catalogue de tous les objets (rempli automatiquement).")]
        public ItemCatalog itemCatalog;

        [Tooltip("Outils disponibles en mode EXAMINER (œil nu, loupe, lampe UV…).")]
        public List<ExaminationToolDefinition> examinationTools = new List<ExaminationToolDefinition>();

        [Header("Scènes (noms exacts, présentes dans les Build Profiles)")]
        [Tooltip("Scène du menu principal.")]
        public string mainMenuScene = "MainMenu";

        [Tooltip("Scène de jeu (boutique + vue vendeur).")]
        public string gameScene = "Game";

        private void OnValidate()
        {
            if (daySchedule == null) Debug.LogError($"[{name}] Réglages de journée manquants.", this);
            if (economy == null) Debug.LogError($"[{name}] Réglages d'économie manquants.", this);
            if (weapon == null) Debug.LogError($"[{name}] Réglages d'arme manquants.", this);
            if (texts == null) Debug.LogError($"[{name}] Textes de l'interface manquants.", this);
            if (traffic == null) Debug.LogError($"[{name}] Réglages de fréquentation manquants.", this);
            if (negotiation == null) Debug.LogError($"[{name}] Réglages de négociation manquants.", this);
            if (itemCatalog == null) Debug.LogError($"[{name}] Catalogue d'objets manquant.", this);
        }
    }
}
