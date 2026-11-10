using System.Collections.Generic;
using UnityEngine;

namespace CursedCommerce.Customers
{
    /// <summary>
    /// Plan de circulation de la boutique : porte, places devant les étagères, places de la file d'attente.
    /// Tous les ShopWaypoint enfants forment le réseau de trajets (plus court chemin).
    /// </summary>
    public class ShopLayout : MonoBehaviour
    {
        [Tooltip("Point d'entrée et de sortie des clients.")]
        public ShopWaypoint door;

        [Tooltip("Places devant les étagères, où les acheteurs flânent.")]
        public List<ShopWaypoint> shelfSpots = new List<ShopWaypoint>();

        [Tooltip("Places de la file d'attente, dans l'ordre : la première est face au comptoir.")]
        public List<ShopWaypoint> queueSlots = new List<ShopWaypoint>();

        [Tooltip("Point où les zombies attaquent le vendeur, contre le comptoir.")]
        public ShopWaypoint counterAttackSpot;

        private ShopWaypoint[] allWaypoints;

        private void Awake()
        {
            allWaypoints = GetComponentsInChildren<ShopWaypoint>();
        }

        /// <summary>Plus court chemin (liste de positions, sans le point de départ) entre deux points.</summary>
        public List<Vector3> FindPath(ShopWaypoint from, ShopWaypoint to)
        {
            var result = new List<Vector3>();
            if (from == null || to == null) return result;
            if (from == to)
            {
                result.Add(to.Position);
                return result;
            }

            var distance = new Dictionary<ShopWaypoint, float> { [from] = 0f };
            var previous = new Dictionary<ShopWaypoint, ShopWaypoint>();
            var open = new List<ShopWaypoint> { from };
            var neighborsOf = BuildAdjacency();

            while (open.Count > 0)
            {
                ShopWaypoint current = open[0];
                foreach (ShopWaypoint candidate in open)
                {
                    if (distance[candidate] < distance[current]) current = candidate;
                }
                open.Remove(current);
                if (current == to) break;

                foreach (ShopWaypoint next in neighborsOf[current])
                {
                    float cost = distance[current] + Vector3.Distance(current.Position, next.Position);
                    if (distance.TryGetValue(next, out float known) && known <= cost) continue;
                    distance[next] = cost;
                    previous[next] = current;
                    if (!open.Contains(next)) open.Add(next);
                }
            }

            if (!previous.ContainsKey(to))
            {
                // Pas de chemin : ligne droite (signale un oubli de lien dans la scène).
                Debug.LogWarning($"ShopLayout : aucun chemin entre {from.name} et {to.name}.", this);
                result.Add(to.Position);
                return result;
            }

            for (ShopWaypoint step = to; step != from; step = previous[step]) result.Add(step.Position);
            result.Reverse();
            return result;
        }

        private Dictionary<ShopWaypoint, List<ShopWaypoint>> BuildAdjacency()
        {
            if (allWaypoints == null || allWaypoints.Length == 0) allWaypoints = GetComponentsInChildren<ShopWaypoint>();
            var adjacency = new Dictionary<ShopWaypoint, List<ShopWaypoint>>();
            foreach (ShopWaypoint waypoint in allWaypoints) adjacency[waypoint] = new List<ShopWaypoint>();
            foreach (ShopWaypoint waypoint in allWaypoints)
            {
                foreach (ShopWaypoint neighbor in waypoint.neighbors)
                {
                    if (neighbor == null || !adjacency.ContainsKey(neighbor)) continue;
                    if (!adjacency[waypoint].Contains(neighbor)) adjacency[waypoint].Add(neighbor);
                    if (!adjacency[neighbor].Contains(waypoint)) adjacency[neighbor].Add(waypoint);
                }
            }
            return adjacency;
        }

        private void OnValidate()
        {
            if (door == null) Debug.LogWarning($"[{name}] ShopLayout : porte non assignée.", this);
            if (queueSlots.Count == 0) Debug.LogWarning($"[{name}] ShopLayout : aucune place de file d'attente.", this);
        }
    }
}
