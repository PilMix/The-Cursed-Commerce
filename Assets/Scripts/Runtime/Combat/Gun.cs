using CursedCommerce.Config;
using CursedCommerce.Controls;
using CursedCommerce.Core;
using CursedCommerce.Customers;
using CursedCommerce.Trading;
using CursedCommerce.Views;
using UnityEngine;
using UnityEngine.EventSystems;

namespace CursedCommerce.Combat
{
    /// <summary>
    /// Arme du vendeur : viseur qui suit la souris, tir au clic gauche, rechargement avec R.
    /// Vue boutique : touche le client sous le viseur. Vue vendeur : tir à bout portant sur le client au comptoir
    /// (en cliquant sur son buste). Un clic sur un bouton d'interface ne tire jamais.
    /// </summary>
    public class Gun : MonoBehaviour
    {
        [Header("Références")]
        [SerializeField] private GameController game;
        [SerializeField] private GameInput input;
        [SerializeField] private ViewManager viewManager;
        [SerializeField] private CustomerManager customers;
        [SerializeField] private CounterService counter;

        [Tooltip("Viseur (image d'interface, au-dessus de tout) qui suit la souris. " +
                 "Remplaçable par ton dessin (Assets/Art/UI/crosshair.png).")]
        [SerializeField] private RectTransform crosshair;

        [Tooltip("Collision du buste en vue vendeur : cliquer dessus = tirer sur le client au comptoir.")]
        [SerializeField] private Collider2D counterBustCollider;

        [Header("Réglages")]
        [Tooltip("Masquer le curseur système pendant la partie (le viseur le remplace).")]
        [SerializeField] private bool hideSystemCursor = true;

        private float reloadTimer;
        private Camera cam;

        public bool IsReloading => reloadTimer > 0f;

        private WeaponConfig Weapon => game.Config.weapon;

        private void Start()
        {
            cam = viewManager.TargetCamera;
        }

        private void OnDisable()
        {
            Cursor.visible = true;
        }

        private void Update()
        {
            Vector3 aim = AimWorldPosition();
            if (crosshair != null) crosshair.position = input.PointerScreenPosition;
            Cursor.visible = !hideSystemCursor;
            if (game.State == null) return;

            UpdateReload();
            if (!game.IsShopActive) return;

            if (input.ReloadPressedThisFrame) StartReload();
            if (input.FirePressedThisFrame && !IsPointerOverUi()) Fire(aim);
        }

        private Vector3 AimWorldPosition()
        {
            Vector2 screen = input.PointerScreenPosition;
            Vector3 world = cam.ScreenToWorldPoint(new Vector3(screen.x, screen.y, -cam.transform.position.z));
            world.z = 0f;
            return world;
        }

        private static bool IsPointerOverUi()
        {
            return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
        }

        private void Fire(Vector3 aim)
        {
            if (IsReloading) return;
            RunState state = game.State;
            if (!CombatRules.TryConsumeBullet(state))
            {
                game.ShowMessage(state.reserveAmmo > 0 ? game.Config.texts.noAmmo : game.Config.texts.noReserve);
                return;
            }

            Customer target = FindTarget(aim);
            if (target != null) customers.Shoot(target, ShopServices.CurrentDamage(state, Weapon));
        }

        private Customer FindTarget(Vector3 aim)
        {
            if (viewManager.CurrentView == ViewId.Counter)
            {
                bool onBust = counterBustCollider != null && counterBustCollider.OverlapPoint(aim);
                return onBust ? counter.CurrentCustomer : null;
            }

            // Vue boutique : le client le plus « devant » (le plus bas à l'écran) sous le viseur.
            Customer best = null;
            foreach (Collider2D hit in Physics2D.OverlapPointAll(aim))
            {
                var customer = hit.GetComponent<Customer>();
                if (customer == null || customer.IsDead) continue;
                if (best == null || customer.transform.position.y < best.transform.position.y) best = customer;
            }
            return best;
        }

        private void StartReload()
        {
            if (IsReloading) return;
            if (!CombatRules.CanReload(game.State, Weapon))
            {
                if (game.State.reserveAmmo <= 0) game.ShowMessage(game.Config.texts.noReserve);
                return;
            }
            reloadTimer = Weapon.reloadSeconds;
            game.ShowMessage(game.Config.texts.reloading);
        }

        private void UpdateReload()
        {
            if (!IsReloading) return;
            reloadTimer -= Time.deltaTime;
            if (reloadTimer <= 0f) CombatRules.Reload(game.State, Weapon);
        }

        private void OnValidate()
        {
            if (game == null || input == null || viewManager == null || customers == null || counter == null)
            {
                Debug.LogWarning($"[{name}] Gun : une référence de la scène n'est pas assignée.", this);
            }
        }
    }
}
