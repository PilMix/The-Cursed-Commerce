using System.Collections.Generic;
using UnityEngine;

namespace CursedCommerce.Customers
{
    /// <summary>
    /// Point de passage des clients dans la boutique. Les clients marchent en ligne droite d'un point à un voisin :
    /// déplace les points dans la scène et relie-les (liste « Neighbors ») pour changer les trajets.
    /// Les liens sont à double sens : il suffit de les déclarer d'un côté.
    /// </summary>
    public class ShopWaypoint : MonoBehaviour
    {
        [Tooltip("Points directement accessibles depuis celui-ci (en ligne droite, sans traverser de meuble).")]
        public List<ShopWaypoint> neighbors = new List<ShopWaypoint>();

        public Vector3 Position => transform.position;

        private void OnDrawGizmos()
        {
            Gizmos.color = new Color(1f, 0.8f, 0.2f, 0.9f);
            Gizmos.DrawWireSphere(Position, 0.3f);
            foreach (ShopWaypoint neighbor in neighbors)
            {
                if (neighbor != null) Gizmos.DrawLine(Position, neighbor.Position);
            }
        }
    }
}
