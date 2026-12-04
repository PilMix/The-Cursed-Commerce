using System.Collections.Generic;
using CursedCommerce.Items;
using CursedCommerce.Trading;
using UnityEngine;

namespace CursedCommerce.Customers
{
    /// <summary>Étapes de la visite d'un client.</summary>
    public enum CustomerState
    {
        Entering,
        Browsing,
        WaitingForQueue,
        Queueing,
        AtCounter,
        Leaving,

        /// <summary>Fonceur (zombie) en route vers le comptoir.</summary>
        Rushing,

        /// <summary>Fonceur arrivé au comptoir : il attaque à intervalles réguliers.</summary>
        Attacking
    }

    /// <summary>
    /// Un client présent dans la boutique : ce qu'il veut (acheter / vendre quel objet), où il est, sa patience.
    /// Les décisions (où aller, quand) sont prises par CustomerManager ; ce composant se contente de marcher.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class Customer : MonoBehaviour
    {
        public CustomerTypeDefinition Type { get; private set; }
        public Sprite Portrait { get; private set; }

        /// <summary>Commande que ce client vient chercher (ou null).</summary>
        public Core.CustomerOrder Order { get; set; }

        /// <summary>Client régulier et sa visite du jour (ou null).</summary>
        public RegularCustomerDefinition Regular { get; set; }
        public RegularVisit Visit { get; set; }

        /// <summary>Temps passé face au vendeur depuis son arrivée au comptoir (indices progressifs, ombre).</summary>
        public float CounterSeconds { get; set; }

        /// <summary>Outils d'expert : l'examen de son objet révèle-t-il l'état réel ?</summary>
        public bool ExpertVerdict { get; set; }

        /// <summary>Temps passé dans la boutique depuis son entrée (secondes réelles) : transformation du parasité.</summary>
        public float InsideSeconds { get; set; }

        /// <summary>Le Double copie ce client régulier (nom et visage), ou null.</summary>
        public RegularCustomerDefinition DoubleOf { get; set; }

        /// <summary>A-t-il déjà été photographié ?</summary>
        public bool Photographed { get; set; }

        /// <summary>Change de nature (ex. parasité → zombie) : type, indices, animations ; il garde sa place et son objet.</summary>
        public void TransformInto(CustomerTypeDefinition newType, IEnumerable<TellDefinition> newTells)
        {
            if (newType == null) return;
            Type = newType;
            Health = Mathf.Max(Health, newType.maxHealth);
            SetTells(newTells);
            if (animator != null && newType.animations != null)
            {
                animator.Animations = newType.animations;
                animator.Body = null; // il prend l'allure de sa nouvelle nature
            }
            lookStare = null;
        }

        private Sprite lookStare;

        /// <summary>Corps assorti au buste en boutique (null = celui du type de client).</summary>
        public void ApplyBodyLook(Visuals.CharacterLook look)
        {
            if (animator == null) animator = GetComponent<Visuals.CharacterAnimator>();
            lookStare = look != null ? look.stareSprite : null;
            if (animator == null || animator.Animations == null) return; // sprite fixe (boss)
            animator.Body = look != null ? look.animations : null;
            animator.BodyDeath = Type == null || Type.deathFromBustLook;
            if (look != null && look.animations != null && look.animations.idleFrames.Count > 0 && spriteRenderer != null)
            {
                spriteRenderer.sprite = look.animations.idleFrames[0];
                normalSprite = spriteRenderer.sprite;
            }
        }

        /// <summary>Aspect particulier en boutique : sans ombre (vampire), translucide (fantôme).</summary>
        public void ApplyLook()
        {
            if (Type == null) return;
            if (shadow != null) shadow.enabled = !Type.noShadowInShop;
            if (Type.ghostly && spriteRenderer != null) spriteRenderer.color = new Color(1f, 1f, 1f, 0.7f);
        }

        private SpriteRenderer redEyes;

        /// <summary>Interrupteur : yeux rouges qui brillent dans le noir (entités seulement).</summary>
        public void ShowRedEyes(Sprite sprite, Material unlitMaterial, bool show)
        {
            if (!show)
            {
                if (redEyes != null) redEyes.gameObject.SetActive(false);
                return;
            }
            if (redEyes == null)
            {
                var go = new GameObject("RedEyes");
                go.transform.SetParent(transform, false);
                go.transform.localPosition = new Vector3(0f, 3.1f, 0f);
                redEyes = go.AddComponent<SpriteRenderer>();
                redEyes.sortingOrder = 60;
                if (unlitMaterial != null) redEyes.sharedMaterial = unlitMaterial;
            }
            redEyes.sprite = sprite;
            redEyes.gameObject.SetActive(true);
        }

        /// <summary>Remplace le buste (client régulier).</summary>
        public void SetPortrait(Sprite portrait) { if (portrait != null) Portrait = portrait; }

        /// <summary>Remplace le tirage de prix (commande : il paiera le prix promis).</summary>
        public void SetPersonalPricePercent(int percent) { PersonalPricePercent = percent; }

        private SpriteRenderer cameraMark;

        /// <summary>Caméra : affiche un symbole au-dessus de la tête (entité repérée).</summary>
        public void ShowCameraMark(Sprite sprite)
        {
            if (sprite == null) return;
            if (cameraMark == null)
            {
                var go = new GameObject("CameraMark");
                go.transform.SetParent(transform, false);
                go.transform.localPosition = new Vector3(0f, 4.5f, 0f);
                cameraMark = go.AddComponent<SpriteRenderer>();
                cameraMark.sortingOrder = 50;
            }
            cameraMark.sprite = sprite;
        }
        public TradeKind Kind { get; private set; }
        public ItemDefinition Item { get; private set; }

        /// <summary>État de l'objet apporté (client vendeur uniquement).</summary>
        public ItemConditionDefinition BroughtCondition { get; private set; }

        /// <summary>Tirage du client dans la fourchette de prix de l'objet (%).</summary>
        public int PersonalPricePercent { get; private set; }

        /// <summary>Caractère du client pour la négociation (peut être null : profil neutre).</summary>
        public CustomerPersonality Personality { get; set; }

        public CustomerState State { get; set; }
        public ShopWaypoint Node { get; private set; }

        /// <summary>Patience restante (secondes réelles) dans la file.</summary>
        public float Patience { get; set; }

        /// <summary>Temps restant devant l'étagère (secondes réelles).</summary>
        public float BrowseTimer { get; set; }

        public bool IsWalking => path.Count > 0;

        /// <summary>Points de vie restants.</summary>
        public int Health { get; private set; }

        public bool IsDead => Health <= 0;

        [Tooltip("Ombre au sol (enfant). Le sprite normal est celui du modèle ; une entité peut en avoir une bizarre.")]
        [SerializeField] private SpriteRenderer shadow;

        /// <summary>Rayons qu'il visitera encore en « tournant en rond » avant de faire la queue.</summary>
        public int CirclesLeft { get; set; }

        /// <summary>Va-t-il fixer le vendeur avant de faire la queue ?</summary>
        public bool WillStare { get; set; }

        /// <summary>Temps restant à fixer le vendeur (secondes réelles ; ≤ 0 = ne fixe pas).</summary>
        public float StareTimer { get; set; }

        private Sprite normalSprite;
        private Visuals.CharacterAnimator animator;
        private bool dying;

        /// <summary>Le client est en train de mourir (animation) : il ne bouge plus.</summary>
        public bool IsDying => dying;

        /// <summary>Joue l'animation de mort puis appelle <paramref name="finished"/> (destruction).</summary>
        public void Die(System.Action finished)
        {
            dying = true;
            path.Clear();
            if (animator != null) animator.PlayDeath(finished);
            else finished?.Invoke();
        }

        /// <summary>Remplace l'ombre normale par une ombre bizarre (indice discret).</summary>
        public void SetOddShadow(Sprite oddShadow)
        {
            if (shadow != null && oddShadow != null) shadow.sprite = oddShadow;
        }

        /// <summary>Commence / arrête de fixer le vendeur (sprite tourné vers le comptoir si fourni).</summary>
        public void SetStaring(bool staring)
        {
            if (spriteRenderer == null) return;
            if (normalSprite == null) normalSprite = spriteRenderer.sprite;
            Sprite stare = lookStare != null ? lookStare : Type.stareSprite;
            spriteRenderer.sprite = staring && stare != null ? stare : normalSprite;
            if (animator != null) animator.Frozen = staring && stare != null;
        }

        /// <summary>Boss déguisé (ou null pour un client ordinaire).</summary>
        public Combat.BossDefinition Boss { get; set; }

        /// <summary>Puissance du boss pour ce soir (semaine, forme finale).</summary>
        public Combat.BossStrength BossStrength { get; set; }

        /// <summary>Remplace le sprite de boutique (déguisement d'un boss).</summary>
        public void SetShopSprite(Sprite sprite)
        {
            if (spriteRenderer == null || sprite == null) return;
            spriteRenderer.sprite = sprite;
            normalSprite = sprite;
            if (animator != null)
            {
                animator.Animations = null; // sprite fixe imposé (boss)
                animator.Body = null;
            }
        }

        /// <summary>N'attaque jamais pendant la discussion (visiteur du tutoriel).</summary>
        public bool NoTalkAttack { get; set; }

        /// <summary>Fin de mois : tous ses indices ne s'affichent que par intermittence.</summary>
        public bool TellsAlwaysBlink { get; set; }

        /// <summary>Indices visibles sur son visage au comptoir (vrais ou faux).</summary>
        public IReadOnlyList<TellDefinition> Tells => tells;

        /// <summary>Nombre d'indices déjà apparus au comptoir (ils se révèlent un par un chez certains types).</summary>
        public int VisibleTellCount { get; set; } = int.MaxValue;

        /// <summary>Indices que le joueur a pu voir (pour le bestiaire).</summary>
        public IEnumerable<TellDefinition> SeenTells
        {
            get
            {
                for (int i = 0; i < tells.Count && i < VisibleTellCount; i++) yield return tells[i];
            }
        }

        /// <summary>Temps restant avant la prochaine attaque (fonceur au comptoir).</summary>
        public float AttackTimer { get; set; }

        private readonly List<Vector3> path = new List<Vector3>();
        private readonly List<TellDefinition> tells = new List<TellDefinition>();
        private SpriteRenderer spriteRenderer;
        private float hitFlashTimer;
        private float oddPauseTimer;
        private float nextOddPause = 2f;

        /// <summary>Temps passé face au comptoir depuis le début de la discussion (secondes réelles).</summary>
        public float TalkAttackTimer { get; set; }

        // Couleur du flash quand le client est touché.
        private static readonly Color HitColor = new Color(1f, 0.35f, 0.35f, 1f);
        private const float HitFlashSeconds = 0.15f;

        /// <summary>Encaisse un tir. Renvoie true si le client meurt.</summary>
        public bool TakeHit(int damage)
        {
            Health = Mathf.Max(0, Health - Mathf.Max(1, damage));
            hitFlashTimer = HitFlashSeconds;
            return IsDead;
        }

        public void SetTells(IEnumerable<TellDefinition> newTells)
        {
            tells.Clear();
            if (newTells != null) tells.AddRange(newTells);
        }

        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            animator = GetComponent<Visuals.CharacterAnimator>();
        }

        /// <summary>Initialise le client à son arrivée sur un point (la porte).</summary>
        public void Setup(CustomerTypeDefinition type, Sprite portrait, TradeKind kind, ItemDefinition item,
            ItemConditionDefinition broughtCondition, int personalPricePercent, ShopWaypoint spawnNode)
        {
            Type = type;
            Portrait = portrait;
            Kind = kind;
            Item = item;
            BroughtCondition = broughtCondition;
            PersonalPricePercent = personalPricePercent;
            Node = spawnNode;
            transform.position = spawnNode.Position;
            Patience = type.queuePatienceSeconds;
            Health = type.maxHealth;
            AttackTimer = 0f;
            tells.Clear();
            if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
            if (type.shopSprite != null) spriteRenderer.sprite = type.shopSprite;
            normalSprite = spriteRenderer.sprite;
            if (animator == null) animator = GetComponent<Visuals.CharacterAnimator>();
            if (animator != null) animator.Animations = type.animations;
            State = CustomerState.Entering;
        }

        /// <summary>Part vers un point en suivant le réseau de la boutique.</summary>
        public void WalkTo(ShopWaypoint target, ShopLayout layout)
        {
            path.Clear();
            path.AddRange(layout.FindPath(Node, target));
            Node = target;
        }

        private float speedFactor = 1f;

        private void Update()
        {
            if (hitFlashTimer > 0f)
            {
                hitFlashTimer -= Time.deltaTime;
                spriteRenderer.color = hitFlashTimer > 0f ? HitColor : (Type != null && Type.ghostly ? new Color(1f, 1f, 1f, 0.7f) : Color.white);
            }

            if (animator != null) animator.Moving = path.Count > 0 && oddPauseTimer <= 0f && !dying;
            if (path.Count == 0 || Type == null || dying) return;

            // Léger indice en boutique : certaines entités s'arrêtent brusquement en marchant.
            if (Type.oddPauseIntervalSeconds.y > 0f)
            {
                if (oddPauseTimer > 0f)
                {
                    oddPauseTimer -= Time.deltaTime;
                    return;
                }
                nextOddPause -= Time.deltaTime;
                if (nextOddPause <= 0f)
                {
                    oddPauseTimer = Type.oddPauseDurationSeconds;
                    nextOddPause = Random.Range(Type.oddPauseIntervalSeconds.x, Type.oddPauseIntervalSeconds.y);
                    return;
                }
            }

            // Marche en ligne droite à vitesse constante ; chaque client a son propre pas (plus ou moins rapide).
            if (speedFactor == 1f && Type.walkSpeedVariation > 0f)
                speedFactor = 1f + Random.Range(-Type.walkSpeedVariation, Type.walkSpeedVariation);
            Vector3 next = path[0];
            transform.position = Vector3.MoveTowards(transform.position, next, Type.walkSpeed * speedFactor * Time.deltaTime);
            if ((transform.position - next).sqrMagnitude < 0.0001f)
            {
                transform.position = next;
                path.RemoveAt(0);
            }
        }
    }
}
