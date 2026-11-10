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
        Leaving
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
        public TradeKind Kind { get; private set; }
        public ItemDefinition Item { get; private set; }

        /// <summary>État de l'objet apporté (client vendeur uniquement).</summary>
        public ItemConditionDefinition BroughtCondition { get; private set; }

        /// <summary>Tirage du client dans la fourchette de prix de l'objet (%).</summary>
        public int PersonalPricePercent { get; private set; }

        public CustomerState State { get; set; }
        public ShopWaypoint Node { get; private set; }

        /// <summary>Patience restante (secondes réelles) dans la file.</summary>
        public float Patience { get; set; }

        /// <summary>Temps restant devant l'étagère (secondes réelles).</summary>
        public float BrowseTimer { get; set; }

        public bool IsWalking => path.Count > 0;

        private readonly List<Vector3> path = new List<Vector3>();
        private SpriteRenderer spriteRenderer;

        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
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
            if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
            if (type.shopSprite != null) spriteRenderer.sprite = type.shopSprite;
            State = CustomerState.Entering;
        }

        /// <summary>Part vers un point en suivant le réseau de la boutique.</summary>
        public void WalkTo(ShopWaypoint target, ShopLayout layout)
        {
            path.Clear();
            path.AddRange(layout.FindPath(Node, target));
            Node = target;
        }

        private void Update()
        {
            if (path.Count == 0 || Type == null) return;
            Vector3 next = path[0];
            transform.position = Vector3.MoveTowards(transform.position, next, Type.walkSpeed * Time.deltaTime);
            if ((transform.position - next).sqrMagnitude < 0.0001f)
            {
                transform.position = next;
                path.RemoveAt(0);
            }
        }
    }
}
