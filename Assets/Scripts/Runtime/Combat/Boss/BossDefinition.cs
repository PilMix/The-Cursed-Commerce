using System;
using System.Collections.Generic;
using CursedCommerce.Config;
using CursedCommerce.Customers;
using UnityEngine;

namespace CursedCommerce.Combat
{
    /// <summary>Forme d'une vague de projectiles du boss (mécanique de tir, pas un boss précis).</summary>
    public enum BossPatternKind
    {
        /// <summary>Pluie : les projectiles tombent du haut de la boîte, à des endroits au hasard.</summary>
        Rain,

        /// <summary>Visée : les projectiles partent des bords et filent vers le cœur.</summary>
        Aimed,

        /// <summary>Éventail : une gerbe de projectiles part d'un point au-dessus de la boîte.</summary>
        Fan,

        /// <summary>Mur : une colonne de projectiles traverse la boîte de côté, avec un trou où passer.</summary>
        Wall,

        /// <summary>Spirale : un jet qui balaie la boîte de gauche à droite depuis le haut.</summary>
        Spiral
    }

    /// <summary>Une vague d'attaque du boss pendant la phase d'esquive.</summary>
    [Serializable]
    public class BossPattern
    {
        [Tooltip("Nom de la vague (pour s'y retrouver dans l'Inspector).")]
        public string name = "Vague";

        [Tooltip("Forme de la vague.")]
        public BossPatternKind kind = BossPatternKind.Rain;

        [Tooltip("Texte affiché pendant la vague (facultatif, ex. « Le Collecteur fait pleuvoir ses pièces ! »).")]
        public string flavorText = "";

        [Tooltip("Durée de la vague, en secondes réelles (les projectiles déjà lancés finissent leur course ensuite).")]
        [Min(1f)] public float durationSeconds = 6f;

        [Tooltip("Temps entre deux salves, en secondes réelles.")]
        [Min(0.05f)] public float spawnIntervalSeconds = 0.45f;

        [Tooltip("Projectiles par salve (pluie, visée, éventail, spirale). Ignoré pour le mur.")]
        [Range(1, 12)] public int countPerSpawn = 1;

        [Tooltip("Vitesse des projectiles, en pixels d'écran par seconde (avant la montée en puissance).")]
        [Min(10f)] public float speed = 90f;

        [Tooltip("Taille des projectiles, en pixels d'écran.")]
        [Range(3f, 32f)] public float projectileSize = 8f;

        [Tooltip("PV perdus par le vendeur à chaque projectile reçu (avant la montée en puissance).")]
        [Min(1)] public int damage = 6;

        [Tooltip("Mur : taille du trou où passer, en % de la hauteur de la boîte.")]
        [Range(10, 80)] public int gapPercent = 30;

        [Tooltip("Spirale : rotation du jet à chaque salve, en degrés.")]
        [Range(1f, 90f)] public float turnDegrees = 18f;

        [Tooltip("Sprite des projectiles de cette vague (vide = celui du boss).")]
        public Sprite projectileSprite;

        [Tooltip("Vague réservée à la forme finale du boss (dernière semaine du mois).")]
        public bool finalFormOnly;
    }

    /// <summary>
    /// Un boss : il vient déguisé en client le soir du dernier jour de la semaine, se démasque au comptoir,
    /// puis on l'affronte dans un combat d'esquive (on bouge un cœur pour éviter ses projectiles, et on frappe
    /// avec une jauge de timing entre deux vagues). Un boss par mois : il revient chaque semaine, plus fort,
    /// jusqu'à sa forme finale la dernière semaine.
    /// Créer un boss = Create > Cursed Commerce > Boss, puis le glisser dans un mois (saison).
    /// </summary>
    [CreateAssetMenu(menuName = AssetMenuPaths.Root + "Boss", fileName = "Boss_")]
    public class BossDefinition : ScriptableObject
    {
        [Header("Identité")]
        [Tooltip("Nom affiché pendant le combat.")]
        public string displayName = "Le Collecteur";

        [Tooltip("Buste du boss démasqué (256×256), affiché pendant le combat.")]
        public Sprite portrait;

        [Tooltip("Note du registre, affichée une fois le boss vaincu (vide = sa dernière réplique).")]
        [TextArea(2, 5)] public string ledgerText = "";

        [Tooltip("Couleur d'accent (nom, barre de vie).")]
        public Color accentColor = new Color(0.85f, 0.2f, 0.25f);

        [Header("Déguisement (avant le combat)")]
        [Tooltip("Type de client dont il prend l'apparence en boutique (ex. Client normal).")]
        public CustomerTypeDefinition disguise;

        [Tooltip("Sprite en boutique (32×64) ; vide = celui du déguisement.")]
        public Sprite shopSprite;

        [Tooltip("Buste au comptoir avant qu'il se démasque ; vide = un buste du déguisement.")]
        public Sprite disguisePortrait;

        [Tooltip("Réplique au comptoir, avant le combat.")]
        [TextArea(1, 3)] public string greetingLine = "Bonsoir… Vous fermez bientôt, n'est-ce pas ?";

        [Header("Musique")]
        [Tooltip("Musique du combat contre ce boss. Vide = « Boss Music » de Audio.asset (ou, à défaut, « Combat Music »).")]
        public AudioClip music;

        [Tooltip("Musique du combat en forme finale (dernière semaine du mois). Vide = la musique ci-dessus.")]
        public AudioClip finalFormMusic;

        [Header("Dialogues du combat")]
        [Tooltip("Répliques au début du combat (le joueur passe à la suivante avec Espace ou un clic).")]
        [TextArea(1, 3)] public List<string> introLines = new List<string> { "Enfin, nous voilà seuls." };

        [Tooltip("Répliques ajoutées au début du combat en forme finale (dernière semaine du mois).")]
        [TextArea(1, 3)] public List<string> finalIntroLines = new List<string>();

        [Tooltip("Réplique quand il est vaincu.")]
        [TextArea(1, 3)] public string defeatLine = "Ce n'est… que partie remise…";

        [Header("Combat")]
        [Tooltip("Points de vie du boss la première semaine.")]
        [Min(1)] public int maxHealth = 70;

        [Tooltip("Dégâts infligés par le vendeur selon la précision de la jauge : min (bord) – max (centre).")]
        public Vector2Int playerDamage = new Vector2Int(8, 20);

        [Tooltip("Sprite des projectiles (vide = rond du jeu).")]
        public Sprite projectileSprite;

        [Tooltip("Couleur des projectiles.")]
        public Color projectileColor = Color.white;

        [Tooltip("Vagues d'attaque, jouées dans l'ordre puis en boucle (une vague entre deux frappes).")]
        public List<BossPattern> patterns = new List<BossPattern>();

        [Header("Montée en puissance")]
        [Tooltip("PV en plus par semaine après la première, en %.")]
        [Range(0, 200)] public int healthPercentPerWeek = 20;

        [Tooltip("Vitesse des projectiles en plus par semaine, en %.")]
        [Range(0, 100)] public int speedPercentPerWeek = 8;

        [Tooltip("Dégâts des projectiles en plus par semaine, en %.")]
        [Range(0, 100)] public int damagePercentPerWeek = 10;

        [Tooltip("Forme finale (dernière semaine du mois) : PV en plus, en %.")]
        [Range(0, 300)] public int finalHealthBonusPercent = 30;

        [Tooltip("Forme finale : vitesse des projectiles en plus, en %.")]
        [Range(0, 100)] public int finalSpeedBonusPercent = 10;

        [Header("Récompense")]
        [Tooltip("Argent gagné la première semaine (€).")]
        [Min(0)] public int moneyReward = 150;

        [Tooltip("Argent en plus par semaine, en %.")]
        [Range(0, 200)] public int rewardPercentPerWeek = 25;

        [Tooltip("Forme finale : argent en plus, en %.")]
        [Range(0, 300)] public int finalRewardBonusPercent = 100;

        [Tooltip("Réputation gagnée en le battant.")]
        [Range(0, 50)] public int reputationReward = 5;

        /// <summary>Vagues jouées pour cette forme (les vagues « forme finale » ne servent qu'à la fin du mois).</summary>
        public List<BossPattern> PatternsFor(bool finalForm)
        {
            var result = new List<BossPattern>();
            foreach (BossPattern pattern in patterns)
            {
                if (pattern != null && (finalForm || !pattern.finalFormOnly)) result.Add(pattern);
            }
            return result;
        }

        private void OnValidate()
        {
            if (portrait == null) Debug.LogWarning($"[{name}] Boss : buste (portrait) manquant.", this);
            if (disguise == null) Debug.LogWarning($"[{name}] Boss : type de client du déguisement manquant.", this);
            if (patterns.Count == 0) Debug.LogWarning($"[{name}] Boss : aucune vague d'attaque.", this);
            if (playerDamage.x > playerDamage.y) Debug.LogWarning($"[{name}] Boss : dégâts min > max.", this);
        }
    }
}
