using System;
using System.Collections.Generic;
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
    /// Fait vivre les clients en vue boutique : arrivées réparties sur la journée, flânerie aux étagères,
    /// file d'attente, patience, départs. Le client en tête de file, arrivé au comptoir, est servi par CounterService.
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

        /// <summary>Déclenché quand un client quitte la file, lassé d'attendre.</summary>
        public event Action<Customer> CustomerLostPatience;

        private readonly List<Customer> customers = new List<Customer>();
        private readonly List<Customer> queue = new List<Customer>();
        private readonly List<float> arrivalHours = new List<float>();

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

        private GameConfig Config => game.Config;

        private void Awake()
        {
            game.IsShopEmpty = () => customers.Count == 0;
            game.DayStarted += PlanDay;
        }

        private void OnDestroy()
        {
            if (game != null) game.DayStarted -= PlanDay;
        }

        /// <summary>Prévoit les heures d'arrivée des clients de la journée.</summary>
        private void PlanDay()
        {
            arrivalHours.Clear();
            DayScheduleConfig schedule = Config.daySchedule;
            TrafficConfig traffic = Config.traffic;
            int count = traffic.CustomersForDay(game.State.day, schedule.daysToWin, game.State.reputation);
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
            if (game.State == null || game.IsRunEnded) return;

            SpawnDueCustomers();

            // Copie : la liste peut changer pendant la boucle (départs).
            foreach (Customer customer in customers.ToArray()) UpdateCustomer(customer);
        }

        private void SpawnDueCustomers()
        {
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
                Spawn();
            }
        }

        private void Spawn()
        {
            CustomerTypeDefinition type = Config.traffic.normalCustomer;
            ItemCatalog catalog = Config.itemCatalog;
            bool isSeller = Random.Range(0, 100) < type.sellerChancePercent;
            ItemDefinition item = catalog.PickWeighted(game.State.day, isSeller, Random.value);
            if (item == null) return;

            ItemConditionDefinition brought = null;
            int personalPercent;
            if (isSeller)
            {
                brought = item.RollCondition(Random.value);
                personalPercent = Random.Range(item.sellerAskPercent.x, item.sellerAskPercent.y + 1);
            }
            else
            {
                personalPercent = Random.Range(item.buyerMaxPricePercent.x, item.buyerMaxPricePercent.y + 1);
            }

            Sprite portrait = type.portraits.Count > 0 ? type.portraits[Random.Range(0, type.portraits.Count)] : null;
            Customer customer = Instantiate(customerPrefab, customersRoot);
            customer.name = $"Customer_{(isSeller ? "Seller" : "Buyer")}_{item.displayName}";
            customer.Setup(type, portrait, isSeller ? TradeKind.CustomerSells : TradeKind.CustomerBuys, item, brought,
                personalPercent, layout.door);
            customers.Add(customer);

            if (isSeller || layout.shelfSpots.Count == 0)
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

        private void UpdateCustomer(Customer customer)
        {
            switch (customer.State)
            {
                case CustomerState.Browsing:
                    if (customer.IsWalking) return;
                    customer.BrowseTimer -= Time.deltaTime;
                    if (customer.BrowseTimer <= 0f) TryJoinQueue(customer);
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

                case CustomerState.Leaving:
                    if (!customer.IsWalking) Despawn(customer);
                    break;
            }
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
            customer.Patience -= Time.deltaTime;
            if (customer.Patience > 0f) return;
            game.State.ChangeReputation(-Config.negotiation.reputationLossImpatient);
            CustomerLostPatience?.Invoke(customer);
            SendAway(customer);
        }

        /// <summary>Le client quitte la boutique (après une transaction, un refus, ou par impatience).</summary>
        public void SendAway(Customer customer)
        {
            if (customer == null || customer.State == CustomerState.Leaving) return;
            int index = queue.IndexOf(customer);
            if (index >= 0)
            {
                queue.RemoveAt(index);
                // Les suivants avancent d'une place.
                for (int i = index; i < queue.Count; i++)
                {
                    queue[i].WalkTo(layout.queueSlots[i], layout);
                    if (queue[i].State == CustomerState.AtCounter) queue[i].State = CustomerState.Queueing;
                }
            }
            customer.State = CustomerState.Leaving;
            customer.WalkTo(layout.door, layout);
        }

        private void Despawn(Customer customer)
        {
            customers.Remove(customer);
            queue.Remove(customer);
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
