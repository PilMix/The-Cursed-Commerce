using CursedCommerce.Config;
using CursedCommerce.Controls;
using CursedCommerce.Core;
using CursedCommerce.Customers;
using UnityEngine;

namespace CursedCommerce.Combat
{
    /// <summary>
    /// Arme du vendeur. On ne tire QUE face au client, en vue vendeur, avec le bouton TIRER (voir CounterService).
    /// La touche R recharge le barillet depuis la réserve.
    /// </summary>
    public class Gun : MonoBehaviour
    {
        [Header("Références")]
        [SerializeField] private GameController game;
        [SerializeField] private GameInput input;
        [SerializeField] private CustomerManager customers;

        private float reloadTimer;

        public bool IsReloading => reloadTimer > 0f;

        /// <summary>Déclenché à chaque coup de feu (flash, secousse, animation du revolver).</summary>
        public event System.Action Fired;

        private WeaponConfig Weapon => game.Config.weapon;

        private void Update()
        {
            if (game.State == null) return;
            UpdateReload();
            if (game.IsShopActive && input.ReloadPressedThisFrame) StartReload();
        }

        /// <summary>Tire sur ce client (à bout portant). Renvoie true si une balle est partie.</summary>
        public bool ShootAt(Customer target)
        {
            if (target == null || !game.IsShopActive || IsReloading) return false;
            RunState state = game.State;
            if (!CombatRules.TryConsumeBullet(state))
            {
                AudioManager.Play(a => a.emptyClick);
                game.ShowMessage(state.reserveAmmo > 0 ? game.Config.texts.noAmmo : game.Config.texts.noReserve);
                return false;
            }
            AudioManager.Play(a => a.gunshot);
            Fired?.Invoke();
            customers.Shoot(target, ShopServices.CurrentDamage(state, Weapon));
            return true;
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
            AudioManager.Play(a => a.reload);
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
            if (game == null || input == null || customers == null)
            {
                Debug.LogWarning($"[{name}] Gun : une référence de la scène n'est pas assignée.", this);
            }
        }
    }
}
