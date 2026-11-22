using System;
using System.Collections.Generic;
using CursedCommerce.Config;
using CursedCommerce.Core;
using CursedCommerce.Items;
using CursedCommerce.Trading;
using CursedCommerce.Upgrades;
using UnityEngine;

namespace CursedCommerce.Interface
{
    /// <summary>Une carte de la boutique de nuit (ou un titre de section si <see cref="isHeader"/>).</summary>
    public class ShopOffer
    {
        public bool isHeader;
        public Sprite icon;
        public string title;
        public string description;

        /// <summary>Petit texte en couleur sous le titre (« +2 au panier », « Installé », « stock : 3 »…).</summary>
        public string badge;

        /// <summary>Texte du bouton (prix).</summary>
        public string buttonText;

        /// <summary>Action du bouton (null = pas de bouton).</summary>
        public Action onClick;

        /// <summary>Carte verrouillée : cadenas + <see cref="lockText"/>.</summary>
        public bool locked;
        public string lockText;

        /// <summary>Carte grisée (déjà achetée, au panier…).</summary>
        public bool dimmed;

        public static ShopOffer Header(string title) => new ShopOffer { isHeader = true, title = title };
    }

    /// <summary>Icônes des services (réglables sur l'écran de nuit, dans l'Inspector).</summary>
    [Serializable]
    public class ShopIcons
    {
        public Sprite ammo;
        public Sprite heal;
        public Sprite weapon;
        public Sprite film;
        public Sprite repair;
        public Sprite rival;
    }

    /// <summary>
    /// Construit les cartes des trois onglets de l'écran de pause / de nuit : Services, Grossiste, Atelier.
    /// Tous les achats passent par le panier de <see cref="ServiceScreen"/>.
    /// </summary>
    public static class NightShopOffers
    {
        public static List<ShopOffer> Services(RunState state, GameConfig config, ServiceScreen screen, ShopIcons icons)
        {
            GameTexts texts = config.texts;
            var list = new List<ShopOffer>();
            int ammoInCart = screen.Cart.Count("ammo");
            list.Add(new ShopOffer
            {
                icon = icons.ammo, title = string.Format(texts.cartAmmoFormat, config.weapon.ammoBundleSize),
                description = string.Format(texts.ammoCardDescFormat, state.loadedAmmo, state.reserveAmmo),
                badge = InCart(texts, ammoInCart), buttonText = Price(texts, config.weapon.ammoBundlePrice),
                onClick = () => screen.AddToCart(new CartEntry
                {
                    label = string.Format(texts.cartAmmoFormat, config.weapon.ammoBundleSize), icon = icons.ammo,
                    price = config.weapon.ammoBundlePrice, key = "ammo",
                    apply = () => ShopServices.BuyAmmo(state, config.weapon)
                })
            });

            int missing = state.maxHealth - state.health;
            int maxHeals = Mathf.CeilToInt(missing / (float)Mathf.Max(1, config.economy.healAmount));
            int healsInCart = screen.Cart.Count("heal");
            list.Add(new ShopOffer
            {
                icon = icons.heal, title = string.Format(texts.cartHealFormat, config.economy.healAmount),
                description = string.Format(texts.healCardDescFormat, state.health, state.maxHealth),
                badge = InCart(texts, healsInCart), buttonText = Price(texts, config.economy.healPrice),
                dimmed = healsInCart >= maxHeals,
                onClick = healsInCart >= maxHeals ? (Action)null : () => screen.AddToCart(new CartEntry
                {
                    label = string.Format(texts.cartHealFormat, config.economy.healAmount), icon = icons.heal,
                    price = config.economy.healPrice, key = "heal",
                    apply = () => ShopServices.Heal(state, config.economy)
                }, maxHeals, texts.healthFull)
            });

            WeaponUpgrade next = ShopServices.NextUpgrade(state, config.weapon);
            bool weaponInCart = screen.Cart.Count("weapon") > 0;
            list.Add(new ShopOffer
            {
                icon = icons.weapon, title = next != null ? next.label : texts.upgradeMaxed,
                description = texts.weaponCardDesc,
                badge = weaponInCart ? texts.inCartBadge : null,
                buttonText = next != null ? Price(texts, next.price) : null,
                dimmed = next == null || weaponInCart,
                onClick = next == null || weaponInCart ? (Action)null : () => screen.AddToCart(new CartEntry
                {
                    label = next.label, icon = icons.weapon, price = next.price, key = "weapon",
                    apply = () => ShopServices.UpgradeWeapon(state, config.weapon)
                }, 1)
            });
            return list;
        }

        public static List<ShopOffer> Wholesaler(RunState state, GameConfig config, ServiceScreen screen)
        {
            GameTexts texts = config.texts;
            var list = new List<ShopOffer>();
            foreach (ItemDefinition item in config.itemCatalog.Items)
            {
                if (item == null || !item.soldByWholesaler || !item.IsUnlocked(state.day)) continue;
                ItemDefinition captured = item;
                int inCart = screen.Cart.Count("item:" + item.Id);
                list.Add(new ShopOffer
                {
                    icon = item.icon, title = item.displayName,
                    description = string.Format(texts.wholesalerCardDescFormat, state.CountStock(item.Id), item.basePrice),
                    badge = InCart(texts, inCart), buttonText = Price(texts, item.wholesalePrice),
                    onClick = () => screen.AddToCart(new CartEntry
                    {
                        label = captured.displayName, icon = captured.icon, price = captured.wholesalePrice, key = "item:" + captured.Id,
                        apply = () => StockService.BuyFromWholesaler(state, captured, config.economy)
                    })
                });
            }
            return list;
        }

        public static List<ShopOffer> Workshop(RunState state, GameConfig config, ServiceScreen screen, ShopIcons icons)
        {
            GameTexts texts = config.texts;
            var list = new List<ShopOffer> { ShopOffer.Header(texts.workshopUpgradesHeader) };
            foreach (ShopUpgradeDefinition upgrade in config.shopUpgrades)
            {
                if (upgrade == null) continue;
                var offer = new ShopOffer { icon = upgrade.icon, title = upgrade.displayName, description = upgrade.description };
                string key = "upgrade:" + upgrade.Id;
                if (state.day < upgrade.minDay)
                {
                    int week = Core.ShopServices.WeekInMonth(upgrade.minDay, config.economy);
                    int month = Core.ShopServices.MonthOf(upgrade.minDay, config.economy);
                    offer.locked = true;
                    offer.lockText = string.Format(texts.lockedCardFormat, week, month);
                }
                else if (UpgradeRules.Owns(state, upgrade))
                {
                    offer.dimmed = true;
                    offer.badge = texts.ownedBadge;
                }
                else if (screen.Cart.Count(key) > 0)
                {
                    offer.dimmed = true;
                    offer.badge = texts.inCartBadge;
                    offer.buttonText = Price(texts, upgrade.price);
                }
                else
                {
                    ShopUpgradeDefinition captured = upgrade;
                    offer.buttonText = Price(texts, upgrade.price);
                    offer.onClick = () => screen.AddToCart(new CartEntry
                    {
                        label = captured.displayName, icon = captured.icon, price = captured.price, key = key,
                        apply = () => UpgradeRules.Buy(state, captured)
                    }, 1);
                }
                list.Add(offer);
            }

            ShopUpgradeDefinition polaroid = UpgradeRules.Owned(state, config.shopUpgrades, ShopUpgradeKind.Polaroid);
            if (polaroid != null)
            {
                list.Add(new ShopOffer
                {
                    icon = icons.film, title = string.Format(texts.cartFilmFormat, polaroid.filmPackSize),
                    description = string.Format(texts.filmCardDescFormat, state.films),
                    badge = InCart(texts, screen.Cart.Count("films")), buttonText = Price(texts, polaroid.filmPackPrice),
                    onClick = () => screen.AddToCart(new CartEntry
                    {
                        label = string.Format(texts.cartFilmFormat, polaroid.filmPackSize), icon = icons.film,
                        price = polaroid.filmPackPrice, key = "films",
                        apply = () => UpgradeRules.BuyFilms(state, polaroid)
                    })
                });
            }

            list.Add(ShopOffer.Header(texts.workshopRepairsHeader));
            int repairs = 0;
            foreach (StockEntry entry in new List<StockEntry>(state.stock))
            {
                ItemDefinition item = config.itemCatalog.FindItem(entry.itemId);
                ItemConditionDefinition condition = config.itemCatalog.FindCondition(entry.conditionId);
                if (item == null || condition == null || condition.repairedCondition == null) continue;
                repairs++;
                string key = "repair:" + item.Id + ":" + condition.Id;
                int queued = screen.Cart.Count(key);
                int quantity = entry.quantity;
                int cost = UpgradeRules.RepairCost(item, condition);
                list.Add(new ShopOffer
                {
                    icon = item.icon, title = string.Format(texts.cartRepairFormat, item.displayName),
                    description = string.Format(texts.repairCardDescFormat, condition.displayName, quantity),
                    badge = InCart(texts, queued), buttonText = Price(texts, cost), dimmed = queued >= quantity,
                    onClick = queued >= quantity ? (Action)null : () => screen.AddToCart(new CartEntry
                    {
                        label = string.Format(texts.cartRepairFormat, item.displayName), icon = icons.repair, price = cost, key = key,
                        apply = () => UpgradeRules.Repair(state, item, condition)
                    }, quantity)
                });
            }
            if (repairs == 0) list.Add(new ShopOffer { icon = icons.repair, title = texts.noRepairs, dimmed = true });

            // Givre & Fils : rachat des objets maudits (vente immédiate, hors panier : on reçoit de l'argent).
            Campaign.CampaignDefinition campaign = config.campaign;
            if (campaign != null && state.day >= campaign.rivalFromDay)
            {
                int offerMoney = MarketRules.RivalOffer(state, config.itemCatalog, campaign.rivalPricePercent, out int units);
                if (units > 0)
                {
                    list.Add(ShopOffer.Header(texts.rivalHeader));
                    list.Add(new ShopOffer
                    {
                        icon = icons.rival, title = texts.rivalCardTitle,
                        description = string.Format(texts.rivalOfferFormat, units, offerMoney),
                        buttonText = string.Format(texts.rivalButtonFormat, offerMoney),
                        onClick = () =>
                        {
                            MarketRules.SellCursedToRival(state, config.itemCatalog, campaign.rivalPricePercent);
                            screen.Cart.Clear();
                            screen.Refresh();
                        }
                    });
                }
            }
            return list;
        }

        private static string Price(GameTexts texts, int price) => string.Format(texts.cardPriceFormat, price);

        private static string InCart(GameTexts texts, int count) => count > 0 ? string.Format(texts.inCartCountBadge, count) : null;
    }
}
