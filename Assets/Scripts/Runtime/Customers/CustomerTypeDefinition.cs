using System.Collections.Generic;
using CursedCommerce.Config;
using CursedCommerce.Items;
using UnityEngine;

namespace CursedCommerce.Customers
{
    /// <summary>Comportement de base d'un type de client (mécanique).</summary>
    public enum CustomerBehaviour
    {
        /// <summary>Flâne, fait la queue, négocie (client normal, mimic).</summary>
        Shopper,

        /// <summary>Fonce vers le comptoir et attaque (zombie).</summary>
        CounterRusher
    }

    /// <summary>
    /// Un type de client (normal pour l'instant ; zombies et mimics à l'étape 3) : apparence, comportement, répliques.
    /// Dans les répliques, « {0} » et « {1} » sont remplacés en jeu (objet, prix…) : voir l'infobulle de chaque liste.
    /// </summary>
    [CreateAssetMenu(menuName = AssetMenuPaths.Root + "Type de client", fileName = "Customer_")]
    public class CustomerTypeDefinition : ScriptableObject
    {
        [Header("Nature")]
        [Tooltip("Client : flâne, fait la queue et négocie au comptoir (clients normaux, mimics).\n" +
                 "Fonceur : entre et fonce vers le comptoir pour attaquer (zombies).")]
        public CustomerBehaviour behaviour = CustomerBehaviour.Shopper;

        [Tooltip("Points de vie : nombre de dégâts à infliger pour l'abattre.")]
        [Min(1)] public int maxHealth = 1;

        [Header("Si on l'abat")]
        [Tooltip("Argent gagné (prime, positif) ou perdu (amende de police, négatif), en €.")]
        public int moneyOnKill;

        [Tooltip("Confiance gagnée (positif) ou perdue (négatif).")]
        public int trustOnKill;

        [Tooltip("Réputation gagnée (positif) ou perdue (négatif).")]
        public int reputationOnKill;

        [Tooltip("Message affiché quand on l'abat. {0} = montant (€, sans signe).")]
        public string killMessage = "";

        [Header("Attaques")]
        [Tooltip("Fonceur : dégâts infligés à chaque attaque une fois au comptoir (PV).")]
        [Min(0)] public int attackDamage;

        [Tooltip("Fonceur : temps entre deux attaques (secondes réelles).")]
        [Min(0.1f)] public float attackIntervalSeconds = 2f;

        [Tooltip("Pendant la discussion au comptoir : probabilité (%) d'attaquer à chaque intervalle ci-dessous " +
                 "(plus le joueur traîne, plus c'est risqué). 0 = jamais. Si l'attaque tue : « YOU DIED ».")]
        [Range(0, 100)] public int talkAttackChancePercent;

        [Tooltip("Intervalle entre deux tirages d'attaque pendant la discussion (secondes réelles).")]
        [Min(0.5f)] public float talkAttackIntervalSeconds = 4f;

        [Tooltip("Dégâts d'une attaque pendant la discussion (PV).")]
        [Min(0)] public int talkAttackDamage;

        [Tooltip("Probabilité (%) d'attaquer quand une transaction est CONCLUE avec lui (mimic). " +
                 "Si l'attaque tue le vendeur : « COMMISSION FAILED ».")]
        [Range(0, 100)] public int attackOnDealChancePercent;

        [Tooltip("Dégâts de l'attaque après une transaction conclue (PV).")]
        [Min(0)] public int dealAttackDamage;

        [Tooltip("Probabilité (%) d'attaquer quand on le renvoie ou qu'il refuse ton prix. " +
                 "Si l'attaque tue le vendeur : « YOU DIED ».")]
        [Range(0, 100)] public int attackOnRefusalChancePercent;

        [Tooltip("Dégâts de l'attaque quand on le renvoie (PV).")]
        [Min(0)] public int refusalAttackDamage;

        [Tooltip("Message affiché quand il attaque au comptoir. {0} = PV perdus.")]
        public string attackMessage = "";

        [Header("Combat (QTE) quand il attaque")]
        [Tooltip("Nombre de QTE du combat. Tout réussir = la créature est abattue ; " +
                 "chaque QTE raté inflige une part des dégâts de l'attaque (dégâts ÷ nombre de QTE).")]
        [Min(1)] public int qteCount = 3;

        [Tooltip("Temps pour réussir le premier QTE (secondes réelles).")]
        [Min(0.3f)] public float qteFirstWindowSeconds = 6f;

        [Tooltip("Chaque QTE suivant dure ce facteur × le précédent (0,7 → de plus en plus vite).")]
        [Range(0.2f, 1f)] public float qteSpeedupFactor = 0.7f;

        [Header("Indices au comptoir (vue vendeur)")]
        [Tooltip("Indices qu'il montre TOUJOURS (ex. mimic : sueur, tic, yeux jaunes…). On en tire un nombre au hasard.")]
        public List<TellDefinition> tellPool = new List<TellDefinition>();

        [Tooltip("Nombre d'indices tirés dans la liste ci-dessus (min / max), au jour 1.")]
        public Vector2Int tellCount = new Vector2Int(0, 0);

        [Tooltip("Nombre d'indices (min / max) au dernier jour : moins d'indices = plus dur à repérer. " +
                 "Progression linéaire entre le jour 1 et le dernier jour.")]
        public Vector2Int tellCountLastDay = new Vector2Int(0, 0);

        [Tooltip("À partir de cet avancement du mois (0 = jour 1, 1 = dernier jour), TOUS ses indices ne s'affichent " +
                 "plus que par intermittence. 1 = jamais.")]
        [Range(0f, 1f)] public float allTellsBlinkFromProgress = 1f;

        [Header("Discrétion au comptoir")]
        [Tooltip("Indices qui apparaissent peu à peu : un indice de plus toutes les N secondes réelles au comptoir " +
                 "(0 = tous visibles tout de suite). Oblige à prendre le temps d'observer… donc à prendre des risques.")]
        [Min(0f)] public float tellRevealSeconds;

        [Tooltip("Humeur imprévisible : après chaque offre, sa barre d'humeur fait des bonds bizarres (± ce nombre de points).")]
        [Range(0, 50)] public int erraticMoodJump;

        [Tooltip("Ombre projetée sur le mur derrière lui, qui apparaît peu à peu au comptoir (vide = aucune).")]
        public Sprite wallShadow;

        [Tooltip("Temps pour que l'ombre atteigne sa pleine opacité, en secondes réelles.")]
        [Min(1f)] public float wallShadowSeconds = 25f;

        [Tooltip("Opacité maximale de l'ombre (0–1).")]
        [Range(0f, 1f)] public float wallShadowMaxAlpha = 0.45f;

        [Tooltip("Opacité ajoutée à l'ombre pendant qu'on examine son objet (on détourne les yeux… et elle bouge).")]
        [Range(0f, 1f)] public float wallShadowExamineBonus = 0.3f;

        /// <summary>Nombre d'indices à tirer selon l'avancement du mois (0..1).</summary>
        public int RollTellCount(float progress, float random01)
        {
            float min = Mathf.Lerp(tellCount.x, tellCountLastDay.x, progress);
            float max = Mathf.Lerp(tellCount.y, tellCountLastDay.y, progress);
            return Mathf.RoundToInt(Mathf.Lerp(min, max, random01));
        }

        [Tooltip("Faux indices possibles (client normal en difficulté élevée) : un seul, selon le profil de difficulté.")]
        public List<TellDefinition> falseTellPool = new List<TellDefinition>();

        [Header("Objet apporté (s'il vient vendre)")]
        [Tooltip("Si rempli, l'objet apporté est toujours dans cet état (mimic : « Maudit »). Sinon, tirage normal.")]
        public ItemConditionDefinition forcedBroughtCondition;

        [Header("Apparence")]
        [Tooltip("Nom du type (pour l'éditeur et le débogage).")]
        public string displayName = "Client";

        [Tooltip("Sprite 32×64 en vue boutique (pivot aux pieds).")]
        public Sprite shopSprite;

        [Tooltip("Animations en vue boutique (attente, marche, mort). Vide = sprite fixe.")]
        public Visuals.CharacterAnimationSet animations;

        [Tooltip("Bustes possibles en vue vendeur (128×128). Un buste est tiré au hasard pour chaque client.")]
        public List<Sprite> portraits = new List<Sprite>();

        [Header("Comportement")]
        [Tooltip("Vitesse de marche, en tuiles (unités) par seconde réelle.")]
        [Min(0.1f)] public float walkSpeed = 3f;

        [Tooltip("Variation de vitesse d'un client à l'autre (0,15 = ±15 %) : tout le monde ne marche pas au même pas.")]
        [Range(0f, 0.5f)] public float walkSpeedVariation = 0.15f;

        [Tooltip("Probabilité (%) qu'un client de ce type vienne VENDRE un objet (sinon il vient acheter).")]
        [Range(0, 100)] public int sellerChancePercent = 35;

        [Tooltip("Temps passé devant une étagère avant d'aller faire la queue (secondes réelles, min / max).")]
        public Vector2 browseSeconds = new Vector2(3f, 8f);

        [Tooltip("Patience dans la file d'attente (secondes réelles). Au-delà, le client repart mécontent.")]
        [Min(1f)] public float queuePatienceSeconds = 60f;

        [Header("Personnalités possibles (négociation)")]
        [Tooltip("Caractères tirés au hasard (selon leur poids) pour chaque client de ce type.")]
        public List<CustomerPersonality> personalities = new List<CustomerPersonality>();

        /// <summary>Tire une personnalité selon les poids (null si la liste est vide).</summary>
        public CustomerPersonality PickPersonality(float random01)
        {
            float total = 0f;
            foreach (CustomerPersonality p in personalities) if (p != null) total += p.weight;
            if (total <= 0f) return null;
            float roll = random01 * total;
            CustomerPersonality last = null;
            foreach (CustomerPersonality p in personalities)
            {
                if (p == null) continue;
                last = p;
                roll -= p.weight;
                if (roll < 0f) return p;
            }
            return last;
        }

        [Header("Particularités")]
        [Tooltip("C'est une entité (pas un client humain) : yeux rouges dans le noir, prime, bestiaire…")]
        public bool isEntity = true;

        [Tooltip("Pas d'ombre au sol en boutique (ex. vampire).")]
        public bool noShadowInShop;

        [Tooltip("Pas de reflet : sur une photo, il n'apparaît pas (ex. vampire, fantôme).")]
        public bool noReflection;

        [Tooltip("Translucide : un peu transparent en boutique et au comptoir, avec un léger tremblement (ex. fantôme).")]
        public bool ghostly;

        [Tooltip("Les balles le traversent : on ne peut pas l'abattre (ex. fantôme).")]
        public bool immuneToBullets;

        [Tooltip("Message quand une balle le traverse.")]
        public string immuneMessage = "La balle le traverse…";

        [Tooltip("Paie avec des pièces anciennes qui tombent en poussière la nuit (l'argent de ses achats disparaît).")]
        public bool vanishingPayment;

        [Tooltip("Si on le sert, il revient le lendemain avec autant d'amis (ex. vampire).")]
        [Range(0, 5)] public int friendsNextDayIfServed;

        [Tooltip("Se transforme en ce type après un certain temps dans la boutique (ex. parasité → zombie).")]
        public CustomerTypeDefinition transformInto;

        [Tooltip("Temps avant la transformation, en secondes réelles depuis son entrée.")]
        [Min(1f)] public float transformSeconds = 90f;

        [Tooltip("Hurle s'il reste plus de N secondes réelles au comptoir (0 = jamais) : tous les clients humains s'enfuient.")]
        [Min(0f)] public float screamAfterSeconds;

        [Tooltip("Message du hurlement.")]
        public string screamMessage = "Un hurlement inhumain ! Les clients s'enfuient…";

        [Tooltip("Réputation perdue par client humain qui s'enfuit à cause du hurlement.")]
        [Range(0, 10)] public int screamReputationLossPerCustomer = 1;

        [Tooltip("Froid ressenti au comptoir (degrés en moins sur le thermomètre).")]
        [Range(0f, 20f)] public float coldPresence;

        [Header("Photo (Polaroid)")]
        [Tooltip("Calque de sa vraie forme sur la photo (vide = la photo montre juste son visage).")]
        public Sprite photoTrueForm;

        [Tooltip("Sa réaction quand on le photographie.")]
        public string photoReaction = "Hé ! Pas de photos !";

        [Tooltip("Chance qu'il attaque aussitôt quand on le photographie (%).")]
        [Range(0, 100)] public int photoAttackChancePercent;

        [Tooltip("Humeur perdue quand on le photographie.")]
        [Range(0, 50)] public int photoMoodLoss = 10;

        [Header("Première rencontre")]
        [Tooltip("Bulle de conseil affichée la première fois qu'on parle à cette créature au comptoir (vide = aucune). " +
                 "Deux lignes au plus, en commençant par un verbe d'action.")]
        [TextArea(2, 3)] public string firstEncounterHint = "";

        [Tooltip("Le jour de sa première apparition, une créature « de démonstration » entre le matin, avec tous ses " +
                 "indices et sans attaquer pendant la discussion, pour apprendre à la reconnaître.")]
        public bool introVisitOnFirstDay = true;

        [Tooltip("Heure d'arrivée de la créature de démonstration (heure de jeu).")]
        [Range(8f, 19f)] public float introVisitHour = 9f;

        [Header("Bestiaire (carnet)")]
        [Tooltip("Nom dans le bestiaire du carnet (vide = pas dans le bestiaire).")]
        public string bestiaryName = "";

        [Tooltip("Ce que le vendeur a noté sur cette créature.")]
        [TextArea(2, 5)] public string bestiaryText = "";

        [Tooltip("Bestiaire : à quel point elle est dangereuse (ex. « morsure, 20 PV si on la sert »).")]
        [TextArea(1, 3)] public string bestiaryDanger = "";

        [Tooltip("Bestiaire : comment s'en occuper (ex. « tirer avant de conclure la vente »).")]
        [TextArea(1, 3)] public string bestiaryHowTo = "";

        [Header("Indices légers en vue boutique")]
        [Tooltip("Temps entre deux arrêts brusques pendant qu'il marche (secondes réelles, min / max). " +
                 "0 / 0 = jamais (client normal). Un léger indice pour les entités.")]
        public Vector2 oddPauseIntervalSeconds = Vector2.zero;

        [Tooltip("Durée d'un arrêt brusque (secondes réelles).")]
        [Min(0f)] public float oddPauseDurationSeconds = 0.8f;

        [Tooltip("Probabilité (%) qu'il s'immobilise devant les rayons pour FIXER le vendeur avant d'aller faire la queue.")]
        [Range(0, 100)] public int stareChancePercent;

        [Tooltip("Durée pendant laquelle il fixe le vendeur (secondes réelles).")]
        [Min(0f)] public float stareSeconds = 3f;

        [Tooltip("Sprite 32×64 « regard tourné vers le comptoir » pendant qu'il fixe. Vide = sprite normal.")]
        public Sprite stareSprite;

        [Tooltip("À sa mort, joue la mort du corps assorti au buste (vrai) ou celle de ses propres animations (faux : un zombie meurt en zombie).")]
        public bool deathFromBustLook = true;

        [Tooltip("Probabilité (%) qu'il TOURNE EN ROND entre les rayons avant d'aller faire la queue.")]
        [Range(0, 100)] public int circlingChancePercent;

        [Tooltip("Nombre de rayons visités en plus quand il tourne en rond.")]
        [Min(1)] public int circlingLaps = 3;

        [Tooltip("Probabilité (%) que son OMBRE soit bizarre (ne correspond pas à sa silhouette).")]
        [Range(0, 100)] public int oddShadowChancePercent;

        [Tooltip("Ombre bizarre (pivot aux pieds). Vide = ombre normale du modèle de client.")]
        public Sprite oddShadowSprite;

        [Header("Répliques — acheteur")]
        [Tooltip("{0} = objet avec article (ex. « une montre »).")]
        public List<string> buyGreetings = new List<string> { "Bonjour. Je cherche {0}.", "Vous auriez {0} ?" };

        [Tooltip("{0} = objet avec article.")]
        public List<string> outOfStockLines = new List<string> { "Vous n'avez pas {0} ? Tant pis…" };

        [Header("Répliques — vendeur")]
        [Tooltip("{0} = objet avec article, {1} = prix demandé (€).")]
        public List<string> sellGreetings = new List<string> { "J'aimerais vous vendre {0}. J'en demande {1} €.", "J'ai {0} à vendre. {1} €, ça vous va ?" };

        [Header("Répliques — négociation")]
        [Tooltip("Le client accepte.")]
        public List<string> acceptLines = new List<string> { "Marché conclu.", "Parfait, merci !" };

        [Tooltip("Le client fait une contre-offre. {0} = son prix (€).")]
        public List<string> counterOfferLines = new List<string> { "Disons plutôt {0} €.", "{0} €, c'est mon dernier mot." };

        [Tooltip("Le client refuse et s'en va.")]
        public List<string> refuseLines = new List<string> { "Vous vous moquez de moi ?", "Hors de question. Au revoir." };

        [Tooltip("Le vendeur renvoie le client.")]
        public List<string> dismissedLines = new List<string> { "Bon… au revoir." };

        [Tooltip("Le client part, lassé d'attendre dans la file.")]
        public List<string> impatientLines = new List<string> { "J'ai pas que ça à faire !" };

        /// <summary>Réplique au hasard d'une liste (ou chaîne vide).</summary>
        public static string Pick(List<string> lines)
        {
            if (lines == null || lines.Count == 0) return string.Empty;
            return lines[Random.Range(0, lines.Count)];
        }

        private void OnValidate()
        {
            if (shopSprite == null) Debug.LogWarning($"[{name}] Sprite de boutique manquant.", this);
            if (behaviour == CustomerBehaviour.Shopper && portraits.Count == 0) Debug.LogWarning($"[{name}] Aucun buste pour la vue vendeur.", this);
            if (tellCount.x > tellCount.y) Debug.LogError($"[{name}] Nombre d'indices : min > max.", this);
            if (tellCount.y > 0 && tellPool.Count == 0) Debug.LogError($"[{name}] Des indices sont demandés mais la liste est vide.", this);
            if (browseSeconds.x > browseSeconds.y) Debug.LogError($"[{name}] Temps devant l'étagère : min > max.", this);
        }
    }
}
